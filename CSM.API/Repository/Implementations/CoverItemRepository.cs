using CSM.Repository.Contexts;
using CSM.Repository.Entities;
using CSM.Repository.Interfaces;

namespace CSM.Repository.Implementations;
public sealed class CoverItemRepository(AppDbContext dbContext) : GenericRepository<CoverItem>(dbContext), ICoverItemRepository
{
}
