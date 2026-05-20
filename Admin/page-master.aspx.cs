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

public partial class Admin_page_master : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strPage = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        btnSave.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnSave, null) + ";");
        GetAllPageMaster();
        if (!IsPostBack)
        {
            BindPageGroup();
            if (Request.QueryString["id"] != null)
            {
                GetPageMaster();
            }
        }
    }


    public void BindPageGroup()
    {
        try
        {
            List<PageGroup> pg = PageGroup.GetAllPageGroup(conGV);
            if (pg.Count > 0)
            {
                ddlGroup.DataSource = pg;
                ddlGroup.DataTextField = "GroupName";
                ddlGroup.DataValueField = "Id";
                ddlGroup.DataBind();
            }
            ddlGroup.Items.Insert(0, new ListItem("Select Group", ""));
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindPageGroup", ex.Message);
        }
    }


    public void GetPageMaster()
    {
        try
        {
            List<PageMaster> comps = PageMaster.GetAllPageMaster(conGV).Where(x => x.Id == Convert.ToInt32(Request.QueryString["id"])).ToList();
            if (comps.Count > 0)
            {
                btnSave.Text = "Update";
                txtName.Text = comps[0].PageName;
                txtDesc.Text = comps[0].PageDesc;
                txtLink.Text = comps[0].PageLink;
                txtIcon.Text = comps[0].Icon;
                ddlShow.SelectedIndex = ddlShow.Items.IndexOf(ddlShow.Items.FindByValue(comps[0].ShowInMenu));
                ddlGroup.SelectedIndex = ddlGroup.Items.IndexOf(ddlGroup.Items.FindByValue(comps[0].PageGroup));
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetPageMaster", ex.Message);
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
                PageMaster ca = new PageMaster();
                if (btnSave.Text == "Update")
                {
                    if (CreateUser.CheckAccess(conGV, pageName, "Edit", Request.Cookies["hcb_ec_id"].Value))
                    {

                        ca.Id = Convert.ToInt32(Request.QueryString["id"]);
                        ca.PageName = txtName.Text;
                        ca.PageLink = txtLink.Text;
                        ca.PageDesc = txtDesc.Text;
                        ca.Icon = txtIcon.Text.Replace("\"", "'").Trim();
                        ca.PageGroup = ddlGroup.SelectedItem.Value;
                        ca.ShowInMenu = ddlShow.SelectedItem.Value;
                        ca.UpdatedOn = TimeStamps.UTCTime();
                        ca.Status = "Active";
                        int result = PageMaster.UpdatePageMaster(conGV, ca);
                        if (result > 0)
                        {
                            GetAllPageMaster();
                            GetPageMaster();
                            lblStatus.Text = "Details Updated successfully.";
                            lblStatus.Attributes.Add("class", "alert alert-success");
                        }
                        else
                        {
                            lblStatus.Text = "There is some problem now. Please try after some time";
                            lblStatus.Attributes.Add("class", "alert alert-danger");
                        }
                    }
                }
                else
                {
                    if (CreateUser.CheckAccess(conGV, pageName, "Add", Request.Cookies["hcb_ec_id"].Value))
                    {
                        ca.Icon = txtIcon.Text.Replace("\"", "'").Trim();
                        ca.PageName = txtName.Text;
                        ca.PageLink = txtLink.Text;
                        ca.PageDesc = txtDesc.Text;
                        ca.ShowInMenu = ddlShow.SelectedItem.Value;
                        ca.PageGroup = ddlGroup.SelectedItem.Value;
                        ca.UpdatedOn = TimeStamps.UTCTime();
                        ca.Status = "Active";
                        int result = PageMaster.InsertPageMaster(conGV, ca);
                        if (result > 0)
                        {
                            GetAllPageMaster();
                            txtName.Text = txtDesc.Text = txtLink.Text = "";
                            ddlGroup.ClearSelection();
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


    public void GetAllPageMaster()
    {
        try
        {
            strPage = "";
            List<PageMaster> cas = PageMaster.GetAllPageMaster(conGV);
            int i = 0;
            foreach (PageMaster ca in cas)
            {
                string show = ca.ShowInMenu == "1" ? "Yes" : "No";
                strPage += @"<tr>
<td>" + (i + 1) + @"</td>   
<td>" + ca.GroupName + @"</td>
<td>" + show + @"</td>
<td>" + ca.PageName + @"</td>
<td>" + ca.PageLink + @"</td>
<td><a href='javascript:void();' class='bs-tooltip' data-id='" + ca.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title=''>" + ca.UpdatedOn + @"</a></td>  
                                                <td class='text-center'>
                                                    <a href='page-master.aspx?id=" + ca.Id + @"' class='bs-tooltip' data-id='" + ca.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Edit'>
                                                        <svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-edit'><path d='M11 4H4a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2v-7'></path><path d='M18.5 2.5a2.121 2.121 0 0 1 3 3L12 15l-4 1 1-4 9.5-9.5z'></path></svg></a>
                                                    <a href='javascript:void(0);' class='bs-tooltip deleteItem' data-id='" + ca.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Delete'>
                                                        <svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-trash-2'><polyline points='3 6 5 6 21 6'></polyline><path d='M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2'></path><line x1='10' y1='11' x2='10' y2='17'></line><line x1='14' y1='11' x2='14' y2='17'></line></svg></a>
                                                </td>
                                            </tr>";
                i++;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllGroup", ex.Message);
        }
    }

    [WebMethod(EnableSession = true)]
    public static string Delete(string id)
    {
        string x = "";
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            if (CreateUser.CheckAccess(conGV, "page-master.aspx", "Delete", HttpContext.Current.Request.Cookies["hcb_ec_id"].Value))
            {
                PageMaster cat = new PageMaster();
                cat.Id = Convert.ToInt32(id);
                cat.UpdatedOn = TimeStamps.UTCTime();
                int exec = PageMaster.DeletePageMaster(conGV, cat);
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

}