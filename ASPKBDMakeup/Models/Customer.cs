using Microsoft.AspNetCore.Identity;

namespace ASPKBDMakeup.Models
{
    public class Customer : IdentityUser
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime RegisteredOn { get; set; }
        public ICollection<Order> Orders { get; set; }

    }
}
