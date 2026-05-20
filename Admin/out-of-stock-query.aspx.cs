using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_out_of_stock_query : System.Web.UI.Page
{
    public string strAllRow = "";
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ToString());
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            GetAllCustomer();
        }
    }

    public void GetAllCustomer()
    {
        try
        {
            List<OutOfStockEnq> enqs = OutOfStockEnq.BindAllRequests(conGV);
            if (enqs.Count > 0)
            {
                int i = 0;
                foreach (OutOfStockEnq enq in enqs)
                {
                    strAllRow += @"<tr id='tr_" + enq.Id + "'><td>" + (i + 1) + "</td> <td class='dview' id='td_" + enq.Id + "'>" + enq.UserName + "</td><td>" + enq.Mobile + "</td><td>" + enq.SUrl + "</td><td>" + enq.AddedOn.ToString("dd/MMM/yyyy") + "</td><td><a href='javascript:void(0);' class='bs-tooltip deleteItem warning confirm' data-id='" + enq.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Delete'>
<svg xmlns='http://www.w3.org/2000/svg' width='18' height='18' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-trash-2'><polyline points='3 6 5 6 21 6'></polyline><path d='M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2'></path><line x1='10' y1='11' x2='10' y2='17'></line><line x1='14' y1='11' x2='14' y2='17'></line></svg></a>
</td> </tr>";
                    i++;
                }
            }
            else
            {

            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "GetAllCustomer", ex.Message);
        }
    }

    [WebMethod(EnableSession = true)]
    public static string Delete(string id)
    {
        string x = "";
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ToString()); 
            if (CreateUser.CheckAccess(conGV, "out-of-stock-query.aspx", "Delete", HttpContext.Current.Request.Cookies["hcb_ec_id"].Value))
            {
                int exec = OutOfStockEnq.DeleteOutOfStockEnq(conGV, id);
                if (exec > 0)
                {
                    x = "Success";
                }
                else
                {
                    x = "W";
                }
            }
            else
            {
                x = "Permission";
            } 
        }
        catch (Exception ex)
        {
            x = "W";
            CommonClass.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "Delete", ex.Message);
        }
        return x;
    }
}