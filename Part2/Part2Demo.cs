using System;

namespace Part2
{
    internal static class Part2Demo
    {
        public static void Run()
        {
            Console.WriteLine("=== ЧАСТЬ 2. ВАРИАНТ 2 ===");

            // 1. Равенство объектов Edition и совпадение хэш-кодов.
            Edition edition1 = new Edition("Вестник науки", new DateTime(2026, 12, 1), 2500);
            Edition edition2 = new Edition("Вестник науки", new DateTime(2026, 12, 1), 2500);
            Console.WriteLine("1. Ссылки равны: " + ReferenceEquals(edition1, edition2));
            Console.WriteLine("   Объекты равны: " + (edition1 == edition2));
            Console.WriteLine("   Хэш-коды: " + edition1.GetHashCode() + " и " + edition2.GetHashCode());

            // 2. Проверка исключения при отрицательном тираже.
            try { edition1.Circulation = -10; }
            catch (ArgumentOutOfRangeException ex) { Console.WriteLine("\n2. Исключение: " + ex.Message); }

            // 3. Создание журнала и заполнение списков.
            Person editor1 = new Person("Анна", "Смирнова", new DateTime(1988, 4, 12));
            Person editor2 = new Person("Иван", "Петров", new DateTime(1990, 2, 5));
            Person author3 = new Person("Ольга", "Соколова", new DateTime(1985, 7, 9));
            Person editor3 = new Person("Петр", "Кузнецов", new DateTime(1979, 11, 3)); // редактор без статей

            Magazine magazine = new Magazine("Технологии сегодня", Frequency.Monthly, new DateTime(2026, 12, 20), 5000);
            magazine.AddEditors(editor1, editor2, editor3);
            magazine.AddArticles(
                new Article(editor1, "Искусственный интеллект", 4.9),
                new Article(editor2, "Новые технологии", 4.5),
                new Article(author3, "Наука будущего", 4.2),
                new Article(author3, "Цифровое общество", 3.8));
            Console.WriteLine("\n3. Данные журнала:");
            Console.WriteLine(magazine.ToString());
            Console.WriteLine("Краткая информация: " + magazine.ToShortString());
            Console.WriteLine("Средний рейтинг (IRateAndCopy): " + ((IRateAndCopy)magazine).Rating.ToString("F2"));

            // 4. Свойство типа Edition.
            Console.WriteLine("\n4. Свойство EditionData:");
            Console.WriteLine(magazine.EditionData.ToString());

            // 5. Полная копия, не зависящая от исходного объекта.
            Magazine copy = (Magazine)magazine.DeepCopy();
            magazine.Name = "Измененный журнал";
            // Меняем и вложенные объекты: копия не должна это увидеть.
            editor1.FirstName = "Мария";
            ((Article)magazine.Articles[0]).Title = "Измененная статья";
            Console.WriteLine("\n5. Исходный журнал с измененными редактором и статьей:");
            Console.WriteLine(magazine.ToString());
            magazine.Editors.Clear();
            magazine.Articles.Clear();
            Console.WriteLine("Исходный журнал после очистки списков:");
            Console.WriteLine(magazine.ToString());
            Console.WriteLine("Копия журнала (данные сохранены):");
            Console.WriteLine(copy.ToString());

            // Для следующих проверок снова используем заполненный объект-копию.
            Console.WriteLine("\n6. Статьи с рейтингом выше 4.0:");
            foreach (Article article in copy.GetArticlesByRating(4.0)) Console.WriteLine(article);

            Console.WriteLine("\n7. Статьи, в названии которых есть слово 'технологии':");
            foreach (Article article in copy.GetArticlesByTitle("технологии")) Console.WriteLine(article);

            // Дополнительное задание 8.
            Console.WriteLine("\n8. Статьи, авторы которых НЕ являются редакторами (IEnumerable):");
            foreach (Article article in copy) Console.WriteLine(article);

            // Дополнительное задание 9.
            Console.WriteLine("\n9. Статьи, авторы которых являются редакторами:");
            foreach (Article article in copy.GetArticlesByEditors()) Console.WriteLine(article);

            // Дополнительное задание 10.
            Console.WriteLine("\n10. Редакторы, у которых нет статей:");
            foreach (Person editor in copy.GetEditorsWithoutArticles()) Console.WriteLine(editor);
        }
    }
}
