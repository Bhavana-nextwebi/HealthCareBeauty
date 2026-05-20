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

public partial class write_blog : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strColors = "", strThumbImage = "", strBannerImage = "", strMobileImage = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        btnSave.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnSave, null) + ";");

        if (!IsPostBack)
        {
            GetBlogCategory();
            GetBlogAuthors();
            if (Request.QueryString["id"] != null)
            {
                GetBlogDetails();
            }
        }
    }

    public void GetBlogCategory()
    {
        try
        {
            List<BlogCategory> cats = BlogCategory.GetAllBlogCategory(conGV);
            if (cats.Count > 0)
            {
                ddlCategory.DataSource = cats;
                ddlCategory.DataTextField = "BlogCategoryName";
                ddlCategory.DataValueField = "BlogCategoryName";
                ddlCategory.DataBind();
            }
            ddlCategory.Items.Insert(0, new ListItem("Select Category", ""));
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetBlogCategory", ex.Message);
        }
    }

    public void GetBlogAuthors()
    {
        try
        {
            List<BlogAuthors> colors = BlogAuthors.GetAllBlogAuthors(conGV);
            if (colors.Count > 0)
            {
                ddlAuthor.DataSource = colors;
                ddlAuthor.DataTextField = "AuthorName";
                ddlAuthor.DataValueField = "AuthorName";
                ddlAuthor.DataBind();
            }
            ddlAuthor.Items.Insert(0, new ListItem("Select Author", ""));
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetBlogAuthors", ex.Message);
        }
    }
    public void GetBlogDetails()
    {
        try
        {
            List<Blogs> pro = Blogs.GetBlog(conGV, Convert.ToInt32(Request.QueryString["id"]));
            if (pro.Count > 0)
            {
                btnSave.Text = "Update";
                txtBlogName.Text = pro[0].BlogName;
                txtURL.Text = pro[0].BlogUrl;
                txtDesc.Text = pro[0].FullDesc;
                txtPageTitle.Text = pro[0].PageTitle;
                txtMetaKeys.Text = pro[0].MetaKeys;
                txtMetaDesc.Text = pro[0].MetaDesc;
                txtSources.Text = pro[0].ShortDesc;
                txtShortDesc.Text = pro[0].ShortDesc;
                txtDesc.Text = pro[0].FullDesc;
                txtSources.Text= pro[0].Sources;
                txtDate.Text = pro[0].PostedOn.ToString("dd/MMM/yyyy");
                if (pro[0].SmallImg.Trim() != "")
                {
                    strBannerImage = "<img src='/" + pro[0].SmallImg.Trim() + "' style='max-height:50px;' />";
                    lblIndustrialInternImage1.Text = pro[0].SmallImg.Trim();
                }
                if (pro[0].BigImg.Trim() != "")
                {
                    strMobileImage = "<img src='/" + pro[0].BigImg.Trim() + "' style='max-height:50px;' />";
                    lblIndustrialInternImage2.Text = pro[0].BigImg.Trim();
                }
                ddlAuthor.SelectedIndex = ddlAuthor.Items.IndexOf(ddlAuthor.Items.FindByValue(pro[0].BlogAuthor));

                ddlCategory.SelectedIndex = ddlCategory.Items.IndexOf(ddlCategory.Items.FindByValue(pro[0].BlogCategory));
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetColorMaster", ex.Message);
        }
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            if (Page.IsValid)
            {
                string pageName = Path.GetFileName(Request.Path);
                Blogs pro = new Blogs();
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
                        pro.Id = Convert.ToInt32(Request.QueryString["id"]);
                        pro.BlogName = txtBlogName.Text.Trim();
                        pro.BlogCategory = ddlCategory.SelectedItem.Value.Trim();
                        pro.BlogAuthor = ddlAuthor.SelectedItem.Value.Trim();
                        pro.BlogUrl = txtURL.Text.Trim();
                        pro.PostedOn = txtDate.Text == "" ? TimeStamps.UTCTime() : Convert.ToDateTime(txtDate.Text);
                        pro.PageTitle = txtPageTitle.Text;
                        pro.MetaKeys = txtMetaKeys.Text;
                        pro.Sources = txtSources.Text;
                        pro.MetaDesc = txtMetaDesc.Text;
                        pro.ShortDesc = txtShortDesc.Text;
                        pro.AddedBy = Request.Cookies["hcb_ec_id"].Value;
                        pro.FullDesc = txtDesc.Text;
                        pro.SmallImg = ind1;
                        pro.BigImg = ind2;
                        pro.AddedIP = CommonModel.IPAddress();
                        pro.AddedOn = TimeStamps.UTCTime();
                        pro.Status = "Active";
                        int result = Blogs.UpdateBlog(conGV, pro);
                        if (result > 0)
                        {
                            GetBlogDetails();
                            lblStatus.Text = "Blog Updated successfully.";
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
                        pro.BlogName = txtBlogName.Text.Trim();
                        pro.BlogCategory = ddlCategory.SelectedItem.Value.Trim();
                        pro.BlogAuthor = ddlAuthor.SelectedItem.Value.Trim();
                        pro.BlogUrl = txtURL.Text.Trim();
                        pro.PostedOn = txtDate.Text == "" ? TimeStamps.UTCTime() : Convert.ToDateTime(txtDate.Text);
                        pro.PageTitle = txtPageTitle.Text;
                        pro.MetaKeys = txtMetaKeys.Text;
                        pro.MetaDesc = txtMetaDesc.Text;
                        pro.ShortDesc = txtShortDesc.Text;
                        pro.FullDesc = txtDesc.Text;
                        pro.AddedBy = Request.Cookies["hcb_ec_id"].Value;
                        pro.Sources = txtSources.Text;
                        pro.SmallImg = ind1;
                        pro.BigImg = ind2;
                        pro.AddedIP = CommonModel.IPAddress();
                        pro.AddedOn = TimeStamps.UTCTime();
                        pro.Status = "Active";
                        int result = Blogs.WriteBlog(conGV, pro);
                        if (result > 0)
                        {
                            txtBlogName.Text = txtDesc.Text = txtDate.Text = txtMetaDesc.Text = txtMetaKeys.Text = txtPageTitle.Text = txtShortDesc.Text = txtURL.Text = "";
                            ddlCategory.ClearSelection();ddlAuthor.ClearSelection();
                            txtSources.Text = "";
                            lblStatus.Text = "Blog added successfully.";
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

    //public string UploadInternImage1New()
    //{
    //    #region upload image
    //    string thumbImage = "";
    //    if (fuIndSamll.HasFile)
    //    {
    //        string fileExtension = Path.GetExtension(fuIndSamll.PostedFile.FileName.ToLower()), ImageGuid1 = Guid.NewGuid().ToString() + "-ProdcuctImg".Replace(" ", "-").Replace(".", "");
    //        string iconPath = Server.MapPath(".") + "\\../UploadImages\\" + ImageGuid1 + "" + fileExtension;
    //        try
    //        {
    //            if (File.Exists(Server.MapPath("~/" + Convert.ToString(lblIndustrialInternImage1.Text))))
    //            {
    //                File.Delete(Server.MapPath("~/" + Convert.ToString(lblIndustrialInternImage1.Text)));
    //            }
    //        }
    //        catch (Exception eeex)
    //        {
    //            ExceptionCapture.CaptureException(Request.Url.PathAndQuery, "ImageUpload", eeex.Message);
    //            return lblIndustrialInternImage1.Text;
    //        }


    //        if (fileExtension == ".png")
    //        {
    //            fuIndSamll.SaveAs(iconPath);

    //            //System.Drawing.Bitmap bmpPostedImageBig = new System.Drawing.Bitmap(fuIndSamll.PostedFile.InputStream);
    //            //System.Drawing.Image objImagesmallBig = CommonModel.ScaleImageBig(bmpPostedImageBig, bmpPostedImageBig.Height, bmpPostedImageBig.Width);
    //            //CommonModel.Savepng(iconPath, objImagesmallBig, 90);
    //            //if ((bmpPostedImageBig.PhysicalDimension.Height == 667) && (bmpPostedImageBig.PhysicalDimension.Width == 1000))
    //            //{

    //            //}
    //            //else
    //            //{
    //            //    return "Size";
    //            //}
    //        }
    //        if (fileExtension == ".jpg" || fileExtension == ".jpeg")
    //        {
    //            fuIndSamll.SaveAs(iconPath);

    //            //System.Drawing.Bitmap bmpPostedImageBig = new System.Drawing.Bitmap(fuIndSamll.PostedFile.InputStream);
    //            //System.Drawing.Image objImagesmallBig = CommonModel.ScaleImageBig(bmpPostedImageBig, bmpPostedImageBig.Height, bmpPostedImageBig.Width);
    //            //CommonModel.SaveJpeg(iconPath, objImagesmallBig, 90);
    //            //if ((bmpPostedImageBig.PhysicalDimension.Height == 667) && (bmpPostedImageBig.PhysicalDimension.Width == 1000))
    //            //{

    //            //}
    //            //else
    //            //{
    //            //    return "Size";
    //            //}
    //        }
    //        if (fileExtension == ".webp")
    //        {
    //            fuIndSamll.SaveAs(iconPath);
    //        }
    //        thumbImage = "UploadImages/" + ImageGuid1 + "" + fileExtension;
    //    }
    //    else
    //    {
    //        thumbImage = lblIndustrialInternImage1.Text;
    //    }
    //    #endregion
    //    return thumbImage;
    //}
    public string UploadInternImage1()
    {
        #region upload image
        string thumbImage = "";
        if (fuIndSamll.HasFile)
        {

            string fileExtension = Path.GetExtension(fuIndSamll.PostedFile.FileName.ToLower()), 

                ImageGuid1 = (txtURL.Text + "-BlogImg").Replace(" ", "-").Replace(".", "").Replace("&", "-").Replace(":", "-");
            string iconPath = Server.MapPath(".") + "\\../UploadImages\\" + ImageGuid1 + "" + fileExtension;


            //string uploadPath = Server.MapPath("~/UploadImages/");
            //string iconPath = Path.Combine(uploadPath, ImageGuid1 + fileExtension);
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
                //if(fileExtension == ".jpg" || fileExtension == ".jpeg")
                //{
                //    System.Drawing.Bitmap bmpPostedImageBig = new System.Drawing.Bitmap(fuIndSamll.PostedFile.InputStream);
                //    System.Drawing.Image objImagesmallBig = CommonModel.ScaleImageBig(bmpPostedImageBig, bmpPostedImageBig.Height, bmpPostedImageBig.Width);
                //    CommonModel.SaveJpeg(iconPath, objImagesmallBig, 80);
                //}
                //else
                //{
                //}
                fuIndSamll.SaveAs(iconPath);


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

            string fileExtension = Path.GetExtension(fuIndThumb.PostedFile.FileName.ToLower()), ImageGuid1 = (txtURL.Text + "-BlogMobile").Replace(" ", "-").Replace(".", "").Replace("&", "-").Replace(":", "-");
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
                //if (fileExtension == ".jpg" || fileExtension == ".jpeg")
                //{
                //    System.Drawing.Bitmap bmpPostedImageBig = new System.Drawing.Bitmap(fuIndThumb.PostedFile.InputStream);
                //    System.Drawing.Image objImagesmallBig = CommonModel.ScaleImageBig(bmpPostedImageBig, bmpPostedImageBig.Height, bmpPostedImageBig.Width);
                //    CommonModel.SaveJpeg(iconPath, objImagesmallBig, 80);
                //}
                //else
                //{
                //}
                fuIndThumb.SaveAs(iconPath);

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