using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace University_Management_System.Models
{
    public class Enrollment
    {
        [Key]
        public int enrollmentId { get; set; } //system generated


        [ForeignKey("Student")]//Foreign Key
        public int studentId { get; set; }
        public Student Student { get; set; }


        [ForeignKey("Course")]//Foreign Key
        public int courseId { get; set; }
        public Course Course { get; set; }


        [Required]
        public DateTime enrollmentDate { get; set; }// user input

        
        [MaxLength(2)]
        public string? finalGrade { get; set; }// user input

        [Required]
        [MaxLength(20)]
        public string status { get; set; } = "In Progress";//Default value
    }
}
