using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_vita_glow_cream_request : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strAllRequests = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        GetAllVitaGlowRequests();
    }
    public void GetAllVitaGlowRequests()
    {
        try
        {
            strAllRequests = "";
            SqlCommand cm = new SqlCommand("select*from vitegloqreq order by try_convert(datetime,AddedOn) desc", conGV);
            SqlDataAdapter sda = new SqlDataAdapter(cm);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                for (var i = 0; i < dt.Rows.Count; i++)
                {
                    strAllRequests += @"<tr>
                                            <td>" + (i + 1) + @"</td>   
                                            <td>" + Convert.ToString(dt.Rows[i]["Uname"]) + @"</td>
                                            <td>" + Convert.ToString(dt.Rows[i]["Mobile"]) + @"</td>
                                            <td>" + Convert.ToString(dt.Rows[i]["ProductName"]) + @"</td>
                                            <td>" + Convert.ToString(dt.Rows[i]["City"]) + @"</td>
                                            <td>" + Convert.ToString(dt.Rows[i]["ReqUrl"]) + @"</td>
                                            <td><a href='javascript:void();' class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Ip Address : " + Convert.ToString(dt.Rows[i]["AddedIp"]) + @"'>" + Convert.ToDateTime(dt.Rows[i]["AddedOn"]).ToString("dd MMM yyyy hh:mm tt") + @"</a></td>  
                                            </tr>";
                }
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllVitaGlowRequests", ex.Message);
        }
    }
}