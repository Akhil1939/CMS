using CMS.Repository.Contexts;
using CMS.Repository.Entities;
using CMS.Repository.Interfaces;

namespace CMS.Repository.Implementations;

public sealed class OrderItemRepository(AppDbContext dbContext): GenericRepository<OrderItem>(dbContext), IOrderItemRepository
{
}
