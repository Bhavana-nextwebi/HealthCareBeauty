using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Verify_Email : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ToString());
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["id"] != null)
                    GetDetails();
            }
        }
        catch (Exception ex)
        {

        }
    }

    public void GetDetails()
    {
        try
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand("select * from User_Details where User_guid='" + Request.QueryString["id"] + "'", conGV);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                SqlCommand cm = new SqlCommand("Update User_Details set Email_Status='Verified' where User_guid='" + Request.QueryString["id"] + "'", conGV);
                conGV.Open();
                cm.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "GetDetails()", ex.Message);
        }
    }
}