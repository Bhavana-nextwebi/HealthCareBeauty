using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;

public partial class cc_payment_now : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ToString());
    public string strSkinCare = "", strHealthCare = "", strWellness = "", strname = "", strProducts = "", strvata = "", strpitta = "", strkapha = "", strTags = "",
         strPills = "", strSoaps = "", strBrandsFooter = "", strCreams = "", strBnrs = "", strSupplements = "", strInjections = "", strByBrands = "", strBnrsM = "", strAntiAge = "", strLink = "";
    public string sDate = "", eDate = "", strBackgroundColor = "", strTxtColor = "", strAnimationColo = "", strOfferText = "", strGradient = "";
    public DateTime strStartDate, strEndDate;

    public string strScrollText = "", strMobLogin = "", strDeskLogin = "", strDeskText = "", strMobLogText = "", StrMenuBrand = "", strOrders = "", strDeskNavCategory = "", strMobNavCategories = "", strMenuCat = "";
    public string strDeskNavBrand = "";

    public string StrMarchentId = "", orderguid = "", StrOrderId = "", StrAmount = "", StrBillingAddress = "", StrShippinginfo = "";
    public string StrTid = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            CreateVisitedUser();
            if (Request.Cookies["user_guid"] != null)
            {
                GetDetails();
                //bflog.Visible = false;
                //Log.Visible = true;
            }
            else
            {
                //bflog.Visible = true;
                //Log.Visible = false;
            }
            //SkinWhietingPills();
            //SkinWhietingSoaps();
            //SkinWhietingCreams();
            //SkinWhiteningInjections();

        }
        GetAllCategory();
        BindAllTags();
        GetBrands();
        FestOfferTimer();
        GetCustomerDetails();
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
    public void SkinWhietingPills()
    {
        strPills = "";
        try
        {
            List<ProductPricesWithDiscount> lstProduct = ProductPricesWithDiscount.GetAllProductsWithPrices(conGV).Where(x => x.SubCategory == "Skin Whitening Capsules").Take(10).ToList();

            if (lstProduct.Count > 0)
            {
                string x = "";
                int row = 1;
                string act = "active";
                foreach (ProductPricesWithDiscount dr in lstProduct)
                {
                    string stock = "";
                    if (dr.InStock.ToString() == "Yes")
                    {
                        stock = @" <p class='btn-add'><i class='fa fa-shopping-cart'></i><a href='javascript:void(0);' class='cartitemnew' id='" + dr.Id + @"'>Add to cart</a></p>";
                    }
                    else
                    {
                        stock = @"<p class='btn-add'><i class='fa fa-shopping-cart'></i> OUT OF STOCK</p>";
                    }

                    string pUrl = "/shop/" + CommonClass.seourl(dr.ProductName.ToString());
                    strPills += @"<div class='item p-a5 new-home-plists'>
                            <div class='col-item'>
                                <div class='testimonial-9'>
                                    <div class='photo'>
                                        <a href='" + pUrl + @"'>
                                            <img src='/" + dr.SmallImage + @"' class='img-responsive' title='" + Convert.ToString(dr.ImageTitle) + @"' alt='" + Convert.ToString(dr.AltTags) + @"'></a>
                                    </div>
                                    <div class='info'>
                                        <div class='row'>
                                            <div class='price col-md-12'>
                                                <h5 class='prod_title'>" + dr.ProductName.ToString() + @"</h5>
                                                <h5 class='price-text-color price-new'><strike>Rs. " + dr.ActualPrice + @"</strike>&nbsp;&nbsp;Rs. " + dr.DiscountPrice + @"</h5>
                                            </div>
                                            <div class='rating col-md-12'>
                                                <i class='price-text-color fa fa-star'></i><i class='price-text-color fa fa-star'></i>
                                                <i class='price-text-color fa fa-star'></i><i class='price-text-color fa fa-star'></i>
                                                <i class='fa fa-star'></i>
                                            </div>
                                        </div>
                                        <div class='separator clear-left'>
                                             " + stock + @"
                                           
                                        </div>
                                        <div class='clearfix'>
                                        </div>
                                    </div>

                                </div>
                            </div>
                        </div>";


                    row++;
                }
            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "SkinWhietingPills", ex.Message);
        }
    }
    public void SkinWhietingSoaps()
    {
        strSoaps = "";
        try
        {
            List<ProductPricesWithDiscount> lstProduct = ProductPricesWithDiscount.GetAllProductsWithPrices(conGV).Where(x => x.SubCategory == "Skin Whitening Soaps").Take(10).ToList();

            if (lstProduct.Count > 0)
            {
                string x = "";
                int row = 1;
                string act = "active";
                foreach (ProductPricesWithDiscount dr in lstProduct)
                {
                    string stock = "";
                    if (dr.InStock.ToString() == "Yes")
                    {
                        stock = @" <p class='btn-add'><i class='fa fa-shopping-cart'></i><a href='javascript:void(0);' class='cartitemnew' id='" + dr.Id + @"'>Add to cart</a></p>";
                    }
                    else
                    {
                        stock = @"<p class='btn-add'><i class='fa fa-shopping-cart'></i> OUT OF STOCK</p>";
                    }

                    string pUrl = "/shop/" + CommonClass.seourl(dr.ProductName.ToString());
                    strSoaps += @"<div class='item p-a5 new-home-plists'>
                            <div class='col-item'>
                                <div class='testimonial-9'>
                                    <div class='photo'>
                                        <a href='" + pUrl + @"'>
                                            <img src='/" + dr.SmallImage + @"' class='img-responsive' title='" + Convert.ToString(dr.ImageTitle) + @"' alt='" + Convert.ToString(dr.AltTags) + @"'></a>
                                    </div>
                                    <div class='info'>
                                        <div class='row'>
                                            <div class='price col-md-12'>
                                                <h5 class='prod_title'>" + dr.ProductName.ToString() + @"</h5>
                                                <h5 class='price-text-color price-new'><strike>Rs. " + dr.ActualPrice + @"</strike>&nbsp;&nbsp;Rs. " + dr.DiscountPrice + @"</h5>
                                            </div>
                                            <div class='rating col-md-12'>
                                                <i class='price-text-color fa fa-star'></i><i class='price-text-color fa fa-star'></i>
                                                <i class='price-text-color fa fa-star'></i><i class='price-text-color fa fa-star'></i>
                                                <i class='fa fa-star'></i>
                                            </div>
                                        </div>
                                        <div class='separator clear-left'>
                                             " + stock + @"
                                           
                                        </div>
                                        <div class='clearfix'>
                                        </div>
                                    </div>

                                </div>
                            </div>
                        </div>";


                    row++;
                }
            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "SkinWhietingPills", ex.Message);
        }
    }
    public void SkinWhietingCreams()
    {
        strCreams = "";
        try
        {
            List<ProductPricesWithDiscount> lstProduct = ProductPricesWithDiscount.GetAllProductsWithPrices(conGV).Where(x => x.SubCategory == "Skin Whitening Creams").Take(10).ToList();

            if (lstProduct.Count > 0)
            {
                string x = "";
                int row = 1;
                string act = "active";
                foreach (ProductPricesWithDiscount dr in lstProduct)
                {
                    string stock = "";
                    if (dr.InStock.ToString() == "Yes")
                    {
                        stock = @" <p class='btn-add'><i class='fa fa-shopping-cart'></i><a href='javascript:void(0);' class='cartitemnew' id='" + dr.Id + @"'>Add to cart</a></p>";
                    }
                    else
                    {
                        stock = @"<p class='btn-add'><i class='fa fa-shopping-cart'></i> OUT OF STOCK</p>";
                    }

                    string pUrl = "/shop/" + CommonClass.seourl(dr.ProductName.ToString());
                    strCreams += @"<div class='item p-a5 new-home-plists'>
                            <div class='col-item'>
                                <div class='testimonial-9'>
                                    <div class='photo'>
                                        <a href='" + pUrl + @"'>
                                            <img src='/" + dr.SmallImage + @"' class='img-responsive' title='" + Convert.ToString(dr.ImageTitle) + @"' alt='" + Convert.ToString(dr.AltTags) + @"'></a>
                                    </div>
                                    <div class='info'>
                                        <div class='row'>
                                            <div class='price col-md-12'>
                                                <h5 class='prod_title'>" + dr.ProductName.ToString() + @"</h5>
                                                <h5 class='price-text-color price-new'><strike>Rs. " + dr.ActualPrice + @"</strike>&nbsp;&nbsp;Rs. " + dr.DiscountPrice + @"</h5>
                                            </div>
                                            <div class='rating col-md-12'>
                                                <i class='price-text-color fa fa-star'></i><i class='price-text-color fa fa-star'></i>
                                                <i class='price-text-color fa fa-star'></i><i class='price-text-color fa fa-star'></i>
                                                <i class='fa fa-star'></i>
                                            </div>
                                        </div>
                                        <div class='separator clear-left'>
                                             " + stock + @"
                                           
                                        </div>
                                        <div class='clearfix'>
                                        </div>
                                    </div>

                                </div>
                            </div>
                        </div>";


                    row++;
                }
            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "SkinWhietingPills", ex.Message);
        }
    }
    public void SkinWhiteningInjections()
    {
        strAntiAge = "";
        try
        {
            List<ProductPricesWithDiscount> lstProduct = ProductPricesWithDiscount.GetAllProductsWithPrices(conGV).Where(x => x.SubCategory == "Skin Whitening Injection").Take(10).ToList();

            if (lstProduct.Count > 0)
            {
                string x = "";
                int row = 1;
                string act = "active";
                foreach (ProductPricesWithDiscount dr in lstProduct)
                {
                    string stock = "";
                    if (dr.InStock.ToString() == "Yes")
                    {
                        stock = @" <p class='btn-add'><i class='fa fa-shopping-cart'></i><a href='javascript:void(0);' class='cartitemnew' id='" + dr.Id + @"'>Add to cart</a></p>";
                    }
                    else
                    {
                        stock = @"<p class='btn-add'><i class='fa fa-shopping-cart'></i> OUT OF STOCK</p>";
                    }

                    string pUrl = "/shop/" + CommonClass.seourl(dr.ProductName.ToString());
                    strAntiAge += @"<div class='item p-a5 new-home-plists'>
                            <div class='col-item'>
                                <div class='testimonial-9'>
                                    <div class='photo'>
                                        <a href='" + pUrl + @"'>
                                            <img src='/" + dr.SmallImage + @"' class='img-responsive' title='" + Convert.ToString(dr.ImageTitle) + @"' alt='" + Convert.ToString(dr.AltTags) + @"'></a>
                                    </div>
                                    <div class='info'>
                                        <div class='row'>
                                            <div class='price col-md-12'>
                                                <h5 class='prod_title'>" + dr.ProductName.ToString() + @"</h5>
                                                <h5 class='price-text-color price-new'><strike>Rs. " + dr.ActualPrice + @"</strike>&nbsp;&nbsp;Rs. " + dr.DiscountPrice + @"</h5>
                                            </div>
                                            <div class='rating col-md-12'>
                                                <i class='price-text-color fa fa-star'></i><i class='price-text-color fa fa-star'></i>
                                                <i class='price-text-color fa fa-star'></i><i class='price-text-color fa fa-star'></i>
                                                <i class='fa fa-star'></i>
                                            </div>
                                        </div>
                                        <div class='separator clear-left'>
                                             " + stock + @"
                                           
                                        </div>
                                        <div class='clearfix'>
                                        </div>
                                    </div>

                                </div>
                            </div>
                        </div>";


                    row++;
                }
            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "SkinWhietingPills", ex.Message);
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
                    string url = "/brands/" + dr.BrandUrl.ToLower().ToString();
                    tags += @"<p><a href='" + url + "' class='dez-page'>" + dr.BrandName.ToString() + "</a></p>";

                    if (rows % (Math.Round(lstBrand.Count / (decimal)5) + 1) == 0 || lstBrand.Count == rows)
                    {
                        strByBrands += "<li>" + tags + "</li>";
                        tags = "";
                    }
                    string fLetter = Convert.ToString(dr.BrandName).Length > 0 ? Convert.ToString(dr.BrandName).Substring(0, 1) : Convert.ToString(dr.BrandName);


                    strBrandsFooter += @"<div><p>" + fLetter + @" : <a href='" + url + @"'>" + Convert.ToString(dr.BrandName) + @"</a></p></div>";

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
                displaywellmobile.Visible = false;
            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "GetWelnesSubCategory", ex.Message);
        }
        return x;
    }
    public void FestOfferTimer()
    {
        try
        {
            DateTime date = CommonClass.ISTINIDAtime();
            List<FestivalTimer> festivalTimer = FestivalTimer.GetAllOfferTimer(conGV);
            if (festivalTimer.Count > 0)
            {
                strEndDate = Convert.ToDateTime(festivalTimer[0].OfferExpiryDate);
                if (strStartDate < date)
                {
                    myDiv.Visible = true;
                    strOfferText = Convert.ToString(festivalTimer[0].OfferText);
                    strBackgroundColor = Convert.ToString(festivalTimer[0].StripBackground);
                    strAnimationColo = Convert.ToString(festivalTimer[0].StripAnimation);
                    strTxtColor = Convert.ToString(festivalTimer[0].StripColor);
                    strGradient = Convert.ToString(festivalTimer[0].GradientColor);
                    sDate = strStartDate.ToString("MMM dd, yyy HH:mm:ss");
                    eDate = strEndDate.ToString("MMM dd, yyy HH:mm:ss");
                }
                else
                {
                    strEndDate = date;
                    myDiv.Visible = false;
                }
            }
            else
            {

            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "", ex.Message);
        }
    }
    protected void lnklogout_Click(object sender, EventArgs e)
    {
        Session.Abandon();
        Session.Clear();
        Response.Cookies["user_guid"].Expires = DateTime.Now.AddDays(-5);
        Response.Redirect("/");
    }
    public void GetDetails()
    {
        try
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand("select * from user_details where user_guid=@user_guid", conGV);
            cmd.Parameters.AddWithValue("@user_guid", SqlDbType.NVarChar).Value = Request.Cookies["user_guid"].Value.ToString();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                strname = dt.Rows[0]["Name"].ToString();
            }
        }
        catch (Exception ex)
        {

            throw;
        }
    }
    protected void lnkUnsubscribe_Click(object sender, EventArgs e)
    {
        try
        {
            SqlCommand cmd = new SqlCommand("update User_Details set Status='UnSubscribe' where User_Guid=@User_Guid", conGV);
            cmd.Parameters.AddWithValue("@User_Guid", SqlDbType.NVarChar).Value = Request.Cookies["user_guid"].Value.ToString();
            conGV.Open();
            int res = cmd.ExecuteNonQuery();
            conGV.Close();
            if (res > 0)
            {
                Session.Abandon();
                Session.Clear();
                Response.Cookies["user_guid"].Expires = DateTime.Now.AddDays(-5);
                Response.Redirect("/");
            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "lnkUnsubscribe_Click", ex.Message);
        }
    }
    public void CreateVisitedUser()
    {
        if (HttpContext.Current.Request.Cookies["hc_v"] == null)
        {
            HttpCookie cookie = new HttpCookie("hc_v");
            cookie.Value = Guid.NewGuid().ToString();
            cookie.Expires = CommonClass.ISTINIDAtime().AddDays(30);
            Response.Cookies.Add(cookie);
        }
    }
    #region Order details
    public void GetCustomerDetails()
    {
        try
        {
            var report = CustomerOrder.GetAllOrdersWithCustDetails(conGV, Request.QueryString["order"]).FirstOrDefault();
            if (report != null)
            {
                #region Transcation id 
 
                StrTid = Request.QueryString["order"];

                #endregion


            


                StrMarchentId = ConfigurationManager.AppSettings["MerchantID"];
                StrOrderId = report.OrderId;
                StrAmount = report.AdvanceAmount;


                #region billing address
                string bal = "";
                if (report.PaymentMode.ToLower() == "cod20")
                {
                    bal = "<li><div class='title'>Balance Amount	:</div><div class='inputDiv'><input type='text' name='balance_amount' value='" + report.BalanceAmount + @"' readonly/></div></li>";

                }


                StrBillingAddress = @"<li><div class='title'>Billing Name  :</div><div class='inputDiv'><input type='text' name='billing_name' value='" + report.Name1+ @"' readonly/></div></li>
		       	<li><div class='title'>Billing Address	:</div><div class='inputDiv'><input type='text' name='billing_address' value='" + report.HouseNo + @" " + report.Locality + @"' readonly/></div></li>
		        <li><div class='title'>Billing City	:</div><div class='inputDiv'><input type='text' name='billing_city' value='" + report.City + @"' readonly/></div></li>
		        <li><div class='title'>Billing State	:</div><div class='inputDiv'><input type='text' name='billing_state' value='" + report.State+ @"' readonly/></div></li>
		        <li><div class='title'>Billing Zip	:</div><div class='inputDiv'><input type='text' name='billing_zip' value='" + report.PinCode + @"' readonly/></div></li>
		        <li><div class='title'>Billing Country	:</div><div class='inputDiv'><input type='text' name='billing_country' value='India' readonly/></div></li>
		        <li><div class='title'>Billing Tel	:</div><div class='inputDiv'><input type='text' name='billing_tel' value='" + report.Contact1 + @"' readonly/></div></li>
		        <li><div class='title'>Billing Email	:</div><div class='inputDiv'><input type='text' name='billing_email' value='" +report.Email1 + @"' readonly/></div></li>"+ bal;

                #endregion
                
                #region shipping Info
            //    StrShippinginfo = @"<li><div class='title'>Shipping Name	:</div><div class='inputDiv'> <input type='text' name='delivery_name' value='" + report.Deladdr[0].FirstName + @" " + report.Deladdr[0].LastName + @"' readonly /></div></li>
            //<li><div class='title'>Shipping Address	:</td> <td><input type='text' name='delivery_address' value='" + report.Deladdr[0].Address1 + @"" + report.Deladdr[0].Address2 + @"' readonly /></div></li>
            //<li><div class='title'>shipping City	:</div><div class='inputDiv'> <input type='text' name='delivery_city' value='" + report.Deladdr[0].City + @"' readonly /></div></li>
            //<li><div class='title'>shipping State	:</div><div class='inputDiv'>  <input type='text' name='delivery_state' value='" + report.Deladdr[0].State + @"' readonly /></div></li>
            //<li><div class='title'>shipping Zip	:</td> <td><input type='text' name='delivery_zip' value='" + report.Deladdr[0].Zip + @"' readonly /></div></li>
            //<li><div class='title'>shipping Country	:</div><div class='inputDiv'> <input type='text' name='delivery_country' value='India' readonly/></div></li>
            //<li><div class='title'>Shipping Tel	:</div><div class='inputDiv'> <input type='text' name='delivery_tel' value='" + report.Deladdr[0].Mobile + @"' readonly /></div></li>";

                #endregion

            }

        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetCustomerDetails", ex.Message);

        }
    }


    #endregion


}