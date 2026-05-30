using Job_Portal.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.ModelBinding;
using System.Web.Mvc;
using System.Xml.Linq;

namespace Job_Portal.Controllers
{
    public class UserController : Controller
    {
        Job_PortalEntities db = new Job_PortalEntities();

        public string A_Name { get; private set; }

        // GET: User
        public ActionResult User_Register()
        {
            return View();
        }
        [HttpPost]
        public ActionResult User_Register(UserRegister e)
        {
            if (ModelState.IsValid == true)
            {

                string fname, ext, x;
                if (e.File != null)
                {
                    fname = Path.GetFileNameWithoutExtension(e.File.FileName);
                    ext = Path.GetExtension(e.File.FileName);
                    fname = fname + ext;
                    e.U_AddressProof = "~/Content/Raja/User/" + fname;
                    x = Path.Combine(Server.MapPath("~/Content/Raja/User/" + fname));
                    e.File.SaveAs(x);
                }
                e.U_Created = DateTime.Now;
                db.UserRegisters.Add(e);
                int data = db.SaveChanges();
                if (data > 0)
                {

                    TempData["msg"] = "<script>alert('Registration Successfully')</script>";
                    return RedirectToAction("User_Login");
                }
                else
                {
                    TempData["msg"] = "<script>alert('Registration Failed')</script>";
                }
            }
            ModelState.Clear();
            return View();
        }
        public ActionResult User_Login()
        {

            return View();
        }
        [HttpPost]
        public ActionResult User_Login(UserRegister e)
        {
            if (ModelState.IsValid == true)
            {
                var data = db.UserRegisters.Where(x => x.U_Mail == e.U_Mail && x.U_Password == e.U_Password).FirstOrDefault();
                if (data != null)
                {
                    Session["UserId"]=data.U_id;
                    Session["UserName"] = data.U_Name;
                    Session["User"] = data.U_id;
                    Session["Uid"] = data.U_id;
                    Session["mail"] = data.U_Mail;
                    TempData["UserLoginmsg"] = "<script>alert('Login Successfully')</script>";
                    return RedirectToAction("Home_Page", "Home");
                }
                else
                {
                    TempData["UserLoginmsg"] = "<script>alert('Login Failed')</script>";
                }
            }
            return View();
        }
        public ActionResult Apply_Job(int Jid)
        {
            var user = Session["mail"] as string;
            TempData["Jid"]=Jid;
            var reg = db.UserRegisters.Where(model => model.U_Mail == user).FirstOrDefault();
            if (user == null)
            {
                return RedirectToAction("User_Login");
            }
            Apply_Job ap = new Apply_Job();
            {
                ap.J_Id = Jid;
                ap.A_Name = reg.U_Name;
                ap.A_Gender = reg.U_Gender;
                ap.A_Email = reg.U_Mail;
            }
            ;

            //State Dropdown
            /*            ViewBag.StateList = new List<SelectListItem>
                {
                    new SelectListItem { Text = "Andhra Pradesh", Value = "Andhra Pradesh" },
                    new SelectListItem { Text = "Arunachal Pradesh", Value = "Arunachal Pradesh" },
                    new SelectListItem { Text = "Assam", Value = "Assam" },
                    new SelectListItem { Text = "Bihar", Value = "Bihar" },
                    new SelectListItem { Text = "Chhattisgarh", Value = "Chhattisgarh" },
                    new SelectListItem { Text = "Goa", Value = "Goa" },
                    new SelectListItem { Text = "Gujarat", Value = "Gujarat" },
                    new SelectListItem { Text = "Haryana", Value = "Haryana" },
                    new SelectListItem { Text = "Himachal Pradesh", Value = "Himachal Pradesh" },
                    new SelectListItem { Text = "Jharkhand", Value = "Jharkhand" },
                    new SelectListItem { Text = "Karnataka", Value = "Karnataka" },
                    new SelectListItem { Text = "Kerala", Value = "Kerala" },
                    new SelectListItem { Text = "Madhya Pradesh", Value = "Madhya Pradesh" },
                    new SelectListItem { Text = "Maharashtra", Value = "Maharashtra" },
                    new SelectListItem { Text = "Manipur", Value = "Manipur" },
                    new SelectListItem { Text = "Meghalaya", Value = "Meghalaya" },
                    new SelectListItem { Text = "Mizoram", Value = "Mizoram" },
                    new SelectListItem { Text = "Nagaland", Value = "Nagaland" },
                    new SelectListItem { Text = "Odisha", Value = "Odisha" },
                    new SelectListItem { Text = "Punjab", Value = "Punjab" },
                    new SelectListItem { Text = "Rajasthan", Value = "Rajasthan" },
                    new SelectListItem { Text = "Sikkim", Value = "Sikkim" },
                    new SelectListItem { Text = "Tamil Nadu", Value = "Tamil Nadu" },
                    new SelectListItem { Text = "Telangana", Value = "Telangana" },
                    new SelectListItem { Text = "Tripura", Value = "Tripura" },
                    new SelectListItem { Text = "Uttar Pradesh", Value = "Uttar Pradesh" },
                    new SelectListItem { Text = "Uttarakhand", Value = "Uttarakhand" },
                    new SelectListItem { Text = "West Bengal", Value = "West Bengal" }
                };
                        //Dropdown Qualification
                         ViewBag.QualificationList = new List<SelectListItem>
                {
                    new SelectListItem { Text = "10th", Value = "10th" },
                    new SelectListItem { Text = "+2", Value = "+2" },
                    new SelectListItem { Text = "+3", Value = "+3" },
                    new SelectListItem { Text = "Diploma", Value = "Diploma" },
                    new SelectListItem { Text = "B.Tech", Value = "B.Tech" }
                };*/

            return View(ap);
        }
        [HttpPost]
        public ActionResult Apply_Job(Apply_Job a)
        {
            var user = Session["mail"] as string;
            var reg = db.UserRegisters.FirstOrDefault(model => model.U_Mail == user);
            if (reg != null)
            {
                a.U_id = reg.U_id;
                a.A_Name = reg.U_Name;
                a.A_Gender = reg.U_Gender;
                a.A_Email = reg.U_Mail;
            }

            if (ModelState.IsValid)
            {
                a.A_Status = "Pending";
                a.A_Create = DateTime.Now;
                db.Apply_Job.Add(a);
                int data = db.SaveChanges();
                if (data > 0)
                {
                    TempData["msg"] = "<script>alert('Apply Successful')</script>";
                    return RedirectToAction("ApplyJob_Status", "Home");
                }
                else
                {
                    TempData["msg"] = "<script>alert('Apply Failed')</script>";
                }
            }
            return View(a);
        }
        public ActionResult Change_Password(UserRegister r)
        {
            if (ModelState.IsValid == true)
            {
                var user = Convert.ToInt32(Session["Uid"]);
                var data = db.UserRegisters.Find(user);
                if (data != null)
                {
                    if (r.OldPassword != data.U_Password)
                    {
                        TempData["msg12"] = "<script>alert('Old Password is Incorrect')</script>";
                        return View();
                    }
                    if (r.NewPassword == data.U_Password)
                    {
                        TempData["msg12"] = "<script>alert('New Password Cannot be Same as Old Password')</script>";
                        return View();
                    }
                    if (r.NewPassword != r.ConfirmPassword)
                    {
                        TempData["msg1"] = "<script>alert('New Password and Confirm Password do not match')</script>";
                        return View();
                    }
                    data.U_Password = r.NewPassword;
                    db.SaveChanges();
                    Session.Clear();
                    Session.Abandon();
                    TempData["msg"] = "<script>alert('Password Changed Successfully')</script>";
                    return RedirectToAction("User_Login");
                }
            }
            else
            {
                TempData["msg"] = "<script>alert('Invalid Input')</script>";
            }
            return View();
        }
        public ActionResult UserProfile()
        {
            if (Session["User"] == null)
            {
                return RedirectToAction("Use_Login", "User"); // or wherever your login page is
            }

            int userid = Convert.ToInt32(Session["User"]);
            var user = db.UserRegisters.Where(a => a.U_id == userid).ToList();
            return View(user);
        }
        public ActionResult Application_History()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("User_Login");
            }

            int userId = Convert.ToInt32(Session["UserId"]);
            using (var db = new Job_PortalEntities())
            {
                var applications = db.Apply_Job
                    .Include("UserRegister") // Use string-based Include for older versions of Entity Framework
                    .Include("JobDetail")    // Use string-based Include for older versions of Entity Framework
                    .Where(a => a.U_id == userId)
                    .OrderByDescending(a => a.A_Create)
                    .ToList();

                return View(applications);
            }
        }
        // GET: User/UserUpdate
        public ActionResult UserUpdate()
        {
            if (Session["User"] == null)
            {
                return RedirectToAction("User_Login", "User");
            }

            int userId = Convert.ToInt32(Session["User"]);
            var user = db.UserRegisters.FirstOrDefault(u => u.U_id == userId);
            if (user == null)
            {
                TempData["msg"] = "<script>alert('User not found.')</script>";
                return RedirectToAction("User_Login");
            }
            return View(user);
        }

        [HttpPost]
        public ActionResult UserUpdate(UserRegister model, HttpPostedFileBase File)
        {
            if (Session["User"] == null)
            {
                return RedirectToAction("User_Login", "User");
            }

            int userId = Convert.ToInt32(Session["User"]);
            var user = db.UserRegisters.FirstOrDefault(u => u.U_id == userId);
            if (user == null)
            {
                TempData["msg"] = "<script>alert('User not found.')</script>";
                return RedirectToAction("User_Login");
            }

            if (ModelState.IsValid)
            {
                user.U_Name = model.U_Name;
                user.U_Mobile = model.U_Mobile;
                user.U_Gender = model.U_Gender;
                // Email is not updated for security reasons

                // Handle file upload if a new file is provided
                if (File != null && File.ContentLength > 0)
                {
                    string fname = Path.GetFileNameWithoutExtension(File.FileName);
                    string ext = Path.GetExtension(File.FileName);
                    fname = fname + ext;
                    string savePath = Path.Combine(Server.MapPath("~/Content/Raja/User/"), fname);
                    File.SaveAs(savePath);
                    user.U_AddressProof = "~/Content/Raja/User/" + fname;
                }

                db.SaveChanges();
                TempData["msg"] = "<script>alert('Profile updated successfully.')</script>";
                return RedirectToAction("UserProfile");
            }

            TempData["msg"] = "<script>alert('Update failed. Please check your input.')</script>";
            return View(user);
        }

    }

}