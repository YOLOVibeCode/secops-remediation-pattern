using Acme.OrderDesk.Security;

namespace Acme.OrderDesk.Tests;

/// <summary>Keep tests run on every side that exists. Retiring a side removes it from here and from nowhere else.</summary>
public static class Sides
{
    public static IEnumerable<object[]> Both => Enum.GetValues<Side>().Select(side => new object[] { side });

    /// <summary>Each case on each side, for a Keep test that takes (Side, case).</summary>
    public static IEnumerable<object[]> Each(params string[] cases) =>
        from side in Enum.GetValues<Side>() from one in cases select new object[] { side, one };
}
