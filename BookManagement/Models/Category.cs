using BOOKMANAGEMENT.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BOOKMANAGEMENT.Models
{
    public class Category
    
    {
         [Key]
            public int CategoryId { get; set; }

            [Required]
            [MaxLength(120)]
            public string CategoryName { get; set; }

            public virtual ICollection<Book> Books { get; set; }
            
        }
    }

