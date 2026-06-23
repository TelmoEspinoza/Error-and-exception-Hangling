using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using sample23.Dtos;
using sample23.Infrastructure;
using sample23.Services;

namespace sample23.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly IOrderServices _orderService;
        public OrderController(IOrderServices orderServices)
        {
            _orderService = orderServices;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllOrders() => (await _orderService.GetAllOrders()).ToActionResult(this);
        
        [HttpGet("{id:int}")]
        public  async Task<IActionResult> GetOrderById(int id) => (await _orderService.GetOrderById(id)).ToActionResult(this);

        [HttpPost]
        public async Task<IActionResult> SaveOrder(OrderInsertDto orderInsertDto) =>
        (await _orderService.SaveNewOrder(orderInsertDto)).ToCreateResult(this, nameof(GetOrderById), o => new{id=o.Id});
    }
}