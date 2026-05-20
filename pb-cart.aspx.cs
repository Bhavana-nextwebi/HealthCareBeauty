using InstamojoAPI;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class pb_cart : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ToString());
    public string strPackage = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            string query = "Select * from orders where OrderId='" + Request.QueryString["id"] + "' ";
            SqlCommand cmd = new SqlCommand(query, conGV);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                decimal price = 0;
                decimal.TryParse(Convert.ToString(dt.Rows[0]["TotalPrice"]), out price);

                PayNow(Request.QueryString["id"], Math.Round(price).ToString(), Convert.ToString(dt.Rows[0]["Name"]), Convert.ToString(dt.Rows[0]["Email"]), Convert.ToString(dt.Rows[0]["Contact"]));
            }
        }
        catch (Exception ex)
        {

        }
    }


    public void PayNow(string orderid, string amount, string name, string email, string contact)
    {
        if (amount == "")
        {
            amount = "0";
        }

        string Insta_client_id = "ExnuZqibz6jKq2wnaIZYVAq5BESHC0g0mhcFZpuN",
             Insta_client_secret = "LoeLUwGI9zzbHWwkBuOzUUrSoNv4KXWQXap42WiRl21eN3qnKm4R7uNQHllxMvnC638eAR0hkX0iPngiIVfrvjErdJEFg8Iyb18VoyMIm0pchfUF1nON5lAFPwr9gVwE",
             Insta_Endpoint = InstamojoConstants.INSTAMOJO_API_ENDPOINT,
             Insta_Auth_Endpoint = InstamojoConstants.INSTAMOJO_AUTH_ENDPOINT;
        Instamojo objClass = InstamojoImplementation.getApi(Insta_client_id, Insta_client_secret, "https://api.instamojo.com/v2/", "https://www.instamojo.com/oauth2/token/");

        PaymentOrder objPaymentRequest = new PaymentOrder();
        //Required POST parameters
        objPaymentRequest.name = name;
        objPaymentRequest.email = email;
        objPaymentRequest.phone = contact;
        objPaymentRequest.amount = Convert.ToDouble(amount);

        objPaymentRequest.transaction_id = orderid; // Unique Id to be provided

        objPaymentRequest.redirect_url = "https://www.healthcarebeauty.in/payment_status.aspx";

        //webhook is optional.

        //objPaymentRequest.webhook_url = "http://xxx.com/webhook";

        if (objPaymentRequest.validate())
        {
            if (objPaymentRequest.emailInvalid)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", "alert('Email is not valid');", true);
            }
            if (objPaymentRequest.nameInvalid)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", "alert('Name is not valid');", true);
            }
            if (objPaymentRequest.phoneInvalid)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", "alert('Phone is not valid');", true);

            }
            if (objPaymentRequest.amountInvalid)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", "alert('Amount is not valid');", true);
            }
            if (objPaymentRequest.currencyInvalid)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", "alert('Currency is not valid');", true);

            }
            if (objPaymentRequest.transactionIdInvalid)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", "alert('Transaction Id is not valid');", true);

            }
            if (objPaymentRequest.redirectUrlInvalid)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", "alert('Redirect Url Id is not valid');", true);
            }
            if (objPaymentRequest.webhookUrlInvalid)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", "alert('Webhook URL is not valid');", true);

            }

        }
        else
        {
            try
            {
                CreatePaymentOrderResponse objPaymentResponse = objClass.createNewPaymentRequest(objPaymentRequest);
                Response.Redirect(objPaymentResponse.payment_options.payment_url);
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", "alert('Payment URL = '+'" + objPaymentResponse.payment_options.payment_url + "');", true);
                //MessageBox.Show("" + objPaymentResponse.payment_options.payment_url);

            }
            catch (ArgumentNullException ex)
            {
                Response.Write(ex.Message);
            }
            catch (WebException ex)
            {
                Response.Write(ex.Message);
            }
            catch (IOException ex)
            {
                Response.Write(ex.Message);
            }
            catch (InvalidPaymentOrderException ex)
            {
                if (!ex.IsWebhookValid())
                {
                    Response.Write("Webhook is invalid");
                }

                if (!ex.IsCurrencyValid())
                {
                    Response.Write("Currency is Invalid");
                }

                if (!ex.IsTransactionIDValid())
                {
                    Response.Write("Transaction ID is Inavlid");
                }
            }
            catch (ConnectionException ex)
            {
                Response.Write(ex.Message);
            }
            catch (BaseException ex)
            {
                Response.Write(ex.Message);
            }
            catch (Exception ex)
            {
                Response.Write("Error:" + ex.Message);
            }
        }
    }
}