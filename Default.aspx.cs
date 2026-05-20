using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class _Default : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ToString());
    public string strSkinCare = "", strHealthCare = "", strname = "", strWellness = "", strProducts = "", strvata = "", strpitta = "", strkapha = "", strTags = "", strBlogs = "",
    strPills = "", strSoaps = "", strFacewash = "", strFAQs = "", strWeightGainCapsules = "", strWeightLossCapsules = "", strWeightLossInjections = "", strBodyLoction = "", strFaceSerums = "", strCreams = "", strBrandsFooter = "", strBnrs = "", strSupplements = "", strInjections = "", strByBrands = "", strBnrsM = "", strAntiAge = "", strLink = "";
    public DateTime strStartDate, strEndDate;
    public string sDate = "", eDate = "", strBackgroundColor = "", strTxtColor = "", strAnimationColo = "", strOfferText = "", strGradient = "", strAboutHealthcare = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            CreateVisitedUser();
        }


        SkinWhietingPills();
        SkinWhietingSoaps();
        SkinWhietingCreams();
        SkinWhiteningInjections();
        WeightGainCapsules();
        WeightLossInjections();
        WeightLossCapsules();
        SkinWhiteningBodyLotion();
        SkinWhiteningFaceWash();
        SkinWhiteningFaceSerum();
        FestOfferTimer();
        GetBanners();
        GetAllCategory();
        BindAllFAQs();
        GetBrands();
        GetTop5Blogs();
        GetAboutHealthCare();
    }

    public void BindAllFAQs()
    {
        try
        {
            strFAQs = "";
            List<HomePageFAQs> lstFAQs = HomePageFAQs.GetAllHomePageFAQs(conGV).ToList();
            if (lstFAQs.Count > 0)
            {
                foreach (HomePageFAQs faq in lstFAQs)
                {
                    strFAQs += @" <div class=""faq-item"">
              <h4>" + faq.Question + @"</h4>
              <p>" + faq.Answer + @"</p>
            </div>";

                }

            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "BindAllFAQs", ex.Message);
        }
    }
    public void GetAboutHealthCare()
    {
        try
        {
            List<AboutHealthcare> lstBanner = AboutHealthcare.GetAboutHealthcare(conGV).Take(5).ToList();
            if (lstBanner.Count > 0)
            {
                strAboutHealthcare = lstBanner[0].AboutHc != "" ? @"   <div class='dhosasection main-section' style='background: #f5f5f5; padding: 50px 0px'>
                <div class='container-fluid blogs1 w-90'>
                    <div class='row'>
                        <div class='col-sm-12 col-md-12'>
                            " + lstBanner[0].AboutHc + @"
                        </div>
                    </div>
                </div>
            </div>" : @"";
            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "GetAboutHealthCare", ex.Message);
        }
    }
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

    public void GetBanners()
    {
        try
        {
            List<BannerImages> lstBanner = BannerImages.GetBannerImage(conGV).Take(5).ToList();
            if (lstBanner.Count > 0)
            {
                foreach (BannerImages banner in lstBanner)
                {
                    strBnrs += @"<div>
                        <img src='/" + banner.BannerImage + @"' /></div> ";
                    strBnrsM += @"<div>
                        <img src='/" + banner.BannerImage + @"' /></div> ";
                }
            }

        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "GetBanners", ex.Message);
        }
    }
    protected void lnklogout_Click(object sender, EventArgs e)
    {
        Session.Abandon();
        Session.Clear();
        Response.Cookies["user_guid"].Expires = DateTime.Now.AddDays(-5);
        Response.Redirect("Default.aspx");
    }

    public void SkinWhietingPills()
    {
        strPills = "";
        try
        {
            //var lstProduct1 = lstProduct.Where(x => x.SubCategory == "Skin Whitening Capsules" && x.InStock == "Yes" && x.BestSelling == "Yes").OrderBy(s => Convert.ToInt32(s.SubCategoryOrder)).Take(10).ToList();
            var lstProduct1 = ProductPricesWithDiscount.GetTop10ProductsBySubCatWithPrices(conGV, "Skin Whitening Capsules");
            if (lstProduct1.Count > 0)
            {
                string x = "";                                                                                          
                int row = 1;
                string act = "active";
                foreach (ProductPricesWithDiscount dr in lstProduct1)
                {
                    string pUrl = "/shop/" + CommonClass.seourl(dr.ProductName.ToString()).ToLower();
                    string stock = "";
                    if (dr.InStock.ToString() == "Yes")
                    {
                        stock = @"<div class='btn-add d-flex-homebtn'><a href='javascript:void(0);' class='cartitemnew cartitemnew-1' id='" + dr.Id + @"' pid='" + dr.Pid + @"' data-type='Add'><i class='fa fa-shopping-cart'></i> Add to cart</a> <a href='javascript:void(0);' class='cartitemnew buynownew-1' data-type='Buy' id='" + dr.Id + @"' pid='" + dr.Pid + @"'><i class='fa fa-bolt'></i> Buy Now</a></div>";
                    }
                    else
                    {
                        stock = @"<p class='btn-add'><i class='fa fa-shopping-cart'></i> OUT OF STOCK</p>";
                    }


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
                                                <h4 class='prod_title'><a href='" + pUrl + @"'>" + dr.ProductName.ToString() + @"</a></h4>
                                                <p class='price-text-color price-new'><strike>Rs. " + dr.ActualPrice + @"</strike>&nbsp;&nbsp;Rs. " + dr.DiscountPrice + @"</p>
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
            //var lstProduct1 = lstProduct.Where(x => x.SubCategory == "Skin Whitening Soaps" && x.InStock == "Yes" && x.BestSelling == "Yes").OrderBy(s => Convert.ToInt32(s.SubCategoryOrder)).Take(10).ToList();
            var lstProduct1 = ProductPricesWithDiscount.GetTop10ProductsBySubCatWithPrices(conGV, "Skin Whitening Soaps");

            if (lstProduct1.Count > 0)
            {
                string x = "";
                int row = 1;
                string act = "active";
                foreach (ProductPricesWithDiscount dr in lstProduct1)
                {
                    string pUrl = "/shop/" + CommonClass.seourl(dr.ProductName.ToString()).ToLower();
                    string stock = "";
                    if (dr.InStock.ToString() == "Yes")
                    {
                        stock = @" <div class='btn-add d-flex-homebtn'><a href='javascript:void(0);' class='cartitemnew cartitemnew-1' id='" + dr.Id + @"' pid='" + dr.Pid + @"' data-type='Add'><i class='fa fa-shopping-cart'></i> Add to cart</a> <a href='javascript:void(0);' class='cartitemnew buynownew-1' data-type='Buy' id='" + dr.Id + @"' pid='" + dr.Pid + @"'><i class='fa fa-bolt'></i> Buy Now</a></div>";
                    }
                    else
                    {
                        stock = @"<p class='btn-add'><i class='fa fa-shopping-cart'></i> OUT OF STOCK</p>";
                    }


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
                                                <h5 class='prod_title'><a href='" + pUrl + @"'>" + dr.ProductName.ToString() + @"</a></h5>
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
            //List<ProductPricesWithDiscount> lstProduct1 = lstProduct.Where(x => x.SubCategory == "Skin Whitening Creams" && x.InStock == "Yes" && x.BestSelling == "Yes").OrderBy(s => Convert.ToInt32(s.SubCategoryOrder)).Take(10).ToList();
            var lstProduct1 = ProductPricesWithDiscount.GetTop10ProductsBySubCatWithPrices(conGV, "Skin Whitening Creams");

            if (lstProduct1.Count > 0)
            {
                string x = "";
                int row = 1;
                string act = "active";
                foreach (ProductPricesWithDiscount dr in lstProduct1)
                {
                    string pUrl = "/shop/" + CommonClass.seourl(dr.ProductName.ToString()).ToLower();
                    string stock = "";
                    if (dr.InStock.ToString() == "Yes")
                    {
                        stock = @" <div class='btn-add d-flex-homebtn'><a href='javascript:void(0);' class='cartitemnew cartitemnew-1' id='" + dr.Id + @"' pid='" + dr.Pid + @"' data-type='Add'><i class='fa fa-shopping-cart'></i> Add to cart</a> <a class='cartitemnew buynownew-1' data-type='Buy' id='" + dr.Id + @"' pid='" + dr.Pid + @"' href='javascript:void(0);'><i class='fa fa-bolt'></i> Buy Now</a></div>";
                    }
                    else
                    {
                        stock = @"<p class='btn-add'><i class='fa fa-shopping-cart'></i> OUT OF STOCK</p>";
                    }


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
                                                <h4 class='prod_title'><a href='" + pUrl + @"'>" + dr.ProductName.ToString() + @"</a></h4>
                                                <p class='price-text-color price-new'><strike>Rs. " + dr.ActualPrice + @"</strike>&nbsp;&nbsp;Rs. " + dr.DiscountPrice + @"</p>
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
    public void WeightGainCapsules()
    {
        strWeightGainCapsules = "";
        try
        {
            //List<ProductPricesWithDiscount> lstProduct1 = lstProduct.Where(x => x.SubCategory == "Skin Whitening Creams" && x.InStock == "Yes" && x.BestSelling == "Yes").OrderBy(s => Convert.ToInt32(s.SubCategoryOrder)).Take(10).ToList();
            var lstProduct1 = ProductPricesWithDiscount.GetTop10ProductsBySubCatWithPrices(conGV, "Weight Gain Capsules");

            if (lstProduct1.Count > 0)
            {
                string x = "";
                int row = 1;
                string act = "active";
                foreach (ProductPricesWithDiscount dr in lstProduct1)
                {
                    string pUrl = "/shop/" + CommonClass.seourl(dr.ProductName.ToString()).ToLower();
                    string stock = "";
                    if (dr.InStock.ToString() == "Yes")
                    {
                        stock = @" <div class='btn-add d-flex-homebtn'><a href='javascript:void(0);' class='cartitemnew cartitemnew-1' id='" + dr.Id + @"' pid='" + dr.Pid + @"' data-type='Add'><i class='fa fa-shopping-cart'></i> Add to cart</a> <a class='cartitemnew buynownew-1' data-type='Buy' id='" + dr.Id + @"' pid='" + dr.Pid + @"' href='javascript:void(0);'><i class='fa fa-bolt'></i> Buy Now</a></div>";
                    }
                    else
                    {
                        stock = @"<p class='btn-add'><i class='fa fa-shopping-cart'></i> OUT OF STOCK</p>";
                    }


                    strWeightGainCapsules += @"<div class='item p-a5 new-home-plists'>
                            <div class='col-item'>
                                <div class='testimonial-9'>
                                    <div class='photo'>
                                        <a href='" + pUrl + @"'>
                                            <img src='/" + dr.SmallImage + @"' class='img-responsive' title='" + Convert.ToString(dr.ImageTitle) + @"' alt='" + Convert.ToString(dr.AltTags) + @"'></a>
                                    </div>
                                    <div class='info'>
                                        <div class='row'>
                                            <div class='price col-md-12'>
                                                <h4 class='prod_title'><a href='" + pUrl + @"'>" + dr.ProductName.ToString() + @"</a></h4>
                                                <p class='price-text-color price-new'><strike>Rs. " + dr.ActualPrice + @"</strike>&nbsp;&nbsp;Rs. " + dr.DiscountPrice + @"</p>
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
            CommonClass.CaptureException(Request.Url.PathAndQuery, "WeightGainCapsules", ex.Message);
        }
    }
    public void WeightLossCapsules()
    {
        strWeightLossCapsules = "";
        try
        {
            //List<ProductPricesWithDiscount> lstProduct1 = lstProduct.Where(x => x.SubCategory == "Skin Whitening Creams" && x.InStock == "Yes" && x.BestSelling == "Yes").OrderBy(s => Convert.ToInt32(s.SubCategoryOrder)).Take(10).ToList();
            var lstProduct1 = ProductPricesWithDiscount.GetTop10ProductsBySubCatWithPrices(conGV, "Weight Loss Capsules");

            if (lstProduct1.Count > 0)
            {
                string x = "";
                int row = 1;
                string act = "active";
                foreach (ProductPricesWithDiscount dr in lstProduct1)
                {
                    string pUrl = "/shop/" + CommonClass.seourl(dr.ProductName.ToString()).ToLower();
                    string stock = "";
                    if (dr.InStock.ToString() == "Yes")
                    {
                        stock = @" <div class='btn-add d-flex-homebtn'><a href='javascript:void(0);' class='cartitemnew cartitemnew-1' id='" + dr.Id + @"' pid='" + dr.Pid + @"' data-type='Add'><i class='fa fa-shopping-cart'></i> Add to cart</a> <a class='cartitemnew buynownew-1' data-type='Buy' id='" + dr.Id + @"' pid='" + dr.Pid + @"' href='javascript:void(0);'><i class='fa fa-bolt'></i> Buy Now</a></div>";
                    }
                    else
                    {
                        stock = @"<p class='btn-add'><i class='fa fa-shopping-cart'></i> OUT OF STOCK</p>";
                    }


                    strWeightLossCapsules += @"<div class='item p-a5 new-home-plists'>
                            <div class='col-item'>
                                <div class='testimonial-9'>
                                    <div class='photo'>
                                        <a href='" + pUrl + @"'>
                                            <img src='/" + dr.SmallImage + @"' class='img-responsive' title='" + Convert.ToString(dr.ImageTitle) + @"' alt='" + Convert.ToString(dr.AltTags) + @"'></a>
                                    </div>
                                    <div class='info'>
                                        <div class='row'>
                                            <div class='price col-md-12'>
                                                <h4 class='prod_title'><a href='" + pUrl + @"'>" + dr.ProductName.ToString() + @"</a></h4>
                                                <p class='price-text-color price-new'><strike>Rs. " + dr.ActualPrice + @"</strike>&nbsp;&nbsp;Rs. " + dr.DiscountPrice + @"</p>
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
            CommonClass.CaptureException(Request.Url.PathAndQuery, "WeightGainCapsules", ex.Message);
        }
    }
    public void WeightLossInjections()
    {
        strWeightLossInjections = "";
        try
        {
            //List<ProductPricesWithDiscount> lstProduct1 = lstProduct.Where(x => x.SubCategory == "Skin Whitening Creams" && x.InStock == "Yes" && x.BestSelling == "Yes").OrderBy(s => Convert.ToInt32(s.SubCategoryOrder)).Take(10).ToList();
            var lstProduct1 = ProductPricesWithDiscount.GetTop10ProductsBySubCatWithPrices(conGV, "Weight Loss Injections");

            if (lstProduct1.Count > 0)
            {
                string x = "";
                int row = 1;
                string act = "active";
                foreach (ProductPricesWithDiscount dr in lstProduct1)
                {
                    string pUrl = "/shop/" + CommonClass.seourl(dr.ProductName.ToString()).ToLower();
                    string stock = "";
                    if (dr.InStock.ToString() == "Yes")
                    {
                        stock = @" <div class='btn-add d-flex-homebtn'><a href='javascript:void(0);' class='cartitemnew cartitemnew-1' id='" + dr.Id + @"' pid='" + dr.Pid + @"' data-type='Add'><i class='fa fa-shopping-cart'></i> Add to cart</a> <a class='cartitemnew buynownew-1' data-type='Buy' id='" + dr.Id + @"' pid='" + dr.Pid + @"' href='javascript:void(0);'><i class='fa fa-bolt'></i> Buy Now</a></div>";
                    }
                    else
                    {
                        stock = @"<p class='btn-add'><i class='fa fa-shopping-cart'></i> OUT OF STOCK</p>";
                    }


                    strWeightLossInjections += @"<div class='item p-a5 new-home-plists'>
                            <div class='col-item'>
                                <div class='testimonial-9'>
                                    <div class='photo'>
                                        <a href='" + pUrl + @"'>
                                            <img src='/" + dr.SmallImage + @"' class='img-responsive' title='" + Convert.ToString(dr.ImageTitle) + @"' alt='" + Convert.ToString(dr.AltTags) + @"'></a>
                                    </div>
                                    <div class='info'>
                                        <div class='row'>
                                            <div class='price col-md-12'>
                                                <h5 class='prod_title'><a href='" + pUrl + @"'>" + dr.ProductName.ToString() + @"</a></h5>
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
            CommonClass.CaptureException(Request.Url.PathAndQuery, "WeightGainCapsules", ex.Message);
        }
    }
    public void SkinWhiteningFaceSerum()
    {
        strFaceSerums = "";
        try
        {
            //List<ProductPricesWithDiscount> lstProduct1 = lstProduct.Where(x => x.SubCategory == "Skin Whitening Creams" && x.InStock == "Yes" && x.BestSelling == "Yes").OrderBy(s => Convert.ToInt32(s.SubCategoryOrder)).Take(10).ToList();
            var lstProduct1 = ProductPricesWithDiscount.GetTop10ProductsBySubCatWithPrices(conGV, "Skin Whitening Face Serum");

            if (lstProduct1.Count > 0)
            {
                string x = "";
                int row = 1;
                string act = "active";
                foreach (ProductPricesWithDiscount dr in lstProduct1)
                {
                    string pUrl = "/shop/" + CommonClass.seourl(dr.ProductName.ToString()).ToLower();
                    string stock = "";
                    if (dr.InStock.ToString() == "Yes")
                    {
                        stock = @" <div class='btn-add d-flex-homebtn'><a href='javascript:void(0);' class='cartitemnew cartitemnew-1' id='" + dr.Id + @"' pid='" + dr.Pid + @"' data-type='Add'><i class='fa fa-shopping-cart'></i> Add to cart</a> <a class='cartitemnew buynownew-1' data-type='Buy' id='" + dr.Id + @"' pid='" + dr.Pid + @"' href='javascript:void(0);'><i class='fa fa-bolt'></i> Buy Now</a></div>";
                    }
                    else
                    {
                        stock = @"<p class='btn-add'><i class='fa fa-shopping-cart'></i> OUT OF STOCK</p>";
                    }


                    strFaceSerums += @"<div class='item p-a5 new-home-plists'>
                            <div class='col-item'>
                                <div class='testimonial-9'>
                                    <div class='photo'>
                                        <a href='" + pUrl + @"'>
                                            <img src='/" + dr.SmallImage + @"' class='img-responsive' title='" + Convert.ToString(dr.ImageTitle) + @"' alt='" + Convert.ToString(dr.AltTags) + @"'></a>
                                    </div>
                                    <div class='info'>
                                        <div class='row'>
                                            <div class='price col-md-12'>
                                                <h5 class='prod_title'><a href='" + pUrl + @"'>" + dr.ProductName.ToString() + @"</a></h5>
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
    public void SkinWhiteningBodyLotion()
    {
        strBodyLoction = "";
        try
        {
            //List<ProductPricesWithDiscount> lstProduct1 = lstProduct.Where(x => x.SubCategory == "Skin Whitening Creams" && x.InStock == "Yes" && x.BestSelling == "Yes").OrderBy(s => Convert.ToInt32(s.SubCategoryOrder)).Take(10).ToList();
            var lstProduct1 = ProductPricesWithDiscount.GetTop10ProductsBySubCatWithPrices(conGV, "Skin Whitening Body Lotion");

            if (lstProduct1.Count > 0)
            {
                string x = "";
                int row = 1;
                string act = "active";
                foreach (ProductPricesWithDiscount dr in lstProduct1)
                {
                    string pUrl = "/shop/" + CommonClass.seourl(dr.ProductName.ToString()).ToLower();
                    string stock = "";
                    if (dr.InStock.ToString() == "Yes")
                    {
                        stock = @" <div class='btn-add d-flex-homebtn'><a href='javascript:void(0);' class='cartitemnew cartitemnew-1' id='" + dr.Id + @"' pid='" + dr.Pid + @"' data-type='Add'><i class='fa fa-shopping-cart'></i> Add to cart</a> <a class='cartitemnew buynownew-1' data-type='Buy' id='" + dr.Id + @"' pid='" + dr.Pid + @"' href='javascript:void(0);'><i class='fa fa-bolt'></i> Buy Now</a></div>";
                    }
                    else
                    {
                        stock = @"<p class='btn-add'><i class='fa fa-shopping-cart'></i> OUT OF STOCK</p>";
                    }


                    strBodyLoction += @"<div class='item p-a5 new-home-plists'>
                            <div class='col-item'>
                                <div class='testimonial-9'>
                                    <div class='photo'>
                                        <a href='" + pUrl + @"'>
                                            <img src='/" + dr.SmallImage + @"' class='img-responsive' title='" + Convert.ToString(dr.ImageTitle) + @"' alt='" + Convert.ToString(dr.AltTags) + @"'></a>
                                    </div>
                                    <div class='info'>
                                        <div class='row'>
                                            <div class='price col-md-12'>
                                                <h5 class='prod_title'><a href='" + pUrl + @"'>" + dr.ProductName.ToString() + @"</a></h5>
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
    public void SkinWhiteningFaceWash()
    {
        strFacewash = "";
        try
        {
            //List<ProductPricesWithDiscount> lstProduct1 = lstProduct.Where(x => x.SubCategory == "Skin Whitening Creams" && x.InStock == "Yes" && x.BestSelling == "Yes").OrderBy(s => Convert.ToInt32(s.SubCategoryOrder)).Take(10).ToList();
            var lstProduct1 = ProductPricesWithDiscount.GetTop10ProductsBySubCatWithPrices(conGV, "Skin Whitening Face Wash");

            if (lstProduct1.Count > 0)
            {
                string x = "";
                int row = 1;
                string act = "active";
                foreach (ProductPricesWithDiscount dr in lstProduct1)
                {
                    string pUrl = "/shop/" + CommonClass.seourl(dr.ProductName.ToString()).ToLower();
                    string stock = "";
                    if (dr.InStock.ToString() == "Yes")
                    {
                        stock = @" <div class='btn-add d-flex-homebtn'><a href='javascript:void(0);' class='cartitemnew cartitemnew-1' id='" + dr.Id + @"' pid='" + dr.Pid + @"' data-type='Add'><i class='fa fa-shopping-cart'></i> Add to cart</a> <a class='cartitemnew buynownew-1' data-type='Buy' id='" + dr.Id + @"' pid='" + dr.Pid + @"' href='javascript:void(0);'><i class='fa fa-bolt'></i> Buy Now</a></div>";
                    }
                    else
                    {
                        stock = @"<p class='btn-add'><i class='fa fa-shopping-cart'></i> OUT OF STOCK</p>";
                    }


                    strFacewash += @"<div class='item p-a5 new-home-plists'>
                            <div class='col-item'>
                                <div class='testimonial-9'>
                                    <div class='photo'>
                                        <a href='" + pUrl + @"'>
                                            <img src='/" + dr.SmallImage + @"' class='img-responsive' title='" + Convert.ToString(dr.ImageTitle) + @"' alt='" + Convert.ToString(dr.AltTags) + @"'></a>
                                    </div>
                                    <div class='info'>
                                        <div class='row'>
                                            <div class='price col-md-12'>
                                                <h5 class='prod_title'><a href='" + pUrl + @"'>" + dr.ProductName.ToString() + @"</a></h5>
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
            CommonClass.CaptureException(Request.Url.PathAndQuery, "SkinWhiteningFaceWash", ex.Message);
        }
    }
    public void SkinWhiteningInjections()
    {
        strAntiAge = "";
        try
        {
            //List<ProductPricesWithDiscount> lstProduct1 = lstProduct.Where(x => x.SubCategory == "Skin Whitening Injection" && x.InStock == "Yes" && x.BestSelling == "Yes").OrderBy(s => Convert.ToInt32(s.SubCategoryOrder)).Take(10).ToList();
            var lstProduct1 = ProductPricesWithDiscount.GetTop10ProductsBySubCatWithPrices(conGV, "Skin Whitening Injection");

            if (lstProduct1.Count > 0)
            {
                string x = "";
                int row = 1;
                string act = "active";
                foreach (ProductPricesWithDiscount dr in lstProduct1)
                {
                    string pUrl = "/shop/" + CommonClass.seourl(dr.ProductName.ToString()).ToLower();
                    string stock = "";
                    if (dr.InStock.ToString() == "Yes")
                    {
                        stock = @" <div class='btn-add d-flex-homebtn'><a href='javascript:void(0);' class='cartitemnew cartitemnew-1' id='" + dr.Id + @"' pid='" + dr.Pid + @"' data-type='Add'><i class='fa fa-shopping-cart'></i> Add to cart</a> <a href='javascript:void(0);' class='cartitemnew buynownew-1' data-type='Buy' id='" + dr.Id + @"' pid='" + dr.Pid + @"'><i class='fa fa-bolt'></i> Buy Now</a></div>";
                    }
                    else
                    {
                        stock = @"<p class='btn-add'><i class='fa fa-shopping-cart'></i> OUT OF STOCK</p>";
                    }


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
                                                <h4 class='prod_title'><a href='" + pUrl + @"'>" + dr.ProductName.ToString() + @"</a></h4>
                                                <p class='price-text-color price-new'><strike>Rs. " + dr.ActualPrice + @"</strike>&nbsp;&nbsp;Rs. " + dr.DiscountPrice + @"</p>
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

    //public void GetDetails()
    //{
    //    try
    //    {
    //        DataTable dt = new DataTable();
    //        SqlCommand cmd = new SqlCommand("select * from user_details where user_guid=@user_guid", conGV);
    //        cmd.Parameters.AddWithValue("@user_guid", SqlDbType.NVarChar).Value = Request.Cookies["user_guid"].Value.ToString();
    //        SqlDataAdapter da = new SqlDataAdapter(cmd);
    //        da.Fill(dt);
    //        if (dt.Rows.Count > 0)
    //        {
    //            strname = dt.Rows[0]["Name"].ToString();
    //        }
    //    }
    //    catch (Exception ex)
    //    {

    //        throw;
    //    }
    //}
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
                                        " + GetWellnessSubCategory("Wellness Products") + @"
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

                    string url = "/brands/" + dr.BrandUrl.ToString();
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
    public string GetTop4BlogsOLD()
    {
        string x = "";
        try
        {
            strBlogs = "";
            List<Blogs> lstBrand = Blogs.GetTop4Blog(conGV);
            if (lstBrand.Count > 0)
            {
                foreach (Blogs dr in lstBrand)
                {

                    string url = "/Blogs/" + dr.BlogUrl.ToString();

                    strBlogs += @"<div class='col-sm-12 col-md-3'>
                                <div class='blog-div newbloglist'>
                                    <img src='/" + dr.SmallImg + @"' class='img-responsive'>
                                    <div class='blog-inner'>
                                        <p>By <a href='" + url + @"' class='links'>" + dr.BlogAuthor + @"</a> </p>
                                        <p>" + dr.PostedOn.ToString("dd MMM yyyy") + @"</p>
                                        <a href='" + url + @"'>
                                            <h6>" + dr.BlogName + @"</h6>
                                        </a>
                                    </div>
                                </div>
                            </div>";
                }
            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "GetTop4Blogs", ex.Message);
        }
        return x;
    }

    public string GetTop5Blogs()
    {
        string x = "";
        try
        {
            strBlogs = "";
            List<Blogs> lstBrand = Blogs.GetTop5Blog(conGV);

            if (lstBrand.Count > 0)
            {
                strBlogs += @"<div class='row mt-3'>";

                if (lstBrand.Count >= 1)
                {
                    Blogs dr = lstBrand[0];
                    string url = "/Blogs/" + dr.BlogUrl.ToString();

                    strBlogs += @"<div class='col-lg-8 col-md-7'>
                         <div class='large-article'>
                             <a href='" + url + @"'><img src='/" + dr.SmallImg + @"' alt='" + dr.BlogName + @"'></a>
                             <div class='large-overlay'>
                                 <span class='author'>By " + dr.BlogAuthor + @"</span>
                                 <a href='" + url + @"'><h3>" + dr.BlogName + @"</h3></a>
                                 <div class='date'>" + dr.PostedOn.ToString("dd/MM/yyyy") + @"</div>
                             </div>
                         </div>
                       </div>";
                }

                if (lstBrand.Count >= 2)
                {
                    Blogs dr = lstBrand[1];
                    string url = "/Blogs/" + dr.BlogUrl.ToString();

                    strBlogs += @"<div class='col-lg-4 col-md-5'>
                         <div class='large-article'>
                             <a href='" + url + @"'><img src='/" + dr.SmallImg + @"' alt='" + dr.BlogName + @"'></a>
                             <div class='large-overlay'>
                                 <span class='author'>By " + dr.BlogAuthor + @"</span>
                                 <a href='" + url + @"'><h3>" + dr.BlogName + @"</h3></a>
                                 <div class='date'>" + dr.PostedOn.ToString("dd/MM/yyyy") + @"</div>
                             </div>
                         </div>
                       </div>";
                }

                strBlogs += @"</div>";
                if (lstBrand.Count >= 3)
                {
                    strBlogs += @"<div class='row mt-5'>";
                    for (int i = 2; i < Math.Min(5, lstBrand.Count); i++)
                    {
                        Blogs dr = lstBrand[i];
                        string url = "/Blogs/" + dr.BlogUrl.ToString();

                        strBlogs += @"<div class='col-lg-4 col-md-4 col-6'>
                             <div class='small-article'>
                                 <img src='/" + dr.SmallImg + @"' alt='" + dr.BlogName + @"'>
                                 <div class='small-article-content'>
                                     <span>By " + dr.BlogAuthor + @"</span>
                                     <a href='" + url + @"'><h6>" + dr.BlogName + @"</h6></a>
                                     <div class='date'>Date : " + dr.PostedOn.ToString("dd MMM yyyy") + @"</div>
                                 </div>
                             </div>
                           </div>";
                    }

                    strBlogs += @"</div>";
                }
            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "GetTop4Blogs", ex.Message);
        }
        return strBlogs;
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

                    string url = "/" + CommonClass.seourl(dr.CategoryName.ToString()).ToLower() + "/" + dr.SubCategoryUrl.ToString().ToLower();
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

    public string GetWellnessSubCategory(string cat)
    {
        string x = "";
        try
        {
            List<SubCategory> lstSubcatg = SubCategory.GetAllSubCategory(conGV).Where(y => y.CategoryName == cat).OrderBy(s => s.SubCategoryName).ToList();

            if (lstSubcatg.Count > 0)
            {
                foreach (SubCategory dr in lstSubcatg)
                {
                    string url = "/" + CommonClass.seourl(dr.CategoryName.ToString()) + "/" + dr.SubCategoryUrl.ToString();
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
            CommonClass.CaptureException(Request.Url.PathAndQuery, "GetWellnessSubCategory", ex.Message);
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
}