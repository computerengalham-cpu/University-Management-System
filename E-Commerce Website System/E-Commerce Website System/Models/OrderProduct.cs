using Castle.Components.DictionaryAdapter;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KeyAttribute = System.ComponentModel.DataAnnotations.KeyAttribute;

namespace E_Commerce_Website_System_.Models
{
    public class OrderProduct
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderProductId { set; get; }//system generated
        
        [ForeignKey("Order")]
        public int orderId { set; get; }//system generated
        public Order order { get; set; }//Navigation property


        [ForeignKey("Product")]
        public int productId { set; get; }//system generated
        public Product product { get; set; }//Navigation property

        [Required]
        [Range(1,999)]
        public int quantity { set; get; }//user input
    }
}
