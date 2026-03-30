# Домашнє завдання: Розширення архітектури Data Mapper

## Мета

Закріпити навички побудови архітектури за патернами Мартіна Фаулера (Data Mapper, Repository, DAO) шляхом створення нової сутності для MS SQL Server.

## Приклад (зразок для наслідування)

У проекті реалізовано роботу з таблицею `Products`. Архітектура:

```
Products (таблиця БД)
    ↓
Domain/Product.cs        ← Доменна модель (C# клас)
    ↓
Mappers/ProductMapper.cs  ← Мапер (перетворення DataReader ↔ Об'єкт)
    ↓
SqlStrategy/SqliteDialect.cs ← SQL-стратегія (генерація SQL-команд)
    ↓
Ado/AdoProductRepository.cs  ← Репозиторій (ADO.NET)
```

## Завдання

### 1. Створити таблицю Orders в MS SQL Server

```sql
CREATE TABLE Orders (
    Id NVARCHAR(36) PRIMARY KEY,
    CustomerName NVARCHAR(100) NOT NULL,
    TotalAmount DECIMAL(10,2) NOT NULL,
    OrderDate DATETIME NOT NULL,
    Status NVARCHAR(20) NOT NULL
);
```

### 2. Створити доменну модель

Створити файл `Domain/Order.cs` за аналогією з `Product.cs`:

- Властивості: `Id`, `CustomerName`, `TotalAmount`, `OrderDate`, `Status`
- Конструктор з параметрами
- Інтерфейс `IEntity` для Id

### 3. Створити Mapper

Створити файл `Mappers/OrderMapper.cs` за аналогією з `ProductMapper.cs`:

- Реалізувати інтерфейс `IMapper<Order>`
- Метод `FromReader(IDataReader)` для маппінгу з БД

### 4. Створити MS SQL Strategy

Створити файл `SqlStrategy/MsSqlDialect.cs`:

- Реалізувати інтерфейс `ISqlDialect`
- Налаштувати ім'я таблиці `Orders`
- Вказати колонки: `Id`, `CustomerName`, `TotalAmount`, `OrderDate`, `Status`
- Префікс параметрів: `@` (як у SQLite)
- Реалізувати методи: `BuildSelectByStatusCommand`, `BuildSelectByCustomerCommand`

### 5. Створити Repository

Створити файл `Ado/AdoOrderRepository.cs`:

- Успадкувати від `AdoRepository<Order>`
- Реалізувати інтерфейс `IOrderRepository` (створити також)
- Додати методи: `FindByStatus(string status)`, `FindByCustomer(string customerName)`

### 6. Підключити в Program.cs

У `Program.cs` додати:

- Підключення бібліотеки `Microsoft.Data.SqlClient`
- Створення `SqlClientFactory`
- Підключення до MS SQL Server (рядок підключення)
- Ініціалізація `MsSqlDialect` для Orders
- Ініціалізація `AdoOrderRepository`
- Демонстрація роботи (CRUD операції)

## Вимоги до виконання

1. Дотримуватися іменування як у прикладі
2. Використовувати той самий патерн архітектури
3. Запустити проект і перевірити роботу
4. Код має компілюватися без помилок

## Підказки

- Дивіться аналогічні файли для Products як зразок
- MS SQL Server використовує той самий синтаксис параметрів `@` що й SQLite
- Для роботи з MS SQL додайте пакет `Microsoft.Data.SqlClient` через NuGet
