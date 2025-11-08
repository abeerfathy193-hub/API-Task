using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Model_VM
{
    public class AddStudentVM
    {
        [Required]
        public string FullName { get; set; }
        [Required]
        public string Email { get; set; }
        public int? CourseId { get; set; }
    }
}
