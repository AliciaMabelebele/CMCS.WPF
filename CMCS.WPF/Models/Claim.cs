using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMCS.WPF.Models
{
    public class Claim
    {
        [Key]
        public int ClaimId { get; set; }

        [Required]
        public int LecturerId { get; set; }

        [Required]
        public DateTime SubmissionDate { get; set; } = DateTime.Now;

        [Required]
        [Column(TypeName = "decimal(10, 2)")]
        public decimal HoursWorked { get; set; }

        [Required]
        [Column(TypeName = "decimal(10, 2)")]
        public decimal HourlyRate { get; set; }

        [Required]
        [Column(TypeName = "decimal(10, 2)")]
        public decimal TotalAmount { get; set; }

        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected

        [MaxLength(1000)]
        public string? Notes { get; set; }

        public DateTime? ApprovalDate { get; set; }

        [MaxLength(200)]
        public string? ApprovedBy { get; set; }

        [MaxLength(1000)]
        public string? RejectionReason { get; set; }

        // Navigation properties
        [ForeignKey("LecturerId")]
        public virtual User? Lecturer { get; set; }

        public virtual ICollection<Document> Documents { get; set; } = new List<Document>();
    }
}