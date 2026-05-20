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
                GetDetails();
            }
            else
            {
                Response.Redirect("/login.aspx");
            }
        }
    }

    public void GetDetails()
    {
        try
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand("select * from User_Details where User_Guid=@user_guid", conGV);
            cmd.Parameters.AddWithValue("@user_guid", SqlDbType.NVarChar).Value = Convert.ToString(Request.Cookies["hc_i"].Value);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                txtName.Text = Convert.ToString(dt.Rows[0]["Name"]);
                txtEmail.Text = Convert.ToString(dt.Rows[0]["Email"]);
                txtCno.Text = Convert.ToString(dt.Rows[0]["Contact"]);
                txtFlat.Text = Convert.ToString(dt.Rows[0]["HouseNo"]);
                txtLandmark.Text = Convert.ToString(dt.Rows[0]["Landmark"]);
                txtLocality.Text = Convert.ToString(dt.Rows[0]["Locality"]);
                txtPincode.Text = Convert.ToString(dt.Rows[0]["Pincode"]);
                txtCity.Text = Convert.ToString(dt.Rows[0]["City"]);
                txtDOB.Text = Convert.ToString(dt.Rows[0]["DOB"]);
            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "GetDetails", ex.Message);
        }
    }

    protected void btnSub_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            SqlCommand cm = new SqlCommand("update User_Details set Name=@Name,Email=@Email,Contact=@Contact,HouseNo=@HouseNo,Landmark=@Landmark,Locality=@Locality,Pincode=@Pincode,City=@City,DOB=@DOB where User_Guid=@User_Guid", conGV);
            cm.Parameters.AddWithValue("@User_Guid", SqlDbType.NVarChar).Value = Request.Cookies["hc_i"].Value.ToString();
            cm.Parameters.AddWithValue("@Name", SqlDbType.NVarChar).Value = txtName.Text;
            cm.Parameters.AddWithValue("@Email", SqlDbType.NVarChar).Value = txtEmail.Text;
            cm.Parameters.AddWithValue("@Contact", SqlDbType.NVarChar).Value = txtCno.Text;
            cm.Parameters.AddWithValue("@HouseNo", SqlDbType.NVarChar).Value = txtFlat.Text;
            cm.Parameters.AddWithValue("@Landmark", SqlDbType.NVarChar).Value = txtLandmark.Text;
            cm.Parameters.AddWithValue("@Locality", SqlDbType.NVarChar).Value = txtLocality.Text;
            cm.Parameters.AddWithValue("@Pincode", SqlDbType.NVarChar).Value = txtPincode.Text;
            cm.Parameters.AddWithValue("@City", SqlDbType.NVarChar).Value = txtCity.Text;
            cm.Parameters.AddWithValue("@DOB", SqlDbType.NVarChar).Value = txtDOB.Text;
            conGV.Open();
            int res = cm.ExecuteNonQuery();
            conGV.Close();
            if (res > 0)
            {
                lblStatus.Text = "Updated Successfully....";
                lblStatus.Attributes.Add("class", "alert alert-success");
            }
            else
            {
                lblStatus.Text = "There Is Some Error Some Error Please Try After Sometime..";
                lblStatus.Attributes.Add("class", "alert alert-danger");
            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "btnSub_Click", ex.Message);
        }
    }

    //protected void btnChange_Click(object sender, EventArgs e)
    //{
    //    Label1.Visible = true;
    //    try
    //    {
    //        SqlCommand cm = new SqlCommand("update User_Details set Password=@Password where User_Guid=@User_Guid", conGV);
    //        cm.Parameters.AddWithValue("@User_Guid", SqlDbType.NVarChar).Value = Request.Cookies["user_guid"].Value.ToString();
    //        cm.Parameters.AddWithValue("@Password", SqlDbType.NVarChar).Value = txtPswd.Text;
    //        conGV.Open();
    //        int res = cm.ExecuteNonQuery();
    //        conGV.Close();
    //        if (res > 0)
    //        {
    //            Label1.Text = "Password Changed Successfully....";
    //            Label1.Attributes.Add("class", "alert alert-success");
    //        }
    //        else
    //        {
    //            Label1.Text = "There Is Some Error Some Error Please Try After Sometime..";
    //            Label1.Attributes.Add("class", "alert alert-danger");
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        CommonClass.CaptureException(Request.Url.PathAndQuery, "btnChange_Click", ex.Message);
    //    }
    //}

    protected void LogOutBtn_Click(object sender, EventArgs e)
    {
        if (Request.Cookies["hc_i"] != null)
        {
            Response.Cookies["hc_i"].Expires = DateTime.Now.AddYears(-2);
            Response.Redirect("/login.aspx");
        }
    }
}