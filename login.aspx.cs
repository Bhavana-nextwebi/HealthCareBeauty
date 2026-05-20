using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Mail;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class login : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ToString());
    protected void Page_Load(object sender, EventArgs e)
    {
        Page.MetaDescription = "Unlock a world of wellness with HealthcareBeauty. Your gateway to personalized beauty solutions. Log in for a radiant you!";
        if (Request.Cookies["hc_i"] != null)
        {
            Response.Redirect("my-account.aspx");
        }
        this.Form.DefaultButton = this.btnLogin.UniqueID;
    }

    protected void btnForget_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand("select * from User_Details where Email=@Email and Status='Verified'", conGV);
            cmd.Parameters.AddWithValue("@Email", SqlDbType.NVarChar).Value = txtEmailF.Text;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                CommonClass.SendEmailLog(dt.Rows[0]["User_Guid"].ToString(), txtEmailF.Text, Convert.ToString(dt.Rows[0]["Name"]));
                lblStatus.Text = "Reset Link Has sent to your mail id please reset your password.....";
                lblStatus.Attributes.Add("class", "alert alert-success");
            }
            else
            {
                lblStatus.Text = "Sorry Your Email is not registered....";
                lblStatus.Attributes.Add("class", "alert alert-danger");
            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "btnForget_Click", ex.Message);
        }
    }



    protected void btnLogin_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            DataTable dt = new DataTable();
          //  SqlCommand cmd = new SqlCommand("select * from User_Details where Email='" + txtEmailL.Text.Trim() + "' and Pwd=HASHBYTES('SHA2_512','" + txtPwdL.Text + "')  and Status='Verified' and Email_Status='Verified' ", conGV);
            SqlCommand cmd = new SqlCommand("select * from User_Details where Email=@Email and Pwd=@Pwd  and Status='Verified' and Email_Status='Verified' ", conGV);
            cmd.Parameters.AddWithValue("@Email", SqlDbType.NVarChar).Value = txtEmailL.Text;
            cmd.Parameters.AddWithValue("@Pwd", SqlDbType.NVarChar).Value = CommonModel.Encrypt(txtPwdL.Text);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                if (Convert.ToString(dt.Rows[0]["Status"]) == "Verified")
                {
                    string uid = HttpContext.Current.Request.Cookies["hc_v"].Value;
                    CartDetails.UpdateCartAfterLogin(conGV, uid, Convert.ToString(dt.Rows[0]["User_Guid"]));
                    HttpCookie cookie = new HttpCookie("hc_i");
                    cookie.Value = Convert.ToString(dt.Rows[0]["User_Guid"]);
                    cookie.Expires = DateTime.Now.AddYears(1);
                    Response.Cookies.Add(cookie);
                    if (Request.QueryString["c"] == "checkout")
                    {
                        Response.Redirect("checkout.aspx");
                    }
                    else
                    {
                        Response.Redirect("my-account.aspx");
                    } 
                }
                else
                {
                    lblStatus.Text = "Invalid User account";
                    lblStatus.Attributes.Add("class", "alert alert-danger");
                } 
            }
            else
            {
                lblStatus.Text = "Invalid User Id Or Password";
                lblStatus.Attributes.Add("class", "alert alert-danger");
            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "btnLogin_Click", ex.Message);
        }
    }
}