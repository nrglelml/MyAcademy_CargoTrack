using CargoTrack.Entity.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CargoTrack.Entity.Entities
{ 
    public class Customer : BaseEntity
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? Email { get; set; }
        public Guid? AppUserId { get; set; } //sisteme kayıtlı olmak zorunda değil, kayıtlıysa AppUserId ile bağlanır

        //Navigation Properties
        public AppUser? AppUser { get; set; }
        public IList<Address> Addresses { get; set; } = new List<Address>();
        public IList<Cargo> SentCargos { get; set; } = new List<Cargo>();
        public IList<Cargo> ReceivedCargos { get; set; } = new List<Cargo>();
    }
}
