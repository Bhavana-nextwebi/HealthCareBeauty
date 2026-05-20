using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class popup1_iu : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strStatus = "", strStatusM = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["o"] != "")
        {
            strStatus = Request.QueryString["o"];
        }
        else
        {

        }
    }
}