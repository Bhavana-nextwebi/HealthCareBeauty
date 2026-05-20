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

public partial class blogs_category : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ToString());
    public string strBlogs = "", strCategories = "", strBlogCaregoryName = "", strCatgName = "", strCatgBlogs = "", strCatDesc="";
    protected void Page_Load(object sender, EventArgs e)
    {
        strBlogCaregoryName = Convert.ToString(RouteData.Values["BCName"]);
        if (string.IsNullOrEmpty(strBlogCaregoryName))
        {
            Response.Redirect("/404");
        }
        GetBlogCategoryName();
    }
    public void GetAllBlog(string strCatg)
    {
        try
        {
            var allBlog1 = Blogs.GetAllBlogByCat(conGV, strCatg);
            if (allBlog1.Count > 0)
            {
                foreach (Blogs dr in allBlog1)
                {
                    string sUrl = "/blogs/" + dr.BlogUrl; 
                    strBlogs += @" <div class='col-sm-12 col-md-3'>
                <div class='blog-div newbloglist'>
                    <a href='" + sUrl + @"'><img src='/" + dr.SmallImg + @"' class='img-responsive' alt='" + dr.BlogName + @"' /></a><div class='blog-inner'>
<p>By <a href='" + sUrl + @"' class='links'>" + dr.BlogAuthor + @"</a> </p>  <p>" + dr.PostedOn.ToString("dd MMM yyyy") + @"</p>
<a href='" + sUrl + @"'><h6>" + dr.BlogName + @"</h6></a>
</div>
                </div>
            </div>";
                }
            }
        }
        catch (Exception ex)
        {

        }
    }

    public void GetBlogCategoryName()
    {
        try
        { 
            BlogCategory catG = BlogCategory.GetAllBlogCategoryByCatURL(conGV, strBlogCaregoryName.ToLower()).FirstOrDefault();
            if (catG != null)
            {
                Page.Title = catG.PageTitle;
                //Page.MetaDescription = catG.MetaDesc;
                //Page.MetaKeywords = catG.MetaKeys;
                strCatgName = catG.BlogCategoryName;
                strCatDesc = catG.ShortDesc;


                HtmlMeta metKey = new HtmlMeta();
                metKey.Attributes.Add("property", "keywords");
                metKey.Content = catG.MetaKeys;
                MetaPlaceHolder.Controls.Add(metKey);

                HtmlMeta metaDesc = new HtmlMeta();
                metaDesc.Attributes.Add("property", "description");
                metaDesc.Content = catG.MetaDesc;
                MetaPlaceHolder.Controls.Add(metaDesc);


                HtmlMeta metaUrl = new HtmlMeta();
                metaUrl.Attributes.Add("property", "og:url");
                metaUrl.Content = "https://healthcarebeauty.in/blog-category/" + catG.CategoryUrl;
                MetaPlaceHolder.Controls.Add(metaUrl);

                HtmlMeta metaType = new HtmlMeta();
                metaType.Attributes.Add("property", "og:type");
                metaType.Content = "website";
                MetaPlaceHolder.Controls.Add(metaType);

                HtmlMeta metaTitle = new HtmlMeta();
                metaTitle.Attributes.Add("property", "og:title");
                metaTitle.Content = Convert.ToString(catG.PageTitle);
                MetaPlaceHolder.Controls.Add(metaTitle);

                HtmlMeta ogDesc = new HtmlMeta();
                ogDesc.Attributes.Add("property", "og:description");
                ogDesc.Content = Convert.ToString(catG.MetaDesc);
                MetaPlaceHolder.Controls.Add(ogDesc);

                HtmlMeta metaImage = new HtmlMeta();
                metaImage.Attributes.Add("property", "og:image");
                metaImage.Content = "https://www.healthcarebeauty.in/images/blogimgs/healthcarebeauty-logo.png";
                MetaPlaceHolder.Controls.Add(metaImage);

                var link = new HtmlLink();
                link.Href = "https://healthcarebeauty.in/blog-category/" + catG.CategoryUrl;
                link.Attributes.Add("rel", "canonical");
                MetaPlaceHolder.Controls.Add(link);

                //GetAllBlog(strCatgName);
            }
            else
            {
                Response.Redirect("/404");
            }
        }
        catch (Exception ex)
        {

        }
    }
    public void GetAllCategories()
    {
        strCategories = "";
        try
        {
         

            List<BlogCategory> catGs = BlogCategory.GetAllBlogCategory(conGV);

            if (catGs.Count > 0)
            {
                foreach (BlogCategory dr in catGs)
                {

                    string sUrl = "/blog-category/" + dr.CategoryUrl.ToLower().ToLower();

                    strCategories += @"<li><a href='" + sUrl + @"'>" + dr.BlogCategoryName + @"</a></li>";
                }
            }
        }
        catch (Exception ex)
        {

        }
    }


    [WebMethod(EnableSession = true)]


    public static ProductListItems GetAllBlogsByPagination(int PageNo,string cat)
    {
        ProductListItems res = new ProductListItems();

        try
        {
            string strBlogs = "";
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ToString());
            BlogCategory catG = BlogCategory.GetAllBlogCategoryByCatURL(conGV, cat.ToLower()).FirstOrDefault();


            List<Blogs> lstBogs = Blogs.GetAllBlogByCatWithPagination(conGV, PageNo,catG.BlogCategoryName);
            if (lstBogs.Count > 0)
            {
                foreach (Blogs dr in lstBogs)
                {
                    string sUrl = "/blogs/" + dr.BlogUrl.ToLower();
                    strBlogs += @" <div class='col-sm-12 col-md-3'>
                <div class='blog-div newbloglist'>
                    <a href='" + sUrl + @"'><img src='/" + dr.SmallImg + @"' alt='image' class='img-responsive' /></a>
<div class='blog-inner'>
<p> By <a href='" + sUrl + @"' class='links'>" + dr.BlogAuthor + @"</a> </p>  <p>" + Convert.ToDateTime(dr.PostedOn).ToString("dd MMM yyyy") + @"</p>
                    <a href='" + sUrl + @"'><h6>" + dr.BlogName + @"</h6></a>
</div>
                </div>
            </div>";
                }

                res.Products = strBlogs;
                res.Status = "Success";
                res.TotalCount = lstBogs[0].TotalCount;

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