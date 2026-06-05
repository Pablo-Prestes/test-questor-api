namespace CaseTestQuestor.Domain.Repositories;

public interface IUnitOfWork
{
    Task Commit();
}
