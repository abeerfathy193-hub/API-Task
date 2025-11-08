using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Entities
{
    public class Student
    {
        public int Id { get; private set; }
        public string FullName { get; private set; }
        public string Email { get; private set; }
        public DateTime? EnrollmentDate { get; private set; }
        [ForeignKey("Course")]
        public int? CourseId { get; private set; }
        public Course Course { get; private set; }
        public Student() { 
            this.EnrollmentDate = DateTime.Now;
        }
        public void Update(Student student)
        {
            this.FullName = student.FullName;
            this.Email = student.Email;
            this.CourseId = student.CourseId;
        }

    }
}
