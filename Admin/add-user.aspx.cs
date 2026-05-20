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

public partial class Admin_add_user : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strThumbImage = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        btnSave.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnSave, null) + ";");
        if (!IsPostBack)
        {
            BindRoles();
            if (Request.QueryString["id"] != null)
            {
                GetUserDetails();
            }
        }
    }

    public void BindRoles()
    {
        try
        {
            List<UserRoles> comps = UserRoles.GetAllUserRoles(conGV);
            ddlRole.Items.Clear();
            if (comps.Count > 0)
            {
                ddlRole.DataSource = comps;
                ddlRole.DataValueField = "Id";
                ddlRole.DataTextField = "RoleName";
                ddlRole.DataBind();

            }
            ddlRole.Items.Insert(0, new ListItem("Select Role", "0"));
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetRoles", ex.Message);
        }
    }

    public void GetUserDetails()
    {
        try
        {
            List<CreateUser> comps = CreateUser.GetAllUser(conGV).Where(x => x.Id == Convert.ToInt32(Request.QueryString["id"])).ToList();
            if (comps.Count > 0)
            {
                btnSave.Text = "Update";
                txtName.Text = comps[0].UserName;
                txtContactNo.Text = comps[0].ContactNo;
                txtEmail.Text = comps[0].EmailId;
                txtPassword.Text = CommonModel.Decrypt(comps[0].Password);
                txtUserId.Text = comps[0].UserId;
                ddlRole.SelectedIndex = ddlRole.Items.IndexOf(ddlRole.Items.FindByValue(comps[0].UserRole));
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetCompliance", ex.Message);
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
                CreateUser ca = new CreateUser();
                if (btnSave.Text == "Update")
                {
                   
                    if (CreateUser.CheckAccess(conGV, pageName, "Edit", Request.Cookies["hcb_ec_id"].Value))
                    {

                        ca.UserName = txtName.Text;
                        ca.Id = Convert.ToInt32(Request.QueryString["id"]);
                        ca.ContactNo = txtContactNo.Text;
                        ca.UserRole = ddlRole.SelectedItem.Value;
                        ca.EmailId = txtEmail.Text;
                        ca.Password = CommonModel.Encrypt(txtPassword.Text);
                        ca.UserId = txtUserId.Text;
                        ca.AddedIP = CommonModel.IPAddress();
                        ca.AddedOn = TimeStamps.UTCTime();
                        ca.Status = "Active";
                        int result = CreateUser.UpdateUser(conGV, ca);
                        if (result > 0)
                        {
                            GetUserDetails();
                            lblStatus.Text = "Details Updated successfully.";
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
                        ca.UserGuid = Guid.NewGuid().ToString();
                        ca.UserRole = ddlRole.SelectedItem.Value;
                        ca.UserName = txtName.Text;
                        ca.ContactNo = txtContactNo.Text;
                        ca.EmailId = txtEmail.Text;
                        ca.Password = CommonModel.Encrypt(txtPassword.Text);
                        ca.UserId = txtUserId.Text;
                        ca.AddedIP = CommonModel.IPAddress();
                        ca.AddedOn = TimeStamps.UTCTime();
                        ca.Status = "Active";
                        int result = CreateUser.InsertUser(conGV, ca);
                        if (result > 0)
                        {
                            txtName.Text = txtContactNo.Text = txtEmail.Text = "";
                            txtPassword.Text = txtUserId.Text = "";
                            lblStatus.Text = "Details added successfully.";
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


}