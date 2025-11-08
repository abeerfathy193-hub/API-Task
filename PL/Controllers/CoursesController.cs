using BLL.DTO.Courses;
using BLL.Model_VM;
using BLL.Model_VM.Students;
using BLL.Services.Implementations;
using BLL.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService courseService;
        public CoursesController(ICourseService courseService) {
            this.courseService = courseService;
        }
        [HttpGet("Courses")]
        public async Task<IActionResult> Get() {
            try
            {
                var result = await courseService.GetAllAsync();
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
        [HttpGet("Courses/{Id}")]
        public async Task<IActionResult> GetbyId([FromRoute] int Id)
        {
            try
            {
                var result = await courseService.GetByIdAsync(Id);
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
        [HttpDelete("Courses/{Id}")]
        public async Task<IActionResult> Delete([FromRoute] int Id)
        {
            try
            {
                var result = await courseService.DeleteAsync(Id);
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
        [HttpPost("Courses")]
        public async Task<IActionResult> Create([FromBody] AddCoursetVM course)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var result = await courseService.CreateAsync(course);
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
        [HttpPut("Courses/{Id}")]
        public async Task<IActionResult> Update([FromRoute] int Id, [FromBody] EditCoursetVM course)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    course.Id = Id;
                    var result = await courseService.UpdateAsync(course);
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
    }
}
