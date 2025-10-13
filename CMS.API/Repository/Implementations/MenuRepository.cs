using CMS.Repository.Contexts;
using CMS.Repository.Entities;
using CMS.Repository.Interfaces;

namespace CMS.Repository.Implementations;

public sealed class MenuRepository(AppDbContext dbContext): GenericRepository<Menu>(dbContext), IMenuRepository
{
}
