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

public partial class festival_timer : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strCategory = "", strUKey = "", strBannerImage="", strPickedColor="", strStripColor="", strTextColor="";
    public int strId = 0;
    protected void Page_Load(object sender, EventArgs e)
    {
        btnSave.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnSave, null) + ";");
        strPickedColor = "#c5c5c5";
        strStripColor = "#c5c5c5";
        strTextColor = "#c5c5c5";
        if (!IsPostBack)
        {
            GetOfferStrip();
        }
    }
    public void GetOfferStrip()
    {
        try
        {
            List<FestivalTimer> categories = FestivalTimer.GetAllOfferTimer(conGV).Where(x => x.Status == "Active").ToList();
            if (categories.Count > 0)
            {
                btnDelete.Visible = true;
                btnSave.Text = "Update";
                txtOfferText.Text= categories[0].OfferText.ToString();
                txtGradient.Text= categories[0].GradientColor.ToString();
                txtOfferDate.Text= categories[0].OfferExpiryDate.ToString();
                strPickedColor = categories[0].StripColor.ToString();
                strStripColor = categories[0].StripBackground.ToString();
                strTextColor = categories[0].StripAnimation.ToString();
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
            strId = FestivalTimer.GetLastOfferId(conGV);
            string pageName = Path.GetFileName(Request.Path);
            if (Page.IsValid)
            {
                FestivalTimer cat = new FestivalTimer();
                string col = Request.Form["color1"] == null ? "" : Request.Form["color1"];
                string col1 = Request.Form["color2"] == null ? "" : Request.Form["color2"];
                string col2 = Request.Form["color3"] == null ? "" : Request.Form["color3"];
                if (btnSave.Text == "Update")
                {
                    if (CreateUser.CheckAccess(conGV, pageName, "Edit", Request.Cookies["hcb_ec_id"].Value))
                    {
                        cat.Id = strId;
                        cat.OfferText = txtOfferText.Text;
                        cat.GradientColor = txtGradient.Text;
                        cat.OfferExpiryDate = txtOfferDate.Text;
                        cat.StripAnimation = col;
                        cat.StripBackground = col1;
                        cat.StripColor = col2;
                        cat.AddedBy = Request.Cookies["hcb_ec_id"].Value;
                        cat.AddedIp = CommonModel.IPAddress();
                        cat.AddedOn = TimeStamps.UTCTime();
                        cat.Status = "Active";
                        int result = FestivalTimer.UpdateOfferTimer(conGV, cat);
                        if (result > 0)
                        {
                            GetOfferStrip();
                            lblStatus.Text = "Timer Updated successfully.";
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
                        cat.OfferText = txtOfferText.Text;
                        cat.GradientColor = txtGradient.Text;
                        cat.OfferExpiryDate = txtOfferDate.Text;
                        cat.StripAnimation = col;
                        cat.StripBackground = col1;
                        cat.StripColor = col2;
                        cat.AddedBy = Request.Cookies["hcb_ec_id"].Value;
                        cat.AddedIp = CommonModel.IPAddress();
                        cat.AddedOn = TimeStamps.UTCTime();
                        cat.Status = "Active";
                        int result = FestivalTimer.InsertOfferTimer(conGV, cat);
                        if (result > 0)
                        {
                            GetOfferStrip();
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
    protected void btnDelete_Click(object sender, EventArgs e)
    {
        try
        {
            FestivalTimer offer = new FestivalTimer();
            offer.AddedBy = HttpContext.Current.Request.Cookies["hcb_ec_id"].Value;
            offer.AddedOn = TimeStamps.UTCTime();
            offer.AddedIp = CommonModel.IPAddress();
            offer.Status = "Delete";
            int result = FestivalTimer.DeleteOfferTimer(conGV,offer);
            if (result > 0)
            {
                txtOfferText.Text= txtGradient.Text= txtOfferDate.Text = "";
                GetOfferStrip();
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