using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class contact_us : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        try
        {
            if ((Session["captchanum"].ToString() == txtCaptcha.Text))
            {
                //SqlCommand cmd1 = new SqlCommand("Insert into ContactUs (UserName,EmailId,PhoneNo,Comments,AddedOn,AddedIp) values(@UName,@Email,@Contact,@Msg,@AddedOn,@AddedIp)", conGV);  
                SqlCommand cmd1 = new SqlCommand("Insert into ContactUs (Area,Country,FollowedBy,RecallTime,UserName,PhoneNo,EmailId,Subjects,City,Comments,SourcePage,AddedOn, AddedIp,Status,ESource,AddedBy,RecallDate,EnquiredOn) values(@Area,@Country,@FollowedBy,@RecallTime,@UserName,@PhoneNo,@EmailId,@Subjects,@City,@Comments,@SourcePage,@AddedOn, @AddedIp,@Status,@ESource,@AddedBy,@RecallDate,@EnquiredOn)", conGV);
                cmd1.Parameters.AddWithValue("@UserName", SqlDbType.VarChar).Value = txtName.Text;
                cmd1.Parameters.AddWithValue("@EmailId", SqlDbType.VarChar).Value = txtEmail.Text;
                cmd1.Parameters.AddWithValue("@PhoneNo", SqlDbType.VarChar).Value = txtPhone.Text;
                cmd1.Parameters.AddWithValue("@Comments", SqlDbType.VarChar).Value = txtMessage.Text;
                cmd1.Parameters.AddWithValue("@AddedOn", SqlDbType.VarChar).Value = CommonClass.ISTINIDAtime();
                cmd1.Parameters.AddWithValue("@EnquiredOn", SqlDbType.VarChar).Value = CommonClass.ISTINIDAtime();
                cmd1.Parameters.AddWithValue("@AddedIp", SqlDbType.VarChar).Value = CommonClass.IPAddress();
                cmd1.Parameters.AddWithValue("@Subjects", SqlDbType.NVarChar).Value = "";
                cmd1.Parameters.AddWithValue("@SourcePage", SqlDbType.NVarChar).Value = Request.Url.ToString();
                cmd1.Parameters.AddWithValue("@RecallDate", SqlDbType.NVarChar).Value = "";
                cmd1.Parameters.AddWithValue("@Area", SqlDbType.NVarChar).Value = "";
                cmd1.Parameters.AddWithValue("@Country", SqlDbType.NVarChar).Value = "";
                cmd1.Parameters.AddWithValue("@FollowedBy", SqlDbType.NVarChar).Value = "";
                cmd1.Parameters.AddWithValue("@RecallTime", SqlDbType.NVarChar).Value = "";
                cmd1.Parameters.AddWithValue("@City", SqlDbType.NVarChar).Value = "";
                cmd1.Parameters.AddWithValue("@ESource", SqlDbType.NVarChar).Value = "";
                cmd1.Parameters.AddWithValue("@AddedBy", SqlDbType.NVarChar).Value = "";
                cmd1.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = "Active";
                conGV.Open();
                int exec = cmd1.ExecuteNonQuery();
                conGV.Close();
                if (exec > 0)
                {
                    CommonClass.SendContact(txtName.Text, txtEmail.Text, txtPhone.Text, txtMessage.Text);
                    txtName.Text = txtEmail.Text = txtPhone.Text = txtMessage.Text = "";
                    lblStatus.ForeColor = System.Drawing.Color.Green;
                    lblStatus.Text = "Thank you ! Your message posted successfully.";
                }
                else
                {
                    lblStatus.ForeColor = System.Drawing.Color.Red;
                    lblStatus.Text = "There is some problem now. Please try after some time";
                }
            }
            else
            {
                lblStatus.ForeColor = System.Drawing.Color.Red;
                lblStatus.Text = "Invalid Captcha";
            }
        }
        catch (Exception ex)
        {
            lblStatus.ForeColor = System.Drawing.Color.Red;
            lblStatus.Text = "There is some problem now. Please try after some time";
        }
    }
   
    void FillCapctha()
    {
        try
        {
            Image1.ImageUrl = "capcha.aspx?" + DateTime.Now.Ticks.ToString();
        }
        catch
        {
            throw;
        }
    }

    protected void ImageButton1_Click1(object sender, ImageClickEventArgs e)
    {
        FillCapctha();
    }
}