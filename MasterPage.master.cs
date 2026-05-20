using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class MasterPage : System.Web.UI.MasterPage
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ToString());
    public string strSkinCare = "", strHealthCare = "", strname = "", strProducts = "", strvata = "", strpitta = "", strkapha = "", strTags = "",
         strPills = "", strSoaps = "", strCreams = "", strBnrs = "", strSupplements = "", strWellness = "", strInjections = "", strByBrands = "", strBnrsM = "", strAntiAge = "", strLink = "";

    public string sDate = "", eDate = "", strBackgroundColor = "", strTxtColor = "", strAnimationColo = "", strOfferText = "", strGradient = "", strBrandsFooter = "";
    public DateTime strStartDate, strEndDate;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            CreateVisitedUser();

        }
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
        GetAllCategory();
        GetBrands();
        FestOfferTimer();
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

                    string pUrl = "/shop/" + CommonClass.seourl(dr.ProductName.ToString()).ToLower();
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

                    string pUrl = "/shop/" + CommonClass.seourl(dr.ProductName.ToString()).ToLower();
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

                    string pUrl = "/shop/" + CommonClass.seourl(dr.ProductName.ToString()).ToLower();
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

                    string pUrl = "/shop/" + CommonClass.seourl(dr.ProductName.ToString()).ToLower();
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
                                        " + GetWellNessSubCategory("Wellness Products") + @"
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

    public string GetWellNessSubCategory(string cat)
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
            CommonClass.CaptureException(Request.Url.PathAndQuery, "GetWellNessSubCategory", ex.Message);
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

        }
    }
    protected void lnklogout_Click(object sender, EventArgs e)
    {
        Session.Abandon();
        Session.Clear();
        Response.Cookies["user_guid"].Expires = DateTime.Now.AddDays(-5);
        Response.Redirect("/");
    }
    //public void GetCategory()
    //{
    //    try
    //    {
    //        string cat = ""; string url = "";
    //        string query = "Select * from Add_Category where id in(4,5,6)";
    //        SqlCommand cmd = new SqlCommand(query, conGV);
    //        SqlDataAdapter sda = new SqlDataAdapter(cmd);
    //        DataTable dt = new DataTable();
    //        sda.Fill(dt);
    //        if (dt.Rows.Count > 0)
    //        {
    //            foreach (DataRow dr in dt.Rows)
    //            {
    //                url = "";
    //                cat += @"<li><a href='" + url + @"'>" + dr["Category"] + @" <i class='fa fa-chevron-down'></i></a>
    //                                    <ul class='sub-menu left'>
    //                                    " + GetSubCategory(dr["Id"].ToString()) + @"
    //                                    </ul>
    //                                </li>";
    //            }
    //            // strSCat = @"<ul class='nav navbar-nav'>" + cat + @"</ul>";
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        CommonClass.CaptureException(Request.Url.PathAndQuery, "GetCategory", ex.Message);
    //    }
    //}


    //public string GetSubCat(string id)
    //{
    //    string x = "";
    //    try
    //    {
    //        string y = "";
    //        string query = "Select * from Add_SubCategory where Category_Id=1";
    //        SqlCommand cmd = new SqlCommand(query, conGV);
    //        SqlDataAdapter sda = new SqlDataAdapter(cmd);
    //        DataTable dt = new DataTable();
    //        sda.Fill(dt);
    //        if (dt.Rows.Count > 0)
    //        {
    //            string strsc = "";
    //            int i = 0;
    //            foreach (DataRow dr in dt.Rows)
    //            {
    //                string url = "/" + seourl(dr["Category"].ToString()) + "/" + seourl(dr["Sub_Category"].ToString());
    //                string cat = "";
    //                if (strsc == dr["Type"].ToString())
    //                {
    //                    cat = "";
    //                }
    //                else
    //                {
    //                    cat = @"<li class='w50'><h3>" + dr["Type"] + @"</h3>";
    //                }
    //                y += cat + @"<p><a href='" + url + "' class='dez-page'>" + dr["Sub_Category"] + @"</a></p>";
    //                strsc = dr["Type"].ToString();
    //                i++;
    //            }
    //            x += @"" + y + @"</li>";
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        CommonClass.CaptureException(Request.Url.PathAndQuery, "GetSubCat", ex.Message);
    //    }
    //    return x;
    //}
    //public string urlval(string url)
    //{
    //    string[] strArr = url.Split('-');
    //    string resulturl = string.Empty;
    //    for (int i = 0; i < strArr.Length; i++)
    //    {
    //        if (resulturl == "")
    //        {
    //            resulturl = strArr[i];
    //        }
    //        else
    //        {
    //            resulturl = resulturl + " " + strArr[i];
    //        }
    //    }
    //    return resulturl;
    //}
    //public string seourl(string url)
    //{
    //    string[] strArr = url.Split(' ');
    //    string resulturl = string.Empty;
    //    for (int i = 0; i < strArr.Length; i++)
    //    {
    //        if (resulturl == "")
    //        {
    //            resulturl = strArr[i];
    //        }
    //        else
    //        {
    //            resulturl = resulturl + "-" + strArr[i];
    //        }
    //    }
    //    return resulturl;
    //}
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            WhatsApp whats = new WhatsApp();
            whats.Mobile = txtWhatsApp.Text;
            whats.AddedOn = CommonClass.ISTINIDAtime();
            int exec = WhatsApp.InsertWhatsApp(conGV, whats);
            if (exec > 0)
            {
                CommonClass.SendContactWhatsApp(txtWhatsApp.Text);
                Response.Redirect("https://api.whatsapp.com/send?phone=918960443238");
            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "btnSubmit_Click", ex.Message);

        }
    }
}
