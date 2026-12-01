using System.Net;
using Dotnetable.Application.DTOs;
using Dotnetable.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace Dotnetable.Web.Controllers;

/// <summary>
/// Customer (client) authentication for the public website — drives the popup: register with email
/// or mobile, activate with a one-time code, sign in, and reset a forgotten password.
/// </summary>
public class AccountController : Controller
{
    private readonly ApiClient _api;

    public AccountController(ApiClient api) => _api = api;

    private async Task IssueSessionAsync(LoginResult token, CancellationToken ct)
    {
        Response.Cookies.Append(ClientAuth.TokenCookie, token.AccessToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = Request.IsHttps,
            SameSite = SameSiteMode.Lax,
            Expires = token.ExpiresAtUtc,
        });

        // Fold any guest-cart items added before sign-in into the customer's own cart.
        await _api.MergeCartAsync(token.AccessToken, ct);
    }

    public sealed class LoginInput
    {
        public string Identifier { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    [HttpPost]
    public async Task<IActionResult> Login([FromBody] LoginInput input, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(input.Identifier) || string.IsNullOrWhiteSpace(input.Password))
            return BadRequest(new { message = "Email/mobile and password are required." });

        var result = await _api.LoginAsync(input.Identifier.Trim(), input.Password, ct);

        if (result.Ok && result.Token is not null)
        {
            await IssueSessionAsync(result.Token, ct);
            return Ok(new { success = true });
        }

        // Correct credentials but the account still needs OTP activation.
        if (result.Status == HttpStatusCode.Forbidden &&
            result.Fields.TryGetValue("status", out var status) && status == "NotActivated")
        {
            return StatusCode(StatusCodes.Status403Forbidden, new
            {
                status = "NotActivated",
                identifier = input.Identifier.Trim(),
                message = result.Message ?? "Please verify your account.",
            });
        }

        return Unauthorized(new { message = result.Message ?? "Invalid credentials." });
    }

    public sealed class RegisterInput
    {
        public string GivenName { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? CountryCode { get; set; }
        public string? Cellphone { get; set; }
        public string Password { get; set; } = string.Empty;
    }

    [HttpPost]
    public async Task<IActionResult> Register([FromBody] RegisterInput input, CancellationToken ct = default)
    {
        var hasEmail = !string.IsNullOrWhiteSpace(input.Email);
        var hasPhone = !string.IsNullOrWhiteSpace(input.Cellphone);
        if ((!hasEmail && !hasPhone) || string.IsNullOrWhiteSpace(input.Password))
            return BadRequest(new { message = "Provide an email or a mobile number, and a password." });

        var result = await _api.RegisterAsync(new
        {
            givenName = input.GivenName?.Trim(),
            surname = input.Surname?.Trim(),
            email = input.Email?.Trim(),
            countryCode = input.CountryCode?.Trim(),
            cellphone = input.Cellphone?.Trim(),
            password = input.Password,
        }, ct);

        if (result.Ok)
        {
            return Ok(new
            {
                success = true,
                channel = result.Fields.GetValueOrDefault("channel"),
                identifier = result.Fields.GetValueOrDefault("identifier"),
                message = result.Message ?? "We sent you a verification code.",
            });
        }

        return StatusCode((int)result.Status, new { message = result.Message ?? "Registration failed." });
    }

    public sealed class VerifyInput
    {
        public string Identifier { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
    }

    [HttpPost]
    public async Task<IActionResult> VerifyOtp([FromBody] VerifyInput input, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(input.Identifier) || string.IsNullOrWhiteSpace(input.Code))
            return BadRequest(new { message = "Enter the code we sent you." });

        var result = await _api.VerifyOtpAsync(input.Identifier.Trim(), input.Code.Trim(), ct);

        if (result.Ok && result.Token is not null)
        {
            await IssueSessionAsync(result.Token, ct);
            return Ok(new { success = true });
        }

        if (result.Ok) // already active, no token
            return Ok(new { success = true, message = result.Message });

        return BadRequest(new { message = result.Message ?? "The code is invalid or has expired." });
    }

    public sealed class IdentifierInput
    {
        public string Identifier { get; set; } = string.Empty;
    }

    [HttpPost]
    public async Task<IActionResult> ResendOtp([FromBody] IdentifierInput input, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(input.Identifier))
            return BadRequest(new { message = "Missing account." });

        var result = await _api.ResendOtpAsync(input.Identifier.Trim(), ct);
        return result.Ok
            ? Ok(new { success = true, message = result.Message ?? "A new code has been sent." })
            : StatusCode((int)result.Status, new { message = result.Message ?? "Could not send a new code." });
    }

    [HttpPost]
    public async Task<IActionResult> ForgotPassword([FromBody] IdentifierInput input, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(input.Identifier))
            return BadRequest(new { message = "Enter your email or mobile." });

        var result = await _api.ForgotPasswordAsync(input.Identifier.Trim(), ct);
        return result.Ok
            ? Ok(new { success = true, message = result.Message ?? "If the account exists, a reset code has been sent." })
            : StatusCode((int)result.Status, new { message = result.Message ?? "Could not send a reset code." });
    }

    public sealed class ResetInput
    {
        public string Identifier { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string NewPassword { get; set; } = string.Empty;
    }

    [HttpPost]
    public async Task<IActionResult> ResetPassword([FromBody] ResetInput input, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(input.Identifier) ||
            string.IsNullOrWhiteSpace(input.Code) ||
            string.IsNullOrWhiteSpace(input.NewPassword))
            return BadRequest(new { message = "Fill in the code and your new password." });

        var result = await _api.ResetPasswordAsync(input.Identifier.Trim(), input.Code.Trim(), input.NewPassword, ct);
        return result.Ok
            ? Ok(new { success = true, message = result.Message ?? "Your password has been reset. You can sign in now." })
            : StatusCode((int)result.Status, new { message = result.Message ?? "The code is invalid or has expired." });
    }

    [HttpPost]
    public IActionResult Logout()
    {
        Response.Cookies.Delete(ClientAuth.TokenCookie);
        return Ok(new { success = true });
    }

    // ── Addresses ────────────────────────────────────────────────────

    [HttpGet]
    public async Task<IActionResult> Addresses(CancellationToken ct = default)
    {
        if (!Request.Cookies.ContainsKey(ClientAuth.TokenCookie))
            return RedirectToAction(nameof(HomeController.Index), "Home");

        var lang = Request.Cookies["lang"];
        var addresses = await _api.GetAddressesAsync(ct, lang);
        ViewBag.Countries = await _api.GetCountriesAsync(ct, lang);
        return View(addresses);
    }

    [HttpGet]
    public async Task<IActionResult> Cities(int countryId, CancellationToken ct = default) =>
        Ok(await _api.GetCitiesAsync(countryId, ct, Request.Cookies["lang"]));

    public sealed class AddressInput
    {
        public string? Title { get; set; }
        public string? ReceiverName { get; set; }
        public int? CountryId { get; set; }
        public int? CityId { get; set; }
        public string AddressLine { get; set; } = string.Empty;
        public string? PostalCode { get; set; }
        public string? Phone { get; set; }
        public bool IsDefault { get; set; }
    }

    [HttpPost]
    public async Task<IActionResult> AddAddress([FromBody] AddressInput input, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(input.AddressLine))
            return BadRequest(new { message = "Address line is required." });

        var result = await _api.CreateAddressAsync(ToRequest(input), ct);
        return result.Ok
            ? Ok(new { success = true })
            : StatusCode((int)result.Status, new { message = result.Message ?? "Could not save the address." });
    }

    [HttpPost]
    public async Task<IActionResult> UpdateAddress(int id, [FromBody] AddressInput input, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(input.AddressLine))
            return BadRequest(new { message = "Address line is required." });

        var result = await _api.UpdateAddressAsync(id, ToRequest(input), ct);
        return result.Ok
            ? Ok(new { success = true })
            : StatusCode((int)result.Status, new { message = result.Message ?? "Could not save the address." });
    }

    [HttpPost]
    public async Task<IActionResult> DeleteAddress(int id, CancellationToken ct = default)
    {
        var result = await _api.DeleteAddressAsync(id, ct);
        return result.Ok
            ? Ok(new { success = true })
            : StatusCode((int)result.Status, new { message = result.Message ?? "Could not delete the address." });
    }

    [HttpPost]
    public async Task<IActionResult> SetDefaultAddress(int id, CancellationToken ct = default)
    {
        var result = await _api.SetDefaultAddressAsync(id, ct);
        return result.Ok
            ? Ok(new { success = true })
            : StatusCode((int)result.Status, new { message = result.Message ?? "Could not update the address." });
    }

    private static AddressRequest ToRequest(AddressInput input) => new()
    {
        Title = input.Title?.Trim(),
        ReceiverName = input.ReceiverName?.Trim(),
        CountryId = input.CountryId,
        CityId = input.CityId,
        AddressLine = input.AddressLine.Trim(),
        PostalCode = input.PostalCode?.Trim(),
        Phone = input.Phone?.Trim(),
        IsDefault = input.IsDefault,
    };

    // ── Orders ───────────────────────────────────────────────────────

    [HttpGet]
    public async Task<IActionResult> Orders(int page = 1, CancellationToken ct = default)
    {
        if (!Request.Cookies.ContainsKey(ClientAuth.TokenCookie))
            return RedirectToAction(nameof(HomeController.Index), "Home");

        return View(await _api.GetOrdersAsync(page, 10, ct));
    }

    [HttpGet]
    public async Task<IActionResult> OrderDetail(int id, CancellationToken ct = default)
    {
        if (!Request.Cookies.ContainsKey(ClientAuth.TokenCookie))
            return RedirectToAction(nameof(HomeController.Index), "Home");

        var order = await _api.GetOrderAsync(id, ct);
        if (order is null) return NotFound();

        ViewBag.DigitalItems = await _api.GetOrderDigitalAsync(id, ct);
        return View(order);
    }

    // ── Digital library (downloads / codes / service URLs) ────────────

    [HttpGet]
    public async Task<IActionResult> Downloads(int page = 1, CancellationToken ct = default)
    {
        if (!Request.Cookies.ContainsKey(ClientAuth.TokenCookie))
            return RedirectToAction(nameof(HomeController.Index), "Home");

        return View(await _api.GetDigitalLibraryAsync(page, 20, ct));
    }

    [HttpGet]
    public async Task<IActionResult> DownloadDetail(int id, CancellationToken ct = default)
    {
        if (!Request.Cookies.ContainsKey(ClientAuth.TokenCookie))
            return RedirectToAction(nameof(HomeController.Index), "Home");

        var item = await _api.GetDigitalDetailAsync(id, ct);
        return item is null ? NotFound() : View(item);
    }

    /// <summary>
    /// Logs download access via API and redirects the browser to the external download URL.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> DownloadFile(int id, CancellationToken ct = default)
    {
        if (!Request.Cookies.ContainsKey(ClientAuth.TokenCookie))
            return RedirectToAction(nameof(HomeController.Index), "Home");

        var url = await _api.ResolveDigitalDownloadUrlAsync(id, ct);
        if (string.IsNullOrWhiteSpace(url)) return NotFound();

        return Redirect(url);
    }

    [HttpPost]
    public async Task<IActionResult> LogDigitalAccess(int id, string accessType, CancellationToken ct = default)
    {
        if (!Request.Cookies.ContainsKey(ClientAuth.TokenCookie))
            return Unauthorized();

        var result = await _api.LogDigitalAccessAsync(id, accessType, ct);
        return result.Ok ? Ok() : BadRequest(result.Message);
    }

    // ── Customer returns ─────────────────────────────────────────────

    [HttpGet]
    public async Task<IActionResult> Returns(int page = 1, CancellationToken ct = default)
    {
        if (!Request.Cookies.ContainsKey(ClientAuth.TokenCookie))
            return RedirectToAction(nameof(HomeController.Index), "Home");
        return View(await _api.GetReturnsAsync(page, 10, ct));
    }

    [HttpGet]
    public async Task<IActionResult> ReturnNew(int orderId, CancellationToken ct = default)
    {
        if (!Request.Cookies.ContainsKey(ClientAuth.TokenCookie))
            return RedirectToAction(nameof(HomeController.Index), "Home");
        var elig = await _api.GetReturnEligibilityAsync(orderId, ct);
        if (elig is null) return NotFound();
        return View(elig);
    }

    public sealed class ReturnCreateInput
    {
        public int OrderId { get; set; }
        public byte Reason { get; set; }
        public string? ReasonNote { get; set; }
        public string? Description { get; set; }
        public string? ShipMethod { get; set; }
        public byte ShippingPayer { get; set; }
        public bool AcceptExpiredWindow { get; set; }
        public int[]? OrderItemId { get; set; }
        public int[]? Qty { get; set; }
        public decimal[]? UnitRefund { get; set; }
        public List<IFormFile>? Photos { get; set; }
    }

    [HttpPost]
    [RequestSizeLimit(20 * 1024 * 1024)]
    public async Task<IActionResult> ReturnNew([FromForm] ReturnCreateInput input, CancellationToken ct = default)
    {
        if (!Request.Cookies.ContainsKey(ClientAuth.TokenCookie))
            return RedirectToAction(nameof(HomeController.Index), "Home");

        var lines = new List<CustomerReturnLineInput>();
        if (input.OrderItemId is not null)
        {
            for (var i = 0; i < input.OrderItemId.Length; i++)
            {
                var qty = input.Qty is not null && i < input.Qty.Length ? input.Qty[i] : 0;
                if (qty <= 0) continue;
                lines.Add(new CustomerReturnLineInput
                {
                    OrderItemID = input.OrderItemId[i],
                    Quantity = qty,
                    UnitRefundRequested = input.UnitRefund is not null && i < input.UnitRefund.Length ? input.UnitRefund[i] : 0,
                });
            }
        }

        var (ok, row, err) = await _api.CreateReturnAsync(new
        {
            orderId = input.OrderId,
            reason = input.Reason,
            reasonNote = input.ReasonNote,
            description = input.Description,
            shipMethod = input.ShipMethod,
            shippingPayer = input.ShippingPayer,
            acceptExpiredWindow = input.AcceptExpiredWindow,
            lines,
        }, ct);
        if (!ok || row is null)
        {
            TempData["ReturnError"] = err ?? "Could not create the return.";
            return RedirectToAction(nameof(ReturnNew), new { orderId = input.OrderId });
        }

        if (input.Photos is { Count: > 0 })
        {
            foreach (var photo in input.Photos.Where(p => p.Length > 0).Take(8))
                await _api.UploadReturnPhotoAsync(row.CustomerReturnRequestID, photo, ct);
        }

        return RedirectToAction(nameof(ReturnDetail), new { id = row.CustomerReturnRequestID });
    }

    [HttpGet]
    public async Task<IActionResult> ReturnDetail(int id, CancellationToken ct = default)
    {
        if (!Request.Cookies.ContainsKey(ClientAuth.TokenCookie))
            return RedirectToAction(nameof(HomeController.Index), "Home");
        var row = await _api.GetReturnAsync(id, ct);
        return row is null ? NotFound() : View(row);
    }

    [HttpPost]
    public async Task<IActionResult> ReturnShip(int id, string trackingCode, string? shipMethod, CancellationToken ct = default)
    {
        if (!Request.Cookies.ContainsKey(ClientAuth.TokenCookie))
            return RedirectToAction(nameof(HomeController.Index), "Home");
        var result = await _api.ShipReturnAsync(id, trackingCode, shipMethod, ct);
        if (!result.Ok) TempData["ReturnError"] = result.Message;
        return RedirectToAction(nameof(ReturnDetail), new { id });
    }

    [HttpPost]
    public async Task<IActionResult> ReturnTracking(int id, string trackingCode, string? shipMethod, CancellationToken ct = default)
    {
        if (!Request.Cookies.ContainsKey(ClientAuth.TokenCookie))
            return RedirectToAction(nameof(HomeController.Index), "Home");
        var result = await _api.UpdateReturnTrackingAsync(id, trackingCode, shipMethod, ct);
        if (!result.Ok) TempData["ReturnError"] = result.Message;
        return RedirectToAction(nameof(ReturnDetail), new { id });
    }

    // ── Wallet ───────────────────────────────────────────────────────

    public sealed record WalletView(WalletBalanceDto Balance, PagedResult<WalletTransactionDto> Transactions, IReadOnlyList<ClientBankAccountDto> BankAccounts);

    [HttpGet]
    public async Task<IActionResult> Wallet(int page = 1, CancellationToken ct = default)
    {
        if (!Request.Cookies.ContainsKey(ClientAuth.TokenCookie))
            return RedirectToAction(nameof(HomeController.Index), "Home");

        var balance = await _api.GetWalletBalanceAsync(ct);
        var transactions = await _api.GetWalletTransactionsAsync(page, 20, ct);
        var bankAccounts = await _api.GetClientBankAccountsAsync(ct);
        return View(new WalletView(balance, transactions, bankAccounts));
    }

    [HttpPost]
    public async Task<IActionResult> RequestWithdrawal(int clientBankAccountId, decimal amountUsd, CancellationToken ct = default)
    {
        var result = await _api.RequestWithdrawalAsync(clientBankAccountId, amountUsd, ct);
        if (!result.Ok) TempData["WalletError"] = result.Message ?? "Could not submit the withdrawal request.";
        return RedirectToAction(nameof(Wallet));
    }

    public sealed class ClientBankAccountInput
    {
        public int? BankID { get; set; }
        public string OwnerName { get; set; } = string.Empty;
        public string? AccountNumber { get; set; }
        public string? IBAN { get; set; }
        public string? CardNumber { get; set; }
        public bool IsDefault { get; set; }
    }

    [HttpPost]
    public async Task<IActionResult> AddBankAccount([FromBody] ClientBankAccountInput input, CancellationToken ct = default)
    {
        var result = await _api.CreateClientBankAccountAsync(new ClientBankAccountRequest
        {
            BankID = input.BankID,
            OwnerName = input.OwnerName.Trim(),
            AccountNumber = input.AccountNumber,
            IBAN = input.IBAN,
            CardNumber = input.CardNumber,
            IsDefault = input.IsDefault,
        }, ct);
        return result.Ok
            ? Ok(new { success = true })
            : StatusCode((int)result.Status, new { message = result.Message ?? "Could not save the bank account." });
    }

    // ── Wishlist ─────────────────────────────────────────────────────

    [HttpGet]
    public async Task<IActionResult> Wishlist(CancellationToken ct = default)
    {
        if (!Request.Cookies.ContainsKey(ClientAuth.TokenCookie))
            return RedirectToAction(nameof(HomeController.Index), "Home");

        return View(await _api.GetWishlistAsync(ct));
    }

    [HttpPost]
    public async Task<IActionResult> AddToWishlist(int variantId, CancellationToken ct = default)
    {
        var result = await _api.AddToWishlistAsync(variantId, ct);
        return result.Ok ? Ok(new { success = true }) : StatusCode((int)result.Status, new { message = result.Message });
    }

    [HttpPost]
    public async Task<IActionResult> RemoveFromWishlist(int variantId, CancellationToken ct = default)
    {
        await _api.RemoveFromWishlistAsync(variantId, ct);
        return RedirectToAction(nameof(Wishlist));
    }

    // ── Bookmarks ────────────────────────────────────────────────────

    [HttpGet]
    public async Task<IActionResult> Bookmarks(string? type = null, int page = 1, CancellationToken ct = default)
    {
        if (!Request.Cookies.ContainsKey(ClientAuth.TokenCookie))
            return RedirectToAction(nameof(HomeController.Index), "Home");

        var lang = Request.Cookies["lang"];
        ViewBag.Type = type;
        ViewBag.Page = page < 1 ? 1 : page;
        return View(await _api.GetMyReactionsAsync("bookmark", type, page < 1 ? 1 : page, 24, string.IsNullOrWhiteSpace(lang) ? null : lang, ct));
    }

    // ── Support tickets ──────────────────────────────────────────────

    [HttpGet]
    public async Task<IActionResult> Tickets(int page = 1, CancellationToken ct = default)
    {
        if (!Request.Cookies.ContainsKey(ClientAuth.TokenCookie))
            return RedirectToAction(nameof(HomeController.Index), "Home");
        return View(await _api.GetSupportTicketsAsync(page, 10, ct));
    }

    [HttpGet]
    public async Task<IActionResult> TicketNew(int? orderId, CancellationToken ct = default)
    {
        if (!Request.Cookies.ContainsKey(ClientAuth.TokenCookie))
            return RedirectToAction(nameof(HomeController.Index), "Home");
        ViewBag.Orders = (await _api.GetOrdersAsync(1, 50, ct)).Items;
        ViewBag.OrderId = orderId;
        if (orderId is int oid)
        {
            var order = await _api.GetOrderAsync(oid, ct);
            ViewBag.OrderNumber = order?.OrderNumber;
        }
        return View();
    }

    public sealed class TicketCreateInput
    {
        public string Subject { get; set; } = "";
        public string Body { get; set; } = "";
        public int? RelatedOrderId { get; set; }
    }

    [HttpPost]
    public async Task<IActionResult> TicketNew(TicketCreateInput input, CancellationToken ct = default)
    {
        if (!Request.Cookies.ContainsKey(ClientAuth.TokenCookie))
            return RedirectToAction(nameof(HomeController.Index), "Home");

        var (ok, row, err) = await _api.CreateSupportTicketAsync(new
        {
            subject = input.Subject,
            body = input.Body,
            relatedOrderId = input.RelatedOrderId,
        }, ct);
        if (!ok || row is null)
        {
            TempData["TicketError"] = err ?? "Could not create the ticket.";
            return RedirectToAction(nameof(TicketNew), new { orderId = input.RelatedOrderId });
        }
        return RedirectToAction(nameof(TicketDetail), new { id = row.SupportSessionID });
    }

    [HttpGet]
    public async Task<IActionResult> TicketDetail(int id, CancellationToken ct = default)
    {
        if (!Request.Cookies.ContainsKey(ClientAuth.TokenCookie))
            return RedirectToAction(nameof(HomeController.Index), "Home");
        var row = await _api.GetSupportTicketAsync(id, ct);
        return row is null ? NotFound() : View(row);
    }

    [HttpPost]
    public async Task<IActionResult> TicketReply(int id, string body, CancellationToken ct = default)
    {
        if (!Request.Cookies.ContainsKey(ClientAuth.TokenCookie))
            return RedirectToAction(nameof(HomeController.Index), "Home");
        var (ok, err) = await _api.ReplySupportTicketAsync(id, body, ct);
        if (!ok) TempData["TicketError"] = err ?? "Could not send the reply.";
        return RedirectToAction(nameof(TicketDetail), new { id });
    }
}
