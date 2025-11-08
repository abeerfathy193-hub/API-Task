using BLL.DTO.Courses;
using BLL.DTO.Students;
using BLL.Model_VM;
using BLL.Model_VM.Students;
using BLL.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services.Interfaces
{
    public interface ICourseService
    {
        Task<Response<List<ViewCoursetVM>>> GetAllAsync();
        Task<Response<ViewCoursetVM>> GetByIdAsync(int id);
        Task<Response<int>> DeleteAsync(int id);
        Task<Response<bool>> CreateAsync(AddCoursetVM course);
        Task<Response<EditCoursetVM>> UpdateAsync(EditCoursetVM course);
    }
}
