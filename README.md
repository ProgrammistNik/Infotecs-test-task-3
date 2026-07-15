# Timescale API

WebAPI для загрузки CSV с timescale-данными, расчёта агрегатов и выборки результатов (.NET 8, EF Core, PostgreSQL, Swagger).

## Запуск

```bash
git clone <repo-url>
cd Infotecs-test-task-3
cp .env.example .env
docker compose up --build -d
```

API и Swagger: http://localhost:8080

Локально без Docker (нужен запущенный PostgreSQL):

```bash
dotnet run --project TimescaleApi
```

По умолчанию: http://localhost:5080

## Тесты

```bash
dotnet test
```

## API

| Метод | Путь | Описание |
|-------|------|----------|
| `POST` | `/api/files` | Загрузка CSV (`multipart/form-data`, поле `File`) |
| `GET` | `/api/results` | Список Results с фильтрами |
| `GET` | `/api/values?fileName=` | Последние 10 Values по имени файла |

Фильтры `GET /api/results`: `fileName`, `minDateFrom`, `minDateTo`, `averageValueFrom`, `averageValueTo`, `averageExecutionTimeFrom`, `averageExecutionTimeTo`.

Формат CSV:

```text
Date;ExecutionTime;Value
2024-01-15T10-30-00.1234Z;1.5;42.0
```
