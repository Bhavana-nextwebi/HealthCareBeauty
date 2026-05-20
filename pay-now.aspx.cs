using Razorpay.Api;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class pay_now : System.Web.UI.Page
{
    public string orderIdd = "", buyerEmail = "", BuyerMobile = "", buyerAmount = "", buyerName = "", paybleAmount = "", strSubtotal="", strDiscount="", strShipping="", strFinalPrice="", strWellness="";
    public string strSkinCare = "", strHealthCare = "", strTags="", strPills = "", strSoaps = "", strCreams = "", strBnrs = "", strSupplements = "", strInjections = "", strByBrands = "", strBnrsM = "", strAntiAge = "", strLink = "";

    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ToString());
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["o"] == null)
        {
            Response.Redirect("/");
        }
        try
        {
            double cost = 0;
            string orderid = Convert.ToString(Request.QueryString["o"]);
            Session["orderid"] = orderid;
            string cart = string.Empty;

            DataSet oDs = new DataSet();
            SqlDataAdapter sDa;
            SqlCommand cmd = new SqlCommand("select UserGuid as buyer_id,TotalPrice,Discount,ShipAmt,SubTotal, AdvanceAmount as order_price from orders where OrderId = @orderid select p.ProductName as name,o.Quantity as qty,o.Price from OrderDetails o inner join ProductDetails p on p.Id=o.ProductId and o.OrderId=@orderid", conGV);
            cmd.Parameters.AddWithValue("@orderid", SqlDbType.VarChar).Value = Convert.ToString(Request.QueryString["o"]);
            sDa = new SqlDataAdapter(cmd);
            conGV.Close();
            sDa.Fill(oDs);
            if (oDs.Tables[0].Rows.Count > 0 && Convert.ToString(oDs.Tables[0].Rows[0][0]) != "")
            {
                cost = (double.Parse(Convert.ToString(oDs.Tables[0].Rows[0]["order_price"])));
                strSubtotal = Convert.ToString(oDs.Tables[0].Rows[0]["SubTotal"]);
                strShipping = Convert.ToString(oDs.Tables[0].Rows[0]["ShipAmt"]);
                strDiscount = Convert.ToString(oDs.Tables[0].Rows[0]["Discount"]);
                strFinalPrice = Convert.ToString(oDs.Tables[0].Rows[0]["TotalPrice"]);
                string buyer = "Select * from buyers where BuyerId=@BuyerId and OrderId=@OrderId";
                SqlCommand buyerCMD = new SqlCommand(buyer, conGV);
                buyerCMD.Parameters.AddWithValue("@OrderId", SqlDbType.VarChar).Value = Convert.ToString(Request.QueryString["o"]);
                buyerCMD.Parameters.AddWithValue("@BuyerId", SqlDbType.VarChar).Value = Convert.ToString(oDs.Tables[0].Rows[0]["buyer_id"]);
                SqlDataAdapter buyerSDA = new SqlDataAdapter(buyerCMD);
                DataTable dtbuyer = new DataTable();
                buyerSDA.Fill(dtbuyer);
                if (dtbuyer.Rows.Count > 0)
                {
                    buyerEmail = dtbuyer.Rows[0]["Email"].ToString();
                    buyerName = dtbuyer.Rows[0]["Name"].ToString();
                    BuyerMobile = dtbuyer.Rows[0]["Contact"].ToString();
                }
                paybleAmount = cost.ToString(); ;
                buyerAmount = (cost * 100).ToString();

                Session["payble"] = buyerAmount;

                Dictionary<string, object> input = new Dictionary<string, object>();
                input.Add("amount", buyerAmount); // this amount should be same as transaction amount
                input.Add("currency", "INR");
                input.Add("receipt", orderid);
                input.Add("payment_capture", 1);


                //string key = "rzp_test_SwSH6XEx7FW5TT";
                //string secret = "5PjjEviaxo8jt7gRqaCDfVkG";
                string key = "rzp_live_fdLBVg2qORT29J";
                string secret = "HdTizOcN54hEBYbFJucbwWKI";
                RazorpayClient client = new RazorpayClient(key, secret);

                ServicePointManager.Expect100Continue = true;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                Razorpay.Api.Order order = client.Order.Create(input);
                orderIdd = order["id"].ToString();
            }
            GetBrands();
            BindAllTags();
            GetAllCategory();
        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
        }
    }
    public void GetAllCategory()
    {
        try
        {
            List<Category> categories = Category.GetAllCategory(conGV);
            if (categories.Count > 0)
            {

                strSkinCare = @"<ul class='sub-menu'>
                                        " + GetSubCategory("Skin Whitening Products") + @"
                                        </ul>";
                strHealthCare = @"<ul class='sub-menu'>
                                        " + GetSubCategory("Weight Management") + @"
                                        </ul>";
                strSupplements = @"<ul class='sub-menu left'>
                                        " + GetSubCategory("Supplements") + @"
                                        </ul>";
                strWellness = @"<ul class='sub-menu left'>
                                        " + GetWelnesSubCategory("Wellness Products") + @"
                                        </ul>";
                strInjections = @"<ul class='sub-menu left'>
                                        " + GetSubCategory("Injections") + @"
                                        </ul>";
            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "GetAllCategory", ex.Message);
        }
    }
    public string GetBrands()
    {
        string x = "";
        try
        {
            List<Brand> lstBrand = Brand.GetAllBrand(conGV);
            if (lstBrand.Count > 0)
            {
                int rows = 1;
                string tags = "";
                foreach (Brand dr in lstBrand)
                {
                    string url = "/brands/" + dr.BrandUrl.ToString().ToLower();
                    tags += @"<p><a href='" + url + "' class='dez-page'>" + dr.BrandName.ToString() + "</a></p>";

                    if (rows % (Math.Round(lstBrand.Count / (decimal)5) + 1) == 0 || lstBrand.Count == rows)
                    {
                        strByBrands += "<li>" + tags + "</li>";
                        tags = "";
                    }
                    string fLetter = Convert.ToString(dr.BrandName).Length > 0 ? Convert.ToString(dr.BrandName).Substring(0, 1) : Convert.ToString(dr.BrandName);


                    //strBrandsFooter += @"<div><p>" + fLetter + @" : <a href='" + url + @"'>" + Convert.ToString(dr.BrandName) + @"</a></p></div>";

                    rows++;
                }
            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "GetSubCategory", ex.Message);
        }
        return x;
    }
    public string GetSubCategory(string cat)
    {
        string x = "";
        try
        {
            List<SubCategory> lstSubcatg = SubCategory.GetAllSubCategory(conGV).Where(y => y.CategoryName == cat).ToList();

            if (lstSubcatg.Count > 0)
            {
                foreach (SubCategory dr in lstSubcatg)
                {
                    string url = "/" + CommonClass.seourl(dr.CategoryName.ToString()).ToLower() + "/" + CommonClass.seourl(dr.SubCategoryName.ToString()).ToLower();
                    x += "<li><a href='" + url + @"' class='dez-page'>" + dr.SubCategoryName + @"</a></li>";
                }
            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "GetSubCategory", ex.Message);
        }
        return x;
    }
    public void BindAllTags()
    {
        try
        {
            List<Tag> lstTag = Tag.GetAllTags(conGV);
            if (lstTag.Count > 0)
            {
                int rows = 1;
                string tags = "";
                foreach (Tag dr in lstTag)
                {
                    string url = "/category/" + dr.TagUrl.ToLower();
                    tags += @"<p><a href='" + url + "' class='dez-page'>" + dr.TagName.ToString() + "</a></p>";

                    if (rows % (Math.Round(lstTag.Count / (decimal)4) + 1) == 0 || lstTag.Count == rows)
                    {
                        strTags += "<li>" + tags + "</li>";
                        tags = "";
                    }
                    rows++;
                }
            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "GetCategory", ex.Message);
        }
    }

    public string GetWelnesSubCategory(string cat)
    {
        string x = "";
        try
        {
            List<SubCategory> lstSubcatg = SubCategory.GetAllSubCategory(conGV).Where(y => y.CategoryName == cat).OrderBy(s => s.SubCategoryName).ToList();

            if (lstSubcatg.Count > 0)
            {
                foreach (SubCategory dr in lstSubcatg)
                {
                    string url = "/" + CommonClass.seourl(dr.CategoryName.ToString()).ToLower() + "/" + CommonClass.seourl(dr.SubCategoryName.ToString()).ToLower();
                    x += "<li><a href='" + url + @"' class='dez-page'>" + dr.SubCategoryName + @"</a></li>";
                }
            }
            else
            {
                displaywell.Visible = false;
            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "GetWelnesSubCategory", ex.Message);
        }
        return x;
    }
    public void BindCartDetails(string discou)
    {
        try
        {
            decimal dis = 0;
            decimal.TryParse(discou, out dis);
            decimal price = 0;
            List<CartDetails> cart = CartDetails.GetCartDetails(conGV);
            foreach (CartDetails cd in cart)
            {
                decimal p1 = Convert.ToDecimal(cd.DiscountPrice == "" ? "0" : cd.DiscountPrice);
                decimal qty = Convert.ToDecimal(cd.Qty);
                price += (p1 * qty);
            }
            decimal ship = price >= 2000 ? 0 : Convert.ToDecimal(70);
            strSubtotal = price.ToString();
            strDiscount = dis.ToString();
            strShipping = ship.ToString();
            strFinalPrice = ((price + ship) - dis).ToString();
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "BindCartDetails", ex.Message);
        }
    }
}