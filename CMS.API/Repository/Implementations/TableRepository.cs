using CMS.Repository.Contexts;
using CMS.Repository.Entities;
using CMS.Repository.Interfaces;

namespace CMS.Repository.Implementations;

public class TableRepository(AppDbContext dbContext): GenericRepository<Table>(dbContext), ITableRepository
{
}
