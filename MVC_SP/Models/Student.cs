using MVC_SP.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MVC_SP.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Role { get; set; } = "";

        public void Save(Student ostudent)
        {
            StudentDAL oStudentDAL = new StudentDAL();
            oStudentDAL.Save(ostudent);
        }
    }
}