using AutoMapper;
using BLL.DTO.Courses;
using BLL.DTO.Students;
using BLL.Response;
using BLL.Services.Interfaces;
using DAL.Entities;
using DAL.Repositories.Implementation;
using DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services.Implementations
{
    public class CourseService : ICourseService
    {
        private readonly ICourseRepository courseRepository;
        private readonly IMapper mapper;
        public CourseService(ICourseRepository courseRepository, IMapper mapper)
        {
            this.courseRepository = courseRepository;
            this.mapper = mapper;
        }

        public async Task<Response<bool>> CreateAsync(AddCoursetVM course)
        {
            try
            {
                await courseRepository.CreateAsync(mapper.Map<Course>(course));
                return new Response<bool>(true, null, false);
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public async Task<Response<EditCoursetVM>> UpdateAsync(EditCoursetVM course)
        {
            try
            {
                var crs = await courseRepository.UpdateAsync(mapper.Map<Course>(course));
                return new Response<EditCoursetVM>(mapper.Map<EditCoursetVM>(crs), null, false);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<Response<int>> DeleteAsync(int id)
        {
            try
            {
                await courseRepository.DeleteAsync(id);
                return new Response<int>(id, null, false);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<Response<List<ViewCoursetVM>>> GetAllAsync()
        {
            try
            {
                var crs = await courseRepository.GetAllAsync();
                if (crs.Count > 0)
                {
                    var map = mapper.Map<List<ViewCoursetVM>>(crs);
                    return new Response<List<ViewCoursetVM>>(map, null, false);
                }
                return new Response<List<ViewCoursetVM>>(null, "There is no courses to display", true);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<Response<ViewCoursetVM>> GetByIdAsync(int id)
        {
            try
            {
                var crs = await courseRepository.GetByIdAsync(id);
                if (crs != null)
                {
                    var map = mapper.Map<ViewCoursetVM>(crs);
                    return new Response<ViewCoursetVM>(map, null, false);
                }
                return new Response<ViewCoursetVM>(null, "Course not found", true);
            }
            catch (Exception ex)
            {
                throw;
            }
        }


    }
}
