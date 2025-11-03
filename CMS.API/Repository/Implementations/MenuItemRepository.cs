using CMS.Repository.Contexts;
using CMS.Repository.Entities;
using CMS.Repository.Interfaces;

namespace CMS.Repository.Implementations;

public class MenuItemRepository(AppDbContext dbContext): GenericRepository<MenuItem>(dbContext), IMenuItemRepository
{
}
