using MVC_SP.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace MVC_SP.DAL
{
    public class StudentDAL
    {
        private SqlConnection _oSqlConnection;
        private SqlCommand _oSqlCommand;
        public StudentDAL()
        {
            _oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["UniversityConnectionString"].ConnectionString);
            _oSqlCommand = new SqlCommand();
        }
        public void Save(Student ostudent)
        {
            _oSqlConnection.Open();
            _oSqlCommand = new SqlCommand("SP_Student", _oSqlConnection);
            _oSqlCommand.CommandType = CommandType.StoredProcedure;
            _oSqlCommand.Parameters.AddWithValue("@Name", ostudent.Name);
            _oSqlCommand.Parameters.AddWithValue("@Role", ostudent.Role);
            _oSqlCommand.ExecuteNonQuery();
            _oSqlConnection.Close();
        }
    }
}