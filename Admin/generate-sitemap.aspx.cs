using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;

public partial class Admin_generate_sitemap : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strCategory = "", strUKey = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        btnSave.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnSave, null) + ";");
        btnDynamic.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnDynamic, null) + ";");
        if (!IsPostBack)
        {
            GetAllSitemapLink();
        }
    }

    protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            string sitemapPath = "sitemap.xml";

            DataSet ds = new DataSet();
            ds.ReadXml(Server.MapPath("~/") + sitemapPath);

            if (ds != null && ds.Tables.Count > 0)
            {
                int pageIndex = GridView1.PageIndex;
                int pageSize = GridView1.PageSize;
                int absoluteIndex = pageIndex * pageSize + e.RowIndex;

                if (absoluteIndex >= 0 && absoluteIndex < ds.Tables[0].Rows.Count)
                {
                    ds.Tables[0].Rows[absoluteIndex].Delete();
                    ds.AcceptChanges(); // Very important to reflect the change
                    ds.WriteXml(Server.MapPath("~/") + sitemapPath);

                    lblStatus.Text = "Link removed successfully.";
                    lblStatus.Attributes["class"] = "alert alert-success";
                }
                else
                {
                    lblStatus.Text = "Invalid row index.";
                    lblStatus.Attributes["class"] = "alert alert-warning";
                }

                GetAllSitemapLink();
            }
        }
        catch (Exception ex)
        {
            lblStatus.Text = "There is some problem now. Please try after some time";
            lblStatus.Attributes.Add("class", "alert alert-danger");
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GridView1_RowDeleting", ex.Message);
        }
    }



    protected void btnSave_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            string pageName = Path.GetFileName(Request.Path);
            if (Page.IsValid)
            {
                if (GetMasterStaticFiles.IsUrlInSitemap(txtLink.Text.Trim()))
                {
                    lblStatus.Text = "Link already exists in one of the sitemap.";
                    lblStatus.Attributes.Add("class", "alert alert-danger");
                    return;
                }
                string sitemapPath = "sitemap.xml";

                AppendToSitemap(txtLink.Text.Trim(), txtPrority.Text.Trim(), sitemapPath);
                lblStatus.Text = "Created successfully.";
                lblStatus.Attributes.Add("class", "alert alert-success");
                GetAllSitemapLink();

            }
        }
        catch (Exception ex)
        {
            lblStatus.Text = "There is some problem now. Please try after some time";
            lblStatus.Attributes.Add("class", "alert alert-danger");
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnSave_Click", ex.Message);
        }
    }


    protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            GridView1.PageIndex = e.NewPageIndex;
            GetAllSitemapLink();
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GridView1_PageIndexChanging", ex.Message);
        }
    }

    protected void btnDynamic_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            List<string> allUrl = new List<string>();
            var BlogList = Blogs.GetAllBlogUrl(conGV).ToList();
            if (BlogList.Any())
            {
                for (int i = 0; i < BlogList.Count; i++)
                {
                    allUrl.Add(ConfigurationManager.AppSettings["domain"] + "blogs/" + Convert.ToString(BlogList[i].BlogUrl));

                }
            }
            var categoryList = Category.GetAllCategory(conGV).Where(x => x.DisplayHome == "Yes").ToList();
            if (categoryList.Any())
            {
                for (int i = 0; i < categoryList.Count; i++)
                {
                    if (categoryList[i].CategoryUrl != "by-brands")
                    {
                        allUrl.Add(ConfigurationManager.AppSettings["domain"] + "/" + Convert.ToString(categoryList[i].CategoryUrl));

                        var subcategory = SubCategory.GetSubCategoryUrlsByCategory(conGV, categoryList[i].CategoryName);
                        for (int j = 0; j < subcategory.Count; j++)
                        {
                            allUrl.Add(ConfigurationManager.AppSettings["domain"] + "/" + Convert.ToString(categoryList[i].CategoryUrl) + "/" + Convert.ToString(subcategory[j].SubCategoryUrl));

                        }
                    }
                }
            }

            var brands = Brand.GetAllBrandUrls(conGV);
            if (brands.Any())
            {
                for (int i = 0; i < brands.Count; i++)
                {
                    allUrl.Add(ConfigurationManager.AppSettings["domain"] + "/brands/" + Convert.ToString(brands[i].BrandUrl));

                }

            }

            var products = ProductDetails.GetAllProductUrls(conGV);
            if (products.Any())
            {
                for (int i = 0; i < products.Count; i++)
                {
                    allUrl.Add(ConfigurationManager.AppSettings["domain"] + "/shop/" + Convert.ToString(products[i].ProductUrl));
                }
            }

            GenerateSitemap(allUrl, "sitemap.xml");

            lblStatus.Text = "Created Successfully";
            lblStatus.Attributes.Add("class", "alert alert-success");
        }
        catch (Exception ex)
        {
            lblStatus.Text = "There is some problem now. Please try after some time";
            lblStatus.Attributes.Add("class", "alert alert-danger");
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnSave_Click", ex.Message);
        }
    }
    public void GetAllSitemapLink()
    {
        try
        {

            string sitemapPath = "sitemap.xml";


            lblLabel.Text = "https://www.healthcarebeauty.in/" + sitemapPath;

            DataSet ds = new DataSet();
            ds.ReadXml(Server.MapPath("~/") + sitemapPath);
            if (ds != null && ds.HasChanges())
            {
                GridView1.DataSource = ds;
                GridView1.DataBind();
            }
            else
            {
                GridView1.DataBind();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllSitemapLink", ex.Message);
        }
    }

    protected void btnUpdateLastmod_Click(object sender, EventArgs e)
    {
        string sitemapPath = "sitemap.xml";
        UpdateAllSitemapLastmod(sitemapPath);
    }
    public void GenerateSitemap(List<string> urls, string sitemapPath)
    {
        XNamespace ns = "http://www.sitemaps.org/schemas/sitemap/0.9";
        XDocument sitemap = new XDocument(
            new XDeclaration("1.0", "utf-8", "yes"),
            new XElement(ns + "urlset")
        );

        List<string> urlsList = new List<string>() {
            "https://www.healthcarebeauty.in",
            "https://www.healthcarebeauty.in/about-us.aspx",
            "https://www.healthcarebeauty.in/blogs.aspx",
            "https://www.healthcarebeauty.in/contact-us.aspx",
            "https://www.healthcarebeauty.in/faq.aspx",
            "https://www.healthcarebeauty.in/terms-and-conditions.aspx",
            "https://www.healthcarebeauty.in/privacy-policy.aspx",
            "https://www.healthcarebeauty.in/return-and-refund-policy.aspx",
            "https://www.healthcarebeauty.in/shipping-policy.aspx",
            "https://www.healthcarebeauty.in/404",
            "https://www.healthcarebeauty.in/login.aspx",
            "https://www.healthcarebeauty.in/register.aspx",
            "https://www.healthcarebeauty.in/cart.aspx",
            "https://www.healthcarebeauty.in/thankyou.aspx"

        };
        foreach (string url in urlsList)
        {
            if (url == "https://www.aura-india.com")
            {
                sitemap.Root.Add(
                new XElement(ns + "url",
                new XElement(ns + "loc", url.ToLower()),
                new XElement(ns + "lastmod", DateTime.Now.ToString("yyyy-MM-ddTHH:mm:sszzz")),
                new XElement(ns + "priority", "1.0")
            ));
            }
            else
            {
                sitemap.Root.Add(
                new XElement(ns + "url",
                new XElement(ns + "loc", url.ToLower()),
                new XElement(ns + "lastmod", DateTime.Now.ToString("yyyy-MM-ddTHH:mm:sszzz")),
                new XElement(ns + "priority", "0.8")
        ));
            }

        }

        foreach (string url in urls)
        {
            sitemap.Root.Add(
                new XElement(ns + "url",
                    new XElement(ns + "loc", url.ToLower()),
                    new XElement(ns + "lastmod", DateTime.Now.ToString("yyyy-MM-ddTHH:mm:sszzz")),
                    new XElement(ns + "priority", url.EndsWith("/") ? "1.0" : "0.8")
                )
            );
        }
        string filePath = HttpContext.Current.Server.MapPath("~") + sitemapPath;
        sitemap.Save(filePath);
        GetAllSitemapLink();
    }
    static void AppendToSitemap(string url, string priority, string sitemapPath)
    {
        XNamespace ns = "http://www.sitemaps.org/schemas/sitemap/0.9";

        string filePath = HttpContext.Current.Server.MapPath("~/") + sitemapPath;

        XDocument sitemap;
        if (System.IO.File.Exists(filePath))
        {
            sitemap = XDocument.Load(filePath);
        }
        else
        {
            sitemap = new XDocument(
                new XDeclaration("1.0", "utf-8", "yes"),
                new XElement(ns + "urlset")
            );
        }

        XElement newUrlElement = new XElement(ns + "url",
            new XElement(ns + "loc", url.ToLower()),
            new XElement(ns + "lastmod", DateTime.Now.ToString("yyyy-MM-ddTHH:mm:sszzz")),
            new XElement(ns + "priority", priority)
        );

        sitemap.Root.Add(newUrlElement);

        sitemap.Save(filePath);
    }

    public void UpdateAllSitemapLastmod(string SiteMapPath)
    {
        try
        {
            string newLastmod = TimeStamps.UTCTime().ToString("yyyy-MM-ddTHH:mm:sszzz");
            DataSet ds = new DataSet();
            ds.ReadXml(Server.MapPath("~/") + SiteMapPath);

            if (ds.Tables.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    row["lastmod"] = newLastmod; // Assuming the column name is "lastmod"
                }

                ds.WriteXml(Server.MapPath("~/") + SiteMapPath);
                GetAllSitemapLink();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateAllSitemapLastmod", ex.Message);
        }
    }
}