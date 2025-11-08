using BLL.DTO.Students;
using BLL.Model_VM;
using BLL.Model_VM.Students;
using BLL.Response;
using DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services.Interfaces
{
    public interface IStudentService
    {
        Task<Response<List<ViewStudentVM>>> GetAllAsync();
        Task<Response<ViewStudentVM>> GetByIdAsync(int id);
        Task<Response<List<ViewStudentVM>>> GetByCourseIdAsync(int crsId);
        Task<Response<int>> DeleteAsync(int id);
        Task<Response<bool>> CreateAsync(AddStudentVM student);
        Task<Response<EditStudentVM>> UpdateAsync(EditStudentVM student);
    }
}
