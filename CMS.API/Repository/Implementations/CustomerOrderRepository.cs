using CMS.Repository.Contexts;
using CMS.Repository.Entities;
using CMS.Repository.Interfaces;

namespace CMS.Repository.Implementations;

public sealed class CustomerOrderRepository(AppDbContext dbContext): GenericRepository<CustomerOrder>(dbContext), ICustomerOrderRepository
{
}
