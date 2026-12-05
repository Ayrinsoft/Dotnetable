using Dotnetable.Application.DTOs;
using Dotnetable.Application.Financial;
using Dotnetable.Application.Interfaces;
using Dotnetable.Domain.Entities;
using Dotnetable.Domain.Enums;
using Dotnetable.Infrastructure.Data;
using Dotnetable.Infrastructure.Services;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace Dotnetable.Tests.Services;

public class SettlementBalanceTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly SettlementService _service;
    private readonly List<PostFinancialEntryRequest> _posted = new();

    public SettlementBalanceTests()
    {
        var opts = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        _context = new AppDbContext(opts);
        var ledger = new Mock<IFinancialLedgerService>();
        ledger.Setup(l => l.PostAsync(It.IsAny<PostFinancialEntryRequest>(), It.IsAny<CancellationToken>()))
            .Callback<PostFinancialEntryRequest, CancellationToken>((request, _) => _posted.Add(request))
            .ReturnsAsync(new FinancialLedgerEntry());
        _service = new SettlementService(new TestDbContextFactory(opts), ledger.Object);
        _context.Vendors.Add(new Vendor
        {
            VendorID = 7,
            WebsiteID = 1,
            Name = "Shop 1",
            Slug = "shop-1",
            IsActive = true,
        });
        _context.SaveChanges();
    }

    [Fact]
    public async Task PayBalance_SplitsOldestFirst_AndLeavesTheRest()
    {
        _context.Settlements.Add(Doc(1, 60_000_000, new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)));
        _context.Settlements.Add(Doc(2, 40_000_000, new DateTime(2026, 1, 2, 0, 0, 0, DateTimeKind.Utc)));
        await _context.SaveChangesAsync();

        var result = await _service.PayBalanceAsync(new SettlementPayRequest
        {
            WebsiteId = 1,
            PartyKind = SettlementPartyKind.Vendor,
            PartyId = 7,
            CurrencyCode = "IRR",
            Amount = 80_000_000,
            PaymentRef = "TRX-80",
        });

        result.Success.Should().BeTrue();
        result.PaidAmount.Should().Be(80_000_000);
        result.OutstandingAfter.Should().Be(20_000_000);

        _context.ChangeTracker.Clear();
        var docs = await _context.Settlements.OrderBy(s => s.SettlementID).ToListAsync();
        docs[0].Status.Should().Be((byte)SettlementStatus.Paid);
        docs[0].PaidAmount.Should().Be(60_000_000);
        docs[1].Status.Should().Be((byte)SettlementStatus.PartiallyPaid);
        docs[1].PaidAmount.Should().Be(20_000_000);

        _posted.Should().OnlyContain(p => p.TransactionType == FinancialTransactionTypes.SettlementPaid);
        _posted.Select(p => p.Amount).Should().Equal(60_000_000, 20_000_000);

        var balances = await _service.GetBalancesAsync(1);
        var row = balances.Should().ContainSingle().Subject;
        row.Outstanding.Should().Be(20_000_000);
        row.LastPaidAmount.Should().Be(80_000_000);
        row.PartyLabel.Should().Be("Shop 1");

        var rest = await _service.PayBalanceAsync(new SettlementPayRequest
        {
            WebsiteId = 1,
            PartyKind = SettlementPartyKind.Vendor,
            PartyId = 7,
            CurrencyCode = "IRR",
            Amount = 20_000_000,
        });
        rest.Success.Should().BeTrue();
        rest.OutstandingAfter.Should().Be(0);
        (await _context.Settlements.CountAsync(s => s.Status == (byte)SettlementStatus.Paid)).Should().Be(2);
    }

    [Fact]
    public async Task PayBalance_RejectsMoreThanOutstanding_AndPostsNothing()
    {
        _context.Settlements.Add(Doc(1, 100_000_000, DateTime.UtcNow));
        await _context.SaveChangesAsync();

        var result = await _service.PayBalanceAsync(new SettlementPayRequest
        {
            WebsiteId = 1,
            PartyKind = SettlementPartyKind.Vendor,
            PartyId = 7,
            CurrencyCode = "IRR",
            Amount = 100_000_001,
        });

        result.Success.Should().BeFalse();
        _posted.Should().BeEmpty();
        (await _context.Settlements.SingleAsync()).Status.Should().Be((byte)SettlementStatus.Open);
    }

    [Fact]
    public async Task MarkPaid_WithoutAmount_PaysTheRemainder()
    {
        _context.Settlements.Add(Doc(1, 100_000_000, DateTime.UtcNow));
        await _context.SaveChangesAsync();

        var result = await _service.MarkPaidAsync(1, null, null, null);
        result.Success.Should().BeTrue();
        result.PaidAmount.Should().Be(100_000_000);
        result.OutstandingAfter.Should().Be(0);
        _posted.Should().ContainSingle(p => p.Amount == 100_000_000 && p.TransactionType == FinancialTransactionTypes.SettlementPaid);
    }

    private static Settlement Doc(int id, decimal amount, DateTime created) => new()
    {
        SettlementID = id,
        WebsiteID = 1,
        TargetType = (byte)SettlementTargetType.Website,
        VendorID = 7,
        CurrencyCode = "IRR",
        SourceCurrencyCode = "IRR",
        SourceTotalAmount = amount,
        TotalAmount = amount,
        NetAmount = amount,
        Status = (byte)SettlementStatus.Open,
        CreatedAt = created,
    };

    public void Dispose() => _context.Dispose();
}
