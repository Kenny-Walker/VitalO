using Microsoft.AspNetCore.Mvc;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace VitalO.Controllers
{
    [Route("api/[Store]")]
    [ApiController]
    public class StoreController : ControllerBase
    {
        IStoreService _StoreService;
        public StoreController(IStoreService StoreService)
        {
            _StoreService = StoreService;
        }

        [HttpPost("CreateStore")]
        public async Task<IActionResult> AddStore([FromBody] CreateStoreDto createStore)
        {
            var Store = await _StoreService.CreateStore(createStore); return Ok(Store);
        }

        [HttpPost("AssignStoreManager")]
        public async Task<IActionResult> AssignStoreManager([FromBody] AssignManagerDto assignManager)
        {
            var Store = await _StoreService.AssignManager(assignManager); return Ok(Store);
        }

        [HttpPost("UpdateStore")]
        public async Task<IActionResult> UpdateStore([FromBody] UpdateStoreDto updateStore)
        {
            var Store = await _StoreService.UpdateStore(updateStore); return Ok(Store);
        }

        [HttpPost("UpdateStoreLocation")]
        public async Task<IActionResult> UpdateStoreLocation([FromBody] AddStoreLocationDto addStoreLocation)
        {
            var Store = await _StoreService.UpdateStoreLocation(addStoreLocation); return Ok(Store);
        }

        [HttpGet("GetStoreLocation")]
        public async Task<IActionResult> GetStoresLocation(decimal Latitude, decimal Longitude)
        {
            var Store = await _StoreService.GetStoreLocation(Latitude, Longitude); return Ok(Store);
        }

        [HttpGet("GetStores")]
        public async Task<IActionResult> GetStores()
        {
            var Store = await _StoreService.GetStores(); return Ok(Store);
        }

        [HttpGet("GetStore")]
        public async Task<IActionResult> GetStore(int Id)
        {
            var Store = await _StoreService.GetStore(Id); return Ok(Store);
        }

        [HttpDelete("DeleteStore")]
        public async Task<IActionResult> DeleteStore(int Id)
        {
            var Store = await _StoreService.DeleteStore(Id); return Ok(Store);
        }

    }
}
