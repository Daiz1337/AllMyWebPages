# SushiRest — сайт ресторана

SushiRest — веб-приложение ресторана на ASP.NET Core Razor Pages. На главной странице выводится меню из MySQL, разделённое на категории, работает корзина на JavaScript, а форма регистрации сохраняет контактные данные пользователя в базу.

## Возможности

- **Меню из базы данных:** товары раскладываются по категориям `popular`, `hot`, `sushi` и `drinks`. На страницу попадают только позиции с `Stock > 0`.
- **Карточки товаров:** изображение, название, описание, цена и кнопки управления количеством.
- **Корзина:** выдвижная панель, счётчик позиций и общая сумма в шапке. Можно добавить товар, изменить количество кнопками «+» и «−», удалить позицию и очистить корзину.
- **Проверка остатков:** количество в корзине ограничено полем `Stock`, при превышении выводится предупреждение.
- **Регистрация:** форма с именем, e-mail и телефоном. После отправки запись добавляется в таблицу `users`, пользователь перенаправляется на главную страницу.
- **Оформление страницы:** фиксированная шапка, которая уменьшается при прокрутке, плавная прокрутка к разделам меню, фирменный логотип шрифтом Cuneiform, отдельные стили для страницы регистрации.
- **Служебные страницы:** `/Privacy` содержит заглушку «Об авторе», `/Error` — стандартная страница ошибки Razor Pages.

## Стек

- C#, .NET 10
- ASP.NET Core Razor Pages
- Entity Framework Core 6.0.36
- Pomelo.EntityFrameworkCore.MySql 6.0.3
- MySQL (база `sushi_db`)
- HTML, CSS, JavaScript
- Bootstrap и jQuery из `wwwroot/lib` (подключены в общем layout)

## Архитектура

Проект построен как монолит на Razor Pages.

- `Program.cs` регистрирует `AppDbContext` с провайдером Pomelo MySQL, Razor Pages, HTTPS-редирект, обработку исключений и HSTS для окружений, отличных от Development, а также раздачу статических файлов.
- `Data/AppDbContext.cs` содержит два набора данных: `Products` и `Users`.
- `Models/Product.cs` и `Models/User.cs` описывают сущности. Для `Product` хранятся название, описание, цена, ссылка на изображение, категория и остаток; для `User` — имя, e-mail и телефон.
- `Pages/Index.cshtml.cs` в `OnGet` загружает из базы четыре списка товаров с фильтром по категории и остатку.
- Корзина реализована целиком на клиенте в inline-скрипте `Pages/Index.cshtml`. Массив `cart` хранится в памяти браузера, функции `addToCart`, `changeQty`, `removeFromCart`, `updateCart` и `toggleCart` пересчитывают количество и сумму. Серверная корзина и заказы отсутствуют.
- `Pages/Register.cshtml.cs` принимает POST-запрос, создаёт объект `User` и сохраняет его через EF Core.

## Структура проекта

```text
LogicC#/
├── Data/
│   └── AppDbContext.cs
├── Models/
│   ├── Product.cs
│   └── User.cs
├── Pages/
│   ├── Shared/
│   │   ├── _Layout.cshtml
│   │   ├── _Layout.cshtml.css
│   │   └── _ValidationScriptsPartial.cshtml
│   ├── Index.cshtml(.cs)
│   ├── Register.cshtml(.cs)
│   ├── Privacy.cshtml(.cs)
│   └── Error.cshtml(.cs)
├── wwwroot/
│   ├── css/Styles.css
│   ├── images/
│   ├── js/site.js
│   └── lib/
│       ├── bootstrap/
│       ├── jquery/
│       └── ...
├── appsettings.json
├── appsettings.Development.json
├── LogicC#.csproj
├── LogicC#.slnx
├── Program.cs
└── Properties/launchSettings.json
```

## Модель данных

### `products` — меню

- `Id` — первичный ключ, `INT AUTO_INCREMENT`
- `Name` — название, `VARCHAR(100)`
- `Description` — описание, `TEXT`
- `Price` — цена, `DECIMAL(10,2)`
- `ImageUrl` — путь к изображению, `VARCHAR(255)`
- `Category` — категория, `VARCHAR(50)`: `popular`, `hot`, `sushi`, `drinks`
- `Stock` — остаток на складе, `INT`

### `users` — зарегистрированные пользователи

- `Id` — первичный ключ, `INT AUTO_INCREMENT`
- `Name` — имя, `VARCHAR(100)`
- `Email` — e-mail, `VARCHAR(255)`, уникальный индекс
- `Phone` — телефон, `VARCHAR(20)`

Корзина и заказы в базе не хранятся. Связей между таблицами нет.

SQL-дамп `sushi_backup.sql` создаёт обе таблицы и содержит 20 товаров (по 5 в каждой категории) и одного тестового пользователя. Кодировка дампа — `utf8mb4_unicode_ci`. Файл расположен на уровень выше папки проекта: `../sushi_backup.sql` (в репозитории — `root/LogicC#/sushi_backup.sql`).

## Запуск

### Требования

- .NET SDK 10
- MySQL 8 или новее (дамп создан в MySQL 9.7.1)
- Клиент MySQL, MySQL Workbench или DBeaver

### Импорт базы данных

Создайте базу `sushi_db` и импортируйте дамп:

```bash
mysql -u root -p -e "CREATE DATABASE IF NOT EXISTS sushi_db CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;"
mysql -u root -p sushi_db < ..\sushi_backup.sql
```

В PowerShell перенаправление ввода не работает напрямую, поэтому вторую команду запустите через `cmd /c` или импортируйте дамп через графический клиент MySQL.

Дамп создан `mysqldump` с GTID. Если на другом сервере импорт останавливается на строке `SET @@GLOBAL.GTID_PURGED`, удалите эту строку из копии дампа и повторите импорт.

### Строка подключения

В текущей версии строка подключения задана константой в `Program.cs`:

```csharp
var connectionString = "server=localhost;port=3306;database=sushi_db;user=root;password=YOUR_PASSWORD;";
```

Замените `YOUR_PASSWORD` на пароль своего пользователя MySQL. Перед публикацией пароль лучше вынести из кода. Рекомендуемый вариант — хранить строку в `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "Default": "server=localhost;port=3306;database=sushi_db;user=root;password=YOUR_PASSWORD;"
  }
}
```

и читать её в `Program.cs`:

```csharp
var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("Строка подключения Default не задана.");
```

### Сборка и запуск

Из папки с `LogicC#.csproj` выполните:

```bash
dotnet restore
dotnet run
```

Профили запуска в `Properties/launchSettings.json`:

- HTTP: `http://localhost:5270`
- HTTPS: `https://localhost:7125`

Для запуска только по HTTP:

```bash
dotnet run --launch-profile http
```

### Проверка работы

1. Откройте главную страницу — товары должны загрузиться из базы по категориям.
2. Нажмите «В корзину», откройте панель корзины и измените количество. Счётчик и сумма должны пересчитаться, а превышение остатка — заблокироваться.
3. Перезагрузите страницу — корзина очистится, так как она не сохраняется.
4. Откройте `/Register`, заполните форму и убедитесь, что появилась новая запись в таблице `users`.

## Ограничения и направления развития

- Оформление заказа не реализовано: кнопка «Оформить заказ» ведёт на заглушку `/Privacy`. Нет таблиц заказов, состава заказа, оплаты и доставки.
- Корзина существует только в памяти JavaScript и сбрасывается при перезагрузке. Для сохранения нужен `localStorage` или серверная корзина.
- Регистрация не создаёт полноценный аккаунт: нет пароля, входа и выхода. Уникальность e-mail обеспечивает только ограничение в MySQL, в коде нет проверки и обработки ошибки дубликата.
- EF Core и Pomelo MySQL версий 6.x используются в проекте на `net10.0`; пакеты стоит обновить до актуальных версий.
- Строка подключения с паролем находится в исходном коде `Program.cs`, её нужно перенести в конфигурацию или user secrets.
- В `Pages/Index.cshtml` указан полный HTML-документ (`<!DOCTYPE html>`, `<head>`, `<body>`), но `_ViewStart.cshtml` подключает `_Layout.cshtml`, поэтому разметка вкладывается в общий шаблон. Нужно выбрать один вариант: задать `Layout = null` для главной или убрать из неё обёртку документа.
- Общий layout ссылается на отсутствующие `~/css/site.css` и `~/LogicC_.styles.css`. Стоит удалить лишние ссылки или добавить файлы.
- В `Styles.css` нет медиа-запросов, поэтому на узких экранах вёрстка не адаптируется.
- Часть путей к изображениям из дампа (`/images/ribs.jpg`, `/images/california.jpg`, `/images/maguro.jpg` и другие) не имеет файлов в `wwwroot/images`. Нужно добавить изображения или исправить ссылки.
- В проекте есть вложенная дублирующая папка `LogicC#/LogicC#` и файлы с суффиксом `(2)`. Перед публикацией копии стоит удалить.
- Корзинный JavaScript находится прямо в `Index.cshtml`; при развитии проекта его можно вынести в отдельный файл.
