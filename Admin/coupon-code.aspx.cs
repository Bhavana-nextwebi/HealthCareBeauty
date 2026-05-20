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

public partial class coupon_code : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strCouponCode = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        txtMaxOrdVal.Text = "";
        btnSave.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnSave, null) + ";");
        GetAllCouponCodes();
        if (!IsPostBack)
        {
            if (Request.QueryString["id"] != null)
            {
                GetCouponCode();
            }
        }
    }

    public void GetAllCouponCodes()
    {
        try
        {
            strCouponCode = "";
            List<CouponCode> categories = CouponCode.GetAllCouponCode(conGV);
            int i = 0;
            foreach (CouponCode cat in categories)
            {
                strCouponCode += @"<tr>
                                                <td>" + (i + 1) + @"</td>
                                                <td>" + cat.CouponType + @"</td>
                                                <td>" + cat.ProductName + @"</td>
                                                <td>" + cat.CouponCod + @"</td>
                                                <td>" + cat.CouponValue + @"</td>
                                                <td>" + cat.MinimumOrder + @"</td>
                                                <td>" + cat.AddedOn.ToString("dd/MMM/yyyy") + @"</td>
                                                <td class='text-center'>
                                                    <a href='coupon-code.aspx?id=" + cat.Id + @"' class='bs-tooltip' data-id='" + cat.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Edit'>
                                                        <svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-edit'><path d='M11 4H4a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2v-7'></path><path d='M18.5 2.5a2.121 2.121 0 0 1 3 3L12 15l-4 1 1-4 9.5-9.5z'></path></svg></a>
                                                    <a href='javascript:void(0);' class='bs-tooltip deleteItem' data-id='" + cat.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Delete'>
                                                        <svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-trash-2'><polyline points='3 6 5 6 21 6'></polyline><path d='M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2'></path><line x1='10' y1='11' x2='10' y2='17'></line><line x1='14' y1='11' x2='14' y2='17'></line></svg></a>
                                                </td>
                                            </tr>";
                // <td>" + cat.MaximumOrder + @"</td>
                i++;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllCategory", ex.Message);
        }
    }

    public void GetCouponCode()
    {
        try
        {
            List<CouponCode> categories = CouponCode.GetAllCouponCode(conGV).Where(x => x.Id == Convert.ToInt32(Request.QueryString["id"])).ToList();
            if (categories.Count > 0)
            {
                btnSave.Text = "Update";
                ddlCouponType.SelectedIndex = categories[0].CouponType == "" ? 0 : ddlCouponType.Items.IndexOf(ddlCouponType.Items.FindByText(categories[0].CouponType));
                ddlCouponType_SelectedIndexChanged(null, null);
                ddlCouponProduct.SelectedIndex = categories[0].ProductName == "" ? 0 : ddlCouponProduct.Items.IndexOf(ddlCouponProduct.Items.FindByText(categories[0].ProductName));
                txtMinOrdVal.Text = categories[0].MinimumOrder;
                txtMaxOrdVal.Text = categories[0].MaximumOrder;
                txtCouponCode.Text = categories[0].CouponCod;
                txtCouponValue.Text = categories[0].CouponValue;
                txtExpDate.Text = categories[0].ExpireyDate;
                txtNoOfUsage.Text = categories[0].NoOfUsages;
                txtDesc.Text = categories[0].Description;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetBlogAuthor", ex.Message);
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
                CouponCode cat = new CouponCode();
                if (btnSave.Text == "Update")
                {
                    if (CreateUser.CheckAccess(conGV, pageName, "Edit", Request.Cookies["hcb_ec_id"].Value))
                    {
                        cat.Id = Convert.ToInt32(Request.QueryString["id"]);
                        cat.CouponType = ddlCouponType.SelectedIndex > 0 ? ddlCouponType.SelectedItem.Text.Trim() : "";
                        cat.ProductName = ddlCouponProduct.SelectedIndex > 0 ? ddlCouponProduct.SelectedItem.Text.Trim() : "";
                        cat.MinimumOrder = txtMinOrdVal.Text;
                        cat.MaximumOrder = txtMaxOrdVal.Text;
                        cat.CouponCod = txtCouponCode.Text;
                        cat.CouponValue = txtCouponValue.Text;
                        cat.ExpireyDate = txtExpDate.Text;
                        cat.NoOfUsages = txtNoOfUsage.Text;
                        cat.Description = txtDesc.Text;
                        cat.AddedBy = Request.Cookies["hcb_ec_id"].Value;
                        cat.AddedIP = CommonModel.IPAddress();
                        cat.AddedOn = TimeStamps.UTCTime();
                        cat.Status = "Active";
                        int result = CouponCode.UpdateCouponCode(conGV, cat);
                        if (result > 0)
                        {
                            GetAllCouponCodes();
                            lblStatus.Text = "Coupon Code Updated successfully.";
                            lblStatus.Attributes.Add("class", "alert alert-success");
                        }
                        else
                        {
                            lblStatus.Text = "There is some problem now. Please try after some time";
                            lblStatus.Attributes.Add("class", "alert alert-danger");
                        }
                    }
                    else
                    {
                        lblStatus.Text = "Access denied. Contact to your administrator";
                        lblStatus.Attributes.Add("class", "alert alert-danger");
                    }
                }
                else
                {
                    if (CreateUser.CheckAccess(conGV, pageName, "Add", Request.Cookies["hcb_ec_id"].Value))
                    {
                        cat.CouponType = ddlCouponType.SelectedIndex > 0 ? ddlCouponType.SelectedItem.Text.Trim() : "";
                        cat.ProductName = ddlCouponProduct.SelectedIndex > 0 ? ddlCouponProduct.SelectedItem.Text.Trim() : "";
                        cat.MinimumOrder = txtMinOrdVal.Text;
                        cat.MaximumOrder = txtMaxOrdVal.Text;
                        cat.CouponCod = txtCouponCode.Text;
                        cat.CouponValue = txtCouponValue.Text;
                        cat.ExpireyDate = txtExpDate.Text;
                        cat.NoOfUsages = txtNoOfUsage.Text;
                        cat.Description = txtDesc.Text;
                        cat.AddedBy = Request.Cookies["hcb_ec_id"].Value;
                        cat.AddedIP = CommonModel.IPAddress();
                        cat.AddedOn = TimeStamps.UTCTime();
                        cat.Status = "Active";
                        int result = CouponCode.InsertCouponCode(conGV, cat);
                        if (result > 0)
                        {
                            GetAllCouponCodes();
                            txtCouponCode.Text = txtCouponValue.Text = txtMinOrdVal.Text = txtMaxOrdVal.Text = txtExpDate.Text = txtNoOfUsage.Text = txtDesc.Text = "";
                            lblStatus.Text = "Coupon Code added successfully.";
                            lblStatus.Attributes.Add("class", "alert alert-success");
                        }
                        else
                        {
                            lblStatus.Text = "There is some problem now. Please try after some time";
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
        }
        catch (Exception ex)
        {
            lblStatus.Text = "There is some problem now. Please try after some time";
            lblStatus.Attributes.Add("class", "alert alert-danger");
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnSave_Click", ex.Message);
        }
    }
    [WebMethod(EnableSession = true)]
    public static string Delete(string id)
    {
        string x = "";
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            if (CreateUser.CheckAccess(conGV, "coupon-code.aspx", "Delete", HttpContext.Current.Request.Cookies["hcb_ec_id"].Value))
            {
                CouponCode cat = new CouponCode();
                cat.Id = Convert.ToInt32(id);
                cat.AddedOn = TimeStamps.UTCTime();
                cat.AddedIP = CommonModel.IPAddress();
                cat.AddedBy = HttpContext.Current.Request.Cookies["hcb_ec_id"].Value;
                cat.Status = "Deleted";
                int exec = CouponCode.DeleteCouponCode(conGV, cat);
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
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteP", ex.Message);
        }
        return x;
    }
    protected void ddlCouponType_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            idSubCatg.Visible = true;
            if (ddlCouponType.SelectedItem.Text == "All")
            {
                idSubCatg.Visible = false;
                divMin.Visible = true;
                RequiredFieldValidator3.Visible = true;
                ddlCouponProduct.Items.Clear();
            }
            //else if (ddlCouponType.SelectedItem.Text == "Brand")
            //{
            //    List<Brand> lstBrands = Brand.GetAllBrand(conGV);
            //    ddlCouponProduct.Items.Clear();
            //    if (lstBrands.Count > 0)
            //    {
            //        ddlCouponProduct.DataSource = lstBrands;
            //        ddlCouponProduct.DataValueField = "Id";
            //        ddlCouponProduct.DataTextField = "BrandName";
            //        ddlCouponProduct.DataBind();

            //    }
            //    ddlCouponProduct.Items.Insert(0, new ListItem("Select Brand", "0"));
            //    ddlCouponProduct.Items.Insert(1, new ListItem("All", "1"));
            //}
            //else if (ddlCouponType.SelectedItem.Text == "Category")
            //{
            //    List<Category> lstBrands = Category.GetAllCategory(conGV);
            //    ddlCouponProduct.Items.Clear();
            //    if (lstBrands.Count > 0)
            //    {
            //        ddlCouponProduct.DataSource = lstBrands;
            //        ddlCouponProduct.DataValueField = "Id";
            //        ddlCouponProduct.DataTextField = "CategoryName";
            //        ddlCouponProduct.DataBind();

            //    }
            //    ddlCouponProduct.Items.Insert(0, new ListItem("Select Category", "0"));
            //    ddlCouponProduct.Items.Insert(1, new ListItem("All", "1"));
            //}
            else if (ddlCouponType.SelectedItem.Text == "Products")
            {
                divMin.Visible = false;
                RequiredFieldValidator3.Visible = false;
                List<ProductDetails> lstBrands = ProductDetails.GetAllProducts(conGV);
                ddlCouponProduct.Items.Clear();
                if (lstBrands.Count > 0)
                {
                    ddlCouponProduct.DataSource = lstBrands;
                    ddlCouponProduct.DataValueField = "Id";
                    ddlCouponProduct.DataTextField = "ProductName";
                    ddlCouponProduct.DataBind();
                }
                ddlCouponProduct.Items.Insert(0, new ListItem("Select Product", "0"));
                ddlCouponProduct.Items.Insert(1, new ListItem("All", "1"));
            }
            //else if(ddlCouponType.SelectedItem.Text == "Tags")
            //{
            //    List<Tag> lstBrands = Tag.GetAllTags(conGV);
            //    ddlCouponProduct.Items.Clear();
            //    if (lstBrands.Count > 0)
            //    {
            //        ddlCouponProduct.DataSource = lstBrands;
            //        ddlCouponProduct.DataValueField = "Id";
            //        ddlCouponProduct.DataTextField = "TagName";
            //        ddlCouponProduct.DataBind();
            //    }
            //    ddlCouponProduct.Items.Insert(0, new ListItem("Select Tag", "0"));
            //    ddlCouponProduct.Items.Insert(1, new ListItem("All", "1"));
            //}
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "ddlCouponType_SelectedIndexChanged", ex.Message);
        }
    }

    protected void ddlCouponProduct_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            idSubCatg.Visible = true;
            if (ddlCouponProduct.SelectedItem.Text == "All")
            {
                divMin.Visible = true;
                RequiredFieldValidator3.Visible = true;
            }
            else
            {
                divMin.Visible = false;
                RequiredFieldValidator3.Visible = false;
                txtMinOrdVal.Text = "";
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "ddlCouponType_SelectedIndexChanged", ex.Message);
        }
    }
}