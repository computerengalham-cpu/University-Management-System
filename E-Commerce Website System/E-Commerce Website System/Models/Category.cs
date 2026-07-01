using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce_Website_System_.Models
{
    public class Category
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public  int categoryId { set; get; }//system generated


        [Required]
        [Index(IsUnique = true)]
        [MaxLength(100)]
        public  string categoryName { set; get; }//user input

    
        [MaxLength(500)]
        public  string? description { set; get; }//user input


        [MaxLength(300)]
        public  string? imageUrl { set; get; }//user input

        public ICollection<Product> Products { get; set; }//Navigation property
    }
}
