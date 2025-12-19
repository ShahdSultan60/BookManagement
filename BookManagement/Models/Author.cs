using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BOOKMANAGEMENT.Models
{
    public class Author
    {
        [Key]
        public int AuthorId { get; set; }

        [Required]
        [MaxLength(150)]
        public string Name { get; set; }

        // العلاقة العكسية
        public virtual ICollection<Book> Books { get; set; }
    }

}

