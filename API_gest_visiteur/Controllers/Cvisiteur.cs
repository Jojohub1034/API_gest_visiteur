using API_gest_visiteur.Data;
using API_gest_visiteur.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using API_gest_visiteur.Data;
using API_gest_visiteur.Models;

namespace VisiteurApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VisiteursController : ControllerBase
    {
        private readonly Appdbcontext database;
        public VisiteursController(Appdbcontext db) { database = db; }

        // GET api/visiteurs
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Mvisiteur>>> GetAll()
        {
            var visiteurs = await database.Visiteurs
                .OrderBy(v => v.Id_visiteur)
                .ToListAsync();
            return Ok(visiteurs);
        }

        // GET api/visiteurs/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Mvisiteur>> GetById(int id)
        {
            var visiteur = await database.Visiteurs.FindAsync(id);
            if (visiteur == null) return NotFound();
            return Ok(visiteur);
        }

        // POST api/visiteurs
        [HttpPost]
        public async Task<ActionResult<Mvisiteur>> Create(Mvisiteur visiteur)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            database.Visiteurs.Add(visiteur);
            await database.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById),
                new { id = visiteur.Id_visiteur }, visiteur);
        }

        // PUT api/visiteurs/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Mvisiteur visiteur)
        {
            if (id != visiteur.Id_visiteur)
                return BadRequest("ID incohérent.");

            var existing = await database.Visiteurs.FindAsync(id);
            if (existing == null) return NotFound();

            existing.Nom = visiteur.Nom;
            existing.Nombre_jours = visiteur.Nombre_jours;
            existing.Tarif_journalier = visiteur.Tarif_journalier;
            await database.SaveChangesAsync();
            return NoContent();
        }

        // DELETE api/visiteurs/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var visiteur = await database.Visiteurs.FindAsync(id);
            if (visiteur == null) return NotFound();
            database.Visiteurs.Remove(visiteur);
            await database.SaveChangesAsync();
            return NoContent();
        }

        // GET api/visiteurs/stats
        [HttpGet("stats")]
        public async Task<ActionResult<VisiteurStats>> GetStats()
        {
            var visiteurs = await database.Visiteurs.ToListAsync();
            if (!visiteurs.Any()) return Ok(new VisiteurStats());

            return Ok(new VisiteurStats
            {
                TarifTotalGlobal = visiteurs.Sum(v => v.Tarif_total),
                TarifMin = visiteurs.Min(v => v.Tarif_total),
                TarifMax = visiteurs.Max(v => v.Tarif_total)
            });
        }
    }
}