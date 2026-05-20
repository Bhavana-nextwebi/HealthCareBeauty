using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_lead_timeline : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strUserName = "", strLeadUpdate = "", strCity = "", strPhone = "", strEmail = "", strMessage = "", strSource = "", strStatus = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        GetLeadDetails();
        GetAllUpdates();
    }

    public void GetLeadDetails()
    {
        try
        {
            Contact contact = Contact.GetSingleContactDetails(conGV, Request.QueryString["id"]).FirstOrDefault();
            if (contact != null)
            {
                strUserName = contact.UserName;
                strCity = contact.City;
                strPhone = contact.PhoneNo;
                strEmail = contact.EmailId;
                strMessage = contact.Comments;
                strSource = contact.ESource;
                string sts = "";
                switch (contact.Status)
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

                strStatus = sts;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetLeadDetails", ex.Message);
        }
    }

    public void GetAllUpdates()
    {
        try
        {
            Contact cd = Contact.GetSingleContactDetails(conGV, Request.QueryString["id"]).FirstOrDefault();
            if (cd != null)
            {
                List<LeadTimeLine> cu = LeadTimeLine.GetAllLeadTimeLine(conGV, cd.Id.ToString()).OrderByDescending(x => x.Id).ToList();
                for (int i = 0; i < cu.Count; i++)
                {
                    string tps = "", tps1 = "", docs = "";

                    switch (cu[i].TimelineType)
                    {
                        case "Comment":
                            tps = @"<div class='t-dot' data-original-title='' title=''>
                                        <div class='t-primary'>
                                            <svg xmlns='http://www.w3.org/2000/svg' width='24' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-check'>
                                                <polyline points='20 6 9 17 4 12'></polyline></svg>
                                        </div>
                                    </div>";
                            break;
                        case "Upload":
                            tps = @"<div class='t-dot' data-original-title='' title=''>
                                        <div class='t-success'>
                                            <svg xmlns='http://www.w3.org/2000/svg' width='24' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-file'>
                                                <path d='M13 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V9z'></path><polyline points='13 2 13 9 20 9'></polyline></svg>
                                        </div>
                                    </div>";
                            docs = "<div class='badge badge-primary viewDocs' style='cursor:pointer;' data-toggle='modal' data-target='#exampleModalCenter2' class='btn btn-primary' data-id='" + cu[i].TimelineGuid + @"' >Documets</div>";
                            break;
                        case "Email":
                            tps = @"<div class='t-dot' data-original-title='' title=''>
                                        <div class='t-warning'>
                                            <svg xmlns='http://www.w3.org/2000/svg' width='24' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-mail'><path d='M4 4h16c1.1 0 2 .9 2 2v12c0 1.1-.9 2-2 2H4c-1.1 0-2-.9-2-2V6c0-1.1.9-2 2-2z'></path><polyline points='22,6 12,13 2,6'></polyline></svg>
                                        </div>
                                    </div>";
                            docs = "<div class='badge badge-primary viewDocs' style='cursor:pointer;' data-toggle='modal' data-target='#exampleModalCenter2' class='btn btn-primary' data-id='" + cu[i].TimelineGuid + @"' >Documets</div>";
                            break;
                        case "Not Closed":
                            tps = @"<div class='t-dot' data-original-title='' title=''>
                                        <div class='t-danger'>
                                            <svg xmlns='http://www.w3.org/2000/svg' width='24' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-x'><line x1='18' y1='6' x2='6' y2='18'></line><line x1='6' y1='6' x2='18' y2='18'></line></svg>
                                        </div>
                                    </div>";
                            break;
                        case "Closed":
                            tps = @"<div class='t-dot' data-original-title='' title=''>
                                        <div class='t-success'>
                                            <svg xmlns='http://www.w3.org/2000/svg' width='24' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-check'>
                                                <polyline points='20 6 9 17 4 12'></polyline></svg>
                                        </div>
                                    </div>";
                            break;
                    }

                    switch (cu[i].TimelineType)
                    {
                        case "Comment":
                            tps1 = @"Log Updated" + " <span class='updatedby'>By " + cu[i].AddedBy + " on " + cu[i].AddedOn.ToString("dd MMMM, yyyy hh:mm tt") + "</span>";
                            break; 
                        case "Upload":
                            tps1 = @"Log With Documents" + " <span class='updatedby'>By " + cu[i].AddedBy + " on " + cu[i].AddedOn.ToString("dd MMMM, yyyy hh:mm tt") + "</span>";
                            break;
                        case "Email":
                            tps1 = @"Emailed to Cutomer" + " <span class='updatedby'>By " + cu[i].AddedBy + " on " + cu[i].AddedOn.ToString("dd MMMM, yyyy hh:mm tt") + "</span>";
                            break;
                        case "Not Closed":
                            tps1 = @"Lead Not Closed" + " <span class='updatedby'>By " + cu[i].AddedBy + " on " + cu[i].AddedOn.ToString("dd MMMM, yyyy hh:mm tt") + "</span>";
                            break;
                        case "Closed":
                            tps1 = @"Lead Closed" + " <span class='updatedby'>By " + cu[i].AddedBy + " on " + cu[i].AddedOn.ToString("dd MMMM, yyyy hh:mm tt") + "</span>";
                            break;
                    }


                    strLeadUpdate += @"<div class='item-timeline timeline-new'>
                                    " + tps + @"<div class='t-content'>
                                        <div class='t-uppercontent'>
                                            <h5>" + tps1 + @"</h5> 
                                        </div>
                                        " + cu[i].Comments + @"
                                        <div class='tags'> " + docs + @" 
                                            
<div class='badge badge-danger deleteUpdate' data-id='" + cu[i].Id + @"' style='cursor:pointer;'>Delete</div>
                                        </div>
                                    </div>
                                </div>";
                }

                if (cu.Count < 1)
                {
                    strLeadUpdate += @"There is no update now. Please click <a data-toggle='modal' data-target='#exampleModalCenter' style='color:blue;font-weight:700;cursor:pointer;'>here</a> to add updates";
                }


            }

        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllUpdates", ex.Message);
        }
    }

    [WebMethod(EnableSession = true)]
    public static string DeleteDocs(string id)
    {
        string x = "";
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            if (CreateUser.CheckAccess(conGV, "lead-timeline.aspx", "Delete", HttpContext.Current.Request.Cookies["ecom_aid"].Value))
            {
                int exec = LeadDocs.DeleteLeadDoc(conGV, id);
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
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteDocs", ex.Message);
        }
        return x;
    }

    [WebMethod(EnableSession = true)]
    public static string DeleteUpdates(string id)
    {
        string x = "";
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            if (CreateUser.CheckAccess(conGV, "lead-timeline.aspx", "Delete", HttpContext.Current.Request.Cookies["ecom_aid"].Value))
            {
                LeadTimeLine cat = new LeadTimeLine();
                cat.Id = Convert.ToInt32(id);
                cat.AddedOn = TimeStamps.UTCTime();
                cat.AddedIp = CommonModel.IPAddress();
                cat.Status = "Deleted";
                int exec = LeadTimeLine.DeleteLeadUpdate(conGV, cat);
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
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteUpdates", ex.Message);
        }
        return x;
    }

    [WebMethod(EnableSession = true)]
    public static string CloseLead(string id)
    {
        string x = "";
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            if (CreateUser.CheckAccess(conGV, "lead-timeline.aspx", "Edit", HttpContext.Current.Request.Cookies["ecom_aid"].Value))
            {
                Contact cat = new Contact();
                cat.Id = Convert.ToInt32(id);
                cat.AddedOn = TimeStamps.UTCTime();
                cat.Status = "Closed";
                cat.RecallDate = "";
                cat.AddedBy = HttpContext.Current.Request.Cookies["ecom_aid"].Value;
                cat.AddedIp = CommonModel.IPAddress(); 
                int exec = Contact.ChangeContactStatus(conGV, cat);
                if (exec > 0)
                {
                    string cmts = "Lead closed";
                    string tp = "Closed";

                    string uGuid = Guid.NewGuid().ToString();
                    LeadTimeLine cu = new LeadTimeLine();
                    List<string> lst = new List<string>();
                    cu.AddedBy = HttpContext.Current.Request.Cookies["ecom_aid"].Value;
                    cu.Comments = cmts;
                    cu.TimelineType = tp;
                    cu.LeadId = id;
                    cu.TimelineGuid = uGuid;
                    cu.Status = "Active";
                    cu.AddedOn = TimeStamps.UTCTime();
                    cu.AddedIp = CommonModel.IPAddress();
                    int xl = LeadTimeLine.InsertLeadTimeLine(conGV, cu);
                    if (xl > 0)
                    {
                        x = "Success";
                    }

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

    [WebMethod(EnableSession = true)]
    public static List<LeadDocs> ViewDocs(string id, string lid)
    {
        List<LeadDocs> x = new List<LeadDocs>();
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            x = LeadDocs.GetAllLeadDocs(conGV, lid, id);
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteP", ex.Message);
        }
        return x;
    }




}