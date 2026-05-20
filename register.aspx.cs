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

public partial class register : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ToString());
    public string stgid = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        Page.MetaDescription = "Unlock a healthier, more beautiful you! Register now for exclusive access to Healthcarebeauty. Your journey to wellness begins here. Join us today!";
         stgid = Guid.NewGuid().ToString();
    }

    protected void btnRegister_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand("select * from User_Details where Email=@Email and Status='Verified' and Email_Status='Verified'", conGV);
            cmd.Parameters.AddWithValue("@Email", SqlDbType.NVarChar).Value = txtEmailR.Text;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                lblStatus.Text = "Email Id is already registered";
                lblStatus.Attributes.Add("class", "alert alert-danger");
            }
            else
            {
                Random rnd = new Random();
                int otp = rnd.Next(1000, 9999);
                
               // SqlCommand cm = new SqlCommand("insert into User_Details(User_Guid,Name,Email,Contact,Pwd,Status,OTP,Email_Status,DOB,AddedOn,AddedIP) values(@User_Guid,@Name,@Email,@Contact,HASHBYTES('SHA2_512',@Password),@Status,@OTP,@Email_Status,@DOB,@AddedOn,@AddedIP)", conGV);
                SqlCommand cm = new SqlCommand("insert into User_Details(User_Guid,Name,Email,Contact,Pwd,Status,OTP,Email_Status,DOB,AddedOn,AddedIP) values(@User_Guid,@Name,@Email,@Contact,@Password,@Status,@OTP,@Email_Status,@DOB,@AddedOn,@AddedIP)", conGV);
                cm.Parameters.AddWithValue("@User_Guid", SqlDbType.NVarChar).Value = stgid;
                cm.Parameters.AddWithValue("@Name", SqlDbType.NVarChar).Value = txtNameR.Text;
                cm.Parameters.AddWithValue("@Email", SqlDbType.NVarChar).Value = txtEmailR.Text;
                cm.Parameters.AddWithValue("@Contact", SqlDbType.NVarChar).Value = txtCnoR.Text;
                cm.Parameters.AddWithValue("@Password", SqlDbType.NVarChar).Value =CommonModel.Encrypt(txtPwdR.Text);
                cm.Parameters.AddWithValue("@DOB", SqlDbType.NVarChar).Value = "";
                cm.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = "UnVerify";
                cm.Parameters.AddWithValue("@Email_Status", SqlDbType.NVarChar).Value = "Verified";
                cm.Parameters.AddWithValue("@OTP", SqlDbType.NVarChar).Value = otp;
                cm.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = CommonClass.ISTINIDAtime();
                cm.Parameters.AddWithValue("@AddedIP", SqlDbType.NVarChar).Value = CommonClass.IPAddress();
                conGV.Open();
                int res = cm.ExecuteNonQuery();
                conGV.Close();
                if (res > 0)
                {
                    //HttpCookie cookie = new HttpCookie("user_guid");
                    //cookie.Value = stgid;
                    //cookie.Expires = DateTime.Now.AddYears(1);
                    //Response.Cookies.Add(cookie);
                    //Session["user_guid"] = stgid;
                    //lblStatus.Text = "Registration is Successfull....";
                    //lblStatus.Attributes.Add("class", "alert alert-success");
                   CommonClass.SendEmailOtp(stgid,txtEmailR.Text,txtNameR.Text, otp.ToString());
                    CommonClass.sendOTP(txtCnoR.Text, otp.ToString());
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "none", "<script>$(document).ready(function () { $('#otpModal').modal('show');  });</script>", false);
                    //Response.Redirect("my-account.aspx");
                   // txtNameR.Text = txtEmailR.Text = txtCnoR.Text = txtPwdR.Text = "";
                }
            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "btnRegister_Click", ex.Message);
        }
    }


    protected void txtEmailR_TextChanged(object sender, EventArgs e)
    {
        try
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand("select * from User_Details where Email=@Email and Status='Verified' and Email_Status='Verified'", conGV);
            cmd.Parameters.AddWithValue("@Email", SqlDbType.NVarChar).Value = txtEmailR.Text;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                lblStatus.Visible = true;
                lblStatus.Text = "Email Id is already registered";
                lblStatus.Attributes.Add("class", "alert alert-danger");
            }
            else
            {
                lblStatus.Visible = false;
                lblStatus.Text = "";
            }
        }
        catch (Exception ex)
        {

        }
    }

}