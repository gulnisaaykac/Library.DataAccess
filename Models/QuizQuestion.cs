namespace Library.DataAccess.Models
{
    public class QuizQuestion
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public string QuestionText { get; set; } = "";
        public string OptionA { get; set; } = "";
        public string OptionB { get; set; } = "";
        public string OptionC { get; set; } = "";
        public string OptionD { get; set; } = "";
        public string CorrectOption { get; set; } = ""; // A/B/C/D
        public string Explanation { get; set; } = "";
        public int SortOrder { get; set; }
    }
}
