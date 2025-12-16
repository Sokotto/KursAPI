using System;
using System.Collections.Generic;

namespace KursClient.Models
{
    public partial class Person
    {
        public int Idperson { get; set; }

        public string Surname { get; set; } = null!;

        public string FirstName { get; set; } = null!;

        public string? LastName { get; set; }

        public string Phone { get; set; } = null!;

        public virtual ICollection<Customer> Customers { get; set; } = new List<Customer>();
        public string Email { get; internal set; }
        public string Password { get; internal set; }
    }
}
