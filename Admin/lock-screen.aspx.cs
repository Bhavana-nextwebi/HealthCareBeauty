using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_lock_screen : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strUserName = "", strImage = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.Cookies["hcb_ec_lid"] == null)
        {
            Response.Redirect("Default.aspx");
        }
        else
        {
            var user1 = CreateUser.GetLoggedUserName(conGV, Request.Cookies["hcb_ec_lid"].Value);
            strUserName = user1 != null ? user1 : "";
        }
    }

    public void LockId()
    {
        if (Request.Cookies["hcb_ec_lid"] != null)
        {
            Response.Cookies["hcb_ec_lid"].Expires = TimeStamps.UTCTime().AddDays(-5);
        }
    }

    protected void btnUnlock_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            if (Page.IsValid)
            {
                string uid = Request.Cookies["hcb_ec_lid"].Value;
                CreateUser inputs = new CreateUser();
                inputs.UserId = CreateUser.GetLoggedUserId(conGV, uid);
                inputs.Password = CommonModel.Encrypt(txtPassword.Text.Trim());
                CreateUser logins = CreateUser.Login(conGV, inputs);
                if (logins.UserGuid != null)
                {
                    LockId();
                    HttpCookie cookie = new HttpCookie("hcb_ec_id");
                    cookie.Value = logins.UserGuid;
                    cookie.Expires = TimeStamps.UTCTime().AddDays(15);
                    CreateUser.UpdateLastLoginTime(conGV, uid);
                    Response.Cookies.Add(cookie);
                    lblStatus.Text = "Login success";
                    lblStatus.Attributes.Add("class", "alert alert-success");
                    switch (logins.UserRole.ToLower())
                    {
                        case "admin":
                            Response.Redirect("dashboard.aspx");
                            break;
                        case "user":
                            Response.Redirect("user-dashboard.aspx");
                            break;
                        default:
                            Response.Redirect("user-dashboard.aspx");
                            break;
                    }
                }
                else
                {
                    lblStatus.Text = "User-Id or Password incorrect";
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