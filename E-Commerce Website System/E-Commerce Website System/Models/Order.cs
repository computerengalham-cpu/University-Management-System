using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce_Website_System_.Models
{
    public class Order
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public  int orderId { set; get; }//system generated

        [ForeignKey("User")]
        public  int userId { set; get; }//Foreign Key
        public User user { get; set; }//Navigation property

        [Required]
        public  DateTime orderDate { set; get; } //system generated

        [Required]
        [Range(0, double.MaxValue)]
        public  decimal totalAmount { set; get; }//calculated

        [Required]
        [MaxLength(30)]
        public  string status { set; get; } = "Pending";//default value

        [Required]
        [MaxLength(300)]
        public  string shippingAddress { set; get; }//user input

        [Required]
        [MaxLength(50)]
        public  string paymentMethod { set; get; }//user input

        public ICollection<OrderProduct> OrderProducts { get; set; }//Navigation property
    }
}
