using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class tag_order : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            GetAllCategory();
        }
    }

    public void GetAllCategory()
    {
        try
        {
            ddlCategory.Items.Clear();
            List<Tag> cats = Tag.GetAllTags(conGV).OrderBy(s=>s.TagName).ToList();
            if (cats.Count > 0)
            {
                ddlCategory.DataSource = cats;
                ddlCategory.DataTextField = "TagName";
                ddlCategory.DataValueField = "TagName";
                ddlCategory.DataBind();
            }
            ddlCategory.Items.Insert(0, new ListItem("Select Tag", "0"));

        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllCategory", ex.Message);
        }
    }


    [WebMethod(EnableSession = true)]
    public static int TagOrderUpdate(string course)
    {
        int status = 1;
        string[] str = course.Split(',');
        SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
        try
        {
            if (CreateUser.CheckAccess(conGV, "tag-order.aspx", "Edit", HttpContext.Current.Request.Cookies["hcb_ec_id"].Value))
            {
                for (int i = 0; i < str.Length; i++)
                {
                    ProductDetails catG = new ProductDetails();
                    catG.Id = str[i] == "" ? 0 : Convert.ToInt32(str[i]);
                    catG.TagOrder =Convert.ToString(i);
                    ProductDetails.UpdateTagOrder(conGV, catG);
                }
                status = 0;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "CourseOrderUpdate", ex.Message);
            status = 1;
        }

        return status;
    }


    [WebMethod(EnableSession = true)]
    public static List<TagOrder> TagOrder(string category)
    {
        List<TagOrder> fpl = new List<TagOrder>();
        string isfeatured = string.Empty;
        SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
        try
        {
            List<ProductDetails> products = ProductDetails.GetAllProducts(conGV).Where(x=>x.ProductTags.Contains(category)).ToList();
            foreach (var cat in products)
            {
                fpl.Add(new TagOrder { Category = Convert.ToString(cat.Category), ProductName = Convert.ToString(cat.ProductName), Id = cat.Id, Image = Convert.ToString(cat.SmallImage), DiscountPrice = Convert.ToString(cat.DiscountPrice), InStock = Convert.ToString(cat.InStock) });
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "CategoryOrder", ex.Message);
        }
        return fpl;
    }

    protected void ddlCategory_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {

        }
        catch(Exception ex)
        {

        }
    }
}