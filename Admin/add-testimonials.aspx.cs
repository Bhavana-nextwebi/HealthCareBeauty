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

public partial class blog_authors : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strCategory = "", strUKey = "", strBannerImage="";
    protected void Page_Load(object sender, EventArgs e)
    {
        btnSave.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnSave, null) + ";");

        GetAllTestimonials();
        if (!IsPostBack)
        {
            if (Request.QueryString["id"] != null)
            {
                GetTestimonials();
            }
        }
    }

    public void GetAllTestimonials()
    {
        try
        {
            strCategory = "";
            List<BlogAuthors> categories = BlogAuthors.GetAllBlogAuthors(conGV);
            int i = 0;
            foreach (BlogAuthors cat in categories)
            {
                strCategory += @"<tr>
                                                <td>" + (i + 1) + @"</td>
                                                <td>" + cat.AuthorName + @"</td>
  <td><img src='/" + cat.AuthorImage + @"' style='max-height:50px;' /></td>
                                                <td>" + cat.AddedOn.ToString("dd/MMM/yyyy") + @"</td>
                                                <td class='text-center'>

                                                    <a href='blog-authors.aspx?id=" + cat.Id + @"' class='bs-tooltip' data-id='" + cat.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Edit'>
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

    public void GetTestimonials()
    {
        try
        {
            List<Testimonials> categories = Testimonials.GetAllTestimonials(conGV).Where(x => x.Id == Convert.ToInt32( Request.QueryString["id"])).ToList();
            if (categories.Count > 0)
            {
                btnSave.Text = "Update";
                txtName.Text = categories[0].TestimonialName;
                txtDesignation.Text = categories[0].Designation;
                txtMessg.Text = categories[0].Message;
                if (categories[0].Image.Trim() != "")
                {
                    strBannerImage = "<img src='/" + categories[0].Image.Trim() + "' style='max-height:50px;' />";
                    lblIndustrialInternImage1.Text = categories[0].Image.Trim();
                }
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
                Testimonials cat = new Testimonials();
                string ind1 = UploadInternImage1();
                if (ind1 == "Format")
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
                        cat.TestimonialName = txtName.Text;
                        cat.Designation = txtDesignation.Text;
                        cat.Image = ind1;
                        cat.Message = txtMessg.Text;
                        cat.AddedBy = Request.Cookies["hcb_ec_id"].Value;
                        cat.AddedIp = CommonModel.IPAddress();
                        cat.AddedOn = TimeStamps.UTCTime();
                        cat.Status = "Active";
                        int result = Testimonials.UpdateTestimonials(conGV, cat);
                        if (result > 0)
                        {
                            GetAllTestimonials();
                            lblStatus.Text = "Testimonials Updated successfully.";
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
                        cat.TestimonialName = txtName.Text;
                        cat.Designation = txtDesignation.Text;
                        cat.Image = ind1;
                        cat.Message = txtMessg.Text;
                        cat.AddedBy = Request.Cookies["hcb_ec_id"].Value;
                        cat.AddedIp = CommonModel.IPAddress();
                        cat.AddedOn = TimeStamps.UTCTime();
                        cat.Status = "Active";
                        int result = Testimonials.InsertTestimonials(conGV, cat);
                        if (result > 0)
                        {
                            GetAllTestimonials();
                            txtName.Text =txtDesignation.Text =txtMessg.Text= "";
                            lblStatus.Text = "Testimonials added successfully.";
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
            if (CreateUser.CheckAccess(conGV, "add-testimonials.aspx", "Delete", HttpContext.Current.Request.Cookies["hcb_ec_id"].Value))
            {
                Testimonials cat = new Testimonials();
                cat.Id = Convert.ToInt32(id);
                cat.AddedOn = TimeStamps.UTCTime();
                cat.AddedIp = CommonModel.IPAddress();
                cat.AddedBy = HttpContext.Current.Request.Cookies["hcb_ec_id"].Value;
                int exec = Testimonials.DeleteTestimonials(conGV, cat);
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

            string fileExtension = Path.GetExtension(fuIndSamll.PostedFile.FileName.ToLower()), ImageGuid1 = txtName.Text + "-Author".Replace(" ", "-").Replace(".", "");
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
}