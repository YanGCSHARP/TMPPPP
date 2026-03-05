# 🏨 MyHotel — Hotel Reservation System

> **Курсовая работа** · Full-stack приложение для бронирования отелей  
> .NET 8 · Clean Architecture · 15 паттернов GoF · Next.js 14 · PostgreSQL

---

## 📋 Содержание

- [Обзор проекта](#-обзор-проекта)
- [Технологический стек](#-технологический-стек)
- [Архитектура](#-архитектура)
- [Паттерны GoF](#-паттерны-gof)
- [Структура проекта](#-структура-проекта)
- [API эндпоинты](#-api-эндпоинты)
- [Установка и запуск](#-установка-и-запуск)
- [Переменные окружения](#-переменные-окружения)

---

## 🌟 Обзор проекта

**MyHotel** — система онлайн-бронирования отелей, демонстрирующая применение **15 паттернов проектирования GoF** в реальном production-приложении.

### Возможности

| Раздел | Функциональность |
|--------|-----------------|
| 🔍 Поиск | Фильтрация отелей по городу, стране, датам, гостям |
| 🏠 Детали | Просмотр номеров, фотографий, рейтинга, отзывов |
| 📅 Бронирование | Выбор дат, типа оплаты, дополнительных услуг |
| 🛒 Корзина | Накопление бронирований перед оплатой |
| 👤 Профиль | Управление аккаунтом, смена пароля |
| ⭐ Отзывы | Оставить/просмотреть отзывы с рейтингом |
| 🔁 Повтор | Клонирование бронирования (Prototype) |
| ⚙️ Админ | Полная панель управления с dark UI |

---

## 🛠 Технологический стек

### Backend

| Технология | Версия | Назначение |
|-----------|--------|-----------|
| .NET | 8.0 | Платформа |
| ASP.NET Core | 8.0 | REST API |
| Entity Framework Core | 8.0 | ORM |
| PostgreSQL | 16+ | База данных |
| JWT Bearer | — | Аутентификация |
| Swagger / OpenAPI | — | Документация API |

### Frontend

| Технология | Версия | Назначение |
|-----------|--------|-----------|
| Next.js | 14 (App Router) | React фреймворк |
| TypeScript | 5.x | Типизация |
| Tailwind CSS | 3.x | Стили (darkMode: class) |
| React Context | — | Глобальное состояние |

---

## 🏗 Архитектура

```
MyHotel (Clean Architecture)
├── MyHotel.Domain          # Сущности, интерфейсы, паттерны, VO
├── MyHotel.Application     # Use cases, DTO, сервисы
├── MyHotel.Infrastructure  # EF Core, репозитории, реализации
└── MyHotel.Api             # Controllers, DI, Program.cs

frontend/                   # Next.js 14 App Router
├── app/                    # Страницы (hotels, bookings, admin, ...)
├── components/             # Header, AppButton, StarRating, Toast
└── lib/                    # API client, contexts, UI Factory
```

### Слои Clean Architecture

```
┌────────────────────────────┐
│        MyHotel.Api         │  ← Controllers, Program.cs
├────────────────────────────┤
│    MyHotel.Application     │  ← Services, DTOs, Interfaces
├────────────────────────────┤
│      MyHotel.Domain        │  ← Entities, Repositories, Patterns
├────────────────────────────┤
│  MyHotel.Infrastructure    │  ← EF Core, PostgreSQL, Implementations
└────────────────────────────┘
```

---

## 🎨 Паттерны GoF

Все 15 паттернов Gang of Four встроены в реальные бизнес-потоки приложения.

### Порождающие (Creational)

| # | Паттерн | Где применяется |
|---|---------|----------------|
| 1 | **Singleton** | `HotelConfigurationManager` — единственный экземпляр конфигурации отеля (налог, валюта, часовой пояс) |
| 2 | **Factory Method** | `BookingCommandFactory` — создание команд CheckIn / CheckOut / Cancel / Modify |
| 3 | **Abstract Factory** | `LuxuryRoomFactory` / `BudgetRoomFactory` — семейство: Room + PricingPolicy + CancellationPolicy |
| 4 | **Builder + Director** | `BookingBuilder` + `BookingDirector` — пошаговое построение объекта бронирования |
| 5 | **Prototype** | `BookingPrototypeRegistry` — клонирование подтверждённых бронирований на новые даты |

### Структурные (Structural)

| # | Паттерн | Где применяется |
|---|---------|----------------|
| 6 | **Facade** | `BookingFacade` — единая точка входа для создания бронирования |
| 7 | **Adapter** | `PaymentGatewayAdapter` — адаптирует внешний PGW к `IPaymentProcessor` |
| 8 | **Decorator** | `PricingDecorator` цепочка: Base → Tax → Seasonal → LoyaltyDiscount |
| 9 | **Composite** | `RoomPackageComponent` — дерево: пакет → номера + услуги с рекурсивной ценой |
| 10 | **Proxy** | `CachedAvailabilityProxy` — кэширует проверку доступности номеров |

### Поведенческие (Behavioral)

| # | Паттерн | Где применяется |
|---|---------|----------------|
| 11 | **Strategy** | `PricingStrategy` — взаимозаменяемые алгоритмы: Standard / Peak / Discount |
| 12 | **Observer** | `BookingEventPublisher` — уведомления при смене статуса (email, аналитика) |
| 13 | **Command** | `BookingCommandInvoker` — CheckInCommand, CheckOutCommand, CancelCommand с Undo |
| 14 | **State** | `BookingStateMachine` — New → PendingPayment → Confirmed → CheckedIn → CheckedOut |
| 15 | **Template Method** | `BookingProcessTemplate` — алгоритм бронирования с переопределяемыми шагами |

### Frontend (UI паттерны)

| Паттерн | Реализация |
|---------|-----------|
| **Abstract Factory** | `IThemeFactory` → `LightThemeFactory` / `DarkThemeFactory` — темы для публичного сайта и админ-панели |
| **Factory Method** | `ButtonFactory` → `SubmitButtonFactory`, `CancelButtonFactory`, `DangerButtonFactory`, ... |

---

## 📁 Структура проекта

```
CURSOVAEA/
├── src/
│   ├── MyHotel.Api/
│   │   └── Controllers/
│   │       ├── AuthController.cs
│   │       ├── HotelsController.cs
│   │       ├── BookingsController.cs
│   │       ├── ReviewsController.cs
│   │       ├── UsersController.cs
│   │       ├── AdminHotelsController.cs     ← CRUD отелей
│   │       ├── AdminRoomsController.cs      ← AbstractFactory + Composite
│   │       ├── AdminBookingsController.cs   ← State + Command + Prototype
│   │       ├── AdminConfigController.cs     ← Singleton
│   │       └── AdminPricingController.cs    ← Decorator + Proxy
│   │
│   ├── MyHotel.Domain/
│   │   ├── Entities/          # Hotel, Room, Booking, Customer, User, Review
│   │   ├── Builders/          # BookingBuilder, BookingDirector
│   │   ├── Composite/         # RoomPackageComponent
│   │   ├── Factories/         # IRoomFactory, LuxuryRoomFactory, BudgetRoomFactory
│   │   ├── Prototypes/        # BookingPrototypeRegistry
│   │   ├── Singleton/         # HotelConfigurationManager
│   │   ├── States/            # BookingStateMachine
│   │   ├── Repositories/      # Интерфейсы репозиториев
│   │   └── ValueObjects/      # Money, DateRange
│   │
│   ├── MyHotel.Application/
│   │   ├── DTOs/              # Request/Response DTO
│   │   ├── Interfaces/        # Сервисные интерфейсы
│   │   └── Services/          # Бизнес-логика
│   │
│   └── MyHotel.Infrastructure/
│       ├── Persistence/       # AppDbContext, EF конфигурации
│       └── Repositories/      # Реализации репозиториев
│
└── frontend/
    ├── app/
    │   ├── hotels/            # Поиск и детали отелей
    │   ├── bookings/          # Мои бронирования
    │   ├── cart/              # Корзина
    │   ├── profile/           # Профиль пользователя
    │   ├── auth/              # Login / Register
    │   └── admin/             # Панель администратора
    │       ├── page.tsx       # Dashboard
    │       ├── hotels/        # CRUD отелей
    │       ├── rooms/         # AbstractFactory + Composite
    │       ├── bookings/      # State + Command
    │       ├── config/        # Singleton
    │       └── pricing/       # Decorator + Proxy
    │
    ├── components/
    │   ├── Header.tsx         # Навигация + theme toggle + cart badge
    │   ├── AppButton.tsx      # Универсальная кнопка (Factory Method)
    │   ├── StarRating.tsx
    │   └── Toast.tsx
    │
    └── lib/
        ├── api.ts             # Typed API client (все эндпоинты)
        ├── types.ts           # TypeScript типы
        ├── auth-context.tsx   # AuthProvider + useAuth
        ├── cart-context.tsx   # CartProvider + useCart
        ├── theme-context.tsx  # ThemeProvider + toggleTheme (light/dark)
        └── ui-factory/
            ├── ThemeFactory.ts        # IThemeFactory interface
            ├── LightThemeFactory.ts   # Публичный сайт
            ├── DarkThemeFactory.ts    # Админ-панель
            ├── ButtonFactory.ts       # Factory Method
            └── ThemeContext.tsx       # React context для фабрики
```

---

## 🌐 API эндпоинты

### Public

| Метод | Путь | Описание |
|-------|------|----------|
| `POST` | `/api/auth/register` | Регистрация |
| `POST` | `/api/auth/login` | Вход (возвращает JWT) |
| `GET` | `/api/hotels/search` | Поиск отелей |
| `GET` | `/api/hotels/{id}` | Детали отеля |
| `GET` | `/api/hotels/{id}/reviews` | Отзывы |

### Авторизованные (Bearer JWT)

| Метод | Путь | Описание |
|-------|------|----------|
| `GET` | `/api/bookings/my` | Мои бронирования |
| `POST` | `/api/bookings` | Создать бронирование |
| `POST` | `/api/bookings/{id}/cancel` | Отменить |
| `POST` | `/api/bookings/{id}/modify-dates` | Изменить даты |
| `POST` | `/api/bookings/{id}/repeat` | Клонировать (Prototype) |
| `POST` | `/api/bookings/undo` | Отменить последнее действие (Command) |
| `POST` | `/api/hotels/{id}/reviews` | Оставить отзыв |
| `GET` | `/api/users/me` | Профиль |

### Admin (Roles = "Admin")

| Метод | Путь | Паттерн |
|-------|------|---------|
| `GET/POST` | `/api/admin/hotels` | CRUD отелей |
| `DELETE` | `/api/admin/hotels/{id}` | Удаление |
| `POST` | `/api/admin/rooms/create` | Abstract Factory |
| `POST` | `/api/admin/rooms/package` | Composite |
| `GET` | `/api/admin/config` | Singleton |
| `PUT` | `/api/admin/config` | Обновление конфига |
| `GET` | `/api/admin/pricing/preview/{bookingId}` | Decorator chain |
| `POST` | `/api/admin/pricing/clear-cache` | Proxy |
| `GET` | `/api/admin/bookings` | Все бронирования |
| `POST` | `/api/admin/bookings/{id}/check-in` | State: Confirmed → CheckedIn |
| `POST` | `/api/admin/bookings/{id}/check-out` | State: CheckedIn → CheckedOut |
| `POST` | `/api/admin/bookings/{id}/force-cancel` | State + Command |
| `POST` | `/api/admin/bookings/undo` | Command Undo |
| `GET` | `/api/admin/bookings/prototypes` | Prototype Registry |

---

## 🚀 Установка и запуск

### Требования

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js 18+](https://nodejs.org/)
- [PostgreSQL 16+](https://www.postgresql.org/)

### 1. Клонирование

```bash
git clone <repo-url>
cd CURSOVAEA
```

### 2. База данных

Создайте PostgreSQL базу данных и задайте строку подключения в `appsettings.Development.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=myhotel;Username=postgres;Password=yourpassword"
  }
}
```

### 3. Backend

```bash
cd src/MyHotel.Api

# Применить миграции
dotnet ef database update

# Запустить API
dotnet run
```

API доступен по адресу: **http://localhost:5000**  
Swagger UI: **http://localhost:5000/swagger**

### 4. Frontend

```bash
cd frontend

# Установить зависимости
npm install

# Создать .env.local
echo "NEXT_PUBLIC_API_BASE_URL=http://localhost:5000" > .env.local

# Запустить dev-сервер
npm run dev
```

Приложение доступно по адресу: **http://localhost:3000**

---

## ⚙️ Переменные окружения

### Backend (`appsettings.json`)

| Ключ | Описание |
|------|----------|
| `ConnectionStrings:DefaultConnection` | PostgreSQL строка подключения |
| `Jwt:Key` | Секретный ключ для JWT (мин. 32 символа) |
| `Jwt:Issuer` | Издатель токена |
| `Jwt:Audience` | Аудитория токена |
| `Jwt:ExpirationMinutes` | Время жизни токена (минуты) |

### Frontend (`.env.local`)

| Ключ | Описание |
|------|----------|
| `NEXT_PUBLIC_API_BASE_URL` | URL бэкенда (http://localhost:5000) |

---

## 🎓 Паттерны в действии — Quick Reference

```
Создание бронирования:
  Builder → Facade → Strategy (pricing) → Decorator (налоги/скидки)
           ↓
       Observer (уведомления)
           ↓
       State Machine (New → PendingPayment → Confirmed)

Проверка доступности:
  Proxy (кэш) → Repository → PostgreSQL

Чек-ин / Чек-аут:
  Factory Method (команда) → Command Invoker → State (Confirmed → CheckedIn)

Повтор бронирования:
  Prototype Registry → Clone → Builder → Facade

Создание номера (Admin):
  Abstract Factory (Luxury / Budget) → Room + PricingPolicy + CancellationPolicy

UI темы:
  Abstract Factory → LightThemeFactory (сайт) / DarkThemeFactory (admin)
  Factory Method  → ButtonFactory → конкретные кнопки
```

---

<div align="center">

**MyHotel** · Курсовая работа · .NET 8 + Next.js 14 · 15 паттернов GoF

</div>
