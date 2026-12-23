![.NET](https://img.shields.io/badge/.NET-11.0-purple)
![CI](https://github.com/Rizruf/BookingApp.API/actions/workflows/ci.yml/badge.svg)
![License](https://img.shields.io/badge/license-MIT-blue)

# BookingApp API

RESTful API сервис для системы управления отелями и бронированиями. 
Проект разработан с упором на слоистую архитектуру (Layered Architecture), принципы DDD (Domain-Driven Design), строгую инкапсуляцию бизнес-логики и production-практики (.NET 11).

## Стек технологий

* **Язык:** C# (.NET 11)
* **Фреймворк:** ASP.NET Core Web API
* **База данных:** MS SQL Server (LocalDB / Docker SQL Server 2022) + Entity Framework Core (Code-First, Fluent API)
* **Безопасность:** JWT Bearer Authentication, BCrypt, ролевая модель (RBAC: `Admin` / `User`), Refresh Tokens с ротацией, Rate Limiting, CORS
* **Валидация:** FluentValidation + глобальный `ValidationFilter` в пайплайне MVC
* **Логирование и диагностика:** Serilog (Console + rolling File sink), глобальный `ExceptionHandlingMiddleware`, Health Checks (`/health`)
* **Документация API:** Swashbuckle / Swagger UI (OpenAPI 3.0), JWT Authorize, XML-комментарии
* **Архитектура:** Layered Architecture, Dependency Injection (DI), DTO (records), SOLID, KISS, DRY, YAGNI
* **Тестирование:** xUnit v3, Moq, EF Core InMemory Database, `WebApplicationFactory` (146 автотестов: юнит + интеграционные)
* **Инфраструктура и CI/CD:** Docker (multi-stage), Docker Compose, GitHub Actions

## Структура решения (Solution)

Проект разделен на 4 независимых слоя:
1. `Domain` — сущности, перечисления, бизнес-правила (Rich Domain Model). Ни от кого не зависит.
2. `Infrastructure` — `AppDbContext`, миграции, настройки EF (Fluent API), сервисы аутентификации (`IPasswordHasher`, `IJwtProvider`, `JwtOptions`).
3. `BookingApp.API` — контроллеры, DTO, бизнес-логика (Services), Validators, Filters (`ValidationFilter`), `Middleware/ExceptionHandlingMiddleware`, DI и настройка пайплайна в `Program.cs`.
4. `BookingApp.Tests` — юнит-тесты (сервисы, контроллеры, валидаторы) и интеграционные тесты (`WebApplicationFactory`).

## Ключевые архитектурные решения и бизнес-логика

* **Разделение на слои:** Строгое разделение на `Domain` (ядро), `Infrastructure` (работа с БД) и API (контроллеры и транспорт).
* **Rich Domain Model:** Инкапсуляция (`private set`, `init`), защита инвариантов (Fail-Fast) в конструкторах и доменных методах (`room.Update(...)`, `booking.Update(...)`, `user.SetRefreshToken(...)`).
* **Тонкие контроллеры:** Вся бизнес-логика вынесена в `Services` (`AuthService`, `BookingService` и др.). Контроллеры только принимают HTTP-запрос и возвращают статус-код.
* **Проверка пересечения дат бронирования:** В `BookingService` для `Create` и `Update` через `AnyAsync`:
  `b.Id != id && b.RoomId == request.RoomId && request.CheckIn < b.CheckOut && b.CheckIn < request.CheckOut`.
  Граничный случай (`CheckOut == CheckIn`) разрешён. При создании конфликт возвращает `400 Bad Request`, при обновлении бросается `InvalidOperationException` → `409 Conflict`.
* **Проверка внешних ключей и целостности:** Проверка существования `HotelId` при создании/обновлении комнаты, `RoomId`/`GuestId` при работе с бронью.
* **Запрет каскадного удаления:** В EF Core настроено `DeleteBehavior.Restrict` + проверки в сервисах. Удаление отеля с комнатами, комнаты с бронями или гостя с бронями возвращает `409 Conflict`.
* **Глобальная обработка ошибок:** `ExceptionHandlingMiddleware` перехватывает исключения, проверяет `Response.HasStarted`, логирует через Serilog и маппит:
  * `ArgumentException` → `400 Bad Request`
  * `InvalidOperationException` → `409 Conflict`
  * остальные исключения → `500 Internal Server Error`
  Тело ответа: JSON `{ "error": "..." }`.
* **Валидация:** FluentValidation-валидаторы для всех DTO + глобальный `ValidationFilter` (`IAsyncActionFilter`), который отсекает невалидные запросы до входа в контроллер и возвращает `400` со словарём ошибок по полям.
* **Безопасность:**
  * JWT с `ClaimTypes.Role`;
  * RBAC: `POST/PUT/DELETE` отелей и комнат — только `[Authorize(Roles = "Admin")]`;
  * Refresh Tokens (хранение в `User`, ротация при `/api/auth/refresh`);
  * Rate Limiting (Fixed Window) на `/api/auth/login`;
  * Политика CORS для фронтенда;
  * Сидер администратора при старте приложения.
* **Пагинация и чтение:** `PagedResult<T>` (`Items`, `Page`, `PageSize`, `TotalCount`, `TotalPages`), сортировка, фильтрация (`hotelId`, `roomId`, `guestId`), `AsNoTracking()` для read-only запросов.
* **Структурированное логирование:** Serilog с `UseSerilogRequestLogging()` логирует HTTP-запросы (метод, путь, статус, время) и ошибки в консоль и файл `logs/log-YYYYMMDD.txt`.
* **Документация и Health:** Swagger UI по `/swagger` с кнопкой Authorize и XML-описаниями; `/health` с проверкой `AppDbContext`.
* **Тестируемость:** 146 автотестов (114 юнит + 32 интеграционных). Покрыты сервисы, контроллеры (`Moq`), валидаторы, сквозные HTTP-сценарии (`WebApplicationFactory` + InMemory).

## Текущий функционал (Endpoints)

**Authentication (`api/auth`):**
* `POST /api/auth/register` — регистрация (пароль хешируется BCrypt).
* `POST /api/auth/login` — вход, возвращает `{ "token": "...", "refreshToken": "..." }` (защищён Rate Limiting).
* `POST /api/auth/refresh` — обновление пары токенов с ротацией.

**Hotels (`api/hotel`):**
* `GET /api/hotel?page=1&pageSize=20&sortBy=title&descending=false`
* `GET /api/hotel/{id}`
* `POST /api/hotel`, `PUT /api/hotel/{id}`, `DELETE /api/hotel/{id}` — `[Authorize(Roles = "Admin")]`

**Rooms (`api/room`):**
* `GET /api/room?page=1&pageSize=20&sortBy=price&hotelId=1`
* `GET /api/room/{id}`
* `POST /api/room`, `PUT /api/room/{id}`, `DELETE /api/room/{id}` — `[Authorize(Roles = "Admin")]`

**Guests (`api/guest`, `[Authorize]`):**
* `GET /api/guest?page=1&pageSize=20&sortBy=surname`
* `GET /api/guest/{id}`
* `POST /api/guest`, `PUT /api/guest/{id}`, `DELETE /api/guest/{id}`

**Bookings (`api/booking`, `[Authorize]`):**
* `GET /api/booking?page=1&pageSize=20&roomId=1&guestId=1`
* `GET /api/booking/{id}`
* `POST /api/booking` (проверка пересечения дат)
* `PUT /api/booking/{id}` (проверка пересечения дат, исключая текущую бронь)
* `DELETE /api/booking/{id}`

**Health:**
* `GET /health` — статус приложения и подключения к БД.

## Запуск проекта

### Локально
```bash
dotnet run --project BookingApp.API
```
Swagger UI: `http://localhost:5291/swagger`  
Health: `http://localhost:5291/health`  
При старте автоматически применяются миграции и создаётся администратор: `admin@bookingapp.local` / `Admin123!`.

### Через Docker Compose
```bash
docker compose up -d --build
```
Поднимает `BookingApp.API` на порту `8080` и `SQL Server 2022` на `1433`. При старте API автоматически применяет миграции (`MigrateAsync`) и создаёт администратора.

Проверка: `http://localhost:8080/health` и `http://localhost:8080/swagger`.

Остановить: `docker compose down`.

### Тесты
```bash
dotnet test
```

## CI/CD

Настроен GitHub Actions workflow (`.github/workflows/ci.yml`): при `push` и `pull_request` в `main` выполняются `dotnet restore`, `dotnet build -c Release` и `dotnet test -c Release` (прогон всех 146 тестов: 114 юнит + 32 интеграционных).

## Используемые паттерны и подходы

* **SOLID Principles:**
  * *Single Responsibility:* Тонкие контроллеры, сервисы с бизнес-логикой, отдельные классы валидаторов, фильтров, middleware и инфраструктуры (`PasswordHasher`, `JwtProvider`).
  * *Open/Closed & Interface Segregation:* Узкие интерфейсы (`IAuthService`, `IPasswordHasher`, `IJwtProvider`) позволяют менять реализации и подменять их моками.
  * *Dependency Inversion:* Зависимость от абстракций через DI-контейнер.
* **Service Layer:** Вся бизнес-логика инкапсулирована в сервисах.
* **Data Transfer Object (DTO):** Неизменяемые `record`/DTO для изоляции домена от контракта API и защиты от Over-Posting. Обёртка `PagedResult<T>`.
* **Action Filter & Middleware:** Глобальная валидация DTO (`ValidationFilter`) и централизованная обработка исключений (`ExceptionHandlingMiddleware`).
* **Mock Object (Moq):** Изоляция юнит-тестов сервисов и контроллеров, проверка взаимодействий (`Setup`/`Verify`/`Times.Never`).
* **Unit of Work (EF Core):** `AppDbContext` накапливает изменения и сохраняет их в `SaveChangesAsync()`.
* **Integration Testing (`WebApplicationFactory`):** Сквозная проверка пайплайна ASP.NET Core с подменой провайдера БД на InMemory.
