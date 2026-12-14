# BookingApp API

RESTful API сервис для системы управления отелями и бронированиями. 
Проект разрабатывается с упором на слоистую архитектуру (Layered Architecture), принципы DDD (Domain-Driven Design), строгую инкапсуляцию бизнес-логики и production-практики (.NET 11).

## Стек технологий

* **Язык:** C# (.NET 11)
* **Фреймворк:** ASP.NET Core Web API
* **База данных:** MS SQL Server (LocalDB) + Entity Framework Core (Code-First)
* **Безопасность:** JWT Bearer Authentication, BCrypt (хеширование паролей)
* **Логирование и диагностика:** Serilog (Console + rolling File sink), глобальный Exception Handling Middleware
* **Документация API:** Swashbuckle / Swagger UI (OpenAPI 3.0), JWT Authorize, XML-комментарии
* **Архитектура:** Layered Architecture, Dependency Injection (DI), DTO, SOLID, KISS, DRY, YAGNI
* **Тестирование:** xUnit v3, Moq, EF Core InMemory Database

## Структура решения (Solution)

Проект разделен на 4 независимых слоя:
1. `Domain` — сущности, перечисления, бизнес-правила (Rich Domain Model). Ни от кого не зависит.
2. `Infrastructure` — `AppDbContext`, миграции, настройки EF (Fluent API), сервисы аутентификации (`IPasswordHasher`, `IJwtProvider`, `JwtOptions`).
3. `BookingApp.API` — контроллеры, DTO, бизнес-логика (Services), DI, `Middleware/ExceptionHandlingMiddleware`, настройка Swagger и Serilog в `Program.cs`.
4. `BookingApp.Tests` — юнит-тесты сервисов и контроллеров (AAA, InMemory, Moq).

## Ключевые архитектурные решения

* **Разделение на слои:** Строгое разделение проекта на `Domain` (ядро), `Infrastructure` (работа с БД) и API (контроллеры и транспорт).
* **Богатая предметная область (Rich Domain Model):** Инкапсуляция (`private set`, `init`), защита инвариантов (Fail-Fast) в конструкторах и доменных методах (`room.Update(...)`).
* **Тонкие контроллеры:** Вся бизнес-логика вынесена в `Services` (`AuthService`, `BookingService` и т.д.). Контроллеры только принимают HTTP-запрос и возвращают статус-код.
* **Бизнес-правило бронирования:** Проверка пересечения дат в `BookingService.CreateBookingAsync` через `AnyAsync`:
  `request.CheckIn < b.CheckOut && b.CheckIn < request.CheckOut` с учетом `RoomId`. Граничный случай (`CheckOut == новый CheckIn`) разрешен.
* **Глобальная обработка ошибок:** `ExceptionHandlingMiddleware` перехватывает необработанные исключения, пишет их в лог, проверяет `Response.HasStarted` и возвращает `500` с JSON `{ "error": "..." }` вместо HTML-стектрейса.
* **Структурированное логирование:** Serilog с `UseSerilogRequestLogging()` логирует HTTP-запросы (метод, путь, статус, время) и ошибки в консоль и файл `logs/log-YYYYMMDD.txt`.
* **Документация и авторизация в UI:** Swagger UI доступен в Development по `/swagger`, поддерживает Bearer JWT через кнопку **Authorize**, описания эндпоинтов подтягиваются из XML-комментариев.
* **Тестируемость:** 50+ юнит-тестов (сервисы + контроллер). Внешние зависимости (`IPasswordHasher`, `IJwtProvider`, `IAuthService`) подменяются моками (`Moq`), БД — через EF Core InMemory.

## Текущий функционал (Endpoints)

Реализован полный CRUD для основных сущностей, аутентификация и бизнес-проверка пересечения дат. 
Ручное тестирование: файл `requests.http` или Swagger UI (`/swagger`).

**Authentication:**
* `POST /api/auth/register` — регистрация пользователя (пароль хешируется BCrypt).
* `POST /api/auth/login` — вход, возвращает `{ "token": "..." }`.

**Hotels (`[Authorize]` на POST/PUT/DELETE):**
* `GET /api/hotel`, `GET /api/hotel/{id}`
* `POST /api/hotel`, `PUT /api/hotel/{id}`, `DELETE /api/hotel/{id}`

**Rooms (`[Authorize]` на POST/PUT/DELETE):**
* `GET /api/room`, `GET /api/room/{id}`
* `POST /api/room`, `PUT /api/room/{id}`, `DELETE /api/room/{id}`

**Guests (`[Authorize]` на весь контроллер):**
* `GET /api/guest`, `GET /api/guest/{id}`
* `POST /api/guest`, `PUT /api/guest/{id}`, `DELETE /api/guest/{id}`

**Bookings (`[Authorize]` на весь контроллер):**
* `GET /api/booking`, `GET /api/booking/{id}`
* `POST /api/booking` (с проверкой пересечения дат)
* `PUT /api/booking/{id}`, `DELETE /api/booking/{id}`

## Используемые паттерны и подходы

* **SOLID Principles:**
  * *Single Responsibility:* Тонкие контроллеры, сервисы с бизнес-логикой, отдельные инфраструктурные классы (`PasswordHasher`, `JwtProvider`, `ExceptionHandlingMiddleware`).
  * *Dependency Inversion:* Зависимость от абстракций (`IAuthService`, `IPasswordHasher`, `IJwtProvider`) через DI-контейнер.
  * *Interface Segregation & Open/Closed:* Узкие интерфейсы позволяют подменять реализации (например, BCrypt на Argon2 или моки в тестах) без изменения кода сервисов.
* **Data Transfer Object (DTO):** Неизменяемые `record`/DTO (`required`, `init`) для изоляции доменных сущностей от внешнего контракта и защиты от Over-Posting. Типизированный `LoginResponseDto` вместо анонимных объектов.
* **Global Exception Handling Middleware:** Централизованная обработка ошибок и преобразование исключений в единый JSON-формат.
* **Structured Logging (Serilog):** Структурированные логи запросов, SQL и исключений с ротацией по дням.
* **Mock Object (Moq):** Изоляция юнит-тестов контроллеров (`IAuthService`) и `AuthService` (`IPasswordHasher`, `IJwtProvider`), проверка взаимодействий через `Setup`/`Verify`/`Times.Never`.
* **Unit of Work (EF Core):** `AppDbContext` накапливает изменения и сохраняет их единым пакетом в `SaveChangesAsync()`.
