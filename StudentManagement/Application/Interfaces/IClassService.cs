using StudentManagement.Domain.Entities;

namespace StudentManagement.Application.Interfaces;

public interface IClassService
{
    Task<IEnumerable<Class>> GetAllClassesAsync();
    Task<Class?> GetClassByIdAsync(int id);
    Task<Class> CreateClassAsync(Class classEntity);
}
