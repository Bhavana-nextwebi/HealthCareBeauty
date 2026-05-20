<%@ WebHandler Language="C#" Class="upload_lead_docs" %>

using System;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Configuration;
using System.Linq;
using System.Collections.Generic;

public class upload_lead_docs : IHttpHandler
{

    public void ProcessRequest(HttpContext context)
    {
        SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ToString());
        string lid = context.Request["lid"];
        string tp = context.Request["tp"];
        string cmts = context.Request["cmts"];
        string email = context.Request["email"];
        string sts = context.Request["sts"];
        string recall = context.Request["recall"];
        string recallT = context.Request["recallT"];
        if (lid != "")
        {
            if (CreateUser.CheckAccess(conGV, "lead-timeline.aspx", "Add", HttpContext.Current.Request.Cookies["ecom_aid"].Value))
            {

                if (sts != "")
                {
                    Contact cd = Contact.GetSingleContactDetails(conGV, lid).FirstOrDefault();
                    Contact conN = new Contact();
                    conN.AddedBy = HttpContext.Current.Request.Cookies["ecom_aid"].Value;
                    conN.AddedIp = CommonModel.IPAddress();
                    conN.AddedOn = TimeStamps.UTCTime();
                    conN.Status = sts == "" ? cd.Status : sts;
                    conN.RecallDate = recall;
                    conN.RecallTime = recallT;
                    conN.Id = Convert.ToInt32(lid);
                    Contact.ChangeContactStatus(conGV, conN);
                }

                string uGuid = Guid.NewGuid().ToString();
                LeadTimeLine cu = new LeadTimeLine();
                cu.AddedBy = HttpContext.Current.Request.Cookies["ecom_aid"].Value;
                cu.Comments = cmts;
                cu.AddedIp = CommonModel.IPAddress();
                cu.LeadId = lid;
                cu.TimelineGuid = uGuid;
                cu.TimelineType = (sts == "Closed" || sts == "Not Closed") ? sts : tp;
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
                    }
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