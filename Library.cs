using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace SQL_Lesson_3
{
    public class Book
    {
        [Key]
        public string? bookName { get; set; }
        public int bookPlotNumber { get; set;}
        public int bookReleaseYear { get; set; }

    }
}
