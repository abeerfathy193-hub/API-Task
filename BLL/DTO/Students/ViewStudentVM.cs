using DAL.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTO.Students
{
    public class ViewStudentVM
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public DateTime? EnrollmentDate { get; set; }
        public string CourseName { get; set; }
    }
}
