using Microsoft.EntityFrameworkCore;
using SQL_Lesson_3;
using System;
using static System.Reflection.Metadata.BlobBuilder;

using (ApplicationContext db = new ApplicationContext()) //создаём обьект контекста базы данных
{
    //создаём обьекты для таблицы/столбов
    Book Берсерк = new Book() { bookName = "Берсерк", bookPlotNumber = 400, bookReleaseYear = 1990 };
    Book Клеймор = new Book() { bookName = "Клеймор", bookPlotNumber = 120, bookReleaseYear = 2000 };
    Book Урод = new Book() { bookName = "Урод", bookPlotNumber = 19, bookReleaseYear = 2025 };

    List<Book> NewBooks = new List<Book>();
    NewBooks.AddRange(Берсерк, Клеймор, Урод);
    List<Book> BooksToAdd = new List<Book>();


    BooksToAdd.AddRange(NewBooks.Where(x => !db.Books.Any(y => y.bookName == x.bookName)).ToList());

    foreach (Book u in BooksToAdd)
    {
        db.Books.Add(u);
    }

    
    db.SaveChanges();
        
    Console.WriteLine("Список обьектов:");
    foreach (Book a in db.Books)
    {
        Console.WriteLine($"{a.bookName} - {a.bookPlotNumber} глав - {a.bookReleaseYear} год");
    }
}