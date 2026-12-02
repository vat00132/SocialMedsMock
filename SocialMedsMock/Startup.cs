using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;

namespace SocialMedsMock
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            // Добавляем генерацию Swagger
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Social_Meds REST API Mock",
                    Version = "v0.8.2",
                    Description = @"Сервис-заглушка для разработки и тестирования интеграции с Social_Meds: идентификация получателя по банковской карте, резервирование и списание компенсационных средств, журнал операций.

## Авторизация

Все методы, кроме `POST /api/v1/sales/auth`, требуют JWT-токен. Токен подписывается **хардкодным ключом мока** и проверяется по подписи: получите токен через `POST /api/v1/sales/auth` и вставьте его через кнопку **Authorize** выше. Токены, выпущенные другими сервисами, получают `401`. Срок жизни токена не проверяется.

## Идемпотентность

Мутирующие операции (`POST /holds`, `POST /holds/{id}/reverse`, `POST /holds/{id}/capture`) принимают заголовок `Idempotency-Key` (UUID v4).

## Формат ошибок

Все ошибки возвращаются в едином виде: `{ ""code"": ""..."", ""message"": ""..."", ""summary"": ""..."" }`.

## Типовой сценарий продажи

1. `POST /api/v1/sales/recipient/search` — считать карту, получить заявки и рецепты получателя.
2. `POST /api/v1/sales/holds` — зарезервировать сумму по заявке.
3. `POST /api/v1/sales/holds/{id}/capture` — подтвердить продажу и списать средства (либо `POST /api/v1/sales/holds/{id}/reverse` — отменить резерв).
4. `GET /api/v1/sales/journal` — сверить операции за период."
                });

                // Кнопка Authorize в Swagger UI (Bearer JWT)
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "JWT-токен из `POST /api/v1/sales/auth`. Префикс `Bearer` подставляется автоматически — вставьте только сам токен."
                });

                // Вешаем требование Bearer на все методы, кроме [AllowAnonymous]
                c.OperationFilter<BearerSecurityOperationFilter>();

                // Группировка методов по разделам вместо имени контроллера
                c.TagActionsBy(api =>
                {
                    var path = api.RelativePath ?? string.Empty;
                    if (path.EndsWith("/auth"))
                        return new[] { "Аутентификация" };
                    if (path.Contains("/journal"))
                        return new[] { "Журнал операций" };
                    return new[] { "Продажи" };
                });

                // Подключаем XML-комментарии (описания методов, параметров и моделей)
                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                c.IncludeXmlComments(xmlPath);
            });

            // Настройка JWT аутентификации
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = false,
                        ValidateAudience = false,
                        ValidateLifetime = false, // Срок жизни не проверяем, чтобы токен не «протухал» посреди отладки
                        // Подпись проверяем хардкодным ключом мока — чужие токены получают 401
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = Services.MockJwt.SecurityKey
                    };
                });

            services.AddControllers()
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
                    options.JsonSerializerOptions.IgnoreNullValues = true;
                });
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            // Swagger включен всегда: для мока это основной интерфейс,
            // и он должен работать и при запуске через start.bat/start.sh (Production)
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "Social_Meds API v0.8.2");
                // Swagger UI открывается в корне: http://localhost:5000/
                c.RoutePrefix = string.Empty;
            });

            //app.UseHttpsRedirection();

            app.UseRouting();

            // ВАЖНО: Порядок имеет значение
            app.UseAuthentication(); // Сначала аутентификация
            app.UseAuthorization();  // Потом авторизация

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }

    /// <summary>
    /// Добавляет требование Bearer-токена ко всем методам, кроме помеченных [AllowAnonymous].
    /// </summary>
    public class BearerSecurityOperationFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            var isAnonymous = context.ApiDescription.ActionDescriptor.EndpointMetadata
                .OfType<IAllowAnonymous>()
                .Any();

            if (isAnonymous)
                return;

            operation.Security = operation.Security ?? new List<OpenApiSecurityRequirement>();
            operation.Security.Add(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    Array.Empty<string>()
                }
            });
        }
    }
}
