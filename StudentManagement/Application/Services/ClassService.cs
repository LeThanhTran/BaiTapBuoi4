using StudentManagement.Application.Interfaces;
using StudentManagement.Domain.Entities;

namespace StudentManagement.Application.Services;

public class ClassService : IClassService
{
    private readonly IClassRepository _classRepository;
    
    public ClassService(IClassRepository classRepository)
    {
        _classRepository = classRepository;
    }
    
    public async Task<IEnumerable<Class>> GetAllClassesAsync()
    {
        return await _classRepository.GetAllAsync();
    }
    
    public async Task<Class?> GetClassByIdAsync(int id)
    {
        return await _classRepository.GetByIdAsync(id);
    }
    
    public async Task<Class> CreateClassAsync(Class classEntity)
    {
        // Business logic validation
        if (string.IsNullOrWhiteSpace(classEntity.Name))
            throw new ArgumentException("Tên lớp không được để trống");
            
        return await _classRepository.AddAsync(classEntity);
    }
}
