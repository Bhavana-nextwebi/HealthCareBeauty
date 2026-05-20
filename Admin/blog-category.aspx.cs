using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_blogcategory : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strCategory = "", strUKey = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        btnSave.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnSave, null) + ";");

        GetAllCategory();
        if (!IsPostBack)
        {
            if (Request.QueryString["id"] != null)
            {
                GetCategory();
            }
        }
    }

    public void GetAllCategory()
    {
        try
        {
            strCategory = "";
            List<BlogCategory> categories = BlogCategory.GetAllBlogCategory(conGV);
            int i = 0;
            foreach (BlogCategory cat in categories)
            {
                strCategory += @"<tr>
                                                <td>" + (i + 1) + @"</td>
                                                <td>" + cat.BlogCategoryName + @"</td>
  <td>" + cat.DisplayOrder + @"</td> 
  <td>" + cat.PageTitle + @"</td>
                                                <td>" + cat.AddedOn.ToString("dd/MMM/yyyy") + @"</td>
                                                <td class='text-center'>

                                                    <a href='blog-category.aspx?id=" + cat.Id + @"' class='bs-tooltip' data-id='" + cat.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Edit'>
                                                        <svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-edit'><path d='M11 4H4a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2v-7'></path><path d='M18.5 2.5a2.121 2.121 0 0 1 3 3L12 15l-4 1 1-4 9.5-9.5z'></path></svg></a>
                                                    <a href='javascript:void(0);' class='bs-tooltip deleteItem' data-id='" + cat.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Delete'>
                                                        <svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-trash-2'><polyline points='3 6 5 6 21 6'></polyline><path d='M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2'></path><line x1='10' y1='11' x2='10' y2='17'></line><line x1='14' y1='11' x2='14' y2='17'></line></svg></a>
                                                </td>

                                            </tr>";
                i++;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllCategory", ex.Message);
        }
    }

    public void GetCategory()
    {
        try
        {
            List<BlogCategory> categories = BlogCategory.GetAllBlogCategory(conGV).Where(x => x.Id == Convert.ToInt32( Request.QueryString["id"])).ToList();
            if (categories.Count > 0)
            {
                btnSave.Text = "Update";
                txtName.Text = categories[0].BlogCategoryName;
                txtMetaDesc.Text = categories[0].MetaDesc;
                txtMetaKeys.Text = categories[0].MetaKeys;
                txtPageTitle.Text = categories[0].PageTitle;
                txtDesc.Text = categories[0].ShortDesc;
                txtUrl.Text = categories[0].CategoryUrl;
                txtOrder.Text = categories[0].DisplayOrder.ToString();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetCategory", ex.Message);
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
                BlogCategory cat = new BlogCategory();
                if (btnSave.Text == "Update")
                {
                    if (CreateUser.CheckAccess(conGV, pageName, "Edit", Request.Cookies["hcb_ec_id"].Value))
                    {
                        cat.Id = Convert.ToInt32(Request.QueryString["id"]);
                        cat.BlogCategoryName = txtName.Text;
                        cat.CategoryUrl = txtUrl.Text.Trim();
                        cat.ShortDesc = txtDesc.Text.Trim();
                        cat.MetaKeys = txtMetaKeys.Text;
                        cat.MetaDesc = txtMetaDesc.Text;
                        cat.PageTitle = txtPageTitle.Text;
                        cat.AddedBy = Request.Cookies["hcb_ec_id"].Value;
                        cat.AddedIP = CommonModel.IPAddress();
                        cat.AddedOn = TimeStamps.UTCTime();
                        cat.DisplayOrder = txtOrder.Text == "" ? 10000 : Convert.ToInt32(txtOrder.Text.Trim());
                        cat.Status = "Active";
                        int result = BlogCategory.UpdateBlogCategory(conGV, cat);
                        if (result > 0)
                        {
                            GetAllCategory();
                            lblStatus.Text = "Blog Category Updated successfully.";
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
                        cat.DisplayOrder = txtOrder.Text==""? 10000:Convert.ToInt32(txtOrder.Text.Trim());
                        cat.BlogCategoryName = txtName.Text;
                        cat.CategoryUrl = txtUrl.Text.Trim(); 
                        cat.MetaKeys = txtMetaKeys.Text;
                        cat.MetaDesc = txtMetaDesc.Text;
                        cat.ShortDesc = txtDesc.Text.Trim();
                        cat.PageTitle = txtPageTitle.Text;
                        cat.AddedBy = Request.Cookies["hcb_ec_id"].Value;
                        cat.AddedIP = CommonModel.IPAddress();
                        cat.AddedOn = TimeStamps.UTCTime();
                        cat.Status = "Active";
                        int result = BlogCategory.InsertBlogCategory(conGV, cat);
                        if (result > 0)
                        {
                            GetAllCategory();
                            txtName.Text =txtMetaDesc.Text = txtMetaKeys.Text = txtPageTitle.Text = txtUrl.Text = txtOrder.Text = "";
                            lblStatus.Text = "Blog Category added successfully.";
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
            if (CreateUser.CheckAccess(conGV, "blog-category.aspx", "Delete", HttpContext.Current.Request.Cookies["hcb_ec_id"].Value))
            {
                BlogCategory cat = new BlogCategory();
                cat.Id = Convert.ToInt32(id);
                cat.AddedOn = TimeStamps.UTCTime();
                cat.AddedIP = CommonModel.IPAddress();
                cat.AddedBy = HttpContext.Current.Request.Cookies["hcb_ec_id"].Value;
                int exec = BlogCategory.DeleteBlogCategory(conGV, cat);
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
}