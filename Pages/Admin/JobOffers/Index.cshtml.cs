using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using EagleConnect.Services;
using EagleConnect.Models;

namespace EagleConnect.Pages.Admin.JobOffers;

[Authorize(Roles = "Admin")]
public class IndexModel : PageModel
{
    private readonly IJobOfferService _jobOfferService;

    public IndexModel(IJobOfferService jobOfferService)
    {
        _jobOfferService = jobOfferService;
    }

    public List<JobOffer> JobOffers { get; set; } = new();

    public async Task OnGetAsync()
    {
        JobOffers = await _jobOfferService.GetAllJobOffersAsync();
    }

    public async Task<IActionResult> OnPostCloseAsync(int id)
    {
        await _jobOfferService.CloseJobOfferAsync(id);
        TempData["SuccessMessage"] = "Job offer closed successfully.";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        await _jobOfferService.DeleteJobOfferAsync(id);
        TempData["SuccessMessage"] = "Job offer deleted successfully.";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostReopenAsync(int id)
    {
        var jobOffer = await _jobOfferService.GetJobOfferByIdAsync(id);
        if (jobOffer != null && jobOffer.ApplicationDeadline >= DateTime.UtcNow)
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














