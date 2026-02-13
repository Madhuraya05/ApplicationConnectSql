using ApplicationConnectSql.DTOs;
using ApplicationConnectSql.Interfaces;
using ApplicationConnectSql.Models;
using ApplicationConnectSql.Repositories.Interfaces;
using ApplicationConnectSql.Services.Interfaces;
using AutoMapper;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ApplicationConnectSql.Services
{
    public class PagedResult<T>
    {
        public List<T> Items { get; set; } = [];
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages =>
            (int)Math.Ceiling((double)TotalCount / PageSize);
    }
    public class StudentService : IStudentServicecs
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ILogger<StudentService> logger;

        //private readonly IStudentRepository repo;
        private readonly IMapper mapper;

        public StudentService(IUnitOfWork unitOfWork,ILogger<StudentService> logger ,IMapper mapper)
        {
            this.unitOfWork = unitOfWork;
            this.logger = logger;
            //this.repo = repo;
            this.mapper = mapper;

        }

        public async Task<PagedResult<StudentResponseDto>> GetAll(StudentQueryDto query)
        {
            logger.LogDebug("Fetching student from database");
            //var students = unitOfWork.Students.GetAll();
            var students = unitOfWork.Students.Query();

            // searching
            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                logger.LogInformation("seraching student with {Search}", query.Search);
                students = students.Where(s => s.Name.ToLower().Contains(query.Search.ToLower()));
            }

            //filtering
            if (query.MinAge.HasValue)
            {
                students = students.Where(s => s.Age >= query.MinAge);
            }
            if (query.MaxAge.HasValue)
            {
                students = students.Where(s => s.Age <= query.MaxAge);
            }

            //sorting Ternary null-conditional operator 
            students = query.SortBy?.Trim().ToLower()
            switch
            {
                "name" => query.Desc ? students.OrderByDescending(s => s.Name) : students.OrderBy(s => s.Name),
                "age" => query.Desc ? students.OrderByDescending(s=>s.Age):students.OrderBy(s=>s.Age),
                
                _=>query.Desc?students.OrderByDescending(s=>s.Id):students.OrderBy(s=>s.Id)
            };

            var totalCount = await students.CountAsync();
            logger.LogInformation("Fetched count {Count}", totalCount);
            //pagination
            //var pageNumber = query.PageNumber <= 0 ? 1 : query.PageNumber;
            //var pageSize = query.PageSize <= 0 ? 10 : query.PageSize;
            var pageNumber = query.PageNumber;
            var pageSize = query.PageSize;

            students = students
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize);

            var list = await students.ToListAsync();

            return new PagedResult<StudentResponseDto>
            {
                Items = mapper.Map<List<StudentResponseDto>>(list),
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }

        public StudentResponseDto Create(StudentRequestDto request)
        {
            var student=mapper.Map<Student>(request);
            student.IsDeleted = false;

            unitOfWork.Students.Add(student);
            unitOfWork.Save();

            return mapper.Map<StudentResponseDto>(student);
        }

        StudentResponseDto IStudentServicecs.Update(int id, StudentRequestDto request)
        {
            var student = unitOfWork.Students.GetById(id);
            if (student == null)
            {
                throw new Exception("student not found");
            }

            mapper.Map(request,student);
            unitOfWork.Students.Update(student);
            unitOfWork.Save();
            return mapper.Map<StudentResponseDto>(student);
        }

        void IStudentServicecs.Delete(int id)
        {
            var student = unitOfWork.Students.GetById(id);
            if (student == null)
            {
                throw new Exception("student not found");
             }
            student.IsDeleted = true;
            unitOfWork.Students.Update(student);
            unitOfWork.Save();
        }
    }
}
