using AutoMapper;
using BLL.DTO.Students;
using BLL.Model_VM;
using BLL.Model_VM.Students;
using BLL.Response;
using BLL.Services.Interfaces;
using DAL.Entities;
using DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services.Implementations
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository studentRepository;
        private readonly IMapper mapper;
        public StudentService(IStudentRepository studentRepository, IMapper mapper)
        {
            this.studentRepository = studentRepository;
            this.mapper = mapper;
        }

        public async Task<Response<bool>> CreateAsync(AddStudentVM student)
        {
            try
            {
                await studentRepository.CreateAsync(mapper.Map<Student>(student));
                return new Response<bool>(true, null, false);
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public async Task<Response<EditStudentVM>> UpdateAsync(EditStudentVM student)
        {
            try
            {
                var std = await studentRepository.UpdateAsync(mapper.Map<Student>(student));
                return new Response<EditStudentVM>(mapper.Map<EditStudentVM>(std), null, false);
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
                await studentRepository.DeleteAsync(id);
                return new Response<int>(id, null, false);
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public async Task<Response<List<ViewStudentVM>>> GetAllAsync()
        {
            try
            {
                var stds = await studentRepository.GetAllAsync();
                if (stds.Count > 0)
                {
                    var map = mapper.Map<List<ViewStudentVM>>(stds);
                    return new Response<List<ViewStudentVM>>(map, null, false);
                }
                return new Response<List<ViewStudentVM>>(null, "There is no students to display", true);
            }
            catch (Exception ex)
            {
                throw;   
            }
        }

        public async Task<Response<List<ViewStudentVM>>> GetByCourseIdAsync(int crsId)
        {
            try
            {
                var stds = await studentRepository.GetByCourseIdAsync(crsId);
                if (stds.Count > 0)
                {
                    var map = mapper.Map<List<ViewStudentVM>>(stds);
                    return new Response<List<ViewStudentVM>>(map, null, false);
                }
                return new Response<List<ViewStudentVM>>(null, "There is no Students in this course", true);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<Response<ViewStudentVM>> GetByIdAsync(int id)
        {
            try
            {
                var std = await studentRepository.GetByIdAsync(id);
                if (std != null)
                {
                    var data = mapper.Map<ViewStudentVM>(std);
                    return new Response<ViewStudentVM>(data, null, false);
                }
                return new Response<ViewStudentVM>(null, "Student not found", true);
            }
            catch (Exception ex)
            {
                throw;
            }
        }


    }
}
