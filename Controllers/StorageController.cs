using KilicDenizLogistic.Business;
using KilicDenizLogistic.Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace KilicDenizLogistic.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // Tarayıcıda adresi: api/storage olacak
    public class StorageController : ControllerBase
    {
        private readonly IStorageService _storageService;

        // Business katmanındaki servisimizi enjekte ediyoruz
        public StorageController(IStorageService storageService)
        {
            _storageService = storageService;
        }

        // 1. Depoları Listeleme Uç Noktası (GET api/storage)
        [HttpGet]
        public async Task<IActionResult> GetRooms()
        {
            var rooms = await _storageService.GetAllRoomsAsync();
            return Ok(rooms);
        }

        // 2. Yeni Depo Odası Ekleme Uç Noktası (POST api/storage)
        [HttpPost]
        public async Task<IActionResult> CreateRoom([FromBody] StorageRoom room)
        {
            var createdRoom = await _storageService.CreateRoomAsync(room);
            return Ok(createdRoom);
        }

        // 3. Sıcaklık Güncelleme ve Takip Uç Noktası (PUT api/storage/{id}/temperature)
        [HttpPut("{id}/temperature")]
        public async Task<IActionResult> UpdateTemperature(int id, [FromBody] decimal temperature)
        {
            await _storageService.UpdateTemperatureAsync(id, temperature);
            return Ok(new { message = "Sıcaklık başarıyla güncellendi." });
        }
    }
}