using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Mail;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class blog_detail : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ToString());
    public string strBlogs = "", strid = "", strBlogName = "", strRBlogs = "", strTitle = "", strDateTime = "", strBigImage = "", strFullDesc = "", strPostedBy = "";
    public string strAuthorName = "", strAuthorDesc = "", strAuthorImage = "", strSources = "", strArticles = "";
    public string strArticleDescription = "", strCatgBlogs = "", strRelatedStories = "";
    List<Blogs> allBlog = null;
    protected void Page_Load(object sender, EventArgs e)
    {
        //btnSubmit.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnSubmit, null) + ";");
        strid = Convert.ToString(RouteData.Values["BName"]);
        GetRecBlogs(strid);
        GetBlogs(strid);

    }
    public void GetRecBlogs(string strid)
    {
        try
        {
            List<Blogs> blgs = Blogs.GetTop5RecBlog(conGV, strid);
            //List<Blogs> blgs = allBlog.Where(x => x.BlogUrl != strid).Take(5).ToList();
            if (blgs.Count > 0)
            {
                foreach (Blogs dr in blgs)
                {
                    string url = "/blogs/" + dr.BlogUrl.ToLower();
                    strRBlogs += @"<div class='widget-post clearfix'>
                                          <div class='dlab-post-media'><img src='/" + dr.SmallImg + @"' width='200' height='auto' alt='" + dr.BlogName + @"'> </div>
                                        <div class='dlab-post-info'>
                                            <div class='dlab-post-header'>
                                                <h6 class='post-title'><a href='" + url + @"'>" + dr.BlogName + @"</a></h6>
                                            </div>
											<div class='dlab-post-meta'>
												<ul class='d-flex align-items-center'>
													<li class='post-date'>" + dr.PostedOn.ToString("MMM") + @" " + dr.PostedOn.ToString("dd") + @", " + dr.PostedOn.ToString("yyyy") + @"</li>												
												</ul>
											</div>
                                        </div>
                                    </div>";
                }
            }
            else
            {

            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "GetRecBlogs", ex.Message);
        }
    }
    public void GetBlogs(string strid)
    {
        try
        {
            Blogs blog = Blogs.GetBlogByUrl(conGV, strid).FirstOrDefault();

            if (blog != null)
            {
                GetAuthorDetails(blog.BlogAuthor);
                GetArticleDetails(blog.Id.ToString());
                GetAllBlogsByCategory(blog.BlogCategory);
                GetAllBlogsByCategoryRelatedStories(blog.BlogCategory);
                strBlogName = blog.BlogName;
                strTitle = blog.BlogName;

                strBigImage = blog.BigImg;
                strFullDesc = blog.FullDesc.Replace("<h1", "<h2").Replace("</h1>", "</h2>");
                strPostedBy = blog.BlogAuthor;
                if (blog.Sources == "" || blog.Sources == null)
                {
                    accordionblog2.Visible = false;
                }
                else
                {
                    strSources = blog.Sources;
                }
                Page.Title = blog.PageTitle;
                Page.MetaDescription = blog.MetaDesc;
                Page.MetaKeywords = blog.MetaKeys;
                string baseUrl = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority);

                HtmlMeta metKey = new HtmlMeta();
                metKey.Attributes.Add("property", "keywords");
                metKey.Content = blog.MetaKeys;
                MetaPlaceHolder.Controls.Add(metKey);

                HtmlMeta metaDesc = new HtmlMeta();
                metaDesc.Attributes.Add("property", "description");
                metaDesc.Content = blog.MetaDesc;
                MetaPlaceHolder.Controls.Add(metaDesc);


                HtmlMeta metaUrl = new HtmlMeta();
                metaUrl.Attributes.Add("property", "og:url");
                metaUrl.Content = baseUrl + "/blogs/" + blog.BlogUrl.ToLower();
                MetaPlaceHolder.Controls.Add(metaUrl);

                HtmlMeta metaType = new HtmlMeta();
                metaType.Attributes.Add("property", "og:type");
                metaType.Content = "website";
                MetaPlaceHolder.Controls.Add(metaType);

                HtmlMeta metaTitle = new HtmlMeta();
                metaTitle.Attributes.Add("property", "og:title");
                metaTitle.Content = Convert.ToString(blog.PageTitle);
                MetaPlaceHolder.Controls.Add(metaTitle);

                HtmlMeta ogDesc = new HtmlMeta();
                ogDesc.Attributes.Add("property", "og:description");
                ogDesc.Content = Convert.ToString(blog.MetaDesc);
                MetaPlaceHolder.Controls.Add(ogDesc);

                HtmlMeta metaImage = new HtmlMeta();
                metaImage.Attributes.Add("property", "og:image");
                metaImage.Content = baseUrl + "/" + Convert.ToString(blog.SmallImg);
                MetaPlaceHolder.Controls.Add(metaImage);

                //var link = new HtmlLink();
                //link.Href = "https://healthcarebeauty.in/blogs/" + blog.BlogUrl.ToLower();
                //link.Attributes.Add("rel", "canonical");
                //MetaPlaceHolder.Controls.Add(link);





                try
                {
                    strDateTime = blog.PostedOn.ToString("dd/MMM/yyyy");
                }
                catch (Exception ex1)
                {

                }
            }
            else
            {
                Response.Redirect("/404");
            }

        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "GetBlogs", ex.Message);
        }
    }
    public void GetArticleDetails(string id)
    {
        try
        {
            strArticles = "";
            List<BlogArticle> articles = BlogArticle.GetBlogArticles(conGV, id).Where(s => s.Status == "Active").ToList();
            if (articles.Count > 0)
            {
                var loop = "";
                foreach (BlogArticle dr in articles)
                {
                    loop += dr.ArticleTitle != "" ? @"<li><a href='#" + CommonClass.seourl(dr.ArticleTitle) + @"'>" + dr.ArticleTitle + @"</a></li>" : "";
                    strArticleDescription += @"<h3 id='" + CommonClass.seourl(dr.ArticleTitle) + @"'><strong>" + dr.ArticleTitle + @"</strong></h3><p>" + dr.ArticleDescription + @"</p> ";
                }
                if (loop == "")
                {
                    strArticles = "";
                }
                else
                {
                    strArticles = @"<div class='accordion no-gap details-accoedion' id='accordion1'>
                                    <div class='panel'>
                                        <div class='acod-head'>
                                            <h6 class='acod-title'>
                                                <a href='#' data-toggle='collapse' data-target='#faq21' class='collapsed' aria-expanded='false'>
                                                    <span class='article-head'>In This Article</span>
                                                </a></h6>
                                        </div>

                                        <div id='faq21' class='acod-body collapse' data-parent='#accordion1' style=''>
                                            <div class='acod-content'>
                                                <ul>
                                                    " + loop + @"
                                                </ul>
                                            </div>
                                        </div>
                                    </div>
                                </div>";

                }
            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "GetBlogs", ex.Message);
        }
    }
    public void GetAllBlogsByCategory(string strCatg)
    {
        try
        {
            //string query = "Select top 6 * from Blogs where Category=@Category order by id desc";
            //SqlCommand cmd = new SqlCommand(query, conGV);
            //cmd.Parameters.AddWithValue("@Category", SqlDbType.NVarChar).Value = strCatg;
            //SqlDataAdapter sda = new SqlDataAdapter(cmd);
            //DataTable dt = new DataTable();
            //sda.Fill(dt);
            var allBlog1 = Blogs.GetTop5RecBlogByCat(conGV, strCatg);
            if (allBlog1.Count > 0)
            {
                foreach (Blogs dr in allBlog1)
                {
                    string sUrl = "/blogs/" + dr.BlogUrl.ToLower();
                    strCatgBlogs += @"<div class='col-md-4'>
                                            <div class='related-blogs'>
                                                <a href='" + sUrl + @"' title='" + dr.BlogName + @"'>
                                                    <picture>
                                                        <img width='800' height='400' src='/" + dr.SmallImg + @"' class='img-responsive' alt='" + dr.BlogName + @"'>
                                                    </picture>

                                                </a>
                                                <figcaption>
                                                    <h5><a href='" + sUrl + @"'>" + dr.BlogName + @"</a></h5>
                                                </figcaption>

                                            </div>
                                        </div>";
                }
            }
            else
            {
                idBlogCatg.Visible = false;
            }
        }
        catch (Exception ex)
        {

        }
    }
    public void GetAllBlogsByCategoryRelatedStories(string strCatg)
    {
        strRelatedStories = "";
        try
        {
            //string query = "Select top 5 * from Blogs where Category=@Category order by id";
            //SqlCommand cmd = new SqlCommand(query, conGV);
            //cmd.Parameters.AddWithValue("@Category", SqlDbType.NVarChar).Value = strCatg;
            //SqlDataAdapter sda = new SqlDataAdapter(cmd);
            //DataTable dt = new DataTable();
            //sda.Fill(dt);
            var allBlog1 = Blogs.GetTop5RecBlogByCat(conGV, strCatg);



            if (allBlog1.Count > 0)
            {
                foreach (Blogs dr in allBlog1)
                {
                    string sUrl = "/blogs/" + dr.BlogUrl.ToLower();

                    strRelatedStories += @"<div class='related-blogs'>
                                    <a href='" + sUrl + @"' title='" + dr.BlogName + @"'>
                                        <picture>
                                            <img width='800' height='400' src='/" + dr.SmallImg + @"' class='img-responsive' alt='" + dr.BlogName + @"'>
                                        </picture>
                                    </a>
                                    <figcaption>
                                        <h5><a href='" + sUrl + @"'>" + dr.BlogName + @"</a></h5>
                                    </figcaption>

                                </div>";
                }
            }
            else
            {
                idRelatedStories.Visible = false;
            }
        }
        catch (Exception ex)
        {

        }
    }
    public void GetAuthorDetails(string author)
    {
        try
        {
            BlogAuthors blogAuthors = BlogAuthors.GetAllBlogAuthors(conGV).Where(x => x.AuthorName == author).FirstOrDefault();
            if (blogAuthors != null)
            {
                strAuthorName = blogAuthors.AuthorName;
                strAuthorDesc = blogAuthors.AuthorDesc;
                if (blogAuthors.AuthorImage != "")
                {
                    strAuthorImage = "<img src='/" + blogAuthors.AuthorImage + "' alt='" + blogAuthors.AuthorName + "' class='" + blogAuthors.AuthorName + "'>";
                }
            }
            else
            {
                idAuthor.Visible = false;
            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "GetBlogs", ex.Message);
        }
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
    public string seourl(string url)
    {
        string[] strArr = url.Split(' ');
        string resulturl = string.Empty;
        for (int i = 0; i < strArr.Length; i++)
        {
            if (resulturl == "")
            {
                resulturl = strArr[i];
            }
            else
            {
                resulturl = resulturl + "-" + strArr[i];
            }
        }
        return resulturl;
    }
    //protected void btnSubmit_Click(object sender, EventArgs e)
    //{
    //    if (Page.IsValid)
    //    {
    //        lblStatus.Visible = true;
    //        try
    //        {
    //            Contact contact = new Contact();
    //            contact.AddedIp = CommonModel.IPAddress();
    //            contact.AddedOn = TimeStamps.UTCTime();
    //            contact.EnquiredOn = TimeStamps.UTCTime();
    //            contact.City = ddlCity.Text.Trim();
    //            contact.Product = ddlProduct.Text.Trim();
    //            contact.UserName = txtName.Text;
    //            contact.EmailId = "";
    //            contact.PhoneNo = number.Text.Trim();
    //            contact.Comments = strBlogName.Trim();
    //            contact.SourcePage = Request.Url.ToString();
    //            contact.Subjects = "";
    //            contact.AddedBy = "";
    //            contact.ESource = "Blog Enquiry";
    //            contact.Status = "Pending";
    //            int exec = Contact.InsertContact(conGV, contact);
    //            if (exec > 0)
    //            {
    //                CommonClass.SendBlogContact(txtName.Text, number.Text, ddlProduct.Text, ddlCity.Text, Request.Url.AbsoluteUri);
    //                txtName.Text = number.Text = ddlProduct.Text = ddlCity.Text = "";

    //                lblStatus.Text = "Thank you ! Your message posted successfully.";
    //                lblStatus.Attributes.Add("class", "alert alert-success");
    //                txtName.Text = number.Text = ddlProduct.Text = ddlCity.Text = "";
    //            }
    //            else
    //            {
    //                lblStatus.Attributes.Add("class", "alert alert-danger");
    //                lblStatus.Text = "There is some problem now. Please try after some time";
    //            }

    //        }
    //        catch (Exception ex)
    //        {
    //            lblStatus.Attributes.Add("class", "alert alert-danger");
    //            lblStatus.Text = "There is some problem now. Please try after some time";
    //        }
    //    }
    //}

    //protected void lnkYes_Click(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        CommonClass.SendBlogArticle("Yes", Request.Url.AbsoluteUri);
    //        ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", "alert('Thank You, For your feedback...!');", true);
    //    }
    //    catch (Exception ex)
    //    {
    //    }
    //}

    //protected void lnkNo_Click(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        CommonClass.SendBlogArticle("No", Request.Url.AbsoluteUri);
    //        ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", "alert('Thank You, For your feedback...!');", true);
    //    }
    //    catch (Exception ex)
    //    {
    //    }
    //}
}