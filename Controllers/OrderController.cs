using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using sample23.Dtos;
using sample23.Services;

namespace sample23.Controllers
{
    
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
     private readonly IOrderServices _orderService    ;
     public OrderController(IOrderServices orderServices)
     {
        _orderService = orderServices;
     }
   
        [HttpGet]
        public async Task<IActionResult> GetAllOrders()
        {
            var orders = await _orderService.GetAllOrders();
            return Ok(orders);
        }

        [HttpPost]
        public IActionResult SaveOrder (OrderInsertDto orderInsertDto   )
        {
            var newOrder = _orderService.SaveNewOrder(orderInsertDto);
            return Ok(newOrder);
        }
    }
}