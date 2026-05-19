CinemaQ&A
Веб-приложение для управления кинокаталогом на **ASP.NET Core 10** с использованием **Blazor Server**.

Описание

CinemaApp — это полнофункциональное веб-приложение для управления информацией о фильмах, режиссёрах, актёрах и жанрах. Приложение позволяет:
Просматривать каталог фильмов
Добавлять новые фильмы с указанием актёров и их ролей
Редактировать существующие записи
Управлять жанрами и режиссёрами
Поиск фильмов по названию

Технологии

- **.NET 10**
- **ASP.NET Core**
- **Blazor Server**
- **Entity Framework Core**
- **SQLite**
- **Docker & Docker Compose**
- **Bootstrap 5**

Установка и запуск

Локальный запуск

1. **Клонируйте репозиторий:**
```bash
git clone https://github.com/alexhi123/CinemaApp.git
cd CinemaApp

2.Восстановите зависимости:
dotnet restore
dotnet build
3.Примените миграции базы данных:
cd Movie
dotnet ef database update
4.Запустите приложение:
dotnet run
5.Откройте браузер:
http://localhost:5240

Запуск через Docker
1.Соберите и запустите контейнер:
docker-compose up --build
2.Откройте браузер:
http://localhost:8080
3.Остановите контейнер:
docker-compose down


Структура проекта
CinemaApp/
├── Movie/
│   ├── Components/
│   │   ├── Layout/
│   │   │   ├── MainLayout.razor
│   │   │   ── NavMenu.razor
│   │   └── Pages/
│   │       ├── Home.razor
│   │       ├── Films.razor
│   │       ├── FilmDetails.razor
│   │       ├── AddFilm.razor
│   │       └── EditFilm.razor
│   ├── Data/
│   │   ├── Entities/
│   │   │   ├── Film.cs
│   │   │   ├── Director.cs
│   │   │   ├── Actor.cs
│   │   │   ├── Genre.cs
│   │   │   ├── FilmActor.cs
│   │   │   └── FilmGenre.cs
│   │   ├── Configurations/
│   │   ├── CinemaDbContext.cs
│   │   └── DbInitializer.cs
│   ├── Services/
│   │   ├── Interfaces/
│   │   │   └── IMovieService.cs
│   │   └── Implementations/
│   │       └── MovieService.cs
│   ├── appsettings.json
│   ├── Program.cs
│   ── Movie.csproj
├── Dockerfile
├── docker-compose.yml
└── .gitignore


Образ доступен на Docker Hub:
docker pull alexkoz111/cinema-app:latest

Автор Козлов Алексей Павлович
GitHub: https://github.com/alexhi123/CinemaApp
