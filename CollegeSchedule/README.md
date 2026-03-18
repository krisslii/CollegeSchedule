# College Schedule API

ASP.NET Core Web API для системы мониторинга учебного процесса.

## Требования
- .NET 8.0
- PostgreSQL 14+
- Docker (опционально)

## Установка

1. Клонируйте репозиторий
2. Настройте файл `.env` с параметрами подключения к БД
3. Выполните скрипт `script.sql` для создания структуры БД
4. Запустите проект: `dotnet run`

## API Endpoints

- `GET /api/schedule/group/{groupName}?start=YYYY-MM-DD&end=YYYY-MM-DD` - получить расписание группы

## Тестирование

Swagger доступен по адресу: `https://localhost:7101/swagger`

## Разработка

Проект использует:
- Entity Framework Core
- Npgsql (PostgreSQL provider)
- DotNetEnv для работы с .env файлами