using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce_Website_System_.Models
{
    public class Review
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public  int reviewId { set; get; }//system generated

        [ForeignKey("User")]
        public  int userId { set; get; }//ForeignKey
        public User user { set; get; }//Navigation property

        [ForeignKey("Product")]
        public  int productId { set; get; }//ForeignKey
        public Product product { set; get; }//Navigation property

        [Required]
        [Range(1,5)]
        public  int rating { set; get; }//user input

        [MaxLength(1000)]
        public  string? comment { set; get; }//user input

        [Required]
        public  DateTime reviewDate { set; get; }//system generated
    }
}
