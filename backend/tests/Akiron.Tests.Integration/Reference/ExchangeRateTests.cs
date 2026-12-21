using System.Globalization;
using System.Net.Http.Json;
using Akiron.BuildingBlocks.Domain;
using Akiron.Contracts.Reference;
using Akiron.Modules.Reference.Features;
using Akiron.Modules.Reference.Tcmb;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace Akiron.Tests.Integration.Reference;

public sealed class ExchangeRateTests(ApiFixture api)
{
    [Fact]
    public async Task Sync_StoresWeekdayBulletins_AndIsIdempotent()
    {
        var sync = api.Services.GetRequiredService<ExchangeRateSync>();
        await sync.SyncAsync(TestContext.Current.CancellationToken);

        Assert.Equal(0, await sync.SyncAsync(TestContext.Current.CancellationToken));

        using var client = api.CreateClient();
        using var _ = await client.RegisterAsync();
        var bulletin = await client.GetFromJsonAsync<ExchangeRateBulletinResponse>("/api/v1/reference/exchange-rates", TestContext.Current.CancellationToken);

        Assert.NotNull(bulletin);
        Assert.DoesNotContain(bulletin.BulletinDate.DayOfWeek, new[] { DayOfWeek.Saturday, DayOfWeek.Sunday });
        Assert.Equal(FakeTcmbHandler.UsdForexBuying, bulletin.Rates.Single(rate => rate.Currency == "USD").ForexBuying);
    }

    [Fact]
    public async Task FindAsync_OnASunday_UsesTheFridayBulletin()
    {
        await api.Services.GetRequiredService<ExchangeRateSync>().SyncAsync(TestContext.Current.CancellationToken);
        var lastSunday = LastSunday();

        await using var scope = api.CreateScope();
        var quote = await scope.ServiceProvider.GetRequiredService<IExchangeRates>()
            .FindAsync(Currency.Usd, lastSunday, TestContext.Current.CancellationToken);

        Assert.NotNull(quote);
        Assert.Equal(lastSunday.AddDays(-2), quote.BulletinDate);
    }

    /// <summary>One run per weekday, weeks apart so no run finds a bulletin an earlier one stored.</summary>
    [Theory]
    [InlineData("2025-01-06")] // Monday
    [InlineData("2025-02-04")] // Tuesday
    [InlineData("2025-03-05")] // Wednesday
    [InlineData("2025-04-03")] // Thursday
    [InlineData("2025-05-02")] // Friday
    [InlineData("2025-06-07")] // Saturday
    [InlineData("2025-07-06")] // Sunday
    public async Task Sync_OnAnyWeekday_CoversEveryDateInTheLastWeek(string todayText)
    {
        var today = DateOnly.ParseExact(todayText, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        var evening = new FixedTimeProvider(new DateTimeOffset(today, new TimeOnly(18, 0), TimeSpan.FromHours(3)));
        var sync = new ExchangeRateSync(api.Services.GetRequiredService<IServiceScopeFactory>(), evening, NullLogger<ExchangeRateSync>.Instance);

        await sync.SyncAsync(TestContext.Current.CancellationToken);

        await using var scope = api.CreateScope();
        var rates = scope.ServiceProvider.GetRequiredService<IExchangeRates>();
        for (var daysBack = 0; daysBack <= 7; daysBack++)
        {
            var date = today.AddDays(-daysBack);
            var quote = await rates.FindAsync(Currency.Usd, date, TestContext.Current.CancellationToken);

            Assert.NotNull(quote);
            Assert.Equal(LastWeekdayOnOrBefore(date), quote.BulletinDate);
        }
    }

    [Fact]
    public async Task FindAsync_ForLira_IsOneWithoutAnyBulletin()
    {
        await using var scope = api.CreateScope();
        var quote = await scope.ServiceProvider.GetRequiredService<IExchangeRates>()
            .FindAsync(Currency.Try, new DateOnly(2001, 1, 1), TestContext.Current.CancellationToken);

        Assert.Equal(1m, quote!.ForexBuying);
    }

    private static DateOnly LastWeekdayOnOrBefore(DateOnly date) => date.DayOfWeek switch
    {
        DayOfWeek.Saturday => date.AddDays(-1),
        DayOfWeek.Sunday => date.AddDays(-2),
        _ => date,
    };

    private static DateOnly LastSunday()
    {
        var today = DateOnly.FromDateTime(DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromHours(3)).DateTime);
        var daysBack = today.DayOfWeek == DayOfWeek.Sunday ? 7 : (int)today.DayOfWeek;
        return today.AddDays(-daysBack);
    }

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now.ToUniversalTime();
    }
}
