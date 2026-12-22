using System.Reflection;
using Acme.OrderDesk.Security;
using Acme.OrderDesk.Security.OldSide;

namespace Acme.OrderDesk.Tests.Guards;

/// <summary>
/// The interface segregation principle, made checkable. Each guard is followed by its twin:
/// the same rule, shown objecting to an example that breaks it.
/// </summary>
public class SeamGuardTests
{
    private static readonly Assembly Production = typeof(ISecretSource).Assembly;

    private static IEnumerable<Type> Seams => Production.GetTypes()
        .Where(t => t.IsInterface && t.Namespace == "Acme.OrderDesk.Security");

    private static IEnumerable<Type> Callers => Production.GetTypes()
        .Where(t => t is { IsClass: true, IsAbstract: false, IsPublic: true } && t.Namespace == "Acme.OrderDesk.Legacy");

    // ------------------------------------------------------------------ one small thing per seam
    [Fact]
    public void Guard_every_seam_has_at_most_two_members() =>
        Assert.Empty(SeamRules.TooBig(Seams));

    [Fact]
    public void Guard_the_seam_rule_objects_to_a_fat_interface() =>
        Assert.Equal(["IFatSeam has 3 members"], SeamRules.TooBig([typeof(IFatSeam), typeof(IRequestSigner)]));

    // ------------------------------------------------------------------ callers ask the seam, never a side
    [Fact]
    public void Guard_callers_take_seams_and_not_sides()
    {
        Assert.NotEmpty(Callers);   // the guard has something to look at
        Assert.Empty(SeamRules.TakeASide(Callers));
    }

    [Fact]
    public void Guard_the_caller_rule_objects_to_a_caller_that_takes_a_side() =>
        Assert.Equal(["CallerThatTakesASide takes LegacyWebhookGate"], SeamRules.TakeASide([typeof(CallerThatTakesASide)]));

    // ------------------------------------------------------------------ only the wiring knows both sides exist
    [Fact]
    public void Guard_only_the_wiring_names_a_side()
    {
        var offenders = Repo.SourceFiles()
            .Where(f => !Repo.IsUnder(f, "OldSide") && !Repo.IsUnder(f, "NewSide") && Path.GetFileName(f) != "Swap.cs")
            .Where(f => SeamRules.NamesASide(File.ReadAllText(f)))
            .Select(Path.GetFileName)
            .ToList();

        Assert.Empty(offenders);
    }

    [Fact]
    public void Guard_the_wiring_rule_objects_to_a_file_that_names_a_side()
    {
        Assert.True(SeamRules.NamesASide("using Acme.OrderDesk.Security.OldSide;"));
        Assert.False(SeamRules.NamesASide("using Acme.OrderDesk.Security;"));
    }

    // ------------------------------------------------------------------ every test says what it is for
    [Fact]
    public void Guard_every_test_says_what_kind_it_is()
    {
        var unnamed = typeof(SeamGuardTests).Assembly.GetTypes()
            .SelectMany(t => t.GetMethods())
            .Where(m => m.GetCustomAttributes<Xunit.FactAttribute>().Any())
            .Where(m => SeamRules.KindOf(m.Name) is null)
            .Select(m => $"{m.DeclaringType!.Name}.{m.Name}")
            .ToList();

        Assert.Empty(unnamed);
    }

    [Fact]
    public void Guard_the_naming_rule_objects_to_a_test_that_does_not_say_its_kind()
    {
        Assert.Null(SeamRules.KindOf("It_works"));
        Assert.Equal("Keep", SeamRules.KindOf("Keep_the_receiver_accepts_what_the_signer_produces"));
        Assert.Equal("Pin", SeamRules.KindOf("AP08_a_quote_in_the_name_ends_the_sql_string"));
    }

    // ------------------------------------------------------------------ bad examples for the twins
    internal interface IFatSeam { void A(); void B(); void C(); }

    internal sealed class CallerThatTakesASide(LegacyWebhookGate gate) { public LegacyWebhookGate Gate => gate; }
}
