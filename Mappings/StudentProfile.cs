using ApplicationConnectSql.DTOs;
using ApplicationConnectSql.Models;
using AutoMapper;

namespace ApplicationConnectSql.Mappings
{
    public class StudentProfile: Profile
    {
        public StudentProfile()
        {
            CreateMap<Student, StudentResponseDto>();

            CreateMap<StudentRequestDto, Student>();
        }
    }
}
