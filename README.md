#  InfoTecs: API обработки CSV файлов

## Техническое задание

Оригинальное описание задания по ссылке:

[Посмотреть файл](Razrabotchik-C-Sharp-Task-Information.pdf)

---

## Технологии

- .NET 9
- ASP.NET Core Web API
- Entity Framework Core
- PostgreSQL 16
- Swagger / OpenAPI
- Docker & Docker Compose

---

##  Запуск

### 1. Клонирование

```bash
git clone <your-repository-url>
cd InfoTecsTask
```
### 2. Запуск контейнеров
```bash
docker compose up --build
```

### 3. Проверка работы 

| Сервис                       | URL                                                            |
|------------------------------| -------------------------------------------------------------- |
| API                          | [http://localhost:8080](http://localhost:8080)                 |
| Swagger UI                   | [http://localhost:8080/swagger](http://localhost:8080/swagger) |
| Database Admin Panel (pgweb) | [http://localhost:8081](http://localhost:8081)                 |
| PostgreSQL                   | localhost:5432                                                 |

### 4. БД креды 

- ХОСТ: localhost
- ПОРТ: 5432
- ИМЯ_БД: infotecs-db
- ЛОГИН: mark-kriger
- ПАРОЛЬ: moon
