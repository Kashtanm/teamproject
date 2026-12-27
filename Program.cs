using System;

namespace Part1
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.WriteLine("=== ЧАСТЬ 1. ВАРИАНТ 2 ===");
            Magazine magazine = new Magazine();
            Console.WriteLine("1. ToShortString():");
            Console.WriteLine(magazine.ToShortString());

            Console.WriteLine("\n2. Проверка индексатора:");
            Console.WriteLine("Weekly: " + magazine[Frequency.Weekly]);
            Console.WriteLine("Monthly: " + magazine[Frequency.Monthly]);
            Console.WriteLine("Yearly: " + magazine[Frequency.Yearly]);

            magazine.Name = "Технологии сегодня";
            magazine.Frequency = Frequency.Weekly;
            magazine.ReleaseDate = new DateTime(2026, 12, 20);
            magazine.Circulation = 5000;
            magazine.Articles = new Article[] { new Article(new Person("Анна", "Смирнова", new DateTime(1988, 4, 12)), "Искусственный интеллект", 4.8) };
            Console.WriteLine("\n3. После присваивания свойств:");
            Console.WriteLine(magazine.ToString());

            magazine.AddArticles(
                new Article(new Person("Иван", "Петров", new DateTime(1990, 2, 5)), "Новые технологии", 4.5),
                new Article(new Person("Ольга", "Соколова", new DateTime(1985, 7, 9)), "Наука будущего", 4.9));
            Console.WriteLine("4. После AddArticles():");
            Console.WriteLine(magazine.ToString());

            Console.WriteLine("5. Сравнение времени работы массивов Article:");
            Console.Write("Введите количество строк и столбцов через пробел, запятую или точку с запятой: ");
            string[] parts = Console.ReadLine().Split(new char[] { ' ', ',', ';', ':' }, StringSplitOptions.RemoveEmptyEntries);
            int nrow = int.Parse(parts[0]);
            int ncolumn = int.Parse(parts[1]);
            Article[] one = new Article[nrow * ncolumn];
            Article[,] rectangular = new Article[nrow, ncolumn];
            Article[][] jagged = new Article[nrow][];
            for (int i = 0; i < one.Length; i++) one[i] = new Article();
            for (int i = 0; i < nrow; i++)
            {
                jagged[i] = new Article[ncolumn];
                for (int j = 0; j < ncolumn; j++)
                {
                    rectangular[i, j] = new Article();
                    jagged[i][j] = new Article();
                }
            }

            int start = Environment.TickCount;
            for (int i = 0; i < one.Length; i++) one[i].Rating = 1;
            int oneTime = Environment.TickCount - start;

            start = Environment.TickCount;
            for (int i = 0; i < nrow; i++)
                for (int j = 0; j < ncolumn; j++) rectangular[i, j].Rating = 1;
            int rectangularTime = Environment.TickCount - start;

            start = Environment.TickCount;
            for (int i = 0; i < nrow; i++)
                for (int j = 0; j < ncolumn; j++) jagged[i][j].Rating = 1;
            int jaggedTime = Environment.TickCount - start;

            Console.WriteLine("Размер: " + nrow + " x " + ncolumn + "; элементов: " + (nrow * ncolumn));
            Console.WriteLine("Одномерный массив: " + oneTime + " мс");
            Console.WriteLine("Прямоугольный двумерный массив: " + rectangularTime + " мс");
            Console.WriteLine("Ступенчатый двумерный массив: " + jaggedTime + " мс");
        }
    }
}
