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

public partial class Reviews : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ToString());
    public string prid = "", strProducts = "", strPName = "", strPLink = "", strBr = "", strImg = "", strDesc = "", strRev = "", strActual = "", strDiscount = "", strRatingCount = "", strAlternativeProd="";
    public string strFacts = "", strInside = "", strQuality = "", strCart = "", strStock = "", strRituals = "", strProductName = "", strShortDesc = "", strPercentage = "", strTags = "", strBrandnCat = "", strBrandnCatUrl = "";
    public string strPId = "", strFAQ = "", strFaq2 = "", strProductId = "", strRevCount = "", strBrandnSubCat = "", strBrandnSubCatUrl = "", strPImage = "";

    protected void Page_Load(object sender, EventArgs e)
    {


        if (string.IsNullOrEmpty(Convert.ToString(RouteData.Values["ProductName"])))
        {
            Response.Redirect("/404");
        }
        strPName = urlval(Convert.ToString(RouteData.Values["ProductName"]));
        strPLink = "" + Convert.ToString(RouteData.Values["ProductName"]).ToLower();
        GetProductDetailsByCategory();
        GetAllAlternativeProducts();
    }

    public string urlval(string url)
    {
        string[] strArr = url.Split('-');
        string resulturl = string.Empty;
        for (int i = 0; i < strArr.Length; i++)
        {
            if (resulturl == "")
            {
                resulturl = strArr[i];
            }
            else
            {
                resulturl = resulturl + " " + strArr[i];
            }
        }
        return resulturl;
    }

    public void GetProductImages(string id)
    {
        try
        {
             
            List<ProductGallery> pg = ProductGallery.GetAllProductGalleryByProductId(conGV, id);
            if (pg.Count > 0)
            {
                strPImage = "/" + pg[0].Images;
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
            

         //   ProductPricesWithDiscount productDetails = ProductPricesWithDiscount.GetProductWithPrices(conGV, strPName.Trim().ToLower()).FirstOrDefault();
            ProductPricesWithDiscount productDetails = ProductPricesWithDiscount.GetProductWithPrices(conGV, Convert.ToString(RouteData.Values["ProductName"])).FirstOrDefault();

            if (productDetails != null)
            {
              
                Page.Title = productDetails.ProductName + " reviews | healthcarebeauty.in";
                Page.MetaKeywords = productDetails.MetaKeys;
                Page.MetaDescription = productDetails.MetaDesc;
                strProductName = productDetails.ProductName;
                strProductId = productDetails.ProductId;
                strPId = productDetails.Id.ToString();
                strShortDesc = productDetails.ProductShortDesc;
                strPImage = "/" + productDetails.SmallImage.ToString();
                GetProductImages(productDetails.Id.ToString());
                GetReviews(productDetails.Id.ToString());
                //var link = new HtmlLink();
                //link.Href = "https://healthcarebeauty.in/review/" + productDetails.ProductUrl.ToLower();
                //link.Attributes.Add("rel", "canonical");
                //MetaPlaceHolder.Controls.Add(link);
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
    public void GetAllAlternativeProducts()
    {
        string stock = "", actp = "";
        try
        {
           List<ProductPricesWithDiscount> lstProduct = ProductPricesWithDiscount.GetProductWithPrices(conGV, Convert.ToString(RouteData.Values["ProductName"])).Where(x => x.Status.ToLower() == "active").ToList();
           // List<ProductPricesWithDiscount> lstProduct = ProductPricesWithDiscount.GetProductWithPrices(conGV, strProductName.Trim().ToLower()).Where(x => x.Status.ToLower() == "active").ToList();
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

                                    strAlternativeProd += @"<div class='col-lg-3 col-md-6 col-sm-6 col-6 new-products-sec'>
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
<p><a href='javascript:void(0);' class='cartitem' id='" + lstAlterProd.Id + @"'  pid='" + lstAlterProd.Pid + @"'><i class='ti-shopping-cart'></i> Add to Cart</a></p>
</div>

</div>


                         </div>
                    </div>
                </div><div class='bb'></div>";
                                }
                                else
                                {
                                    stock = @"<div class='item-img'>
<a href='" + url + @"'>
                             <img src = '/" + lstAlterProd.HOverImage + @"' title='" + lstAlterProd.ImageTitle + @"' alt='" + lstAlterProd.AltTags + @"' />
                              <img src = '/" + lstAlterProd.SmallImage + @"' alt='" + lstAlterProd.AltTags + @"' title='" + lstAlterProd.ImageTitle + @"' class='main-top'/> 
                            
                        
</a></div>";

                                    strAlternativeProd += @"<div class='col-lg-3 col-md-6 col-sm-6 col-6 new-products-sec'>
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
<p><a href='#myModal-22' role='button' data-toggle='modal' class='popup-1' id='" + lstAlterProd.Id + @"'>Out of Stock - Notify Me</a></p>
</div>

</div>
</div> 
                        
                    </div>
                </div><div class='bb'></div>";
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
    public void GetReviews(string pid)
    {
        try
        {
            strRev = "";
            //DataTable dt = new DataTable();
            //SqlCommand cmd = new SqlCommand("select * from AddRatings where Status='Approved' and ProductId=@ProductId order by id desc", conGV);
            //cmd.Parameters.AddWithValue("@ProductId", SqlDbType.NVarChar).Value = strPId;
            //SqlDataAdapter da = new SqlDataAdapter(cmd);
            //da.Fill(dt);
            List<AddRatings> ratings = AddRatings.BindAllProductRiview(conGV, pid).Where(x => x.Status.ToLower() == "approved").OrderByDescending(s => Convert.ToDateTime(s.AddedOn)).ToList();

            if (ratings.Count > 0)
            {
                foreach (AddRatings dr in ratings)
                {
                    decimal rate = 0;
                    decimal.TryParse(Convert.ToString(dr.Ratings), out rate);
                    strRev += @"<li class='comment'> <div class='comment-body'> <div class='comment-author vcard'> 
                                                                                                    <cite class='fn'>" + dr.Name + @"</cite> <span class='says'>says:</span>
                                                                                                </div>
                                                                                                <div class='comment-meta'><a href='#'>&nbsp;" + Convert.ToDateTime(dr.AddedOn).ToString("MMMM dd, yyyy") + @" </a> </div>

                                                                                                <div class='ratings'>
                                                                                                    <div class='rating-box'>
                                                                                                        <div style='width: " + (rate * 20) + @"%' class='rating'></div>
                                                                                                    </div> 
                                                                                                </div> 
                                                                                                <p> " + dr.Message + @"
                                                                                                </p>

                                                                                            </div> 
                                                                                        </li>";
                }
            }

            strRevCount = ratings.Count.ToString();
        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
            CommonClass.CaptureException(Request.Url.PathAndQuery, "GetReviews", ex.Message);
        }
    }

}