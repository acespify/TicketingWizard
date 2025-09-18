namespace HospitalNavigationTool.Models
{
    public class RedirectionRule
    {
        // This property is essential for uniquely identifying each rule.
        public int RuleID { get; set; }
        // The final URL to redirect the user to 
        public string DestinationURL { get; set; }

        // The name of the department associated with this rule
        public string Department { get; set; }

       
    }
}
