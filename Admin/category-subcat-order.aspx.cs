using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class category_subcat_order : System.Web.UI.Page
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
            List<Category> cats = Category.GetAllCategory(conGV).OrderBy(s=>s.CategoryName).ToList();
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
            if (CreateUser.CheckAccess(conGV, "category-subcat-order.aspx", "Edit", HttpContext.Current.Request.Cookies["hcb_ec_id"].Value))
            {
                for (int i = 0; i < str.Length; i++)
                {
                    SubCategory catG = new SubCategory();
                    catG.Id = str[i] == "" ? 0 : Convert.ToInt32(str[i]);
                    catG.DisplayOrder =Convert.ToInt32(i);
                    SubCategory.UpdateSubCategoryOrder(conGV, catG);
                }
                status = 0;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "SubCategoryOrderUpdate", ex.Message);
            status = 1;
        }

        return status;
    }


    [WebMethod(EnableSession = true)]
    public static List<SubCategoryOrder> SubCategoryOrder(string category)
    {
        List<SubCategoryOrder> fpl = new List<SubCategoryOrder>();
        string isfeatured = string.Empty;
        SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
        try
        {
            List<SubCategory> products = SubCategory.GetAllSubCategory(conGV).Where(x => x.CategoryName==category).OrderBy(x=>x.DisplayOrder).ToList();
            foreach (var cat in products)
            {
                fpl.Add(new SubCategoryOrder { Category = Convert.ToString(cat.CategoryName), SubCategoryName= Convert.ToString(cat.SubCategoryName), Id = cat.Id});
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "SubCategoryOrder", ex.Message);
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