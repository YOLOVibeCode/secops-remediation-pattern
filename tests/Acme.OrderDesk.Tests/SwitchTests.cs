using Acme.OrderDesk.Security;

namespace Acme.OrderDesk.Tests;

/// <summary>
/// One switch per control, read from configuration. A missing switch means the old side.
/// Anything the application does not understand stops it, so a typo cannot choose a side.
/// </summary>
public class SwitchTests
{
    public static IEnumerable<object[]> Controls => Enum.GetValues<Control>().Select(c => new object[] { c });

    [Fact]
    public void Keep_with_no_switch_set_everything_runs_the_old_way()
    {
        var swap = SwapSettings.From(new Dictionary<string, string>());

        Assert.All(Enum.GetValues<Control>(), control => Assert.Equal(Side.Legacy, swap[control]));
    }

    [Theory, MemberData(nameof(Controls))]
    public void Keep_each_control_has_its_own_switch(Control control)
    {
        var swap = SwapSettings.From(new Dictionary<string, string> { [$"Swap:{control}"] = "Replacement" });

        Assert.Equal(Side.Replacement, swap[control]);
        Assert.All(Enum.GetValues<Control>().Where(other => other != control), other => Assert.Equal(Side.Legacy, swap[other]));
    }

    [Fact]
    public void Change_a_switch_value_that_is_not_understood_stops_the_application()
    {
        var config = new Dictionary<string, string> { ["Swap:Signing"] = "Replacment" };   // a typo

        Assert.Throws<InvalidOperationException>(() => SwapSettings.From(config));
    }

    [Fact]
    public void Change_a_switch_name_that_is_not_understood_stops_the_application()
    {
        var config = new Dictionary<string, string> { ["Swap:Signng"] = "Replacement" };   // a typo in the name: the control stays on the old side, unnoticed

        Assert.Throws<InvalidOperationException>(() => SwapSettings.From(config));
    }

    [Fact]
    public void Keep_a_switch_name_that_is_a_number_stops_the_application()
    {
        // Signing is the second control, so a reader that parsed numbers would take Swap:1 for Swap:Signing.
        var spelledOut = new Dictionary<string, string> { ["Swap:Signing"] = "Replacement" };
        Assert.Equal(Side.Replacement, SwapSettings.From(spelledOut)[Control.Signing]);

        var asNumber = new Dictionary<string, string> { ["Swap:1"] = "Replacement" };

        Assert.Throws<InvalidOperationException>(() => SwapSettings.From(asNumber));
    }

    [Fact]
    public void Keep_a_switch_value_that_is_a_number_stops_the_application()
    {
        // Replacement is the second side, so a reader that parsed numbers would take "1" for "Replacement".
        var spelledOut = new Dictionary<string, string> { ["Swap:Signing"] = "Replacement" };
        Assert.Equal(Side.Replacement, SwapSettings.From(spelledOut)[Control.Signing]);

        var asNumber = new Dictionary<string, string> { ["Swap:Signing"] = "1" };

        Assert.Throws<InvalidOperationException>(() => SwapSettings.From(asNumber));
    }
}
