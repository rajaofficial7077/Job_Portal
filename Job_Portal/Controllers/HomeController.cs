using Job_Portal.Models;
using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.ModelBinding;
using System.Web.Mvc;

namespace Job_Portal.Controllers
{
    public class HomeController : Controller
    {
        Job_PortalEntities db = new Job_PortalEntities();
        // GET: Home
        public ActionResult Home(JobDetail e, string Search)
        {
            if (ModelState.IsValid)
            {
                if (string.IsNullOrWhiteSpace(Search))
                {
                    ViewBag.SearchDone = false;
                    return View((object)null);
                }

                var jobs = from j in db.JobDetails select j;

                // Filter by search keyword
                if (!string.IsNullOrEmpty(Search))
                {
                    jobs = jobs.Where(j => j.J_Title.Contains(Search));
                }

                return View(jobs.ToList());
            }
            return View();
        }
        public ActionResult Home_Page()
        {
            return View();
        }
        public ActionResult Logout()
        {
            Session.Abandon();
            return RedirectToAction("Home", "Home");

        }
        public ActionResult View_Post()
        {
            var data = db.JobDetails.ToList();
            return View(data);
        }
        public ActionResult Contact_Us()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Contact_Us(Contact_Us e)
        {
            if (ModelState.IsValid == true)
            {
                e.C_Create = DateTime.Now;
                db.Contact_Us.Add(e);
                var d = db.SaveChanges();
                if (d > 0)
                {
                    TempData["msg"] = "<script>alert('Thank you! Your message has been received. We will get back to you soon.')</script>";
                    return RedirectToAction("Home");
                }
                else
                {
                    TempData["msg"] = "<script>alert('Oops! Something went wrong. Please try again later.')</script>";
                }
            }
            return View();

        }
        public ActionResult About()
        {
            return View();
        }
        public ActionResult ApplyJob_Status()
        {
            return View();
        }
        public ActionResult SearchJobDetails(int? id)
        {
            if (id == null)
                return RedirectToAction("Home");

            var job = db.JobDetails.FirstOrDefault(j => j.J_Id == id);
            if (job == null)
                return HttpNotFound();

            return View(job);
        }
    }
}