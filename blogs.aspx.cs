using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.ModelBinding;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class blogs : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ToString());
    public string strBlogs = "",strCategories="";
    protected void Page_Load(object sender, EventArgs e)
    {
        //GetAllBlog();
        GetAllCategories();
    }
    public void GetAllBlog()
    {
        try
        {
            List<Blogs> lstBogs = Blogs.GetAllBlog(conGV).OrderByDescending(s => s.Id).ToList();
            if (lstBogs.Count > 0)
            {
                foreach (Blogs dr in lstBogs)
                {
                    string sUrl = "/blogs/" + dr.BlogUrl.ToLower();
                    strBlogs += @" <div class='col-sm-12 col-md-3'>
                <div class='blog-div newbloglist'>
                    <a href='" + sUrl + @"'><img src='/" + dr.SmallImg + @"' alt='image' class='img-responsive' /></a>
<div class='blog-inner'>
<p> By <a href='"+ sUrl + @"' class='links'>"+ dr.BlogAuthor + @"</a> </p>  <p>"+Convert.ToDateTime(dr.PostedOn).ToString("dd MMM yyyy")+@"</p>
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
    public void GetAllCategories()
    {
        strCategories = "";
        try
        {
            List<BlogCategory> blogCategories = BlogCategory.GetAllBlogCategory(conGV).OrderByDescending(s => s.Id).ToList();
            
            if (blogCategories.Count > 0)
            {
                foreach (BlogCategory dr in blogCategories)
                { 
                    string sUrl = "/blog-category/" + dr.CategoryUrl.ToLower();
                    strCategories += @"<li><a href='"+ sUrl + @"'>"+dr.BlogCategoryName +@"</a></li>";
                }
            }
        }
        catch (Exception ex)
        {

        }
    }


    [WebMethod(EnableSession=true)]


    public static ProductListItems GetAllBlogsByPagination(int PageNo)
    {
        ProductListItems res = new ProductListItems();

        try
        {
            string strBlogs = "";
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ToString());


            List<Blogs> lstBogs = Blogs.GetAllBlogWithPagination(conGV,PageNo);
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