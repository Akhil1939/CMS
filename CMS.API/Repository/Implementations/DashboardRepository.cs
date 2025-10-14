using CMS.Repository.Contexts;
using CMS.Repository.Entities;
using CMS.Repository.Interfaces;

namespace CMS.Repository.Implementations;

public class DashboardRepository(AppDbContext dbContext): GenericRepository<Menu>(dbContext), IDashboardRepository
{
}
