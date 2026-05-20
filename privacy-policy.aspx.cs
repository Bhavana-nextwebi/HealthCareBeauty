using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class privacy_policy : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ToString());
    public string strDesc = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            Page.MetaDescription = "Discover our commitment to safeguarding your privacy at HealthcareBeauty. Explore our transparent Privacy Policy for a secure and trusted online experience.";
            if (!IsPostBack)
            {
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
            string query = "Select * from AddPrivacy";
            SqlCommand cmd = new SqlCommand(query, conGV);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
               strDesc = Convert.ToString(dt.Rows[0]["Description"]);
            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "GetDetails", ex.Message);
        }
    }
}