using Microsoft.AspNetCore.Mvc;
using CheckFraudAiDemo.Models;
using CheckFraudAiDemo.Services;

namespace CheckFraudAiDemo.Controllers;

public class FraudController : Controller
{
    private readonly OpenAiFraudService _ai;

    public FraudController(OpenAiFraudService ai)
    {
        _ai = ai;
    }

    [HttpGet]
    public IActionResult Index()
    {
        // Prefill demo values
        return View(new CheckInput
        {
            IssuerName = "Acme Corp",
            PayeeName = "Acme Supplies",
            CheckNumber = "1042",
            RoutingNumber = "123456789",
            AccountLast4 = "1234",
            AmountNumeric = 9850.00m,
            AmountWords = "Nine thousand eight hundred fifty and 00/100",
            CheckDate = DateTime.UtcNow.ToString("yyyy-MM-dd"),
            Memo = "Invoice 8831",
            DepositChannel = "MOBILE"
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Analyze(CheckInput input)
    {
        if (!ModelState.IsValid)
            return View("Index", input);

        var heuristics = Heuristics.Compute(input);
        var assessment = _ai.Analyze(input, heuristics);

        var vm = new FraudResultViewModel
        {
            Input = input,
            Heuristics = heuristics,
            Assessment = assessment
        };

        return View("Result", vm);
    }
}
