using ShelterApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ShelterApi.Controllers
{
    [Route("queries")]
    [ApiController]
    public class QueriesController : ControllerBase
    {
        private readonly AnimalshelterContext _context;

        public QueriesController(AnimalshelterContext context)
        {
            _context = context;
        }

        // 1. Az összes menhely a hozzá tartozó állat rekordokkal együtt (Include).
        [HttpGet("allSheltersWithAnimals")]
        public async Task<IActionResult> AllSheltersWithAnimals()
        {
            try
            {
                var result = await _context.Shelters
                    .Include(p => p.Animals)
                    .ToListAsync();

                return StatusCode(200, new { message = "Sikeres lekérdezés.", result = result });
            }
            catch (Exception exception)
            {
                return StatusCode(400, new { message = exception.Message });
            }
        }

        // 2. Az összes állat a menhely nevével együtt, névtelen típusba vetítve (Join).
        [HttpGet("allAnimalsWithShelter")]
        public async Task<IActionResult> AllAnimalsWithShelter()
        {
            try
            {
                var result = await _context.Animals
                    .Join(_context.Shelters,
                        c => c.ShelterId,
                        p => p.Id,
                        (c, p) => new { c.Name, c.Species, Shelter = p.Name })
                    .ToListAsync();

                return StatusCode(200, new { message = "Sikeres lekérdezés.", result = result });
            }
            catch (Exception exception)
            {
                return StatusCode(400, new { message = exception.Message });
            }
        }

        // 3. Egy adott menhely (azonosító alapján) adatai és az összes hozzá tartozó állat (Include, Where). Ha nincs ilyen menhely: 404.
        [HttpGet("animalsOfShelter")]
        public async Task<IActionResult> AnimalsOfShelter([FromQuery] Guid shelterId)
        {
            try
            {
                var result = await _context.Shelters
                    .Include(p => p.Animals)
                    .Where(p => p.Id == shelterId)
                    .FirstOrDefaultAsync();

                if (result is null)
                {
                    return StatusCode(404, new { message = "Nincs ilyen azonosítójú menhely." });
                }

                return StatusCode(200, new { message = "Sikeres lekérdezés.", result = result });
            }
            catch (Exception exception)
            {
                return StatusCode(400, new { message = exception.Message });
            }
        }

        // 4. Menhelyként a állat rekordok száma, darabszám szerint csökkenő sorrendben (Select, Count, OrderByDescending).
        [HttpGet("animalCountByShelter")]
        public async Task<IActionResult> AnimalCountByShelter()
        {
            try
            {
                var result = await _context.Shelters
                    .Select(p => new { p.Name, Darab = p.Animals.Count() })
                    .OrderByDescending(x => x.Darab)
                    .ThenBy(x => x.Name)
                    .ToListAsync();

                return StatusCode(200, new { message = "Sikeres lekérdezés.", result = result });
            }
            catch (Exception exception)
            {
                return StatusCode(400, new { message = exception.Message });
            }
        }
    }
}