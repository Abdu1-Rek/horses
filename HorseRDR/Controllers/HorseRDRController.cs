using Microsoft.AspNetCore.Mvc;
using HorseRDR.Models;
using System.Collections.Generic;
using System.Linq;
    
namespace HorseRDR.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HorseRDRController : ControllerBase
{
    private static readonly List<Horse> Horses = new List<Horse>
    {
        new Horse { Id = 1, Name = "Morgan", TypeOfHorse  = "обычная", CostOfHorse = "15-55",
            Suits = "гнедо-чалая, паломино, бурая, гнедая, игреневая", 
            DescriptionOfPosition = "Камберлендский лес (Амбарино), озеро Дон Хулио, Рио Браво, река Сан-Луис (Нью-Остин), Большая долина, озеро Флэт-Айрон (Вест-Элизабет)"},
        new Horse { Id = 2, Name = "Jack" }
    };
    
    [HttpGet]
    public ActionResult<IEnumerable<Horse>> GetHorses()
    {
        return Ok(Horses);
    }
    
    [HttpGet("{id}")]
    public ActionResult<Horse> GetHorse(int id)
    {
        var  horse = Horses.FirstOrDefault(h => h.Id == id);
        if (horse == null)
        {
            return NotFound();
        }
        return Ok(horse);
    }

    [HttpPost]
    public ActionResult<Horse> AddHorse(Horse horse)
    {
        horse.Id = Horses.Count + 1;
        Horses.Add(horse);
        return CreatedAtAction(nameof(GetHorse), new { id = horse.Id });
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteHorse(int id)
    {
        var horse = Horses.FirstOrDefault(h => h.Id == id);
        if (horse == null)
        {
            return NotFound();
        }
        Horses.Remove(horse);
        return NoContent();
    }
}