using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Web;
using System.Web.Services;
public partial class add_about_healthcare : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    protected void Page_Load(object sender, EventArgs e)
    {
        btnSave.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnSave, null) + ";");
        if (!IsPostBack)
        {
            GetAllBannerImages();
        }
    }
    public void GetAllBannerImages()
    {
        try
        {
            List<AboutHealthcare> imagess = AboutHealthcare.GetAboutHealthcare(conGV);
            if (imagess.Count > 0)
            {
                txtAbout.Text = imagess[0].AboutHc;
                btnSave.Text = "Update";
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllImages", ex.Message);
        }
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            string page = Path.GetFileName(Request.Path);
            AboutHealthcare pd = new AboutHealthcare();
            pd.AboutHc = txtAbout.Text.Trim();
            pd.AddedBy = HttpContext.Current.Request.Cookies["hcb_ec_id"].Value;
            if (btnSave.Text == "Update")
            {
                if (CreateUser.CheckAccess(conGV, page, "Edit", pd.AddedBy))
                {
                    int exec = AboutHealthcare.UpdateAboutHealthcare(conGV, pd);
                    if (exec > 0)
                    {
                        lblStatus.Text = "About Healthcare updated successfully";
                        lblStatus.Attributes.Add("class", "alert alert-success");
                        GetAllBannerImages();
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
            else
            {
                if (CreateUser.CheckAccess(conGV, page, "Add", pd.AddedBy))
                {
                    int exec = AboutHealthcare.InsertAboutHealthcare(conGV, pd);
                    if (exec > 0)
                    {
                        lblStatus.Text = "About Healthcare added successfully";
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
}