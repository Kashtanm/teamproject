using System;
using System.Text;

namespace TeamProject
{
    // Общий Main: запускает обе части командного проекта.
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Part1.Part1Demo.Run();
            Console.WriteLine();
            Part2.Part2Demo.Run();
        }
    }
}
