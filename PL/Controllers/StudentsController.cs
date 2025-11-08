using BLL.Model_VM;
using BLL.Model_VM.Students;
using BLL.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService studentService;
        public StudentsController(IStudentService studentService) {
            this.studentService = studentService;
        }
        [Authorize(Roles = "Admin")]
        [HttpGet("Students")]
        public async Task<IActionResult> Get()
        {
            try
            {
                var result = await studentService.GetAllAsync();
                if (!result.HavingError)
                    return Ok(result.result);
                else
                    return NotFound(result.ErrorMessage);
            }
            catch (Exception ex) {
                throw new Exception(ex.Message);
            }

        }
        [HttpGet("Students/{Id}")]
        public async Task<IActionResult> GetbyId([FromRoute] int Id)
        {
            try
            {
                var result = await studentService.GetByIdAsync(Id);
                if (!result.HavingError)
                    return Ok(result.result);
                else
                    return NotFound(result.ErrorMessage);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpDelete("Students/{Id}")]
        public async Task<IActionResult> Delete([FromRoute] int Id)
        {
            try
            {
                var result = await studentService.DeleteAsync(Id);
                if (!result.HavingError)
                    return NoContent();
                else
                    return NotFound(result.ErrorMessage);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpPost("Students")]
        public async Task<IActionResult> Create([FromBody] AddStudentVM student)
        {
            try
            {
                if (ModelState.IsValid) { 
                    var result = await studentService.CreateAsync(student);
                    if (!result.HavingError)
                        return Created();
                    else
                        return NotFound(result.ErrorMessage);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpPut("Students/{Id}")]
        public async Task<IActionResult> Update([FromRoute] int Id, [FromBody] EditStudentVM student)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    student.Id = Id;
                    var result = await studentService.UpdateAsync(student);
                    if (!result.HavingError)
                        return Ok(result.result);
                    else
                        return NotFound(result.ErrorMessage);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpGet("FilterStudents")]
        public async Task<IActionResult> GetbyCourseId([FromQuery] int CourseId)
        {
            try
            {
                var result = await studentService.GetByCourseIdAsync(CourseId);
                if (!result.HavingError)
                    return Ok(result.result);
                else
                    return NotFound(result.ErrorMessage);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
