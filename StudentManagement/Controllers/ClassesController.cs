using Microsoft.AspNetCore.Mvc;
using StudentManagement.Application.Interfaces;
using StudentManagement.Domain.Entities;

namespace StudentManagement.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClassesController : ControllerBase
{
    private readonly IClassService _classService;
    
    public ClassesController(IClassService classService)
    {
        _classService = classService;
    }
    
    /// <summary>
    /// GET /api/classes - Lấy danh sách tất cả lớp học
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Class>>> GetAll()
    {
        var classes = await _classService.GetAllClassesAsync();
        return Ok(classes);
    }
    
    /// <summary>
    /// GET /api/classes/{id} - Lấy thông tin chi tiết một lớp học
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Class>> GetById(int id)
    {
        var classEntity = await _classService.GetClassByIdAsync(id);
        if (classEntity == null)
            return NotFound(new { message = $"Không tìm thấy lớp học với Id = {id}" });
            
        return Ok(classEntity);
    }
    
    /// <summary>
    /// POST /api/classes - Tạo lớp học mới
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Class>> Create([FromBody] Class classEntity)
    {
        try
        {
            var createdClass = await _classService.CreateClassAsync(classEntity);
            return CreatedAtAction(nameof(GetById), new { id = createdClass.Id }, createdClass);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
