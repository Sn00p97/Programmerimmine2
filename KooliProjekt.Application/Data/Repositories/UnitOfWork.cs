namespace KooliProjekt.Application.Data.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _dbContext;

        public UnitOfWork(ApplicationDbContext dbContext,
            ICarRepository carRepository,
            IOperationTypeRepository operationTypeRepository,
            IOperationRepository operationRepository,
            IUserRepository userRepository)
        {
            _dbContext = dbContext;
            CarRepository = carRepository;
            OperationTypeRepository = operationTypeRepository;
            OperationRepository = operationRepository;
            UserRepository = userRepository;
        }

        public ICarRepository CarRepository { get; }
        public IOperationTypeRepository OperationTypeRepository { get; }
        public IOperationRepository OperationRepository { get; }
        public IUserRepository UserRepository { get; }

        public void BeginTransaction()
        {
            _dbContext.Database.BeginTransaction();
        }

        public void Commit()
        {
            _dbContext.SaveChanges();
            _dbContext.Database.CommitTransaction();
        }

        public void Rollback()
        {
            _dbContext.Database.RollbackTransaction();
        }
    }
}
