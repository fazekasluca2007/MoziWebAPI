using Farkas_Zoltán_Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Farkas_Zoltán_Backend.Controllers
{
    [Route("api/filmtypes")]
    [ApiController]
    public class Film_Types_Controller : ControllerBase
    {
        [HttpGet("feladat11")]
        public IActionResult Get()
        {
            using (var context = new CinemadbContext())
            {
                try
                {
                    var result = context.FilmTypes.Include(x => x.Movies).ToList();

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
    }
}
