using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class subcat_blogmapp : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strThumbImage = "", strCourseSylabus = "", strInternImage1 = "", strInternImage2 = "", strCertImage = "", strCourseImage = "", strBannerImage = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        btnSave.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnSave, null) + ";");
        if (!IsPostBack)
        {
            BindProducts();
            BindMapProducts();
        }
    }

    public void BindProducts()
    {
        try
        {
            List<SubCategory> comps = SubCategory.GetAllSubCategory(conGV);
            ddlProduct.Items.Clear();
            if (comps.Count > 0)
            {
                ddlProduct.DataSource = comps;
                ddlProduct.DataValueField = "Id";
                ddlProduct.DataTextField = "SubCategoryName";
                ddlProduct.DataBind();
            }
            ddlProduct.Items.Insert(0, new ListItem("Select Sub Category", "0"));
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindProducts", ex.Message);
        }
    }

    public void BindMapProducts()
    {
        try
        {
            List<Blogs> comps = Blogs.GetAllBlog(conGV);
            chkMapProducts.Items.Clear();
            if (comps.Count > 0)
            {
                chkMapProducts.DataSource = comps;
                chkMapProducts.DataValueField = "Id";
                chkMapProducts.DataTextField = "BlogName";
                chkMapProducts.DataBind();
            }
            chkMapProducts.Items.Insert(0, new ListItem("Select Mapping Blogs", "0"));
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindProducts", ex.Message);
        }
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = true;
        SubCategory pd = new SubCategory();
        try
        {
            if (CreateUser.CheckAccess(conGV, "subcategory-blog-mapping.aspx", "Add", HttpContext.Current.Request.Cookies["hcb_ec_id"].Value))
            {
                string mappedProducts = "";
                foreach (ListItem li in chkMapProducts.Items)
                {
                    if (li.Selected == true)
                    {
                        mappedProducts += li.Value + ",";
                    }
                }
                pd.Id = Convert.ToInt32(ddlProduct.SelectedValue);

                pd.AddedBy = Request.Cookies["hcb_ec_id"].Value;
                pd.AddedIP = CommonModel.IPAddress();
                pd.AddedOn = TimeStamps.UTCTime();
                pd.MappedBlogs = mappedProducts.TrimEnd(',');
                int exec = SubCategory.UpdateMappedBlogs(conGV, pd);
                if (exec > 0)
                {
                    lblStatus.Text = "Blog Mapped successfully";
                    lblStatus.Attributes.Add("class", "alert alert-success");
                }
                else
                {
                    lblStatus.Text = "There is some problem. Please try after some time";
                    lblStatus.Attributes.Add("class", "alert alert-danger");
                }
            }
            else
            {
                lblStatus.Text = "Access denied. Contact to your administrator";
                lblStatus.Attributes.Add("class", "alert alert-danger");
            }
        }
        catch (Exception ex)
        {
            lblStatus.Text = "There is some problem now. Please try after some time";
            lblStatus.Attributes.Add("class", "alert alert-danger");
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnSave_Click", ex.Message);
        }
    }
    protected void ddlProduct_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            List<SubCategory> products = SubCategory.GetAllSubCategory(conGV).Where(x => x.Id == Convert.ToInt32(ddlProduct.SelectedValue)).ToList();
            if (products.Count > 0)
            {
                string[] tags = products[0].MappedBlogs.ToString().Split(',');
                if (tags[0] != "")
                {
                    foreach (string tag in tags)
                    {
                        foreach (ListItem li in chkMapProducts.Items)
                        {
                            if (li.Value.Trim() == tag.Trim())
                            {
                                li.Selected = true;
                            }
                        }
                    }
                }
                else
                {
                    chkMapProducts.Items.Clear();
                    BindMapProducts();
                }
            }
        }
        catch (Exception ex)
        {

        }
    }
}