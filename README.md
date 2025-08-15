# Multi-Channel Notifications Sample

Універсальний каркас для багатоканальних повідомлень, побудований з використанням **Hexagonal Architecture** (Ports & Adapters) та принципів **Domain-Driven Design (DDD)**.

## 🏗️ Архітектура

Проєкт організований за принципами Hexagonal Architecture з чіткою структурою шарів:

```
├── MultiChannelNotificationsSample.Api          # Presentation Layer (Minimal API)
├── MultiChannelNotificationsSample.Application # Application Layer (Use Cases, CQRS)
├── MultiChannelNotificationsSample.Domain      # Domain Layer (Entities, Value Objects, Events)
└── MultiChannelNotificationsSample.Infrastructure # Infrastructure Layer (Persistence, External Services)
```

### 🎯 Основні принципи

- **Hexagonal Architecture**: Ізоляція бізнес-логіки від зовнішніх залежностей
- **Domain-Driven Design**: Моделювання складної бізнес-логіки
- **CQRS**: Розділення команд та запитів
- **Clean Architecture**: Залежності спрямовані всередину
- **Dependency Inversion**: Використання абстракцій замість конкретних реалізацій

## 📦 Структура проєктів

### Domain Layer
- **Entities**: Основні бізнес-об'єкти (`Notification`)
- **Value Objects**: Незмінні об'єкти-значення (`NotificationId`, `Recipient`)
- **Aggregate Roots**: Кореневі агрегати для забезпечення консистентності
- **Domain Events**: Події, що відбуваються в домені
- **Repository Interfaces**: Абстракції для доступу до даних

### Application Layer
- **Commands & Queries**: CQRS паттерн для операцій
- **Handlers**: Обробники команд та запитів
- **DTOs**: Об'єкти передачі даних
- **Ports**: Інтерфейси для зовнішніх сервісів
- **Application Services**: Координація бізнес-операцій

### Infrastructure Layer
- **Persistence**: Entity Framework конфігурації та репозиторії
- **Adapters**: Реалізації зовнішніх сервісів (Email, SMS)
- **External Services**: Інтеграції з третіми сторонами

### API Layer
- **Minimal API**: Легкі HTTP endpoints
- **Dependency Injection**: Налаштування контейнера залежностей
- **Swagger**: Автоматична документація API

## 🚀 Швидкий старт

### Передумови
- .NET 8.0 SDK
- IDE (Visual Studio, Rider, VS Code)

### Запуск проєкту

1. **Клонування репозиторію**
   ```bash
   git clone <repository-url>
   cd MultiChannelNotificationsSample
   ```

2. **Відновлення пакетів**
   ```bash
   dotnet restore
   ```

3. **Запуск API**
   ```bash
   dotnet run --project MultiChannelNotificationsSample.Api
   ```

4. **Відкрити Swagger UI**
   ```
   https://localhost:7000 (або http://localhost:5000)
   ```

## 📋 API Endpoints

### Повідомлення

- `GET /api/notifications` - Отримати всі повідомлення
- `GET /api/notifications/{id}` - Отримати повідомлення за ID
- `POST /api/notifications` - Створити нове повідомлення
- `POST /api/notifications/send-pending` - Відправити всі повідомлення, що очікують
- `GET /api/notifications/statistics` - Отримати статистику повідомлень

### Приклад створення повідомлення

```json
POST /api/notifications
{
  "title": "Вітаємо!",
  "content": "Ласкаво просимо до нашої системи повідомлень",
  "recipientEmail": "user@example.com",
  "recipientName": "Іван Петренко",
  "recipientPhoneNumber": "+380501234567"
}
```

## 🔧 Технології

- **.NET 8**: Основна платформа
- **Minimal API**: Легкі HTTP endpoints
- **Entity Framework Core**: ORM для роботи з базою даних
- **MediatR**: Реалізація паттерну Mediator для CQRS
- **FluentValidation**: Валідація вхідних даних
- **Swagger/OpenAPI**: Документація API
- **In-Memory Database**: Для демонстрації (легко замінити на SQL Server/PostgreSQL)

## 🏛️ Паттерни та принципи

### Domain-Driven Design
- **Aggregate Root**: `Notification` як кореневий агрегат
- **Value Objects**: `NotificationId`, `Recipient` для типобезпеки
- **Domain Events**: Для реакції на зміни в домені
- **Repository Pattern**: Абстракція доступу до даних

### CQRS (Command Query Responsibility Segregation)
- **Commands**: Операції зміни стану (`CreateNotificationCommand`)
- **Queries**: Операції читання (`GetNotificationByIdQuery`)
- **Handlers**: Окремі обробники для команд та запитів

### Hexagonal Architecture
- **Ports**: Інтерфейси для зовнішніх залежностей
- **Adapters**: Конкретні реалізації портів
- **Application Core**: Ізольована бізнес-логіка

## 🔄 Розширення системи

### Додавання нового каналу повідомлень

1. Створити новий порт в `Application/Ports/`
2. Реалізувати адаптер в `Infrastructure/Adapters/`
3. Зареєструвати в `Infrastructure/DependencyInjection.cs`

### Додавання нової функціональності

1. Створити нову команду/запит в `Application/Features/`
2. Реалізувати обробник
3. Додати endpoint в `Api/Endpoints/`

## 🧪 Тестування

Структура підготовлена для різних типів тестів:

- **Unit Tests**: Тестування доменної логіки
- **Integration Tests**: Тестування взаємодії між шарами
- **API Tests**: Тестування HTTP endpoints

## 📝 Ліцензія

Цей проєкт є навчальним прикладом та може використовуватися вільно.

## 🤝 Внесок

Вітаються пропозиції покращень та виправлення помилок через Pull Requests.
