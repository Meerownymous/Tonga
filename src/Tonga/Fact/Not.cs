namespace Tonga.Fact;

/// <summary>
/// Logical NOT.
/// </summary>
public sealed class Not(IFact fact) : FactEnvelope(
    new AsFact(fact.IsFalse)
);
