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
}
