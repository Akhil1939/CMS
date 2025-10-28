using CMS.Repository.Contexts;
using CMS.Repository.Entities;
using CMS.Repository.Interfaces;

namespace CMS.Repository.Implementations;

public sealed class AuthenticationRepository(AppDbContext dbContext): GenericRepository<User>(dbContext), IAuthenticationRepository
{
}
