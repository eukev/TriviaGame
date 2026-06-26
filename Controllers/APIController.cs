using Microsoft.AspNetCore.Mvc;
using Microsoft.DotNet.MSIdentity.Shared;
using NuGet.Versioning;
using System.Text.Json;
using Trivia.Models;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Trivia.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class APIController : ControllerBase
    {
        //se genera el json con todos los datos
        private static readonly List<Tip> _tip = new List<Tip>
        {
            new Tip{Id=1, Titulo="Sabias que...", Descripcion="Los pulpos tienen tres corazones"},
            new Tip{Id=2, Titulo="Curiosidad...", Descripcion="Las abejas pueden reconocer rostros humano"},
            new Tip{Id=3, Titulo="Dato Curioso...", Descripcion="Los flamencos rosados nacen grices"},
            new Tip{Id=4, Titulo="Sabias que?...", Descripcion="Los Kolasa duermen hasta 22 horas al dia"},
            new Tip{Id=5, Titulo="Dato Interesante...", Descripcion="El corazon de una ballena azul pesa mas que un automovil"},
            new Tip{Id=6, Titulo="Dato asombroso...", Descripcion="Las arañas no pueden volar, pero algunos de sus hilos pueden viajar atravez del aire"},
            new Tip{Id=7, Titulo="Curiosidad...", Descripcion="Los perros tienen un sentido del olfato entre 10.000 y 100.000 veces mas agudo que los humanos"},
            new Tip{Id=8, Titulo="Dato sorprendente", Descripcion="El sol es 400 veces mas grande que la luna, pero esta a 400 veces mas lejos, lo que crea el fenomeno de los eclipses"},
            new Tip{Id=9, Titulo="Sabias que?...", Descripcion="Los camellos tienen tres parpados para protegerse de las tormentas de arena"},
            new Tip{Id=10, Titulo="Curiosidad", Descripcion="El agua caliente puede congelarse más rapido que el agua fria. Este fenomeno se llama el efecto Mpemba"},
            new Tip{Id=11, Titulo="Dato Curioso", Descripcion="Las ranas pueden sobrivir sin comida mas de dos semanas"},
            new Tip{Id=12, Titulo="Sabias que...", Descripcion="El cafe fue descubierto por cabras que comian los granos de cafe y mostraban comportaminetos energeticos"},
            new Tip{Id=13, Titulo="Asombroso", Descripcion="Las cebras son blancas con rayas negras, no al reves"},
            new Tip{Id=14, Titulo="Dato impresionante...", Descripcion="Un dia en venus es mas largo que un año en venus, debido a su rotacion mas lenta"},
            new Tip{Id=15, Titulo="Sabias que...", Descripcion="Las estrellas de mar no tienen cerebro, pero pueden regenerar sus extremidades"},
            new Tip{Id=16, Titulo="Curiosidad curiosa...", Descripcion="Los caracoles pueden dormir hasta tres años seguidos"},
            new Tip{Id=17, Titulo="Sabias que?", Descripcion="La tierra no es una esfera perfecta, sino que esta ligeramente achatada en los polos"},
            new Tip{Id=18, Titulo="Dato asombroso.", Descripcion="La lengua de la ballena azul puede pesar tanto como un elefante"},
            new Tip{Id=19, Titulo="Curiosidad animal...", Descripcion="Los elefantes son los unicos animales que no pueden saltar"},
            new Tip{Id=20, Titulo="Sabias que...", Descripcion="Las jirafas tienen el cuello largo, pero solo tienen siete vertebras, al igual que los humanos"}

        };

        // GET api/API/genera un lista de todos los tips
        [HttpGet]
        public ActionResult<List<Tip>> Get()
        {
            try
            {
               //obtinene la list
                return Ok(_tip);
            }
            catch (HttpRequestException ex)
            {
                return StatusCode(500, $"Error al obtener datos: {ex.Message}");
            }
        }

        //obtener de acuerdo al id
        // GET api/<APIController>/5
        [HttpGet("{id}")]
        public ActionResult<Tip> Get(int id)
        {
            var tip = _tip.FirstOrDefault(t => t.Id==id);
            if (tip == null)
            {
                return NotFound();
            }
            return Ok(tip);
        }

        //obtener un id randow
        [HttpGet("random")]
        public ActionResult<Tip> GetRandomTip()
        {
            Random rand = new Random();
            var random = _tip[rand.Next(_tip.Count)];//genera el id randow de acuerdo al tamano de la List
            return Ok(random);
        }



        // POST api/<APIController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<APIController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<APIController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
