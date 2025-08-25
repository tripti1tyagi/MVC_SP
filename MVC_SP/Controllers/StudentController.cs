using MVC_SP.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;

namespace MVC_SP.Controllers
{
    public class StudentController : Controller
    {
        // GET: Student
        public ActionResult View_Students()
        {
            List<Student> oStudents = new List<Student>();
            
            return View(oStudents);
        }
        [HttpPost]
        public JsonResult Save(Student ostudent)
        {
            ostudent.Save(ostudent);
            JavaScriptSerializer serializer = new JavaScriptSerializer(); 
            String json = serializer.Serialize(ostudent);
            return Json(json, JsonRequestBehavior.AllowGet);
        }
    }
}