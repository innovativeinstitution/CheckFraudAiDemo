using System.Text;
using System.Text.Json;
using CheckFraudAiDemo.Models;
using OpenAI.Chat;

namespace CheckFraudAiDemo.Services;

public class OpenAiFraudService
{
    private readonly string _model;
    private readonly string _apiKey;

    public OpenAiFraudService(IConfiguration config)
    {
        _model = config["OpenAI:Model"] ?? "gpt-4o-mini";
        _apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY") ?? "";
        if (string.IsNullOrWhiteSpace(_apiKey))
            throw new InvalidOperationException("OPENAI_API_KEY environment variable is not set.");
    }

    public FraudAssessment Analyze(CheckInput input, Dictionary<string, object> heuristics)
    {
        // Build a strict JSON Schema for deterministic output
        // Uses ChatResponseFormat.CreateJsonSchemaFormat from the official OpenAI .NET SDK. :contentReference[oaicite:3]{index=3}
        byte[] schemaBytes = Encoding.UTF8.GetBytes("""
        {
          "type": "object",
          "additionalProperties": false,
          "properties": {
            "risk_level": { "type": "string", "enum": ["LOW","MEDIUM","HIGH"] },
            "risk_score_0_100": { "type": "integer", "minimum": 0, "maximum": 100 },
            "recommended_action": { "type": "string", "enum": ["APPROVE","MANUAL_REVIEW","REJECT"] },
            "flags": {
              "type": "array",
              "items": {
                "type": "object",
                "additionalProperties": false,
                "properties": {
                  "type": { "type": "string" },
                  "severity": { "type": "string", "enum": ["low","medium","high"] },
                  "evidence": { "type": "string" }
                },
                "required": ["type","severity","evidence"]
              }
            },
            "short_explanation": { "type": "string" }
          },
          "required": ["risk_level","risk_score_0_100","recommended_action","flags","short_explanation"]
        }
        """);

        var client = new ChatClient(_model, _apiKey);

        var messages = new List<ChatMessage>
        {
            new SystemChatMessage(
                "You are a bank fraud risk analyst. " +
                "Given sanitized check details and heuristic features, return a fraud assessment. " +
                "Be conservative: if strong indicators exist, choose MANUAL_REVIEW or REJECT. " +
                "Return ONLY JSON matching the provided schema."
            ),
            new UserChatMessage(JsonSerializer.Serialize(new
            {
                check_details = new
                {
                    issuer_name = input.IssuerName,
                    payee_name = input.PayeeName,
                    check_number = input.CheckNumber,
                    routing_number = input.RoutingNumber,
                    account_last4 = input.AccountLast4,
                    amount_numeric = input.AmountNumeric,
                    amount_words = input.AmountWords,
                    check_date = input.CheckDate,
                    memo = input.Memo ?? "",
                    deposit_channel = input.DepositChannel
                },
                heuristics
            }))
        };

        var options = new ChatCompletionOptions
        {
            ResponseFormat = ChatResponseFormat.CreateJsonSchemaFormat(
                jsonSchemaFormatName: "fraud_assessment",
                jsonSchema: BinaryData.FromBytes(schemaBytes),
                jsonSchemaIsStrict: true
            )
        };

        ChatCompletion completion = client.CompleteChat(messages, options);

        // The SDK returns content as text; parse JSON into our model.
        using JsonDocument doc = JsonDocument.Parse(completion.Content[0].Text);
        var root = doc.RootElement;

        var assessment = new FraudAssessment
        {
            RiskLevel = root.GetProperty("risk_level").GetString() ?? "MEDIUM",
            RiskScore0To100 = root.GetProperty("risk_score_0_100").GetInt32(),
            RecommendedAction = root.GetProperty("recommended_action").GetString() ?? "MANUAL_REVIEW",
            ShortExplanation = root.GetProperty("short_explanation").GetString() ?? ""
        };

        foreach (var f in root.GetProperty("flags").EnumerateArray())
        {
            assessment.Flags.Add(new FraudFlag
            {
                Type = f.GetProperty("type").GetString() ?? "",
                Severity = f.GetProperty("severity").GetString() ?? "medium",
                Evidence = f.GetProperty("evidence").GetString() ?? ""
            });
        }

        return assessment;
    }
}
