# ShopApp — Система управления товарами интернет-магазина

**Практическое задание №6 | Программирование корпоративных систем**  
 | 2 семестр 2025-2026

---

## Технологии

| Компонент | Технология |
|-----------|-----------|
| Клиент | Blazor WebAssembly (.NET 8) |
| Сервер | ASP.NET Core Web API (.NET 8) |
| База данных | SQLite через Entity Framework Core 8 |
| ORM | Entity Framework Core 8.0 |

---

## Структура решения

```
ShopApp/
├── ShopApp.sln                      # Solution файл
├── NuGet.config                     # Конфигурация NuGet источника
│
├── BlazorServer/                    # ASP.NET Core Web API (порт 5000)
│   ├── Controllers/
│   │   └── ProductsController.cs   # CRUD API: GET/POST/PUT/DELETE /api/products
│   ├── Data/
│   │   └── AppDbContext.cs         # EF Core DbContext с seed-данными
│   ├── Models/
│   │   └── Product.cs              # Модель товара
│   ├── Program.cs                   # Регистрация сервисов, CORS, middleware
│   └── appsettings.json             # URL: http://localhost:5000
│
└── BlazorClient/                    # Blazor WebAssembly (порт 5001)
    ├── Pages/
    │   └── Products.razor           # Главная страница управления товарами
    ├── Shared/
    │   ├── ProductForm.razor        # Форма добавления/редактирования
    │   └── ConfirmDialog.razor      # Диалог подтверждения удаления
    ├── Services/
    │   ├── ProductService.cs        # HTTP-клиент для API (все 4 метода)
    │   └── ThemeService.cs          # Управление светлой/тёмной темой
    ├── Models/
    │   └── Product.cs               # Клиентская модель
    ├── Layout/
    │   └── MainLayout.razor         # Шапка + навигация + переключатель темы
    └── wwwroot/
        ├── index.html
        └── css/app.css              # Все стили: таблица, формы, темы, анимации
```

---

## Запуск проекта

### 1. Требования
- [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
- Доступ к интернету (для первого `dotnet restore`)

### 2. Восстановить зависимости

```bash
cd ShopApp
dotnet restore
```

### 3. Запустить сервер (терминал 1)

```bash
cd BlazorServer
dotnet run
```

Сервер запустится на **http://localhost:5000**  
Swagger UI доступен по адресу: http://localhost:5000/swagger

> SQLite база данных `shop.db` создаётся автоматически в папке `BlazorServer/` при первом запуске. Seed-данные (5 товаров) добавляются автоматически.

### 4. Запустить клиент (терминал 2)

```bash
cd BlazorClient
dotnet run
```

Клиент запустится на **http://localhost:5001**

---

## API Endpoints

| Метод | URL | Описание |
|-------|-----|----------|
| `GET` | `/api/products` | Получить список всех товаров |
| `GET` | `/api/products/{id}` | Получить товар по ID |
| `POST` | `/api/products` | Добавить новый товар |
| `PUT` | `/api/products/{id}` | Обновить существующий товар |
| `DELETE` | `/api/products/{id}` | Удалить товар |

### Пример JSON-тела для POST/PUT

```json
{
  "name": "Ноутбук ASUS VivoBook",
  "description": "15.6\", AMD Ryzen 5, 8GB RAM",
  "price": 49990.00,
  "stock": 7,
  "category": "Электроника"
}
```

---

## Модель Product

```csharp
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }         // Название
    public string Description { get; set; }  // Описание
    public decimal Price { get; set; }        // Цена (₽)
    public int Stock { get; set; }            // Количество на складе
    public string Category { get; set; }      // Категория
    public DateTime CreatedAt { get; set; }   // Дата создания (auto)
}
```

---

## Функциональность клиента

### Страница товаров (`/`)
- Таблица всех товаров с колонками: ID, название, категория, описание, цена, остаток
- Статистика: всего товаров / в наличии / нет в наличии
- Визуальное выделение товаров с нулевым остатком
- Спиннер при загрузке; пустое состояние если товаров нет

### Добавление товара
- Кнопка «+ Добавить товар» открывает модальную форму
- Поля: название, категория (выпадающий список), описание, цена, количество
- Валидация обязательных полей на стороне клиента
- После сохранения — всплывающее уведомление об успехе/ошибке

### Редактирование товара
- Кнопка ✏️ рядом с каждым товаром
- Открывается та же форма, но с заполненными данными
- Изменения сохраняются через `PUT /api/products/{id}`

### Удаление товара
- Кнопка 🗑️ рядом с каждым товаром
- Открывается диалог подтверждения с именем товара
- Удаление выполняется через `DELETE /api/products/{id}`
- Без подтверждения — удаление не происходит

### Переключение темы
- Кнопка 🌙/☀️ в правом углу шапки
- Переключает между светлой и тёмной темой
- Тема применяется мгновенно через CSS-переменные

---

## Зависимости (NuGet)

**BlazorServer:**
```xml
<PackageReference Include="Microsoft.EntityFrameworkCore.Sqlite" Version="8.0.0" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="8.0.0" />
<PackageReference Include="Swashbuckle.AspNetCore" Version="6.6.2" />
```

**BlazorClient:**
```xml
<PackageReference Include="Microsoft.AspNetCore.Components.WebAssembly" Version="8.0.26" />
<PackageReference Include="Microsoft.AspNetCore.Components.WebAssembly.DevServer" Version="8.0.26" />
```
