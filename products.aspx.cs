
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class products : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ToString());
    public string category = "", h1title = "", strcat = "", strBlogs = "", strSubcat = "", strDesc = "", strSCList = "", strCName = "", strProducts = "", strBnr = "", strCss = "", strBnrM = "", strCategory = "", strCatUrl = "";
    public string strDeliveryBy = "", strHighRecomnd = "", strInStock = "", strHighlyRated = "", strPriceRange = "", srtDesc = "", strFulldesc = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        category = Convert.ToString(RouteData.Values["CName"]);
        if (string.IsNullOrEmpty(category))
        {
            Response.Redirect("/404");
        }

        GetBanner();
        if (!IsPostBack)
        {
            //GetAllProducts();
        }
    }
    public void GetAllTop4Blog(string rid)
    {
        try
        {
            strBlogs = "";
            List<Blogs> lstBrand = new List<Blogs>();
            if (rid == "")
            {
                lstBrand = Blogs.GetTop4Blog(conGV);
            }
            else
            {
                lstBrand = Blogs.GetAllBlogMapped(conGV, rid).Take(4).OrderByDescending(x => x.Id).ToList();
            }
            if (lstBrand.Count > 0)
            {
                foreach (Blogs bg in lstBrand)
                {
                    string sUrl = "/blogs/" + bg.BlogUrl.ToString().ToLower();
                    strBlogs += @"<div class='col-sm-12 col-md-3'>
                <div class='blog-div newbloglist'>
                    <img src='/" + bg.SmallImg + @"' alt='Image' class='img-responsive'>
<div class='blog-inner'>
<p> By <a href='' class='links'>" + bg.BlogAuthor + @"</a> </p>  <p>" + Convert.ToDateTime(bg.PostedOn).ToString("dd MMM yyyy") + @"</p>
                    <a href='" + sUrl + @"'><h6>" + bg.BlogName + @"</h6></a>
</div>
                </div>
            </div>";
                }
            }
            if (strBlogs == "")
            {
                divRelevantBlogs.Visible = false;
            }
            else { divRelevantBlogs.Visible = true; }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "GetTop4Blogs", ex.Message);
        }
    }
    public void GetBanner()
    {
        try
        {
            Category brand = Category.GetAllCategory(conGV).Where(x => x.CategoryUrl.Trim().ToLower() == category.Trim().ToLower()).FirstOrDefault();

            if (brand != null)
            {
                strCName = brand.CategoryName.ToString();
                srtDesc = brand.ShortDesc.ToString().Replace("<h1>", "<h2>").Replace("</h1>", "</h2>");
                strCategory = brand.CategoryName.ToString();
                strCatUrl = brand.CategoryUrl.ToString();

                if (!string.IsNullOrEmpty(brand.H1))
                {
                    h1title = brand.H1.ToString();
                }
                else
                {
                    h1title = brand.CategoryName.ToString();
                }


                GetAllTop4Blog(brand.MappedBlogs);

                HtmlMeta metaUrl = new HtmlMeta();
                metaUrl.Attributes.Add("property", "og:url");
                metaUrl.Content = "https://www.healthcarebeauty.in/" + brand.CategoryUrl.ToString().ToLower();
                MetaPlaceHolder.Controls.Add(metaUrl);

                HtmlMeta metaType = new HtmlMeta();
                metaType.Attributes.Add("property", "og:type");
                metaType.Content = "website";
                MetaPlaceHolder.Controls.Add(metaType);

                HtmlMeta metaTitle = new HtmlMeta();
                metaTitle.Attributes.Add("property", "og:title");
                metaTitle.Content = brand.PageTitle.ToString(); ;
                MetaPlaceHolder.Controls.Add(metaTitle);

                HtmlMeta metaDesc = new HtmlMeta();
                metaDesc.Attributes.Add("property", "og:description");
                metaDesc.Content = brand.MetaDesc.ToString();
                MetaPlaceHolder.Controls.Add(metaDesc);

                HtmlMeta metaImage = new HtmlMeta();
                metaImage.Attributes.Add("property", "og:image");
                if (!string.IsNullOrEmpty(brand.BannerImage))
                {
                    metaImage.Content = "https://www.healthcarebeauty.in/" + brand.BannerImage;

                }
                else if (!string.IsNullOrEmpty(brand.MobileImage))
                {
                    metaImage.Content = "https://www.healthcarebeauty.in/" + brand.MobileImage;
                }
                else
                {
                    metaImage.Content = "https://www.healthcarebeauty.in/images/healthcare-logo.png";
                }
                MetaPlaceHolder.Controls.Add(metaImage);

                var link = new HtmlLink();
                link.Href = "https://www.healthcarebeauty.in/" + brand.CategoryUrl.ToString().ToLower();
                link.Attributes.Add("rel", "canonical");
                MetaPlaceHolder.Controls.Add(link);

                Page.Title = brand.PageTitle.ToString(); ;
                Page.MetaKeywords = brand.MetaKeys.ToString();
                Page.MetaDescription = brand.MetaDesc.ToString();
                strFulldesc = brand.FullDesc.ToString().Replace("<h1>", "<h2>").Replace("</h1>", "</h2>");
            }
            else
            {

            }

        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "GetProductList", ex.Message);
        }
    }
    //    public void GetAllProducts()
    //    {
    //        string min = "", max = "";
    //        string cartStatus = "", stock = "", actp = "";
    //        try
    //        {
    //            strDeliveryBy = ddlD.SelectedIndex == 0 ? "" : ddlD.SelectedItem.Text;
    //            strInStock = chbINStock.Checked ? "Yes" : "";
    //            strHighlyRated = chbHighRecomend.Checked ? "Yes" : "";
    //            strPriceRange = ddlPriceRange.SelectedIndex == 0 ? "" : ddlPriceRange.SelectedItem.Text;
    //            if (strPriceRange != "")
    //            {
    //                min = (strPriceRange.Split('-'))[0];

    //                max = (strPriceRange.Split('-'))[1];
    //            }
    //            else
    //            {
    //                min = "0"; max = "100000";
    //            }

    //            var ch = Category.CheckCatExist(conGV, category);
    //            if (ch.Count == 0)
    //            {
    //                Response.Redirect("/404");
    //            }


    //            List<ProductPricesWithDiscount> lstBrands = ProductPricesWithDiscount.GetAllProductsWithBrandFilters(conGV, "Category", category, strDeliveryBy, strInStock, strHighlyRated, min, max).OrderBy(s => Convert.ToDecimal(s.CategoryOrder)).ToList();
    //            if (strInStock == "")
    //            {
    //                lstBrands = lstBrands.OrderByDescending(s => s.InStock).ToList();
    //            }
    //            if (lstBrands.Count > 0)
    //            {
    //                foreach (var ProdObj in lstBrands)
    //                {
    //                    string url = "/shop/" + CommonClass.seourl(ProdObj.ProductUrl.ToString()).ToLower();
    //                    if (ProdObj.HighlyRecomended == "Yes")
    //                    {
    //                        strHighRecomnd = @"<div class='btn-sec-new'>
    //                    <span class='label-reduction label-1'></span>
    //                    <span class='down-sec'></span>
    //                                </div>";
    //                    }
    //                    else
    //                    {
    //                        strHighRecomnd = "";
    //                    }
    //                    if (ProdObj.InStock == "Yes")
    //                    {
    //                        stock = @"<div class='item-img'>
    //                            <a href ='" + url + @"'><img src = '/" + ProdObj.HOverImage + @"' title='" + ProdObj.ImageTitle + @"' alt='" + ProdObj.AltTags + @"' />
    //                              <img src = '/" + ProdObj.SmallImage + @"' alt='" + ProdObj.AltTags + @"' title='" + ProdObj.ImageTitle + @"' class='main-top' /></a>
    //                            <a href ='" + url + @"'><div class='item-info-in'><p class='m - b10'>" + ProdObj.ProductShortDesc + @".</p></div></a>
    //                        </div>";
    //                        cartStatus = @"<div class='d-flex-btns'><a href='javascript:void(0);' class='cartitemnew cart-btn-new' id='" + ProdObj.Id + @"' data-type='Add' pid='" + ProdObj.Pid + @"'><i class='ti-shopping-cart'></i> Add to Cart</a><a href='javascript:void(0);' class='cartitemnew buy-btn-new' data-type='Buy' id='" + ProdObj.Id + @"' pid='" + ProdObj.Pid + @"'><i class='fa fa-bolt'></i> Buy now</a></div>";
    //                    }
    //                    else
    //                    {
    //                        stock = @"<div class='item-img'>
    //<a href='" + url + @"'>
    //                             <img src = '/" + ProdObj.HOverImage + @"' title='" + ProdObj.ImageTitle + @"' alt='" + ProdObj.AltTags + @"' />
    //                              <img src = '/" + ProdObj.SmallImage + @"' alt='" + ProdObj.AltTags + @"' title='" + ProdObj.ImageTitle + @"' class='main-top' /> 


    //</a></div>";
    //                        cartStatus = @"<div class='out-stock-btn'><a href='#myModal-22' role='button' data-toggle='modal' class='popup-1' id='" + ProdObj.Id + @"'>Out Of Stock-Notify Me</a></div>";

    //                    }
    //                    if (ProdObj.ActualPrice.ToString() != "")
    //                    {
    //                        actp = @"<del><i class='fa fa-inr' ></i> " + ProdObj.ActualPrice + @"</del>";
    //                    }
    //                    else
    //                    {
    //                        actp = "";
    //                    }
    //                    strProducts += @"<div class='col-lg-3 col-md-6 col-sm-6 col-6 new-products-sec'>
    //                                <div class='item-box item-box11 m-b10'>

    //                       " + stock + @"
    //" + strHighRecomnd + @"
    //                        <div class='item-info item-info11 text-center text-black p-a10'>
    //                            <h6 class='item-title font-weight-500'><a href ='" + url + @"'>" + ProdObj.ProductName + @"</a></h6>
    //                            " + GetRatings(ProdObj.ProductRatings) + @"
    //                            <h4 class='item-price'>" + actp + @" &nbsp;&nbsp;<span class='text-primary'><i class='fa fa-inr' ></i> " + ProdObj.DiscountPrice + @"</span></h4>
    //                        </div>
    //<div class='new-btn-sec'>
    //<div>
    //<div class='cart-btn-1 new-sec-1'>
    //" + cartStatus + @"</div>

    //</div>
    //</div> 

    //                    </div>
    //                </div><div class='bb'></div>";
    //                }
    //            }
    //            else
    //            {
    //                //Response.Redirect("https://www.healthcarebeauty.in");
    //                strProducts = @"<div class='col-lg-12 col-md-12 col-sm-12 col-12 new-products-sec text-center'>
    //    <label style='padding: 0px 0px;font-size: 16px;'>   No data found       </label>
    //                </div>";
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            CommonClass.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProducts", ex.Message);

    //        }
    //    }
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
    //protected void ddlD_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        GetAllProducts();
    //    }
    //    catch (Exception ex)
    //    {
    //        CommonClass.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "ddlD_SelectedIndexChanged", ex.Message);
    //    }
    //}

    [WebMethod(EnableSession = true)]
    public static string SubmitOutOfStockEnq(string name, string num, string url)
    {
        string x = "";
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ToString());
            OutOfStockEnq enq = new OutOfStockEnq();
            enq.Mobile = num;
            enq.UserName = name;
            enq.SUrl = url;
            int exec = OutOfStockEnq.InsertOutOfStockEnq(conGV, enq);
            if (exec > 0)
            {
                x = "Success";
            }
            else
            {
                x = "W";
            }

        }
        catch (Exception ex)
        {
            x = "W";
            CommonClass.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeletP", ex.Message);
        }
        return x;
    }

    //protected void CheckBox1_CheckedChanged(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        chbINStock.Checked = CheckBox1.Checked;
    //        GetAllProducts();
    //    }
    //    catch (Exception ex)
    //    {
    //        CommonClass.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "CheckBox1_CheckedChanged", ex.Message);
    //    }
    //}

    //protected void CheckBox2_CheckedChanged(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        chbHighRecomend.Checked = CheckBox2.Checked;
    //        GetAllProducts();
    //    }
    //    catch (Exception ex)
    //    {
    //        CommonClass.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "CheckBox2_CheckedChanged", ex.Message);
    //    }
    //}

    //protected void DropDownList2_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        ddlPriceRange.SelectedIndex = DropDownList2.Items.IndexOf(DropDownList2.Items.FindByValue(DropDownList2.SelectedValue));
    //        GetAllProducts();
    //    }
    //    catch (Exception ex)
    //    {
    //        CommonClass.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DropDownList2_SelectedIndexChanged", ex.Message);
    //    }
    //}

    //protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        ddlD.SelectedIndex = DropDownList1.Items.IndexOf(DropDownList1.Items.FindByValue(DropDownList1.SelectedValue));
    //        GetAllProducts();
    //    }
    //    catch (Exception ex)
    //    {
    //        CommonClass.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DropDownList1_SelectedIndexChanged", ex.Message);
    //    }
    //}


    [WebMethod(EnableSession = true)]
    public static ProductListItems GetAllProductsByPagination(string deliveryBy, string category, string inStock, string highlyRated, string priceRange, int PageNo)
    {
        string stritemList = "";
        ProductListItems res = new ProductListItems();
        List<item> allItems = new List<item>();
        string min = "", max = "";
        string cartStatus = "", stock = "", actp = "";
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ToString());

            //strDeliveryBy = ddlD.SelectedIndex == 0 ? "" : ddlD.SelectedItem.Text;
            //strInStock = chbINStock.Checked ? "Yes" : "";
            //strHighlyRated = chbHighRecomend.Checked ? "Yes" : "";
            //strPriceRange = ddlPriceRange.SelectedIndex == 0 ? "" : ddlPriceRange.SelectedItem.Text;
            string strHighRecomnd = "", strProducts = "";
            if (priceRange != "")
            {
                min = (priceRange.Split('-'))[0];

                max = (priceRange.Split('-'))[1];
            }
            else
            {
                min = "0"; max = "100000";
            }
            List<ProductPricesWithDiscount> lstBrands = ProductPricesWithDiscount.GetAllProductsWithBrandFiltersWithPagination(conGV, "Category", "", category, deliveryBy, inStock, highlyRated, min, max, PageNo, 200).OrderBy(s => Convert.ToDecimal(s.BrandOrder)).ToList();
            if (inStock == "")
            {
                lstBrands = lstBrands.OrderByDescending(s => s.InStock).ToList();
            }
            if (lstBrands.Count > 0)
            {
                int i = 1;
                foreach (var ProdObj in lstBrands)
                {


                    string rev = "";
                    string ratings = "";
                    switch ((int)Math.Round(ProdObj.ProductRatings))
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
                    ratings = @"<ul class='item-review'>" + rev + @"</ul>";



                    string url = "/shop/" + ProdObj.ProductUrl.ToString().ToLower();
                    if (ProdObj.HighlyRecomended == "Yes")
                    {
                        strHighRecomnd = @"<div class='btn-sec-new'>
                    <span class='label-reduction label-1'></span>
                    <span class='down-sec'></span>
                                </div>";
                    }
                    else
                    {
                        strHighRecomnd = "";
                    }
                    if (ProdObj.InStock == "Yes")
                    {
                        stock = @"<div class='item-img'>
                            <a href ='" + url + @"'  onclick="" ItemViewed(" + ProdObj.Id + @"); return true"" ><img src = '/" + ProdObj.HOverImage + @"' title='" + ProdObj.ImageTitle + @"' alt='" + ProdObj.AltTags + @"' />
                              <img src = '/" + ProdObj.SmallImage + @"' alt='" + ProdObj.AltTags + @"' title='" + ProdObj.ImageTitle + @"' class='main-top' /></a>
                            <a href ='" + url + @"' onclick="" ItemViewed(" + ProdObj.Id + @"); return true""><div class='item-info-in' onclick=""ItemViewed(" + ProdObj.Id + @");  return true""><p class='m - b10'>" + ProdObj.ProductShortDesc + @".</p></div></a>
                        </div>";
                        cartStatus = @"<div class='d-flex-btns'><a href='javascript:void(0);' class='cartitemnew cart-btn-new' data-type='Add' id='" + ProdObj.Id + @"' pid='" + ProdObj.Pid + @"'><i class='ti-shopping-cart'></i> Add to Cart</a> <a href='javascript:void(0);' class='cartitemnew buy-btn-new' data-type='Buy' id='" + ProdObj.Id + @"' pid='" + ProdObj.Pid + @"'><i class='fa fa-bolt'></i> Buy now</a></div>";
                    }
                    else
                    {
                        stock = @"<div class='item-img'>
<a href='" + url + @"' onclick="" ItemViewed(" + ProdObj.Id + @"); return true"">
                             <img src = '/" + ProdObj.HOverImage + @"' title='" + ProdObj.ImageTitle + @"' alt='" + ProdObj.AltTags + @"' />
                              <img src = '/" + ProdObj.SmallImage + @"' alt='" + ProdObj.AltTags + @"' title='" + ProdObj.ImageTitle + @"' class='main-top' /> 
                            
                        
</a></div>";
                        cartStatus = @"<div class='out-stock-btn'><a href='#myModal-22' role='button' data-toggle='modal' class='popup-1' id='" + ProdObj.Id + @"'>Out Of Stock-Notify Me</a></div>";

                    }
                    if (ProdObj.ActualPrice.ToString() != "")
                    {
                        actp = @"<del><i class='fa fa-inr' ></i> " + ProdObj.ActualPrice + @"</del>";
                    }
                    else
                    {
                        actp = "";
                    }
                    strProducts += @"<div class='col-lg-3 col-md-6 col-sm-6 col-6 new-products-sec'>
                                <div class='item-box item-box11 m-b10'>

                       " + stock + @"
" + strHighRecomnd + @"
                        <div class='item-info item-info11 text-center text-black p-a10'>
                            <h6 class='item-title font-weight-500'><a href ='" + url + @"' onclick="" ItemViewed(" + ProdObj.Id + @"); return true"">" + ProdObj.ProductName + @"</a></h6>
                            " + ratings + @"
                            <h4 class='item-price'>" + actp + @" &nbsp;&nbsp;<span class='text-primary'><i class='fa fa-inr' ></i> " + ProdObj.DiscountPrice + @"</span></h4>
                        </div>
<div class='new-btn-sec'>
<div>
<div class='cart-btn-1 new-sec-1'>
" + cartStatus + @"</div>

</div>
</div> 
                        
                    </div>
                </div><div class='bb'></div>";


                    stritemList += @"{
                    item_id: ""SKU_" + ProdObj.Id + @""",
                    item_name: """ + ProdObj.ProductName + @""",
                    affiliation: ""Google Merchandise Store"",
                    discount: " + (Convert.ToDecimal(ProdObj.ActualPrice) - Convert.ToDecimal(ProdObj.DiscountPrice)) + @",
                    index: 0,
                    price:" + Convert.ToDecimal(ProdObj.DiscountPrice) + @",
                    quantity: 1
                }" + ((lstBrands.Count == i) ? "" : ",");


                    item newItem = new item();
                    newItem.item_id = "SKU_" + ProdObj.Id;
                    newItem.item_name = ProdObj.ProductName;
                    newItem.affiliation = "Google Merchandise Store";
                    newItem.discount = (Convert.ToDecimal(ProdObj.ActualPrice) - Convert.ToDecimal(ProdObj.DiscountPrice)).ToString();
                    newItem.index = "0";
                    newItem.price = Convert.ToDecimal(ProdObj.DiscountPrice).ToString();
                    newItem.quantity = "1";


                    allItems.Add(newItem);
                    i++;
                }

                res.ItemList = allItems;
                res.Products = strProducts;
                res.TotalCount = lstBrands[0].TotalCount;
                res.Status = "Success";
            }
            else
            {
                //Response.Redirect("https://www.healthcarebeauty.in");
                strProducts = @"<div class='col-lg-12 col-md-12 col-sm-12 col-12 new-products-sec text-center'>
    <label style='padding: 0px 0px;font-size: 16px;'>   No data found       </label>
                </div>";
            }

        }
        catch (Exception ex)
        {
            res.Status = "Error";

            CommonClass.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProductsByPagination", ex.Message);

        }

        return res;
    }


}