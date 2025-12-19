using BOOKMANAGEMENT.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BOOKMANAGEMENT.Models

{
    public class Book
    {
        [Key]
        public int BookId { get; set; }      // رقم الكتاب (مفتاح أساسي 

        [Required]
        [MaxLength(200)]
        public string bookTitle { get; set; }    // عنوان الكتاب

        [Required]
        [MaxLength(150)]
        public string Author { get; set; }   // اسم المؤلف

        public decimal Price { get; set; } // السعر

        public String Rating { get; set; }      //التقيم 

        public int Quantity { get; set; }    // الكمية المتاحة

        public DataTime DateAdded { get; set; }

        public bool IsAvailable => Quantity > 0;

        SqlConnection connection = new SqlConnection(@"Data Source=DESKTOP-9F1R3AQ\SQLEXPRESS;Initial Catalog=LibraryDB;Integrated Security=True");

        public Author Authors { get; set; }
        public Category Category { get; set; }
        public ICollection<Borrowing> Borrowings { get; set; }

        public string ook { get; set; }

    }
}










