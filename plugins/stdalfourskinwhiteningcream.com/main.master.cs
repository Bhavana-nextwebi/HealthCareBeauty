using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Net.Mail;
using System.Configuration;

public partial class main : System.Web.UI.MasterPage
{
    public class myUtility
    {
        public static int sendemail(string name, string mobile, string time)
        {
            try
            {
                MailMessage mail = new MailMessage();
                mail.To.Add(ConfigurationManager.AppSettings["ToMail"]);
                //mail.CC.Add("mpcDubai@gmail.com");

                mail.From = new MailAddress(ConfigurationManager.AppSettings["from"]);
                mail.Subject = "ST. DALFOUR BEAUTY WHITENING CREAM website mail";


                string Body = "Dear Sir/Madam," + "<br/>" + "<br/>" + name + " successfully registered his/her Query " + "<br/>" + "<br/>" + "<br/>" + "Regards:" + "<br/>" + "Mobile:" + mobile + "<br/>" + "Time :" + time + "<br/><br/><br/>" + "Webmaster" + "<br/><br/>" + "ST. DALFOUR BEAUTY WHITENING CREAM" + "<br/>" + "";

                mail.Body = Body;

                mail.IsBodyHtml = true;
                SmtpClient smtp = new SmtpClient();

                smtp.Host = ConfigurationManager.AppSettings["host"];
                smtp.Port = Convert.ToInt16(ConfigurationManager.AppSettings["port"]);

                smtp.EnableSsl = Convert.ToBoolean(ConfigurationManager.AppSettings["enableSsl"]);
                smtp.Send(mail);
                return 1;
            }
            catch (Exception es)
            {
                return 0;
            }
            return 2;
        }
    }
    protected void Page_Load(object sender, EventArgs e)
    {

    }

}