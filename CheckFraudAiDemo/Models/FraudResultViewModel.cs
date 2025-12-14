namespace CheckFraudAiDemo.Models;

public class FraudResultViewModel
{
    public CheckInput Input { get; set; } = new();
    public Dictionary<string, object> Heuristics { get; set; } = new();
    public FraudAssessment Assessment { get; set; } = new();
}
