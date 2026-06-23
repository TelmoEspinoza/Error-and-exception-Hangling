using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using sample23.Data;
using sample23.Dtos;
using sample23.Infrastructure;
using sample23.Models;

namespace sample23.Services
{
    public class OrderService : IOrderServices
    {
        private readonly Sample23DbContext _sample23DbContext;

        public OrderService(Sample23DbContext sample23DbContext)
        {
            _sample23DbContext = sample23DbContext;
        }

        public async Task<ApiResult<IEnumerable<OrderConsultDto>>> GetAllOrders()
        {
            var orders = await _sample23DbContext.Orders.Include(o => o.Client).Include(oi => oi.Items).ThenInclude(pro => pro.Product).ToListAsync();
            if (orders is null)
            {
                //throw new NotFoundException("No orders found");
                return Problems.NotFound("No Orders found", nameof(Order));
            }
            else
            {
                return await Task.FromResult(orders.Select(o => ToOrderConsultDto(o)).ToList());
            }
        }

        public async Task<ApiResult<OrderConsultDto>> GetOrderById(int Id)
        {
            var order = await _sample23DbContext.Orders.Include(o => o.Client).Include(oi => oi.Items).ThenInclude(pro => pro.Product).FirstOrDefaultAsync(o => o.Id == Id);
            if (order is null)
            {
                //throw new NotFoundException("No orders found");
                return Problems.NotFound("No Orders found", nameof(Order));
            }
            else
            {
                return await Task.FromResult(ToOrderConsultDto(order));
            }
        }

        public async Task<ApiResult<OrderConsultDto>> SaveNewOrder(OrderInsertDto orderInsertDto)
        {
            var errors = new Dictionary<string, string[]>();
            var client = await _sample23DbContext.Clients.FindAsync(orderInsertDto.ClientId);
            if (client is null)
            {
                //throw new NotFoundException($"Client with id: {orderInsertDto.ClientId} was not found.");
                return Problems.NotFound($"Client with id: {orderInsertDto.ClientId} was not found.", nameof(orderInsertDto.ClientId));
            }
            var order = new Order
            {
                ClientId = client.Id,
                OrderDate = DateTime.Now,
            };

            if (orderInsertDto.Items.Count <= 0)
            {
                // throw new NotFoundException("Orders must have at least 1 product.");
                errors[nameof(orderInsertDto.Items)] = ["Order must have at least one Item."];

            }
            decimal finalTotal = 0;
            foreach (var item in orderInsertDto.Items)
            {
                var product = await _sample23DbContext.Products.FindAsync(item.ProductId);
                if (product is null)
                {
                    //throw new NotFoundException($"product with id: {item.ProductId} was not found.");
                    return Problems.NotFound($"Product with id: {item.ProductId} was not found.", nameof(item.ProductId));
                }
                if (product.stock <= item.Quantity)
                {
                    errors[nameof(product.stock)] = ["Not enought stock to fulfill the order."];
                }
                if (errors.Count > 0)
                {
                    return Problems.Validation("The Order payload is invalid", errors);
                }

                order.Items.Add(new Item
                {
                    ProductId = product.Id,
                    InlineTotal = item.Quantity * product.price,
                    Price = product.price,
                    Quantity = item.Quantity,

                });
                product.stock -= item.Quantity;
                finalTotal += item.Quantity * product.price;
            }
            order.Total = finalTotal;
            await _sample23DbContext.Orders.AddAsync(order);
            await _sample23DbContext.SaveChangesAsync();
            return ToOrderConsultDto(order);
        }
        private OrderConsultDto ToOrderConsultDto(Order o)
        {
            return new OrderConsultDto
            {
                Id = o.Id,
                OrderDate = o.OrderDate,
                Total = o.Total,
                Items = o.Items.Select(it => new ItemConsultDto
                {
                    Id = it.Id,
                    InlineTotal = it.InlineTotal,
                    Price = it.Price,
                    ProductId = it.ProductId,
                    Quantity = it.Quantity,
                    ProductName = it.Product.Description ?? string.Empty,
                }).ToList()
            };
        }
    }
}