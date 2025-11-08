using DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repositories.Interfaces
{
    public interface IStudentRepository
    {
        Task<List<Student>> GetAllAsync();
        Task<Student?> GetByIdAsync(int id);
        Task<List<Student>> GetByCourseIdAsync(int crsId);
        Task DeleteAsync(int id);
        Task CreateAsync(Student student);
        Task<Student> UpdateAsync(Student student);
    }
}
