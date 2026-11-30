using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Wfe.Api.IntegrationTests.Infrastructure;
using Wfe.Application.Abstractions;
using Wfe.Application.Common;
using Wfe.Contracts.Common;
using Wfe.Contracts.V1.Management.Registration;
using Wfe.Domain.Outbox;
using Wfe.Domain.Tenants;
using Wfe.Infrastructure.Email;
using Wfe.Infrastructure.Outbox;
using Wfe.Infrastructure.Persistence;

namespace Wfe.Api.IntegrationTests.Registration;

/// <summary>ADR-017 protections, resend rules, verification isolation and outbox delivery.</summary>
public sealed class RegistrationProtectionTests(PostgresDatabaseFixture database)
{
    [Fact]
    public async Task AnonymousEndpoint_OverTheLimit_Returns429WithRetryAfter()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var factory = new ApiFactory(database, settings: new Dictionary<string, string>
        {
            ["RateLimits:Anonymous:PermitLimit"] = "2",
            ["RateLimits:Anonymous:WindowSeconds"] = "3600",
        });
        var client = factory.CreateClient();
        var uri = new Uri($"/api/v1/manage/registration/company-codes/{Registrations.UniqueCode()}", UriKind.Relative);

        await client.GetAsync(uri, ct);
        await client.GetAsync(uri, ct);
        var third = await client.GetAsync(uri, ct);

        third.StatusCode.ShouldBe(HttpStatusCode.TooManyRequests);
        third.Headers.RetryAfter.ShouldNotBeNull();
        (await ProblemJson.ReadCodeAsync(third, ct)).ShouldBe(ProblemCodes.RateLimitExceeded);
    }

    [Fact]
    public async Task Register_BotCheckFails_Returns403AndCreatesNothing()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var factory = new ApiFactory(database, services: s => s.Replace(ServiceDescriptor.Singleton<IBotCheck, RejectingBotCheck>()));
        var request = Registrations.NewRequest();

        var response = await Registrations.RegisterAsync(factory.CreateClient(), request, ct);

        response.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
        (await ProblemJson.ReadCodeAsync(response, ct)).ShouldBe(ProblemCodes.BotCheckFailed);
        await using var scope = factory.Services.CreateAsyncScope();
        (await scope.ServiceProvider.GetRequiredService<ITenantRepository>().CodeExistsAsync(request.CompanyCode, ct)).ShouldBeFalse();
    }

    [Fact]
    public void Startup_InProductionWithoutBotCheckProvider_Fails()
    {
        using var factory = new ApiFactory(database, environment: "Production");

        Should.Throw<Exception>(() => factory.CreateClient()).ToString().ShouldContain("bot-check provider is required");
    }

    [Fact]
    public async Task Resend_WithinCooldown_SendsNothing_AfterCooldown_RevokesOldCode()
    {
        var ct = TestContext.Current.CancellationToken;
        var clock = new TestClock();
        await using var factory = new ApiFactory(database, services: s => s.Replace(ServiceDescriptor.Singleton<IClock>(clock)));
        var client = factory.CreateClient();
        var request = Registrations.NewRequest();
        var registered = await Registrations.RegisterOkAsync(client, request, ct);
        var first = await Registrations.ReadVerificationEmailAsync(factory, registered.CompanyId, ct);
        var resend = new ResendVerificationRequest { CompanyCode = request.CompanyCode, Email = request.AdminEmail };
        var resendUri = new Uri("/api/v1/manage/registration/verification/resend", UriKind.Relative);

        var early = await client.PostAsJsonAsync(resendUri, resend, TestJson.Options, ct);
        (await Registrations.ReadVerificationEmailAsync(factory, registered.CompanyId, ct)).OutboxId.ShouldBe(first.OutboxId);

        clock.Advance(TimeSpan.FromSeconds(61));
        var late = await client.PostAsJsonAsync(resendUri, resend, TestJson.Options, ct);
        var second = await Registrations.ReadVerificationEmailAsync(factory, registered.CompanyId, ct);
        var oldCode = await Registrations.VerifyAsync(client, new VerifyEmailRequest { CompanyCode = request.CompanyCode, Code = first.Message.Code }, ct);
        var newCode = await Registrations.VerifyAsync(client, new VerifyEmailRequest { CompanyCode = request.CompanyCode, Code = second.Message.Code }, ct);

        early.StatusCode.ShouldBe(HttpStatusCode.Accepted);
        late.StatusCode.ShouldBe(HttpStatusCode.Accepted);
        second.OutboxId.ShouldNotBe(first.OutboxId);
        if (first.Message.Code != second.Message.Code)
        {
            oldCode.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        }

        newCode.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Resend_UnknownEmail_Returns202WithoutRevealingIt()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var factory = new ApiFactory(database);
        var client = factory.CreateClient();
        var request = Registrations.NewRequest();
        await Registrations.RegisterOkAsync(client, request, ct);

        var response = await client.PostAsJsonAsync(
            new Uri("/api/v1/manage/registration/verification/resend", UriKind.Relative),
            new ResendVerificationRequest { CompanyCode = request.CompanyCode, Email = Registrations.UniqueEmail() },
            TestJson.Options,
            ct);

        response.StatusCode.ShouldBe(HttpStatusCode.Accepted);
    }

    [Fact]
    public async Task Verification_AsTenantA_SeesNoTenantBVerifications()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var factory = new ApiFactory(database);
        var client = factory.CreateClient();
        var a = await Registrations.RegisterOkAsync(client, Registrations.NewRequest(), ct);
        var b = await Registrations.RegisterOkAsync(client, Registrations.NewRequest(), ct);

        await using var scope = factory.Services.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<TenantContext>().Set(a.CompanyId);
        var dbContext = scope.ServiceProvider.GetRequiredService<WfeDbContext>();
        var verifications = await dbContext.Set<EmailVerification>().ToListAsync(ct);
        var outbox = await dbContext.Set<OutboxEvent>().ToListAsync(ct);
        var users = await dbContext.Users.ToListAsync(ct);

        verifications.ShouldHaveSingleItem().TenantId.ShouldBe(a.CompanyId);
        outbox.ShouldAllBe(e => e.TenantId == a.CompanyId);
        users.ShouldHaveSingleItem().TenantId.ShouldBe(a.CompanyId);
        b.CompanyId.ShouldNotBe(a.CompanyId);
    }

    [Fact]
    public async Task OutboxDispatcher_DeliversVerificationEmailAndScrubsSecrets()
    {
        var ct = TestContext.Current.CancellationToken;
        var sender = new CapturingEmailSender();
        // Own database: delivery spans all tenants and must not send other tests' pending emails.
        var isolated = await database.CreateIsolatedDatabaseAsync();
        await using var factory = new ApiFactory(
            database,
            services: s => s.Replace(ServiceDescriptor.Singleton<IEmailSender>(sender)),
            connectionString: isolated);
        var client = factory.CreateClient();
        var request = Registrations.NewRequest() with { EmailLanguage = "ar" };
        var registered = await Registrations.RegisterOkAsync(client, request, ct);
        var pending = await Registrations.ReadVerificationEmailAsync(factory, registered.CompanyId, ct);

        await factory.Services.GetRequiredService<OutboxDispatcher>().DispatchDueAsync(ct);

        var email = sender.Sent.Where(m => m.To == request.AdminEmail).ShouldHaveSingleItem();
        email.Language.ShouldBe("ar");
        email.HtmlBody.ShouldContain("dir=\"rtl\"");
        email.TextBody.ShouldContain(pending.Message.Code);
        email.TextBody.ShouldContain(pending.Message.Link.AbsoluteUri);

        await using var scope = factory.Services.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<TenantContext>().Set(registered.CompanyId);
        var row = await scope.ServiceProvider.GetRequiredService<WfeDbContext>().Set<OutboxEvent>().SingleAsync(e => e.Id == pending.OutboxId, ct);
        row.Status.ShouldBe(OutboxStatus.Sent);
        row.Payload.ShouldBe(OutboxEvent.ScrubbedPayload);
    }
}
