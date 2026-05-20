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
    SqlConnection ConCK = new SqlConnection(ConfigurationManager.ConnectionStrings["ConCK"].ToString());
    public string strDesc = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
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
            string query = "Select * from AddShipping";
            SqlCommand cmd = new SqlCommand(query, ConCK);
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