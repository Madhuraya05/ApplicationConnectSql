using ApplicationConnectSql.Models;
using ApplicationConnectSql.Repositories.Interfaces;

namespace ApplicationConnectSql.Interfaces
{
    public class UnitOfWork: IUnitOfWork
    {
        private readonly SchoolDbContext context;
        public IStudentRepository Students { get; }

        public UnitOfWork(SchoolDbContext context,IStudentRepository studentRepo)
        {
            this.context = context;
            Students = studentRepo;
        }

        public int Save()
        {
            return context.SaveChanges();
        }
        public void Dispose() 
        {
            context.Dispose();
        }
    }
}
