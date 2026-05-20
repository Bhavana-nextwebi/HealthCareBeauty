using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class popup1 : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strStatus = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["id"] != null)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand("select * from Orders where UserGuid=@UserGuid", conGV);
            cmd.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = Request.QueryString["id"];
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                SqlCommand cm = new SqlCommand("update Orders set Status='UnSubscribe' where UserGuid=@UserGuid", conGV);
                cm.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = Request.QueryString["id"];
                conGV.Open();
                int res = cm.ExecuteNonQuery();
                conGV.Close();
                if (res > 0)
                {
                    Session.Abandon();
                    Session.Clear();
                    Response.Cookies["user_guid"].Expires = DateTime.Now.AddDays(-5);
                    strStatus = "Your email address has been successfully un-subscribed.Your email address " + dt.Rows[0]["Email"] + " has been opted out of receiving the following email.";
                }
            }
        }
    }
}