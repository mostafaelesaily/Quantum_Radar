using Quantum_Radar.Models;
using Quantum_Radar.Rules.Base;

public class QuRadar
{
    private readonly List<IRule> _rules;
    private readonly List<Fine> _issuedFines = new List<Fine>();
    private readonly Dictionary<string, int> _violationCounts = new Dictionary<string, int>();

    public QuRadar(List<IRule> rules)
    {
        _rules = rules;
    }

    public Fine ProcessObservation(Observation observation)
    {
        var violations = new List<Violation>();

        foreach (var rule in _rules)
        {
            var violation = rule.Evaluate(observation);
            if (violation == null)
                continue;

            violations.Add(violation);

            if (_violationCounts.ContainsKey(violation.RuleName))
                _violationCounts[violation.RuleName] += 1;
            else
                _violationCounts[violation.RuleName] = 1;
        }

        if (violations.Count == 0)
            return null;

        var fine = new Fine(observation.PlateNumber, violations);
        _issuedFines.Add(fine);
        return fine;
    }

    public Dictionary<string, decimal> GetAllPossibleFines()
    {
        var result = new Dictionary<string, decimal>();

        foreach (var fine in _issuedFines)
        {
            if (result.ContainsKey(fine.PlateNumber))
                result[fine.PlateNumber] += fine.TotalAmount;
            else
                result[fine.PlateNumber] = fine.TotalAmount;
        }

        return result;
    }

    public Dictionary<string, int> GetViolationCounts()
    {
        return _violationCounts;
    }
}