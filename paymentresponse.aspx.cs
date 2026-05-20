using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections;
using System.Collections.Specialized;
using CCA.Util;
using System.Net;
using System.Data.SqlClient;
using System.Configuration;
using System.Data;
using System.Drawing;

public partial class paymentresponse : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    protected void Page_Load(object sender, EventArgs e)
    {
        GetPayMentDetails();
    }


    public void GetPayMentDetails()
    {
        try
        {
            string workingKey = ConfigurationManager.AppSettings["WorkingKey"];//put in the 32bit alpha numeric key in the quotes provided here
            CCACrypto ccaCrypto = new CCACrypto();
            string encResponse = ccaCrypto.Decrypt(Request.Form["encResp"], workingKey);
            NameValueCollection Params = new NameValueCollection();
            string[] segments = encResponse.Split('&');

            foreach (string seg in segments)
            {
                string[] parts = seg.Split('=');
                if (parts.Length > 0)
                {
                    string Key = parts[0].Trim();
                    string Value = parts[1].Trim();
                    Params.Add(Key, Value);


                }
            }



            // Directly access the values using the provided keys
            var bookingNo = Params["order_id"];
            var OrderStatus = Params["order_status"];
            var paymentId = Params["bank_ref_no"];
            var status_message = Params["status_message"];
            var payment_mode = Params["payment_mode"];
            var tracking_id = Params["tracking_id"];

            var orderguid = GetOrderId(bookingNo);


            #region    Get details of this payment order Using TransactionId
            //  Get details of this payment order Using TransactionId
            Orders payd = new Orders();

            if (OrderStatus.ToLower() == "success")
            {



                string query = "Update orders set PaymentStatus='Paid',PaymentId=@PaymentId, Status='Success' , BookingStatus='In Process' where OrderId=@OrderId";
                SqlCommand cmd = new SqlCommand(query, conGV);
                cmd.Parameters.AddWithValue("@OrderId", SqlDbType.VarChar).Value = Convert.ToString(orderguid);
                cmd.Parameters.AddWithValue("@PaymentId", SqlDbType.VarChar).Value = paymentId;
                conGV.Open();
                int exec = cmd.ExecuteNonQuery();
                conGV.Close();

                SendToUser(orderguid);
                //CartDetails.RemoveAllItemsFromCart(con);
                Response.Redirect("order-status.aspx?o=" + GetBookingNo(orderguid));


               
            }
            else
            {

                string update = "Update orders set PaymentStatus='Failed', Status='Failed' , BookingStatus='Failed' where OrderId=@OrderId";

                SqlCommand cmdUpdate = new SqlCommand(update, conGV);
                cmdUpdate.Parameters.AddWithValue("@OrderId", SqlDbType.VarChar).Value = Convert.ToString(orderguid);
                conGV.Open();
                int execute = cmdUpdate.ExecuteNonQuery();
                conGV.Close();
                Response.Redirect("/pay-error.aspx");


            }

            #endregion

        }
        catch (ArgumentNullException ex1)
        {
            Response.Redirect("pay-error.aspx?e=error");
        }
        catch (WebException ex14)
        {
            Response.Redirect("pay-error.aspx?e=error");
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetPayMentDetails", ex.Message);
        }
    }
    private string GetBookingNo(string id)
    {
        string x = "";
        try
        {

            string query = "Select top 1 BookingNo from Orders where OrderId=@id";
            SqlCommand cmd = new SqlCommand(query, conGV);
            cmd.Parameters.AddWithValue("@id", SqlDbType.NVarChar).Value = id;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                x = dt.Rows[0]["BookingNo"].ToString();
            }

        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "GetOrderId", ex.Message);
        }
        return x;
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
    public string PackageDetails(string bid)
    {
        string pck = "";
        try
        {

            string query = "Select b.*, p.ProductName from OrderDetails as b inner join ProductDetails as p on p.id = b.ProductId where b.OrderId =@OrderId";
            SqlCommand cmd = new SqlCommand(query, conGV);
            cmd.Parameters.AddWithValue("@OrderId", SqlDbType.NVarChar).Value = bid;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    pck += "<tr><td align='center'>" + dr["ProductName"] + "</td><td align='center'> " + dr["Quantity"] + "</td><td align='center'>&#8377;" + dr["Price"] + "</td><td align='center'>&#8377;" + (Convert.ToDecimal(dr["Price"]) * Convert.ToDecimal(dr["Quantity"])) + "</td></tr>";
                }
            }
        }
        catch (Exception ex)
        {

        }
        return pck;
    }

    public void SendToUser(string bid)
    {
        try
        {
            string dis = "";
            string query = "Select o.*,b.HouseNo,b.Locality,b.City,b.PinCode, b.Name as Name1, b.Email as Email1, b.Contact as Contact1 from Orders o inner join Buyers b on b.OrderId=o.OrderId where o.OrderId=@OrderId ";
            SqlCommand cmd = new SqlCommand(query, conGV);
            cmd.Parameters.AddWithValue("@OrderId", SqlDbType.NVarChar).Value = bid;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {

                if (Convert.ToString(dt.Rows[0]["Discount"]) != "")
                {
                    dis = @"<tr><td colspan='3' align='right'>Discount</td><td align='center'>₹" + dt.Rows[0]["Discount"] + @"</td></tr>";
                }
                else
                {
                    dis = "";
                }

                string adv = "", blnc = "";

                if (Convert.ToString(dt.Rows[0]["PaymentMode"]).ToLower() == "cod20")
                {
                    adv = @"<tr><td colspan='3' align='right'>Advance booking amount paid</td><td align='center'>₹" + dt.Rows[0]["AdvanceAmount"] + @"</td></tr>";
                    blnc = @"<tr><td colspan='3' align='right'>COD</td><td align='center'>₹" + dt.Rows[0]["BalanceAmount"] + @"</td></tr>";
                }


                string package = PackageDetails(Convert.ToString(dt.Rows[0]["OrderId"]));
                string table = "<table width='100%' border='1'><tr style='background: #c07003;color: #fff;text-align:center'><th>Item</th><th>Quantity</th><th>Price</th><th>Total</th></tr>" + package + "<tr><td colspan='3' align='right'>Sub Total</td><td align='center'>₹" + dt.Rows[0]["SubTotal"] + @"</td></tr><tr><td colspan='3' align='right'>Shipping Charge</td><td align='center'>₹" + dt.Rows[0]["ShipAmt"] + @"</td></tr>" + dis + @"<tr><td colspan='3' align='right'>Order Total</td><td align='center'>₹" + dt.Rows[0]["TotalPrice"] + @"</td></tr>" + adv + blnc + "</table>";

                //// Text message
                //CommonClass.SendOrderSuccessFull(Convert.ToString(dt.Rows[0]["Name"]), Convert.ToString(dt.Rows[0]["Contact"]), Convert.ToString(dt.Rows[0]["BookingNo"]));

                var cnt1 = Convert.ToString(dt.Rows[0]["Contact1"]);
                ///Email
                CommonClass.BookingConfirmed(Convert.ToString(dt.Rows[0]["BookingNo"]), table + "<br />", Convert.ToString(dt.Rows[0]["Name1"]), Convert.ToString(dt.Rows[0]["Email1"]), cnt1, Convert.ToString(dt.Rows[0]["TotalPrice"]), Convert.ToString(dt.Rows[0]["HouseNo"]), Convert.ToString(dt.Rows[0]["Locality"]), Convert.ToString(dt.Rows[0]["City"]), Convert.ToString(dt.Rows[0]["PinCode"]), Convert.ToString(dt.Rows[0]["AddedOn"]));
                CommonClass.BookingConfirmedAdmin(Convert.ToString(dt.Rows[0]["BookingNo"]), table + "<br />", Convert.ToString(dt.Rows[0]["Name1"]), Convert.ToString(dt.Rows[0]["Email1"]), cnt1, Convert.ToString(dt.Rows[0]["TotalPrice"]), Convert.ToString(dt.Rows[0]["HouseNo"]), Convert.ToString(dt.Rows[0]["Locality"]), Convert.ToString(dt.Rows[0]["City"]), Convert.ToString(dt.Rows[0]["PinCode"]), Convert.ToString(dt.Rows[0]["AddedOn"]));

                //SMS
                if (cnt1 != "" && cnt1.Length >= 10)
                {
                    SMSServices.SendOrderSuccess(cnt1, Convert.ToString(dt.Rows[0]["BookingNo"]));
                }

            }
        }
        catch (Exception ex)
        {

        }
    }
}