using InstamojoAPI;
using Newtonsoft.Json;
using Razorpay.Api;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class payment_status : System.Web.UI.Page
{
    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);

    public string payStatus = "";

    //protected void Page_Load(object sender, EventArgs e)
    //{

    //    #region   4. Get details of this payment order Using TransactionId
    //    //////  Get details of this payment order Using TransactionId
    //    ///
    //    try
    //    {
    //        ////rzp_test_jsoYU7TBdZHN6P,Xy24d4x3A5Dyrkdi5H04gI60

    //        //string key = "rzp_test_jsoYU7TBdZHN6P";
    //        //string secret = "Xy24d4x3A5Dyrkdi5H04gI60";
    //        ////string key = "rzp_live_mTIkcfQlS1NomJ";
    //        ////string secret = "QdE3o2mw2WBREyBThGm37GVT";
    //        //string paymentId = Request.Form["razorpay_payment_id"];



    //        string orderid = Request.Form["orderIdd"] == null ? "" : Convert.ToString(Request.Form["orderIdd"]);
    //        string buyerAmount = Request.Form["buyerAmount"] == null ? "" : Convert.ToString(Request.Form["buyerAmount"]);

    //        //Dictionary<string, object> input = new Dictionary<string, object>();
    //        //input.Add("amount", Convert.ToInt32(Request.Form["buyerAmount"])); // this amount should be same as transaction amount

    //        //Dictionary<string, string> attributes = new Dictionary<string, string>();

    //        //attributes.Add("razorpay_payment_id", paymentId);
    //        //attributes.Add("razorpay_order_id", Request.Form["razorpay_order_id"]);
    //        //attributes.Add("razorpay_signature", Request.Form["razorpay_signature"]);

    //        //Utils.verifyPaymentSignature(attributes);

    //        //RazorpayClient client = new RazorpayClient(key, secret);



    //        //Razorpay.Api.Payment payment = client.Payment.Fetch(paymentId);
    //        ////Razorpay.Api.Payment capturedPayment = payment.Capture(input);
    //        //string sts = "";// capturedPayment["status"];

    //        //NameValueCollection nvc = Request.Form;

    //        string paymentId = Request.Form["razorpay_payment_id"];

    //        Dictionary<string, object> input = new Dictionary<string, object>();
    //        input.Add("amount", Convert.ToInt32(Request.Form["buyerAmount"])); // this amount should be same as transaction amount

    //        //string key = "rzp_test_SwSH6XEx7FW5TT";
    //        //string secret = "5PjjEviaxo8jt7gRqaCDfVkG";
    //        string key = "rzp_live_fdLBVg2qORT29J";
    //        string secret = "HdTizOcN54hEBYbFJucbwWKI";

    //        RazorpayClient client = new RazorpayClient(key, secret);
    //        Dictionary<string, string> attributes = new Dictionary<string, string>();
    //        attributes.Add("razorpay_payment_id", paymentId);
    //        attributes.Add("razorpay_order_id", Request.Form["razorpay_order_id"]);
    //        attributes.Add("razorpay_signature", Request.Form["razorpay_signature"]);
    //        Utils.verifyPaymentSignature(attributes);
    //        Razorpay.Api.Payment payment = client.Payment.Fetch(paymentId);
    //        var sts = payment.Attributes;
    //        if (sts.status == "authorized")
    //        {
    //            string query = "Update orders set PaymentStatus='Paid',PaymentId=@PaymentId, Status='Success' , BookingStatus='In Process' where OrderId=@OrderId";
    //            SqlCommand cmd = new SqlCommand(query, con);
    //            cmd.Parameters.AddWithValue("@OrderId", SqlDbType.VarChar).Value = Convert.ToString(orderid);
    //            cmd.Parameters.AddWithValue("@PaymentId", SqlDbType.VarChar).Value = paymentId;
    //            con.Open();
    //            int exec = cmd.ExecuteNonQuery();
    //            con.Close();

    //            SendToUser(orderid);
    //            CommonClass.RemoveAllItemsFromCart();
    //            Response.Redirect("order-status.aspx?o=" + GetOrderId(orderid));
    //        }
    //        else
    //        {
    //            payStatus = @"Transaction failed ! Kindly try again. ";
    //            string update = "Update orders set PaymentStatus='Failed', Status='Failed' , BookingStatus='Failed' where OrderId=@OrderId";

    //            SqlCommand cmdUpdate = new SqlCommand(update, con);
    //            cmdUpdate.Parameters.AddWithValue("@OrderId", SqlDbType.VarChar).Value = Convert.ToString(orderid);
    //            con.Open();
    //            int execute = cmdUpdate.ExecuteNonQuery();
    //            con.Close();
    //        }

    //        //ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", "alert('Transaction Id = '+'" + objPaymentRequestDetailsResponse.status + "');", true);
    //        // MessageBox.Show("Transaction Id = " + objPaymentRequestDetailsResponse.transaction_id);
    //    }
    //    catch (ArgumentNullException ex)
    //    {

    //        Response.Write(ex.Message);
    //        payStatus = @"There is some problem now. Please try again later ";
    //    }
    //    catch (WebException ex)
    //    {
    //        Response.Write(ex.Message);
    //        payStatus = @"There is some problem now. Please try again later ";
    //    }
    //    catch (Exception ex)
    //    {

    //        Response.Write("Error:" + ex.Message);
    //        payStatus = @"There is some problem now. Please try again later ";
    //    }

    //    #endregion
    //}


    protected void Page_Load(object sender, EventArgs e)
    {


        #region   4. Get details of this payment order Using TransactionId
        ////  Get details of this payment order Using TransactionId
        try
        {

            //string paymentId = Request.Form["razorpay_payment_id"];

            //string orderid = Request.Form["orderIdd"].ToString();
            //string buyerAmount = Request.Form["buyerAmount"].ToString();

            //Dictionary<string, object> input = new Dictionary<string, object>();
            //input.Add("amount", Convert.ToInt32(buyerAmount)); // this amount should be same as transaction amount

            //string key = "rzp_test_gZlxTyMo5cdiCq";
            //string secret = "jXdTCIc0zVCMU1i0krUV11Vs";
            string key = "rzp_live_fdLBVg2qORT29J";
            string secret = "HdTizOcN54hEBYbFJucbwWKI";

            //RazorpayClient client = new RazorpayClient(key, secret);

            //Razorpay.Api.Payment payment = client.Payment.Fetch(paymentId);
            //Razorpay.Api.Payment capturedPayment = payment.Capture(input);
            //string sts = capturedPayment["status"];

            //NameValueCollection nvc = Request.Form;

            //string orderid = Session["orderid"].ToString();

            string orderid = Request.Form["orderIdd"] == null ? "" : Convert.ToString(Request.Form["orderIdd"]);
            string buyerAmount = Request.Form["buyerAmount"] == null ? "" : Convert.ToString(Request.Form["buyerAmount"]);
            string paymentId = Request.Form["razorpay_payment_id"];
            Dictionary<string, object> input = new Dictionary<string, object>();
            input.Add("amount", Convert.ToInt32(Request.Form["buyerAmount"])); // this amount should be same as transaction amount 

            RazorpayClient client = new RazorpayClient(key, secret);
            Dictionary<string, string> attributes = new Dictionary<string, string>();
            attributes.Add("razorpay_payment_id", paymentId);
            attributes.Add("razorpay_order_id", Request.Form["razorpay_order_id"]);
            attributes.Add("razorpay_signature", Request.Form["razorpay_signature"]);
            Utils.verifyPaymentSignature(attributes);
            Razorpay.Api.Payment payment = client.Payment.Fetch(paymentId);
            var sts = payment.Attributes;
            //Response.Write(sts);
            if (sts.status == "captured")
            {
                string query = "Update orders set PaymentStatus='Paid',PaymentId=@PaymentId, Status='Success' , BookingStatus='In Process' where OrderId=@OrderId";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@OrderId", SqlDbType.VarChar).Value = Convert.ToString(orderid);
                cmd.Parameters.AddWithValue("@PaymentId", SqlDbType.VarChar).Value = paymentId;
                con.Open();
                int exec = cmd.ExecuteNonQuery();
                con.Close();

                SendToUser(orderid);
                //CartDetails.RemoveAllItemsFromCart(con);
                Response.Redirect("order-status.aspx?o=" + GetOrderId(orderid));
            }
            else
            {
                payStatus = @"Transaction failed ! Kindly try again. ";
                string update = "Update orders set PaymentStatus='Failed', Status='Failed' , BookingStatus='Failed' where OrderId=@OrderId";

                SqlCommand cmdUpdate = new SqlCommand(update, con);
                cmdUpdate.Parameters.AddWithValue("@OrderId", SqlDbType.VarChar).Value = Convert.ToString(orderid);
                con.Open();
                int execute = cmdUpdate.ExecuteNonQuery();
                con.Close();
            }

            //ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", "alert('Transaction Id = '+'" + objPaymentRequestDetailsResponse.status + "');", true);
            // MessageBox.Show("Transaction Id = " + objPaymentRequestDetailsResponse.transaction_id);
        }
        catch (ArgumentNullException ex)
        {

            Response.Write(ex.Message);
            payStatus = @"There is some problem now. Please try again later ";
        }
        catch (WebException ex)
        {
            Response.Write(ex.Message);
            payStatus = @"There is some problem now. Please try again later ";
        }
        catch (Exception ex)
        {
            Response.Write("Error:" + ex.Message);
            payStatus = @"There is some problem now. Please try again later ";
        }
        #endregion

    }

    private string GetOrderId(string id)
    {
        string x = "";
        try
        {

            string query = "Select BookingNo from Orders where OrderId=@id";
            SqlCommand cmd = new SqlCommand(query, con);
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

    public string PackageDetails(string bid)
    {
        string pck = "";
        try
        {

            string query = "Select b.*, p.ProductName from OrderDetails as b inner join ProductDetails as p on p.id = b.ProductId where b.OrderId =@OrderId";
            SqlCommand cmd = new SqlCommand(query, con);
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
            SqlCommand cmd = new SqlCommand(query, con);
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
