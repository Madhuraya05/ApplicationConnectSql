using ApplicationConnectSql.Models;
using ApplicationConnectSql.Repositories.Interfaces;

namespace ApplicationConnectSql.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly SchoolDbContext context;

        public IEnumerable<Student> GetAll()
        {
            return context.Students.Where(s => !s.IsDeleted).ToList();
        }
        public StudentRepository(SchoolDbContext context)
        {
            this.context = context;
        }

        public Student Add(Student student)
        {
            context.Students.Add(student);
            return student;
        }

        public Student? GetById(int id)
        { 
            return context.Students.FirstOrDefault(s => s.Id == id && !s.IsDeleted);
        }

        public IQueryable<Student> Query()
        {
            return context.Students.Where(s => !s.IsDeleted);
        }

        //public void save()
        //{
            //context.SaveChanges();
        //}

        public Student Update(Student student)
        {
            context.Students.Update(student);
            return student;
        }
    }
}
