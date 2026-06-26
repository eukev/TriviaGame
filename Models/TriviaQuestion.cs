namespace Trivia.Models
{
    public class TriviaQuestion
    {
        public string Question { get; set; }
        public string CorrectAnswer { get; set; }
        public string[] IncorrectAnswers { get; set; }
        public TriviaQuestion(string Question, string CorrectAnswer, string[] IncorrectAnswers) {
            this.Question = Question;
            this.CorrectAnswer = CorrectAnswer;
            this.IncorrectAnswers = IncorrectAnswers;
        }

        public TriviaQuestion() { }

        

    }


}
