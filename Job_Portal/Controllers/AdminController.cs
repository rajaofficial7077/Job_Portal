using Job_Portal.Models;
using System;
using System.IO;
using System.Linq;
using System.Web.Mvc;
using static System.Net.Mime.MediaTypeNames;
using System.Xml.Linq;
using System.Web;
using System.Data.Entity.Infrastructure;
using System.Web.UI.WebControls;
using System.Data.Entity;

namespace Job_Portal.Controllers
{
    public class AdminController : Controller
    {
        Job_PortalEntities db = new Job_PortalEntities();
        public ActionResult Admin_Home()
        {
            return View();
        }
        public ActionResult Admin_Register()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Admin_Register(Admin e)
        {
            if (ModelState.IsValid == true)
            {
                string fname, ext, x;
                if (e.File != null)
                {
                    fname = Path.GetFileNameWithoutExtension(e.File.FileName);
                    ext = Path.GetExtension(e.File.FileName);
                    fname = fname + ext;
                    e.A_Proof = "~/Content/Raja/Admin/AdminAddress/" + fname;
                    x = Path.Combine(Server.MapPath("~/Content/Raja/Admin/AdminAddress/" + fname));
                    e.File.SaveAs(x);
                }
                e.A_Created = DateTime.Now;
                db.Admins.Add(e);
                int data = db.SaveChanges();
                if (data > 0)
                {
                    TempData["msg"] = "<script>alert('Registration Successfully')</script>";
                    return RedirectToAction("Admin_Login");
                }
                else
                {
                    TempData["msg"] = "<script>alert('Registration Failed')</script>";
                }
            }
            return View();
        }
        public ActionResult Admin_login()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Admin_login(Admin e)
        {
            if (ModelState.IsValid == true)
            {
                var data = db.Admins.Where(x => x.A_Username == e.A_Username && x.A_Password == e.A_Password).FirstOrDefault();
                if (data != null)
                {
                    Session["AdminName"] = data.A_Name;
                    Session["Admin"] = data.A_id;
                    TempData["Adminmsg"] = "<script>alert('Login Successfully')</script>";
                    return RedirectToAction("Home_Page", "Home");
                }
                else
                {
                    TempData["Adminmsg"] = "<script>alert('Login Failed')</script>";
                }
            }
            return View();
        }
        public ActionResult A_PostJob()
        {
            return View();
        }
        [HttpPost]
        public ActionResult A_PostJob(JobDetail e)
        {
            int x=FileUploadFn(e, e.File);
            if (x == 0)
            {
                TempData["msg"]="<script>alert('please select job icon')</script>";
            }
            else if (x == -1)
            {
                TempData["msg"]="<script>alert('Try Again')</script>";
            }
            else
            {
                if (ModelState.IsValid)
            {
/*                if (File != null && File.ContentLength > 0)
                {
                    string fname = Path.GetFileName(File.FileName);
                    string savePath = Path.Combine(Server.MapPath("~/Assets/"), fname);
                    File.SaveAs(savePath);

                    // Only save the relative path (not ~ twice)
                    e.J_Logo = "~/Assets/" + fname;
                }
                if (Session["Admin"] != null)
                {
                    e.A_id = Convert.ToInt32(Session["Admin"]);
                }*/
                e.J_Created = DateTime.Now;
                TempData["Jid"]=e.J_Id;
                db.JobDetails.Add(e);
                int data = db.SaveChanges();

                if (data > 0)
                {
                    TempData["msg"] = "<script>alert('Job Posted Successfully')</script>";
                    return RedirectToAction("Admin_JobMange");
                }
                else
                {
                    TempData["msg"] = "<script>alert('Job Posting Failed')</script>";
                }
            }
            }
            

            return View(e);
        }

        public int FileUploadFn(JobDetail a, HttpPostedFileBase File)
        {
            try
            {
                if (File != null && File.ContentLength > 0)
                {
                    string[] permittedExtensions = { ".jpg", ".jpeg", ".png", ".gif" };
                    string ext = Path.GetExtension(File.FileName).ToLower();

                    if (permittedExtensions.Contains(ext))
                    {
                        string fname = Path.GetFileNameWithoutExtension(File.FileName);
                        fname += ext;
                        a.J_Logo = "~/Assets/" + fname;
                        string path = Path.Combine(Server.MapPath("~/Assets/"), fname);
                        File.SaveAs(path);
                        return 1;
                    }
                    else
                    {
                        return 0;
                    }
                }
                return 0;
            }
            catch (Exception)
            {
                return -1;
            }
        }
        public ActionResult Change_Password()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Change_Password(Admin e)
        {
            if (Session["Admin"] == null)
            {
                return RedirectToAction("Admin_login");
            }

            if (ModelState.IsValid)
            {
                var adminId = Convert.ToInt32(Session["Admin"]);
                var data = db.Admins.Find(adminId);
                if (data != null)
                {
                    // 1. Check old password
                    if (e.OldPassword != data.A_Password)
                    {
                        TempData["ChangePwd"] = "<script>alert('Old Password is Incorrect')</script>";
                        return View();
                    }
                    // 2. Check new password is not same as old
                    if (e.NewPassword == data.A_Password)
                    {
                        TempData["ChangePwd"] = "<script>alert('New Password Cannot be Same as Old Password')</script>";
                        return View();
                    }
                    // 3. Check new and confirm password match
                    if (e.NewPassword != e.ConformPassword)
                    {
                        TempData["ChangePwd"] = "<script>alert('New Password and Confirm Password do not match')</script>";
                        return View();
                    }
                    // 4. Update password
                    data.A_Password = e.NewPassword;
                    db.SaveChanges();
                    TempData["ChangePwd"] = "<script>alert('Password Changed Successfully')</script>";
                    return RedirectToAction("Home_Page", "Home");
                }
                else
                {
                    TempData["ChangePwd"] = "<script>alert('Admin not found')</script>";
                }
            }
            return View();
        }
        public ActionResult Admin_JobMange()
        {
            var data = db.JobDetails.ToList();
            return View(data);
        }
        public ActionResult JobDelete()
        {
            return View();
        }
        [HttpPost]
        public ActionResult JobDelete(int id)
        {
            var data = db.JobDetails.Find(id);
            if (data != null)
            {
                db.JobDetails.Remove(data);
                db.SaveChanges();
                TempData["msg"] = "<script>alert('Job Deleted Successfully')</script>";
            }
            return RedirectToAction("Admin_JobMange");
        }
        public ActionResult JobEdit()
        {
            return View();
        }
        [HttpPost]
        public ActionResult JobEdit(JobDetail e)
        {
            if (ModelState.IsValid)
            {
                db.Entry(e).State = EntityState.Modified;
                var data = db.SaveChanges();
                if (data > 0) // Ensure the condition checks for a valid save
                {
                    TempData["msg"] = "<script>alert('Job Updated Successfully')</script>";
                    return RedirectToAction("Admin_JobMange");
                }
                else
                {
                    TempData["msg"] = "<script>alert('Job Update Failed')</script>";
                }
            }
            return View(e); // Ensure a return statement exists for all code paths
        }
        public ActionResult AdminProfile()
        {

            if (Session["Admin"] == null)
            {
                return RedirectToAction("Login", "Admin"); // or wherever your login page is
            }

            int adminId = Convert.ToInt32(Session["Admin"]);
            var admin = db.Admins.Where(a => a.A_id == adminId).ToList();
            return View(admin);
        }
        public ActionResult JobWiseDisplay()
        {
            var groupedJobs = db.JobDetails
                .GroupBy(j => j.J_Title)
                .Select(g => new JobGroup
                {
                    JobType = g.Key,
                    Jobs = g.ToList()
                })
                .ToList();

            return View(groupedJobs);
        }
        public ActionResult InterviewSchedule()
        {
            ViewBag.J_Id = new SelectList(db.JobDetails, "J_Id", "J_Title");
            ViewBag.U_id = new SelectList(db.UserRegisters, "U_id", "U_Name");
            return View();
        }

        [HttpPost]
        public ActionResult InterviewSchedule(InterviewSchedule schedule)
        {
            if (ModelState.IsValid)
            {
                db.InterviewSchedules.Add(schedule);
                db.SaveChanges();
                TempData["msg"] = "<script>alert('Interview Scheduled Successfully')</script>";
            }
            ViewBag.J_Id = new SelectList(db.JobDetails, "J_Id", "J_Title", schedule.J_Id);
            ViewBag.U_id = new SelectList(db.UserRegisters, "U_id", "U_Name", schedule.U_id);
            return View(schedule);
        }
        public ActionResult AllApplications()
        {
            var applications = db.Apply_Job
                .Where(a => a.A_Status == "Pending")
                .Include(a => a.UserRegister)
                .Include(a => a.JobDetail)
                .ToList();
            return View(applications);
        }
        public ActionResult AcceptApplication(int id)
        {
            var app = db.Apply_Job.Find(id);
            if (app != null)
            {
                app.A_Status = "Accepted";
                db.SaveChanges();
            }
            return RedirectToAction("AllApplications");
        }

        public ActionResult RejectApplication(int id)
        {
            var app = db.Apply_Job.Find(id);
            if (app != null)
            {
                app.A_Status = "Rejected";
                db.SaveChanges();
            }
            return RedirectToAction("AllApplications");
        }
        public ActionResult AcceptedCandidates()
        {
            var acceptedCandidates = db.Apply_Job
                .Where(a => a.A_Status == "Accepted")
                .Include(a => a.UserRegister)
                .Include(a => a.JobDetail)
                .ToList();

            return View(acceptedCandidates);
        }
        public ActionResult AdminUpdate()
        {
            if (Session["Admin"] == null)
            {
                return RedirectToAction("Admin_login");
            }

            int adminId = Convert.ToInt32(Session["Admin"]);
            var admin = db.Admins.FirstOrDefault(a => a.A_id == adminId);
            if (admin == null)
            {
                TempData["msg"] = "<script>alert('Admin not found.')</script>";
                return RedirectToAction("Admin_login");
            }
            return View(admin);
        }

        [HttpPost]
        public ActionResult AdminUpdate(Admin model, HttpPostedFileBase File)
        {
            if (Session["Admin"] == null)
            {
                return RedirectToAction("Admin_login");
            }

            int adminId = Convert.ToInt32(Session["Admin"]);
            var admin = db.Admins.FirstOrDefault(a => a.A_id == adminId);
            if (admin == null)
            {
                TempData["msg"] = "<script>alert('Admin not found.')</script>";
                return RedirectToAction("Admin_login");
            }

            if (ModelState.IsValid)
            {
                admin.A_Name = model.A_Name;
                admin.A_Contact = model.A_Contact;
                admin.A_Mail = model.A_Mail;
                admin.A_Gender = model.A_Gender;
                admin.A_Username = model.A_Username;
                // Password is not updated here for security

                // Handle file upload if a new file is provided
                if (File != null && File.ContentLength > 0)
                {
                    string fname = Path.GetFileNameWithoutExtension(File.FileName);
                    string ext = Path.GetExtension(File.FileName);
                    fname = fname + ext;
                    string savePath = Path.Combine(Server.MapPath("~/Content/Raja/Admin/AdminAddress/"), fname);
                    File.SaveAs(savePath);
                    admin.A_Proof = "~/Content/Raja/Admin/AdminAddress/" + fname;
                }

                db.SaveChanges();
                TempData["msg"] = "<script>alert('Profile updated successfully.')</script>";
                return RedirectToAction("AdminProfile");
            }

            TempData["msg"] = "<script>alert('Update failed. Please check your input.')</script>";
            return View(admin);
        }
        

    }
}