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
    public class CourseRepository : ICourseRepository
    {
        private readonly ApplicationDBContext _context;
        public CourseRepository(ApplicationDBContext context)
        {
            this._context = context;
        }
        public async Task CreateAsync(Course course)
        {
            try
            {
                await _context.Courses.AddAsync(course);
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
                var crs = await _context.Courses.Where(c => c.Id == id).FirstOrDefaultAsync();
                if (crs != null)
                {
                    _context.Courses.Remove(crs);
                    await _context.SaveChangesAsync();
                }
                else
                    throw new Exception("Course not found!");
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<List<Course>> GetAllAsync()
        {
            try
            {
                return await _context.Courses.ToListAsync();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<Course?> GetByIdAsync(int id)
        {
            try
            {
                return await _context.Courses.Where(c=> c.Id == id).FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<Course> UpdateAsync(Course course)
        {
            try
            {
                var crs = await _context.Courses.Where(c => c.Id == course.Id).FirstOrDefaultAsync();
                if (crs != null)
                {
                    crs.Update(course);
                    await _context.SaveChangesAsync();
                    return crs;
                }
                else
                    throw new Exception("Course not found!");
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
