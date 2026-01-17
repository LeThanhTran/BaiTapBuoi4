using Microsoft.AspNetCore.Mvc;
using StudentManagement.Application.Interfaces;
using StudentManagement.Domain.Entities;

namespace StudentManagement.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly IStudentService _studentService;
    
    public StudentsController(IStudentService studentService)
    {
        _studentService = studentService;
    }
    
    /// <summary>
    /// GET /api/students - Lấy danh sách tất cả sinh viên
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Student>>> GetAll()
    {
        var students = await _studentService.GetAllStudentsAsync();
        return Ok(students);
    }
    
    /// <summary>
    /// GET /api/students/{id} - Lấy thông tin chi tiết một sinh viên
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Student>> GetById(int id)
    {
        var student = await _studentService.GetStudentByIdAsync(id);
        if (student == null)
            return NotFound(new { message = $"Không tìm thấy sinh viên với Id = {id}" });
            
        return Ok(student);
    }
    
    /// <summary>
    /// POST /api/students - Thêm sinh viên mới
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Student>> Create([FromBody] Student student)
    {
        try
        {
            var createdStudent = await _studentService.CreateStudentAsync(student);
            return CreatedAtAction(nameof(GetById), new { id = createdStudent.Id }, createdStudent);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
    
    /// <summary>
    /// PUT /api/students/{id} - Cập nhật thông tin sinh viên
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<Student>> Update(int id, [FromBody] Student student)
    {
        try
        {
            var updatedStudent = await _studentService.UpdateStudentAsync(id, student);
            if (updatedStudent == null)
                return NotFound(new { message = $"Không tìm thấy sinh viên với Id = {id}" });
                
            return Ok(updatedStudent);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
    
    /// <summary>
    /// DELETE /api/students/{id} - Xóa sinh viên
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var result = await _studentService.DeleteStudentAsync(id);
        if (!result)
            return NotFound(new { message = $"Không tìm thấy sinh viên với Id = {id}" });
            
        return Ok(new { message = "Xóa sinh viên thành công" });
    }
}
