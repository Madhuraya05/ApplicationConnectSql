using ApplicationConnectSql.Repositories.Interfaces;

namespace ApplicationConnectSql.Interfaces
{
    public interface IUnitOfWork
    {
        IStudentRepository Students { get;  }

        int Save();
    }
}
