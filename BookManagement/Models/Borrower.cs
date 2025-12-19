using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BOOKMANAGEMENT.Models
{
    public class Borrower
    {

            [Key]
            public int BorrowerId { get; set; }

            [Required]
            [MaxLength(150)]
            public string FullName { get; set; }

            [MaxLength(100)]
            public string Phone { get; set; }

            public virtual ICollection<Borrowing> Borrowings { get; set; }
        }
    }

