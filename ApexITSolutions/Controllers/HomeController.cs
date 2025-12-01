using ApexITSolutions.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace ApexITSolutions.Controllers
{
    public class HomeController : Controller
    {
        // Repository link
        private readonly Models.TeamRepository teamRepository = new Models.TeamRepository();

        public ActionResult Index()
        {
            ViewBag.Title = "Home | Apex IT Solutions";
            return View();
        }

        [HttpGet]
        public async Task<ActionResult> Team()
        {
            ViewBag.Title = "Meet the Team | Apex IT Solutions";

            // 1. Fetch the full entity models from the repository (Database Call)
            var fullMembers = await teamRepository.GetAllFullMembersAsync();

            // 2. Map (Project) the full entity to the smaller View Model (TeamCardViewModel)
            var teamCards = fullMembers.Select(m => new TeamCardViewModel
            {
                Id = m.Id,
                Name = m.Name,
                Role = m.Role,
                ImageUrl = m.ImageUrl
            }).ToList();

            // 3. Pass the list of View Models to the View
            return View(teamCards);
        }

        [HttpGet]
        public async Task<ActionResult> Member(string id)
        {
            // Get the single, full data model from the repository (Database Call)
            var member = teamRepository.GetMemberById(id);

            if (member == null)
            {
                // Returns a standard 404 response in ASP.NET Framework MVC
                return HttpNotFound($"Team member with ID '{id}' not found.");
            }

            ViewBag.Title = $"{member.Name} | Apex IT Solutions";

            // The View uses the full TeamMember Model, so we pass it directly
            return View(member);
        }

        [HttpGet]
        public ActionResult Structure()
        {
            ViewBag.Title = "Team Structure | Apex IT Solutions";
            return View();
        }

        public ActionResult BMW()
        {
            ViewBag.Title = "Why BMW? | Apex IT Solutions";
            return View();
        }
    }
}