using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using GestionEtudiant.Models;
using APIREST.Data;

namespace GestionEtudiant.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EtudiantsController : ControllerBase
    {
        private readonly AppDbContext db;

        public EtudiantsController(AppDbContext db)
        {
            this.db = db;
        }

        [HttpGet]
        public ActionResult<List<Etudiant>> Get()
        {
            return Ok(db.Etudiants.ToList());
        }

        [HttpGet("{id}")]
        public ActionResult<Etudiant> Get(int id)
        {
            var etudiant = db.Etudiants.Find(id);
            if (etudiant == null)
            {
                return NotFound();
            }
            return Ok(etudiant);
        }

        [HttpPost]
        public ActionResult<Etudiant> Post(Etudiant etudiant)
        {
            db.Etudiants.Add(etudiant);
            db.SaveChanges();
            return Ok(etudiant);
        }

        [HttpPut("{id}")]
        public ActionResult<Etudiant> Put(int id, Etudiant etudiant)
        {
            var e = db.Etudiants.Find(id);
            if (e == null)
            {
                return NotFound();
            }

            e.Nom = etudiant.Nom;
            e.Prenom = etudiant.Prenom;
            e.Email = etudiant.Email;

            db.SaveChanges();
            return Ok();
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var e = db.Etudiants.Find(id);
            if (e == null)
            {
                return NotFound();
            }

            db.Etudiants.Remove(e);
            db.SaveChanges();
            return Ok();
        }
    }
}
