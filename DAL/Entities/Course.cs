using DAL.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Entities
{
    public class Course
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public string Description { get; private set; }
        [Column(TypeName = "varchar(20)")]
        public CourseLevel Level { get; private set; }
        public void Update(Course course)
        {
            this.Name = course.Name;
            this.Description = course.Description;
            this.Level = course.Level;
        }

    }
}
