namespace HospitalNavigationTool.Models
{
    public class Answer
    {
        // The unique ID for the answer
        public int Id { get; set; }

        // The test displayed on the answer button
        public string Text { get; set; }

        // The ID of the new question to ask if this answer is selected.
        // A value of 0 could signify that this is a final answer.
        public int NextQuestionId { get; set; }

        // This property will hold the final department name (e.g., "Biomedical", IT-Hardware")
        // It is nullable because not all answers are final.
        public string? Department { get; set; }

    }
}
