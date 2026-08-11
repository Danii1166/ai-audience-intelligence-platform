using AudienceIntel.Application.Abstractions;
using AudienceIntel.Domain.Entities;
using AudienceIntel.Infrastructure.Chat;
using AudienceIntel.Infrastructure.Llm;

namespace AudienceIntel.UnitTests.Chat;

public class RetrievalAudienceChatServiceTests
{
    [Fact]
    public async Task AskAsync_RefusesOutOfScopeQuestions()
    {
        var sut = new RetrievalAudienceChatService(new NullLlmClient());
        var audience = CreateAudience();

        var turn = await sut.AskAsync(audience, persona: null, "What is the weather in Austin?");

        Assert.True(turn.Refused);
        Assert.Contains("only answer questions about this audience", turn.Content, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task AskAsync_AnswersFromLeadContext()
    {
        var sut = new RetrievalAudienceChatService(new NullLlmClient());
        var audience = CreateAudience();

        var turn = await sut.AskAsync(audience, persona: null, "Who are the top scored leads?");

        Assert.False(turn.Refused);
        Assert.Contains("Ava Chen", turn.Content, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("Northbeam", turn.Content, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task AskAsync_UsesPersonaTraitsWhenAsked()
    {
        var sut = new RetrievalAudienceChatService(new EchoLlmClient());
        var audience = CreateAudience();
        var persona = new PersonaProfile
        {
            AudienceId = audience.Id,
            Name = "Enterprise RevOps Buyer",
            Headline = "VP RevOps buying for Enterprise RevOps",
            Traits = ["Operates in Enterprise RevOps", "Concentrated in SaaS"],
            PainPoints = ["Fragmented lead scoring"],
            Goals = ["Prioritize high-fit accounts"],
            MessagingAngles = ["Weighted scoring narrative"],
            Industries = ["SaaS"],
            TypicalTitle = "VP Revenue Operations"
        };

        var turn = await sut.AskAsync(audience, persona, "What are the persona traits?");

        Assert.False(turn.Refused);
        Assert.Contains("Enterprise RevOps", turn.Content, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("SaaS", turn.Content, StringComparison.OrdinalIgnoreCase);
    }

    private static Audience CreateAudience()
    {
        var id = Guid.NewGuid();
        return new Audience
        {
            Id = id,
            Name = "Enterprise RevOps ICP",
            Segment = "Enterprise RevOps",
            Leads =
            [
                new Lead
                {
                    AudienceId = id,
                    FullName = "Ava Chen",
                    Title = "VP Revenue Operations",
                    Company = "Northbeam Analytics",
                    Industry = "SaaS",
                    CompanySize = 1200,
                    FitSignal = 92,
                    IntentSignal = 88,
                    EngagementSignal = 81,
                    Score = new LeadScore
                    {
                        LeadId = Guid.NewGuid(),
                        Fit = 92,
                        Intent = 88,
                        Engagement = 81,
                        Composite = 88.1,
                        Tier = "Hot"
                    }
                },
                new Lead
                {
                    AudienceId = id,
                    FullName = "Jonah Blake",
                    Title = "Revenue Operations Manager",
                    Company = "LatticeWorks",
                    Industry = "SaaS",
                    CompanySize = 420,
                    FitSignal = 71,
                    IntentSignal = 63,
                    EngagementSignal = 58,
                    Score = new LeadScore
                    {
                        LeadId = Guid.NewGuid(),
                        Fit = 71,
                        Intent = 63,
                        Engagement = 58,
                        Composite = 65.0,
                        Tier = "Warm"
                    }
                }
            ]
        };
    }
}
