using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class subcategory_order : System.Web.UI.Page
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
            List<Category> cats = Category.GetAllCategory(conGV).OrderBy(s => s.CategoryName).ToList();
            if (cats.Count > 0)
            {
                ddlCategory.DataSource = cats;
                ddlCategory.DataTextField = "CategoryName";
                ddlCategory.DataValueField = "CategoryName";
                ddlCategory.DataBind();
            }
            ddlCategory.Items.Insert(0, new ListItem("Select Category", "0"));

        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllCategory", ex.Message);
        }
    }


    [WebMethod(EnableSession = true)]
    public static int SubCategoryOrderUpdate(string course)
    {
        int status = 1;
        string[] str = course.Split(',');
        SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
        try
        {
            if (CreateUser.CheckAccess(conGV, "subcategory-order.aspx", "Edit", HttpContext.Current.Request.Cookies["hcb_ec_id"].Value))
            {
                for (int i = 0; i < str.Length; i++)
                {
                    ProductDetails catG = new ProductDetails();
                    catG.Id = str[i] == "" ? 0 : Convert.ToInt32(str[i]);
                    catG.SubCategoryOrder = Convert.ToString(i);
                    ProductDetails.UpdateSubCategoryOrder(conGV, catG);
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
    public static List<CategoryOrder> SubCategoryOrder(string category, string subcategory)
    {
        List<CategoryOrder> fpl = new List<CategoryOrder>();
        string isfeatured = string.Empty;
        SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
        try
        {
            List<ProductDetails> products = ProductDetails.GetAllProductsubcatorder(conGV).Where(x => x.Category == category && x.SubCategory == subcategory).ToList();
            foreach (var cat in products)
            {
                fpl.Add(new CategoryOrder { Category = Convert.ToString(cat.Category), ProductName = Convert.ToString(cat.ProductName), Id = cat.Id, Image = Convert.ToString(cat.SmallImage), DiscountPrice = Convert.ToString(cat.DiscountPrice), InStock = Convert.ToString(cat.InStock) });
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
            GetAllSubCategories();
        }
        catch (Exception ex)
        {

        }
    }
    public void GetAllSubCategories()
    {
        try
        {
            List<SubCategory> batches = SubCategory.GetAllSubCategory(conGV).Where(x => x.CategoryName == ddlCategory.SelectedItem.Text).OrderBy(s => s.SubCategoryName).ToList();
            ddlSubCatg.Items.Clear();
            if (batches.Count > 0)
            {
                ddlSubCatg.DataSource = batches;
                ddlSubCatg.DataValueField = "SubCategoryName";
                ddlSubCatg.DataTextField = "SubCategoryName";
                ddlSubCatg.DataBind();
            }
            ddlSubCatg.Items.Insert(0, new ListItem("Select SubCategory", ""));
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllSubCategories", ex.Message);
        }
    }

    protected void ddlSubCatg_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
}