using Microsoft.EntityFrameworkCore;
using Movie.Data.Entities;

namespace Movie.Data;

/// <summary>
/// Заполнение БД начальными данными (35 фильмов + актёры)
/// </summary>
public static class DbInitializer
{
    public static async Task Initialize(IServiceProvider serviceProvider)
    {
        using var context = new CinemaDbContext(
            serviceProvider.GetRequiredService<DbContextOptions<CinemaDbContext>>());

        if (context.Films.Any()) return;

        // 1. Жанры
        var genres = new[]
        {
            new Genre { Id = 1, Name = "Боевик" }, new Genre { Id = 2, Name = "Комедия" },
            new Genre { Id = 3, Name = "Драма" }, new Genre { Id = 4, Name = "Фантастика" },
            new Genre { Id = 5, Name = "Ужасы" }, new Genre { Id = 6, Name = "Мелодрама" },
            new Genre { Id = 7, Name = "Приключения" }, new Genre { Id = 8, Name = "Криминал" },
            new Genre { Id = 9, Name = "Триллер" }, new Genre { Id = 10, Name = "Анимация" },
            new Genre { Id = 11, Name = "Документальный" }, new Genre { Id = 12, Name = "Исторический" }
        };
        await context.Genres.AddRangeAsync(genres);

        // 2. Режиссеры
        var directors = new[]
        {
            new Director { Id = 1, FullName = "Кристофер Нолан", BirthDate = new DateTime(1970, 7, 30) },
            new Director { Id = 2, FullName = "Квентин Тарантино", BirthDate = new DateTime(1963, 3, 27) },
            new Director { Id = 3, FullName = "Стивен Спилберг", BirthDate = new DateTime(1946, 12, 18) },
            new Director { Id = 4, FullName = "Мартин Скорсезе", BirthDate = new DateTime(1942, 11, 17) },
            new Director { Id = 5, FullName = "Джеймс Кэмерон", BirthDate = new DateTime(1954, 8, 16) },
            new Director { Id = 6, FullName = "Ридли Скотт", BirthDate = new DateTime(1937, 11, 30) },
            new Director { Id = 7, FullName = "Питер Джексон", BirthDate = new DateTime(1961, 10, 31) },
            new Director { Id = 8, FullName = "Дени Вильнёв", BirthDate = new DateTime(1967, 10, 3) },
            new Director { Id = 9, FullName = "Гай Ричи", BirthDate = new DateTime(1968, 9, 10) },
            new Director { Id = 10, FullName = "Дэвид Финчер", BirthDate = new DateTime(1962, 8, 28) },
            new Director { Id = 11, FullName = "Тим Бертон", BirthDate = new DateTime(1958, 8, 25) },
            new Director { Id = 12, FullName = "Джордж Миллер", BirthDate = new DateTime(1945, 3, 3) }
        };
        await context.Directors.AddRangeAsync(directors);

        // 3. Актеры (30 шт)
        var actors = new[]
        {
            new Actor { Id = 1, FullName = "Леонардо ДиКаприо" }, new Actor { Id = 2, FullName = "Том Харди" },
            new Actor { Id = 3, FullName = "Кристиан Бэйл" }, new Actor { Id = 4, FullName = "Роберт Дауни-мл." },
            new Actor { Id = 5, FullName = "Скарлетт Йоханссон" }, new Actor { Id = 6, FullName = "Брэд Питт" },
            new Actor { Id = 7, FullName = "Мэтт Дэймон" }, new Actor { Id = 8, FullName = "Хью Джекман" },
            new Actor { Id = 9, FullName = "Джонни Депп" }, new Actor { Id = 10, FullName = "Сэмюэл Л. Джексон" },
            new Actor { Id = 11, FullName = "Морган Фримен" }, new Actor { Id = 12, FullName = "Энтони Хопкинс" },
            new Actor { Id = 13, FullName = "Аль Пачино" }, new Actor { Id = 14, FullName = "Роберт Де Ниро" },
            new Actor { Id = 15, FullName = "Джек Николсон" }, new Actor { Id = 16, FullName = "Том Круз" },
            new Actor { Id = 17, FullName = "Киану Ривз" }, new Actor { Id = 18, FullName = "Уилл Смит" },
            new Actor { Id = 19, FullName = "Дензел Вашингтон" }, new Actor { Id = 20, FullName = "Эдди Мерфи" },
            new Actor { Id = 21, FullName = "Марго Робби" }, new Actor { Id = 22, FullName = "Эмма Стоун" },
            new Actor { Id = 23, FullName = "Дженнифер Лоуренс" }, new Actor { Id = 24, FullName = "Натали Портман" },
            new Actor { Id = 25, FullName = "Кейт Бланшетт" }, new Actor { Id = 26, FullName = "Энн Хэтэуэй" },
            new Actor { Id = 27, FullName = "Райан Гослинг" }, new Actor { Id = 28, FullName = "Джаред Лето" },
            new Actor { Id = 29, FullName = "Бенедикт Камбербэтч" }, new Actor { Id = 30, FullName = "Том Хиддлстон" }
        };
        await context.Actors.AddRangeAsync(actors);

        // 4. Фильмы (35 шт)
        var movies = new[]
        {
            new Film { Id = 1, Title = "Начало", Description = "Кража секретов через сновидения", Year = 2010, Duration = 148, Rating = 8.8m, DirectorId = 1 },
            new Film { Id = 2, Title = "Тёмный рыцарь", Description = "Бэтмен против Джокера", Year = 2008, Duration = 152, Rating = 9.0m, DirectorId = 1 },
            new Film { Id = 3, Title = "Интерстеллар", Description = "Путешествие через червоточину", Year = 2014, Duration = 169, Rating = 8.6m, DirectorId = 1 },
            new Film { Id = 4, Title = "Криминальное чтиво", Description = "Истории из жизни преступников", Year = 1994, Duration = 154, Rating = 8.9m, DirectorId = 2 },
            new Film { Id = 5, Title = "Джанго освобождённый", Description = "Освобождение раба на Диком Западе", Year = 2012, Duration = 165, Rating = 8.4m, DirectorId = 2 },
            new Film { Id = 6, Title = "Список Шиндлера", Description = "Спасение евреев во время ВОВ", Year = 1993, Duration = 195, Rating = 8.9m, DirectorId = 3 },
            new Film { Id = 7, Title = "Спасти рядового Райана", Description = "Поиски солдата на войне", Year = 1998, Duration = 169, Rating = 8.6m, DirectorId = 3 },
            new Film { Id = 8, Title = "Отступники", Description = "Полицейский под прикрытием", Year = 2006, Duration = 151, Rating = 8.5m, DirectorId = 4 },
            new Film { Id = 9, Title = "Титаник", Description = "Любовь на борту Титаника", Year = 1997, Duration = 194, Rating = 7.8m, DirectorId = 5 },
            new Film { Id = 10, Title = "Аватар", Description = "Приключения на Пандоре", Year = 2009, Duration = 162, Rating = 7.8m, DirectorId = 5 },
            new Film { Id = 11, Title = "Бегущий по лезвию 2049", Description = "Продолжение культовой фантастики", Year = 2017, Duration = 164, Rating = 8.0m, DirectorId = 8 },
            new Film { Id = 12, Title = "Дюна", Description = "Сага о планете Арракис", Year = 2021, Duration = 155, Rating = 8.0m, DirectorId = 8 },
            new Film { Id = 13, Title = "Безумный Макс: Дорога ярости", Description = "Постапокалиптические гонки", Year = 2015, Duration = 120, Rating = 8.1m, DirectorId = 12 },
            new Film { Id = 14, Title = "Братство кольца", Description = "Начало путешествия", Year = 2001, Duration = 178, Rating = 8.8m, DirectorId = 7 },
            new Film { Id = 15, Title = "Две крепости", Description = "Продолжение истории", Year = 2002, Duration = 179, Rating = 8.7m, DirectorId = 7 },
            new Film { Id = 16, Title = "Возвращение короля", Description = "Финал трилогии", Year = 2003, Duration = 201, Rating = 8.9m, DirectorId = 7 },
            new Film { Id = 17, Title = "Бойцовский клуб", Description = "Тайный клуб драк", Year = 1999, Duration = 139, Rating = 8.8m, DirectorId = 10 },
            new Film { Id = 18, Title = "Семь", Description = "Охота на маньяка", Year = 1995, Duration = 127, Rating = 8.6m, DirectorId = 10 },
            new Film { Id = 19, Title = "Большой куш", Description = "Криминальная комедия", Year = 2000, Duration = 104, Rating = 8.3m, DirectorId = 9 },
            new Film { Id = 20, Title = "Карты, деньги, два ствола", Description = "Дебют Гая Ричи", Year = 1998, Duration = 107, Rating = 8.2m, DirectorId = 9 },
            new Film { Id = 21, Title = "Эдвард Руки-ножницы", Description = "История необычного создания", Year = 1990, Duration = 105, Rating = 7.9m, DirectorId = 11 },
            new Film { Id = 22, Title = "Алиса в стране чудес", Description = "Фэнтези приключения", Year = 2010, Duration = 108, Rating = 6.4m, DirectorId = 11 },
            new Film { Id = 23, Title = "Чужой", Description = "Ужас в космосе", Year = 1979, Duration = 117, Rating = 8.4m, DirectorId = 6 },
            new Film { Id = 24, Title = "Гладиатор", Description = "Месть римского генерала", Year = 2000, Duration = 155, Rating = 8.5m, DirectorId = 6 },
            new Film { Id = 25, Title = "Марсианин", Description = "Выживание на Марсе", Year = 2015, Duration = 144, Rating = 8.0m, DirectorId = 6 },
            new Film { Id = 26, Title = "Матрица", Description = "Реальность или симуляция?", Year = 1999, Duration = 136, Rating = 8.7m, DirectorId = 1 },
            new Film { Id = 27, Title = "Молчание ягнят", Description = "Охота на маньяка", Year = 1991, Duration = 118, Rating = 8.6m, DirectorId = 4 },
            new Film { Id = 28, Title = "Крёстный отец", Description = "История мафиозной семьи", Year = 1972, Duration = 175, Rating = 9.2m, DirectorId = 4 },
            new Film { Id = 29, Title = "Славные парни", Description = "Жизнь в мафии", Year = 1990, Duration = 146, Rating = 8.7m, DirectorId = 4 },
            new Film { Id = 30, Title = "Ирландец", Description = "Последняя работа Скорсезе", Year = 2019, Duration = 209, Rating = 7.8m, DirectorId = 4 },
            new Film { Id = 31, Title = "Оппенгеймер", Description = "Создатель атомной бомбы", Year = 2023, Duration = 180, Rating = 8.4m, DirectorId = 1 },
            new Film { Id = 32, Title = "Довод", Description = "Инверсия времени", Year = 2020, Duration = 150, Rating = 7.3m, DirectorId = 1 },
            new Film { Id = 33, Title = "Однажды в Голливуде", Description = "Лос-Анджелес 1969", Year = 2019, Duration = 161, Rating = 7.6m, DirectorId = 2 },
            new Film { Id = 34, Title = "Омерзительная восьмёрка", Description = "Вестерн в замкнутом пространстве", Year = 2015, Duration = 168, Rating = 7.8m, DirectorId = 2 },
            new Film { Id = 35, Title = "Мстители: Финал", Description = "Эпическое завершение саги", Year = 2019, Duration = 181, Rating = 8.4m, DirectorId = 3 }
        };
        await context.Films.AddRangeAsync(movies);

        // 5. Связи Фильм-Жанр
        var movieGenres = new[]
        {
            new FilmGenre { FilmId = 1, GenreId = 4 }, new FilmGenre { FilmId = 1, GenreId = 9 },
            new FilmGenre { FilmId = 2, GenreId = 1 }, new FilmGenre { FilmId = 2, GenreId = 8 },
            new FilmGenre { FilmId = 3, GenreId = 4 }, new FilmGenre { FilmId = 3, GenreId = 3 },
            new FilmGenre { FilmId = 4, GenreId = 8 }, new FilmGenre { FilmId = 5, GenreId = 3 },
            new FilmGenre { FilmId = 6, GenreId = 12 }, new FilmGenre { FilmId = 7, GenreId = 1 },
            new FilmGenre { FilmId = 8, GenreId = 8 }, new FilmGenre { FilmId = 9, GenreId = 6 },
            new FilmGenre { FilmId = 10, GenreId = 4 }, new FilmGenre { FilmId = 11, GenreId = 4 },
            new FilmGenre { FilmId = 12, GenreId = 4 }, new FilmGenre { FilmId = 13, GenreId = 1 },
            new FilmGenre { FilmId = 14, GenreId = 7 }, new FilmGenre { FilmId = 15, GenreId = 7 },
            new FilmGenre { FilmId = 16, GenreId = 7 }, new FilmGenre { FilmId = 17, GenreId = 3 },
            new FilmGenre { FilmId = 18, GenreId = 5 }, new FilmGenre { FilmId = 19, GenreId = 2 },
            new FilmGenre { FilmId = 20, GenreId = 2 }, new FilmGenre { FilmId = 21, GenreId = 3 },
            new FilmGenre { FilmId = 22, GenreId = 4 }, new FilmGenre { FilmId = 23, GenreId = 5 },
            new FilmGenre { FilmId = 24, GenreId = 1 }, new FilmGenre { FilmId = 25, GenreId = 4 },
            new FilmGenre { FilmId = 26, GenreId = 1 }, new FilmGenre { FilmId = 27, GenreId = 5 },
            new FilmGenre { FilmId = 28, GenreId = 8 }, new FilmGenre { FilmId = 29, GenreId = 8 },
            new FilmGenre { FilmId = 30, GenreId = 8 }, new FilmGenre { FilmId = 31, GenreId = 3 },
            new FilmGenre { FilmId = 32, GenreId = 1 }, new FilmGenre { FilmId = 33, GenreId = 3 },
            new FilmGenre { FilmId = 34, GenreId = 9 }, new FilmGenre { FilmId = 35, GenreId = 1 }
        };
        await context.FilmGenres.AddRangeAsync(movieGenres);

        // 6. Связи Фильм-Актер (3-4 актёра на каждый фильм = 120+ связей)
        var movieActors = new[]
        {
            // 1. Начало
            new FilmActor { FilmId = 1, ActorId = 1, Role = "Кобб" },
            new FilmActor { FilmId = 1, ActorId = 2, Role = "Имс" },
            new FilmActor { FilmId = 1, ActorId = 7, Role = "Артур" },
            new FilmActor { FilmId = 1, ActorId = 26, Role = "Ариадна" },
            // 2. Тёмный рыцарь
            new FilmActor { FilmId = 2, ActorId = 3, Role = "Бэтмен" },
            new FilmActor { FilmId = 2, ActorId = 2, Role = "Бэйн" },
            new FilmActor { FilmId = 2, ActorId = 11, Role = "Люциус Фокс" },
            new FilmActor { FilmId = 2, ActorId = 10, Role = "Ник Фьюри" },
            // 3. Интерстеллар
            new FilmActor { FilmId = 3, ActorId = 7, Role = "Купер" },
            new FilmActor { FilmId = 3, ActorId = 26, Role = "Бренд" },
            new FilmActor { FilmId = 3, ActorId = 12, Role = "Профессор Брэнд" },
            new FilmActor { FilmId = 3, ActorId = 19, Role = "Ромилли" },
            // 4. Криминальное чтиво
            new FilmActor { FilmId = 4, ActorId = 10, Role = "Джулс" },
            new FilmActor { FilmId = 4, ActorId = 6, Role = "Винсент" },
            new FilmActor { FilmId = 4, ActorId = 14, Role = "Бутч" },
            new FilmActor { FilmId = 4, ActorId = 13, Role = "Марселлас" },
            // 5. Джанго освобождённый
            new FilmActor { FilmId = 5, ActorId = 19, Role = "Джанго" },
            new FilmActor { FilmId = 5, ActorId = 1, Role = "Кэлвин Кэнди" },
            new FilmActor { FilmId = 5, ActorId = 10, Role = "Стивен" },
            new FilmActor { FilmId = 5, ActorId = 13, Role = "Кинг Шульц" },
            // 6. Список Шиндлера
            new FilmActor { FilmId = 6, ActorId = 12, Role = "Оскар Шиндлер" },
            new FilmActor { FilmId = 6, ActorId = 14, Role = "Амон Гёт" },
            new FilmActor { FilmId = 6, ActorId = 11, Role = "Ицхак Штерн" },
            new FilmActor { FilmId = 6, ActorId = 13, Role = "Полек" },
            // 7. Спасти рядового Райана
            new FilmActor { FilmId = 7, ActorId = 16, Role = "Капитан Миллер" },
            new FilmActor { FilmId = 7, ActorId = 7, Role = "Райан" },
            new FilmActor { FilmId = 7, ActorId = 19, Role = "Джексон" },
            new FilmActor { FilmId = 7, ActorId = 11, Role = "Хорват" },
            // 8. Отступники
            new FilmActor { FilmId = 8, ActorId = 1, Role = "Билли Костиган" },
            new FilmActor { FilmId = 8, ActorId = 7, Role = "Колин Салливан" },
            new FilmActor { FilmId = 8, ActorId = 15, Role = "Фрэнк Костелло" },
            new FilmActor { FilmId = 8, ActorId = 10, Role = "Дигнам" },
            // 9. Титаник
            new FilmActor { FilmId = 9, ActorId = 1, Role = "Джек Доусон" },
            new FilmActor { FilmId = 9, ActorId = 22, Role = "Роза" },
            new FilmActor { FilmId = 9, ActorId = 26, Role = "Молли Браун" },
            new FilmActor { FilmId = 9, ActorId = 21, Role = "Кал Хокли" },
            // 10. Аватар
            new FilmActor { FilmId = 10, ActorId = 18, Role = "Джейк Салли" },
            new FilmActor { FilmId = 10, ActorId = 5, Role = "Нейтири" },
            new FilmActor { FilmId = 10, ActorId = 23, Role = "Труди Чакон" },
            new FilmActor { FilmId = 10, ActorId = 21, Role = "Грэйс Огустин" },
            // 11. Бегущий по лезвию 2049
            new FilmActor { FilmId = 11, ActorId = 27, Role = "Кей" },
            new FilmActor { FilmId = 11, ActorId = 29, Role = "Уоллес" },
            new FilmActor { FilmId = 11, ActorId = 5, Role = "Джози" },
            new FilmActor { FilmId = 11, ActorId = 22, Role = "Мариетт" },
            // 12. Дюна
            new FilmActor { FilmId = 12, ActorId = 29, Role = "Пол Атрейдес" },
            new FilmActor { FilmId = 12, ActorId = 30, Role = "Гурни Халлек" },
            new FilmActor { FilmId = 12, ActorId = 24, Role = "Чани" },
            new FilmActor { FilmId = 12, ActorId = 25, Role = "Леди Джессика" },
            // 13. Безумный Макс: Дорога ярости
            new FilmActor { FilmId = 13, ActorId = 2, Role = "Макс" },
            new FilmActor { FilmId = 13, ActorId = 21, Role = "Фуриоса" },
            new FilmActor { FilmId = 13, ActorId = 23, Role = "Тост" },
            new FilmActor { FilmId = 13, ActorId = 18, Role = "Никс" },
            // 14. Братство кольца
            new FilmActor { FilmId = 14, ActorId = 29, Role = "Гэндальф" },
            new FilmActor { FilmId = 14, ActorId = 25, Role = "Галадриэль" },
            new FilmActor { FilmId = 14, ActorId = 12, Role = "Бильбо" },
            new FilmActor { FilmId = 14, ActorId = 11, Role = "Арагорн" },
            // 15. Две крепости
            new FilmActor { FilmId = 15, ActorId = 29, Role = "Гэндальф" },
            new FilmActor { FilmId = 15, ActorId = 25, Role = "Галадриэль" },
            new FilmActor { FilmId = 15, ActorId = 12, Role = "Бильбо" },
            new FilmActor { FilmId = 15, ActorId = 30, Role = "Леголас" },
            // 16. Возвращение короля
            new FilmActor { FilmId = 16, ActorId = 29, Role = "Гэндальф" },
            new FilmActor { FilmId = 16, ActorId = 25, Role = "Галадриэль" },
            new FilmActor { FilmId = 16, ActorId = 12, Role = "Бильбо" },
            new FilmActor { FilmId = 16, ActorId = 30, Role = "Леголас" },
            // 17. Бойцовский клуб
            new FilmActor { FilmId = 17, ActorId = 6, Role = "Тайлер Дёрден" },
            new FilmActor { FilmId = 17, ActorId = 27, Role = "Рассказчик" },
            new FilmActor { FilmId = 17, ActorId = 28, Role = "Ангел-разрушитель" },
            new FilmActor { FilmId = 17, ActorId = 10, Role = "Боб" },
            // 18. Семь
            new FilmActor { FilmId = 18, ActorId = 6, Role = "Миллс" },
            new FilmActor { FilmId = 18, ActorId = 11, Role = "Сомерсет" },
            new FilmActor { FilmId = 18, ActorId = 10, Role = "Джон Доу" },
            new FilmActor { FilmId = 18, ActorId = 14, Role = "Трейси" },
            // 19. Большой куш
            new FilmActor { FilmId = 19, ActorId = 6, Role = "Микки О'Нил" },
            new FilmActor { FilmId = 19, ActorId = 9, Role = "Фрэнки Четыре Пальца" },
            new FilmActor { FilmId = 19, ActorId = 28, Role = "Турок" },
            new FilmActor { FilmId = 19, ActorId = 17, Role = "Борис" },
            // 20. Карты, деньги, два ствола
            new FilmActor { FilmId = 20, ActorId = 9, Role = "Эдди" },
            new FilmActor { FilmId = 20, ActorId = 6, Role = "Бэкон" },
            new FilmActor { FilmId = 20, ActorId = 17, Role = "Том" },
            new FilmActor { FilmId = 20, ActorId = 20, Role = "Дог" },
            // 21. Эдвард Руки-ножницы
            new FilmActor { FilmId = 21, ActorId = 9, Role = "Эдвард" },
            new FilmActor { FilmId = 21, ActorId = 24, Role = "Ким" },
            new FilmActor { FilmId = 21, ActorId = 22, Role = "Джойс" },
            new FilmActor { FilmId = 21, ActorId = 26, Role = "Пег" },
            // 22. Алиса в стране чудес
            new FilmActor { FilmId = 22, ActorId = 9, Role = "Безумный Шляпник" },
            new FilmActor { FilmId = 22, ActorId = 26, Role = "Белая Королева" },
            new FilmActor { FilmId = 22, ActorId = 22, Role = "Алиса" },
            new FilmActor { FilmId = 22, ActorId = 25, Role = "Красная Королева" },
            // 23. Чужой
            new FilmActor { FilmId = 23, ActorId = 25, Role = "Рипли" },
            new FilmActor { FilmId = 23, ActorId = 12, Role = "Эш" },
            new FilmActor { FilmId = 23, ActorId = 11, Role = "Даллас" },
            new FilmActor { FilmId = 23, ActorId = 19, Role = "Паркер" },
            // 24. Гладиатор
            new FilmActor { FilmId = 24, ActorId = 17, Role = "Максимус" },
            new FilmActor { FilmId = 24, ActorId = 12, Role = "Коммод" },
            new FilmActor { FilmId = 24, ActorId = 28, Role = "Луцилла" },
            new FilmActor { FilmId = 24, ActorId = 11, Role = "Проксимо" },
            // 25. Марсианин
            new FilmActor { FilmId = 25, ActorId = 7, Role = "Марк Уотни" },
            new FilmActor { FilmId = 25, ActorId = 18, Role = "Тедди Сандерс" },
            new FilmActor { FilmId = 25, ActorId = 23, Role = "Бет Йоханссен" },
            new FilmActor { FilmId = 25, ActorId = 21, Role = "Минди Парк" },
            // 26. Матрица
            new FilmActor { FilmId = 26, ActorId = 17, Role = "Нео" },
            new FilmActor { FilmId = 26, ActorId = 5, Role = "Тринити" },
            new FilmActor { FilmId = 26, ActorId = 24, Role = "Морфеус" },
            new FilmActor { FilmId = 26, ActorId = 29, Role = "Агент Смит" },
            // 27. Молчание ягнят
            new FilmActor { FilmId = 27, ActorId = 12, Role = "Ганнибал Лектер" },
            new FilmActor { FilmId = 27, ActorId = 24, Role = "Кларисса Старлинг" },
            new FilmActor { FilmId = 27, ActorId = 11, Role = "Джек Кроуфорд" },
            new FilmActor { FilmId = 27, ActorId = 13, Role = "Доктор Чилтон" },
            // 28. Крёстный отец
            new FilmActor { FilmId = 28, ActorId = 13, Role = "Майкл Корлеоне" },
            new FilmActor { FilmId = 28, ActorId = 14, Role = "Вито Корлеоне" },
            new FilmActor { FilmId = 28, ActorId = 12, Role = "Том Хейген" },
            new FilmActor { FilmId = 28, ActorId = 11, Role = "Клеменца" },
            // 29. Славные парни
            new FilmActor { FilmId = 29, ActorId = 14, Role = "Джимми Конвей" },
            new FilmActor { FilmId = 29, ActorId = 13, Role = "Томми ДеВито" },
            new FilmActor { FilmId = 29, ActorId = 10, Role = "Генри Хилл" },
            new FilmActor { FilmId = 29, ActorId = 6, Role = "Билли" },
            // 30. Ирландец
            new FilmActor { FilmId = 30, ActorId = 14, Role = "Фрэнк Ширан" },
            new FilmActor { FilmId = 30, ActorId = 13, Role = "Рассел Буфалино" },
            new FilmActor { FilmId = 30, ActorId = 11, Role = "Джимми Хоффа" },
            new FilmActor { FilmId = 30, ActorId = 10, Role = "Энтони Провенцано" },
            // 31. Оппенгеймер
            new FilmActor { FilmId = 31, ActorId = 27, Role = "Оппенгеймер" },
            new FilmActor { FilmId = 31, ActorId = 21, Role = "Китти Оппенгеймер" },
            new FilmActor { FilmId = 31, ActorId = 22, Role = "Жан Тэтлок" },
            new FilmActor { FilmId = 31, ActorId = 4, Role = "Льюис Штраус" },
            // 32. Довод
            new FilmActor { FilmId = 32, ActorId = 19, Role = "Протагонист" },
            new FilmActor { FilmId = 32, ActorId = 30, Role = "Нил" },
            new FilmActor { FilmId = 32, ActorId = 29, Role = "Андрей Сатор" },
            new FilmActor { FilmId = 32, ActorId = 2, Role = "Прия" },
            // 33. Однажды в Голливуде
            new FilmActor { FilmId = 33, ActorId = 1, Role = "Рик Далтон" },
            new FilmActor { FilmId = 33, ActorId = 6, Role = "Клифф Бут" },
            new FilmActor { FilmId = 33, ActorId = 21, Role = "Шэрон Тейт" },
            new FilmActor { FilmId = 33, ActorId = 22, Role = "Полански" },
            // 34. Омерзительная восьмёрка
            new FilmActor { FilmId = 34, ActorId = 10, Role = "Майор Уоррен" },
            new FilmActor { FilmId = 34, ActorId = 14, Role = "Джон Рут" },
            new FilmActor { FilmId = 34, ActorId = 6, Role = "Освальд Мобрей" },
            new FilmActor { FilmId = 34, ActorId = 13, Role = "Боб" },
            // 35. Мстители: Финал
            new FilmActor { FilmId = 35, ActorId = 4, Role = "Тони Старк" },
            new FilmActor { FilmId = 35, ActorId = 8, Role = "Логан" },
            new FilmActor { FilmId = 35, ActorId = 5, Role = "Наташа Романофф" },
            new FilmActor { FilmId = 35, ActorId = 21, Role = "Небула" }
        };
        await context.FilmActors.AddRangeAsync(movieActors);

        // 7. Отзывы
        var reviews = new[]
        {
            new Review { FilmId = 1, UserName = "Fan1", Rating = 9, Comment = "Шедевр!", CreatedAt = new DateTime(2024, 1, 15) },
            new Review { FilmId = 2, UserName = "BatmanLover", Rating = 10, Comment = "Лучший фильм о Бэтмене", CreatedAt = new DateTime(2024, 2, 10) },
            new Review { FilmId = 4, UserName = "CinemaPro", Rating = 9, Comment = "Культовые диалоги", CreatedAt = new DateTime(2024, 3, 5) },
            new Review { FilmId = 6, UserName = "HistoryBuff", Rating = 10, Comment = "Эмоционально сильный фильм", CreatedAt = new DateTime(2024, 1, 20) },
            new Review { FilmId = 9, UserName = "RomanceQueen", Rating = 8, Comment = "История любви на века", CreatedAt = new DateTime(2024, 2, 14) },
            new Review { FilmId = 17, UserName = "Philosopher", Rating = 10, Comment = "Первое правило клуба...", CreatedAt = new DateTime(2024, 3, 12) },
            new Review { FilmId = 26, UserName = "NeoFan", Rating = 9, Comment = "Революция в кино", CreatedAt = new DateTime(2024, 1, 30) },
            new Review { FilmId = 28, UserName = "MafiaKing", Rating = 10, Comment = "Классика на все времена", CreatedAt = new DateTime(2024, 2, 25) },
            new Review { FilmId = 31, UserName = "ModernCritic", Rating = 9, Comment = "Нолан снова на высоте", CreatedAt = new DateTime(2024, 3, 20) },
            new Review { FilmId = 35, UserName = "MarvelFan", Rating = 8, Comment = "Эпический финал", CreatedAt = new DateTime(2024, 3, 28) }
        };
        await context.Reviews.AddRangeAsync(reviews);

        // 8. Технические детали (1:1 для всех 35 фильмов)
        var techDetails = new FilmTechnicalDetails[35];
        for (int i = 0; i < 35; i++)
        {
            techDetails[i] = new FilmTechnicalDetails
            {
                Id = i + 1,
                OriginalLanguage = (i % 3 == 0) ? "Russian" : "English",
                AspectRatio = (i % 2 == 0) ? "2.35:1" : "16:9",
                HasSubtitles = true
            };
        }
        await context.FilmTechnicalDetails.AddRangeAsync(techDetails);

        await context.SaveChangesAsync();
        Console.WriteLine($"✅ База заполнена: 35 фильмов, 30 актёров, {movieActors.Length} связей фильм-актёр");
    }
}