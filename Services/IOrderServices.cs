using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using sample23.Dtos;
using sample23.Infrastructure;

namespace sample23.Services
{
    public interface IOrderServices
    {
        Task<ApiResult<IEnumerable<OrderConsultDto>>> GetAllOrders();
        Task<ApiResult<OrderConsultDto>> GetOrderById (int Id);
        Task<ApiResult<OrderConsultDto>> SaveNewOrder (OrderInsertDto orderInsertDto);

        

    }
}