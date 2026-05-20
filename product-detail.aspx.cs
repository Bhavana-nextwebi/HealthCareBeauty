using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Xml.Linq;

public partial class product_detail : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ToString());
    public string strDL_Disount = "", strDL_Brand = "", strDL_Cat = "", strDL_Vari = "";
    public string prid = "", strProducts = "", strPName = "", strPLink = "", strWeight = "", strBr = "", strImg = "", strDesc = "", strRev = "", strActual = "", strDiscount = "", strRatingCount = "";
    public string strFacts = "", strInside = "", strQuality = "", strCart = "", strStock = "", strRituals = "", strProductName = "", strShortDesc = "", strPercentage = "", strTags = "", strBrandnCat = "", strBrandnCatUrl = "", Strmetadesc = "";
    public string strPId = "", strProductCode = "", strFAQ = "", strSubCatFAQ = "", strAlternativeProd = "", strFaq2 = "", strRevAVG = "", strAVG = "", strRatingDisplay = "", strProductId = "", strRevCount = "", strBrandnSubCat = "", strBrandnSubCatUrl = "", strPImage = "", strHowToUse = "", strMobCart = "", StrBrand = "";
    public int flp = 0;
    protected void Page_Load(object sender, EventArgs e)
    {

        //btnRev.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnRev, null) + ";");
        strPName = Convert.ToString(RouteData.Values["ProductName"]);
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
            var mainList = AddRatings.BindAllProductRiview(conGV, pid).Where(x => x.Status.ToLower() == "approved").OrderByDescending(s => Convert.ToDateTime(s.AddedOn)).ToList();

            List<AddRatings> addRatings = mainList.Take(3).ToList();
            if (addRatings.Count > 0)
            {
                strRevCount = Convert.ToString(mainList.Count);
                double avg = addRatings.Average(x => x.Ratings);
                strRevAVG = Convert.ToString(avg);
                if (avg > 0 && avg <= 1)
                {
                    strAVG = "<div class='shop-item-rating' title='" + avg.ToString(".#") + @"'><span class='rating-bx'><i class='fa fa-star'></i><i class='fa fa-star-o'></i><i class='fa fa-star-o'></i><i class='fa fa-star-o'></i><i class='fa fa-star-o'></i></span><span>" + strRatingCount + @" ratings</span></div>";
                }
                else if (avg > 1 && avg <= 2)
                {
                    strAVG = "<div class='shop-item-rating' title='" + avg.ToString(".#") + @"'><span class='rating-bx'><i class='fa fa-star'></i><i class='fa fa-star'></i><i class='fa fa-star-o'></i><i class='fa fa-star-o'></i><i class='fa fa-star-o'></i></span><span>" + strRatingCount + @" ratings</span></div>";
                }
                else if (avg > 2 && avg <= 3)
                {
                    strAVG = "<div class='shop-item-rating' title='" + avg.ToString(".#") + @"'><span class='rating-bx'><i class='fa fa-star'></i><i class='fa fa-star'></i><i class='fa fa-star'></i><i class='fa fa-star-o'></i><i class='fa fa-star-o'></i></span><span>" + strRatingCount + @" ratings</span></div>";
                }
                else if (avg > 3 && avg <= 4)
                {
                    strAVG = "<div class='shop-item-rating' title='" + avg.ToString(".#") + @"'><span class='rating-bx'><i class='fa fa-star'></i><i class='fa fa-star'></i><i class='fa fa-star'></i><i class='fa fa-star'></i><i class='fa fa-star-o'></i></span><span>" + strRatingCount + @" ratings</span></div>";
                }
                else if (avg > 4 && avg <= 5)
                {
                    strAVG = "<div class='shop-item-rating' title='" + avg.ToString(".#") + @"'><span class='rating-bx'><i class='fa fa-star'></i><i class='fa fa-star'></i><i class='fa fa-star'></i><i class='fa fa-star'></i><i class='fa fa-star'></i></span><span>" + strRatingCount + @" ratings</span></div>";
                }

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
                strAVG = "<div class='shop-item-rating' title='" + 5.ToString(".#") + @"'><span class='rating-bx'><i class='fa fa-star'></i><i class='fa fa-star'></i><i class='fa fa-star'></i><i class='fa fa-star'></i><i class='fa fa-star'></i></span><span>" + 5.ToString(".#") + @" " + strRatingCount + @" ratings</span></div>";
                strRevCount = "0";
                strRatingDisplay = "style='display:none;'";
            }
        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
            CommonClass.CaptureException(Request.Url.PathAndQuery, "GetReviews", ex.Message);
        }
    }
    public void GetProductImages(string pid, string ImageTitle, string alttag)
    {
        try
        {
            string img = "", main = "", climg = "";
            List<ProductGallery> lstGallery = ProductGallery.GetAllProductGalleryByProductId(conGV, pid).OrderBy(s => s.GalleryOrder).ToList();

            if (lstGallery.Count > 0)
            {
                foreach (ProductGallery dr in lstGallery)
                {
                    img += @"<li class=' ' id='mainNav'><a href='#" + dr.Id + @"' class='active1'>
                              <img src = '/" + dr.Images + @"'  title='" + ImageTitle + @"' alt='" + alttag + @"' /></a></li>";
                    main += @"<li id='" + dr.Id + @"' class='page-section'>
                                                <a href = '/" + dr.Images + @"' class='lsb-preview draggable' data-lsb-group='header'>
                                                    <img src = '/" + dr.Images + @"' title='" + ImageTitle + @"' alt='" + alttag + @"' /></a></li>";

                    climg += @"<li class='page-section'>
                                                <a href = '/" + dr.Images + @"' class='lsb-preview draggable' data-lsb-group='header'>
                                                    <img src = '/" + dr.Images + @"' title='" + ImageTitle + @"' alt='" + alttag + @"' /></a></li>";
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
            ProductPricesWithDiscount productDetails = ProductPricesWithDiscount.GetProductWithPrices(conGV, strPName.Trim().ToLower().ToString()).FirstOrDefault();
            if (productDetails == null)
            {
                // Response.Redirect("/404");
                Response.Redirect("/");
            }


            if (Request.Cookies["hcb_ec_id"] == null)
            {
                if (productDetails.Status.ToLower() != "active")
                {
                    productDetails = null;
                }
            }

            if (productDetails != null)
            {
                Page.Title = productDetails.PageTitle.ToString();
                //Page.MetaKeywords = productDetails.MetaKeys.ToString();
                //Page.MetaDescription = productDetails.MetaDesc.ToString();


                strProductId = productDetails.ProductId.ToString();
                strPId = productDetails.Id.ToString();
                StrBrand = productDetails.Brand.ToString();
                GetFaq();
                strProductName = productDetails.ProductName.ToString();
                strProductCode = productDetails.ProductId.ToString();
                strActual = productDetails.ActualPrice.ToString();
                strDiscount = productDetails.DiscountPrice.ToString();
                strRatingCount = productDetails.Id.ToString().Length > 2 ? "6" + productDetails.Id.ToString() : "36" + productDetails.Id.ToString();
                strBrandnCat = productDetails.Category.ToString();
                strBrandnCatUrl = CommonClass.seourl(productDetails.Category.ToString());
                strBrandnSubCat = productDetails.SubCategory.ToString();
                strBrandnSubCatUrl = CommonClass.seourl(productDetails.Category.ToString()) + "/" + CommonClass.seourl(productDetails.SubCategory.ToString());
                strHowToUse = productDetails.UseIns.ToString() == "" ? "- - -" : productDetails.UseIns.ToString();
                decimal act = 0, dis = 0;
                decimal.TryParse(productDetails.ActualPrice.ToString(), out act);
                decimal.TryParse(productDetails.DiscountPrice.ToString(), out dis);


                strDL_Disount = (act - dis).ToString();
                //GetSubCatFaq();
                strPercentage = Math.Round(Convert.ToDecimal(100) - (dis / (act / Convert.ToDecimal(100)))).ToString() + "%";


                GetReviews(Convert.ToString(productDetails.Id));
                GetProductImages(Convert.ToString(productDetails.Id), Convert.ToString(productDetails.ImageTitle), Convert.ToString(productDetails.AltTags));
                if (productDetails.InStock.ToString() == "Yes")
                {
                    idAltProducts.Visible = false;
                    strStock = "<b>In Stock</b>";
                    strCart = @"<button class='site-button desk-cart-btn radius-no paddcart' data-type='Add' id='" + productDetails.Id.ToString() + @"'  pid='" + productDetails.Pid.ToString() + @"'><i class='ti-shopping-cart'></i>Add To Cart</button> <a class='site-button desk-cart-btn radius-no paddcart dpbuynow' data-type='Buy' id='" + productDetails.Id.ToString() + @"'  pid='" + productDetails.Pid.ToString() + @"'><i class='fa fa-bolt'></i> Buy Now</a>";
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
                strDesc = Convert.ToString(productDetails.FullDesc).Replace("<h1", "<h2").Replace("</h1>", "</h2>");
                strInside = Convert.ToString(productDetails.UseIns);
                strRituals = Convert.ToString(productDetails.Specification);
                strQuality = Convert.ToString(productDetails.Quality);
                strFacts = Convert.ToString(productDetails.Facts);
                strPImage = "https://healthcarebeauty.in/" + Convert.ToString(productDetails.SmallImage);

                HtmlMeta metatitle = new HtmlMeta();
                metatitle.Attributes.Add("name", "title");
                metatitle.Content = productDetails.PageTitle.ToString();
                MetaPlaceHolder.Controls.Add(metatitle);
                Strmetadesc = productDetails.MetaDesc.ToString();

                HtmlMeta metadescription = new HtmlMeta();
                metadescription.Attributes.Add("name", "description");
                metadescription.Content = productDetails.MetaDesc.ToString();
                MetaPlaceHolder.Controls.Add(metadescription);

                HtmlMeta metakeys = new HtmlMeta();
                metakeys.Attributes.Add("name", "keywords");
                metakeys.Content = productDetails.MetaKeys.ToString();
                MetaPlaceHolder.Controls.Add(metakeys);


                HtmlMeta metaUrl = new HtmlMeta();
                metaUrl.Attributes.Add("property", "og:url");
                metaUrl.Content = "https://healthcarebeauty.in/shop/" + CommonClass.seourl(productDetails.ProductName.ToString()).ToLower();
                MetaPlaceHolder.Controls.Add(metaUrl);

                HtmlMeta metaType = new HtmlMeta();
                metaType.Attributes.Add("property", "og:type");
                metaType.Content = "website";
                MetaPlaceHolder.Controls.Add(metaType);

                HtmlMeta metaTitle = new HtmlMeta();
                metaTitle.Attributes.Add("property", "og:title");
                metaTitle.Content = Convert.ToString(productDetails.PageTitle);
                MetaPlaceHolder.Controls.Add(metaTitle);

                HtmlMeta metaDesc = new HtmlMeta();
                metaDesc.Attributes.Add("property", "og:description");
                metaDesc.Content = Convert.ToString(productDetails.MetaDesc);
                MetaPlaceHolder.Controls.Add(metaDesc);

                HtmlMeta metaImage = new HtmlMeta();
                metaImage.Attributes.Add("property", "og:image");
                metaImage.Content = "https://healthcarebeauty.in/" + Convert.ToString(productDetails.SmallImage);
                MetaPlaceHolder.Controls.Add(metaImage);
                HtmlMeta metaImageWidth = new HtmlMeta();
                metaImageWidth.Attributes.Add("property", "og:image:width");
                metaImageWidth.Content = "1200";
                MetaPlaceHolder.Controls.Add(metaImageWidth);

                HtmlMeta metaImageHeight = new HtmlMeta();
                metaImageHeight.Attributes.Add("property", "og:image:height");
                metaImageHeight.Content = "630";
                MetaPlaceHolder.Controls.Add(metaImageHeight);
                //var link = new HtmlLink();
                //link.Attributes.Add("rel", "canonical");
                //link.Href = "https://healthcarebeauty.in/shop/" +   productDetails.ProductUrl.ToLower();
                //MetaPlaceHolder.Controls.Add(link);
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
            List<ProductPrices> batches = ProductPrices.GetAllProductPricesWithProductId(conGV, Convert.ToString(id));
            idPriceDrop.Items.Clear();
            if (batches.Count > 0)
            {
                strDL_Vari = batches[0].ProductSize + " - " + batches[0].SizeDesc;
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

            List<FAQs> fAQs = FAQs.GetAllProductFAQWithProductId(conGV, strPId);
            if (fAQs.Count > 0)
            {
                foreach (FAQs dr in fAQs)
                {
                    //string comma = fAQs.Count == (flp + 1) ? "" : ",";
                    strFaq2 += @"<div class='panel'> <div class='acod-head'>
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
            //            else
            //            {
            //                strFaq2 += @"<div class='panel'> <div class='acod-head'  itemscope itemprop='mainEntity' itemtype='https://schema.org/Question'>
            //<h6 class='acod-title'  itemprop='name' ><a class=''>1. How fast will it take for one to experience skin whitening after taking Glutathione tablets?</a> </h6>
            //</div><div id='faq1' class='acod-body' style='' itemscope itemprop='acceptedAnswer' itemtype='https://schema.org/Answer'><div class='acod-content' itemprop='text'>Duration of regular systemic impact on an average individual:<br/>
            //Fair to mediocre brown Complexion – 1 to 3 Months<br/>
            //Dark Brown Complexion – 1 to 6 Months<br/>
            //Extremely dark Complexion – 6 to 12 months<br/>
            //Black Complexion – 12 to 24 months</div></div></div>

            //<div class='panel'> <div class='acod-head'  itemscope itemprop='mainEntity' itemtype='https://schema.org/Question'>
            //<h6 class='acod-title'  itemprop='name' ><a class=''>2. Why some people get results quickly and others take a long time while using glutathione products?</a> </h6>
            //</div><div id='faq2' class='acod-body' style='' itemscope itemprop='acceptedAnswer' itemtype='https://schema.org/Answer'><div class='acod-content' itemprop='text'>Everybody has different metabolism and body weight. The fact that some people see results quickly is because their bodies have absorbed the components well and that's why it gives them a fast result.</div></div></div>

            //<div class='panel'> <div class='acod-head'  itemscope itemprop='mainEntity' itemtype='https://schema.org/Question'>
            //<h6 class='acod-title'  itemprop='name' ><a class=''>3. What is the recommended dosage of glutathione to achieve faster and visible results?</a> </h6>
            //</div><div class='acod-body' style='' itemscope itemprop='acceptedAnswer' itemtype='https://schema.org/Answer'><div class='acod-content' itemprop='text'>To achieve a faster result the right dosage for several people must be based on his/her body weight and skin tone. The standard dosage is 20-40mg per kilogram of body weight for 3 to 6 months.</div></div></div>

            //<div class='panel'> <div class='acod-head'  itemscope itemprop='mainEntity' itemtype='https://schema.org/Question'>
            //<h6 class='acod-title'  itemprop='name' ><a class=''>4. Do you think it is right to take a higher dosage of GLUTATHIONE  TABLETS?</a> </h6>
            //</div><div id='faq4' class='acod-body' style='' itemscope itemprop='acceptedAnswer' itemtype='https://schema.org/Answer'><div class='acod-content' itemprop='text'>There is no such thing as overdosage in whitening supplements. Fundamentally Glutathione is given at a daily dose of more than 500mg to certain patients. GLUTATHIONE and its components are all supplements; they are in existence in our body. They are water-soluble which just means that if there's anything in excess, it will be just excreted through urine or bile.
            //Some people with darker skin tone report that taking GLUTATHIONE along with vitamin C for three to six months or more lightens the color of their skin.</div></div></div>

            //<div class='panel'> <div class='acod-head'  itemscope itemprop='mainEntity' itemtype='https://schema.org/Question'>
            //<h6 class='acod-title'  itemprop='name' ><a class=''>5. Is it ok to continue some whitening cream or gel along with GLUTATHIONE TABLETS?</a> </h6>
            //</div><div id='faq5' class='acod-body' style='' itemscope itemprop='acceptedAnswer' itemtype='https://schema.org/Answer'><div class='acod-content' itemprop='text'>There is no problem if you continue using your usual skincare regimen (creams, lotions) but once the whitening process has started you might not need to purchase any creams to apply on skin. GLUTATHIONE  TABLET alone is ok and you will see it for yourself.</div></div></div>

            //<div class='panel'> <div class='acod-head'  itemscope itemprop='mainEntity' itemtype='https://schema.org/Question'>
            //<h6 class='acod-title'  itemprop='name' ><a class=''>6. How does the GLUTATHIONE TABLETS process start? Can it give an equal skin tone all over?</a> </h6>
            //</div><div class='acod-body' style='' itemscope itemprop='acceptedAnswer' itemtype='https://schema.org/Answer'><div class='acod-content' itemprop='text'>The reason why skin becomes white by using GLUTATHIONE TABLETS is that it reverses the dark melanin pigments turning to a light pigment and reduces melanocytes which produce melanin. Less the melanin, whiter the skin. The whitening process starts inside the skin going outside, that's the reason why it takes time to be able to see an initial change in your skin tone. The whitening process goes head to foot meaning that you will have a white even skin tone in your whole body.</div></div></div>

            //<div class='panel'> <div class='acod-head'  itemscope itemprop='mainEntity' itemtype='https://schema.org/Question'>
            //<h6 class='acod-title'  itemprop='name' ><a class=''>7. How do I consider GLUTATHIONE  TABLETS? Is it a drug, vitamin, or supplement?</a> </h6>
            //</div><div class='acod-body' style='' itemscope itemprop='acceptedAnswer' itemtype='https://schema.org/Answer'><div class='acod-content' itemprop='text'>GLUTATHIONE  TABLETS can be considered as food/dietary supplements. This is not a drug and so there are no known contradictions and precautions to be taken into consideration.</div></div></div>

            //<div class='panel'> <div class='acod-head'  itemscope itemprop='mainEntity' itemtype='https://schema.org/Question'>
            //<h6 class='acod-title'  itemprop='name' ><a class=''>8. Is it ok to take it along with my other medication? Is there anything I avoid when taking GLUTATHIONE  TABLETS?</a> </h6>
            //</div><div class='acod-body' style='' itemscope itemprop='acceptedAnswer' itemtype='https://schema.org/Answer'><div class='acod-content' itemprop='text'>GLUTATHIONE TABLETS shouldn't be taken by people taking the anti-psychotic drug and chemotherapeutic drug. Avoid taking alcoholic beverages; the appearance of alcohol in the stomach is one reason for your body to not fully grasp the whitening pill.</div></div></div>

            //<div class='panel'> <div class='acod-head'  itemscope itemprop='mainEntity' itemtype='https://schema.org/Question'>
            //<h6 class='acod-title'  itemprop='name' ><a class=''>9. Once I have achieved the skin tone I want, is it ok to stop taking GLUTATHIONE TABLETS or should I continue it?</a> </h6>
            //</div><div class='acod-body'  style='' itemscope itemprop='acceptedAnswer' itemtype='https://schema.org/Answer'><div class='acod-content' itemprop='text'>It is advisable to continue taking even though you have achieved the skin tone you want. Take 1 tablet a day as maintenance.</div></div></div>

            //<div class='panel'> <div class='acod-head'  itemscope itemprop='mainEntity' itemtype='https://schema.org/Question'>
            //<h6 class='acod-title'  itemprop='name' ><a class=''>10. Are the whitening effects of GLUTATHIONE TABLETS permanent? Will my skin go back to its original color once I quit it?</a> </h6>
            //</div><div id='faq10' class='acod-body' style='' itemscope itemprop='acceptedAnswer' itemtype='https://schema.org/Answer'><div class='acod-content' itemprop='text'>Its whitening effects are permanent only if you will maintain it (by avoiding exposure to sunlight). You won't go back to your original skin color even if you stop taking these supplements, however, there is a tendency for you to be tan or darken your skin if you expose yourself to sunlight and other harsh elements.</div></div></div>

            //<div class='panel'> <div class='acod-head'  itemscope itemprop='mainEntity' itemtype='https://schema.org/Question'>
            //<h6 class='acod-title'  itemprop='name' ><a class=''>11. Will exposure to sun affect the whitening or is it bad when I am taking GLUTATHIONE TABLETS?</a> </h6>
            //</div><div class='acod-body' style='' itemscope itemprop='acceptedAnswer' itemtype='https://schema.org/Answer'><div class='acod-content' itemprop='text'>Sunlight provides vitamin D but it is not safe for our skin to be exposed from it for the fact that our ozone layer is much depleted and so will not protect us from UV rays. Disclosure to sunlight will indirectly affect the whitening process since it enhances the melanin pigments to the skin, thus, it might delay the whitening process. It's not bad to be exposed to sunlight but at least have protection and be certain, not to be exposed for a long period.</div></div></div>

            //<div class='panel'> <div class='acod-head'  itemscope itemprop='mainEntity' itemtype='https://schema.org/Question'>
            //<h6 class='acod-title'  itemprop='name' ><a href='#' class=''>12. What if I am taking GLUTATHIONE  TABLETS and am exposed to sunlight, what should I do?</a> </h6>
            //</div><div id='faq12' class='acod-body' style='' itemscope itemprop='acceptedAnswer' itemtype='https://schema.org/Answer'><div class='acod-content' itemprop='text'>Apply sunblock or sunscreen lotion that has an SPF of 45-60. It will shield you from the harmful effects of the sun.</div></div></div>

            //<div class='panel'> <div class='acod-head'  itemscope itemprop='mainEntity' itemtype='https://schema.org/Question'>
            //<h6 class='acod-title'  itemprop='name' ><a href='#' class=''>13. Is there any unfortunate side effect from long time use of GLUTATHIONE TABLETS?</a> </h6>
            //</div><div id='faq13' class='acod-body' style='' itemscope itemprop='acceptedAnswer' itemtype='https://schema.org/Answer'><div class='acod-content' itemprop='text'>There are no side effects or interactions known with oral administration of GLUTATHIONE TABLETS even in its continued use.</div></div></div>

            //<div class='panel'> <div class='acod-head'  itemscope itemprop='mainEntity' itemtype='https://schema.org/Question'>
            //<h6 class='acod-title'  itemprop='name' ><a href='#' class=''>14. Can slimming pills be taken along with GLUTATHIONE TABLETS?</a> </h6>
            //</div><div id='faq14' class='acod-body' style='' itemscope itemprop='acceptedAnswer' itemtype='https://schema.org/Answer'><div class='acod-content' itemprop='text'>L-GLUTATHIONE is recognized as a supplement and therefore safe to be used with other medications, vitamins, or supplements.</div></div></div>

            //<div class='panel'> <div class='acod-head'  itemscope itemprop='mainEntity' itemtype='https://schema.org/Question'>
            //<h6 class='acod-title'  itemprop='name' ><a href='#' class=''>15. Is it safe to be taken by young teens who want to be white?</a> </h6>
            //</div><div id='faq15' class='acod-body' style='' itemscope itemprop='acceptedAnswer' itemtype='https://schema.org/Answer'><div class='acod-content' itemprop='text'>Yes, it is safe to be taken by young teens from age 14 years and to all ages who also want to be white. Henceforth, the right dosage should be taken into consideration.</div></div></div>

            //<div class='panel'> <div class='acod-head'  itemscope itemprop='mainEntity' itemtype='https://schema.org/Question'>
            //<h6 class='acod-title'  itemprop='name' ><a class=''>16. How long will it take to gain results?</a> </h6>
            //</div><div id='faq16' class='acod-body' style='' itemscope itemprop='acceptedAnswer' itemtype='https://schema.org/Answer'><div class='acod-content' itemprop='text'>Following is the standard duration for each skin color:
            //Medium brown skin: 1-3 months<br/>
            //Dark brown skin: 3-6 months<br/>
            //Very dark skin: 6-12 months<br/>
            //Black skin: 2 years or more</div></div></div>

            //";
            //            }
        }
        catch (Exception ex)
        {

        }
    }
    public void GetSubCatFaq()
    {
        try
        {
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
            if (rev != "")
            {
                x = @"<ul class='item-review'>" + rev + @"</ul>";
            }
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
                                string url = "/shop/" + lstAlterProd.ProductUrl.ToString().ToLower();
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
<div class='d-flex-btns'><a href='javascript:void(0);' class='cartitemnew cart-btn-new' data-type='Add' id='" + lstAlterProd.Id + @"'  pid='" + lstAlterProd.Pid + @"'><i class='ti-shopping-cart'></i> Add to Cart</a> <a href='javascript:void(0);' class='cartitemnew buy-btn-new' id='" + lstAlterProd.Id + @"'  pid='" + lstAlterProd.Pid + @"' data-type='Buy'><i class='fa fa-bolt'></i> Buy now</a></div>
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
                    if (strAlternativeProd == "") { avilablepdt.Visible = false; } else { avilablepdt.Visible = true; }
                    i++;
                }
            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "GetAllAlternativeProducts", ex.Message);
        }
    }
    //protected void btnRev_Click(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        if (Page.IsValid)
    //        {
    //            AddRatings addRatings = new AddRatings();
    //            addRatings.ProductId = txtpid.Text.ToString();
    //            addRatings.Name = txtNameR.Text;
    //            addRatings.Email = txtEmailR.Text;
    //            addRatings.Message = txtrev.InnerText;
    //            addRatings.Ratings = Convert.ToInt32(txtRating.Text);
    //            addRatings.AddedOn = CommonClass.ISTINIDAtime();
    //            addRatings.Added_IP = CommonClass.IPAddress();
    //            addRatings.Status = "Active";
    //            int exec = AddRatings.WriteReview(conGV, addRatings);
    //            if (exec > 0)
    //            {
    //                GetProductDetailsByCategory();
    //                ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", "alert('Thank You, For Your ratings...!');", true);
    //                txtNameR.Text = txtEmailR.Text = txtrev.InnerText = "";
    //            }
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        CommonClass.CaptureException(Request.Url.PathAndQuery, "btnRate_Click", ex.Message);
    //    }
    //}
    protected void btnRev_Click(object sender, EventArgs e)
    {
        try
        {
            if ((Session["captchanum"].ToString() == txtCaptcha.Text))
            {
                SqlCommand cmd1 = new SqlCommand("Insert into AddRatings (ProductId,Name,Ratings,Email, Message, Added_On,Added_IP,Status) values(@ProductId,@Name,@Ratings,@Email,@Message,@Added_On,@Added_IP,@Status)", conGV);
                cmd1.Parameters.AddWithValue("@ProductId", SqlDbType.VarChar).Value = txtpid.Text;
                cmd1.Parameters.AddWithValue("@Name", SqlDbType.VarChar).Value = txtNameR.Text;
                cmd1.Parameters.AddWithValue("@Ratings", SqlDbType.VarChar).Value = txtRating.Text;
                cmd1.Parameters.AddWithValue("@Email", SqlDbType.VarChar).Value = txtEmailR.Text;
                cmd1.Parameters.AddWithValue("@Message", SqlDbType.VarChar).Value = txtrev.Text;
                cmd1.Parameters.AddWithValue("@Added_On", SqlDbType.VarChar).Value = CommonClass.ISTINIDAtime();
                cmd1.Parameters.AddWithValue("@Added_IP", SqlDbType.VarChar).Value = CommonClass.IPAddress();
                cmd1.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = "Active";
                conGV.Open();
                int exec = cmd1.ExecuteNonQuery();
                conGV.Close();
                if (exec > 0)
                {
                    FillCapctha();
                    txtNameR.Text = txtRating.Text = txtNameR.Text = txtEmailR.Text = txtrev.Text = txtCaptcha.Text = "";
                    lblstatus.Attributes.Add("class", "alert alert-success d-block");
                    //lblstatus.ForeColor = System.Drawing.Color.Green;
                    lblstatus.Text = "Thank You, For Your ratings...!";
                }
                else
                {
                    lblstatus.Attributes.Add("class", "alert alert-danger d-block");
                    lblstatus.Text = "There is some problem now. Please try after some time";
                }
            }
            else
            {
                lblstatus.Attributes.Add("class", "alert alert-danger d-block");
                lblstatus.Text = "Invalid Captcha";
            }
        }
        catch (Exception ex)
        {
            lblstatus.Attributes.Add("class", "alert alert-danger d-block");
            lblstatus.Text = "There is some problem now. Please try after some time";
        }
        //Repeat the details
        txtRating.Text = "5";
        GetProductDetailsByCategory();
        GetAllProductSizes(strPId);
        txtpid.Text = strPId;
    }

    void FillCapctha()
    {
        try
        {
            Image1.ImageUrl = "capcha.aspx?" + DateTime.Now.Ticks.ToString();
        }
        catch
        {
            throw;
        }
    }

    protected void ImageButton1_Click1(object sender, ImageClickEventArgs e)
    {
        FillCapctha();

        //Repeat the details
        txtRating.Text = "5";
        GetProductDetailsByCategory();
        GetAllProductSizes(strPId);
        txtpid.Text = strPId;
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

    [WebMethod(EnableSession = true)]
    public static string PincodeValidation(string pincode)
    {
        string res = "";
        try
        {
            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            using (var wb = new WebClient())
            {
                var response1 = wb.DownloadString("http://www.postalpincode.in/api/pincode/" + pincode);
                var responseData1 = JsonConvert.DeserializeObject<PostOfficeList>(response1);
                if (responseData1.Status.ToLower() == "success")
                {
                    var cnty = Convert.ToString(responseData1.PostOffice[0].Country);
                    if (cnty.ToLower() == "india")
                    {
                        res = "Success";
                    }
                    else
                    {
                        res = "N";
                    }
                }
                else
                {
                    res = "N";
                }
            }
        }
        catch (Exception ex)
        {
            res = "E";
            //CommonClass.CaptureException(Request.Url.PathAndQuery, "PincodeValidation", ex.Message);
        }
        return res;
    }
}