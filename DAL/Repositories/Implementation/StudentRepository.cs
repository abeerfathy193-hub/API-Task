using DAL.Database;
using DAL.Entities;
using DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repositories.Implementation
{
    public class StudentRepository : IStudentRepository
    {
        private readonly ApplicationDBContext _context;
        public StudentRepository(ApplicationDBContext context)
        {
            this._context = context;
        }
        public async Task CreateAsync(Student student)
        {
            try
            {
                await _context.Students.AddAsync(student);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task DeleteAsync(int id)
        {
            try
            {
                var std = await _context.Students.Where(s => s.Id == id).FirstOrDefaultAsync();
                if (std != null)
                {
                    _context.Students.Remove(std);
                    await _context.SaveChangesAsync();
                }
                else
                    throw new Exception("Student not found!");
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<List<Student>> GetAllAsync()
        {
            try
            {
                return await _context.Students.Include(c => c.Course).ToListAsync();
            }
            catch (Exception ex) {
                throw;
            }
        }

        public async Task<List<Student>> GetByCourseIdAsync(int crsId)
        {
            try
            {
                return await _context.Students.Where(s => s.CourseId == crsId).Include(c => c.Course).ToListAsync();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<Student?> GetByIdAsync(int id)
        {
            try
            {
                return await _context.Students.Where(s => s.Id == id).Include(c=> c.Course).FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<Student> UpdateAsync(Student student)
        {
            try
            {
                var std = await _context.Students.Where(s => s.Id == student.Id).FirstOrDefaultAsync();
                if (std != null)
                {
                    std.Update(student);
                    await _context.SaveChangesAsync();
                    return std;
                }
                else
                    throw new Exception("Student not found!");
            }
            catch (Exception ex)
            {
                throw;
            }
        }

    }
}
