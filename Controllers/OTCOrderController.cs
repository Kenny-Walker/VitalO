using Microsoft.AspNetCore.Mvc;
using VitalO.Implementations.Service;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Controllers
{
    [Route("api/[OTCOrder]")]
    [ApiController]
    public class OTCOrderController : ControllerBase
    {
        IOrderOTCService _OTCOrderService;
        public OTCOrderController(IOrderOTCService OTCOrderService)
        {
            _OTCOrderService = OTCOrderService;
        }

        [HttpPost("PlaceOTCOrder")]
        public async Task<IActionResult> PlaceOTCOrder([FromBody] CreateOrderOTCDto createOTCOrder)
        {
            var OTCOrder = await _OTCOrderService.PlaceOrder(createOTCOrder); return Ok(OTCOrder);
        }

        [HttpGet("GetOTCOrders")]
        public async Task<IActionResult> GetOTCOrder()
        {
            var OTCOrder = await _OTCOrderService.GetAllOrdersOTC(); return Ok(OTCOrder);
        }

        [HttpGet("GetStoreOTCOrders")]
        public async Task<IActionResult> GetStoreOTCOrder(int StoreId)
        {
            var OTCOrder = await _OTCOrderService.GetOrdersOTC(StoreId); return Ok(OTCOrder);
        }
    }
}
