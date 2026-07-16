using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;
using WebAPI2.Models;

namespace WebAPI2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FitnessController : ControllerBase
    {
        private readonly FitnessDBCONTEXT _DBcontext;
        public FitnessController(FitnessDBCONTEXT FitnessContext)
        {
            _DBcontext = FitnessContext;
        }

        //GET-GetAllmethod-GetAll records from table like object
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Fitness>>> GetAll()
        {
            if (_DBcontext.FitnessTable == null)
            {
                return NotFound();
            }
            return await _DBcontext.FitnessTable.ToListAsync();
        }

        //POST-PostFitnessDeatails-sendind data to db to store after this data can use.
        [HttpPost]
        public async Task<ActionResult<Fitness>> PostFitnessDeatails(Fitness fitnessData)
        {
            if (fitnessData == null)
            {
                return BadRequest();
            }
            _DBcontext.FitnessTable.Add(fitnessData);
            await _DBcontext.SaveChangesAsync();
            return CreatedAtAction(nameof(GetAll), new { id = fitnessData.Id }, fitnessData);
        }
        //PUT-UpdateFitnessDetails-Update data in db
        [HttpPut]
        public async Task<ActionResult<Fitness>> UpdateFitenssData(int Id, Fitness FitnessData)
        {
            if (Id != FitnessData.Id)
            {
                return BadRequest();

            }
            _DBcontext.Entry(FitnessData).State = EntityState.Modified;
            try
            {
                await _DBcontext.SaveChangesAsync();
            }
            catch (DBConcurrencyException)
            {
                if (!FitnessDataExists(Id))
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
        private bool FitnessDataExists(int Id) 
        {
            return (_DBcontext.FitnessTable?.Any(e=>e.Id==Id)).GetValueOrDefault();
        }

        //DELETE-DeleteFitnessDetails-delete data from db
        [HttpDelete("{Id}")]
        public async Task<IActionResult> DeleteFitnessData(int Id)
        {
            if (_DBcontext.FitnessTable==null)
            {
                return NotFound();

            }
            var fitnessData =await _DBcontext.FitnessTable.FindAsync(Id);
            if (fitnessData == null)
            {
                return NotFound();
            }
           _DBcontext.FitnessTable.Remove(fitnessData);
            await _DBcontext.SaveChangesAsync();
            return NoContent();
        }
    }
}
