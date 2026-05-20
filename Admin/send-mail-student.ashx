<%@ WebHandler Language="C#" Class="send_mail_student" %>

using System;
using System.Web;
using System.Data;
using System.Linq;
using System.Data.SqlClient;
using System.IO;
using System.Configuration;
using System.Collections.Generic;

public class send_mail_student : IHttpHandler
{

    public void ProcessRequest(HttpContext context)
    {
        SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ToString());
        string lid = context.Request["lid"];
        string cmts = context.Request["cmts"];  
        if (lid != "")
        {
            if (CreateUser.CheckAccess(conGV, "lead-timeline.aspx", "Add", HttpContext.Current.Request.Cookies["ecom_aid"].Value))
            {

                List<string> lst = new List<string>();
                Contact contact = Contact.GetSingleContactDetails(conGV, lid).FirstOrDefault(); 
                string uGuid = Guid.NewGuid().ToString();
                LeadTimeLine cu = new LeadTimeLine();
                cu.AddedBy = HttpContext.Current.Request.Cookies["ecom_aid"].Value;
                cu.Comments = cmts;
                cu.AddedIp = CommonModel.IPAddress();
                cu.LeadId = lid;
                cu.TimelineGuid = uGuid;
                cu.TimelineType = "Email";
                cu.Status = "Active";
                cu.AddedOn = TimeStamps.UTCTime();
                int x = LeadTimeLine.InsertLeadTimeLine(conGV, cu);
                if (context.Request.Files.Count > 0)
                {

                    HttpFileCollection files = context.Request.Files;
                    for (int i = 0; i < files.Count; i++)
                    {
                        HttpPostedFile file = files[i];
                        string fileExtension = Path.GetExtension(file.FileName.ToLower()), ImageGuid1 = Guid.NewGuid().ToString();
                        string iconPath = context.Server.MapPath(".") + "\\./UploadDocs\\" + ImageGuid1 + "_file" + fileExtension;
                        file.SaveAs(iconPath);
                        string bImage = "UploadDocs/" + ImageGuid1 + "_file" + fileExtension;
                        LeadDocs cds = new LeadDocs();
                        cds.LeadId = lid;
                        cds.TimelineId = uGuid;
                        cds.Docs = bImage;
                        int y = LeadDocs.InsertLeadDocs(conGV, cds);
                        lst.Add(bImage);
                    }
                    Emails.SendMailToLeadUser(lst, cmts, contact.UserName, contact.EmailId);
                }
                else
                {
                    Emails.SendMailToLeadUser(lst, cmts, contact.UserName, contact.EmailId);
                }
                if (x > 0)
                {
                    context.Response.ContentType = "text/plain";
                    context.Response.Write("Success|" + x);
                }
                else
                {
                    context.Response.ContentType = "text/plain";
                    context.Response.Write("Error|");
                }
            }
        }
    }

    public bool IsReusable
    {
        get
        {
            return false;
        }
    }

}