using RestSharp.Extensions;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class product_detail_brnd : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ToString());
    public string prid = "", strProducts = "", strPName = "", strPLink = "", strWeight = "", strBr = "", strImg = "", strDesc = "", strRev = "", strActual = "", strDiscount = "", strRatingCount = "";
    public string strFacts = "", strInside = "", strQuality = "", strCart = "", strStock = "", strRituals = "", strProductName = "", strShortDesc = "", strPercentage = "", strTags = "", strBrandnCat = "", strBrandnCatUrl = "";
    public string strPId = "", strProductCode = "", strFAQ = "", strSubCatFAQ = "", strAlternativeProd = "", strFaq2 = "", strProductId = "", strRevCount = "", strBrandnSubCat = "", strBrandnSubCatUrl = "", strPImage = "", strHowToUse = "", strMobCart = "", StrBrand="";
    public string Strmetadesc = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        btnRev.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnRev, null) + ";");
        strPName = Convert.ToString(RouteData.Values["ProductName"]);

        if (string.IsNullOrEmpty(strPName))
        {
           // Response.Redirect("/404");
            Response.Redirect("/");
        }
        else
        {
            Response.Redirect("https://www.healthcarebeauty.in/shop/" + strPName);
        }


        strPLink = Convert.ToString(RouteData.Values["ProductName"]).ToLower();
        strBr = Convert.ToString(RouteData.Values["Category"]);
        GetAllAlternativeProducts();
        if (!IsPostBack)
        {
            txtRating.Text = "5";
            GetProductDetailsByCategory();
            GetAllProductSizes(strPId);
            txtpid.Text = strPId;
        }

    }
    public void GetReviews(string pid)
    {
        try
        {
            strRev = "";
            List<AddRatings> addRatings = AddRatings.BindAllProductRiview(conGV, pid).Where(x => x.Status.ToLower() == "approved").OrderByDescending(s => Convert.ToDateTime(s.AddedOn)).Take(3).ToList();
            if (addRatings.Count > 0)
            {
                strRevCount = Convert.ToString(addRatings[0].Count);
                foreach (AddRatings ratings in addRatings)
                {
                    decimal rate = 0;
                    decimal.TryParse(Convert.ToString(ratings.Ratings), out rate);
                    strRev += @"<li class='comment'> <div class='comment-body'> <div class='comment-author vcard'> 
                                                                                                    <cite class='fn'>" + ratings.Name + @"</cite> <span class='says'>says:</span>
                                                                                                </div>
                                                                                                <div class='comment-meta'><a href='javascript:void(0);'>&nbsp;" + Convert.ToDateTime(ratings.AddedOn).ToString("MMMM dd, yyyy") + @" </a> </div>

                                                                                                <div class='ratings'>
                                                                                                    <div class='rating-box'>
                                                                                                        <div style='width: " + (rate * 20) + @"%' class='rating'></div>
                                                                                                    </div> 
                                                                                                </div> 
                                                                                                <p> " + ratings.Message + @"
                                                                                                </p>

                                                                                            </div> 
                                                                                        </li>";
                }
            }
            else
            {
                strRevCount = "0";
            }
        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
            CommonClass.CaptureException(Request.Url.PathAndQuery, "GetReviews", ex.Message);
        }
    }
    public void GetProductImages(string pid,string ImageTitle,string Alttags)
    {
        try
        {
            string img = "", main = "", climg = "";
            List<ProductGallery> lstGallery = ProductGallery.GetAllProductGallery(conGV).Where(x => x.Pid == pid).ToList();

            if (lstGallery.Count > 0)
            {
                foreach (ProductGallery dr in lstGallery)
                {
                    img += @"<li class=' ' id='mainNav'><a href='#" + dr.Id + @"' class='active1'>
                              <img src = '/" + dr.Images + @"' title='" + ImageTitle + @"' alt='" + Alttags + @"' /></a></li>";
                    main += @"<li id='" + dr.Id + @"' class='page-section'>
                                                <a href = '/" + dr.Images + @"' class='lsb-preview draggable' data-lsb-group='header'>
                                                    <img src = '/" + dr.Images + @"' title='" + ImageTitle + @"' alt='" + Alttags + @"' /></a></li>";

                    climg += @"<li class='page-section'>
                                                <a href = '/" + dr.Images + @"' class='lsb-preview draggable' data-lsb-group='header'>
                                                    <img src = '/" + dr.Images + @"' title='" + ImageTitle + @"' alt='" + Alttags + @"'/></a></li>";
                }
                strImg = @"<div class='col-md-3 hidden-xs'>
                                              <div class='cart sticky-top'>
                                            <ul class='left-slide  one1 navigation'>" + img + @"</ul>
                                        </div>
                                    </div><div class='col-md-12 col-lg-9 gallery'>
                                        <ul class='left-slide navigation hidden-xs'>" + main + @"</ul>
                                        <ul class='left-slide navigation hidden-md owl-carousel'>" + climg + @"</ul>
                                    </div>";
            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "GetProductImages", ex.Message);
        }
    }
    public void GetProductDetailsByCategory()
    {
        try
        {
            string actp = "", stock = "", stk = "";
            ProductPricesWithDiscount productDetails = ProductPricesWithDiscount.GetProductWithPrices(conGV, strPName.Trim().ToLower()).Where(x => x.Status.ToLower() == "active").FirstOrDefault();



            if (productDetails != null)
            {
                Page.Title = productDetails.BrandPageTitle.ToString();
                HtmlMeta metakey = new HtmlMeta();
                metakey.Attributes.Add("name", "keywords");
                metakey.Content = productDetails.BrandMetaKeys;
                MetaPlaceHolder.Controls.Add(metakey);
                HtmlMeta metaDesc_ = new HtmlMeta();
                metaDesc_.Attributes.Add("name", "description");
                metaDesc_.Content = productDetails.BrandMetaDesc;
                MetaPlaceHolder.Controls.Add(metaDesc_);
                strProductId = productDetails.ProductId.ToString();
                StrBrand = productDetails.Brand.ToString();
                strPId = productDetails.Id.ToString();
                GetFaq();
                strProductName = productDetails.ProductName.ToString();
                strProductCode = productDetails.ProductId.ToString();
                strActual = productDetails.ActualPrice.ToString();
                strDiscount = productDetails.DiscountPrice.ToString();
                strRatingCount = "7" + productDetails.Id.ToString();
                strBrandnCat = productDetails.Brand.ToString();
                strBrandnCatUrl = CommonClass.seourl(productDetails.Brand.ToString());
                strBrandnSubCat = productDetails.SubCategory.ToString();
                strBrandnSubCatUrl = CommonClass.seourl(productDetails.Category.ToString()) + "/" + CommonClass.seourl(productDetails.SubCategory.ToString());
                strHowToUse = productDetails.UseIns.ToString() == "" ? "- - -" : productDetails.UseIns.ToString();
                decimal act = 0, dis = 0;
                decimal.TryParse(productDetails.ActualPrice.ToString(), out act);
                decimal.TryParse(productDetails.DiscountPrice.ToString(), out dis);

                strPercentage = Math.Round(Convert.ToDecimal(100) - (dis / (act / Convert.ToDecimal(100)))).ToString() + "%";
               // GetSubCatFaq();

                GetReviews(Convert.ToString(productDetails.Id));
                GetProductImages(Convert.ToString(productDetails.Id),Convert.ToString(productDetails.ImageTitle),Convert.ToString(productDetails.AltTags));
                if (productDetails.InStock.ToString() == "Yes")
                {
                    idAltProducts.Visible = false;
                    strStock = "<b>In Stock</b>";
                    strCart = @"<button class='site-button desk-cart-btn radius-no paddcart' data-type='Add' id='" + productDetails.Id.ToString() + @"'  pid='" + productDetails.Pid.ToString() + @"'><i class='ti-shopping-cart'></i>Add To Cart</button> <button class='site-button desk-cart-btn radius-no paddcart' data-type='Buy' id='" + productDetails.Id.ToString() + @"'  pid='" + productDetails.Pid.ToString() + @"'><i class='fa fa-bolt'></i>&nbsp;Buy Now</button>";
                    strMobCart = @"<li><a class='radius-no paddcart' data-type='Add' id='" + productDetails.Id.ToString() + @"'  pid='" + productDetails.Pid.ToString() + @"'><i class='ti-shopping-cart'></i>&nbsp;Add To Cart</a></li><li class='buy-now-btn'><a class='radius-no paddcart dpbuynow' data-type='Buy' id='" + productDetails.Id.ToString() + @"'  pid='" + productDetails.Pid.ToString() + @"'><i class='fa fa-bolt'></i>&nbsp;Buy Now</a></li>";
                }
                else
                {
                    idAltProducts.Visible = true;
                    strStock = "";
                    strCart = @"<a class='site-button radius-no' style='color:white;opacity: 0.5;'><i class='ti-shopping-cart'></i>Out Of Stock</a>";
                    strMobCart = @"<li class='mob-outstack-btn'><a class='radius-no'><i class='ti-shopping-cart'></i>&nbsp;Out Of Stock</a></li>";
                }
                strShortDesc = Convert.ToString(productDetails.ProductShortDesc.ToString());

                int tcount = 1;
                foreach (string tags in Convert.ToString(productDetails.ProductTags).Split('|'))
                {
                    string comma = (tcount == Convert.ToString(productDetails.ProductTags).Split('|').Count()) ? "" : ", ";
                    strTags += "<a href='/Category/" + CommonClass.seourl(tags) + "'>" + tags + "</a>" + comma;
                    tcount++;
                }
                strTags = strTags.TrimEnd(',');
                strDesc = Convert.ToString(productDetails.FullDesc);
                strInside = Convert.ToString(productDetails.UseIns);
                strRituals = Convert.ToString(productDetails.Specification);
                strQuality = Convert.ToString(productDetails.Quality);
                strFacts = Convert.ToString(productDetails.Facts);
                strPImage = "https://healthcarebeauty.in/" + Convert.ToString(productDetails.SmallImage);

                HtmlMeta metaUrl = new HtmlMeta();
                metaUrl.Attributes.Add("property", "og:url");
                metaUrl.Content = "https://healthcarebeauty.in/shop/" + CommonClass.seourl(productDetails.Category.ToString()) + "/" + CommonClass.seourl(productDetails.ProductName.ToString());
                MetaPlaceHolder.Controls.Add(metaUrl);

                HtmlMeta metaType = new HtmlMeta();
                metaType.Attributes.Add("property", "og:type");
                metaType.Content = "website";
                MetaPlaceHolder.Controls.Add(metaType);

                HtmlMeta metaTitle = new HtmlMeta();
                metaTitle.Attributes.Add("property", "og:title");
                metaTitle.Content = Convert.ToString(productDetails.BrandPageTitle);
                MetaPlaceHolder.Controls.Add(metaTitle);

                Strmetadesc= Convert.ToString(productDetails.BrandMetaDesc); 

                HtmlMeta metaDesc = new HtmlMeta();
                metaDesc.Attributes.Add("property", "og:description");
                metaDesc.Content = Convert.ToString(productDetails.BrandMetaDesc);
                MetaPlaceHolder.Controls.Add(metaDesc);

                HtmlMeta metaImage = new HtmlMeta();
                metaImage.Attributes.Add("property", "og:image");
                metaImage.Content = "https://healthcarebeauty.in/" + (productDetails.HOverImage == "" ? productDetails.SmallImage : productDetails.HOverImage);
                MetaPlaceHolder.Controls.Add(metaImage);

                var link = new HtmlLink();
                link.Attributes.Add("rel", "canonical");

                link.Href = "https://healthcarebeauty.in/shop/" + CommonClass.seourl(productDetails.Brand.ToString()) + "/" + productDetails.ProductUrl;
                MetaPlaceHolder.Controls.Add(link);
            }
            else
            {
              //  Response.Redirect("/404");
                Response.Redirect("/");
            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "GetProductList", ex.Message);
        }
    }
    public void GetAllProductSizes(string id)
    {
        try
        {
            List<ProductPrices> batches = ProductPrices.GetAllProductPrices(conGV).Where(x => x.Pid == Convert.ToString(id)).ToList();
            idPriceDrop.Items.Clear();
            if (batches.Count > 0)
            {
                foreach (ProductPrices prc in batches)
                {
                    idPriceDrop.Items.Add(new ListItem(prc.ProductSize + " - " + prc.SizeDesc, prc.Id.ToString()));
                }
                //idPriceDrop.DataSource = batches;
                //idPriceDrop.DataValueField = "Id";
                //idPriceDrop.DataTextField = "ProductSize";
                //idPriceDrop.DataBind();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProductSizes", ex.Message);
        }
    }
    public void GetFaq()
    {
        try
        {
             
            List<FAQs> fAQs = FAQs.GetAllProductFAQ(conGV).Where(x => x.Pid == strPId).ToList();
            if (fAQs.Count > 0)
            {
                int i = 0;
                foreach (FAQs dr in fAQs)
                {
                    string comma = fAQs.Count == (i + 1) ? "" : ",";
                    strFaq2 += @"<div class='panel'> <div class='acod-head'>
                                                                                    <h6 class='acod-title'>
                                                                                        <a class=''>" + (i + 1) + @". " + dr.Question + @"</a> </h6>
                                                                                </div>
                                                                                <div id='faq" + dr.Id + @"' class='acod-body' style=''>
                                                                                    <div class='acod-content'>" + dr.Answer + @"</div>
                                                                                </div>
                                                                            </div>";

                    i++;
                }
            }
           
        }
        catch (Exception ex)
        {

        }
    }
    public void GetSubCatFaq()
    {
        try
        {
            int flp = 0;
            List<SubCategoryFAQs> fAQs = SubCategoryFAQs.GetAllSubCategoryFAQs(conGV, strBrandnSubCat);
            foreach (SubCategoryFAQs dr in fAQs)
            {
                //string comma = fAQs.Count == (flp + 1) ? "" : ",";
                strSubCatFAQ += @"<div class='panel'> <div class='acod-head'>
                                                                                    <h6 class='acod-title'>
                                                                                        <a  class=''>" + (flp + 1) + @". " + dr.Question + @"</a> </h6>
                                                                                </div>
                                                                                <div id='faq" + dr.Id + @"' class='acod-body' style=''>
                                                                                    <div class='acod-content'>" + dr.Answer + @"</div>
                                                                                </div>
                                                                            </div>";

                flp++;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetSubCatFaq", ex.Message);
        }
    }
    public string GetRatings(decimal avgRate)
    {
        string x = "";
        try
        {
            string rev = "";
            switch ((int)Math.Round(avgRate))
            {
                case 1:
                    rev = "<i class='fa fa-star'></i><i class='fa fa-star-o'></i><i class='fa fa-star-o'></i><i class='fa fa-star-o'></i><i class='fa fa-star-o'></i>";
                    break;
                case 2:
                    rev = "<i class='fa fa-star'></i><i class='fa fa-star'></i><i class='fa fa-star-o'></i><i class='fa fa-star-o'></i><i class='fa fa-star-o'></i>";
                    break;
                case 3:
                    rev = "<i class='fa fa-star'></i><i class='fa fa-star'></i><i class='fa fa-star'></i><i class='fa fa-star-o'></i><i class='fa fa-star-o'></i>";
                    break;
                case 4:
                    rev = "<i class='fa fa-star'></i><i class='fa fa-star'></i><i class='fa fa-star'></i><i class='fa fa-star'></i><i class='fa fa-star-o'></i>";
                    break;
                case 5:
                    rev = "<i class='fa fa-star'></i><i class='fa fa-star'></i><i class='fa fa-star'></i><i class='fa fa-star'></i><i class='fa fa-star'></i>";
                    break;
            }
            x = @"<ul class='item-review'>" + rev + @"</ul>";
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "GetRatings", ex.Message);
        }
        return x;
    }
    public void GetAllAlternativeProducts()
    {
        string stock = "", actp = "", cartStatus = "";
        try
        {
            List<ProductPricesWithDiscount> lstProduct = ProductPricesWithDiscount.GetProductWithPrices(conGV, strPName.Trim().ToLower()).Where(x => x.Status.ToLower() == "active").ToList();
            if (lstProduct.Count > 0)
            {
                int i = 0;
                string[] tags = lstProduct[0].AlternativeProduct.ToString().Split('|');
                foreach (string tag in tags)
                {
                    List<ProductPricesWithDiscount> lstAlter = ProductPricesWithDiscount.GetProductWithPricesWithId(conGV, tag.Trim()).ToList();
                    if (lstAlter.Count > 0)
                    {
                        foreach (ProductPricesWithDiscount lstAlterProd in lstAlter)
                        {
                            if (i < 4)
                            {
                                string url = "/shop/" + lstAlterProd.ProductUrl.ToString();
                                if (lstAlterProd.ActualPrice.ToString() != "")
                                {
                                    actp = @"<del><i class='fa fa-inr' ></i> " + lstAlterProd.ActualPrice + @"</del>";
                                }
                                else
                                {
                                    actp = "";
                                }
                                if (lstAlterProd.InStock.ToString() == "Yes")
                                {
                                    stock = @"<div class='item-img'>
                            <a href ='" + url + @"'><img src = '/" + lstAlterProd.SmallImage + @"' title='" + lstAlterProd.ImageTitle + @"' alt='" + lstAlterProd.AltTags + @"' />
                              <img src = '/" + lstAlterProd.SmallImage + @"' alt='" + lstAlterProd.AltTags + @"' title='" + lstAlterProd.ImageTitle + @"' class='main-top' /></a>
                            <a href ='" + url + @"'><div class='item-info-in'><p class='m - b10'>" + lstAlterProd.ProductShortDesc + @".</p></div></a>
                        </div>";

                                    strAlternativeProd += @"<div class='item new-products-sec'>
                                <div class='item-box item-box11 m-b10'>
                       " + stock + @"

                        <div class='item-info item-info11 text-center text-black p-a10'>
                            <h6 class='item-title font-weight-500'><a href ='" + url + @"'>" + lstAlterProd.ProductName + @"</a></h6>
                            " + GetRatings(Convert.ToDecimal(lstAlterProd.Id)) + @"
                            <h4 class='item-price'>" + actp + @" &nbsp;&nbsp;<span class='text-primary'><i class='fa fa-inr' ></i> " + lstAlterProd.DiscountPrice + @"</span></h4>
                        </div>
<div class='new-btn-sec'>
<div>
<div class='cart-btn-1 new-sec-1'>
<div class='d-flex-btns'><a href='javascript:void(0);' class='cartitemnew cart-btn-new' data-type='Add' id='" + lstAlterProd.Id + @"' pid='" + lstAlterProd.Pid.ToString() + @"'><i class='ti-shopping-cart'></i> Add to Cart</a> <a href='javascript:void(0);' class='cartitemnew buy-btn-new dpbuynow' data-type='Buy' id='" + lstAlterProd.Id + @"'  pid='" + lstAlterProd.Pid + @"'><i class='fa fa-bolt'></i> Buy now</a></div>
</div>

</div>


                         </div>
                    </div>
                </div>";
                                }
                                else
                                {
                                    stock = @"<div class='item-img'>
<a href='" + url + @"'>
                             <img src = '/" + lstAlterProd.HOverImage + @"' title='" + lstAlterProd.ImageTitle + @"' alt='" + lstAlterProd.AltTags + @"' />
                              <img src = '/" + lstAlterProd.SmallImage + @"' alt='" + lstAlterProd.AltTags + @"' title='" + lstAlterProd.ImageTitle + @"' class='main-top'/> 
                            
                        
</a></div>";

                                    strAlternativeProd += @"<div class='item new-products-sec'>
                                <div class='item-box item-box11 m-b10'>

                       " + stock + @"
                        <div class='item-info item-info11 text-center text-black p-a10'>
                            <h6 class='item-title font-weight-500'><a href ='" + url + @"'>" + lstAlterProd.ProductName + @"</a></h6>
                            " + GetRatings(Convert.ToDecimal(lstAlterProd.Id)) + @"
                            <h4 class='item-price'>" + actp + @" &nbsp;&nbsp;<span class='text-primary'><i class='fa fa-inr' ></i> " + lstAlterProd.ActualPrice + @"</span></h4>
                        </div>
<div class='new-btn-sec'>
<div>
<div class='cart-btn-1 new-sec-1 stockbtn'>
<div class='out-stock-btn'><a href='#myModal-22' role='button' data-toggle='modal' class='popup-1' id='" + lstAlterProd.Id + @"'>Out of Stock - Notify Me</a></div>
</div>

</div>
</div> 
                        
                    </div>
                </div>";
                                }
                            }
                        }
                    }
                    i++;
                }
            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "GetAllAlternativeProducts", ex.Message);
        }
    }
    protected void btnRev_Click(object sender, EventArgs e)
    {
        try
        {
            AddRatings addRatings = new AddRatings();
            addRatings.ProductId = txtpid.Text;
            addRatings.Name = txtNameR.Text;
            addRatings.Email = txtEmailR.Text;
            addRatings.Message = txtrev.InnerText;
            addRatings.Ratings = Convert.ToInt32(txtRating.Text);
            addRatings.AddedOn = CommonClass.ISTINIDAtime();
            addRatings.Added_IP = CommonClass.IPAddress();
            addRatings.Status = "Active";
            int exec = AddRatings.WriteReview(conGV, addRatings);
            if (exec > 0)
            {
                GetProductDetailsByCategory();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", "alert('Thank You, For Your ratings...!');", true);
                txtNameR.Text = txtEmailR.Text = txtrev.InnerText = "";
            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "btnRate_Click", ex.Message);
        }
    }

    protected void idPriceDrop_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            ProductPrices prices = ProductPrices.GetAllProductPrices(conGV).Where(x => x.Id == Convert.ToInt32(idPriceDrop.SelectedValue)).FirstOrDefault();
            if (prices != null)
            {
                GetProductDetailsByCategory();
                strActual = prices.ActualPrice.ToString();
                strDiscount = prices.DiscountPrice.ToString();
                decimal act = 0, dis = 0;
                decimal.TryParse(prices.ActualPrice.ToString(), out act);
                decimal.TryParse(prices.DiscountPrice.ToString(), out dis);
                strPercentage = Math.Round(Convert.ToDecimal(100) - (dis / (act / Convert.ToDecimal(100)))).ToString() + "%";
            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "idPriceDrop_SelectedIndexChanged", ex.Message);

        }
    }
}