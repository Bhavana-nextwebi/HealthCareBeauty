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

public partial class my_profile : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strThumbImage = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        btnSave.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnSave, null) + ";");
      
        if (!IsPostBack)
        { 
            GetProfileDetails(); 
        }
    }
    public void GetProfileDetails()
    {
        try
        {
            List<CreateUser> comps = CreateUser.GetAllUser(conGV).Where(x => x.UserGuid == Request.Cookies["hcb_ec_id"].Value).ToList();
            if (comps.Count > 0)
            {
                btnSave.Text = "Update";
                txtContactNo.Text = comps[0].ContactNo;
                txtEmail.Text = comps[0].EmailId;
                txtUserId.Text = comps[0].UserId;
                txtName.Text = comps[0].UserName; 
                txtUserId.ReadOnly = true; 
                ddlRole.SelectedIndex = ddlRole.Items.IndexOf(ddlRole.Items.FindByValue(comps[0].UserRole));
                ddlRole.Enabled = false;
                ddlRole.CssClass = "form-control mb-2 mr-sm-2";
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetProfileDetails", ex.Message);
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
                if (CreateUser.CheckAccess(conGV, pageName, "Edit", Request.Cookies["hcb_ec_id"].Value))
                {
                    CreateUser comp = new CreateUser();
                    comp.UserGuid = Request.Cookies["hcb_ec_id"].Value;
                    comp.ContactNo = txtContactNo.Text.Trim();
                    comp.EmailId = txtEmail.Text.Trim();
                    comp.UserName = txtName.Text.Trim();
                    comp.UserRole = ddlRole.SelectedItem.Text.Trim();
                    comp.ContactNo = txtContactNo.Text.Trim();
                    comp.UserId = txtUserId.Text.Trim();
                    comp.AddedIP = CommonModel.IPAddress();
                    comp.AddedOn = TimeStamps.UTCTime();
                    comp.Status = "Active";
                    int result = CreateUser.UpdateUserByUser(conGV, comp);
                    if (result > 0)
                    {
                        GetProfileDetails();
                        lblStatus.Text = "Profile Updated successfully.";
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
                    lblStatus.Text = "Access denied. Please contact to your administrator";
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