using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TajRegistration.Data;
using TajRegistration.Models;
using TajRegistration.Services;

namespace TajRegistration.Controllers;

/// <summary>View, link and renew registrations. Logged-in users only.</summary>
[Authorize]
public class RegistrationsController : Controller
{
    private readonly ITajRepository _repository;
    private readonly RenewalService _renewalService;

    public RegistrationsController(ITajRepository repository, RenewalService renewalService)
    {
        _repository = repository;
        _renewalService = renewalService;
    }

    /// <summary>The logged-in user's id, read from the login cookie.</summary>
    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // ---------- View existing registrations ----------

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var registrations = await _repository.GetRegistrationsForUserAsync(CurrentUserId);
        return View(registrations);
    }

    // ---------- Link an existing registration to the profile ----------

    [HttpGet]
    public IActionResult Link() => View(new LinkViewModel());

    [HttpPost]
    public async Task<IActionResult> Link(LinkViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        // Accept "1234 ab", "1234-AB", "1234AB" etc.
        string plate = model.PlateNumber.Trim().ToUpperInvariant().Replace(" ", "").Replace("-", "");
        string chassis = model.ChassisNumber.Trim().ToUpperInvariant();

        // Both plate AND chassis must match, so a user can't link a stranger's car by plate alone
        var registration = await _repository.FindRegistrationAsync(plate, chassis);

        if (registration is null)
        {
            ModelState.AddModelError(string.Empty, "No registration matches that licence plate and chassis number. Check both and try again.");
            return View(model);
        }

        if (registration.UserId == CurrentUserId)
        {
            ModelState.AddModelError(string.Empty, $"{registration.PlateNumber} is already linked to your profile.");
            return View(model);
        }

        if (registration.UserId is not null || !await _repository.LinkRegistrationAsync(registration.RegistrationId, CurrentUserId))
        {
            ModelState.AddModelError(string.Empty, "This registration is already linked to another profile. Please contact TAJ customer service.");
            return View(model);
        }

        TempData["Success"] = $"{registration.PlateNumber} ({registration.ModelYear} {registration.Make} {registration.Model}) has been linked to your profile.";
        return RedirectToAction(nameof(Index));
    }

    // ---------- Renew a registration ----------

    [HttpGet]
    public async Task<IActionResult> Renew(int id)
    {
        var registration = await _repository.GetRegistrationForUserAsync(id, CurrentUserId);
        if (registration is null) return NotFound();   // not theirs, or doesn't exist

        return View(await BuildRenewModel(registration, months: 12));
    }

    [HttpPost]
    public async Task<IActionResult> Renew(int id, int months)
    {
        var registration = await _repository.GetRegistrationForUserAsync(id, CurrentUserId);
        if (registration is null) return NotFound();

        var outcome = await _renewalService.TryRenewAsync(registration, months);

        if (outcome.Succeeded)
        {
            string period = months == 12 ? "1 year" : "6 months";
            TempData["Success"] = $"{registration.PlateNumber} has been renewed for {period}. New expiry date: {outcome.NewExpiry!.Value.ToDisplay()}.";
            return RedirectToAction(nameof(Index));
        }

        // Blocked: show the page again with the reasons
        var model = await BuildRenewModel(registration, months);
        model.Checks = outcome.Checks;
        model.ErrorMessage = outcome.ErrorMessage;
        return View(model);
    }

    private async Task<RenewViewModel> BuildRenewModel(RegistrationInfo registration, int months) => new()
    {
        Registration = registration,
        Months = RenewalService.AllowedPeriods.Contains(months) ? months : 12,
        History = await _repository.GetRenewalHistoryAsync(registration.RegistrationId)
    };
}
