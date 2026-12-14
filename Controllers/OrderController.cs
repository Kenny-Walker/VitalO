using Microsoft.AspNetCore.Mvc;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Controllers
{
    [Route("api/[Order]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        IOrderService _OrderService;
        public OrderController(IOrderService OrderService)
        {
            _OrderService = OrderService;
        }

        [HttpPost("PlaceOrder")]
        public async Task<IActionResult> PlaceOrder([FromBody] CreateOrderDto createOrder)
        {
            var Order = await _OrderService.CreateOrder(createOrder); return Ok(Order);
        }

        [HttpPost("UpdateOrder")]
        public async Task<IActionResult> UpdateOrder([FromBody] UpdateOrderDto updateOrder)
        {
            var Order = await _OrderService.UpdateOrder(updateOrder); return Ok(Order);
        }

        [HttpGet("GetOrders")]
        public async Task<IActionResult> GetOrders()
        {
            var Order = await _OrderService.GetAllOrders(); return Ok(Order);
        }

        [HttpGet("GetStoreOrders")]
        public async Task<IActionResult> GetStoreOrder(int StoreId)
        {
            var Order = await _OrderService.GetOrders(StoreId); return Ok(Order);
        }
        [HttpGet("GetUserOrders")]
        public async Task<IActionResult> GetUserOrder(int UserId)
        {
            var Order = await _OrderService.GetUserOrders(UserId); return Ok(Order);
        }
    }
}
