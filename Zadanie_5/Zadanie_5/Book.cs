using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadanie_5
{
    internal class Book
    {
        public string title;
        public int pages;

        public Book()
        {
            title = "Неизвестно";
        }

        public void GetInfo()
        {
            Console.WriteLine($"Книга: {title}, страниц: {pages}");
        }
    }
}
