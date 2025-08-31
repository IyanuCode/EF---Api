using BinarryAss.EntityFramwork;
using BinarryAss.EntityFramwork.Repository;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace BinarryAss.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FamilyController : ControllerBase
    {
        private readonly FamilyCrud _familyService;

        // Inject FamilyCrud
        public FamilyController(FamilyCrud familyService)
        {
            _familyService = familyService;
        }

        // GET: api/family
        [HttpGet]
        public ActionResult<List<Family>> GetAll()
        {
            var families = _familyService.GetAllFamilies();
            return Ok(families);
        }

        // GET: api/family/{id}
        [HttpGet("{id}")]
        public ActionResult<Family> GetById(int id)
        {
            var family = _familyService.GetFamilyByIdFromId(id); // We'll add this method for API usage
            if (family == null)
                return NotFound($"Family with id:{id} not found.");
            return Ok(family);
        }

        // POST: api/family
        [HttpPost]
        public ActionResult<Family> Add([FromBody] Family family)
        {
            var addedFamily = _familyService.AddFamilyFromApi(family); // We'll add this method
            return CreatedAtAction(nameof(GetById), new { id = addedFamily.Id }, addedFamily);
        }

        // PUT: api/family/{id}
        [HttpPut("{id}")]
        public ActionResult<Family> Update(int id, [FromBody] Family updatedFamily)
        {
            var result = _familyService.UpdateFamilyFromApi(id, updatedFamily); // We'll add this method
            if (result == null)
                return NotFound($"Family with id:{id} not found.");
            return Ok(result);
        }

        // DELETE: api/family/{id}
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var message = _familyService.DeleteFamilyByIdFromApi(id); // We'll add this method
            return Ok(message);
        }
    }
}
