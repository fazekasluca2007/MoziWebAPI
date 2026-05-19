using Farkas_Zoltán_Backend.Models;
using Microsoft.AspNetCore.Mvc;

namespace Farkas_Zoltán_Backend.Controllers
{
    [Route("api/movies")]
    [ApiController]
    public class MoviesController : ControllerBase
    {
        [HttpGet("feladat10")]
        public IActionResult Get()
        {
            using (var context = new CinemadbContext())
            {
                try
                {
                    return Ok(context.Movies.Select(movie => new
                    {
                        movie.MovieId,
                        movie.Title,
                        movie.ReleaseDate,
                        movie.ActorId,
                        movie
                    .FilmTypeId
                    }).ToList());
                }
                catch (Exception ex)
                {
                    return BadRequest(ex.Message);
                }
            }
        }

        [HttpPost("feladat13")]
        public IActionResult Get5(string uid, Movie movie)
        {
            string userid = "FKB3F4FEA09CE43C";
            using (var context = new CinemadbContext())
            {
                try
                {
                    if (userid == uid)
                    {
                        var result = context.Movies.Add(movie);
                        context.SaveChanges();

                        CreatedAtAction(nameof(ActorsController.Get), new
                        {
                            id = movie.MovieId
                        }, movie);

                        return StatusCode(201, "Film hozzáadása sikeresen megtörtént.");
                    }
                    else
                    {
                        return StatusCode(401, "Nincs jogosultsága új film felvételéhez!");
                    }
                }
                catch (Exception ex)
                {
                    return BadRequest(ex.Message);
                }
            }
        }
    }
}
