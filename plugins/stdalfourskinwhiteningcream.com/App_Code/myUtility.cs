using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Net.Mail;
using System.Web.Mail;
using System.Configuration;

public class myUtility
{

    public static int SendEmail(string name, string city, string mobile, string message)
    {
        try
        {
           // const string SERVER = "dedrelay.secureserver.net";
            System.Web.Mail.MailMessage oMail = new System.Web.Mail.MailMessage();
            oMail.From = ConfigurationManager.AppSettings["from"];
            oMail.To = ConfigurationManager.AppSettings["ToMail"];
            //oMail.Cc = "shashi@nextwebi.in";
            oMail.Subject = "Stdalfourskinwhiteningcream.com Website mail";
            string Body = "Dear Sir/Madam," + "<br/>" + "<br/>" + name + " successfully registered his/her Query " + "<br/>" + "<br/>" + "<br/>" + "Regards:" + "<br/>" + "Name:" + name + "<br/>" + "<br/>" + "City:" + city + "<br/>" + "<br/>" + "Mobile:" + mobile + "<br/> <br/>" + "Message : " + message + "<br/><br/><br/>" + "<br/>" + "";
            oMail.BodyFormat = MailFormat.Html;// enumeration
            oMail.Priority = System.Web.Mail.MailPriority.High;// enumeration
            oMail.Body = Body + "Sent at: " + DateTime.Now;
            SmtpMail.SmtpServer = ConfigurationManager.AppSettings["host"];
            SmtpMail.Send(oMail);
            oMail = null;
            return 1;// free up resources
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", "alert('your query has been posted successfuly.. we will get back to you soon. Thank You!');window.location='" + Request.RawUrl + "';", true);
        }
        catch (Exception ex)
        {
            return 0;
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", "alert('There is some problem please try after some time. Thank You!');window.location='" + Request.RawUrl + "';", true);
        }
    }

    
}