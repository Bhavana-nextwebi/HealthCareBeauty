using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Our_Story : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ToString());
    public string strStory = "", strImg = "", strImgM = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["id"] != null)
                {
                    GetDetails();
                }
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
            string query = "Select * from Add_Story where id=@Id";
            SqlCommand cmd = new SqlCommand(query, conGV);
            cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = Request.QueryString["id"];
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                if(Convert.ToString(dt.Rows[0]["Image"]) != "")
                {
                    strImg = Convert.ToString(dt.Rows[0]["Image"]);
                }
                else
                {
                    strImg = "images/bb/bb1.jpg";
                }
                if (Convert.ToString(dt.Rows[0]["Thumb_Img"]) != "")
                {
                    strImgM = Convert.ToString(dt.Rows[0]["Thumb_Img"]);
                }
                else
                {
                    strImgM = "images/bb/bb1.jpg";
                }              
                strStory = Convert.ToString(dt.Rows[0]["Description"]);
            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "GetDetails", ex.Message);
        }
    }
}