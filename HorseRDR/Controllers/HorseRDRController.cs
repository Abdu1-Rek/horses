using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HorseRDR.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HorseRDR.Entity;

namespace HorseRDR.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HorseRDRController : ControllerBase
{
    private readonly AppDbContext _context;

    public HorseRDRController(AppDbContext context)
    {
        _context = context;
    }
    // private static readonly List<Horse> Horses = new List<Horse>
    // {
    //     new Horse { Id = 1, Name = "Morgan", TypeOfHorse  = "обычная", MinCostOfHorse = 15, MaxCostOfHorse = 55,
    //         Suits = "гнедо-чалая, паломино, бурая, гнедая, игреневая", 
    //         DescriptionOfPosition = "Камберлендский лес (Амбарино), озеро Дон Хулио, Рио Браво, река Сан-Луис (Нью-Остин), Большая долина, озеро Флэт-Айрон (Вест-Элизабет)"},
    //     new Horse { Id = 2, Name = "Jack" }
    // };

    [HttpGet]
    public async Task<ActionResult<IEnumerable<HorseEntity>>> GetHorses()
    {
        return await _context.Horses.ToListAsync();
    }
    // public ActionResult<IEnumerable<Horse>> GetHorses()
    // {
    //     return Ok(Horses);
    // }

    [HttpGet("{id}")]
    public async Task<ActionResult<HorseEntity>> GetHorse(int id)
    {
        var horse = await _context.Horses.FindAsync(id);
        if (horse == null)
        {
            return NotFound();
        }
        return horse;
    }
    // public ActionResult<Horse> GetHorse(int id)
    // {
    //     var  horse = Horses.FirstOrDefault(h => h.Id == id);
    //     if (horse == null)
    //     {
    //         return NotFound();
    //     }
    //     return Ok(horse);
    // }

    [HttpPost]
    public async Task<ActionResult<HorseEntity>> CreateHorse(HorseEntity horse)
    {
        _context.Horses.Add(horse);
        await _context.SaveChangesAsync();
        
        return CreatedAtAction("GetHorse", new { id = horse.Id }, horse);
    }
    // public ActionResult<Horse> AddHorse(Horse horse)
    // {
    //     horse.Id = Horses.Count + 1;
    //     Horses.Add(horse);
    //     return CreatedAtAction(nameof(GetHorse), new { id = horse.Id });
    // }
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateHorse(int id, HorseEntity horse)
    {
        if (id != horse.Id)
        {
            return BadRequest();
        }
        
        _context.Entry(horse).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Horses.Any(h => h.Id == horse.Id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }
        
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteHorse(int id)
    {
        var horse = await _context.Horses.FindAsync(id);
        if (horse == null)
        {
            return NotFound();
        }
        _context.Horses.Remove(horse);
        await _context.SaveChangesAsync();
        
        return NoContent();
    }
    // public IActionResult DeleteHorse(int id)
    // {
    //     var horse = Horses.FirstOrDefault(h => h.Id == id);
    //     if (horse == null)
    //     {
    //         return NotFound();
    //     }
    //     Horses.Remove(horse);
    //     return NoContent();
    // }
}