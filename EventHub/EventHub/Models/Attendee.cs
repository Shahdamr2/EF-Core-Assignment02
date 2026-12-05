using System;
using System.Collections.Generic;
using System.Text;

namespace EventHub.Models
{
    public class Attendee
    {
        public int Id { get; set; }

        public string FullName { get; set; }

        public string Email { get; set; }

        public string Street { get; set; }

        public string City { get; set; }

        public string Country { get; set; }

        public string PostalCode { get; set; }

        // One-to-One (Optional)
        public Badge? Badge { get; set; }
    }
}
