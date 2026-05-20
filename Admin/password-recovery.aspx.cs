using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_password_recovery : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            if (Page.IsValid)
            {
                string logins = CreateUser.ResetPassword(conGV, txtEmail.Text.Trim());
                if (logins != "")
                {
                    string r_id = Guid.NewGuid().ToString();

                    int reset = CreateUser.SetRestId(conGV, logins, r_id);
                    Emails.SendPasswordRestLink(logins, txtEmail.Text.Trim(), ConfigurationManager.AppSettings["domain"] + "/reset-password.aspx?r=" + r_id);

                    if (reset >= 1)
                    {
                        lblStatus.Text = "Password reset link has been sent to your email address";
                        lblStatus.Attributes.Add("class", "alert alert-success");
                    }
                    else
                    {
                        lblStatus.Text = "There is some problem now. Please try after some time";
                        lblStatus.Attributes.Add("class", "alert alert-danger");
                    }
                }
                else
                {
                    lblStatus.Text = "Entered email is not registered";
                    lblStatus.Attributes.Add("class", "alert alert-danger");
                }
            }
        }
        catch (Exception ex)
        {
            lblStatus.Text = "There is some problem now. Please try after some time";
            lblStatus.Attributes.Add("class", "alert alert-danger");
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnLogin_Click", ex.Message);
        }
    }
}