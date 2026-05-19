using Farkas_Zoltán_Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Farkas_Zoltán_Backend.Controllers
{
    [Route("api/actors")]
    [ApiController]
    public class ActorsController : ControllerBase
    {
        [HttpGet("feladat9/{actorname}")]
        public IActionResult Get(string actorname)
        {
            using (var context = new CinemadbContext())
            {
                try
                {
                    var result = context.Actors.Include(x => x.Movies).FirstOrDefault(x => x.ActorName == actorname);

                    if (result != null)
                    {
                        return Ok(result);
                    }

                    return NotFound();

                }
                catch (Exception ex)
                {
                    return BadRequest(ex.Message);
                }
            }
        }

        [HttpGet("feladat12")]
        public IActionResult GetActorNumbers()
        {
            using (var context = new CinemadbContext())
            {
                try
                {
                    var result = context.Actors.Count();

                    if (result != null)
                    {
                        return StatusCode(200, "Színészek száma: " + result);
                    }

                    return NotFound();

                }
                catch (Exception ex)
                {
                    return BadRequest("Nem lehet csatlakozni az adatbázishoz!");
                }
            }
        }
    }
}
