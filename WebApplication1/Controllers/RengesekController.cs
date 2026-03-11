using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Models.DbMysqlModels;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RengesekController : ControllerBase
    {
        private readonly NaploContext _context = new NaploContext();

        [HttpGet("telepulesek/{varmegye}")] 
        public async Task<IActionResult> GetTelepulesek(string varmegye)
        {
            var result = await _context.Telepules
                .Where(x => x.Varmegye == varmegye) 
                .OrderBy(x => x.Nev)               
                .Select(x => x.Nev)                
                .ToListAsync();                   

            return Ok(result);
        }

        [HttpGet("varmegye/statisztika")]
        public async Task<IActionResult> GetVarmegyeStatisztika()
        {
            var statisztika = await _context.Naplos
                .Join(_context.Telepules,              
                    naplo => naplo.Telepid,            
                    telepule => telepule.Id,           
                    (naplo, telepule) => new { Naplo = naplo, Telepule = telepule }) 
                .GroupBy(x => x.Telepule.Varmegye)    
                .Select(g => new
                {
                    Varmegye = g.Key,
                    Darabszam = g.Count()
                })
                .OrderByDescending(x => x.Darabszam)
                .ToListAsync();

            return Ok(statisztika);
        }


        [HttpGet("intenzitas")]
        public async Task<IActionResult> GetIntenzitasStatisztika()
        {
            var statisztika = await _context.Naplos
                .Where(n => n.Intenzitas > 3.0)
                .GroupBy(n => n.Datum.Year)
                .Select(g => new
                {
                    Ev = g.Key,
                    Darabszam = g.Count()
                })
                .OrderByDescending(x => x.Darabszam)
                .Take(3)
                .ToListAsync();

            return Ok(statisztika);
        }
    }
}
