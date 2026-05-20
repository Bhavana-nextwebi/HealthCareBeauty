using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_view_contact : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strContact = "", strUKey = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        GetAllContactRequest();

    }

    public void GetAllContactRequest()
    {
        try
        {
            strContact = "";
            List<Contact> contacts = Contact.GetAllContact(conGV).Where(x => x.Status != "Archived").ToList();
            if (ddlStatus.SelectedIndex > 0 && ddlSource.SelectedIndex < 1 && txtFrom.Text == "" && txtTo.Text == "")
            {
                contacts = Contact.GetAllContact(conGV).Where(x => x.Status == ddlStatus.SelectedItem.Value).ToList();
            }
            else if (ddlStatus.SelectedIndex < 1 && ddlSource.SelectedIndex > 0 && txtFrom.Text == "" && txtTo.Text == "")
            {
                contacts = Contact.GetAllContact(conGV).Where(x => x.ESource == ddlSource.SelectedItem.Value).ToList();
            }
            else if (ddlStatus.SelectedIndex < 1 && ddlSource.SelectedIndex < 1 && txtFrom.Text != "" && txtTo.Text != "")
            {
                contacts = Contact.GetAllContact(conGV).Where(x => x.AddedOn.Date >= Convert.ToDateTime(txtFrom.Text).Date && x.AddedOn.Date <= Convert.ToDateTime(txtTo.Text).Date).ToList();
            }
            else if (ddlStatus.SelectedIndex > 0 && ddlSource.SelectedIndex > 0 && txtFrom.Text != "" && txtTo.Text != "")
            {
                contacts = Contact.GetAllContact(conGV).Where(x => x.Status == ddlStatus.SelectedItem.Value && x.ESource == ddlSource.SelectedItem.Value && x.AddedOn.Date >= Convert.ToDateTime(txtFrom.Text).Date && x.AddedOn.Date <= Convert.ToDateTime(txtTo.Text).Date).ToList();
            }
            int i = 0;
            foreach (Contact con in contacts)
            {
                string sts = "";
                switch (con.Status)
                {
                    case "Pending":
                        sts = "<span class='shadow badge badge-warning'>Pending</span>";
                        break;
                    case "In Process":
                        sts = "<span class='shadow badge badge-primary'>In Process</span>";
                        break;
                    case "Closed":
                        sts = "<span class='shadow badge badge-success'>Closed</span>";
                        break;
                    case "Not Closed":
                        sts = "<span class='shadow badge badge-danger'>Not Closed</span>";
                        break;
                    default:
                        sts = "<span class='shadow badge badge-secondary'>Active</span>";
                        break;
                }

                //string dDif = "";
                //TimeSpan tts = (con.EnqiredOn - con.AddedOn);
                //if(tts.TotalDays < 1)
                //{
                //    dDif = "<span class='shadow badge badge-warning'>Pending</span>"; 
                //}
                //else if (tts.TotalDays > 2)
                //{
                //    dDif = "";
                //}
                //else if (tts.TotalDays > 1)
                //{
                //    dDif = "";
                //}

                string nm = con.UserName.Length > 15 ? con.UserName.Substring(0, 15) + "..." : con.UserName;
                strContact += @"<tr>
                                                <td>" + (i + 1) + @"</td>
<td><span class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='" + con.UserName + @"'>" + nm + @"</span></td>
<td>" + con.EmailId + @"</td>
<td>" + con.PhoneNo + @"</td> 
<td>" + sts + @"</td>

<td><span class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='" + con.SourcePage + @"'>" + (con.ESource == "" ? "---" : con.ESource) + @"</span></td> 
<td>" + (con.RecallDate == "" ? "---" : con.RecallDate) + @"-" + con.RecallTime + @" </td>
<td><span class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='" + con.EnquiredOn.ToString("dd MMM yyyy hh:mm tt") + @"'>" + con.AddedOn.ToString("dd MMM yyyy hh:mm tt") + @"<span></td>
<td class='text-center'> 
<a href='lead-timeline.aspx?id=" + con.Id + @"' class='bs-tooltip ' data-id='' data-toggle='tooltip' data-placement='top' title='' data-original-title='Lead Timeline'>
<svg xmlns='http://www.w3.org/2000/svg' width='18' height='18' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-eye'><path d='M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z'></path><circle cx='12' cy='12' r='3'></circle></svg></a>
<a href='add-lead.aspx?id=" + con.Id + @"' class='bs-tooltip ' data-id='' data-toggle='tooltip' data-placement='top' title='' data-original-title='View/Edit Lead'>
<svg xmlns='http://www.w3.org/2000/svg' width='18' height='18' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-edit'><path d='M11 4H4a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2v-7'></path><path d='M18.5 2.5a2.121 2.121 0 0 1 3 3L12 15l-4 1 1-4 9.5-9.5z'></path></svg></a>
<a href='javascript:void(0);' class='bs-tooltip deleteItem warning confirm' data-id='" + con.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Delete'>
<svg xmlns='http://www.w3.org/2000/svg' width='18' height='18' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-trash-2'><polyline points='3 6 5 6 21 6'></polyline><path d='M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2'></path><line x1='10' y1='11' x2='10' y2='17'></line><line x1='14' y1='11' x2='14' y2='17'></line></svg></a>
<a href='javascript:void(0);' class='bs-tooltip archiveItem warning confirm' data-id='" + con.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Archive Lead'>
<svg xmlns='http://www.w3.org/2000/svg' width='18' height='18' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-folder-minus'><path d='M22 19a2 2 0 0 1-2 2H4a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h5l2 3h9a2 2 0 0 1 2 2z'></path><line x1='9' y1='14' x2='15' y2='14'></line></svg></a>
</td>
</tr>";
                i++;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllContactRequest", ex.Message);
        }
    }


    [WebMethod(EnableSession = true)]
    public static string Delete(string id)
    {
        string x = "";
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            if (CreateUser.CheckAccess(conGV, "contact-request.aspx", "Delete", HttpContext.Current.Request.Cookies["hcb_ec_id"].Value))
            {
                Contact cat = new Contact();
                cat.Id = Convert.ToInt32(id);
                cat.AddedOn = TimeStamps.UTCTime();
                cat.AddedIp = CommonModel.IPAddress();
                cat.Status = "Deleted";
                int exec = Contact.DeleteContactOrArchive(conGV, cat);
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
            x = ex.Message;
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "Delete", ex.Message);
        }
        return x;
    }

    [WebMethod(EnableSession = true)]
    public static string Archive(string id)
    {
        string x = "";
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            if (CreateUser.CheckAccess(conGV, "contact-request.aspx", "Delete", HttpContext.Current.Request.Cookies["hcb_ec_id"].Value))
            {
                Contact cat = new Contact();
                cat.Id = Convert.ToInt32(id);
                cat.AddedOn = TimeStamps.UTCTime();
                cat.AddedIp = CommonModel.IPAddress();
                cat.Status = "Archived";
                int exec = Contact.DeleteContactOrArchive(conGV, cat);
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
            x = ex.Message;
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "Archive", ex.Message);
        }
        return x;
    }
}