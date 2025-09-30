using System;
using Microsoft.EntityFrameworkCore;


namespace SQL_Lesson_3
{
    public class ApplicationContext : DbContext
    {
        public DbSet<Book> Books => Set<Book>(); //Нужно, чтоб book вообще стал частью db (через него мы и будем редактировать данные)

        public ApplicationContext() //наследник DbContext, нужен, чтоб настроить подключение к базе и её составляющих + маппинг датблиц
        {
            Database.EnsureCreated(); //makes sure, чтоб файл db есть, если нет - создаёт его
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) 
            => optionsBuilder.UseSqlite("DataSource=Database_1.db"); //метод, нужный для настройки подключения db с файла 
    }

}