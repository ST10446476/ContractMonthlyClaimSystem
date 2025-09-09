
using System;
using System.Collections.Generic;

namespace ContractClaimsPrototype.Models
{
    public class Claim
    {
        public int ClaimId { get; set; }
        public DateTime Month { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; }
        public ClaimStatus Status { get; set; }
        public int LecturerId { get; set; }
        public Lecturer Lecturer { get; set; }
        public List<Attachment> Attachments { get; set; } = new List<Attachment>();
    }
}
