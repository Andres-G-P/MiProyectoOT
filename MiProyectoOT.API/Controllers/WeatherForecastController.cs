using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace MiProyectoOT.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries =
        [
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        ];

        // -----------------------------
        // CÓDIGO ORIGINAL (COMENTADO)
        // -----------------------------

        //[HttpGet(Name = "GetWeatherForecast")]
        //public IEnumerable<WeatherForecast> Get()
        //{
        //    return Enumerable.Range(1, 5).Select(index => new WeatherForecast
        //    {
        //        Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
        //        TemperatureC = Random.Shared.Next(-20, 55),
        //        Summary = Summaries[Random.Shared.Next(Summaries.Length)]
        //    })
        //    .ToArray();
        //}


        // ----------------------------------------------------
        // NUEVA VERSIÓN: admite ?days= (por defecto 5, máx. 14)
        // Devuelve 400 si days < 1 o > 14
        // Calcula TemperatureF si la clase lo soporta.
        // ----------------------------------------------------
        [HttpGet(Name = "GetWeatherForecast")]
        public ActionResult<IEnumerable<WeatherForecast>> Get([FromQuery] int days = 5)
        {
            if (days < 1 || days > 14)
            {
                return BadRequest("El parámetro 'days' debe estar entre 1 y 14.");
            }

            // var result = ...
            // Sustituido por tipo explícito: WeatherForecast[]
            WeatherForecast[] result = Enumerable.Range(1, days)
                .Select(index =>
                {
                    // var tempC = ...
                    int tempC = Random.Shared.Next(-20, 55);

                    // var wf = new WeatherForecast ...
                    WeatherForecast wf = new WeatherForecast
                    {
                        Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                        TemperatureC = tempC,
                        Summary = Summaries[Random.Shared.Next(Summaries.Length)]
                    };

                    // Si tu clase WeatherForecast tiene la propiedad calculada TemperatureF,
                    // no hace falta asignarla (se calcula sola). Si NO la tiene y la quieres
                    // incluir en la respuesta, podrías mapear a un DTO propio aquí.

                    return wf;
                })
                .ToArray();

            return Ok(result);
        }
    }
}
// Test OT