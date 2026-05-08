using Microsoft.AspNetCore.Mvc;
using SchoolAPI.Repositories;
using SchoolAPI.Models;

namespace SchoolAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SchoolsRepoController : ControllerBase
    {
        private readonly IUniversityRepository _repository;

        public SchoolsRepoController(IUniversityRepository repository)
        {
            _repository = repository;
        }

        // ✅ GET: api/SchoolsRepo/get-all-schools
        [HttpGet("get-all-schools")]
        public ActionResult<IEnumerable<School>> GetSchools()
        {
            try
            {
                var schools = _repository.GetSchools();
                return Ok(schools);  // ← Retourne School (6 champs)
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur serveur", details = ex.Message });
            }
        }

        // ✅ GET: api/SchoolsRepo/get-school-by-id/5
        [HttpGet("get-school-by-id/{id}")]
        public ActionResult<School> GetSchool(int id)
        {
            var school = _repository.GetSchoolById(id);
            if (school == null)
            {
                return NotFound(new { message = "École non trouvée" });
            }
            return Ok(school);  // ← Retourne School (6 champs)
        }

        // ✅ POST: api/SchoolsRepo/create-school
        [HttpPost("create-school")]
        public ActionResult<School> PostSchool(School school)
        {
            try
            {
                _repository.AddSchool(school);
                _repository.Save();
                return CreatedAtAction("GetSchool", new { id = school.Id }, school);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Erreur lors de l'insertion", details = ex.Message });
            }
        }

        // ✅ PUT: api/SchoolsRepo/edit-school/5
        [HttpPut("edit-school/{id}")]
        public IActionResult PutSchool(int id, School school)
        {
            if (id != school.Id)
            {
                return BadRequest(new { message = "Les IDs ne correspondent pas" });
            }

            var existingSchool = _repository.GetSchoolById(id);
            if (existingSchool == null)
            {
                return NotFound(new { message = "École non trouvée" });
            }

            try
            {
                _repository.UpdateSchool(school);
                _repository.Save();
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Erreur lors de la modification", details = ex.Message });
            }
        }

        // ✅ DELETE: api/SchoolsRepo/delete-school/5
        [HttpDelete("delete-school/{id}")]
        public IActionResult DeleteSchool(int id)
        {
            var school = _repository.GetSchoolById(id);
            if (school == null)
            {
                return NotFound(new { message = "École non trouvée" });
            }

            try
            {
                _repository.DeleteSchool(id);
                _repository.Save();
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Erreur lors de la suppression", details = ex.Message });
            }
        }

        // ✅ GET: api/SchoolsRepo/search-by-name?name=ENI
        [HttpGet("search-by-name")]
        public ActionResult<IEnumerable<School>> SearchByName(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return BadRequest(new { message = "Le nom de recherche est obligatoire" });
            }

            var schools = _repository.GetSchoolsByName(name);
            if (!schools.Any())
            {
                return NotFound(new { message = "Aucune école trouvée" });
            }

            return Ok(schools);  // ← Retourne School (6 champs)
        }
    }
}