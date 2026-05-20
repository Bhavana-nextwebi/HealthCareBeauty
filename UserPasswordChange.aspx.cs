using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class my_account : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ToString());
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request.Cookies["hc_i"] != null)
            {
                
            }
            else
            {
                Response.Redirect("login.aspx");
            }
        }
    }

    protected void btnChange_Click(object sender, EventArgs e)
    {
        Label1.Visible = true;
        try
        {
            SqlCommand cm = new SqlCommand("update User_Details set Pwd=@Password where User_Guid=@User_Guid", conGV);
            cm.Parameters.AddWithValue("@User_Guid", SqlDbType.NVarChar).Value = Request.Cookies["hc_i"].Value.ToString();
            cm.Parameters.AddWithValue("@Password", SqlDbType.NVarChar).Value =CommonModel.Encrypt(txtPswd.Text);
            conGV.Open();
            int res = cm.ExecuteNonQuery();
            conGV.Close();
            if (res > 0)
            {
                Label1.Text = "Password Changed Successfully....";
                Label1.Attributes.Add("class", "alert alert-success");
            }
            else
            {
                Label1.Text = "There Is Some Error Some Error Please Try After Sometime..";
                Label1.Attributes.Add("class", "alert alert-danger");
            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "btnChange_Click", ex.Message);
        }
    }

    protected void LogOutBtn_Click(object sender, EventArgs e)
    {
        if (Request.Cookies["hc_i"] != null)
        {
            Response.Cookies["hc_i"].Expires = DateTime.Now.AddYears(-2);
            Response.Redirect("/login.aspx");
        }
    }
}