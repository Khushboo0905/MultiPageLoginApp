using System;
using System.Configuration;
using System.Data.SqlClient;

namespace MultiPageLoginApp
{
    public partial class Login : System.Web.UI.Page
    {
        SqlConnection con =
        new SqlConnection(
        ConfigurationManager.ConnectionStrings["DBConnection"].ConnectionString);

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string query =
            "SELECT COUNT(*) FROM Users WHERE Username=@Username AND Password=@Password";

            SqlCommand cmd =
            new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@Username",
            txtUsername.Text);

            cmd.Parameters.AddWithValue("@Password",
            txtPassword.Text);

            con.Open();

            int count =
            (int)cmd.ExecuteScalar();

            con.Close();

            if (count > 0)
            {
                Session["Username"] =
                txtUsername.Text;

                Response.Redirect("Home.aspx");
            }

            else
            {
                lblMessage.Text =
                "Invalid username or password";
            }
        }
    }
}