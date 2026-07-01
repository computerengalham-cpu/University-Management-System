using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce_Website_System_.Models
{
    public class User
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public  int userId { set; get; }//system generated

        [Required]
        [Index(IsUnique=true)]
        [MaxLength(50)]
        public  string username { set; get; }//user input


        [Required]
        [Index(IsUnique = true)]
        [MaxLength(150)]
        public  string email { set; get; }//user input

        [Required]
        [MaxLength(256)]
        public  string passwordHash { set; get; }//user input


        [Required]
        [MaxLength(100)]
        public  string fullName { set; get; }//user input

        [MaxLength(20)]
        public  string? phoneNumber { set; get; }//user input


        [MaxLength(300)]
        public  string? address { set; get; }//user input

        [Required]
        public  DateTime registrationDate { set; get; }//user input


        public  bool isActive { set; get; } = true;//default value

        public ICollection<Order> Orders { get; set; }//Navigation property

        public ICollection<Review> Reviews { get; set; }//Navigation property
    }
}
