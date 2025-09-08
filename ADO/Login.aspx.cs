using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ADO
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            //lblduser.Text="Your name is "+txtUsername.Text;
            //lbldpwd.Text="Your Password is "+txtpass.Text;
            SqlConnection con = new SqlConnection
                ("Server=.;Database=NewStudentDB;Trusted_Connection=true");
            //("Data Source=LAPTOP-OPTB7RJV;Initial Catalog=NewStudentDB;Trusted_Connection=true");
            //Server=localhost\MSSQLSERVER06;Database=master;Trusted_Connection=True;
            con.Open();
            SqlCommand cmd = new SqlCommand("insert into Users values" +
                "('" + txtUsername.Text + "','" + txtpass.Text + "')", con);
            cmd.ExecuteNonQuery();
            txtUsername.Text = "";
            txtpass.Text = "";
            con.Close();
        }
    }
}