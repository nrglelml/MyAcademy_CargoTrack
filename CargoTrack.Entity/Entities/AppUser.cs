using Microsoft.AspNetCore.Identity;
namespace CargoTrack.Entity.Entities
{
   public class AppUser : IdentityUser<Guid>
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;

        //Navigation Properties
        // Müşteri hesabıysa Customer, personelse Employee dolu olur
        public Customer? Customer { get; set; }
        public Employee? Employee { get; set; }
    }
}
