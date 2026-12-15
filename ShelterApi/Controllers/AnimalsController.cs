using ShelterApi.Models;
using ShelterApi.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ShelterApi.Controllers
{
    [Route("animals")]
    [ApiController]
    public class AnimalsController : ControllerBase
    {
        private readonly AnimalshelterContext _context;

        public AnimalsController(AnimalshelterContext context)
        {
            _context = context;
        }

        // Új állat felvétele
        [HttpPost("newAnimal")]
        public async Task<IActionResult> NewAnimal([FromBody] NewAnimalDto dto)
        {
            try
            {
                // A megadott menhely létezik-e?
                var parent = await _context.Shelters.FindAsync(dto.ShelterId);

                if (parent is null)
                {
                    return StatusCode(404, new { message = "Nincs ilyen azonosítójú menhely." });
                }

                var item = new Animal
                {
                    Id = Guid.NewGuid(),
                    Name = dto.Name,
                    Species = dto.Species,
                    Age = dto.Age,
                    Weight = dto.Weight,
                    ShelterId = dto.ShelterId,
                    RegTime = DateTime.Now
                };

                await _context.Animals.AddAsync(item);
                await _context.SaveChangesAsync();

                return StatusCode(201, new { message = "Felvéve", result = item });
            }
            catch (Exception exception)
            {
                return StatusCode(400, new { message = exception.Message });
            }
        }

        // Az összes állat lekérdezése
        [HttpGet("allAnimal")]
        public async Task<IActionResult> AllAnimal()
        {
            try
            {
                var items = await _context.Animals.ToListAsync();

                if (items.Count == 0)
                {
                    return StatusCode(404, new { message = "Üres a tábla.", result = items });
                }

                return StatusCode(200, new { message = "Lekérdezve", result = items });
            }
            catch (Exception exception)
            {
                return StatusCode(400, new { message = exception.Message });
            }
        }

        // Egy állat lekérdezése azonosító alapján
        [HttpGet("byId")]
        public async Task<IActionResult> AnimalById([FromQuery] Guid id)
        {
            try
            {
                var item = await _context.Animals.SingleOrDefaultAsync(e => e.Id == id);

                if (item is null)
                {
                    return StatusCode(404, new { message = "Nincs találat" });
                }

                return StatusCode(200, new { message = "Lekérdezve", result = item });
            }
            catch (Exception exception)
            {
                return StatusCode(400, new { message = exception.Message });
            }
        }

        // állat módosítása
        [HttpPut("update")]
        public async Task<IActionResult> UpdateAnimal([FromQuery] Guid id, [FromBody] UpdateAnimalDto dto)
        {
            try
            {
                var item = await _context.Animals.FirstOrDefaultAsync(e => e.Id == id);

                if (item is null)
                {
                    return StatusCode(404, new { message = "Nincs találat" });
                }

                // A megadott menhely létezik-e?
                var parent = await _context.Shelters.FindAsync(dto.ShelterId);

                if (parent is null)
                {
                    return StatusCode(404, new { message = "Nincs ilyen azonosítójú menhely." });
                }

                item.Name = dto.Name;
                item.Species = dto.Species;
                item.Age = dto.Age;
                item.Weight = dto.Weight;
                item.ShelterId = dto.ShelterId;
                _context.Animals.Update(item);
                await _context.SaveChangesAsync();

                return StatusCode(200, new { message = "Frissítve", result = item });
            }
            catch (Exception exception)
            {
                return StatusCode(400, new { message = exception.Message });
            }
        }

        // állat törlése
        [HttpDelete("deleteAnimal")]
        public async Task<IActionResult> DeleteAnimal([FromQuery] Guid id)
        {
            try
            {
                var item = await _context.Animals.FindAsync(id);

                if (item is null)
                {
                    return StatusCode(404, new { message = "Nincs találat" });
                }

                _context.Animals.Remove(item);
                await _context.SaveChangesAsync();

                return StatusCode(200, new { message = "Törölve", result = item });
            }
            catch (Exception exception)
            {
                return StatusCode(400, new { message = exception.Message });
            }
        }
    }
}