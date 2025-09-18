using System.Security.Claims;

namespace HospitalNavigationTool.Models
{
    // This class acts as a container to pass multiple pieces of data
    // from the AdminController to its View.
    public class AdminViewModel
    {
        public IEnumerable<Question> Questions { get; set; }
        public IEnumerable<RedirectionRule> Rules { get; set; }

        // Properties for debugging
        public string? CurrentUserName { get; set; }
        public IEnumerable<Claim> UserClaims { get; set; }
    }
}
