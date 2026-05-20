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

public partial class _Tags : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strCategory = "", strUKey = "", strBannerImage = "", strMobileImage = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        btnSave.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnSave, null) + ";");

        GetAllTags();

        if (!IsPostBack)
        {
            GetAllCategory();
            if (Request.QueryString["id"] != null)
            {
                GetTag();
            }
        }
    }
    private void GetAllCategory()
    {
        try
        {
            List<Category> categories = Category.GetAllCategory(conGV);
            if (categories.Count > 0)
            {
                ddlCateory.Items.Clear();
                ddlCateory.DataSource = categories;
                ddlCateory.DataValueField = "Id";
                ddlCateory.DataTextField = "CategoryName";
                ddlCateory.DataBind();
            }
            ddlCateory.Items.Insert(0, new ListItem("Select Category", ""));
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllCategory", ex.Message);
        }
    }
    public void GetAllTags()
    {
        try
        {
            strCategory = "";
            List<Tag> categories = Tag.GetAllTags(conGV);
            int i = 0;
            foreach (Tag cat in categories)
            {
                strCategory += @"<tr>
                                    <td>" + (i + 1) + @"</td>
                                    <td>" + cat.CategoryName + @"</td>
                                    <td>" + cat.TagName + @"</td>
                                    <td>" + cat.DisplayOrder + @"</td>
                                    <td>" + cat.DisplayHome + @"</td> 
                                    <td>" + cat.AddedOn.ToString("dd/MMM/yyyy") + @"</td>
                                    <td class='text-center'>
                                        <a href='Tags.aspx?id=" + cat.Id + @"' class='bs-tooltip' data-id='" + cat.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Edit'><svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-edit'><path d='M11 4H4a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2v-7'></path><path d='M18.5 2.5a2.121 2.121 0 0 1 3 3L12 15l-4 1 1-4 9.5-9.5z'></path></svg></a>
                                        <a href='javascript:void(0);' class='bs-tooltip deleteItem' data-id='" + cat.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Delete'><svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-trash-2'><polyline points='3 6 5 6 21 6'></polyline><path d='M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2'></path><line x1='10' y1='11' x2='10' y2='17'></line><line x1='14' y1='11' x2='14' y2='17'></line></svg></a>
                                    </td>
                                 </tr>";
                i++;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllTags", ex.Message);
        }
    }
    public void GetTag()
    {
        try
        {
            List<Tag> categories = Tag.GetAllTags(conGV).Where(x => x.Id == Convert.ToInt32(Request.QueryString["id"])).ToList();
            if (categories.Count > 0)
            {
                btnSave.Text = "Update";
                ddlCateory.SelectedIndex = ddlCateory.Items.IndexOf(ddlCateory.Items.FindByValue(categories[0].CategoryId));
                //ddlCateory.SelectedValue = categories[0].CategoryId;
                txtCategory.Text = categories[0].TagName;
                txtH1Title.Text = categories[0].H1;
                txtMetaDesc.Text = categories[0].MetaDesc;
                txtShortDesc.Text = categories[0].ShortDesc;
                txtFullDesc.Text = categories[0].FullDesc;
                txtUrl.Text = categories[0].TagUrl;
                txtMetaKeys.Text = categories[0].MetaKeys;
                txtPageTitle.Text = categories[0].PageTitle;
                txtOrder.Text = categories[0].DisplayOrder.ToString();
                chkHome.Checked = categories[0].DisplayHome == "Yes" ? true : false;
                if (categories[0].BannerImage.Trim() != "")
                {
                    strBannerImage = "<img src='/" + categories[0].BannerImage.Trim() + "' style='max-height:50px;' />";
                    lblIndustrialInternImage1.Text = categories[0].BannerImage.Trim();
                }
                if (categories[0].MobileImage.Trim() != "")
                {
                    strMobileImage = "<img src='/" + categories[0].MobileImage.Trim() + "' style='max-height:50px;' />";
                    lblIndustrialInternImage2.Text = categories[0].MobileImage.Trim();
                }
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetTag", ex.Message);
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
                Tag cat = new Tag();
                string ind1 = UploadInternImage1();
                if (ind1 == "Format")
                {
                    lblStatus.Text = "Invalid image format. .png, .jpeg, .jpg, .gif formats are required";
                    lblStatus.Attributes.Add("class", "alert alert-danger");
                    return;
                }

                string ind2 = UploadInternImage2();
                if (ind2 == "Format")
                {
                    lblStatus.Text = "Invalid image format. .png, .jpeg, .jpg, .gif formats are required";
                    lblStatus.Attributes.Add("class", "alert alert-danger");
                    return;
                }
                if (btnSave.Text == "Update")
                {

                    if (CreateUser.CheckAccess(conGV, pageName, "Edit", Request.Cookies["hcb_ec_id"].Value))
                    {
                        cat.Id = Convert.ToInt32(Request.QueryString["id"]);
                        cat.CategoryId = ddlCateory.SelectedItem.Value;
                        cat.TagName = txtCategory.Text;
                        cat.H1 = txtH1Title.Text.Trim();
                        cat.TagUrl = txtUrl.Text;
                        cat.MetaKeys = txtMetaKeys.Text;
                        cat.MetaDesc = txtMetaDesc.Text;
                        cat.DisplayOrder = txtOrder.Text != "" ? Convert.ToInt32(txtOrder.Text) : 10000;
                        cat.PageTitle = txtPageTitle.Text;
                        cat.ShortDesc = txtShortDesc.Text;
                        cat.FullDesc = txtFullDesc.Text;
                        cat.AddedBy = Request.Cookies["hcb_ec_id"].Value;
                        cat.DisplayHome = chkHome.Checked ? "Yes" : "No";
                        cat.AddedIP = CommonModel.IPAddress();
                        cat.AddedOn = TimeStamps.UTCTime();
                        cat.Status = "Active";
                        cat.BannerImage = ind1;
                        cat.MobileImage = ind2;
                        int result = Tag.UpdateTag(conGV, cat);
                        if (result > 0)
                        {
                            GetTag();
                            lblStatus.Text = "Tag Updated successfully.";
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
                        cat.DisplayOrder = txtOrder.Text != "" ? Convert.ToInt32(txtOrder.Text) : 10000;
                        cat.TagName = txtCategory.Text;
                        cat.TagUrl = txtUrl.Text;
                        cat.CategoryId = ddlCateory.SelectedItem.Value;
                        cat.H1 = txtH1Title.Text.Trim();
                        cat.MetaKeys = txtMetaKeys.Text;
                        cat.MetaDesc = txtMetaDesc.Text;
                        cat.PageTitle = txtPageTitle.Text;
                        cat.DisplayHome = chkHome.Checked ? "Yes" : "No";
                        cat.AddedBy = Request.Cookies["hcb_ec_id"].Value;
                        cat.MetaDesc = txtMetaDesc.Text;
                        cat.PageTitle = txtPageTitle.Text;
                        cat.AddedIP = CommonModel.IPAddress();
                        cat.AddedOn = TimeStamps.UTCTime();
                        cat.Status = "Active";
                        cat.ShortDesc = txtShortDesc.Text;
                        cat.FullDesc = txtFullDesc.Text;
                        cat.BannerImage = ind1;
                        cat.MobileImage = ind2;
                        int result = Tag.InsertTag(conGV, cat);
                        if (result > 0)
                        {
                            txtCategory.Text = txtFullDesc.Text = txtMetaDesc.Text = txtMetaKeys.Text = txtOrder.Text = txtPageTitle.Text = txtShortDesc.Text = txtUrl.Text = "";
                            chkHome.Checked = false;
                            ddlCateory.ClearSelection();
                            lblStatus.Text = "Tag added successfully.";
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
                GetAllTags();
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
            if (CreateUser.CheckAccess(conGV, "Tags.aspx", "Delete", HttpContext.Current.Request.Cookies["hcb_ec_id"].Value))
            {
                Tag cat = new Tag();
                cat.Id = Convert.ToInt32(id);
                cat.AddedOn = TimeStamps.UTCTime();
                cat.AddedIP = CommonModel.IPAddress();
                cat.AddedBy = HttpContext.Current.Request.Cookies["hcb_ec_id"].Value;
                int exec = Tag.DeleteTag(conGV, cat);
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
    public string UploadInternImage1()
    {
        #region upload image
        string thumbImage = "";
        if (fuIndSamll.HasFile)
        {

            string fileExtension = Path.GetExtension(fuIndSamll.PostedFile.FileName.ToLower()), ImageGuid1 = txtCategory.Text + "-BrandImg".Replace(" ", "-").Replace(".", "");
            string iconPath = Server.MapPath(".") + "\\../UploadImages\\" + ImageGuid1 + "" + fileExtension;
            if ((fileExtension == ".jpg" || fileExtension == ".jpeg" || fileExtension == ".png" || fileExtension == ".gif" || fileExtension == ".webp"))
            {
                try
                {
                    if (File.Exists(Server.MapPath("~/" + Convert.ToString(lblIndustrialInternImage1.Text))))
                    {
                        File.Delete(Server.MapPath("~/" + Convert.ToString(lblIndustrialInternImage1.Text)));
                    }
                }
                catch (Exception eeex)
                {

                }

                System.Drawing.Bitmap bmpPostedImageBig = new System.Drawing.Bitmap(fuIndSamll.PostedFile.InputStream);
                System.Drawing.Image objImagesmallBig = CommonModel.ScaleImageBig(bmpPostedImageBig, bmpPostedImageBig.Height, bmpPostedImageBig.Width);
                CommonModel.SaveJpeg(iconPath, objImagesmallBig, 80);
                thumbImage = "UploadImages/" + ImageGuid1 + "" + fileExtension;
            }
            else
            {
                return "Format";
            }
        }
        else
        {
            thumbImage = lblIndustrialInternImage1.Text;
        }
        #endregion
        return thumbImage;
    }
    public string UploadInternImage2()
    {
        #region upload image
        string thumbImage = "";
        if (fuIndThumb.HasFile)
        {

            string fileExtension = Path.GetExtension(fuIndThumb.PostedFile.FileName.ToLower()), ImageGuid1 = txtCategory.Text + "-BrandMobile".Replace(" ", "-").Replace(".", "");
            string iconPath = Server.MapPath(".") + "\\../UploadImages\\" + ImageGuid1 + "" + fileExtension;
            if ((fileExtension == ".jpg" || fileExtension == ".jpeg" || fileExtension == ".png" || fileExtension == ".gif" || fileExtension == ".webp"))
            {
                try
                {
                    if (File.Exists(Server.MapPath("~/" + Convert.ToString(lblIndustrialInternImage2.Text))))
                    {
                        File.Delete(Server.MapPath("~/" + Convert.ToString(lblIndustrialInternImage2.Text)));
                    }
                }
                catch (Exception eeex)
                {

                }

                System.Drawing.Bitmap bmpPostedImageBig = new System.Drawing.Bitmap(fuIndThumb.PostedFile.InputStream);
                System.Drawing.Image objImagesmallBig = CommonModel.ScaleImageBig(bmpPostedImageBig, bmpPostedImageBig.Height, bmpPostedImageBig.Width);
                CommonModel.SaveJpeg(iconPath, objImagesmallBig, 80);
                thumbImage = "UploadImages/" + ImageGuid1 + "" + fileExtension;
            }
            else
            {
                return "Format";
            }
        }
        else
        {
            thumbImage = lblIndustrialInternImage2.Text;
        }
        #endregion
        return thumbImage;
    }
}