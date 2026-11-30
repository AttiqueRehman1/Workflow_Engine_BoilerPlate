using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Wfe.Api.IntegrationTests.Infrastructure;
using Wfe.Application.Abstractions;
using Wfe.Contracts.Common;
using Wfe.Contracts.V1.Management.Auth;
using Wfe.Contracts.V1.Management.Users;

namespace Wfe.Api.IntegrationTests.Auth;

/// <summary>
/// Feature 3 "Done when": the admin signs in inside the iframe (header tokens, no cookies);
/// lockout works. Also refresh-token rotation, sessions and their tenant isolation.
/// </summary>
public sealed class LoginAndSessionsTests(PostgresDatabaseFixture database) : IAsyncLifetime
{
    private readonly ApiFactory _factory = new(database);

    public ValueTask InitializeAsync() => ValueTask.CompletedTask;

    public async ValueTask DisposeAsync() => await _factory.DisposeAsync();

    [Fact]
    public async Task SignIn_ReturnsHeaderTokensAndNoCookie_SoItWorksInsideAnIframe()
    {
        var ct = TestContext.Current.CancellationToken;
        var client = _factory.CreateClient();
        var (request, _) = await AuthCalls.RegisterVerifiedAsync(_factory, client, ct);

        var response = await Registrations.SignInAsync(client, request.CompanyCode, request.AdminEmail, Registrations.Password, ct);
        var tokens = (await response.Content.ReadFromJsonAsync<SignInResponse>(TestJson.Options, ct))!;
        var company = await AuthCalls.GetCompanyAsync(client, tokens.AccessToken, ct);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        response.Headers.Contains("Set-Cookie").ShouldBeFalse("third-party cookies are blocked in cross-site iframes");
        tokens.TokenType.ShouldBe("Bearer");
        tokens.RefreshToken.ShouldNotBeNullOrWhiteSpace();
        tokens.RefreshTokenExpiresAt.ShouldBeGreaterThan(tokens.ExpiresAt);
        tokens.User.Email.ShouldBe(request.AdminEmail);
        tokens.User.Role.ShouldBe(PortalRole.CompanyAdmin);
        tokens.User.CompanyCode.ShouldBe(request.CompanyCode);
        company.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Fact]
    public async Task SignIn_RememberMeOff_StartsAShorterSession()
    {
        var ct = TestContext.Current.CancellationToken;
        var client = _factory.CreateClient();
        var (request, _) = await AuthCalls.RegisterVerifiedAsync(_factory, client, ct);

        var kept = await AuthCalls.SignInOkAsync(client, request, ct);
        var response = await client.PostAsJsonAsync(
            new Uri("/api/v1/manage/auth/sign-in", UriKind.Relative),
            new SignInRequest { CompanyCode = request.CompanyCode, Email = request.AdminEmail, Password = Registrations.Password, RememberMe = false },
            TestJson.Options,
            ct);
        var browserOnly = (await response.Content.ReadFromJsonAsync<SignInResponse>(TestJson.Options, ct))!;

        (kept.RefreshTokenExpiresAt - DateTimeOffset.UtcNow).ShouldBeGreaterThan(TimeSpan.FromDays(29));
        (browserOnly.RefreshTokenExpiresAt - DateTimeOffset.UtcNow).ShouldBeLessThan(TimeSpan.FromHours(13));
    }

    [Fact]
    public async Task SignIn_FiveWrongPasswords_LocksTheAccountEvenForTheRightPassword()
    {
        var ct = TestContext.Current.CancellationToken;
        var client = _factory.CreateClient();
        var (request, _) = await AuthCalls.RegisterVerifiedAsync(_factory, client, ct);

        for (var i = 0; i < 5; i++)
        {
            var wrong = await Registrations.SignInAsync(client, request.CompanyCode, request.AdminEmail, "Wr0ng!Password", ct);
            (await ProblemJson.ReadCodeAsync(wrong, ct)).ShouldBe(ProblemCodes.InvalidCredentials);
        }

        var right = await Registrations.SignInAsync(client, request.CompanyCode, request.AdminEmail, Registrations.Password, ct);

        // ADR-017: a locked account gets the same answer as a wrong password, so nobody learns the email exists.
        right.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        (await ProblemJson.ReadCodeAsync(right, ct)).ShouldBe(ProblemCodes.InvalidCredentials);
    }

    [Fact]
    public async Task SignIn_RightPasswordBeforeTheLimit_ClearsTheFailedCount()
    {
        var ct = TestContext.Current.CancellationToken;
        var client = _factory.CreateClient();
        var (request, _) = await AuthCalls.RegisterVerifiedAsync(_factory, client, ct);

        for (var round = 0; round < 2; round++)
        {
            for (var i = 0; i < 4; i++)
            {
                await Registrations.SignInAsync(client, request.CompanyCode, request.AdminEmail, "Wr0ng!Password", ct);
            }

            await AuthCalls.SignInOkAsync(client, request, ct);
        }
    }

    [Fact]
    public async Task Refresh_ValidToken_RotatesBothTokens()
    {
        var ct = TestContext.Current.CancellationToken;
        var client = _factory.CreateClient();
        var (request, _) = await AuthCalls.RegisterVerifiedAsync(_factory, client, ct);
        var first = await AuthCalls.SignInOkAsync(client, request, ct);

        var response = await AuthCalls.RefreshAsync(client, request.CompanyCode, first.RefreshToken, ct);
        var second = (await response.Content.ReadFromJsonAsync<SignInResponse>(TestJson.Options, ct))!;

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        second.SessionId.ShouldBe(first.SessionId);
        second.RefreshToken.ShouldNotBe(first.RefreshToken);
        (await AuthCalls.GetCompanyAsync(client, second.AccessToken, ct)).StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Refresh_OldTokenRightAfterRotation_IsRejectedButKeepsTheSession()
    {
        var ct = TestContext.Current.CancellationToken;
        var client = _factory.CreateClient();
        var (request, _) = await AuthCalls.RegisterVerifiedAsync(_factory, client, ct);
        var first = await AuthCalls.SignInOkAsync(client, request, ct);
        var second = await (await AuthCalls.RefreshAsync(client, request.CompanyCode, first.RefreshToken, ct))
            .Content.ReadFromJsonAsync<SignInResponse>(TestJson.Options, ct);

        // Another tab of the same browser that lost the race.
        var stale = await AuthCalls.RefreshAsync(client, request.CompanyCode, first.RefreshToken, ct);
        var current = await AuthCalls.RefreshAsync(client, request.CompanyCode, second!.RefreshToken, ct);

        stale.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        (await ProblemJson.ReadCodeAsync(stale, ct)).ShouldBe(ProblemCodes.InvalidRefreshToken);
        current.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Refresh_OldTokenReplayedLater_EndsTheWholeSession()
    {
        var ct = TestContext.Current.CancellationToken;
        var clock = new TestClock();
        await using var factory = new ApiFactory(database, services: s => s.Replace(ServiceDescriptor.Singleton<IClock>(clock)));
        var client = factory.CreateClient();
        var (request, _) = await AuthCalls.RegisterVerifiedAsync(factory, client, ct);
        var first = await AuthCalls.SignInOkAsync(client, request, ct);
        var second = (await (await AuthCalls.RefreshAsync(client, request.CompanyCode, first.RefreshToken, ct))
            .Content.ReadFromJsonAsync<SignInResponse>(TestJson.Options, ct))!;
        clock.Advance(TimeSpan.FromMinutes(1));

        var replay = await AuthCalls.RefreshAsync(client, request.CompanyCode, first.RefreshToken, ct);
        var afterReplay = await AuthCalls.RefreshAsync(client, request.CompanyCode, second.RefreshToken, ct);
        var access = await AuthCalls.GetCompanyAsync(client, second.AccessToken, ct);

        replay.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        afterReplay.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        access.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        (await ProblemJson.ReadCodeAsync(access, ct)).ShouldBe(ProblemCodes.SessionEnded);
    }

    [Fact]
    public async Task Refresh_AfterTheIdleLifetime_IsRejected()
    {
        var ct = TestContext.Current.CancellationToken;
        var clock = new TestClock();
        await using var factory = new ApiFactory(database, services: s => s.Replace(ServiceDescriptor.Singleton<IClock>(clock)));
        var client = factory.CreateClient();
        var (request, _) = await AuthCalls.RegisterVerifiedAsync(factory, client, ct);
        var tokens = await AuthCalls.SignInOkAsync(client, request, ct);
        clock.Advance(TimeSpan.FromDays(31));

        var response = await AuthCalls.RefreshAsync(client, request.CompanyCode, tokens.RefreshToken, ct);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        (await ProblemJson.ReadCodeAsync(response, ct)).ShouldBe(ProblemCodes.InvalidRefreshToken);
    }

    [Fact]
    public async Task Refresh_TokenWithAnotherCompanyCode_IsRejected()
    {
        var ct = TestContext.Current.CancellationToken;
        var client = _factory.CreateClient();
        var (companyA, _) = await AuthCalls.RegisterVerifiedAsync(_factory, client, ct);
        var (companyB, _) = await AuthCalls.RegisterVerifiedAsync(_factory, client, ct);
        var tokensA = await AuthCalls.SignInOkAsync(client, companyA, ct);

        var response = await AuthCalls.RefreshAsync(client, companyB.CompanyCode, tokensA.RefreshToken, ct);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        (await ProblemJson.ReadCodeAsync(response, ct)).ShouldBe(ProblemCodes.InvalidRefreshToken);
    }

    [Fact]
    public async Task SignOut_EndsTheSessionAndBothTokensStopWorking()
    {
        var ct = TestContext.Current.CancellationToken;
        var client = _factory.CreateClient();
        var (request, _) = await AuthCalls.RegisterVerifiedAsync(_factory, client, ct);
        var tokens = await AuthCalls.SignInOkAsync(client, request, ct);

        var signOut = await AuthCalls.SendAsync(client, HttpMethod.Post, "/api/v1/manage/auth/sign-out", tokens.AccessToken, ct);
        var access = await AuthCalls.GetCompanyAsync(client, tokens.AccessToken, ct);
        var refresh = await AuthCalls.RefreshAsync(client, request.CompanyCode, tokens.RefreshToken, ct);

        signOut.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        access.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        (await ProblemJson.ReadCodeAsync(access, ct)).ShouldBe(ProblemCodes.SessionEnded);
        refresh.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task ListSessions_ShowsOnlyMyCompanysActiveSessions_AndMarksTheCurrentOne()
    {
        var ct = TestContext.Current.CancellationToken;
        var client = _factory.CreateClient();
        var (companyA, _) = await AuthCalls.RegisterVerifiedAsync(_factory, client, ct);
        var (companyB, _) = await AuthCalls.RegisterVerifiedAsync(_factory, client, ct);
        var laptop = await AuthCalls.SignInOkAsync(client, companyA, ct);
        var phone = await AuthCalls.SignInOkAsync(client, companyA, ct);
        var otherCompany = await AuthCalls.SignInOkAsync(client, companyB, ct);

        var sessions = await AuthCalls.ListSessionsAsync(client, laptop.AccessToken, ct);

        sessions.Total.ShouldBe(2);
        sessions.Items.Select(s => s.Id).ShouldBe([laptop.SessionId, phone.SessionId], ignoreOrder: true);
        sessions.Items.ShouldNotContain(s => s.Id == otherCompany.SessionId);
        sessions.Items.Single(s => s.IsCurrent).Id.ShouldBe(laptop.SessionId);
    }

    [Fact]
    public async Task EndSession_OtherDevice_StopsItsTokensAtOnce()
    {
        var ct = TestContext.Current.CancellationToken;
        var client = _factory.CreateClient();
        var (request, _) = await AuthCalls.RegisterVerifiedAsync(_factory, client, ct);
        var laptop = await AuthCalls.SignInOkAsync(client, request, ct);
        var forgotten = await AuthCalls.SignInOkAsync(client, request, ct);

        var end = await AuthCalls.EndSessionAsync(client, forgotten.SessionId, laptop.AccessToken, ct);
        var forgottenAccess = await AuthCalls.GetCompanyAsync(client, forgotten.AccessToken, ct);
        var forgottenRefresh = await AuthCalls.RefreshAsync(client, request.CompanyCode, forgotten.RefreshToken, ct);
        var laptopAccess = await AuthCalls.GetCompanyAsync(client, laptop.AccessToken, ct);

        end.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        forgottenAccess.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        (await ProblemJson.ReadCodeAsync(forgottenAccess, ct)).ShouldBe(ProblemCodes.SessionEnded);
        forgottenRefresh.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        laptopAccess.StatusCode.ShouldBe(HttpStatusCode.OK);
        (await AuthCalls.ListSessionsAsync(client, laptop.AccessToken, ct)).Total.ShouldBe(1);
    }

    [Fact]
    public async Task EndSession_OfAnotherCompany_Returns404AndChangesNothing()
    {
        var ct = TestContext.Current.CancellationToken;
        var client = _factory.CreateClient();
        var (companyA, _) = await AuthCalls.RegisterVerifiedAsync(_factory, client, ct);
        var (companyB, _) = await AuthCalls.RegisterVerifiedAsync(_factory, client, ct);
        var tokensA = await AuthCalls.SignInOkAsync(client, companyA, ct);
        var tokensB = await AuthCalls.SignInOkAsync(client, companyB, ct);

        var end = await AuthCalls.EndSessionAsync(client, tokensB.SessionId, tokensA.AccessToken, ct);

        end.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        (await ProblemJson.ReadCodeAsync(end, ct)).ShouldBe(ProblemCodes.SessionNotFound);
        (await AuthCalls.GetCompanyAsync(client, tokensB.AccessToken, ct)).StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Sessions_WithoutToken_Returns401()
    {
        var ct = TestContext.Current.CancellationToken;

        var response = await _factory.CreateClient().GetAsync(new Uri("/api/v1/manage/auth/sessions", UriKind.Relative), ct);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }
}
