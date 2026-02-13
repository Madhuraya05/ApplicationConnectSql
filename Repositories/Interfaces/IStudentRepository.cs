using ApplicationConnectSql.Models;

namespace ApplicationConnectSql.Repositories.Interfaces
{
    public interface IStudentRepository
    {
        IEnumerable<Student> GetAll();
        Student? GetById(int id);
        Student Add(Student student);
        Student Update(Student student);
        //void save();

        IQueryable<Student> Query();

    }
}
