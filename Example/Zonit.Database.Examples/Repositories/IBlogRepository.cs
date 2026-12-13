using Zonit.Database.Examples.Entities;

namespace Zonit.Database.Examples.Repositories;

public interface IBlogRepository : IDatabaseRepository<Blog>
{
    Task GetCustomAsync();
}