using System;

namespace CRM.Models
{
    public class User
    {
        public int Id { get; set; }

        // LOGIN
        public string Username { get; set; }
        public string Password { get; set; }

        // ROLE
        public string Role { get; set; }

        // CRM USER DETAILS
        public string CustomerId { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }

        // PRODUCT
        public int? ProductId { get; set; }
        public virtual Product Product { get; set; }

        // STATUS
        public string Status { get; set; }

        // DATE
        public DateTime? JoinDate { get; set; }

        // NOTES
        public string Notes { get; set; }
    }
}