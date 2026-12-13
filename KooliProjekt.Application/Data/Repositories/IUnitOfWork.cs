namespace KooliProjekt.Application.Data.Repositories
{
    public interface IUnitOfWork
    {
        ICarRepository CarRepository { get; }
        IOperationTypeRepository OperationTypeRepository { get; }
        IOperationRepository OperationRepository { get; }
        IUserRepository UserRepository { get; }

        void BeginTransaction();
        void Commit();
        void Rollback();
    }
}
