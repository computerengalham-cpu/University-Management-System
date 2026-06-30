using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace University_Management_System.Models
{
    public class Student
    {
        [Key]
        public int studentId { get; set; } //system generated

        [Required]
        [MaxLength (100)]
        public string fullName { get; set; }// user input


        [Required]
        [MaxLength(150)]
        [Index(nameof(email),IsUnique= true)]
        public string email { get; set; }// user input

        [MaxLength(20)]
        public string? phoneNumber { get; set; }// user input

        [Required]
        public DateTime dateOfBirth { get; set; }// user input

        [Required]
        [Range(2000,2030)]
        public int enrollmentYear { get; set; }// user input

        [Range(0.0,4.0)]
        public decimal gpa { get; set; } = 0.0m;//Default value

       
        public ICollection<Enrollment> Enrollments { get; set; }//Navigation property
    }
}
