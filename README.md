# ASP.NET Core Web API — Laboratory Work 3

## Опис проєкту

Проєкт реалізує REST API на основі ASP.NET Core
з використанням PostgreSQL, Entity Framework Core
та контейнеризації за допомогою Docker.

У межах лабораторної роботи реалізовано запуск
багатоконтейнерного застосунку через Docker Compose,
адміністрування бази даних через pgAdmin та
підготовлено конфігурацію CI/CD через GitHub Actions.

## Використані технології

- C#
- .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- PostgreSQL 16
- pgAdmin 4
- Docker
- Docker Compose
- Swagger
- xUnit
- GitHub Actions
- GitHub Container Registry

## Архітектура застосунку

Застосунок складається з трьох контейнерів:

| Контейнер | Призначення | Порт |
|---|---|---|
| lab3-api | ASP.NET Core Web API | 8080 |
| lab3-db | PostgreSQL | 5432 (внутрішній) |
| lab3-pgadmin | Адміністрування БД | 5050 |

Контейнери взаємодіють через спільну мережу
lab3-network.

Для збереження даних використовуються Docker Volumes:

- postgres_data
- pgadmin_data

## Вимоги для запуску

- Docker Desktop
- Docker Compose
- .NET 8 SDK (для локального тестування)
- Git

## Налаштування середовища

Створити файл .env на основі .env.example:

Copy-Item .env.example .env

Вказати власні паролі PostgreSQL та pgAdmin
у файлі .env.

Файл .env не завантажується до репозиторію,
оскільки містить конфіденційні дані.

## Запуск застосунку

docker compose up -d --build

Перевірка стану контейнерів:

docker compose ps

## Доступ до сервісів

Swagger:

http://localhost:8080/swagger/index.html

pgAdmin:

http://localhost:5050

## Підключення PostgreSQL у pgAdmin

- Host: db
- Port: 5432
- Database: lab3db
- Username: postgres
- Password: значення POSTGRES_PASSWORD з файлу .env

## API Endpoints

| Метод | Маршрут | Призначення |
|---|---|---|
| POST | /api/v1/entities | Створення запису |
| GET | /api/v1/entities | Отримання записів |
| PUT | /api/v1/entities/{id} | Оновлення запису |

Метод GET підтримує пагінацію та пошук.

## Автоматичне тестування

dotnet test Lab2.sln

## CI/CD

Конфігурація GitHub Actions розташована
у папці .github/workflows.

### CI Pipeline

- Відновлення залежностей
- Компіляція проєкту
- Запуск автоматичних тестів
- Збірка Docker-образу

### CD Pipeline

- Перевірка успішного завершення CI
- Авторизація у GitHub Container Registry
- Збірка Docker-образу
- Публікація Docker-образу

Конфігурацію CI/CD підготовлено локально.
Виконання GitHub Actions потребує завантаження
відповідних файлів до репозиторію.

## Зупинка застосунку

docker compose down

Дані PostgreSQL зберігаються у Docker Volume
після зупинки та повторного запуску контейнерів.