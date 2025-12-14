namespace CheckFraudAiDemo.Models;

public class FraudFlag
{
    public string Type { get; set; } = "";
    public string Severity { get; set; } = ""; // low/medium/high
    public string Evidence { get; set; } = "";
}

public class FraudAssessment
{
    public string RiskLevel { get; set; } = ""; // LOW/MEDIUM/HIGH
    public int RiskScore0To100 { get; set; }
    public string RecommendedAction { get; set; } = ""; // APPROVE/MANUAL_REVIEW/REJECT
    public List<FraudFlag> Flags { get; set; } = new();
    public string ShortExplanation { get; set; } = "";
}
