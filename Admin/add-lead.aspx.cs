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

public partial class Admin_add_leads : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strColors = "", strThumbImage = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        btnSave.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnSave, null) + ";");
        if (!IsPostBack)
        {
            if (Request.QueryString["id"] != null)
            {
                GetLeadDetails();
            }

        }
    } 

    public void GetLeadDetails()
    {
        try
        {
            Contact contact = Contact.GetSingleContactDetails(conGV, Request.QueryString["id"]).FirstOrDefault();
            if (contact != null)
            {
                btnSave.Text = "Update";
                txtName.Text = contact.UserName;
                txtCity.Text = contact.City;
                txtRecall.Text = contact.RecallDate;
                txtPhone.Text = contact.PhoneNo;
                txtEmail.Text = contact.EmailId;
                txtMessage.Text = contact.Comments;
                ddlSource.SelectedIndex = ddlSource.Items.IndexOf(ddlSource.Items.FindByText(contact.ESource));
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
                Contact contact = new Contact();
                if (btnSave.Text == "Update")
                {

                    if (CreateUser.CheckAccess(conGV, pageName, "Edit", Request.Cookies["hcb_ec_id"].Value))
                    {

                        contact.Id = Convert.ToInt32(Request.QueryString["id"]);
                        contact.AddedOn = TimeStamps.UTCTime();
                        contact.City = txtCity.Text.Trim();
                        contact.UserName = txtName.Text.Trim();
                        contact.Area = txtArea.Text.Trim();
                        contact.EmailId = txtEmail.Text.Trim();
                        contact.PhoneNo = txtPhone.Text.Trim();
                        contact.RecallDate = txtRecall.Text.Trim();
                        contact.FollowedBy = ddlFollowedBy.SelectedItem.Value;
                        contact.Comments = txtMessage.Text.Trim();
                        contact.RecallTime = txtTime.Text.Trim();
                        contact.Country = txtCountry.Text.Trim();
                        contact.ESource = ddlSource.SelectedIndex > 0 ? ddlSource.SelectedItem.Value : "";
                        int result = Contact.UpdateContact(conGV, contact);
                        if (result > 0)
                        {
                            GetLeadDetails();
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
                        contact.AddedIp = CommonModel.IPAddress();
                        contact.AddedOn = TimeStamps.UTCTime();
                        contact.City = txtCity.Text;
                        contact.UserName = txtName.Text;
                        contact.EmailId = txtEmail.Text.Trim();
                        contact.PhoneNo = txtPhone.Text.Trim();
                        contact.Comments = txtMessage.Text.Trim();
                        contact.SourcePage = Request.Url.ToString();
                        contact.Subjects = "";
                        contact.Area = txtArea.Text.Trim();
                        contact.RecallTime = txtTime.Text.Trim();
                        contact.Country = txtCountry.Text.Trim();
                        contact.FollowedBy = ddlFollowedBy.SelectedItem.Value;
                        contact.RecallDate = txtRecall.Text.Trim();
                        contact.AddedBy = Request.Cookies["hcb_ec_id"].Value;
                        contact.ESource = ddlSource.SelectedIndex > 0 ? ddlSource.SelectedItem.Value : "";
                        contact.Status = "Pending";
                        int result = Contact.InsertContactAdmin(conGV, contact);
                        if (result > 0)
                        { 
                            txtPhone.Text = txtName.Text = txtEmail.Text=txtTime.Text = txtMessage.Text = txtCity.Text = "";
                            ddlSource.ClearSelection();
                            lblStatus.Text = "Lead added successfully.";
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


}