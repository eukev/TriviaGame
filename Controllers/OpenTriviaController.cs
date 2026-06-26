using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Trivia.Models;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using Google.Cloud.Translation.V2; // Necesitamos este paquete

namespace Trivia.Controllers
{
    public class OpenTriviaController : Controller
    {
        private readonly TranslationClient _translationClient;

        public OpenTriviaController()
        {
            // Inicializamos el cliente de Google Translation con la clave de la API
            _translationClient = TranslationClient.CreateFromApiKey("AIzaSyCciFB-2ycY3yUEw14aanJukGcF0X8xDcU"); 
        }

        public async Task<IActionResult> Index()
        {
            var triviaQuestions = await GetTriviaQuestions(); // Llamamos a la API para obtener las preguntas
            return View(triviaQuestions); // Pasamos las preguntas a la vista
        }

        // Acción para obtener preguntas de trivia
        private async Task<TriviaQuestion[]> GetTriviaQuestions()
        {
            var client = new HttpClient();
            var url = "https://opentdb.com/api.php?amount=5&type=multiple"; // URL de la API
            var response = await client.GetStringAsync(url); // Hacemos la solicitud GET a la API

            var triviaData = JsonConvert.DeserializeObject<dynamic>(response); // Convertimos la respuesta JSON en un objeto dinámico

            var questions = new TriviaQuestion[5]; // Creamos un arreglo para guardar las preguntas

            // Iteramos sobre las preguntas obtenidas y las guardamos en el arreglo
            for (int i = 0; i < 5; i++)
            {
                var question = triviaData.results[i];
                var incorrectAnswers = question.incorrect_answers.ToObject<string[]>(); // Lista de respuestas incorrectas

                // Traducimos la pregunta
                var translatedQuestion = await TrasnlatedTextAsync(question.question.ToString(), "es");

                // Traducimos las respuestas incorrectas
                List<Task<string>> translationTasks = new List<Task<string>>();
                foreach (var answer in incorrectAnswers)
                {
                    translationTasks.Add(TrasnlatedTextAsync(answer, "es"));
                }
                var translatedAnswers = await Task.WhenAll(translationTasks);

                // Traducir la respuesta correcta también 
                var translatedCorrectAnswer = await TrasnlatedTextAsync(question.correct_answer.ToString(), "es");

                questions[i] = new TriviaQuestion
                {
                    Question = translatedQuestion, // Asignamos la pregunta traducida
                    CorrectAnswer = translatedCorrectAnswer, // Asignamos la respuesta correcta traducida
                    IncorrectAnswers = translatedAnswers // Respuestas incorrectas traducidas (sin necesidad de ToList())
                };
            }

            return questions; // Devolvemos las preguntas al controlador
        }

        // Método que traduce un texto a otro idioma usando Google Cloud Translation API
        private async Task<string> TrasnlatedTextAsync(string text, string targetLanguage)
        {
            // Usamos el cliente de Google para traducir el texto
            var response = await _translationClient.TranslateTextAsync(text, targetLanguage);
            return response.TranslatedText; // Retornamos el texto traducido
        }

        // Acción POST que verifica las respuestas del usuario
        [HttpPost]
        public async Task<IActionResult> CheckAnswers(Dictionary<string, string> answers)
        {
            var triviaQuestions = await GetTriviaQuestions(); // Llamamos de manera asíncrona a GetTriviaQuestions

            int score = 0;

            foreach (var question in triviaQuestions)
            {
                if (answers.ContainsKey(question.Question) && answers[question.Question] == question.CorrectAnswer)
                {
                    score++; // Si la respuesta es correcta, aumentamos el puntaje
                }
            }

            return View("CheckAnswers", score); // Pasamos el puntaje a una vista de resultados
        }
    }
}
