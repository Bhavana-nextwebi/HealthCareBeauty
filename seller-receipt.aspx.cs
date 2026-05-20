using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

public partial class receipt_seller : System.Web.UI.Page
{
    SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ToString());
    public string strBookingId = "", strDate = "", strName = "", strtime = "", StrEmail = "", strContact = "", strPax = "", strPayStatus = "", strDis = "", strTotalAmt = "", strPackage = "", strBookDate = "", strsubtot = "", strshpamt = "", strTax = "", straddr = "", strBookStatus = "", strPayMode = "", strTTT = "", strland = "", strPaidAmt = "", strcodAmt = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["id"] != null && Request.Cookies["hcb_sell"] != null)
        {
            GetBookingDetails();
        }
        else
        {
            Response.Redirect("/admin");
        }
    }
    public string GetPackage()
    {
        string x = "";
        try
        {
            string query = "select quantity ,bd.ProductName,bd.price as price from OrderDetails bd inner join ProductDetails pe on Convert(varchar,pe.id)=bd.productid where OrderId=@OrderId  and bd.ProductId in (Select Id from ProductDetails Where SellerGuid=@SellerGuid and Id=bd.ProductId)";
            SqlCommand cmd = new SqlCommand(query, Con);
            cmd.Parameters.AddWithValue("@OrderId", SqlDbType.NVarChar).Value = Request.QueryString["id"];
            cmd.Parameters.AddWithValue("@SellerGuid", SqlDbType.NVarChar).Value = Request.Cookies["hcb_sell"].Value;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                int i = 1;
                decimal price = 0;
                foreach (DataRow dr in dt.Rows)
                {
                    decimal prc = 0, qty = 0;
                    decimal.TryParse(Convert.ToString(dr["quantity"]), out qty);
                    decimal.TryParse(Convert.ToString(dr["price"]), out prc);
                    price += (qty * prc);
                    x += "<tr><td>" + i + "</td><td>" + dr["ProductName"] + "</td> <td align='right'>" + dr["quantity"] + "</td><td align='right'>" + dr["price"] + "</td><td align='right'>" + Convert.ToInt32(dr["price"]) * Convert.ToInt32(dr["quantity"]) + "</td></tr>";
                    i++;
                }
                strTotalAmt = Math.Round(price).ToString();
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
            string query = "Select o.*, b.* from orders o inner join Buyers b on b.buyerid=o.UserGuid and o.OrderId=b.OrderId  inner join OrderDetails as od on od.OrderId = o.OrderId  where o.OrderId=@OrderId  and od.ProductId in (Select Id from ProductDetails Where SellerGuid=@SellerGuid and Id=od.ProductId) order by o.id desc";
            SqlCommand cmd = new SqlCommand(query, Con);
            cmd.Parameters.AddWithValue("@OrderId", SqlDbType.NVarChar).Value = Request.QueryString["id"];
            cmd.Parameters.AddWithValue("@SellerGuid", SqlDbType.NVarChar).Value = Request.Cookies["hcb_sell"].Value;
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
                strContact ="Mobile : "+ Convert.ToString(dt.Rows[0]["Contact"]);
                strContact = Convert.ToString(dt.Rows[0]["AltContact"]) != "" ? strContact + "<br/>Alternate Mobile : " + Convert.ToString(dt.Rows[0]["AltContact"]) : strContact;
                strPax = Convert.ToString(dt.Rows[0]["pax"]);
                strPayMode = Convert.ToString(dt.Rows[0]["PaymentMode"]);
                strBookStatus = Convert.ToString(dt.Rows[0]["BookingStatus"]);
                strDis = Convert.ToString(dt.Rows[0]["Discount"]);
                //strTotalAmt = Convert.ToString(dt.Rows[0]["TotalPrice"]);
                strsubtot = Convert.ToString(dt.Rows[0]["SubTotal"]);
                strshpamt = dt.Rows[0]["ShipAmt"].ToString();
                straddr = "House No : "+Convert.ToString(dt.Rows[0]["HouseNo"]) + "<br/> Locality : " + Convert.ToString(dt.Rows[0]["Locality"]) + " <br /> City : " + Convert.ToString(dt.Rows[0]["City"]) + " <br/> State : " + Convert.ToString(dt.Rows[0]["State"]) + "<br/> Pincode : " + Convert.ToString(dt.Rows[0]["Pincode"])+ "<br/> Country : " + Convert.ToString(dt.Rows[0]["Country"]);
                strland = Convert.ToString(dt.Rows[0]["LandMark"]) != "" ? "LandMark : " + Convert.ToString(dt.Rows[0]["LandMark"]) : "";
                strBookDate = Convert.ToDateTime(Convert.ToString(dt.Rows[0]["AddedOn"])).ToString("dd/MMM/yyyy hh:mm:ss tt");
                strPaidAmt = Convert.ToString(dt.Rows[0]["AdvanceAmount"]);
                strcodAmt = Convert.ToString(dt.Rows[0]["BalanceAmount"]) != "0" ? @"<tr>
                                            <td align='right' colspan='4'><b>COD Amount:</b></td>
                                            <td align='right' class='mainsty'>&#8377 " + Convert.ToString(dt.Rows[0]["BalanceAmount"]) + @"</td>
                                        </tr>" : "";
                strPackage = GetPackage();
            }
        }
        catch (Exception es)
        {
            Response.Write(es.Message);
        }
    }
}