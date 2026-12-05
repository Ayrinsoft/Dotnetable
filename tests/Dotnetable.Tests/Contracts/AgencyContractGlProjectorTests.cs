using Dotnetable.Application.DTOs;
using Dotnetable.Application.Financial;
using Dotnetable.Application.Interfaces;
using Dotnetable.Domain.Entities;
using Dotnetable.Domain.Enums;
using Dotnetable.Infrastructure.Data;
using Dotnetable.Infrastructure.Services;
using Dotnetable.Tests.Services;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace Dotnetable.Tests.Contracts;

public class AgencyContractGlProjectorTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly GlProjector _projector;
    private readonly List<JournalLineDto> _lines = new();

    public AgencyContractGlProjectorTests()
    {
        var opts = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        _context = new AppDbContext(opts);
        var factory = new TestDbContextFactory(opts);
        var coa = new Mock<IChartOfAccountService>();
        coa.Setup(c => c.EnsureSeededAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        var journals = new Mock<IJournalService>();
        journals.Setup(j => j.CreateDraftAsync(
                It.IsAny<int>(), It.IsAny<DateOnly>(), It.IsAny<string?>(), It.IsAny<string>(),
                It.IsAny<bool>(), It.IsAny<IReadOnlyList<JournalLineDto>>(), It.IsAny<int?>(),
                It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((int websiteId, DateOnly date, string? desc, string currency, bool tax,
                IReadOnlyList<JournalLineDto> lines, int? _, string? sourceType, string? sourceKey, CancellationToken _) =>
            {
                _lines.Clear();
                _lines.AddRange(lines);
                var entry = new JournalEntry
                {
                    WebsiteID = websiteId,
                    EntryNumber = "J-TEST",
                    EntryDate = date,
                    Description = desc,
                    CurrencyCode = currency,
                    ReportToTax = tax,
                    SourceType = sourceType,
                    SourceKey = sourceKey,
                    CreatedAt = DateTime.UtcNow,
                };
                _context.JournalEntries.Add(entry);
                _context.SaveChanges();
                return (true, (string?)null, entry);
            });
        journals.Setup(j => j.PostAsync(It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((true, (string?)null));
        _projector = new GlProjector(factory, coa.Object, journals.Object, NullLogger<GlProjector>.Instance);

        void Add(string code, string name, GlAccountType type)
        {
            _context.ChartOfAccounts.Add(new ChartOfAccount
            {
                WebsiteID = 1,
                Code = code,
                Name = name,
                AccountType = (byte)type,
                IsActive = true,
                IsSystem = true,
            });
        }
        Add("1100", "Cash", GlAccountType.Asset);
        Add("4100", "Sales", GlAccountType.Income);
        Add("1300", "Accounts receivable", GlAccountType.Asset);
        Add("2100", "Accounts payable", GlAccountType.Liability);
        Add("4500", "Agency contract income", GlAccountType.Income);
        Add("5700", "Agency contract cost", GlAccountType.Expense);
        _context.SaveChanges();
    }

    [Fact]
    public async Task Recognition_PostsReceivableIncomeAndCost()
    {
        var group = Guid.NewGuid();
        AddRow(group, FinancialTransactionTypes.AgencyContractRevenue, 5_000_000m);
        AddRow(group, FinancialTransactionTypes.AgencyContractCost, 600_000m);
        await _context.SaveChangesAsync();

        await _projector.ProjectEventGroupAsync(1, group);

        var ar = Account("1300");
        var income = Account("4500");
        var cost = Account("5700");
        var ap = Account("2100");
        _lines.Should().Contain(l => l.ChartOfAccountID == ar && l.Debit == 5_000_000m);
        _lines.Should().Contain(l => l.ChartOfAccountID == income && l.Credit == 5_000_000m);
        _lines.Should().Contain(l => l.ChartOfAccountID == cost && l.Debit == 600_000m);
        _lines.Should().Contain(l => l.ChartOfAccountID == ap && l.Credit == 600_000m);
        _lines.Sum(l => l.Debit).Should().Be(_lines.Sum(l => l.Credit));
    }

    [Fact]
    public async Task Recognition_SeparatesFinancingAndTaxFromServiceIncome()
    {
        _context.ChartOfAccounts.Add(new ChartOfAccount { WebsiteID = 1, Code = "4510", Name = "Financing", AccountType = (byte)GlAccountType.Income, IsActive = true, IsSystem = true });
        _context.ChartOfAccounts.Add(new ChartOfAccount { WebsiteID = 1, Code = "2200", Name = "Tax", AccountType = (byte)GlAccountType.Liability, IsActive = true, IsSystem = true });
        await _context.SaveChangesAsync();

        var group = Guid.NewGuid();
        AddRow(group, FinancialTransactionTypes.AgencyContractRevenue, 5_000_000m);
        AddRow(group, FinancialTransactionTypes.AgencyContractFinancing, 150_000m);
        AddRow(group, FinancialTransactionTypes.AgencyContractTax, 450_000m);
        await _context.SaveChangesAsync();

        await _projector.ProjectEventGroupAsync(1, group);

        var ar = Account("1300");
        _lines.Where(l => l.ChartOfAccountID == ar).Sum(l => l.Debit).Should().Be(5_600_000m);
        _lines.Should().Contain(l => l.ChartOfAccountID == Account("4500") && l.Credit == 5_000_000m);
        _lines.Should().Contain(l => l.ChartOfAccountID == Account("4510") && l.Credit == 150_000m);
        _lines.Should().Contain(l => l.ChartOfAccountID == Account("2200") && l.Credit == 450_000m);
        _lines.Sum(l => l.Debit).Should().Be(_lines.Sum(l => l.Credit));
    }

    [Fact]
    public async Task Receipt_PostsCashAgainstReceivable()
    {
        var group = Guid.NewGuid();
        AddRow(group, FinancialTransactionTypes.AgencyContractReceipt, 1_000_000m);
        await _context.SaveChangesAsync();

        await _projector.ProjectEventGroupAsync(1, group);

        var cash = Account("1100");
        var ar = Account("1300");
        _lines.Should().Contain(l => l.ChartOfAccountID == cash && l.Debit == 1_000_000m);
        _lines.Should().Contain(l => l.ChartOfAccountID == ar && l.Credit == 1_000_000m);
    }

    private int Account(string code) =>
        _context.ChartOfAccounts.Single(a => a.WebsiteID == 1 && a.Code == code).ChartOfAccountID;

    private void AddRow(Guid group, string type, decimal amount)
    {
        _context.FinancialLedgerEntries.Add(new FinancialLedgerEntry
        {
            WebsiteID = 1,
            TransactionType = type,
            Flow = FinancialFlow.Component,
            Amount = amount,
            AmountUsd = 0,
            CurrencyCode = "IRR",
            OccurredDate = new DateOnly(2026, 4, 1),
            OccurredTime = new TimeOnly(9, 0),
            OccurredAtUtc = DateTime.UtcNow,
            Title = type,
            ReportToTax = true,
            EventGroupId = group,
            IsCurrent = true,
            Version = 1,
            CreatedAt = DateTime.UtcNow,
        });
    }

    public void Dispose() => _context.Dispose();
}
