using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using sample23.Dtos;

namespace sample23.Services
{
    public interface IOrderServices
    {
        Task<IEnumerable<OrderConsultDto>> GetAllOrders();
        Task<OrderConsultDto> SaveNewOrder (OrderInsertDto orderInsertDto);

        

    }
}