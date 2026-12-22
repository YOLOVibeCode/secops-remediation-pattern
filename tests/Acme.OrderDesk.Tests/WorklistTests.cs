using System.Text.RegularExpressions;
using Acme.OrderDesk.Legacy;
using Acme.OrderDesk.Security;
using Acme.OrderDesk.Security.OldSide;

namespace Acme.OrderDesk.Tests;

/// <summary>
/// Pins for the eighteen anti-patterns still on the worklist, exactly as found.
/// When one goes through the pattern, its pin is replaced by Keep tests and a Change test.
/// </summary>
public class AsFoundPins
{
    [Fact]
    public void AP02_the_connection_string_carries_a_password() =>
        Assert.Contains("Password=", OrderRepository.ConnectionString);

    [Fact]
    public void AP04_a_terminal_is_handed_the_supplier_credential() =>
        Assert.Contains("made-up-value", new TerminalConfig().ForTerminal("made-up-value"));

    [Fact]
    public void AP06_AP09_the_log_line_holds_the_card_fields()
    {
        var log = new ListLog();

        new PaymentLogger(log).Record(new PaymentRequest("A-1001", "CARD-NUMBER-PLACEHOLDER", "CODE-PLACEHOLDER", 21.47m));

        Assert.Contains("CARD-NUMBER-PLACEHOLDER", log.Lines.Single());
        Assert.Contains("CODE-PLACEHOLDER", log.Lines.Single());
    }

    [Fact]
    public void AP07_contact_details_leave_for_the_outside_service()
    {
        var outside = new RecordingSummarizer();

        new FeedbackService(outside).Summarize(null, "late delivery");

        Assert.Contains("someone@example.invalid", outside.Received.Single());
        Assert.Contains("555-0100", outside.Received.Single());
    }

    [Fact]
    public void AP08_a_quote_in_the_name_ends_the_sql_string() =>
        Assert.Equal("SELECT * FROM Orders WHERE CustomerName = 'O'Brien'", new OrderRepository().FindByCustomerSql("O'Brien"));

    [Fact]
    public void AP08_dots_in_the_order_id_walk_out_of_the_orders_path() =>
        Assert.Equal("/admin", new SupplierClient(new LegacySha1Signer(new LegacySecretSource())).OrderUri("../admin").AbsolutePath);

    [Fact]
    public void AP10_an_error_in_the_permission_check_counts_as_a_yes() =>
        Assert.True(new RefundApproval().MayRefund(() => throw new InvalidOperationException("permission service is down")));

    [Fact]
    public void AP11_a_caller_can_read_someone_elses_order()
    {
        var lookup = new OrderLookup(new Dictionary<string, Order> { ["A-1001"] = new("A-1001", "owner-1", 21.47m) });

        Assert.Equal("owner-1", lookup.Get("someone-else", "A-1001")?.OwnerId);
    }

    [Fact]
    public void AP12_the_same_password_always_hashes_to_the_same_unsalted_value()
    {
        var store = new PasswordStore();

        Assert.Equal(store.Hash("made-up-password"), store.Hash("made-up-password"));
        Assert.Equal(32, store.Hash("made-up-password").Length);   // 128 bits: a fast hash, not a password hash
    }

    [Fact]
    public void AP13_a_reset_token_can_be_predicted_from_the_seed() =>
        Assert.Equal(new ResetTokens().Next(42), new ResetTokens().Next(42));

    [Fact]
    public void AP14_a_certificate_that_does_not_validate_is_accepted() =>
        Assert.True(SupplierTransport.AcceptCertificate(System.Net.Security.SslPolicyErrors.RemoteCertificateNameMismatch));

    [Fact]
    public void AP15_dots_in_the_file_name_walk_out_of_the_folder()
    {
        var folder = Path.Combine(Path.GetTempPath(), "invoices");

        Assert.DoesNotContain("invoices", new InvoiceFiles(folder).PathFor("../other.txt"));
    }

    [Fact]
    public void AP16_an_internal_address_is_fetched_like_any_other() =>
        Assert.True(new LinkPreview().Target("http://localhost/admin").IsLoopback);

    [Fact]
    public void AP17_markup_in_a_name_reaches_the_page_as_markup() =>
        Assert.Contains("<script>", new OrderPage().Greeting("<script>alert(1)</script>"));

    [Fact]
    public void AP18_a_caller_can_post_itself_into_the_admin_role()
    {
        var account = new Account();

        new ProfileUpdate().Apply(account, new Dictionary<string, string> { ["IsAdmin"] = "true" });

        Assert.True(account.IsAdmin);
    }

    [Fact]
    public void AP19_the_caller_is_shown_the_stack_trace()
    {
        try { throw new InvalidOperationException("could not reach db.example.invalid"); }
        catch (Exception error)
        {
            var page = new ErrorPage().Render(error);

            Assert.Contains("db.example.invalid", page);
            Assert.Contains("   at ", page);
        }
    }

    [Fact]
    public void AP20_the_payload_decides_which_type_is_created() =>
        Assert.IsType<System.Text.StringBuilder>(new MessageReader().Read("System.Text.StringBuilder"));

    [Fact]
    public void AP21_every_environment_gets_the_key_from_the_quick_start_guide()
    {
        var client = new GeocodingClient();

        Assert.Equal(GeocodingClient.ApiKey, client.KeyFor("production"));
        Assert.Equal(client.KeyFor("test"), client.KeyFor("production"));
    }

    private sealed class ListLog : ILog
    {
        public List<string> Lines { get; } = [];
        public void Info(string message) => Lines.Add(message);
    }

    private sealed class RecordingSummarizer : IOutsideSummarizer
    {
        public List<string> Received { get; } = [];
        public string Summarize(string text) { Received.Add(text); return "summary"; }
    }
}

/// <summary>Guards stay after the work is done, so a remediated anti-pattern cannot come back unnoticed.</summary>
public class GuardTests
{
    // Where a credential-shaped literal may live: the old side awaiting deletion, and the worklist.
    // The list only ever gets shorter.
    private static readonly string[] AllowedFolders = ["OldSide"];
    private static readonly string[] AllowedFiles = ["AsFound.cs", "AsFoundMore.cs"];

    [Fact]
    public void Guard_credential_shaped_literals_exist_only_in_the_old_side_and_on_the_worklist()
    {
        var literal = new Regex("(?i)(key|password|secret)[^\\n;]*=\\s*\"[^\"]+\"");
        var source = Path.Combine(Root(), "src");
        var generated = new[] { "bin", "obj" }.Select(d => Path.DirectorySeparatorChar + d + Path.DirectorySeparatorChar).ToArray();

        var offenders = Directory.EnumerateFiles(source, "*.cs", SearchOption.AllDirectories)
            .Where(f => !generated.Any(f.Contains))
            .Where(f => !AllowedFiles.Contains(Path.GetFileName(f)))
            .Where(f => !AllowedFolders.Any(d => f.Contains(Path.DirectorySeparatorChar + d + Path.DirectorySeparatorChar)))
            .Where(f => literal.IsMatch(File.ReadAllText(f)))
            .Select(Path.GetFileName)
            .ToList();

        Assert.Empty(offenders);
    }

    private static string Root()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
            if (Directory.Exists(Path.Combine(dir.FullName, "src")) && Directory.Exists(Path.Combine(dir.FullName, "prompts")))
                return dir.FullName;
        throw new InvalidOperationException("Repository root not found.");
    }
}
