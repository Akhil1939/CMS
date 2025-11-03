using CMS.Repository.Contexts;
using CMS.Repository.Entities;
using CMS.Repository.Interfaces;

namespace CMS.Repository.Implementations;

public class BookedTableRepository(AppDbContext dbContext): GenericRepository<BookedTable>(dbContext), IBookedTableRepository
{
}
