using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Schedule_Management.Models
{
    public class PasswordResetOtp
    {
        [Key]
        public int OtpId { get; set; }

        public int UserId { get; set; }

        [Required]
        [StringLength(256)]
        public string OtpHash { get; set; } = null!;

        public int Attempts { get; set; }

        public DateTime CreatedAtUtc { get; set; }

        public DateTime ExpiresAtUtc { get; set; }

        public DateTime? VerifiedAtUtc { get; set; }

        public string? ResetTokenHash { get; set; }

        public DateTime? ResetTokenExpiresAtUtc { get; set; }

        public bool IsUsed { get; set; }

        [ForeignKey(nameof(UserId))]
        public virtual User User { get; set; } = null!;
    }
}
