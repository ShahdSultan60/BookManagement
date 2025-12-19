using BOOKMANAGEMENT.Models;
using System;
using System.ComponentModel.DataAnnotations;

namespace BOOKMANAGEMENT.Models
{
    public class Borrowing
    {
        [Key]
        public int BorrowingID { get; set; }

        [Required]
        public int BookID { get; set; }

        public virtual Book Book { get; set; }

        [Required]
        public int BorrowerID { get; set; }
        public virtual Borrower Borrower { get; set; }

        public DateTime BorrowDate { get; set; }
        public DateTime? ReturnDate { get; set; }  // null إذا لم يعد الكتاب بعد

        public DateTime DueDate { get; set; }
        // حالة الإرجاع - اختياري
        public bool IsReturned { get; set; }
        public string Address { get; internal set; }
        public string Email { get; internal set; }
        public string Phone { get; internal set; }
        public string FullName { get; internal set; }
    }
}



 

