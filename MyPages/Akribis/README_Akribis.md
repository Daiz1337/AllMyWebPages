# Akribis — сайт медицинского центра

Akribis — веб-приложение частной клиники на ASP.NET Core Razor Pages. Сайт показывает услуги, врачей и новости, позволяет записаться на приём, зарегистрироваться и посмотреть свои заявки в личном кабинете. Данные хранятся в MySQL и доступны через Entity Framework Core.

## Возможности

- **Главная страница:** приветственный блок, четыре популярные услуги, три последние новости, акции, контактная информация и примерный прайс.
- **Услуги:** список всех услуг из базы с ценой и кнопкой записи. При переходе на запись выбранная услуга подставляется в форму.
- **Врачи:** карточки специалистов с именем, специальностью и стажем. Кнопка записи подставляет выбранного врача в форму.
- **Новости:** список новостей клиники, отсортированный по дате публикации.
- **Онлайн-запись:** форма с именем, телефоном, услугой, врачом и датой приёма. Обязательные поля проверяются на клиенте и сервере, заявка сохраняется в таблицу `appointments`.
- **Регистрация и вход:** регистрация с проверкой e-mail и пароля, хеширование пароля через BCrypt, автоматический вход после регистрации, вход по e-mail и паролю, выход из аккаунта.
- **Личный кабинет:** доступен только авторизованным пользователям. Показывает имя, e-mail, дату регистрации и до 10 последних заявок.
- **Интерфейс:** собственный `site.css`, шрифт Source Sans Pro, анимация появления секций через `IntersectionObserver`, меняющаяся шапка при прокрутке, выпадающее меню пользователя и кнопка возврата наверх.

## Стек

- C#, .NET 10
- ASP.NET Core Razor Pages
- Entity Framework Core 10.0.12
- Microting.EntityFrameworkCore.MySql 10.0.3
- MySQL
- Cookie Authentication
- BCrypt.Net-Next 4.2.0
- HTML, CSS, JavaScript

## Архитектура

Проект представляет собой монолит на Razor Pages. Каждая страница состоит из представления `.cshtml` и модели страницы `.cshtml.cs`. Модели страниц получают `AppDbContext` через встроенный механизм внедрения зависимостей и выполняют запросы к базе напрямую, без отдельного слоя репозиториев и сервисов.

Основные компоненты:

- `Program.cs` — настройка подключения к MySQL, cookie-аутентификации, Razor Pages и конвейера обработки запросов.
- `Data/AppDbContext.cs` — контекст EF Core с пятью наборами данных и явным сопоставлением таблиц и столбцов в `snake_case`.
- `Models/` — сущности `Service`, `News`, `Doctor`, `Appointment`, `User`.
- `Pages/` — страницы сайта и их модели.
- `wwwroot/` — статические файлы: стили и JavaScript.

Аутентификация построена на cookie `Akribis.Auth`. После успешной регистрации или входа в cookie записываются claims с идентификатором, именем и e-mail пользователя. Время жизни cookie — 14 дней, включено скользящее продление, для защищённых страниц используется атрибут `[Authorize]`. Незалогиненные пользователи при обращении к личному кабинету перенаправляются на `/Login`.

## Структура проекта

```text
Akribis/
├── Data/
│   └── AppDbContext.cs
├── Models/
│   ├── Appointment.cs
│   ├── Doctor.cs
│   ├── News.cs
│   ├── Servise.cs          # содержит класс Service
│   ├── User.cs
│   └── prototype/
│       └── prorotype-flow.html
├── Pages/
│   ├── Shared/
│   │   ├── _Layout.cshtml
│   │   ├── _Layout.cshtml.css
│   │   └── _ValidationScriptsPartial.cshtml
│   ├── Index.cshtml(.cs)
│   ├── About.cshtml(.cs)
│   ├── Services.cshtml(.cs)
│   ├── Doctors.cshtml(.cs)
│   ├── News.cshtml(.cs)
│   ├── Booking.cshtml(.cs)
│   ├── Register.cshtml(.cs)
│   ├── Login.cshtml(.cs)
│   ├── Logout.cshtml(.cs)
│   ├── Account.cshtml(.cs)
│   ├── Privacy.cshtml(.cs)
│   └── Error.cshtml(.cs)
├── wwwroot/
│   ├── css/site.css
│   └── js/site.js
├── appsettings.json
├── appsettings.Development.json
├── Akribis.csproj
├── Program.cs
└── Properties/launchSettings.json
```

## Модель данных

Все таблицы используют движок InnoDB и кодировку `utf8mb4`. В `AppDbContext` имена таблиц и столбцов заданы явно.

### `services` — медицинские услуги

- `id` — первичный ключ
- `name` — название услуги
- `description` — описание
- `price` — цена
- `is_popular` — признак показа на главной странице

### `doctors` — врачи

- `id` — первичный ключ
- `full_name` — ФИО
- `specialty` — специальность
- `experience_years` — стаж в годах
- `photo_url` — ссылка на фото (необязательная)

### `news` — новости

- `id` — первичный ключ
- `title` — заголовок
- `body` — текст новости
- `published_at` — дата и время публикации
- `image_url` — ссылка на изображение (необязательная)

### `appointments` — заявки на приём

- `id` — первичный ключ
- `patient_name` — имя пациента
- `phone` — телефон
- `doctor_id` — идентификатор врача (необязательный)
- `service_id` — идентификатор услуги (необязательный)
- `appointment_at` — дата и время приёма
- `created_at` — дата и время создания заявки

### `users` — пользователи

- `id` — первичный ключ
- `full_name` — ФИО
- `email` — e-mail, уникальный индекс
- `password_hash` — хеш пароля BCrypt
- `created_at` — дата и время регистрации

Связи между таблицами в EF-модели не настроены: `doctor_id` и `service_id` хранятся как обычные целочисленные поля без внешних ключей.

## Запуск

### Требования

- .NET SDK 10
- MySQL 8 или новее
- .NET CLI или Visual Studio с поддержкой .NET 10
- Клиент MySQL для выполнения SQL-скрипта

### Создание базы данных

В проекте нет SQL-дампа и миграций EF Core, поэтому таблицы нужно создать отдельно. Ниже приведён минимальный скрипт для пустой базы `akribis`.

```sql
CREATE DATABASE IF NOT EXISTS akribis
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE akribis;

CREATE TABLE IF NOT EXISTS services (
  id INT NOT NULL AUTO_INCREMENT,
  name VARCHAR(200) NOT NULL,
  description TEXT NULL,
  price DECIMAL(10,2) NOT NULL,
  is_popular TINYINT(1) NOT NULL DEFAULT 0,
  PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS doctors (
  id INT NOT NULL AUTO_INCREMENT,
  full_name VARCHAR(200) NOT NULL,
  specialty VARCHAR(200) NOT NULL,
  experience_years INT NOT NULL,
  photo_url VARCHAR(255) NULL,
  PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS news (
  id INT NOT NULL AUTO_INCREMENT,
  title VARCHAR(255) NOT NULL,
  body TEXT NOT NULL,
  published_at DATETIME(6) NOT NULL,
  image_url VARCHAR(255) NULL,
  PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS appointments (
  id INT NOT NULL AUTO_INCREMENT,
  patient_name VARCHAR(200) NOT NULL,
  phone VARCHAR(50) NOT NULL,
  doctor_id INT NULL,
  service_id INT NULL,
  appointment_at DATETIME(6) NOT NULL,
  created_at DATETIME(6) NOT NULL,
  PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS users (
  id INT NOT NULL AUTO_INCREMENT,
  full_name VARCHAR(200) NOT NULL,
  email VARCHAR(150) NOT NULL,
  password_hash VARCHAR(255) NOT NULL,
  created_at DATETIME(6) NOT NULL,
  PRIMARY KEY (id),
  UNIQUE KEY ux_users_email (email)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
```

Пример начальных данных, чтобы главная страница не была пустой:

```sql
INSERT INTO services (name, description, price, is_popular) VALUES
('Приём терапевта', 'Первичная консультация врача-терапевта', 1500.00, 1),
('Общий анализ крови', 'Лабораторное исследование', 650.00, 1);

INSERT INTO doctors (full_name, specialty, experience_years) VALUES
('Иванов Иван Иванович', 'Терапевт', 12);

INSERT INTO news (title, body, published_at) VALUES
('Онлайн-запись открыта', 'Теперь записаться на приём можно на сайте клиники.', NOW(6));
```

### Строка подключения

Приложение читает строку подключения из ключа `ConnectionStrings:Default` в `appsettings.json`.

```json
{
  "ConnectionStrings": {
    "Default": "server=localhost;port=3306;database=akribis;user=root;password=YOUR_PASSWORD;"
  }
}
```

Замените `YOUR_PASSWORD` на свой пароль. В текущей версии проекта реальные данные подключения лежат прямо в `appsettings.json`, поэтому перед публикацией их нужно убрать из репозитория. Для локальной разработки можно использовать user secrets, для сервера — переменную окружения `ConnectionStrings__Default`.

### Сборка и запуск

Из папки с `Akribis.csproj` выполните:

```bash
dotnet restore
dotnet run
```

Профили запуска в `Properties/launchSettings.json`:

- HTTP: `http://localhost:5196`
- HTTPS: `https://localhost:7215`

Если HTTPS-сертификат разработчика ещё не установлен, выполните:

```bash
dotnet dev-certs https --trust
```

### Проверка сценария

1. Откройте `/Register` и создайте пользователя. После регистрации приложение автоматически войдёт в аккаунт и откроет `/Account`.
2. Выйдите через кнопку выхода и войдите снова через `/Login`.
3. Откройте `/Booking`, заполните имя, телефон, услугу, врача и дату. Заявка сохранится в `appointments`.
4. Чтобы заявка появилась в личном кабинете, имя пациента в форме должно совпадать с ФИО зарегистрированного пользователя.

## Ограничения и направления развития

- Заявки связаны с пользователем по совпадению строки `patient_name` и `full_name`. Надёжнее добавить в `appointments` поле `user_id` и внешний ключ на `users`.
- Нет административной панели для управления услугами, врачами, новостями и заявками. Сейчас данные редактируются напрямую в MySQL.
- Нет статусов заявок, отмены записи и проверки, что выбранное время ещё не прошло.
- Нет миграций EF Core и SQL-дампа. Для дальнейшей разработки стоит добавить миграции и seed-данные.
- Нет подтверждения e-mail и восстановления пароля.
- Доступ к данным выполняется прямо из моделей страниц. При росте проекта стоит вынести работу с базой в отдельный сервисный слой.
- Страницы `Privacy` и `Error` остались стандартными заготовками ASP.NET Core.
- Файл `Models/Servise.cs` содержит класс `Service`; имя файла с опечаткой можно исправить.
