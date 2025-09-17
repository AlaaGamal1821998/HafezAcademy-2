using lec2.Models;
using lec2.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace lec2.Controllers
{
    public class UsersController : Controller
    {
        private SchoolMvcLec2Contextt db = new SchoolMvcLec2Contextt();

        // GET: Users
        public ActionResult Login()
        {
            return View();
        }
       
         public ActionResult LoginEN()
        {
            return View();
        }


        [HttpPost]
        public ActionResult Login(UserViewModel model)
        {
            string result = "fail";

            User siteUser = db.Users.SingleOrDefault(
                 u => (u.Email == model.Email &&
                     u.Password == model.Password)
                 );

            if (siteUser != null)
            {
                Session["UserId"] = siteUser.Id;
                Session["UserName"] = siteUser.Name;
                Session["UserRoleName"] = siteUser.Role.Name;
                result = Session["UserRoleName"].ToString();
            }
            return Json(result);
        }

        public ActionResult Create()
        {
            List<Role> Roles = db.Roles.ToList();
            ViewBag.RoleID = new SelectList(Roles, "Id", "Name");
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            else if (Session["UserRoleName"] != null && Session["UserRoleName"].ToString() != "Admin")
                return RedirectToAction("Login", "Users");
            else
                return View();
        }
        [HttpPost]
        public ActionResult Create(UserViewModel formData)
        {
            string result = "fail";

            try
            {
                // create a new model object
                User newUser = new User();
                // map properted of the viewModel to the model
                newUser.Name = formData.Name;
                newUser.Email = formData.Email;
                newUser.Password = formData.Password;
                newUser.RoleID = formData.RoleID;

                db.Users.Add(newUser);
                db.SaveChanges();
                result = "Success";
            }
            catch (Exception ex)
            {

                result = ex.Message;
            }
            return Json(result);
        }
        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Login");
        }

        public ActionResult Signin()
        {
            return View();
        }
        public ActionResult AAfterbuy()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
      public ActionResult Ch1Lessons()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
      public ActionResult videosch1l1()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videoch1l1()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
       public ActionResult videosch1L2()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videoch1L2()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
       public ActionResult videosch1l3()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videosch1l4()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videoch1l4()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videosch1l5()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videoch1l5()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videosch1l6()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videosch1l7()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
      public ActionResult videoch1l7()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videosch1l8()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
     public ActionResult videosch1l9()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
     public ActionResult VIDEOSCH1L10()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
     public ActionResult videosch1l11()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videosch1l12()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videosch1l13()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
     public ActionResult videoch1l13()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
     
         public ActionResult videosch1l14()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videoch1l14()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videosch1l15()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
      public ActionResult videoch1l15()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }





        public ActionResult Ch2Lessons()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        } 
        public ActionResult videosch2l1()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videoch2l1()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videosch2L2()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videoch2L2()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videosch2l3()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videoch2l3()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videooch2l3()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videosch2l4()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videoch2l4()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videooch2l4()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videosch2l5()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }public ActionResult videoch2l5()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videooch2l5()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videosch2l6()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videoch2l6()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videooch2l6()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videosch2l7()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videoch2l7()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videooch2l7()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videosch2l8()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videoch2l8()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videooch2l8()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videosch2l9()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videoch2l9()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videooch2l9()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }


        public ActionResult Ch3Lessons()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        } 
        


        public ActionResult Ch4Lessons()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        } 
        

        public ActionResult Ch5Lessons()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        } 


        public ActionResult Ch6Lessons()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }





        public ActionResult Ch7Lessons()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");

            return View();
        }
        public ActionResult videosch7l1()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");

            return View();
        }
        public ActionResult videoch7l1()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videosch7L2()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videoch7L2()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videosch7l3()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        } 
        public ActionResult videoch7l3()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videosch7l4()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videoch7l4()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videosch7l5()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videoch7l5()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videosch7l6()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videoch7l6()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videosch7l7()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videoch7l7()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        } 
        public ActionResult videoOch7l7()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videosch7l8()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videoch7l8()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
         public ActionResult videosch7l9()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
         public ActionResult videoch7l9()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
         public ActionResult videooch7l9()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }

        public ActionResult VIDEOSch7L10()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult VIDEOch7L10()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videosch7l11()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videoch7l11()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videosch7l12()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videoch7l12()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videosch7l13()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videoch7l13()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        } 
        public ActionResult videooch7l13()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videoooch7l13()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }

        public ActionResult videosch7l14()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videoch7l14()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videosch7l15()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videoch7l15()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        } 
        public ActionResult videosch7l16()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        }
        public ActionResult videoch7l16()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        } public ActionResult videosch7l17()
        {
            if (Session["UserName"] == null)
                return RedirectToAction("Login", "Users");
            return View();
        } 


    }
}


