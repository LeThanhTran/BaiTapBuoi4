using StudentManagement.Application.Interfaces;
using StudentManagement.Domain.Entities;

namespace StudentManagement.Application.Services;

public class StudentService : IStudentService
{
    private readonly IStudentRepository _studentRepository;
    
    public StudentService(IStudentRepository studentRepository)
    {
        _studentRepository = studentRepository;
    }
    
    public async Task<IEnumerable<Student>> GetAllStudentsAsync()
    {
        return await _studentRepository.GetAllAsync();
    }
    
    public async Task<Student?> GetStudentByIdAsync(int id)
    {
        return await _studentRepository.GetByIdAsync(id);
    }
    
    public async Task<Student> CreateStudentAsync(Student student)
    {
        // Business logic validation
        if (string.IsNullOrWhiteSpace(student.FullName))
            throw new ArgumentException("Họ tên không được để trống");
            
        if (string.IsNullOrWhiteSpace(student.Email))
            throw new ArgumentException("Email không được để trống");
            
        if (student.DateOfBirth > DateTime.Now)
            throw new ArgumentException("Ngày sinh không hợp lệ");
            
        return await _studentRepository.AddAsync(student);
    }
    
    public async Task<Student?> UpdateStudentAsync(int id, Student student)
    {
        var existingStudent = await _studentRepository.GetByIdAsync(id);
        if (existingStudent == null)
            return null;
            
        // Business logic validation
        if (string.IsNullOrWhiteSpace(student.FullName))
            throw new ArgumentException("Họ tên không được để trống");
            
        if (string.IsNullOrWhiteSpace(student.Email))
            throw new ArgumentException("Email không được để trống");
            
        if (student.DateOfBirth > DateTime.Now)
            throw new ArgumentException("Ngày sinh không hợp lệ");
        
        existingStudent.FullName = student.FullName;
        existingStudent.Email = student.Email;
        existingStudent.DateOfBirth = student.DateOfBirth;
        existingStudent.ClassId = student.ClassId;
        
        return await _studentRepository.UpdateAsync(existingStudent);
    }
    
    public async Task<bool> DeleteStudentAsync(int id)
    {
        return await _studentRepository.DeleteAsync(id);
    }
}
