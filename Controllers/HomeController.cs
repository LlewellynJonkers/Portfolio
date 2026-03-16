using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Build.Evaluation;
using Portfolio.Models;

namespace Portfolio.Controllers
{
    public class HomeController : Controller
    {
        // GET: HomeController
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Projects()
        {

            return PartialView("_ProjectPartialView", new PortfolioProject[] {
                new PortfolioProject {
                    Title = "Password Generator",
                    Description = "A small web app that creates secure random passwords." },
                new PortfolioProject {
                    Title = "Portfolio Website",
                    Description = "A minimal portfolio built with Pico and HTMX." },
                new PortfolioProject { Title = "Project 3", Description = "Description of Project 3" }
            });
        } 
    }
}
