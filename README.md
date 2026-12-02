# Social_Meds REST API Mock (v0.8.2)

Сервис-заглушка (Mock API), реализующий контракты из спецификации OpenAPI для интеграции с системой Social_Meds. Предназначен для локальной разработки и тестирования клиентских приложений без зависимости от внешнего бэкенда.

## Возможности
- Полное соответствие контрактам `social-meds-rest-api` v0.8.x
- Встроенный **Swagger UI** с описаниями методов, моделей и кодов ошибок
- **Bearer-авторизация** в Swagger UI (кнопка **Authorize**): `/auth` выпускает JWT, подписанный хардкодным ключом мока, остальные методы проверяют подпись — чужие токены получают 401
- Группировка методов по разделам: Аутентификация, Продажи, Журнал операций
- Кроссплатформенность (запуск через `.dll`)
- Готовые скрипты сборки и запуска: `.bat` для Windows, `.sh` для Linux
- **Dockerfile** — всё в одном контейнере, для запуска на удаленном сервере

## Запуск в Docker (рекомендуется для сервера)

Требуется только Docker — .NET SDK/Runtime на сервере не нужен.

```bash
# Сборка образа
docker build -t social-meds-mock .

# Запуск контейнера
docker run -d -p 5000:5000 --name social-meds-mock social-meds-mock
```

После запуска Swagger UI доступен по адресу `http://<адрес-сервера>:5000/`.

Остановка и удаление контейнера:

```bash
docker stop social-meds-mock && docker rm social-meds-mock
```

## Локальный запуск (без Docker)

### Требования
- [.NET Core 3.1 SDK](https://dotnet.microsoft.com/download/dotnet/3.1) (для сборки)
- [.NET Core 3.1 Runtime](https://dotnet.microsoft.com/download/dotnet/3.1) (для запуска)

### Windows

```cmd
build.bat
start.bat
```

### Linux

```bash
chmod +x build.sh start.sh
./build.sh
./start.sh
```

Скрипт `build.bat` / `build.sh` очищает старые файлы, восстанавливает NuGet-пакеты и публикует приложение в папку `./publish`. Скрипт `start.bat` / `start.sh` запускает опубликованное приложение.

### Swagger UI

После запуска Swagger UI открывается в корне: `http://localhost:5000/`

## Авторизация в Swagger UI

1. Выполните `POST /api/v1/sales/auth` (подойдут любые учетные данные) и скопируйте `accessToken` из ответа.
2. Нажмите кнопку **Authorize** вверху страницы и вставьте токен (префикс `Bearer` подставится автоматически).
3. Все методы, кроме `/auth`, будут вызываться с токеном.

Токен подписывается хардкодным ключом мока (см. `SocialMedsMock/Services/MockJwt.cs`, константа `SigningKey`) и проверяется по подписи: токены, выпущенные другими сервисами или изменённые вручную, получают `401`. Срок жизни токена не проверяется.

## Эндпоинты

| Метод | Путь | Описание | Auth |
|-------|------|----------|------|
| POST | `/api/v1/sales/auth` | Аутентификация кассы, получение JWT | — |
| POST | `/api/v1/sales/recipient/search` | Поиск эл.рецептов по hashpan | Bearer |
| GET | `/api/v1/sales/holds/{applicationId}` | Поиск активных резервов по заявке | Bearer |
| POST | `/api/v1/sales/holds` | Резервирование средств | Bearer |
| POST | `/api/v1/sales/holds/{id}/reverse` | Отмена резервирования | Bearer |
| POST | `/api/v1/sales/holds/{id}/capture` | Списание по резерву | Bearer |
| GET | `/api/v1/sales/journal` | Журнал операций за период | Bearer |

Мутирующие операции (`holds`, `reverse`, `capture`) принимают заголовок `Idempotency-Key` (UUID v4).
