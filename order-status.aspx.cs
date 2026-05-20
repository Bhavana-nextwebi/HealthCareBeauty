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
    public string strStatus = "", strStatusM = "";
    public string strTransId = "", strTotal = "", strShip = "", strTax = "", strCC = "", stritemList = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["o"] != "")
        {
            strStatus = Request.QueryString["o"];

            string OrderGuid = GetOrderId(strStatus);
            if (!string.IsNullOrEmpty(OrderGuid))
            {
                var report = CustomerOrder.GetAllOrdersWithCustDetails(conGV, OrderGuid).FirstOrDefault();
                if (report != null)
                {
                    strTransId = (string.IsNullOrEmpty(report.PaymentId)) ? "" : report.PaymentId;
                    strTotal = report.TotalPrice;
                    strShip = report.ShipAmt;
                    strTax = report.Tax;
                    strCC = (string.IsNullOrEmpty(report.Coupon)) ? "" : report.Coupon;


                    List<OrderDetails> list = OrderDetails.GetAllOrdersDetailsByOrderId(conGV, OrderGuid);
                    int i = 1;
                    foreach (OrderDetails detail in list)
                    {

                        stritemList += @"{
                            item_id: ""SKU_" + detail.ProductId + @""",
                            item_name: """ + detail.ProductName + @""",
                            affiliation: ""Google Merchandise Store"",
                            index: 0,
                            price:" + detail.Price + @",
                            quantity: " + detail.Quantity + @"
                        }" + ((list.Count == i) ? "" : ",");
                        i++;

                    }


                }
            }



        }
        else
        {

        }
    }

    private string GetOrderId(string id)
    {
        string x = "";
        try
        {

            string query = "Select top 1 OrderId from Orders where BookingNo=@id";
            SqlCommand cmd = new SqlCommand(query, conGV);
            cmd.Parameters.AddWithValue("@id", SqlDbType.NVarChar).Value = id;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                x = dt.Rows[0]["OrderId"].ToString();
            }

        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "GetOrderId", ex.Message);
        }
        return x;
    }
}