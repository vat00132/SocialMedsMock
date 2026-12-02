# ===== Этап 1: сборка =====
FROM mcr.microsoft.com/dotnet/core/sdk:3.1 AS build
WORKDIR /src

# Сначала копируем только csproj — слой с restore кэшируется
COPY SocialMedsMock/SocialMedsMock.csproj SocialMedsMock/
RUN dotnet restore SocialMedsMock/SocialMedsMock.csproj

# Копируем весь код и публикуем
COPY . .
RUN dotnet publish SocialMedsMock/SocialMedsMock.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish

# ===== Этап 2: рантайм =====
FROM mcr.microsoft.com/dotnet/core/aspnet:3.1 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

# Development — чтобы был доступен Swagger UI (для мока документация нужна всегда)
ENV ASPNETCORE_ENVIRONMENT=Development

EXPOSE 5000
ENTRYPOINT ["dotnet", "SocialMedsMock.dll"]
