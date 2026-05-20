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

public partial class Admin_add_seller : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strColors = "", strThumbImage = "", strSellerImage = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        btnSave.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnSave, null) + ";");
        if (!IsPostBack)
        {
            txtCode.Text = "HCBSLR" + HCBSeller.GetSellerMax(conGV);

            if (Request.QueryString["id"] != null)
            {
                GetHCBSellerDetails();
            }

        }
    }

    public void GetHCBSellerDetails()
    {
        try
        {
            HCBSeller seller = HCBSeller.GetHCBSellerDetails(conGV, Request.QueryString["id"]).FirstOrDefault();
            if (seller != null)
            {
                btnSave.Text = "Update";
                txtArea.Text = seller.HouseNo;
                txtBusiness.Text = seller.SellerBusinessName;
                txtCity.Text = seller.City;
                txtCode.Text = seller.SellerCode;
                txtCountry.Text = seller.Country;
                txtEmail.Text = seller.EmailAddress;
                txtMessage.Text = seller.AboutSeller;
                txtName.Text = seller.ContactPersonName;
                txtPhone.Text = seller.Mobile;
                txtPincode.Text = seller.Pincode;
                txtStreet.Text = seller.Street;
                txtUserId.Text = seller.SellerUserId;
                txtPassword.Text = seller.Pwd == "" ? "" : CommonModel.Decrypt(seller.Pwd);
                if (seller.SellerPhoto.Trim() != "")
                {
                    strSellerImage = "<img src='/" + seller.SellerPhoto.Trim() + "' style='max-height:50px;' />";
                    lblThumb.Text = seller.SellerPhoto.Trim();
                }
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
            string pageName = Path.GetFileName(Request.Path);
            if (Page.IsValid)
            {
                string maxCode = HCBSeller.GetSellerMax(conGV);
                HCBSeller seller = new HCBSeller();
                seller.AboutSeller = txtMessage.Text.Trim();
                seller.AddedBy = Request.Cookies["hcb_ec_id"].Value;
                seller.AddedIp = CommonModel.IPAddress();
                seller.AddedOn = TimeStamps.UTCTime();
                seller.City = txtCity.Text.Trim();
                seller.ContactPersonName = txtName.Text.Trim();
                seller.Country = txtCountry.Text.Trim();
                seller.SellerUserId = txtUserId.Text.Trim();
                seller.Pwd = txtPassword.Text == "" ? "" : CommonModel.Encrypt(txtPassword.Text.Trim());
                seller.EmailAddress = txtEmail.Text.Trim();
                seller.HouseNo = txtArea.Text.Trim();
                seller.Mobile = txtPhone.Text.Trim();
                seller.Pincode = txtPincode.Text.Trim();
                seller.SellerBusinessName = txtBusiness.Text.Trim();
                seller.SellerCode = "HCBSLR" + HCBSeller.GetSellerMax(conGV);
                seller.SellerCodeMax = HCBSeller.GetSellerMax(conGV);
                seller.SellerGuid = Guid.NewGuid().ToString();
                seller.Status = "Active";
                seller.Street = txtStreet.Text.Trim();
                seller.UpdatedOn = TimeStamps.UTCTime();
                seller.PassKey = Guid.NewGuid().ToString();
                seller.PassKeyOn = TimeStamps.UTCTime().ToString();
                seller.PassKeyIp = CommonModel.IPAddress();
                if (btnSave.Text == "Update")
                {

                    if (CreateUser.CheckAccess(conGV, pageName, "Edit", Request.Cookies["hcb_ec_id"].Value))
                    {

                        seller.Id = Convert.ToInt32(Request.QueryString["id"]);
                        string ind1 = UploadSellerImage();
                        if (ind1 == "Format")
                        {
                            lblStatus.Text = "Invalid image format. .png, .jpeg, .jpg, .gif formats are required";
                            lblStatus.Attributes.Add("class", "alert alert-danger");
                            return;
                        }
                        seller.SellerPhoto = ind1;
                        int result = HCBSeller.UpdateHCBSeller(conGV, seller);
                        if (result > 0)
                        {
                            GetHCBSellerDetails();
                            lblStatus.Text = "Lead Updated successfully.";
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
                        lblStatus.Text = "Acceess denied. Contact to your administrator";
                        lblStatus.Attributes.Add("class", "alert alert-danger");
                    }
                }
                else
                {
                    if (CreateUser.CheckAccess(conGV, pageName, "Add", Request.Cookies["hcb_ec_id"].Value))
                    {
                        string ind1 = UploadSellerImage();
                        if (ind1 == "Format")
                        {
                            lblStatus.Text = "Invalid image format. .png, .jpeg, .jpg, .gif formats are required";
                            lblStatus.Attributes.Add("class", "alert alert-danger");
                            return;
                        }
                        seller.SellerPhoto = ind1;

                        int result = HCBSeller.InsertHCBSeller(conGV, seller);
                        if (result > 0)
                        {
                            txtPhone.Text = txtName.Text = txtEmail.Text = txtArea.Text = txtMessage.Text = txtCity.Text = "";
                            txtBusiness.Text = txtCode.Text = txtCountry.Text = txtStreet.Text = txtPhone.Text = "";
                            txtCode.Text = "HCBSLR" + HCBSeller.GetSellerMax(conGV);
                            lblStatus.Text = "Seller added successfully.";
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
                        lblStatus.Text = "Acceess denied. Contact to your administrator";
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

    public string UploadSellerImage()
    {
        #region upload image
        string thumbImage = "";
        if (fuIndSamll.HasFile)
        {
            Random rnd = new Random();
            int nnn = rnd.Next(10000, 99999);
            string fileExtension = Path.GetExtension(fuIndSamll.PostedFile.FileName.ToLower()), ImageGuid1 = txtName.Text.Replace(" ", "-").Replace(".", "") + "_seller_" + nnn;
            string iconPath = Server.MapPath(".") + "\\../UploadImages\\" + ImageGuid1 + "" + fileExtension;
            if ((fileExtension == ".jpg" || fileExtension == ".jpeg" || fileExtension == ".png" || fileExtension == ".gif" || fileExtension == ".webp"))
            {
                try
                {
                    if (File.Exists(Server.MapPath("~/" + Convert.ToString(lblThumb.Text))))
                    {
                        File.Delete(Server.MapPath("~/" + Convert.ToString(lblThumb.Text)));
                    }
                }
                catch (Exception eeex)
                {

                }
                if (fileExtension == ".png")
                {
                    System.Drawing.Bitmap bmpPostedImageBig = new System.Drawing.Bitmap(fuIndSamll.PostedFile.InputStream);
                    System.Drawing.Image objImagesmallBig = CommonModel.ScaleImageBig(bmpPostedImageBig, bmpPostedImageBig.Height, bmpPostedImageBig.Width);
                    CommonModel.SavePng(iconPath, objImagesmallBig, 80);
                }
                else if (fileExtension == ".webp")
                {
                    fuIndSamll.SaveAs(iconPath);
                }
                else
                {
                    System.Drawing.Bitmap bmpPostedImageBig = new System.Drawing.Bitmap(fuIndSamll.PostedFile.InputStream);
                    System.Drawing.Image objImagesmallBig = CommonModel.ScaleImageBig(bmpPostedImageBig, bmpPostedImageBig.Height, bmpPostedImageBig.Width);
                    CommonModel.SaveJpeg(iconPath, objImagesmallBig, 80);

                }

                thumbImage = "UploadImages/" + ImageGuid1 + "" + fileExtension;
            }
            else
            {
                return "Format";
            }
        }
        else
        {
            thumbImage = lblThumb.Text;
        }
        #endregion
        return thumbImage;
    }
}