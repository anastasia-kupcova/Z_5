using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadanie_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Задача 1
            Console.WriteLine("Задача 1:");
            Console.WriteLine();

            Book book1 = new Book();

            book1.title = "Война и мир";
            book1.pages = 1200;

            Book book2 = new Book();

            book2.title = "1984";
            book2.pages = 300;

            Book book3 = new Book();

            book3.pages = 500;

            book1.GetInfo();
            book2.GetInfo();
            book3.GetInfo();

            Console.WriteLine();

            //Задача 2
            Console.WriteLine("Задача 2:");
            Console.WriteLine();

            Student student1 = new Student();
            Student student2 = new Student("Мария");
            Student student3 = new Student("Мария", 20);

            student1.PrintInfo();
            student2.PrintInfo();
            student3.PrintInfo();

            Console.WriteLine();

            //Задача 3
            Console.WriteLine("Задача 3:");
            Console.WriteLine();

            Car car1 = new Car { brand = "Toyota", model = "Camry", year = 2020 };
            Car car2 = new Car { brand = "BMW", model = "X5", year = 2022 };
            Car car3 = new Car { brand = "Lada", model = "Vesta" };

            car1.InfMash();
            car2.InfMash();
            car3.InfMash();

            Console.WriteLine();

            //Задача 4
            Console.WriteLine("Задача 4:");
            Console.WriteLine();

            Triangle triangle1 = new Triangle(3, 4, 5);
            Triangle triangle2 = new Triangle(1, 2, 4);

            triangle1.PrintSides();
            Console.WriteLine($"Треугольник: {triangle1.IsValid()}");

            triangle2.PrintSides();
            Console.WriteLine($"Треугольник: {triangle2.IsValid()}");

            Console.WriteLine();

            //Задача 5
            Console.WriteLine("Задача 5:");
            Console.WriteLine();

            Point point1 = new Point(10, 20);
            Point point2 = new Point(5, 7);

            var (x, y) = point1;
            Console.WriteLine($"x = {x}, y = {y}");

            var (_, onlyY) = point1;
            Console.WriteLine($"(только) y = {y}");
        }
    }
}
