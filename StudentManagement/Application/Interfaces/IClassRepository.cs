using StudentManagement.Domain.Entities;

namespace StudentManagement.Application.Interfaces;

public interface IClassRepository
{
    Task<IEnumerable<Class>> GetAllAsync();
    Task<Class?> GetByIdAsync(int id);
    Task<Class> AddAsync(Class classEntity);
}
