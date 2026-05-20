using NLog.Fluent;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Default : System.Web.UI.Page
{

    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.Cookies["hcb_ec_id"] != null)
        {
            string role = CreateUser.CheckUserRole(conGV, Request.Cookies["hcb_ec_id"].Value);
            if (role.ToLower() == "admin")
                Response.Redirect("dashboard.aspx");
            else
                Response.Redirect("user-dashboard.aspx");

        }
        else
        {
            if (Request.Cookies["hcb_ec_lid"] != null)
            {
                Response.Redirect("lock-screen.aspx");
            }
        }
    }

    public void LockId()
    {
        if (Request.Cookies["hcb_ec_lid"] != null)
        {
            Response.Cookies["hcb_ec_lid"].Expires = TimeStamps.UTCTime().AddDays(-5);
        }
    }

    protected void btnLogin_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            if (Page.IsValid)
            {
                CreateUser inputs = new CreateUser();
                inputs.UserId = txtUserName.Text.Trim();
                inputs.Password = CommonModel.Encrypt(txtPassword.Text.Trim());
                CreateUser logins = CreateUser.Login(conGV, inputs);
                if (logins.UserGuid != null)
                {
                    if (logins.Status == "Blocked")
                    {
                        lblStatus.Text = "User-Id is temporarily blocked by admin. Please contact to Admin ";
                        lblStatus.Attributes.Add("class", "alert alert-danger");
                    }
                    else if (logins.Status == "Active")
                    {
                        LockId();
                        HttpCookie cookie = new HttpCookie("hcb_ec_id");
                        cookie.Value = logins.UserGuid;

                        //this cookie is to validate password key
                        HttpCookie cookie_pass_key = new HttpCookie("hcb_ec_pkv");
                        cookie_pass_key.Value = logins.PassKey;
                        if (chkLogKeep.Checked == true)
                        {
                            cookie.Expires = TimeStamps.UTCTime().AddDays(15);
                            cookie_pass_key.Expires = TimeStamps.UTCTime().AddDays(15);
                        }
                        else
                        {
                            cookie.Expires = TimeStamps.UTCTime().AddDays(1);
                            cookie_pass_key.Expires = TimeStamps.UTCTime().AddDays(1);
                        }
                        CreateUser.UpdateLastLoginTime(conGV, logins.UserGuid);
                        Response.Cookies.Add(cookie);
                        Response.Cookies.Add(cookie_pass_key);

                        lblStatus.Text = "Login success";
                        lblStatus.Attributes.Add("class", "alert alert-success");



                        switch (logins.UserRole.ToLower())
                        {
                            case "admin":
                                Response.Redirect("dashboard.aspx");
                                break;
                            //case "user":
                            //    Response.Redirect("user-dashboard.aspx");
                            //    break;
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