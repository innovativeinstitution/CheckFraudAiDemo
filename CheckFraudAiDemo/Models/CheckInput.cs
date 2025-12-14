using System.ComponentModel.DataAnnotations;

namespace CheckFraudAiDemo.Models;

public class CheckInput
{
    [Required, StringLength(120)]
    public string IssuerName { get; set; } = "";

    [Required, StringLength(120)]
    public string PayeeName { get; set; } = "";

    [Required, StringLength(20)]
    public string CheckNumber { get; set; } = "";

    [Required, StringLength(12)]
    public string RoutingNumber { get; set; } = "";

    [Required, StringLength(4, MinimumLength = 4)]
    public string AccountLast4 { get; set; } = "";

    [Required, Range(0.01, 100000000)]
    public decimal AmountNumeric { get; set; }

    [Required, StringLength(300)]
    public string AmountWords { get; set; } = "";

    [Required, StringLength(20)]
    public string CheckDate { get; set; } = ""; // keep demo-simple

    [StringLength(200)]
    public string? Memo { get; set; }

    [Required]
    public string DepositChannel { get; set; } = "MOBILE"; // MOBILE/TELLER/ATM/RDC
}
