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

public partial class add_alternate_products : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strThumbImage = "", strCourseSylabus = "", strInternImage1 = "", strInternImage2 = "", strCertImage = "", strCourseImage = "", strBannerImage = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        btnSave.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnSave, null) + ";");
        if (!IsPostBack)
        {
            BindSubCategory();
        }
    }
    public void BindSubCategory()
    {
        try
        {
            List<SubCategory> comps = SubCategory.GetAllSubCategory(conGV).OrderBy(s=>s.SubCategoryName).ToList();
            DropDownList1.Items.Clear();
            if (comps.Count > 0)
            {
                DropDownList1.DataSource = comps;
                DropDownList1.DataValueField = "SubCategoryName";
                DropDownList1.DataTextField = "SubCategoryName";
                DropDownList1.DataBind();
            }
            DropDownList1.Items.Insert(0, new ListItem("Select SubCategory", "0"));
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindSubCategory", ex.Message);
        }
    }

    public void BindProducts()
    {
        try
        {
            List<ProductDetails> comps = ProductDetails.GetAllProducts(conGV).Where(s=>s.SubCategory.ToLower()== DropDownList1.SelectedItem.Text.ToLower()).OrderBy(s => s.ProductName).ToList();
            ddlProduct.Items.Clear();
            if (comps.Count > 0)
            {
                ddlProduct.DataSource = comps;
                ddlProduct.DataValueField = "Id";
                ddlProduct.DataTextField = "ProductName";
                ddlProduct.DataBind();
            }
            ddlProduct.Items.Insert(0, new ListItem("Select Product", "0"));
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
            List<ProductDetails> comps = ProductDetails.GetAllProducts(conGV).Where(s => s.SubCategory.ToLower() == DropDownList1.SelectedItem.Text.ToLower() && s.Id != Convert.ToInt32(ddlProduct.SelectedValue)).OrderBy(s => s.ProductName).ToList();
            chkMapProducts.Items.Clear();
            if (comps.Count > 0)
            {
                chkMapProducts.DataSource = comps;
                chkMapProducts.DataValueField = "Id";
                chkMapProducts.DataTextField = "ProductName";
                chkMapProducts.DataBind();
            }
            chkMapProducts.Items.Insert(0, new ListItem("Select MapProducts", "0"));
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindProducts", ex.Message);
        }
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = true;
        ProductDetails pd = new ProductDetails();
        try
        {
            if (Page.IsValid)
            {
                if (CreateUser.CheckAccess(conGV, "add-alternate-products.aspx", "Add", HttpContext.Current.Request.Cookies["hcb_ec_id"].Value))
                {
                    string mappedProducts = "";
                    foreach (ListItem li in chkMapProducts.Items)
                    {
                        if (li.Selected == true)
                        {
                            mappedProducts += li.Value + "|";
                        }
                    }
                    pd.Id = Convert.ToInt32(ddlProduct.SelectedValue);
                    pd.Status = "Active";
                    pd.AddedBy = Request.Cookies["hcb_ec_id"].Value;
                    pd.AddedIp = CommonModel.IPAddress();
                    pd.AddedOn = TimeStamps.UTCTime();
                    pd.AlternativeProduct = mappedProducts.TrimEnd('|');
                    int exec = ProductDetails.UpdateAlternateProducts(conGV, pd);
                    if (exec > 0)
                    {
                        lblStatus.Text = "Products Mapped successfully";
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
            chkMapProducts.Items.Clear();
            BindMapProducts();
            List<ProductDetails> products = ProductDetails.GetAllProducts(conGV).Where(x=>x.Id==Convert.ToInt32(ddlProduct.SelectedValue)).ToList();
            if (products.Count > 0)
            {
                string[] tags = products[0].AlternativeProduct.ToString().Split('|');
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
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "ddlProduct_SelectedIndexChanged", ex.Message);
        }
    }

    protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
    {
        try 
        {
            BindProducts();
            BindMapProducts();
        } 
        catch (Exception es) 
        { 
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DropDownList1_SelectedIndexChanged", es.Message);
        }
    }
}