using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CCA.Util;

public partial class paymentrequest : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    CCACrypto ccaCrypto = new CCACrypto();
    string workingKey = ConfigurationManager.AppSettings["WorkingKey"];//put in the 32bit alpha numeric key in the quotes provided here 	
    string ccaRequest = "";
    public string strMerchantId = ConfigurationManager.AppSettings["MerchantID"];
    public string strEncRequest = "";
    public string Strformdata = "";
    public string strAccessCode = ConfigurationManager.AppSettings["AccessCode"];// put the access key in the quotes provided here.
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {

            if (Request.Form["order_id"].ToString() == null)
            {
                Response.Redirect("/");
            }
            else
            {
                var report = CustomerOrder.GetAllOrdersWithCustDetails(conGV, Request.Form["order_id"].ToString()).FirstOrDefault();
                if (report != null)
                {
                    var url = ConfigurationManager.AppSettings["domain"] + "/paymentresponse.aspx";
                    var tid = "tid=" + HttpUtility.UrlEncode(Request.Form["tid"]) + "";
                    var order_id = "order_id=" + HttpUtility.UrlEncode(report.BookingNo) + "";
                    var merchant_id = "merchant_id=" + ConfigurationManager.AppSettings["MerchantID"] + "";
                    var currency = "currency=INR";
                    var amount = "amount=" + HttpUtility.UrlEncode(report.AdvanceAmount) + "";
                    var redirect_url = "redirect_url=" + HttpUtility.UrlEncode(url);
                    var cancel_url = HttpUtility.UrlEncode(url);
                    var language = "language=" + HttpUtility.UrlEncode("EN");
                   
                  
                    var billininfo = @"billing_name=" + HttpUtility.UrlEncode(report.Name1 ) + @"&billing_address=" + HttpUtility.UrlEncode(report.HouseNo) + @"&billing_city=" + HttpUtility.UrlEncode(report.City) + @"
                    &billing_state=" + HttpUtility.UrlEncode(report.State) + @"&billing_zip=" + HttpUtility.UrlEncode(report.PinCode) + "&billing_country=" + HttpUtility.UrlEncode("India") + @"&billing_tel=" + HttpUtility.UrlEncode(report.Contact1) + @"&billing_email=" + HttpUtility.UrlEncode(report.Email1) + @"";
                    var shiipinginfo = @"delivery_name=" + HttpUtility.UrlEncode(report.Name ) + @"&delivery_address=" + HttpUtility.UrlEncode(report.HouseNo) + @"&delivery_city=" + HttpUtility.UrlEncode(report.City) + @"
                    &delivery_state=" + HttpUtility.UrlEncode(report.State) + @"&delivery_zip=" + HttpUtility.UrlEncode(report.PinCode) + "&delivery_country=" + HttpUtility.UrlEncode("India") + @"&delivery_tel=" + HttpUtility.UrlEncode(report.Contact1) + @"";


                    Strformdata = @"" + tid + "&" + merchant_id + "&" + order_id + "&" + amount + "&" + currency + "&" + redirect_url + "&" + cancel_url + "&" + language + "&" + billininfo + "&" + shiipinginfo + "+emi_plan_id=&emi_tenure_id=&card_type=&card_name=&data_accept=&card_number=&expiry_month=&expiry_year=&cvv_number=&issuing_bank=&mobile_number=&mm_id=&otp=&promo_code=&";

                    strEncRequest = ccaCrypto.Encrypt(Strformdata, workingKey);
                    strMerchantId = ConfigurationManager.AppSettings["MerchantID"];
                   


                }
            }

        }
    }
}