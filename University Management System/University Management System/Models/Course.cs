using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace University_Management_System.Models
{
    public class Course
    {
        [Key]
        public int courseId { get; set; } //system generated

        [Required]
        [MaxLength(10)]
        [Index(nameof(courseCode), IsUnique = true)]
        public string courseCode { get; set; }// user input

        [Required]
        [MaxLength(150)]
        public string courseTitle { get; set; }// user input

        [Required]
        [Range(1, 6)]
        public int creditHours { get; set; }// user input

        [ForeignKey("Department")]//Foreign Key
        public int departmentId { get; set; }//Foreign Key
        public Department Department { get; set; }// Navigation property


        [ForeignKey("Instructor")]//Foreign Key
        public int? instructorId { get; set; }// user input
        public Instructor Instructors { get; set; }// Navigation property

        [Required]
        [MaxLength(20)]
        public string semesterOffered { get; set; }// user input

        
        public ICollection<Enrollment> Enrollments { get; set; }//Navigation property
    }
}
