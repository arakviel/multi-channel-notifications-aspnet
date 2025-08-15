# API Examples

Приклади використання Multi-Channel Notifications API.

## Базовий URL
```
http://localhost:5011
```

## Swagger UI
Відкрийте браузер та перейдіть за адресою: http://localhost:5011

## Приклади запитів

### 1. Створення повідомлення

**POST** `/api/notifications`

```json
{
  "title": "Вітаємо в системі!",
  "content": "Ласкаво просимо до нашої системи багатоканальних повідомлень. Тепер ви можете отримувати сповіщення через email та SMS.",
  "recipientEmail": "ivan.petrenko@example.com",
  "recipientName": "Іван Петренко",
  "recipientPhoneNumber": "+380501234567"
}
```

**Відповідь:**
```json
{
  "id": "123e4567-e89b-12d3-a456-426614174000",
  "title": "Вітаємо в системі!",
  "content": "Ласкаво просимо до нашої системи багатоканальних повідомлень...",
  "recipient": {
    "email": "ivan.petrenko@example.com",
    "name": "Іван Петренко",
    "phoneNumber": "+380501234567"
  },
  "status": "Pending",
  "createdAt": "2024-08-14T10:30:00Z",
  "sentAt": null
}
```

### 2. Отримання всіх повідомлень

**GET** `/api/notifications`

**Відповідь:**
```json
[
  {
    "id": "123e4567-e89b-12d3-a456-426614174000",
    "title": "Вітаємо в системі!",
    "content": "Ласкаво просимо до нашої системи...",
    "recipient": {
      "email": "ivan.petrenko@example.com",
      "name": "Іван Петренко",
      "phoneNumber": "+380501234567"
    },
    "status": "Pending",
    "createdAt": "2024-08-14T10:30:00Z",
    "sentAt": null
  }
]
```

### 3. Отримання повідомлення за ID

**GET** `/api/notifications/{id}`

Приклад: `GET /api/notifications/123e4567-e89b-12d3-a456-426614174000`

### 4. Відправлення всіх повідомлень, що очікують

**POST** `/api/notifications/send-pending`

**Відповідь:**
```json
{
  "message": "Відправлено 3 повідомлень",
  "sentCount": 3
}
```

### 5. Отримання статистики

**GET** `/api/notifications/statistics`

**Відповідь:**
```json
{
  "pendingCount": 2,
  "sentCount": 15,
  "failedCount": 1,
  "totalCount": 18
}
```

## Приклади з cURL

### Створення повідомлення
```bash
curl -X POST "http://localhost:5011/api/notifications" \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Тестове повідомлення",
    "content": "Це тестове повідомлення для перевірки API",
    "recipientEmail": "test@example.com",
    "recipientName": "Тестовий Користувач",
    "recipientPhoneNumber": "+380501234567"
  }'
```

### Отримання всіх повідомлень
```bash
curl -X GET "http://localhost:5011/api/notifications"
```

### Відправлення повідомлень
```bash
curl -X POST "http://localhost:5011/api/notifications/send-pending"
```

### Отримання статистики
```bash
curl -X GET "http://localhost:5011/api/notifications/statistics"
```

## Коди відповідей

- **200 OK** - Успішний запит
- **201 Created** - Ресурс успішно створено
- **400 Bad Request** - Некоректні дані запиту
- **404 Not Found** - Ресурс не знайдено
- **500 Internal Server Error** - Внутрішня помилка сервера

## Валідація

API використовує FluentValidation для перевірки вхідних даних:

- **Title**: Обов'язкове поле, максимум 200 символів
- **Content**: Обов'язкове поле, максимум 2000 символів
- **RecipientEmail**: Обов'язкове поле, валідний email формат
- **RecipientName**: Обов'язкове поле, максимум 100 символів
- **RecipientPhoneNumber**: Опціональне поле, валідний формат телефону

## Логування

API логує всі операції. У режимі розробки логи виводяться в консоль з рівнем Information.
