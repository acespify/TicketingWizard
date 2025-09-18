namespace HospitalNavigationTool.Models
{
    public class Question
    {
        // Creating a unique ID for the question
        public int Id { get; set; }

        // The question text to be displayed to the user 
        public string Text { get; set; }

        // A list of possible answers for this question
        public List<Answer> Options { get; set; }

        // Adding a property for an image
        public string? ImageUrl { get; set; }

        public Question()
        {
            Options = new List<Answer>();
        }
    }
}
