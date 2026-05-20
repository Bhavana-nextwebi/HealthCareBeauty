using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class view_order : System.Web.UI.Page
{
    SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ToString());
    public string strBookingId = "", strDate = "", strName = "", strtime = "", StrEmail = "", strContact = "", strPax = "", strPayStatus = "", strDis = "",
        strTotalAmt = "", strPackage = "", strBookDate = "", strsubtot = "", strshpamt = "", strTax = "";
    protected void Page_Load(object sender, EventArgs e)
    {

        if (Request.QueryString["id"] != null)
        {
            GetBookingDetails();
        }

    }
    public string GetPackage()
    {
        string x = "";
        try
        {
            string query = "select quantity ,bd.ProductName,bd.price as price,pr.SizeDesc from OrderDetails bd inner join ProductDetails pe on Convert(varchar,pe.id)=bd.productid inner join ProductPrices pr on Convert(varchar,pr.Id)=bd.PriceId where OrderId=@OrderId";
            SqlCommand cmd = new SqlCommand(query, Con);
            cmd.Parameters.AddWithValue("@OrderId", SqlDbType.NVarChar).Value = Request.QueryString["id"];
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    x += "<tr><td>" + dr["ProductName"] + "</td><td>" + dr["SizeDesc"] + "</td><td>" + dr["quantity"] + "</td><td>&#8377;" + dr["price"] + "</td><td>&#8377;" + Convert.ToInt32(dr["price"]) * Convert.ToInt32(dr["quantity"]) + "</td></tr>";
                }
            }

        }
        catch (Exception ex)
        {

        }
        return x;
    }
    public void GetBookingDetails()
    {
        try
        {
            decimal cgst = 0, sgst = 0;
            string query = "Select * from orders where OrderId=@OrderId order by id desc";
            SqlCommand cmd = new SqlCommand(query, Con);
            cmd.Parameters.AddWithValue("@OrderId", SqlDbType.NVarChar).Value = Request.QueryString["id"];
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                strBookingId = Convert.ToString(dt.Rows[0]["BookingNo"]);
                strDate = Convert.ToDateTime(Convert.ToString(dt.Rows[0]["AddedOn"])).ToString("dd/MMM/yyyy");
                strtime = Convert.ToDateTime(Convert.ToString(dt.Rows[0]["AddedOn"])).ToString("hh:mm:ss");
                strName = Convert.ToString(dt.Rows[0]["Name"]);
                StrEmail = Convert.ToString(dt.Rows[0]["Email"]);
                strContact = Convert.ToString(dt.Rows[0]["Contact"]);
                strPax = Convert.ToString(dt.Rows[0]["pax"]);
                strPayStatus = Convert.ToString(dt.Rows[0]["PaymentStatus"]);
                strDis = Convert.ToString(dt.Rows[0]["Discount"]);
                strTotalAmt = Convert.ToString(dt.Rows[0]["TotalPrice"]);
                strsubtot = Convert.ToString(dt.Rows[0]["SubTotal"]);
                strshpamt = dt.Rows[0]["ShipAmt"].ToString();
                strBookDate = Convert.ToDateTime(Convert.ToString(dt.Rows[0]["AddedOn"])).ToString("dd/MMM/yyyy hh:mm:ss");

                if (Convert.ToString(dt.Rows[0]["TaxPer"]) != "")
                {
                    cgst = Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["TaxPer"]) / Convert.ToDecimal(2));
                    sgst = Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["TaxPer"]) / Convert.ToDecimal(2));

                    strTax = @"<tr><td align='right' colspan='4'><b>CGST @ " + cgst + @"%:</b></td><td>"+ Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["Tax"]) / Convert.ToDecimal(2)) + @"</td></tr><tr><td align='right' colspan='4'><b>SGST @ " + sgst + @"%:</b></td><td>" + Convert.ToDecimal(Convert.ToDecimal(dt.Rows[0]["Tax"]) / Convert.ToDecimal(2)) + @"</td></tr>";
                }
                strPackage = GetPackage();
            }
        }
        catch (Exception es)
        {

        }
    }
}