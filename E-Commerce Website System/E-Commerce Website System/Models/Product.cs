using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce_Website_System_.Models
{
    public class Product
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public  int productId { set; get; }//system generated


        [Required]
        [MaxLength(150)]
        public  string productName { set; get; }//user input

        [MaxLength(1000)]
        public  string? description { set; get; }//user input

        [Required]
        [Range(0.1,double.MaxValue)]
        public  decimal price { set; get; }//user input

        [Required]
        [Range(0, int.MaxValue)]
        public  int stockQuantity { set; get; } = 0;//default value

        [MaxLength(300)]
        public  string? imageUrl { set; get; }//user input

        [ForeignKey("Category")]
        public  int categoryId { set; get; }
        public Category category { set; get; }//Navigation property

        [Required]
        public  DateTime createdAt { set; get; }//user input
        public bool isAvailable { set; get; } = true;//user input

        public ICollection<Review> Reviews { get; set; }//Navigation property

        public ICollection<OrderProduct> OrderProducts { get; set; }//Navigation property
    }
}
