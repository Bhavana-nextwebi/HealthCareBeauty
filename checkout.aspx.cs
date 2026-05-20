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

public partial class checkout_new : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strPackage = "", strActualSubTotal = "", strSubtotal = "", strDiscount = "", strShipping = "", strFinalPrice = "", strTax = "", strCouponCodes = "", strCarts = "";
    public string name = "", email = "", cno = "", flat = "", locality = "", loc = "", city = "", pin = "";
    public string strCError = "", strCSuccess = "", strNoCoupon = "", strAppliedCoupon = "", strAppliedCouponText = "", strTotalSaving = "";
    public string stritemList = "";
    protected void Page_Load(object sender, EventArgs e)
    {


        if (Request.Cookies["hc_i"] != null)
        {
            if (Request.Cookies["hc_i"].Value != "")
            {
                alreadyLogin.Visible = false;
            }
        }
        BindCouponCodes();
        BindCartDetails();
    }
    public void BindCouponCodes()
    {
        try
        {
            var newCop = ProCouponCode.GetAllProCouponCode(conGV).Where(s => s.ExpireyDate.Date >= TimeStamps.UTCTime().Date).ToList();
            for (int i = 0; i < newCop.Count; i++)
            {
                strCouponCodes += @"<div class='coupons-box'>
                                        <h4>" + newCop[i].CouponTitle + @"</h4>
                                        <p>" + newCop[i].Description + @"</p>
                                        <div class='coupon-ftr'>
                                            <div class='coupons'>" + newCop[i].CouponCod + @"</div>
                                            <div class='apply_remove Applycpnoffer' data-value='" + newCop[i].CouponCod + @"'>Apply</div>
                                        </div>
                                    </div>";
            }


        }
        catch (Exception ex)
        {

        }
    }
    public void GetDetails()
    {
        try
        {
            //DataTable dt = new DataTable();
            //SqlCommand cmd = new SqlCommand("select * from user_details where user_guid=@user_guid", conGV);
            //cmd.Parameters.AddWithValue("@user_guid", SqlDbType.NVarChar).Value = Request.Cookies["hc_i"].Value.ToString();
            //SqlDataAdapter da = new SqlDataAdapter(cmd);
            //da.Fill(dt);
            //if (dt.Rows.Count > 0)
            //{
            //    name = dt.Rows[0]["Name"].ToString();
            //    email = dt.Rows[0]["Email"].ToString();
            //    cno = dt.Rows[0]["Contact"].ToString();
            //    flat = dt.Rows[0]["HouseNo"].ToString();
            //    locality = dt.Rows[0]["Locality"].ToString();
            //    loc = dt.Rows[0]["Landmark"].ToString();
            //    pin = dt.Rows[0]["Pincode"].ToString();
            //    city = dt.Rows[0]["City"].ToString();
            //}
        }
        catch (Exception ex)
        {

        }
    }
    public void BindCartDetails()
    {
        try
        {

        AppliedCoupon coup = new AppliedCoupon();
            decimal price = 0;
            decimal dis = 0;
            decimal ship = 0;
            decimal subTotal = 0, actualSubTotal = 0;
            ShipingCharges shp = ShipingCharges.GetAllShippingCodes(conGV).FirstOrDefault();
            List<CartDetails> cart = CartDetails.GetCartDetails(conGV);
            if (cart.Count > 0)
            {
                for (int i = 0; i < cart.Count; i++)
                {
                    decimal prc = 0, actPrc = 0;
                    decimal.TryParse(cart[i].DiscountPrice, out prc);
                    decimal.TryParse(cart[i].ActualPrice, out actPrc);
                    subTotal += (prc * cart[i].Qty);
                    actualSubTotal += (actPrc * cart[i].Qty);
                    strCarts += @"<div class='item-lits'>
                                    <div class='item-sec'>
                                        <div class='img-sec'>
                                            <img src='/" + cart[i].ProductImage + @"' alt='" + cart[i].ProductName + @"' />
                                        </div>
                                        <div class='text-sec'>
                                            <h4><a href='/shop/" + cart[i].ProductUrl + @"'>" + cart[i].ProductName + @" </a></h4>
                                            <div class='price-lists'>
                                                <h5>&#8377;" + cart[i].DiscountPrice + @"</h5>
                                                <div class='product-item-quantity'>
                                                    <span class='addcart1'>
                                                        <input type='text' class='addcart2' id='qty_6952' value='" + cart[i].Qty + @"' readonly></span>
                                                </div> 
                                            </div>
                                        </div>
                                    </div> 
                                </div>";

                    stritemList += @"{
                    item_id: ""SKU_"+ cart[i].ProductId + @""",
                    item_name: """ + cart[i].ProductName + @""",
                    affiliation: ""Google Merchandise Store"",
                    discount: "+ (actPrc-prc)+ @",
                    index: 0,
                    price:"+ prc + @",
                    quantity: "+ cart[i].Qty + @"
                }" + ((cart.Count-1 == i) ? "" : ",");





                }

                ProCouponCode pdc = ProCouponCode.GetValidCoupon(conGV, txtCoupon.Text).SingleOrDefault();
                coup.ActSubTotal = actualSubTotal.ToString();
                coup.SubTotal = subTotal.ToString();
                coup.TotalSavings = (actualSubTotal - subTotal).ToString();
                coup.Shipping = subTotal >= 999 ? "0" : "100";
                ship = subTotal >= 999 ? 0 : 100;
                coup.TotalSavings = subTotal >= 999 ? ((actualSubTotal - subTotal) + 100).ToString() : ((actualSubTotal - subTotal)).ToString();

                string uid = HttpContext.Current.Request.Cookies["hc_i"] == null ? HttpContext.Current.Request.Cookies["hc_v"].Value : HttpContext.Current.Request.Cookies["hc_i"].Value;
                if (pdc != null)
                {
                    decimal used = 0, minValue = 0;
                    decimal.TryParse(pdc.MinimumOrder, out minValue);
                    decimal.TryParse(pdc.UsedNo, out used);
                    decimal maxUse = 0;
                    decimal.TryParse(pdc.NoOfUsages, out maxUse);
                    decimal couponAmount = 0;

                    if (pdc.CouponValueType == "Percentage")
                    {
                        decimal per = 0;
                        decimal.TryParse(pdc.CouponValue, out per);
                        couponAmount = subTotal * (per / (decimal)100);
                    }
                    else if (pdc.CouponValueType == "Value")
                    {
                        decimal.TryParse(pdc.CouponValue, out couponAmount);
                    }
                    coup.Discount = couponAmount.ToString();
                    coup.FinalAmount = subTotal >= 999 ? (subTotal - couponAmount).ToString() : ((subTotal - couponAmount) + 100).ToString();
                    coup.CouponStatus = "Valid";
                    coup.TotalSavings = subTotal >= 999 ? ((actualSubTotal - subTotal) + couponAmount + 100).ToString() : ((actualSubTotal - subTotal) + couponAmount).ToString();
                    coup.Shipping = subTotal >= 999 ? "0" : "100";
                    //coupon expiry check
                    if (pdc.ExpireyDate.Date < TimeStamps.UTCTime().Date)
                    {
                        coup.FinalAmount = subTotal >= 999 ? subTotal.ToString() : (subTotal + 100).ToString();
                        coup.Discount = "0";
                        coup.CouponStatus = "Coupon Expired";
                    }

                    //coupon minimum order value
                    if (subTotal < minValue)
                    {
                        coup.FinalAmount = subTotal >= 999 ? subTotal.ToString() : (subTotal + 100).ToString();
                        coup.Discount = "0";
                        couponAmount = 0;
                        coup.TotalSavings = subTotal >= 999 ? ((actualSubTotal - subTotal) + couponAmount + 100).ToString() : ((actualSubTotal - subTotal) + couponAmount).ToString();

                        coup.CouponStatus = "Minimum Order Value Should be &#8377;" + minValue;
                    }

                    //cart amount should be greater than coupon value
                    if (subTotal < couponAmount)
                    {
                        coup.FinalAmount = subTotal >= 999 ? subTotal.ToString() : (subTotal + 100).ToString();
                        coup.Discount = "0";
                        coup.CouponStatus = "Cart Amount Should Be Greater Than Coupon Amount";
                    }

                    if (pdc.CouponType == "Products")
                    {
                        foreach (CartDetails cd in cart)
                        {
                            //check if other products are there in cart
                            if (cd.ProductName != pdc.ProductName)
                            {
                                coup.FinalAmount = subTotal >= 999 ? subTotal.ToString() : (subTotal + 100).ToString();
                                coup.Discount = "0";
                                coup.CouponStatus = "Coupon Can Not Be Applied To Some Product In Cart";
                            }
                        }
                    }
                }
                else
                {
                    coup.FinalAmount = subTotal >= 999 ? subTotal.ToString() : (subTotal + 100).ToString();
                    coup.Discount = "0";
                    coup.CouponStatus = "Invalid Coupon Code";
                }

                if (coup.CouponStatus == "Valid")
                {
                    strCError = "";
                    strCSuccess = "Coupon Applied Successfully";
                    strNoCoupon = "No";
                    strAppliedCoupon = "Yes";
                    strAppliedCouponText = "&nbsp; Code " + txtCoupon.Text + " applied!";
                    //strTotalSaving = "&nbsp; Code " + txtCoupon.Text + " applied!";
                    //$(".error").html("");
                    //$(".resultdata").html("Coupon Applied Successfully");
                    //$(".noCoupon").addClass("d-none");
                    //$(".appliedCoupon").removeClass("d-none");
                    //$(".totalamountsave").html("You are saving ₹" + result.TotalSavings + " on this order");
                    //$(".Appliedcpndata").html("&nbsp; Code " + coupon + " applied!");
                }
                else
                {
                    strCError = txtCoupon.Text == "" ? "" : coup.CouponStatus;
                    strCSuccess = "";
                    strNoCoupon = "Yes";
                    strAppliedCoupon = "No";
                    strAppliedCouponText = "Yes";
                    strTotalSaving = "&nbsp; Code " + txtCoupon.Text + " applied!";
                    //$(".noCoupon").removeClass("d-none");
                    //$(".appliedCoupon").addClass("d-none");
                    //$(".error").html(result.CouponStatus);
                    //$(".resultdata").html("");
                    //$(".Appliedcpndata").html("");
                }

                strTotalSaving = "You are saving &#8377;" + coup.TotalSavings + " on this order";

                //$(".totalamountsave").html("You are saving ₹" + result.TotalSavings + " on this order");
                //$(".Ordertotaldata").html("₹" + result.SubTotal);
                //$(".shippingTotal").html(result.Shipping == "0" || result.Shipping == "" ? "<span class='text-dec'>₹100</span> <span class='text-green'>Free</span>" : "<span >₹100</span>");
                //$(".gtotal").html("₹" + result.FinalAmount);

                strSubtotal = subTotal.ToString();
                strActualSubTotal = actualSubTotal.ToString();
                strDiscount = coup.Discount == "0" || coup.Discount == "" ? "" : @"<h5 class='headsec'>Coupon Discount</h5>
                                        <h5 class='detailsec'><span class='text-green '>-&#8377;" + coup.Discount + @"</span></h5>";
                strShipping = coup.Shipping == "0" || coup.Shipping == "" ? "<span class='text-dec'>&#8377;100</span> <span class='text-green'>Free</span>" : "<span >&#8377;100</span>";

                strFinalPrice = coup.FinalAmount.ToString();
            }
            else
            {
                Response.Redirect("/cart.aspx");
            }

            //#region Code Coupon
            //lblCoupon.Text = "";
            //CouponCode coupon = CouponCode.GetValidCoupon(conGV, txtCoupon.Text, CommonClass.ISTINIDAtime().ToString("dd/MMM/yyyy")).FirstOrDefault();
            //if (coupon != null)
            //{
            //    if (coupon.CouponType == "All")
            //    {
            //        foreach (CartDetails cd in cart)
            //        {
            //            decimal p1 = Convert.ToDecimal(cd.DiscountPrice == "" ? "0" : cd.DiscountPrice);
            //            decimal qty = Convert.ToDecimal(cd.Qty);
            //            price += (p1 * qty);
            //        }
            //        decimal used = 0, minValue = 0, maxValue = 0;
            //        decimal.TryParse(coupon.MinimumOrder, out minValue);
            //        decimal.TryParse(coupon.MaximumOrder, out maxValue);
            //        decimal.TryParse(coupon.UsedNo, out used);
            //        decimal maxUse = 0;
            //        decimal.TryParse(coupon.NoOfUsages, out maxUse);
            //        if (used < maxUse)
            //        {
            //            if (price >= minValue)
            //            {
            //                decimal.TryParse(Convert.ToString(coupon.CouponValue), out dis);
            //                lblCoupon.Text = "Coupon code applied successfully.";
            //                lblCoupon.ForeColor = System.Drawing.Color.Green;
            //            }
            //            else
            //            {
            //                lblCoupon.Text = "Invalid coupon code.";
            //                lblCoupon.ForeColor = System.Drawing.Color.Red;
            //            }
            //            //if (price >= minValue && price <= maxValue)
            //            //{
            //            //}
            //            //else
            //            //{
            //            //    lblCoupon.Text = "Invalid coupon code.";
            //            //    lblCoupon.ForeColor = System.Drawing.Color.Red;
            //            //}
            //        }
            //        else
            //        {
            //            lblCoupon.Text = "Invalid coupon code.";
            //            lblCoupon.ForeColor = System.Drawing.Color.Red;
            //        }
            //    }
            //    else if (coupon.CouponType == "Products")
            //    {
            //        Response.Write(coupon.ProductName);
            //        if (coupon.ProductName == "All")
            //        {
            //            foreach (CartDetails cd in cart)
            //            {
            //                decimal p1 = Convert.ToDecimal(cd.DiscountPrice == "" ? "0" : cd.DiscountPrice);
            //                decimal qty = Convert.ToDecimal(cd.Qty);
            //                price += (p1 * qty);
            //            }
            //            decimal used = 0, minValue = 0, maxValue = 0;
            //            decimal.TryParse(coupon.MinimumOrder, out minValue);
            //            decimal.TryParse(coupon.MaximumOrder, out maxValue);
            //            decimal.TryParse(coupon.UsedNo, out used);
            //            decimal maxUse = 0;
            //            decimal.TryParse(coupon.NoOfUsages, out maxUse);
            //            if (used < maxUse)
            //            {
            //                if (price >= minValue)
            //                {
            //                    decimal.TryParse(Convert.ToString(coupon.CouponValue), out dis);
            //                    lblCoupon.Text = "Coupon code applied successfully.";
            //                    lblCoupon.ForeColor = System.Drawing.Color.Green;
            //                }
            //                else
            //                {
            //                    lblCoupon.Text = "Invalid coupon code.";
            //                    lblCoupon.ForeColor = System.Drawing.Color.Red;
            //                }
            //                //if (price >= minValue && price <= maxValue)
            //                //{
            //                //    decimal.TryParse(Convert.ToString(coupon.CouponValue), out dis);
            //                //    lblCoupon.Text = "Coupon code applied successfully.";
            //                //    lblCoupon.ForeColor = System.Drawing.Color.Green;
            //                //}
            //                //else
            //                //{
            //                //    lblCoupon.Text = "Invalid coupon code.";
            //                //    lblCoupon.ForeColor = System.Drawing.Color.Red;
            //                //}
            //            }
            //            else
            //            {
            //                lblCoupon.Text = "Invalid coupon code.";
            //                lblCoupon.ForeColor = System.Drawing.Color.Red;
            //            }
            //        }
            //        else
            //        {
            //            foreach (CartDetails cd in cart)
            //            {
            //                decimal p1 = Convert.ToDecimal(cd.DiscountPrice == "" ? "0" : cd.DiscountPrice);
            //                decimal qty = Convert.ToDecimal(cd.Qty);
            //                price += (p1 * qty);
            //                decimal tempDis = 0;
            //                if (cd.ProductName.ToLower() == coupon.ProductName.ToLower())
            //                {
            //                    decimal used = 0, minValue = 0, maxValue = 0;
            //                    decimal.TryParse(coupon.MinimumOrder, out minValue);
            //                    decimal.TryParse(coupon.MaximumOrder, out maxValue);
            //                    decimal.TryParse(coupon.UsedNo, out used);
            //                    decimal maxUse = 0;
            //                    decimal.TryParse(coupon.NoOfUsages, out maxUse);
            //                    if (used < maxUse)
            //                    {
            //                        decimal.TryParse(Convert.ToString(coupon.CouponValue), out tempDis);
            //                        //if (price >= minValue && price <= maxValue)
            //                        //{
            //                        //    decimal.TryParse(Convert.ToString(coupon.CouponValue), out tempDis);
            //                        //}
            //                    }
            //                }
            //                dis += tempDis;
            //            }
            //            if (dis == 0)
            //            {
            //                lblCoupon.Text = "Invalid coupon code.";
            //                lblCoupon.ForeColor = System.Drawing.Color.Red;
            //            }
            //            else
            //            {
            //                lblCoupon.Text = "Coupon code applied successfully.";
            //                lblCoupon.ForeColor = System.Drawing.Color.Green;
            //            }
            //        }
            //    }
            //}
            //else
            //{
            //    foreach (CartDetails cd in cart)
            //    {
            //        decimal p1 = Convert.ToDecimal(cd.DiscountPrice == "" ? "0" : cd.DiscountPrice);
            //        decimal qty = Convert.ToDecimal(cd.Qty);
            //        price += (p1 * qty);
            //    }
            //    if (txtCoupon.Text != "")
            //    {
            //        lblCoupon.Text = "Invalid coupon code.";
            //        lblCoupon.ForeColor = System.Drawing.Color.Red;
            //    }
            //}
            //txtCoupon.Focus();
            //#endregion
            //decimal dis = txtCoupon.Text == "" ? 0 : ApplyCouponCode(price);

        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "BindCartDetails", ex.Message);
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
    [WebMethod(EnableSession = true)]
    public static string ApplyCoupon(string coupon)
    {
        SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
        string x = "";
        try
        {
            DataSet dt = new DataSet();
            SqlCommand cmd = new SqlCommand("select * from CouponCode where CouponCod='" + coupon + "' where Status='Active'   select COUNT(Id) as mid from orders where Coupon='" + coupon + "'", conGV);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            if (dt.Tables[1].Rows.Count > 0 && dt.Tables[0].Rows.Count > 0)
            {
                if (Convert.ToDecimal(dt.Tables[1].Rows[0]["mid"]) > Convert.ToDecimal(dt.Tables[0].Rows[0]["NoOfUsages"]))
                {
                    x = "" + "|" + "More";
                }
                else
                {
                    if (dt.Tables[0].Rows.Count > 0)
                    {
                        DateTime ct = CommonClass.ISTINIDAtime();
                        DateTime et = Convert.ToDateTime(dt.Tables[0].Rows[0]["ExpireyDate"]);
                        if (dt.Tables[0].Rows.Count > 0)
                        {
                            x = "Success" + "|" + Convert.ToString(dt.Tables[0].Rows[0]["CouponValue"]) + "|" + Convert.ToString(dt.Tables[0].Rows[0]["CouponCod"]);
                        }
                        else
                        {
                            x = "" + "|" + "Exists";
                        }

                    }
                    else
                    {
                        x = "" + "|" + "Exists";
                    }
                }
            }
            else
            {
                if (dt.Tables[0].Rows.Count > 0)
                {
                    DateTime ct = CommonClass.ISTINIDAtime();
                    DateTime et = Convert.ToDateTime(dt.Tables[0].Rows[0]["ExpireyDate"]);

                    if (Convert.ToDateTime(ct.ToString("dd/MM/yyyy")) < Convert.ToDateTime(et.ToString("dd/MM/yyyy")))
                    {
                        if (dt.Tables[0].Rows.Count > 0)
                        {
                            x = "Success" + "|" + Convert.ToString(dt.Tables[0].Rows[0]["CouponValue"]) + "|" + Convert.ToString(dt.Tables[0].Rows[0]["CouponCod"]);
                        }
                        else
                        {
                            x = "" + "|" + "Exists";
                        }
                    }
                    else
                    {
                        x = "" + "|" + "Expire";
                    }
                }
                else
                {
                    x = "" + "|" + "Exists";
                }
            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "ApplyCoupon", ex.Message);
        }
        return x;
    }
    [WebMethod(EnableSession = true)]
    public static string GetCoupons(string tot)
    {
        SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
        string x = "", y = "";
        try
        {
            List<CouponCode> coupons = CouponCode.GetAllCouponCode(conGV).OrderByDescending(x1 => x1.Id).ToList();
            if (coupons.Count > 0)
            {
                foreach (CouponCode dr in coupons)
                {
                    string style = "", st = "";
                    if (Convert.ToDecimal(dr.MaximumOrder) == 0)
                    {
                        if (Convert.ToDecimal(tot) >= Convert.ToDecimal(dr.MinimumOrder))
                        {
                            style = "apply";
                            st = "style='color:blue;text-decoration:underline;'";
                        }
                        else
                        {
                            style = "";
                            st = "";
                        }
                    }
                    else
                    {
                        if (Convert.ToDecimal(tot) >= Convert.ToDecimal(dr.MinimumOrder) && Convert.ToDecimal(tot) < Convert.ToDecimal(dr.MaximumOrder))
                        {
                            style = "apply";
                            st = "style='color:blue;text-decoration:underline;'";
                        }
                        else
                        {
                            style = "";
                            st = "";
                        }
                    }

                    y = "Success" + "|";
                    x += @"<tr><td class='" + style + @"' id='" + dr.CouponCod + @"' " + st + @">" + dr.CouponCod + @"</td><td>" + dr.Description + @"</td><td>" + dr.CouponValue + @" %</td></tr>";
                }
            }
            else
            {
                y = "Fail" + "|";
                x = "Fail" + "|" + "<tr>No Coupons Available For This Order</tr>";
            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "ApplyCoupon", ex.Message);
        }
        return y + x;
    }
    protected void btnPlaceOrder_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            if (Page.IsValid)
            {
                AppliedCoupon coup = new AppliedCoupon();
                decimal actualSubTotal = 0, subTotal = 0, ship = 0, couponAmount = 0;

                List<CartDetails> cart = CartDetails.GetCartDetails(conGV);
                ShipingCharges shp = ShipingCharges.GetAllShippingCodes(conGV).FirstOrDefault();
                string oid = DateTime.Now.ToString("ddmmyyyyhhmmss");
                string oGuid = Guid.NewGuid().ToString();
                string uid = HttpContext.Current.Request.Cookies["hc_i"] == null ? HttpContext.Current.Request.Cookies["hc_v"].Value : HttpContext.Current.Request.Cookies["hc_i"].Value;

                string bType = "Guest";
                string payType = rblPayment.SelectedIndex == 0 ? "Payment Gateway" : "COD20";

                string ipAddress = CommonClass.IPAddress();
                DateTime orderedOn = CommonClass.ISTINIDAtime();

                //order items table
                foreach (CartDetails cd in cart)
                {
                    decimal prc = 0, actPrc = 0;
                    decimal.TryParse(cd.DiscountPrice, out prc);
                    decimal.TryParse(cd.ActualPrice, out actPrc);
                    subTotal += (prc * cd.Qty);
                    actualSubTotal += (actPrc * cd.Qty);

                    OrderDetails order = new OrderDetails();
                    order.OrderId = oGuid;
                    order.ProductId = cd.ProductId.ToString();
                    order.ProductName = cd.ProductName;
                    order.Price = cd.DiscountPrice;
                    order.PriceId = cd.PriceId.ToString();
                    order.Quantity = cd.Qty.ToString();
                    int cmdItem1 = OrderDetails.CreateOrderDetails(conGV, order);
                }

                ProCouponCode pdc = ProCouponCode.GetValidCoupon(conGV, txtCoupon.Text).SingleOrDefault();
                coup.ActSubTotal = actualSubTotal.ToString();
                coup.SubTotal = subTotal.ToString();
                coup.TotalSavings = (actualSubTotal - subTotal).ToString();
                coup.Shipping = subTotal >= 999 ? "0" : "100";
                ship = subTotal >= 999 ? 0 : 100;

                if (pdc != null)
                {
                    decimal used = 0, minValue = 0;
                    decimal.TryParse(pdc.MinimumOrder, out minValue);
                    decimal.TryParse(pdc.UsedNo, out used);
                    decimal maxUse = 0;
                    decimal.TryParse(pdc.NoOfUsages, out maxUse);


                    if (pdc.CouponValueType == "Percentage")
                    {
                        decimal per = 0;
                        decimal.TryParse(pdc.CouponValue, out per);
                        couponAmount = subTotal * (per / (decimal)100);
                    }
                    else if (pdc.CouponValueType == "Value")
                    {
                        decimal.TryParse(pdc.CouponValue, out couponAmount);
                    }
                    coup.Discount = couponAmount.ToString();
                    coup.FinalAmount = subTotal >= 999 ? (subTotal - couponAmount).ToString() : ((subTotal - couponAmount) + 100).ToString();
                    coup.CouponStatus = "Valid";
                    coup.TotalSavings = subTotal >= 999 ? ((actualSubTotal - subTotal) + couponAmount + 100).ToString() : ((actualSubTotal - subTotal) + couponAmount).ToString();
                    coup.Shipping = subTotal >= 999 ? "0" : "100";
                    //coupon expiry check
                    if (pdc.ExpireyDate.Date < TimeStamps.UTCTime().Date)
                    {
                        coup.FinalAmount = subTotal >= 999 ? subTotal.ToString() : (subTotal + 100).ToString();
                        coup.Discount = "0";
                        coup.CouponStatus = "Coupon Expired";
                    }

                    //coupon minimum order value
                    if (subTotal < minValue)
                    {
                        coup.FinalAmount = subTotal >= 999 ? subTotal.ToString() : (subTotal + 100).ToString();
                        coup.Discount = "0";
                        couponAmount = 0;
                        coup.TotalSavings = subTotal >= 999 ? ((actualSubTotal - subTotal) + couponAmount + 100).ToString() : ((actualSubTotal - subTotal) + couponAmount).ToString();

                        coup.CouponStatus = "Minimum Order Value Should be &#8377;" + minValue;
                    }

                    //cart amount should be greater than coupon value
                    if (subTotal < couponAmount)
                    {
                        coup.FinalAmount = subTotal >= 999 ? subTotal.ToString() : (subTotal + 100).ToString();
                        coup.Discount = "0";
                        coup.CouponStatus = "Cart Amount Should Be Greater Than Coupon Amount";
                    }

                    if (pdc.CouponType == "Products")
                    {
                        foreach (CartDetails cd in cart)
                        {
                            //check if other products are there in cart
                            if (cd.ProductName != pdc.ProductName)
                            {
                                coup.FinalAmount = subTotal >= 999 ? subTotal.ToString() : (subTotal + 100).ToString();
                                coup.Discount = "0";
                                coup.CouponStatus = "Coupon Can Not Be Applied To Some Product In Cart";
                            }
                        }
                    }
                }
                else
                {
                    coup.FinalAmount = subTotal >= 999 ? subTotal.ToString() : (subTotal + 100).ToString();
                    coup.Discount = "0";
                    coup.CouponStatus = "Invalid Coupon Code";
                }
                if (coup.CouponStatus == "Valid")
                {
                    strCError = "";
                    strCSuccess = "Coupon Applied Successfully";
                    strNoCoupon = "No";
                    strAppliedCoupon = "Yes";
                    strAppliedCouponText = "&nbsp; Code " + txtCoupon.Text + " applied!";
                }
                else
                {
                    strCError = txtCoupon.Text == "" ? "" : coup.CouponStatus;
                    strCSuccess = "";
                    strNoCoupon = "Yes";
                    strAppliedCoupon = "No";
                    strAppliedCouponText = "Yes";
                    strTotalSaving = "&nbsp; Code " + txtCoupon.Text + " applied!";
                }

                strTotalSaving = "You are saving &#8377;" + coup.TotalSavings + " on this order";

                strSubtotal = subTotal.ToString();
                strActualSubTotal = strActualSubTotal.ToString();
                strDiscount = coup.Discount == "0" || coup.Discount == "" ? "" : @"<h5 class='headsec'>Coupon Discount</h5>
                                        <h5 class='detailsec'><span class='text-green '>-&#8377;" + coup.Discount + @"</span></h5>";
                strShipping = coup.Shipping == "0" || coup.Shipping == "" ? "<span class='text-dec'>&#8377;100</span> <span class='text-green'>Free</span>" : "<span >&#8377;100</span>";

                strFinalPrice = coup.FinalAmount.ToString();


                decimal finalPrice = ((subTotal + ship) - couponAmount);

                decimal adv = 0, blnc = 0;

                if (payType.ToLower() == "cod20")
                {
                    adv = Math.Round((finalPrice / (decimal)100) * 20);
                    blnc = Math.Round(finalPrice - adv);
                }
                else
                {
                    adv = Math.Round(finalPrice);
                    blnc = 0;
                }
                //buyer table
                Buyers buyers = new Buyers();
                buyers.BuyerId = uid;
                buyers.OrderId = oGuid;
                buyers.BuyerType = bType;
                buyers.Name = txtNameC.Text;
                buyers.Contact = txtCnoC.Text;
                buyers.AltContact = txtAlt.Text;
                buyers.Email = txtEmailC.Text;
                buyers.HouseNo = txtFlat.Text;
                buyers.Locality = txtLocality.Text;
                buyers.State = txtState.Text;
                buyers.City = txtCity.Text;
                buyers.Country = txtCountry.Text;
                buyers.LandMark = txtLoc.Text;
                buyers.Pincode = txtPin.Text;
                buyers.RecCno = "";
                buyers.RecName = "";
                buyers.Status = "Active";
                buyers.AddedOn = CommonClass.ISTINIDAtime();
                buyers.AddedIP = CommonClass.IPAddress();
                int cmdBuyer1 = Buyers.InsertBuyers(conGV, buyers);

                //Order table
                Orders ord = new Orders();
                ord.OrderId = oGuid;
                ord.BookingNo = oid;
                ord.UserGuid = uid;
                ord.Name = txtNameC.Text;
                ord.Email = txtEmailC.Text;
                ord.Contact = txtCnoC.Text;
                ord.Pax = "";
                ord.PaymentStatus = payType.ToLower() == "cod20" ? "Initiated" : "Initiated";
                ord.BookingStatus = payType.ToLower() == "cod20" ? "Initiated" : "Initiated";
                ord.SubTotal = Convert.ToString(subTotal);
                ord.TotalPrice = Convert.ToString(finalPrice);
                ord.Discount = Convert.ToString(couponAmount);
                ord.PaymentMode = payType;
                ord.ShipAmt = Convert.ToString(ship);
                ord.PaymentId = "";
                ord.Coupon = couponAmount > 0 ? txtCoupon.Text : "";
                ord.Tax = "0";
                ord.TaxPer = "0";
                ord.CourierName = "";
                ord.TrackNo = "";
                ord.WebSite = "";
                ord.MaxId = Orders.GetOMax(conGV);
                ord.Status = payType.ToLower() == "cod20" ? "Initiated" : "Initiated";
                ord.AddedOn = orderedOn;
                ord.AddedIp = ipAddress;
                ord.LastUpdatedOn = orderedOn.ToString();
                ord.AdvanceAmount = Convert.ToString(adv);
                ord.BalanceAmount = Convert.ToString(blnc);
                ord.Active = "Yes";
                int cmdOrder1 = Orders.CreateOrderDetails(conGV, ord);
                if (cmdOrder1 > 0)
                {
                    //Response.Redirect("pay-now.aspx?o=" + oGuid);
                    Response.Redirect("cc-payment-now.aspx?order=" + oGuid);

                }
                else
                {
                    lblStatus.Text = "There is som problem now. Please btry after some time";
                    lblStatus.Attributes.Add("class", "alert alert-danger");
                }
            }
        }
        catch (Exception ex)
        {
            lblStatus.Text = "There is som problem now. Please btry after some time";
            lblStatus.Attributes.Add("class", "alert alert-danger");
            CommonClass.CaptureException(Request.Url.PathAndQuery, "btnProceed_Click", ex.Message);
        }
    }
    public string PackageDetails(string bid)
    {
        string pck = "";
        try
        {

            string query = "Select b.*, p.ProductName from OrderDetails as b inner join ProductDetails as p on p.Id = b.ProductId where b.OrderId =@OrderId";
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
            CustomerOrder customer = CustomerOrder.GetAllOrdersWithCustDetails(conGV, bid).FirstOrDefault();
            //string query = "Select o.*,b.HouseNo,b.Locality,b.City,b.PinCode, b.Name as Name1, b.Email as Email1, b.Contact as Contact1 from Orders o inner join Buyers b on b.OrderId=o.OrderId where o.OrderId=@OrderId ";
            //SqlCommand cmd = new SqlCommand(query, conGV);
            //cmd.Parameters.AddWithValue("@OrderId", SqlDbType.NVarChar).Value = bid;
            //SqlDataAdapter sda = new SqlDataAdapter(cmd);
            //DataTable dt = new DataTable();
            //sda.Fill(dt);
            if (customer != null)
            {
                if (customer.Discount != "")
                {
                    dis = @"<tr><td colspan='3' align='right'>Discount</td><td align='center'>₹" + customer.Discount + @"</td></tr>";
                }
                else
                {
                    dis = "";
                }

                string package = PackageDetails(Convert.ToString(customer.OrderId));
                string table = "<table width='100%' border='1'><tr style='background: #c07003;color: #fff;text-align:center'><th>Item</th><th>Quantity</th><th>Price</th><th>Total</th></tr>" + package + "<tr><td colspan='3' align='right'>Sub Total</td><td align='center'>₹" + customer.SubTotal + @"</td></tr><tr><td colspan='3' align='right'>Shipping Charge</td><td align='center'>₹" + customer.ShipAmt + @"</td></tr>" + dis + @"<tr><td colspan='3' align='right'>Order Total</td><td align='center'>₹" + customer.TotalPrice + @"</td></tr></table>";

                ///Text message
                //CommonClass.SendOrderSuccessFull(Convert.ToString(dt.Rows[0]["Name"]), Convert.ToString(dt.Rows[0]["Contact"]), Convert.ToString(dt.Rows[0]["BookingNo"]));

                ///Email
                CommonClass.BookingConfirmed(Convert.ToString(customer.BookingNo), table + "<br />", Convert.ToString(customer.Name1), Convert.ToString(customer.Email1), Convert.ToString(customer.Contact1), Convert.ToString(customer.TotalPrice), Convert.ToString(customer.HouseNo), Convert.ToString(customer.Locality), Convert.ToString(customer.City), Convert.ToString(customer.PinCode), Convert.ToString(customer.AddedOn));
                CommonClass.BookingConfirmedAdmin(Convert.ToString(customer.BookingNo), table + "<br />", Convert.ToString(customer.Name1), Convert.ToString(customer.Email1), Convert.ToString(customer.Contact1), Convert.ToString(customer.TotalPrice), Convert.ToString(customer.HouseNo), Convert.ToString(customer.Locality), Convert.ToString(customer.City), Convert.ToString(customer.PinCode), Convert.ToString(customer.AddedOn));

            }
        }
        catch (Exception ex)
        {

        }
    }
    protected void btnApply_Click(object sender, EventArgs e)
    {
        BindCartDetails();
    }



}