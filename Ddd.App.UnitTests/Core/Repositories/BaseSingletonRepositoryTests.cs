using AppTests.Entities;
using AppTests.Repositories;
using Ddd.App.Core.Repositories;
using Ddd.App.Db;
using Ddd.App.UnitTests.Repositories.Dtos;
using Microsoft.Extensions.Logging;
using Moq;

namespace Ddd.App.UnitTests.Core.Repositories
{
    public class BaseSingletonRepositoryTests
    {
        private readonly BaseSingletonRepository<TestEntityRepository, TestEntity, TestEntityDto, Guid> _repository;
        private readonly Mock<IDbClient> _dbClient;
        private readonly Mock<ILogger<TestEntityRepository>> _logger;
        public BaseSingletonRepositoryTests()
        {
            _dbClient = new Mock<IDbClient>();
            _logger = new Mock<ILogger<TestEntityRepository>>();
            _repository = new BaseSingletonRepository<TestEntityRepository, TestEntity, TestEntityDto, Guid>(
                _dbClient.Object,
                _logger.Object);
        }
        [Fact]
        public async Task InsertEntity_SuccessfulTransation()
        {
            TestEntity entity = new TestEntity();
            entity.ReName("TestEntity");
            Assert.False(_repository.UseScopedTransactions);
            await _repository.BeginAsync();
            await _repository.InsertAsync(entity);
            await _repository.CommitAsymc();
            _dbClient.Verify(x => x.BeginAsync(), Times.Once);
            _dbClient.Verify(x => x.CommitAsymc(), Times.Once);
        }
        [Fact]
        public async Task InsertEntity_Rollback()
        {
            _dbClient.Setup(x => x.InsertAsync<TestEntityDto, Guid>(It.IsAny<TestEntityDto>()))
                .Throws(new Exception("Insert failed"));
            try
            {
                TestEntity entity = new TestEntity();
                entity.ReName("TestEntity");
                Assert.False(_repository.UseScopedTransactions);
                await _repository.BeginAsync();
                await _repository.InsertAsync(entity);
                await _repository.CommitAsymc();
            }
            catch(Exception ex)
            {
                
                await _repository.RollbackAsync();
            }
            _dbClient.Verify(x => x.BeginAsync(), Times.Once);
            _dbClient.Verify(x => x.CommitAsymc(), Times.Never);
            _dbClient.Verify(x => x.RollbackAsync(), Times.Once);
        }
    }
}
