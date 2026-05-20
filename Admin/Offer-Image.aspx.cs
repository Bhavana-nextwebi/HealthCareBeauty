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

public partial class Offer_Image : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strCategory = "", strUKey = "", strBannerImage="";
    public int strId = 0;
    protected void Page_Load(object sender, EventArgs e)
    {
        btnSave.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnSave, null) + ";");
        if (!IsPostBack)
        {
            GetOfferImage();
        }
    }

  //  public void GetAllBlogAuthors()
  //  {
  //      try
  //      {
  //          strCategory = "";
  //          List<BlogAuthors> categories = BlogAuthors.GetAllBlogAuthors(conGV);
  //          int i = 0;
  //          foreach (BlogAuthors cat in categories)
  //          {
  //              strCategory += @"<tr>
  //                                              <td>" + (i + 1) + @"</td>
  //                                              <td>" + cat.AuthorName + @"</td>
  //<td><img src='/" + cat.AuthorImage + @"' style='max-height:50px;' /></td>
  //                                              <td>" + cat.AddedOn.ToString("dd/MMM/yyyy") + @"</td>
  //                                              <td class='text-center'>

  //                                                  <a href='blog-authors.aspx?id=" + cat.Id + @"' class='bs-tooltip' data-id='" + cat.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Edit'>
  //                                                      <svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-edit'><path d='M11 4H4a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2v-7'></path><path d='M18.5 2.5a2.121 2.121 0 0 1 3 3L12 15l-4 1 1-4 9.5-9.5z'></path></svg></a>
  //                                                  <a href='javascript:void(0);' class='bs-tooltip deleteItem' data-id='" + cat.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Delete'>
  //                                                      <svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-trash-2'><polyline points='3 6 5 6 21 6'></polyline><path d='M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2'></path><line x1='10' y1='11' x2='10' y2='17'></line><line x1='14' y1='11' x2='14' y2='17'></line></svg></a>
  //                                              </td>

  //                                          </tr>";
  //              i++;
  //          }
  //      }
  //      catch (Exception ex)
  //      {
  //          ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllCategory", ex.Message);
  //      }
  //  }

    public void GetOfferImage()
    {
        try
        {
            List<OfferImage> categories = OfferImage.GetAllOfferImage(conGV).Where(x => x.Status == "Active").ToList();
            if (categories.Count > 0)
            {
                btnDelete.Visible = true;
                btnSave.Text = "Update";
                txtHyperLink.Text = categories[0].HyperLink;
                if (categories[0].OfferImag.Trim() != "")
                {
                    strBannerImage = "<img src='/" + categories[0].OfferImag.Trim() + "' style='max-height:50px;' />";
                    lblIndustrialInternImage1.Text = categories[0].OfferImag.Trim();
                }
            }
            else
            {
                btnSave.Text = "Save";
                btnDelete.Visible = false;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetOfferImage", ex.Message);
        }
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            strId = OfferImage.GetLastOfferId(conGV);
            string pageName = Path.GetFileName(Request.Path);
            if (Page.IsValid)
            {
                OfferImage cat = new OfferImage();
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
                        cat.Id = strId;
                        cat.HyperLink = txtHyperLink.Text;
                        cat.OfferImag = ind1;
                        cat.AddedBy = Request.Cookies["hcb_ec_id"].Value;
                        cat.AddedIp = CommonModel.IPAddress();
                        cat.AddedOn = TimeStamps.UTCTime();
                        cat.Status = "Active";
                        int result = OfferImage.UpdateOfferImage(conGV, cat);
                        if (result > 0)
                        {
                            GetOfferImage();
                            lblStatus.Text = "Offer Image Updated successfully.";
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
                        cat.HyperLink = txtHyperLink.Text;
                        cat.OfferImag = ind1;
                        cat.AddedBy = Request.Cookies["hcb_ec_id"].Value;
                        cat.AddedIp = CommonModel.IPAddress();
                        cat.AddedOn = TimeStamps.UTCTime();
                        cat.Status = "Active";
                        int result = OfferImage.InsertOfferImage(conGV, cat);
                        if (result > 0)
                        {
                            GetOfferImage();
                            lblStatus.Text = "Offer Image added successfully.";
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
    public string UploadInternImage1()
    {
        #region upload image
        string thumbImage = "";
        if (fuIndSamll.HasFile)
        {

            string fileExtension = Path.GetExtension(fuIndSamll.PostedFile.FileName.ToLower()), ImageGuid1 = "OfferImage" + "-Author".Replace(" ", "-").Replace(".", "");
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
    protected void btnDelete_Click(object sender, EventArgs e)
    {
        try
        {
            OfferImage offer = new OfferImage();
            offer.AddedBy = HttpContext.Current.Request.Cookies["hcb_ec_id"].Value;
            offer.AddedOn = TimeStamps.UTCTime();
            offer.AddedIp = CommonModel.IPAddress();
            offer.Status = "Delete";
            int result = OfferImage.DeleteOfferImage(conGV, offer);
            if (result > 0)
            {
                GetOfferImage();
                txtHyperLink.Text = "";
                lblStatus.Text = "Offer Image Deleted successfully.";
                lblStatus.Attributes.Add("class", "alert alert-success");
            }
            else
            {
                lblStatus.Text = "There is some problem now. Please try after some time";
                lblStatus.Attributes.Add("class", "alert alert-danger");
            }
        }
        catch(Exception ex)
        {
            lblStatus.Text = "There is some problem now. Please try after some time";
            lblStatus.Attributes.Add("class", "alert alert-danger");
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnDelete_Click", ex.Message);
        }
    }
}