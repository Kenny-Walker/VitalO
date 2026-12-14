using Microsoft.AspNetCore.Mvc;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Controllers
{
    [Route("api/[Delivery]")]
    [ApiController]
    public class DeliveryController : ControllerBase
    {
        IDeliveryService _DeliveryService;
        public DeliveryController(IDeliveryService DeliveryService)
        {
            _DeliveryService = DeliveryService;
        }

        [HttpPost("AddDelivery")]
        public async Task<IActionResult> AddDelivery([FromBody] CreateDeliveryDto createDelivery)
        {
            var Delivery = await _DeliveryService.CreateDelivery(createDelivery); return Ok(Delivery);
        }

        [HttpPost("UpdateDeliveryLocation")]
        public async Task<IActionResult> UpdateDelivery([FromBody] UpdateDeliveryDto updateDelivery)
        {
            var Delivery = await _DeliveryService.UpdateDeliveryLocation(updateDelivery); return Ok(Delivery);
        }

        [HttpPost("ClearDelivery")]
        public async Task<IActionResult> ClearDelivery(int Id)
        {
            var Delivery = await _DeliveryService.ClearDelivery(Id); return Ok(Delivery);
        }

        [HttpGet("GetStoreDeliveries")]
        public async Task<IActionResult> GetStoreDelivery(int StoreId)
        {
            var Delivery = await _DeliveryService.GetStoreDeliveries(StoreId); return Ok(Delivery);
        }

        [HttpGet("GetDeliveries")]
        public async Task<IActionResult> GetDeliveries()
        {
            var Delivery = await _DeliveryService.GetDeliveries(); return Ok(Delivery);
        }

        [HttpDelete("CancelDelivery")]
        public async Task<IActionResult> Cancel(int Id)
        {
            var Delivery = await _DeliveryService.CancelDelivery(Id); return Ok(Delivery);
        }
    }
}
