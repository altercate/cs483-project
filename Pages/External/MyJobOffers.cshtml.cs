using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Identity;
using EagleConnect.Services;
using EagleConnect.Models;

namespace EagleConnect.Pages.External;

[Authorize]
public class MyJobOffersModel : PageModel
{
    private readonly IJobOfferService _jobOfferService;
    private readonly UserManager<ApplicationUser> _userManager;

    public MyJobOffersModel(IJobOfferService jobOfferService, UserManager<ApplicationUser> userManager)
    {
        _jobOfferService = jobOfferService;
        _userManager = userManager;
    }

    public List<JobOffer> MyJobOffers { get; set; } = new();
    public ApplicationUser? CurrentUser { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        CurrentUser = await _userManager.GetUserAsync(User);
        if (CurrentUser == null)
        {
            return RedirectToPage("/Account/Login");
        }

        // Only external users can access this page
        if (CurrentUser.Type != UserType.External)
        {
            return RedirectToPage("/Index");
        }

        MyJobOffers = await _jobOfferService.GetJobOffersByPosterAsync(CurrentUser.Id);
        return Page();
    }

    public async Task<IActionResult> OnPostCloseAsync(int id)
    {
        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser == null) return RedirectToPage("/Account/Login");

        var jobOffer = await _jobOfferService.GetJobOfferByIdAsync(id);
        if (jobOffer == null || jobOffer.PosterId != currentUser.Id)
        {
            return Forbid();
        }

        await _jobOfferService.CloseJobOfferAsync(id);
        TempData["SuccessMessage"] = "Job offer closed successfully.";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser == null) return RedirectToPage("/Account/Login");

        var jobOffer = await _jobOfferService.GetJobOfferByIdAsync(id);
        if (jobOffer == null || jobOffer.PosterId != currentUser.Id)
        {
            return Forbid();
        }

        await _jobOfferService.DeleteJobOfferAsync(id);
        TempData["SuccessMessage"] = "Job offer deleted successfully.";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostReopenAsync(int id)
    {
        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser == null) return RedirectToPage("/Account/Login");

        var jobOffer = await _jobOfferService.GetJobOfferByIdAsync(id);
        if (jobOffer == null || jobOffer.PosterId != currentUser.Id)
        {
            return Forbid();
        }

        // Only reopen if deadline hasn't passed
        if (jobOffer.ApplicationDeadline >= DateTime.UtcNow)
        {
            jobOffer.Status = JobOfferStatus.Active;
            await _jobOfferService.UpdateJobOfferAsync(jobOffer);
            TempData["SuccessMessage"] = "Job offer reopened successfully.";
        }
        else
        {
            TempData["ErrorMessage"] = "Cannot reopen - the application deadline has passed.";
        }

        return RedirectToPage();
    }
}














