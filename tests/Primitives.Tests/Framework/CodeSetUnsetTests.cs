// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using BeneficialStrategies.Iso20022.Codesets;

namespace BeneficialStrategies.Iso20022.Tests.Framework;

/// <summary>A code that was never set must not read as one of the codes: no code set has a code with the value of <c>default</c>.</summary>
public class CodeSetUnsetTests
{
    [Fact]
    public void NoCodeSetHasACodeForTheDefaultValue()
    {
        var codeSets = typeof(CreditDebitCode).Assembly.GetExportedTypes()
            .Where(t => t.IsEnum && t.Namespace == typeof(CreditDebitCode).Namespace)
            .ToList();

        Assert.NotEmpty(codeSets);
        Assert.Empty(codeSets.Where(t => Enum.IsDefined(t, Activator.CreateInstance(t)!)).Select(t => t.Name));
    }
}
