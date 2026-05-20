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

public partial class taxs : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strUserRoless = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        btnSave.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnSave, null) + ";");
        GetAllTaxes();
        if (!IsPostBack)
        {
            if (Request.QueryString["id"] != null)
            {
                GetTax();
            }
        }
    }


    public void GetTax()
    {
        try
        {
            List<Tax> comps = Tax.GetAllTaxes(conGV).Where(x => x.Id == Convert.ToInt32(Request.QueryString["id"])).ToList();
            if (comps.Count > 0)
            {
                btnSave.Text = "Update";
                txtCGST.Text = comps[0].CGST;
                txtSGST.Text = comps[0].SGST;
                txtIGST.Text = comps[0].IGST;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetTax", ex.Message);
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
                Tax ca = new Tax();
                if (btnSave.Text == "Update")
                {
                    if (CreateUser.CheckAccess(conGV, pageName, "Edit", Request.Cookies["hcb_ec_id"].Value))
                    {
                        ca.Id = Convert.ToInt32(Request.QueryString["id"]);
                        ca.CGST = txtCGST.Text;
                        ca.SGST = txtSGST.Text;
                        ca.IGST = txtIGST.Text;
                        ca.AddedBy = Request.Cookies["hcb_ec_id"].Value;
                        ca.AddedOn = TimeStamps.UTCTime();
                        ca.AddedIp = CommonModel.IPAddress();
                        ca.Status = "Active";
                        int result = Tax.UpdateTax(conGV, ca);
                        if (result > 0)
                        {
                            GetAllTaxes();
                            GetTax();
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
                        ca.CGST = txtCGST.Text;
                        ca.SGST = txtSGST.Text;
                        ca.IGST = txtIGST.Text;
                        ca.AddedBy = Request.Cookies["hcb_ec_id"].Value;
                        ca.AddedOn = TimeStamps.UTCTime();
                        ca.AddedIp = CommonModel.IPAddress();
                        ca.Status = "Active";
                        int result = Tax.InsertTax(conGV, ca);
                        if (result > 0)
                        {
                            txtCGST.Text =txtSGST.Text=txtIGST.Text= "";
                            GetAllTaxes();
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


    public void GetAllTaxes()
    {
        try
        {
            strUserRoless = "";
            List<Tax> cas = Tax.GetAllTaxes(conGV);
            int i = 0;
            foreach (Tax ca in cas)
            {
                strUserRoless += @"<tr>
                                                <td>" + (i + 1) + @"</td>  
<td>" + ca.CGST + @"</td>
<td>" + ca.SGST + @"</td>
<td>" + ca.IGST + @"</td>
<td>" + ca.AddedOn + @"</td>  
                                                <td class='text-center'>
                                                    <a href='taxs.aspx?id=" + ca.Id + @"' class='bs-tooltip' data-id='" + ca.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Edit'>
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
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllRoles", ex.Message);
        }
    }

    [WebMethod(EnableSession = true)]
    public static string Delete(string id)
    {
        string x = "";
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            if (CreateUser.CheckAccess(conGV, "taxs.aspx", "Delete", HttpContext.Current.Request.Cookies["hcb_ec_id"].Value))
            {
                Tax cat = new Tax();
                cat.Id = Convert.ToInt32(id);
                cat.AddedIp = CommonModel.IPAddress();
                cat.AddedOn = TimeStamps.UTCTime();
                cat.AddedBy = HttpContext.Current.Request.Cookies["hcb_ec_id"].Value;
                cat.Status = "Deleted";
                int exec = Tax.DeleteTax(conGV, cat);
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