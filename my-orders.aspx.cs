using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class my_orders : System.Web.UI.Page
{
    SqlConnection conPower = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strorders = "";
    protected void Page_Load(object sender, EventArgs e)
    {

        if (!IsPostBack)
        {
            if (Request.Cookies["hc_i"] != null)
            {
                BindDetails();
            }
            else
            {
                Response.Redirect("login.aspx");
            }
        }
    }

    public void BindDetails()
    {
        try
        {
            int i = 1;
            string date = "", rec = "", sts = "";
            string query = "select * from orders where UserGuid=@UserGuid order by id desc";
            if (txtSearch.Text != "")
            {
                query = "select * from orders where UserGuid=@UserGuid and BookingNo=@BookingNo order by id desc";
            }
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand(query, conPower);
            cmd.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = Request.Cookies["hc_i"].Value;
            cmd.Parameters.AddWithValue("@BookingNo", SqlDbType.NVarChar).Value = txtSearch.Text;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    if (Convert.ToString(dr["BookingStatus"]) != "")
                    {
                        rec = "<a href='view-order.aspx?id=" + dr["OrderId"] + "' target='_blank' id='" + dr["OrderId"] + "' class='btn btn-warning btn-sm'><i class='fa fa-file-text-o'></i></a>";
                    }
                    if (dr["BookingStatus"].ToString() == "Delivered")
                    {
                        sts = "<span class='btn btn-success btn-sm'>Success</span>";
                    }
                    else
                    {
                        sts = "<span class='btn btn-warning btn-sm'>"+ dr["BookingStatus"].ToString() + @"</span>";
                    }

                    strorders += @"<tr><td>" + i + @"</td>
                                      <td>" + dr["BookingNo"] + @"</td>
                                      <td>" + dr["PaymentMode"] + @"</td>
                                      <td>" + dr["AddedOn"] + @"</td>
                                      <td>" + dr["TotalPrice"] + @"</td>
                                    <td>" + sts + @"</td>
                                    <td>" + rec + @"</td>
                                </tr>";
                    i++;
                }
            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "BindDetails", ex.Message);
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        BindDetails();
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