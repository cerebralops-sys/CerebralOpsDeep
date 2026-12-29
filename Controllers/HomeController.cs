using Microsoft.AspNetCore.Mvc;
using DeepExecutive.Models;

namespace DeepExecutive.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        var model = new HomeViewModel
        {
            Name = "Deepkumar Janardhanan",
            Designations = "Chief Delivery Officer | Global Delivery & Client Operations",
            Positioning = "Technology, Delivery & Business Leadership",
            Introduction = "30+ years across technology and global delivery, complemented by approximately 18 years of B2B marketing experience.",
            ProofPoints = new[] { "30+ Years", "700+ People Leadership Scope", "400 People at Experion", "30+ Projects & Engagements", "18 Years Marketing Experience" },
            CaseStudies = new[]
            {
                new CaseStudyCard("Global Delivery & Client Operations", "Delivery Leadership", "Portfolio, client, commercial and organisational leadership across complex technology engagements."),
                new CaseStudyCard("SecureX Enterprise Cybersecurity", "Cybersecurity", "Cross-functional security initiative across six business units and 100+ projects."),
                new CaseStudyCard("P&C Claims Transformation", "Insurance Technology", "Technology and programme leadership contributing to faster claims processing and lower operating costs.")
            }
        };
        return View(model);
    }

    public IActionResult Profile() => View();
    public IActionResult Experience() => View();
    public IActionResult Marketing() => View();
    public IActionResult CaseStudies() => View();
    public IActionResult ClaimsIntelligence() => View();
    public IActionResult Capabilities() => View();
    public IActionResult Resume() => View();
    public IActionResult Contact() => View();
    public IActionResult Error() => View();
}
