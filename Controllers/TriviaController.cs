using Microsoft.AspNetCore.Mvc;
using Trivia.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using Npgsql;

namespace Trivia.Controllers
{
    public class TriviaController : Controller
    {

        // GET: CategoriaControlller
        public ActionResult Index()
        {
            return View();
        }

        // Acción para seleccionar la categoría y la dificultad
        public IActionResult SeleccionarCategoriaYDificultad()
        {
            //genrea un objeto de tipo lista para obtener todas las listas
            List<Categoria> categorias = new Categoria().GetCategorias();

            //las muestra en la view
            ViewBag.Categorias = categorias;

            // Opciones de dificultad
            List<string> dificultades = new List<string> { "facil", "medio", "dificil" };
            ViewBag.Dificultades = dificultades;//return hacia la view 

            return View(); 
        }

        // Acción para mostrar las preguntas de la categoría seleccionada y la dificultad
        public IActionResult MostrarPreguntas(int? categoriaId, string dificultad)
        {
            //valoress predeterminados
            int numeroDePreguntas = 10;
            int tiempoPorPregunta = 10;

            switch (dificultad)//se configura la dificultad
            {
                case "facil":
                    tiempoPorPregunta = 10; // 10 segundos
                    break;
                case "medio":
                    tiempoPorPregunta = 5; // 10 segundos
                    break;
                case "dificil":
                    tiempoPorPregunta = 3; // 30 segundos
                    break;
            }
            
            // Usar el modelo para obtener las preguntas
            var preguntaModel = new Pregunta();
            List<Pregunta> preguntas = preguntaModel.GetPreguntas(categoriaId, numeroDePreguntas);

            ViewBag.Dificultad = dificultad;
            ViewBag.TiempoPorPregunta = tiempoPorPregunta;

            return View(preguntas); // Vista para mostrar preguntas y opciones
        }




        [HttpPost]
        public IActionResult RegistrarRespuestas(Dictionary<int,int> respuestas )
        {
            if (respuestas != null)
            {


                // Accediendo a las cookies desde HttpContext
                var userIdCookie = HttpContext.Request.Cookies["UserId"];
                var userNameCookie = HttpContext.Request.Cookies["UserName"];

                int idJugador = int.Parse(userIdCookie); // Convertir el valor de la cookie a entero
                string nombreUsuario = userNameCookie;   //

                //
                int puntaje = 0;

                // Instanciar los modelos
                var opRespuesta = new OpRespuesta();

                foreach (var respuesta in respuestas)
                {
                    // 'respuesta.Key' es el id de la pregunta y 'respuesta.Value' es el id de la respuesta seleccionada
                    var respuestaId = respuesta.Value; // Esto es el idRespuesta seleccionada 
                    var respuestaCorrecta = opRespuesta.ResByIdGame(respuestaId); // consulta la respuesta de la base de datos

                    // Si la respuesta es correcta, se suma puntos
                    if (respuestaCorrecta.EsCorrecta)
                    {
                        puntaje++; 
                    }
                }



                // Iterar sobre las respuestas del usuario y verificar si son correctas

                /*
                foreach (var respuestaId in respuestas)
                {
                    var respuesta = opRespuesta.ResByIdGame(respuestaId); 
                    // Usamos el modelo para obtener la respuesta


                    if (respuesta.EsCorrecta)
                    {
                        puntaje++;  // Incrementar puntaje si la respuesta es correcta
                    }
                }*/




                // Registrar la partida en la tabla "partida"
                var resultadoPartida = new Partida()
                {
                    IdJugador = idJugador,//id de acuerdo a la cookie
                    Total = puntaje//puntaje de acuerdo a sus repuestas
                };

                resultadoPartida.AddPartidaGame(resultadoPartida);//llama al modelo para anadirlo a la bd
                Partida p = resultadoPartida.select(idJugador);//hace una consulta de la partida recien creada




                /*
       foreach (var respuestaId in respuestas)
       {
           var resultadoss = new Resultado
           {
               IdPregunta = respuestaId,
               IdRespuestaRes = respuestaId,
               IdPartida = resultadoPartida.IdPartida
           };

           // Guardar los resultados en la base de datos
           resultadoss.AddResulGame(resultadoss);
       }
       */

                foreach (var respuesta in respuestas)
                {
                    var resultadoss = new Resultado
                    {
                        IdPregunta = respuesta.Key, // 'respuesta.Key' es el id de la pregunta
                        IdRespuestaRes = respuesta.Value, // 'respuesta.Value' es el id de la respuesta seleccionada de acuerdo a la diccionario que se envian
                        IdPartida = p.IdPartida // Asociamos la respuesta a la partida
                    };

                    // Guardar los resultados en la base de datos
                    resultadoss.AddResulGame(resultadoss);
                }



                // Actualizar las estadísticas del jugador en la tabla "estadistica"
                var estadistica = new Estadistica();

                //se obtiene el id de acuerdo al id del player
                Estadistica validacion = estadistica.byPlayer(idJugador);

                //si no encuntra una tabla en donde el jugador ya tenga datos de partidas
                if (validacion == null)
                {
                    //se crea la estadistica 
                    estadistica.add(idJugador, puntaje);
                }
                else
                {
                    
                    validacion.Puntaje += puntaje; //suma el nuevo puntaje con el de antes
                    validacion.EditEstadistica(validacion);  // Actualiza el puntaje global si ya existe estadística

                }




                // Redirigir a la vista con el puntaje
                return RedirectToAction("Resultado", new { puntaje = puntaje });
            }
            else
            {
                return RedirectToAction("Resultado", new { puntaje = 0 });
            }
        }
        // Acción para mostrar el resultado
        public IActionResult Resultado(int puntaje)
        {
            ViewBag.Puntaje = puntaje;
            return View();
        }
    }
    //
}
