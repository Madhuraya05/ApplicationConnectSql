using ApplicationConnectSql.DTOs;
using ApplicationConnectSql.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MySqlX.XDevAPI.Common;
using System.Text.Json;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace ApplicationConnectSql.Controllers
{
    [Authorize]
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentServicecs service;
        private readonly ILogger<StudentsController> logger;

        //        private readonly SchoolDbContext _context;
        //private readonly IStudentRepository repo;
        //private readonly IMapper mapper;


        public StudentsController(IStudentServicecs service,ILogger<StudentsController> logger)
        {
            //this.repo = repo;
            //this.mapper = mapper;
            this.service = service;
            this.logger = logger;
        }

        [HttpGet("all")]
        public  async Task<IActionResult> GetAllStudents([FromQuery] StudentQueryDto query)
        {
            logger.LogInformation("GeALLStudents called with {@Query}", query);
            try
            {
                var result = await service.GetAll(query);
            

                logger.LogInformation(
                    "Students fetched: {Result}",
                    JsonSerializer.Serialize(result)
                );

                return Ok(result);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error while fetching students");
                return StatusCode(500, "Interanal Server Error");
            }
            //var students = repo.GetAll();
            //    .Select(s=>new StudentResponseDto
            //{
            //    Id=s.Id,
            //Name=s.Name,
            //Age=s.Age,
            //Email=s.Email,
            //})
            //.ToList();
            //var response = mapper.Map<List<StudentResponseDto>>(students);
            //return Ok(response);
        }
        

        [HttpPost("create")]
        public IActionResult CreateStudent([FromBody] StudentRequestDto request)
        {
            var result= service.Create(request);
            logger.LogInformation("Student create with {@Result}", result);
            return CreatedAtAction(nameof(GetAllStudents), result);

            //var student = new Student
            //{
                //Name = request.Name,
                //Age = request.Age,
                //Email = request.Email,
                //IsDeleted = false
            //};
            //var student = mapper.Map<Student>(request);
            //repo.Add(student);
            //repo.save();

            //var response = new StudentResponseDto
            //{
                //Id = student.Id,
                //Name = student.Name,
                //Age = student.Age,
                //Email = student.Email
            //};
            //var response=mapper.Map<StudentResponseDto>(student);
            //return CreatedAtAction(nameof(GetAllStudents), response);
        }


        //upsert update if exist or insert if notexist
        [HttpPut("{id}")]
        public IActionResult UpdateStudent(int id, [FromBody] StudentRequestDto request)
        {
            var result = service.Update(id, request);
            logger.LogInformation("Student update with {@Result}", result);
            return Ok(result);
            //var student = repo.GetById(id);

            //if (student == null)
                //return NotFound("Student not found");

            //student.Name = request.Name;
            //student.Age = request.Age;
            //student.Email = request.Email;

            //mapper.Map(request, student);

            //repo.Update(student);
            //repo.save();

            //var response = new StudentResponseDto
            //{
            //    Id = student.Id,
            //    Name = student.Name,
            //    Age = student.Age,
            //    Email = student.Email
            //};
            //var response=mapper.Map<StudentResponseDto>(student);
            //return Ok(response);
        }

        [HttpDelete("del/{id}")]
        public IActionResult DeleteStudent(int id)
        {
            service.Delete(id);
            logger.LogInformation("Student deleted ");
            return Ok();
            //var student = repo.GetById(id);

            //if (student == null)
            //{
            //    return NotFound($"Student with id {id} not found");
            //}
            //student.IsDeleted = true;
            //repo.Update(student);
            //repo.save();

            //return Ok($"student with this {id} is deleted successfully");
        }
    }
    [ApiController]
    [ApiVersion("2.0")]
    [Route("api/v{version:apiVersion}/students")]
    public class StudentsV2Controller : ControllerBase
    {
        private readonly IStudentServicecs service;

        public StudentsV2Controller(IStudentServicecs service)
        {
            this.service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetStudents(
            [FromQuery] StudentQueryDto query)
        {
            var result = await service.GetAll(query);
            return Ok(result); // PagedResult<T>
        }
    }
}
//IEnumerable<T> represents a collection in memory that can be iterated using foreach.
//Part of System.Collections
//Works with in-memory data
//Uses LINQ to Objects
//Data is usually already fetched
//LINQ operations (Where, Select) run in C# memory
//Cannot translate queries to SQL
//Suitable for small datasets

//IQueryable<T> represents a query definition, not actual data.
//Part of System.Linq
//Used by ORMs like EF Core
//Uses LINQ to Entities
//Builds an expression tree
//Query is not executed immediately
//Translated to SQL
//Execution happens only when needed
//Best for large datasets