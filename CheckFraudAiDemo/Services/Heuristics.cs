using System.Text.RegularExpressions;
using CheckFraudAiDemo.Models;

namespace CheckFraudAiDemo.Services;

public static class Heuristics
{
    public static Dictionary<string, object> Compute(CheckInput input)
    {
        var notes = new List<string>();

        bool routingDigits = input.RoutingNumber.All(char.IsDigit);
        if (!routingDigits) notes.Add("Routing number contains non-digits.");

        bool checkNoDigits = input.CheckNumber.All(char.IsDigit);
        if (!checkNoDigits) notes.Add("Check number contains non-digits.");

        bool amountWordsHasDigits = Regex.IsMatch(input.AmountWords ?? "", @"\d");
        if (amountWordsHasDigits) notes.Add("Amount words contain digits (unusual).");

        bool amountOutlier = input.AmountNumeric >= 5000;
        if (amountOutlier) notes.Add("High amount threshold triggered (>= 5000).");

        string payeeLower = (input.PayeeName ?? "").Trim().ToLowerInvariant();
        string[] suspiciousTokens = ["cash", "bearer", "urgent", "immediately"];
        bool payeeSuspicious = suspiciousTokens.Any(t => payeeLower.Contains(t));
        if (payeeSuspicious) notes.Add("Payee contains suspicious token.");

        return new Dictionary<string, object>
        {
            ["routing_is_digits"] = routingDigits,
            ["check_number_is_digits"] = checkNoDigits,
            ["amount_words_contains_digits"] = amountWordsHasDigits,
            ["amount_outlier"] = amountOutlier,
            ["payee_contains_suspicious_token"] = payeeSuspicious,
            ["heuristic_flag_count"] = notes.Count,
            ["heuristic_notes"] = notes
        };
    }
}
