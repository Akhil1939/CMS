using CMS.Repository.Contexts;
using CMS.Repository.Entities;
using CMS.Repository.Interfaces;

namespace CMS.Repository.Implementations;

public class RatingRepository(AppDbContext dbContext):GenericRepository<Rating>(dbContext), IRatingRepository
{
}
