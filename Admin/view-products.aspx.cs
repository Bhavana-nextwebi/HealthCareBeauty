using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class view_products : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strProductsList = "", strUKey = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        GetAllProducts();

    }

    public void BindCategories()
    {
        try
        {
            List<Category> comps = Category.GetAllCategory(conGV).OrderBy(s => s.CategoryName).ToList();
            ddlproduttype.Items.Clear();
            if (comps.Count > 0)
            {
                ddlproduttype.DataSource = comps;
                ddlproduttype.DataValueField = "Id";
                ddlproduttype.DataTextField = "CategoryName";
                ddlproduttype.DataBind();

            }
            ddlproduttype.Items.Insert(0, new ListItem("Select Category", "0"));
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindCategories", ex.Message);
        }
    }

    public void GetAllBrands()
    {
        try
        {
            List<Brand> brands = Brand.GetAllBrand(conGV).OrderBy(s => s.BrandName).ToList();
            ddlproduttype.Items.Clear();
            if (brands.Count > 0)
            {
                ddlproduttype.DataSource = brands;
                ddlproduttype.DataValueField = "Id";
                ddlproduttype.DataTextField = "BrandName";
                ddlproduttype.DataBind();
            }
            ddlproduttype.Items.Insert(0, new ListItem("Select Brand", ""));
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllSubCategories", ex.Message);
        }
    }

    public void GetAllProducts()
    {

        List<ProductDetails> productDetails = null;
        try
        {
            strProductsList = "";
            #region Search Products
            if (ddltype.SelectedIndex > 0 && ddlproduttype.SelectedIndex > 0)
            {
                if (ddltype.SelectedItem.Text.Trim().ToLower() == "category")
                {
                    productDetails = ProductDetails.GetAllProducts(conGV).OrderByDescending(s => s.Id).Where(x => x.Category == ddlproduttype.SelectedItem.Text).ToList();
                }
                else if (ddltype.SelectedItem.Text.Trim().ToLower() == "brand")
                {
                    productDetails = ProductDetails.GetAllProducts(conGV).OrderByDescending(s => s.Id).Where(x => x.Brand == ddlproduttype.SelectedItem.Text).ToList();
                }

            }
            else
            {
                productDetails = ProductDetails.GetAllProducts(conGV).OrderByDescending(s => s.Id).ToList();

            }

            #endregion


            TxtNoofProduct.Text = Convert.ToString(productDetails.Count);

            int i = 0;
            foreach (ProductDetails pro in productDetails)
            {
                string ft1 = pro.Status == "Active" ? "checked" : "";
                string ft2 = pro.InStock == "Yes" ? "checked" : "";
                string ft3 = pro.IsFeatured == "Yes" ? "checked" : "";
                string featuredBadge = pro.IsFeatured == "Yes"
     ? @"<span id='feat_" + pro.Id + @"' class='badge outline-badge-success shadow'>Featured</span>"
     : @"<span id='feat_" + pro.Id + @"' class='badge outline-badge-secondary shadow'>Not Featured</span>";



                string sts = pro.Status == "Active" ? "<span id='sts_" + pro.Id + @"' class=' badge outline-badge-success shadow'>Published</span>" : "<span id='sts_" + pro.Id + @"' class=' badge outline-badge-warning shadow'>Draft</span>";

                string chk = @"<label class='switch s-icons s-outline s-outline-info mr-2'>
    <input type='checkbox' data-id='" + pro.Id + @"' class='publishProduct' id='chk_" + pro.Id + @"' " + ft1 + @">
    <span class='slider round'></span>
</label>";
                string chk2 = @"<label class='switch s-icons s-outline s-outline-info mr-2'>
                <input type='checkbox' data-id='" + pro.Id + @"' class='pFeatured' id='chk_feat_" + pro.Id + @"' " + ft3 + @">
                <span class='slider round'></span>
            </label>";

                string chk1 = @"<label class='switch s-icons s-outline s-outline-info mr-2'>
    <input type='checkbox' data-id='" + pro.Id + @"' class='pStock' id='chk_" + pro.Id + @"' " + ft2 + @">
    <span class='slider round'></span>
</label>";
                strProductsList += @"<tr>
<td>" + (i + 1) + @"</td>
<td><a target='_blank' class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Preview Product' href='/shop/" + pro.ProductUrl + @"'>" + pro.ProductName + @"</a></td>
<td>" + pro.SubCategory + @"</td>
<td>" + pro.Brand + @"</td>
<td><span class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Added By : " + pro.AddedBy + @"' >" + sts + @"</span></td>
<td>" + chk + @"</td>
<td>" + chk2 + @"</td>
<td>" + chk1 + @"</td>
<td class='text-center'> 
                                                    <a href='add-products.aspx?id=" + pro.Id + @"' class='bs-tooltip' data-id='" + pro.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Edit'>
                                                        <svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-edit'><path d='M11 4H4a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2v-7'></path><path d='M18.5 2.5a2.121 2.121 0 0 1 3 3L12 15l-4 1 1-4 9.5-9.5z'></path></svg></a>
                                                    <a href='javascript:void(0);' class='bs-tooltip deleteItem warning confirm' data-id='" + pro.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Delete'>
                                                        <svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-trash-2'><polyline points='3 6 5 6 21 6'></polyline><path d='M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2'></path><line x1='10' y1='11' x2='10' y2='17'></line><line x1='14' y1='11' x2='14' y2='17'></line></svg></a>
                                                </td>

                                            </tr>";
                i++;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProducts", ex.Message);
        }
    }

    [WebMethod(EnableSession = true)]
    public static string Delete(string id)
    {
        string x = "";
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            if (CreateUser.CheckAccess(conGV, "view-products.aspx", "Delete", HttpContext.Current.Request.Cookies["hcb_ec_id"].Value))
            {
                ProductDetails pro = new ProductDetails();
                pro.Id = Convert.ToInt32(id);
                pro.AddedOn = TimeStamps.UTCTime();
                pro.AddedIp = CommonModel.IPAddress();
                pro.AddedBy = HttpContext.Current.Request.Cookies["hcb_ec_id"].Value;
                pro.Status = "Deleted";
                int exec = ProductDetails.DeleteProductDetails(conGV, pro);
                if (exec > 0)
                {
                    x = "Success";
                }
                else
                {
                    x = "W";
                }
            }
            else
            {
                x = "Permission";
            }
        }
        catch (Exception ex)
        {
            x = "W";
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "Delete", ex.Message);
        }
        return x;
    }
    [WebMethod(EnableSession = true)]
    public static string FeatureProduct(string id, string ftr)
    {
        string result = "";
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            if (CreateUser.CheckAccess(conGV, "view-products.aspx", "Edit", HttpContext.Current.Request.Cookies["hcb_ec_id"].Value))
            {
                ProductDetails prod = new ProductDetails();
                prod.Id = Convert.ToInt32(id);
                prod.AddedOn = TimeStamps.UTCTime();
                prod.IsFeatured = ftr == "Yes" ? "Yes" : "No"; // :white_check_mark: New property
                prod.AddedBy = HttpContext.Current.Request.Cookies["hcb_ec_id"].Value;
                prod.AddedIp = CommonModel.IPAddress();

                int exec = ProductDetails.FeatureOrUnFeatureProduct(conGV, prod);
                if (exec > 0)
                    result = "Success";
                else
                    result = "W";
            }
            else
            {
                result = "Permission";
            }
        }
        catch (Exception ex)
        {
            result = "W";
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "FeatureProduct", ex.Message);
        }
        return result;
    }


    [WebMethod(EnableSession = true)]
    public static string PublishProduct(string id, string ftr)
    {
        string x = "";
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            if (CreateUser.CheckAccess(conGV, "view-products.aspx", "Edit", HttpContext.Current.Request.Cookies["hcb_ec_id"].Value))
            {
                ProductDetails cat = new ProductDetails();
                cat.Id = Convert.ToInt32(id);
                cat.AddedOn = TimeStamps.UTCTime();
                cat.Status = ftr == "Yes" ? "Active" : "Draft";
                cat.AddedBy = HttpContext.Current.Request.Cookies["hcb_ec_id"].Value;
                cat.AddedIp = CommonModel.IPAddress();
                int exec = ProductDetails.PublishOrUnPublishProduct(conGV, cat);
                if (exec > 0)
                {
                    x = "Success";
                }
                else
                {
                    x = "W";
                }
            }
            else
            {
                x = "Permission";
            }
        }
        catch (Exception ex)
        {
            x = "W";
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "PublishProduct", ex.Message);
        }
        return x;
    }

    [WebMethod(EnableSession = true)]
    public static string ChangeStock(string id, string ftr)
    {
        string x = "";
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            if (CreateUser.CheckAccess(conGV, "view-products.aspx", "Edit", HttpContext.Current.Request.Cookies["hcb_ec_id"].Value))
            {
                ProductDetails cat = new ProductDetails();
                cat.Id = Convert.ToInt32(id);
                cat.AddedOn = TimeStamps.UTCTime();
                cat.InStock = ftr == "Yes" ? "Yes" : "No";
                cat.AddedBy = HttpContext.Current.Request.Cookies["hcb_ec_id"].Value;
                cat.AddedIp = CommonModel.IPAddress();
                int exec = ProductDetails.ProductStockUpdate(conGV, cat);
                if (exec > 0)
                {
                    x = "Success";
                }
                else
                {
                    x = "W";
                }
            }
            else
            {
                x = "Permission";
            }
        }
        catch (Exception ex)
        {
            x = "W";
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "ChangeStock", ex.Message);
        }
        return x;
    }

    protected void ddltype_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddltype.SelectedItem.Text.Trim().ToLower() == "category")
            {
                BindCategories();
                GetAllProducts();
            }
            else if (ddltype.SelectedItem.Text.Trim().ToLower() == "brand")
            {
                GetAllBrands();
                GetAllProducts();
            }

        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "ddltype_SelectedIndexChanged", ex.Message);


        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        GetAllProducts();
    }

    protected void ddlproduttype_SelectedIndexChanged(object sender, EventArgs e)
    {

        try
        {
            if (ddlproduttype.SelectedIndex > 0)
            {
                GetAllProducts();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "ddlproduttype_SelectedIndexChanged", ex.Message);
        }
    }
}