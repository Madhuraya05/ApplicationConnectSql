using ApplicationConnectSql.DTOs;

namespace ApplicationConnectSql.Services.Interfaces
{
    public interface IStudentServicecs
    {
        Task<PagedResult<StudentResponseDto>> GetAll(StudentQueryDto query);
        StudentResponseDto Create(StudentRequestDto request);
        StudentResponseDto Update(int id,StudentRequestDto request);
        void Delete(int id);
    }
}