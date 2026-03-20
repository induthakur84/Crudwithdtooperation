using Crudwithdtooperation.DTO;
using Crudwithdtooperation.Service.IService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Crudwithdtooperation.Controllers
{

    // here we can implement abstraction

    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _studentService;

        //this is constructor
        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;

        }


        [HttpGet("GetAll")]

        public async Task<IActionResult> GetAllStudents()
        {
            var students = await _studentService.GetAll();
            return Ok(students);
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var student= await _studentService.GetById(id);
            if (student == null)
            {
                return NotFound();
            }
            return Ok(student);
        }

        [HttpPost("Add")]
        public async Task<IActionResult> Create (StudentCreateDto studentCreateDto)

        {
            var createdStudent= await   _studentService.Create(studentCreateDto);
            return Ok(createdStudent);
        }

        [HttpPut("Update/{id}")]
        public async Task<IActionResult> Update (int id, StudentUpdateDto studentUpdateDto)
        {
            var updatedStudent= await _studentService.Update(id, studentUpdateDto);
            if(updatedStudent == null)
            {
                return NotFound();
            }
            return Ok(updatedStudent);
        }

        [HttpDelete("Delete")]
        public async Task<IActionResult> Delete(int id)
        {
            var isDeleted= await _studentService.Delete(id);
            if(!isDeleted)
            {
                return NotFound();
            }
            return Ok(isDeleted);
        }
    }
}
