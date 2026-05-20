using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using System.Web;

/// <summary>
/// Summary description for CommonClass
/// </summary>
public class CommonClass
{
    public CommonClass()
    {
        //
        // TODO: Add constructor logic here
        //
    }


    /// <summary>
    /// Return Time in IST
    /// </summary>
    /// <returns></returns>
    public static DateTime ISTINIDAtime()
    {
        DateTime localTime;
        DateTime utcTime = DateTime.UtcNow;

        TimeZoneInfo tzi = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
        localTime = TimeZoneInfo.ConvertTimeFromUtc(utcTime, tzi); // convert from utc to local
        return localTime;
    }

    /// <summary>
    /// Retrieve user's ip address
    /// </summary>
    /// <returns>User IP</returns>
    public static string IPAddress()
    {
        string ipadd = "";
        try
        {
            String ip = HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
            if (string.IsNullOrEmpty(ip))
            {
                ip = HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];
            }
            ipadd = ip;
        }
        catch (Exception ex)
        {

        }
        return ipadd;
    }

    public static System.Drawing.Image ScaleImageSmall(System.Drawing.Image image, int height, int width)
    {
        var newWidth = width;
        var newHeight = height;
        var newImage = new Bitmap(newWidth, newHeight);
        using (var g = Graphics.FromImage(newImage))
        {
            g.DrawImage(image, 0, 0, newWidth, newHeight);
        }
        return newImage;
    }

    public static System.Drawing.Image ScaleImageBig(System.Drawing.Image image, int height, int width)
    {
        var newImage = new Bitmap(width, height);
        using (var g = Graphics.FromImage(newImage))
        {
            g.DrawImage(image, 0, 0, width, height);
        }
        return newImage;
    }

    public static void SaveJpeg(string path, System.Drawing.Image img, int quality)
    {
        if (quality < 0 || quality > 100)
            throw new ArgumentOutOfRangeException("quality must be between 0 and 100.");

        // Encoder parameter for image quality 
        EncoderParameter qualityParam = new EncoderParameter(Encoder.Quality, quality);
        // JPEG image codec 
        ImageCodecInfo jpegCodec = GetEncoderInfo("image/jpeg");
        EncoderParameters encoderParams = new EncoderParameters(1);
        encoderParams.Param[0] = qualityParam;

        //img.Width = 800;
        img.Save(path, jpegCodec, encoderParams);
    }

    private static ImageCodecInfo GetEncoderInfo(string mimeType)
    {
        // Get image codecs for all image formats 
        ImageCodecInfo[] codecs = ImageCodecInfo.GetImageEncoders();

        // Find the correct image codec 
        for (int i = 0; i < codecs.Length; i++)
            if (codecs[i].MimeType == mimeType)
                return codecs[i];

        return null;
    }

    //public static List<CartDetails> GetCartFromDB()
    //{
    //    List<CartDetails> cart = new List<CartDetails>();
    //    try
    //    {
    //        SqlConnection conridgear = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    //        string uid = HttpContext.Current.Request.Cookies["hc_v"].Value;

    //        DataTable dt = new DataTable();
    //        SqlCommand cmd = new SqlCommand("Select c.*, p.Price as HPrice from HealthCart as c inner join Add_Products p on p.Id = c.ProductId where c.UserId = @UserGuid", conridgear);
    //        cmd.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = uid;
    //        SqlDataAdapter da = new SqlDataAdapter(cmd);
    //        da.Fill(dt);
    //        if (dt.Rows.Count > 0)
    //        {
    //            foreach (DataRow dr in dt.Rows)
    //            {
    //                CartDetails product = new CartDetails();
    //                product.Id = Convert.ToString(dr["Id"]);
    //                product.UserId = Convert.ToString(dr["UserId"]);
    //                product.ProductId = Convert.ToString(dr["ProductId"]);
    //                product.ProductUrl = seourl(Convert.ToString(dr["Category"])) + "/" + seourl(Convert.ToString(dr["ProductName"]));
    //                product.ProImage = Convert.ToString(dr["ProImage"]);
    //                product.ProductName = Convert.ToString(dr["ProductName"]);
    //                product.Delivery = Convert.ToString(dr["Delivery"]);
    //                product.ProductCode = Convert.ToString(dr["ProductCode"]);
    //                product.Price = Convert.ToString(dr["HPrice"]);
    //                product.Category = Convert.ToString(dr["Category"]);
    //                product.Qty = Convert.ToString(dr["Qty"]);
    //                product.AddedIp = Convert.ToString(dr["AddedIp"]);
    //                product.AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"]));
    //                cart.Add(product);
    //            }
    //        }
    //    }
    //    catch (Exception ex)
    //    {

    //    }
    //    return cart;
    //}

    //public static void RemoveAllItemsFromCart()
    //{
    //    try
    //    {
    //        string uid = HttpContext.Current.Request.Cookies["hc_v"].Value;
    //        SqlConnection conridgear = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    //        SqlCommand cmd = new SqlCommand("Delete From CartDetails Where UserId=@UserId", conridgear);
    //        cmd.Parameters.AddWithValue("@UserId", SqlDbType.NVarChar).Value = uid;
    //        conridgear.Open();
    //        int res = cmd.ExecuteNonQuery();
    //        conridgear.Close();
    //    }
    //    catch (Exception ex)
    //    {

    //    }
    //}

    public static string SendOrderSuccessFull(string name, string strMobileno, string orderid)
    {
        string strResponseResult = string.Empty;
        string strStreemResponse = string.Empty;
        string strStreemResponse2 = string.Empty;
        try
        {
            HttpWebRequest myHttpWebRequest = null;
            HttpWebResponse myHttpWebResponse = null;
            StreamReader strStreemReader = null;
            myHttpWebRequest = (HttpWebRequest)HttpWebRequest.Create(@"http://sms.ciphertrivia.com//api/web2sms.php?workingkey=A3fcd70bb3d4a1084ada8b930295e1cef&to=" + strMobileno + "&sender=HealthCareBeauty&message=Dear " + name + ", Thank you for shopping at Health Care Beauty. Your Order: " + orderid + " is confirmed, if you would like to view the status of your order, please visit My Orders at www.healthcarebeauty.in");
            myHttpWebRequest.Method = "GET";
            myHttpWebRequest.ContentType = "text/xml; encoding='utf-8'";
            myHttpWebResponse = (HttpWebResponse)myHttpWebRequest.GetResponse();
            strStreemReader = new StreamReader(myHttpWebResponse.GetResponseStream());
            strStreemResponse = strStreemReader.ReadToEnd();
            string[] strmsgid = strStreemResponse.Split('=');

            //status
            HttpWebRequest myHttpWebRequest2 = null;
            HttpWebResponse myHttpWebResponse2 = null;
            StreamReader strStreemReader2 = null;
            myHttpWebRequest2 = (HttpWebRequest)HttpWebRequest.Create(@"" + strmsgid[2]);


            myHttpWebRequest2.Method = "GET";
            myHttpWebRequest2.ContentType = "text/xml; encoding='utf-8'";
            myHttpWebResponse2 = (HttpWebResponse)myHttpWebRequest2.GetResponse();
            strStreemReader2 = new StreamReader(myHttpWebResponse2.GetResponseStream());
            strStreemResponse2 = strStreemReader2.ReadToEnd();
        }
        catch
        {
        }
        return strStreemResponse2;
    }

    public static string SendOrderDispatch(string name, string strMobileno, string orderid, string cname, string web, string tno)
    {
        string strResponseResult = string.Empty;
        string strStreemResponse = string.Empty;
        string strStreemResponse2 = string.Empty;
        try
        {
            HttpWebRequest myHttpWebRequest = null;
            HttpWebResponse myHttpWebResponse = null;
            StreamReader strStreemReader = null;
            myHttpWebRequest = (HttpWebRequest)HttpWebRequest.Create(@"http://sms.ciphertrivia.com//api/web2sms.php?workingkey=A3fcd70bb3d4a1084ada8b930295e1cef&to=" + strMobileno + "&sender=HealthCareBeauty&message=Dear " + name + ", Your Order " + orderid + " is dispatched through " + cname + " You can track your consignment at " + web + " with tracking number " + tno + " If you would like to view the status of your order, please visit My Orders at www.healthcarebeauty.in");
            myHttpWebRequest.Method = "GET";
            myHttpWebRequest.ContentType = "text/xml; encoding='utf-8'";
            myHttpWebResponse = (HttpWebResponse)myHttpWebRequest.GetResponse();
            strStreemReader = new StreamReader(myHttpWebResponse.GetResponseStream());
            strStreemResponse = strStreemReader.ReadToEnd();
            string[] strmsgid = strStreemResponse.Split('=');

            //status
            HttpWebRequest myHttpWebRequest2 = null;
            HttpWebResponse myHttpWebResponse2 = null;
            StreamReader strStreemReader2 = null;
            myHttpWebRequest2 = (HttpWebRequest)HttpWebRequest.Create(@"" + strmsgid[2]);


            myHttpWebRequest2.Method = "GET";
            myHttpWebRequest2.ContentType = "text/xml; encoding='utf-8'";
            myHttpWebResponse2 = (HttpWebResponse)myHttpWebRequest2.GetResponse();
            strStreemReader2 = new StreamReader(myHttpWebResponse2.GetResponseStream());
            strStreemResponse2 = strStreemReader2.ReadToEnd();
        }
        catch
        {
        }
        return strStreemResponse2;
    }

    public static string SendOrderProcess(string name, string strMobileno, string orderid)
    {
        string strResponseResult = string.Empty;
        string strStreemResponse = string.Empty;
        string strStreemResponse2 = string.Empty;
        try
        {
            HttpWebRequest myHttpWebRequest = null;
            HttpWebResponse myHttpWebResponse = null;
            StreamReader strStreemReader = null;
            // myHttpWebRequest = (HttpWebRequest)HttpWebRequest.Create(@"http://sms.ciphertrivia.com//api/web2sms.php?workingkey=A3fcd70bb3d4a1084ada8b930295e1cef&to=" + strMobileno + "&sender=HealthCareBeauty&message=Dear " + name + ", Your Order " + orderid + " is in process and estimated wait time for dispatch is 2-4 days. We will keep you posted once the order is picked from our warehouse. If you would like to view the status of your order, please visit My Orders at www.healthcarebeauty.in");
            myHttpWebRequest = (HttpWebRequest)HttpWebRequest.Create(@"https://nextwebi.co.in/fe/api/v1/send?username=healthcarebeauty.trans&password=JROE7&unicode=false&from=HLCBTY&to=" + strMobileno + "&text=Dear " + name + ", Your Order " + orderid + " is in process and estimated wait time for dispatch is 2-4 days. We will keep you posted once the order is picked from our warehouse. If you would like to view the status of your order, please visit My Orders at www.healthcarebeauty.in&dltContentId=1707166245557405856");
            myHttpWebRequest.Method = "GET";
            myHttpWebRequest.ContentType = "text/xml; encoding='utf-8'";
            myHttpWebResponse = (HttpWebResponse)myHttpWebRequest.GetResponse();
            strStreemReader = new StreamReader(myHttpWebResponse.GetResponseStream());
            strStreemResponse = strStreemReader.ReadToEnd();
            string[] strmsgid = strStreemResponse.Split('=');

            //status
            HttpWebRequest myHttpWebRequest2 = null;
            HttpWebResponse myHttpWebResponse2 = null;
            StreamReader strStreemReader2 = null;
            myHttpWebRequest2 = (HttpWebRequest)HttpWebRequest.Create(@"" + strmsgid[2]);


            myHttpWebRequest2.Method = "GET";
            myHttpWebRequest2.ContentType = "text/xml; encoding='utf-8'";
            myHttpWebResponse2 = (HttpWebResponse)myHttpWebRequest2.GetResponse();
            strStreemReader2 = new StreamReader(myHttpWebResponse2.GetResponseStream());
            strStreemResponse2 = strStreemReader2.ReadToEnd();
        }
        catch
        {
        }
        return strStreemResponse2;
    }

    public static string sendOTP(string strMobileno, string strotp)
    {
        string strResponseResult = string.Empty;
        string strStreemResponse = string.Empty;
        string strStreemResponse2 = string.Empty;
        try
        {
            HttpWebRequest myHttpWebRequest = null;
            HttpWebResponse myHttpWebResponse = null;
            StreamReader strStreemReader = null;
            //  myHttpWebRequest = (HttpWebRequest)HttpWebRequest.Create(@"http://sms.ciphertrivia.com//api/web2sms.php?workingkey=A3fcd70bb3d4a1084ada8b930295e1cef&to=" + strMobileno + "&sender=HealthCareBeauty&message=Hi, Thank you for the registration. Please enter the 4 digit OTP no '" + strotp + "' to confirm.");
            myHttpWebRequest = (HttpWebRequest)HttpWebRequest.Create(@"https://nextwebi.co.in/fe/api/v1/send?username=healthcarebeauty.trans&password=JROE7&unicode=false&from=HLCBTY&to=" + strMobileno + "&text=Hi, Thank you for registering with HealthCareBeauty. Please enter the 4 digit OTP no '" + strotp + "' to confirm.&dltContentId=1707166243965481749");
            myHttpWebRequest.Method = "GET";
            myHttpWebRequest.ContentType = "text/xml; encoding='utf-8'";
            myHttpWebResponse = (HttpWebResponse)myHttpWebRequest.GetResponse();
            strStreemReader = new StreamReader(myHttpWebResponse.GetResponseStream());
            strStreemResponse = strStreemReader.ReadToEnd();
            string[] strmsgid = strStreemResponse.Split('=');


        }
        catch
        {
        }
        return strStreemResponse2;
    }

    public static void CaptureException(string pg, string block, string excep)
    {
        try
        {
            SqlConnection ConCL = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            SqlCommand cmd = new SqlCommand("insert into Capture_Exception (Ex_Page, Ex_Block, Excep, Added_On, Added_IP) values(@Ex_Page, @Ex_Block, @Excep, @Added_On, @Added_IP)", ConCL);
            cmd.Parameters.AddWithValue("@Ex_Page", SqlDbType.NVarChar).Value = pg;
            cmd.Parameters.AddWithValue("@Ex_Block", SqlDbType.NVarChar).Value = block;
            cmd.Parameters.AddWithValue("@Excep", SqlDbType.NVarChar).Value = excep;
            cmd.Parameters.AddWithValue("@Added_On", SqlDbType.DateTime).Value = ISTINIDAtime();
            cmd.Parameters.AddWithValue("@Added_IP", SqlDbType.NVarChar).Value = IPAddress();
            ConCL.Open();
            int res = cmd.ExecuteNonQuery();
            ConCL.Close();
        }
        catch (Exception ex)
        {

        }
    }

    public static int SendEmail(string id, string email, string name)
    {
        try
        {
            MailMessage mail = new MailMessage();
            mail.To.Add(email);

            mail.From = new MailAddress(ConfigurationManager.AppSettings["from"], "Health Care Beauty");
            mail.Subject = "Health Care Beauty Email Verification";

            string mailbody = "Hi " + name + ", <br /> <br />Thank You For Registering with Us. Please  Click Below Link To Verify Your Email and To Complete Registration.<br /> <br /><a href='https://www.healthcarebeauty.in/Verify_Email.aspx?id=" + id + "' target='_blank'>Click Here To Verify</a><br /><br /><br /> Thanks And Regards,<br /> Team Health Care Beauty ";
            mail.Body = mailbody;

            mail.IsBodyHtml = true;
            SmtpClient smtp = new SmtpClient();
            smtp.Host = ConfigurationManager.AppSettings["host"];
            smtp.Port = Convert.ToInt32(ConfigurationManager.AppSettings["port"]);
            smtp.Credentials = new System.Net.NetworkCredential
                   (ConfigurationManager.AppSettings["userName"], ConfigurationManager.AppSettings["password"]);

            smtp.EnableSsl = Convert.ToBoolean(ConfigurationManager.AppSettings["enableSsl"]);
            smtp.Send(mail);
            return 1;
        }
        catch (Exception ex)
        {
            return 0;
        }
    }


    public static int SendEmailOtp(string id, string email, string name, string strotp)
    {
        try
        {
            MailMessage mail = new MailMessage();
            mail.To.Add(email);

            mail.From = new MailAddress(ConfigurationManager.AppSettings["from"], "Health Care Beauty");
            mail.Subject = "Health Care Beauty Email OTP Verification";

            string mailbody = "Hi " + name + ", <br /> <br />Thank You For Registering with Us.Please enter the 4 digit OTP no  " + strotp + " to confirm <br /><br /><br /> Thanks And Regards,<br /> Team Health Care Beauty ";
            mail.Body = mailbody;

            mail.IsBodyHtml = true;
            SmtpClient smtp = new SmtpClient();
            smtp.Host = ConfigurationManager.AppSettings["host"];
            smtp.Port = Convert.ToInt32(ConfigurationManager.AppSettings["port"]);
            smtp.Credentials = new System.Net.NetworkCredential
                   (ConfigurationManager.AppSettings["userName"], ConfigurationManager.AppSettings["password"]);

            smtp.EnableSsl = Convert.ToBoolean(ConfigurationManager.AppSettings["enableSsl"]);
            smtp.Send(mail);
            return 1;
        }
        catch (Exception ex)
        {
            return 0;
        }
    }
    public static int SendEmailLog(string id, string email, string name)
    {
        try
        {
            MailMessage mail = new MailMessage();
            mail.To.Add(email);

            mail.From = new MailAddress(ConfigurationManager.AppSettings["from"], "Health Care Beauty");
            mail.Subject = "Health Care Beauty Password Recovery";

            string mailbody = "Hi " + name + ", <br /> <br />Please Click On Below Link To change Your password.<br /><br /><a href='https://www.healthcarebeauty.in/Password-Reset.aspx?id=" + id + "' target='_blank' style='color:darkblue;font-weight:800'>Click Here To Change</a><br /><br /><br /> Thanks And Regards,<br /> Team Health Care Beauty ";
            mail.Body = mailbody;

            mail.IsBodyHtml = true;
            SmtpClient smtp = new SmtpClient();
            smtp.Host = ConfigurationManager.AppSettings["host"];
            smtp.Port = Convert.ToInt32(ConfigurationManager.AppSettings["port"]);
            smtp.Credentials = new System.Net.NetworkCredential
                   (ConfigurationManager.AppSettings["userName"], ConfigurationManager.AppSettings["password"]);

            smtp.EnableSsl = Convert.ToBoolean(ConfigurationManager.AppSettings["enableSsl"]);
            smtp.Send(mail);
            return 1;
        }
        catch (Exception ex)
        {
            return 0;
        }
    }

    public static int SendContactWhatsApp(string mob)
    {
        try
        {


            MailMessage mail = new MailMessage();
            mail.To.Add(ConfigurationManager.AppSettings["ToMail"]);

            mail.From = new MailAddress(ConfigurationManager.AppSettings["from"], "Health Care Beauty - WhatsApp");
            mail.Subject = "Health Care Beauty - Contact Us";

            mail.Body = "Dear Sir,<br><br>" + mob + " registered his query successfully foe WhatsApp.<br><br><u><b>Details:<b></u><br><br>Mobile:" + mob + "<br><br>Regards,<br>Team Health Care Beauty";

            mail.IsBodyHtml = true;
            SmtpClient smtp = new SmtpClient();

            smtp.Host = ConfigurationManager.AppSettings["host"];
            smtp.Port = Convert.ToInt32(ConfigurationManager.AppSettings["port"]);
            smtp.Credentials = new System.Net.NetworkCredential
                   (ConfigurationManager.AppSettings["userName"], ConfigurationManager.AppSettings["password"]);

            smtp.EnableSsl = Convert.ToBoolean(ConfigurationManager.AppSettings["enableSsl"]);
            smtp.Send(mail);
            return 1;
        }
        catch (Exception exx)
        {
            return 0;
        }
    }

    public static int SendContact(string name, string email, string mob, string msg)
    {
        try
        {


            MailMessage mail = new MailMessage();
            mail.To.Add(ConfigurationManager.AppSettings["ToMail"]);

            mail.From = new MailAddress(ConfigurationManager.AppSettings["from"], "Health Care Beauty - Contact Us");
            mail.Subject = "Health Care Beauty - Contact Us";

            mail.Body = "Dear Sir,<br><br>" + name + " registered his query successfully.<br><br><u><b>Details:<b></u><br><br>Name:" + name + "<br>Email:" + email + "<br>Contact:" + mob + "<br>Message:" + msg + "<br><br>Regards,<br>Team Health Care Beauty";

            mail.IsBodyHtml = true;
            SmtpClient smtp = new SmtpClient();

            smtp.Host = ConfigurationManager.AppSettings["host"];
            smtp.Port = Convert.ToInt32(ConfigurationManager.AppSettings["port"]);
            smtp.Credentials = new System.Net.NetworkCredential
                   (ConfigurationManager.AppSettings["userName"], ConfigurationManager.AppSettings["password"]);

            smtp.EnableSsl = Convert.ToBoolean(ConfigurationManager.AppSettings["enableSsl"]);
            smtp.Send(mail);
            return 1;
        }
        catch (Exception exx)
        {
            return 0;
        }
    }

    public static int SendBlogContact(string name, string number, string product, string city, string pagelnk)
    {
        try
        {


            MailMessage mail = new MailMessage();
            mail.To.Add(ConfigurationManager.AppSettings["ToMail"]);

            mail.From = new MailAddress(ConfigurationManager.AppSettings["from"], "Health Care Beauty - Contact Us");
            mail.Subject = "Health Care Beauty - Blog Enquiry Page";

            mail.Body = "Dear Sir,<br><br>" + name + " registered his query successfully.<br><br><u><b>Details:<b></u><br><br>Name:" + name + "<br>Contact Number:" + number + "<br>Product:" + product + "<br>City:" + city + "<br>Page Link:" + pagelnk + "<br><br>Regards,<br>Team Health Care Beauty";

            mail.IsBodyHtml = true;
            SmtpClient smtp = new SmtpClient();

            smtp.Host = ConfigurationManager.AppSettings["host"];
            smtp.Port = Convert.ToInt32(ConfigurationManager.AppSettings["port"]);
            smtp.Credentials = new System.Net.NetworkCredential
                   (ConfigurationManager.AppSettings["userName"], ConfigurationManager.AppSettings["password"]);

            smtp.EnableSsl = Convert.ToBoolean(ConfigurationManager.AppSettings["enableSsl"]);
            smtp.Send(mail);
            return 1;
        }
        catch (Exception exx)
        {
            return 0;
        }
    }
    public static int SendBlogArticle(string res, string path)
    {
        try
        {


            MailMessage mail = new MailMessage();
            mail.To.Add(ConfigurationManager.AppSettings["ToMail"]);

            mail.From = new MailAddress(ConfigurationManager.AppSettings["from"], "Health Care Beauty - Contact Us");
            mail.Subject = "Health Care Beauty - Article Helpful";

            mail.Body = "Dear Sir,<br><br>This Article is useful - " + res + ".<br>Page Link:" + path + "<br><br>Regards,<br>Team Health Care Beauty";

            mail.IsBodyHtml = true;
            SmtpClient smtp = new SmtpClient();

            smtp.Host = ConfigurationManager.AppSettings["host"];
            smtp.Port = Convert.ToInt32(ConfigurationManager.AppSettings["port"]);
            smtp.Credentials = new System.Net.NetworkCredential
                   (ConfigurationManager.AppSettings["userName"], ConfigurationManager.AppSettings["password"]);

            smtp.EnableSsl = Convert.ToBoolean(ConfigurationManager.AppSettings["enableSsl"]);
            smtp.Send(mail);
            return 1;
        }
        catch (Exception exx)
        {
            return 0;
        }
    }

    public static int SendAdminPassword(string name, string email, string pass)
    {
        try
        {
            #region mailbody
            string mailbody = @"<!DOCTYPE HTML PUBLIC '-//W3C//DTD XHTML 1.0 Strict//EN' 'http://www.w3.org/TR/xhtml1/DTD/xhtml1-strict.dtd'>
<html xmlns='http://www.w3.org/1999/xhtml'>
<head>
    <meta http-equiv='Content-Type' content='text/html; charset=UTF-8' />
    <meta name='viewport' content='width=device-width, initial-scale=1.0' />
    <meta http-equiv='X-UA-Compatible' content='IE=edge,chrome=1' />
    <meta name='format-detection' content='telephone=no' />
    <title>https://healthcarebeauty.in/</title>
    <style type='text/css'>
        html {
            background-color: #FFF;
            margin: 0;
            padding: 0;
        }

        body, #bodyTable, #bodyCell, #bodyCell {
            height: 100% !important;
            margin: 0;
            padding: 0;
            width: 100% !important;
            font-family: Helvetica, Arial, 'Lucida Grande', sans-serif;
        }

        table {
            border-collapse: collapse;
        }

            table[id=bodyTable] {
                width: 100% !important;
                margin: auto;
                max-width: 500px !important;
                color: #7A7A7A;
                font-weight: normal;
            }

        img, a img {
            border: 0;
            outline: none;
            text-decoration: none;
            height: auto;
            line-height: 100%;
        }

        a {
            text-decoration: none !important;
            border-bottom: 1px solid;
        }

        h1, h2, h3, h4, h5, h6 {
            color: #5F5F5F;
            font-weight: normal;
            font-family: Helvetica;
            font-size: 20px;
            line-height: 125%;
            text-align: Left;
            letter-spacing: normal;
            margin-top: 0;
            margin-right: 0;
            margin-bottom: 10px;
            margin-left: 0;
            padding-top: 0;
            padding-bottom: 0;
            padding-left: 0;
            padding-right: 0;
        }

        .ReadMsgBody {
            width: 100%;
        }

        .ExternalClass {
            width: 100%;
        }

            .ExternalClass, .ExternalClass p, .ExternalClass span, .ExternalClass font, .ExternalClass td, .ExternalClass div {
                line-height: 100%;
            }

        table, td {
            mso-table-lspace: 0pt;
            mso-table-rspace: 0pt;
        }

        #outlook a {
            padding: 0;
        }

        img {
            -ms-interpolation-mode: bicubic;
          
            outline: none;
            text-decoration: none;
        }

        body, table, td, p, a, li, blockquote {
            -ms-text-size-adjust: 100%;
            -webkit-text-size-adjust: 100%;
            font-weight: normal !important;
        }

        .ExternalClass td[class='ecxflexibleContainerBox'] h3 {
            padding-top: 10px !important;
        }

        h1 {
            display: block;
            font-size: 26px;
            font-style: normal;
            font-weight: normal;
            line-height: 100%;
        }

        h2 {
            display: block;
            font-size: 20px;
            font-style: normal;
            font-weight: normal;
            line-height: 120%;
        }

        h3 {
            display: block;
            font-size: 17px;
            font-style: normal;
            font-weight: normal;
            line-height: 110%;
        }

        h4 {
            display: block;
            font-size: 18px;
            font-style: italic;
            font-weight: normal;
            line-height: 100%;
        }

        .flexibleImage {
            height: auto;
        }

        .linkRemoveBorder {
            border-bottom: 0 !important;
        }

        table[class=flexibleContainerCellDivider] {
            padding-bottom: 0 !important;
            padding-top: 0 !important;
        }

        body, #bodyTable {
            background-color: #E1E1E1;
        }

        #emailHeader {
            background-color: #fff;
        }

        #emailBody {
            background-color: #FFFFFF;
        }

        #emailFooter {
            background-color: #E1E1E1;
        }

        .nestedContainer {
            background-color: #F8F8F8;
            border: 1px solid #CCCCCC;
        }

        .emailButton {
            background-color: #205478;
            border-collapse: separate;
        }

        .buttonContent {
            color: #FFFFFF;
            font-family: Helvetica;
            font-size: 18px;
            font-weight: bold;
            line-height: 100%;
            padding: 15px;
            text-align: center;
        }

            .buttonContent a {
                color: #FFFFFF;
                display: block;
                text-decoration: none !important;
                border: 0 !important;
            }

        .emailCalendar {
            background-color: #FFFFFF;
            border: 1px solid #CCCCCC;
        }

        .emailCalendarMonth {
            background-color: #205478;
            color: #FFFFFF;
            font-family: Helvetica, Arial, sans-serif;
            font-size: 16px;
            font-weight: bold;
            padding-top: 10px;
            padding-bottom: 10px;
            text-align: center;
        }

        .emailCalendarDay {
            color: #205478;
            font-family: Helvetica, Arial, sans-serif;
            font-size: 60px;
            font-weight: bold;
            line-height: 100%;
            padding-top: 20px;
            padding-bottom: 20px;
            text-align: center;
        }

        .imageContentText {
            margin-top: 10px;
            line-height: 0;
        }

            .imageContentText a {
                line-height: 0;
            }

        #invisibleIntroduction {
            display: none !important;
        }

        span[class=ios-color-hack] a {
            color: #275100 !important;
            text-decoration: none !important;
        }

        span[class=ios-color-hack2] a {
            color: #205478 !important;
            text-decoration: none !important;
        }

        span[class=ios-color-hack3] a {
            color: #8B8B8B !important;
            text-decoration: none !important;
        }

        .a[href^='tel'], a[href^='sms'] {
            text-decoration: none !important;
            color: #606060 !important;
            pointer-events: none !important;
            cursor: default !important;
        }

        .mobile_link a[href^='tel'], .mobile_link a[href^='sms'] {
            text-decoration: none !important;
            color: #606060 !important;
            pointer-events: auto !important;
            cursor: default !important;
        }

        @media only screen and (max-width: 480px) {
            body {
                width: 100% !important;
                min-width: 100% !important;
            }

            table[id='emailHeader'],
            table[id='emailBody'],
            table[id='emailFooter'],
            table[class='flexibleContainer'],
            td[class='flexibleContainerCell'] {
                width: 100% !important;
            }

            td[class='flexibleContainerBox'], td[class='flexibleContainerBox'] table {
                display: block;
                width: 100%;
                text-align: left;
            }

            td[class='imageContent'] img {
                height: auto !important;
                width: 100% !important;
                max-width: 100% !important;
            }

            img[class='flexibleImage'] {
                height: auto !important;
                width: 100% !important;
                max-width: 100% !important;
            }

            img[class='flexibleImageSmall'] {
                height: auto !important;
                width: auto !important;
            }

            table[class='flexibleContainerBoxNext'] {
                padding-top: 10px !important;
            }

            table[class='emailButton'] {
                width: 100% !important;
            }

            td[class='buttonContent'] {
                padding: 0 !important;
            }

                td[class='buttonContent'] a {
                    padding: 15px !important;
                }
        }

        @media only screen and (-webkit-device-pixel-ratio:.75) {
        }

        @media only screen and (-webkit-device-pixel-ratio:1) {
        }

        @media only screen and (-webkit-device-pixel-ratio:1.5) {
        }

        @media only screen and (min-device-width : 320px) and (max-device-width:568px) {
        }
    </style>
</head>
<body bgcolor='#E1E1E1' leftmargin='0' marginwidth='0' topmargin='0' marginheight='0' offset='0'>
    <center style='background-color:#E1E1E1;'>
        <table border='0' cellpadding='0' cellspacing='0' height='100%' width='100%' id='bodyTable' style='table-layout: fixed;max-width:100% !important;width: 100% !important;min-width: 100% !important;'>
            <tr>
                <td align='center' valign='top' id='bodyCell'>
                    <table bgcolor='#E1E1E1' border='0' cellpadding='0' cellspacing='0' width='500' id='emailHeader'>
                        <tr>
                            <td align='center' valign='top'>
                                <table border='0' cellpadding='0' cellspacing='0' width='100%'>
                                    <tr>
                                        <td align='center' valign='top'>
                                            <table border='0' cellpadding='10' cellspacing='0' width='500' class='flexibleContainer' style='margin-top: 40px;'>
                                                <tr>
                                                    <td valign='top' width='500' class='flexibleContainerCell' style='background-color: #fff'>
                                                        <table align='left' border='0' cellpadding='0' cellspacing='0' width='100%'>
                                                            <tr>
                                                                <td align='right' valign='middle' class='flexibleContainerBox'>
                                                                    <table border='0' cellpadding='0' cellspacing='0' width='100%' style='max-width:100%;'>
                                                                        <tr>
                                                                            <td align='left' class='textContent'>
                                                                                <div style='font-family:Helvetica,Arial,sans-serif;font-size:13px;color:#828282;text-align:center;line-height:120%;width:100%'>
                                                                                    <center><a href='#' target='_blank' style='text-decoration:none;border-bottom:1px solid #828282;color:#828282;'><span style='color:#828282;'><img  style='height: 100px;' src='https://www.healthcarebeauty.in/images/logo.png' /></span></a></center>
                                                                                </div>
                                                                            </td>
                                                                        </tr>
                                                                    </table>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                    <table bgcolor='#FFFFFF' border='0' cellpadding='0' cellspacing='0' width='500' id='emailBody'>
                        <tr>
                            <td align='center' valign='top'>
                               
                            </td>
                        </tr>

                        <tr>
                            <td align='center' valign='top'>
                                <table border='0' cellpadding='0' cellspacing='0' width='100%' bgcolor='#fff'>
                                    <tr>
                                        <td align='center' valign='top'>
                                            <table border='0' cellpadding='0' cellspacing='0' width='500' class='flexibleContainer'>
                                                <tr>
                                                    <td align='center' valign='top' width='500' class='flexibleContainerCell'>
                                                        <table border='0' cellpadding='30' cellspacing='0' width='100%'>
                                                            <tr>
                                                                <td align='center' valign='top'>
                                                                    <table border='0' cellpadding='0' cellspacing='0' width='100%'>
                                                                        <tr>
                                                                            <td valign='top' class='textContent'>
 <h3 mc:edit='header' style='color:#5F5F5F;line-height:125%;font-family:Helvetica,Arial,sans-serif;font-size:20px;font-weight:normal;margin-top:0;margin-bottom:20px;text-align:left;'>Hi " + name + @",</h3>
                                                                                <div mc:edit='body' style='text-align:left;font-family:Helvetica,Arial,sans-serif;font-size:15px;margin-bottom:0;color:#5F5F5F;line-height:135%;'>
                                                                            <p style='margin-bottom:5px'>Your password for Health Care Beauty  is " + pass + @".</p><br>
<p style='margin-bottom:5px;font-size:10px'><i>Note* : Never share your password with any one.</i></p></div>
                                                                            </td>
                                                                        </tr>
                                                                    </table>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>

                        <tr>
                            <td align='center' valign='top'>
                                <table border='0' cellpadding='0' cellspacing='0' width='100%'>
                                    <tr>
                                        <td align='center' valign='top'>
                                            <table border='0' cellpadding='0' cellspacing='0' width='500' class='flexibleContainer'>
                                                <tr>
                                                    <td align='center' valign='top' width='500' class='flexibleContainerCell'>
                                                        <table border='0' cellpadding='30' cellspacing='0' width='100%'>
                                                            <tr>
                                                                <td align='center' valign='top'>
                                                                    <table border='0' cellpadding='0' cellspacing='0' width='100%'>
                                                                        <tr>
                                                                            <td valign='top' class='textContent'>
                                                                                <div style='text-align:left;font-family:Helvetica,Arial,sans-serif;font-size:15px;margin-bottom:0;margin-top:3px;color:#5F5F5F;line-height:135%;'>With warm regards,</div>
                                                                                <h3 style='color:#5F5F5F;line-height:125%;font-family:Helvetica,Arial,sans-serif;font-size:20px;font-weight:normal;margin-top:0;margin-bottom:3px;text-align:left;'>Nextwebi Support team</h3>
                                                                               
                                                                            </td>
                                                                        </tr>
                                                                    </table>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>

                    </table>
                    <table bgcolor='#E1E1E1' border='0' cellpadding='0' cellspacing='0' width='500' id='Table1'>
                        <tr>
                            <td align='center' valign='top'>

                                <table border='0' cellpadding='0' cellspacing='0' width='100%'>
                                    <tr>
                                        <td align='center' valign='top'>
                                            <table border='0' cellpadding='0' cellspacing='0' width='500' class='flexibleContainer'>
                                                <tr>
                                                    <td align='center' valign='top' width='500' class='flexibleContainerCell'>
                                                        <table border='0' cellpadding='30' cellspacing='0' width='100%'>
                                                            <tr>
                                                                <td valign='top' style='padding:20px 0px 0px 0px' bgcolor='#E1E1E1'>

                                                                    <div class='clearfix'></div>
                                                                    <div style='font-family:Helvetica,Arial,sans-serif;font-size:13px;color:#828282;text-align:center;line-height:120%;width:140px;margin:0px auto;'>
                                                                        <center><a href='#' target='_blank'><img src='http://nextwebi.com/img/socialicon/facebook.png' style='width:30px;margin-right:5px;height:30px;' /></a><a href='#' target='_blank'><img src='http://nextwebi.com/img/socialicon/google-plus.png' style='width:30px;margin-right:5px;height:30px;' /></a></center>

                                                                    </div>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                    <table bgcolor='#E1E1E1' border='0' cellpadding='0' cellspacing='0' width='500' id='emailFooter'>
                        <tr>
                            <td align='center' valign='top' style='padding-top:0px;'>
                                <table border='0' cellpadding='0' cellspacing='0' width='100%'>
                                    <tr>
                                        <td align='center' valign='top'>
                                            <table border='0' cellpadding='0' cellspacing='0' width='500' class='flexibleContainer'>
                                                <tr>
                                                    <td align='center' valign='top' width='500' class='flexibleContainerCell'>
                                                        <table border='0' cellpadding='30' cellspacing='0' width='100%'>
                                                            <tr>
                                                                <td valign='top' bgcolor='#E1E1E1' style='padding-top:20px;'>

                                                                    <div class='clearfix'></div>
                                                                    <div style='font-family:Helvetica,Arial,sans-serif;font-size:13px;color:#828282;text-align:center;line-height:120%;'>
                                                                       
                                                                        <div style='margin-top:20px;'><a href='https://www.healthcarebeauty.in/' target='_blank' style='text-decoration:none;color:#828282;'><span style='color:darkblue;'>www.www.healthcarebeauty.in</span></a>.</div>
                                                                    </div>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </center>
</body>
</html>";
            #endregion

            MailMessage mail = new MailMessage();
            mail.To.Add(email);

            mail.From = new MailAddress(ConfigurationManager.AppSettings["from"], "Health Care Beauty");
            mail.Subject = "Health Care Beauty Password Recovery";

            mail.Body = mailbody;

            mail.IsBodyHtml = true;
            SmtpClient smtp = new SmtpClient();

            smtp.Host = ConfigurationManager.AppSettings["host"];
            smtp.Port = Convert.ToInt32(ConfigurationManager.AppSettings["port"]);
            smtp.Credentials = new System.Net.NetworkCredential
                   (ConfigurationManager.AppSettings["userName"], ConfigurationManager.AppSettings["password"]);

            smtp.EnableSsl = Convert.ToBoolean(ConfigurationManager.AppSettings["enableSsl"]);
            smtp.Send(mail);
            return 1;
        }
        catch (Exception exx)
        {
            return 0;
        }
    }

    public static async Task<int> BookingConfirmed(string oid, string productTable, string name, string email, string mobile, string paidAmount, string hno, string loc, string city, string pin, string date)
    {
        try
        {
            #region mailbody
            string mailbody = @"<!DOCTYPE HTML PUBLIC '-//W3C//DTD XHTML 1.0 Strict//EN' 'http://www.w3.org/TR/xhtml1/DTD/xhtml1-strict.dtd'>
<html xmlns='http://www.w3.org/1999/xhtml'>
   <head>
      <meta http-equiv='Content-Type' content='text/html; charset=UTF-8' />
      <meta name='viewport' content='width=device-width, initial-scale=1.0' />
      <meta http-equiv='X-UA-Compatible' content='IE=edge,chrome=1' />
      <meta name='format-detection' content='telephone=no' />
      <title>Health Care Beauty</title>
       <link rel='stylesheet'
          href='https://fonts.googleapis.com/css?family=Tangerine'>
      <link rel='shortcut icon' href='feb.png' />
      <style type='text/css'>
        hr {
   
    height: 1px;
    
    background-color: #bf7506;
    border: none;
}
         html {
         background-color: #FFF;
         margin: 0;
         padding: 0;
         }
         @import url('https://fonts.googleapis.com/css?family=Roboto');
         body, #bodyTable, #bodyCell, #bodyCell {
         height: 100% !important;
         margin: 0;
         padding: 0;
         width: 100% !important;
         font-family: 'Roboto', sans-serif;
         }
         table {
         border-collapse: collapse;
         }
         table[id=bodyTable] {
         width: 100% !important;
         margin: auto;
         max-width: 500px !important;
         color: #7A7A7A;
         font-weight: normal;
         }
         img, a img {
         border: 0;
         outline: none;
         text-decoration: none;
         height: auto;
         line-height: 100%;
         }
         /*a {
         text-decoration: none !important;
         border-bottom: 1px solid;
         }*/
         h1, h2, h3, h4, h5, h6 {
         color: #5F5F5F;
         font-weight: normal;
         font-family: 'Roboto', sans-serif;
         font-size: 20px;
         line-height: 125%;
         text-align: Left;
         letter-spacing: normal;
         margin-top: 0;
         margin-right: 0;
         margin-bottom: 10px;
         margin-left: 0;
         padding-top: 0;
         padding-bottom: 0;
         padding-left: 0;
         padding-right: 0;
         }
         .ReadMsgBody {
         width: 100%;
         }
         .ExternalClass {
         width: 100%;
         }
         .ExternalClass, .ExternalClass p, .ExternalClass span, .ExternalClass font, .ExternalClass td, .ExternalClass div {
         line-height: 100%;
         }
         table, td {
         mso-table-lspace: 0pt;
         mso-table-rspace: 0pt;
         }
         #outlook a {
         padding: 0;
         }
         img {
         -ms-interpolation-mode: bicubic;
         display: block;
         outline: none;
         text-decoration: none;
         }
         body, table, td, p, a, li, blockquote {
         -ms-text-size-adjust: 100%;
         -webkit-text-size-adjust: 100%;
         font-weight: normal !important;
         }
         .ExternalClass td[class='ecxflexibleContainerBox'] h3 {
         padding-top: 10px !important;
         }
         h1 {
         display: block;
         font-size: 26px;
         font-style: normal;
         font-weight: normal;
         line-height: 100%;
         }
         h2 {
         display: block;
         font-size: 20px;
         font-style: normal;
         font-weight: normal;
         line-height: 120%;
         }
         h3 {
         display: block;
         font-size: 17px;
         font-style: normal;
         font-weight: normal;
         line-height: 110%;
         }
         h4 {
         display: block;
         font-size: 18px;
         font-style: italic;
         font-weight: normal;
         line-height: 100%;
         }
         .flexibleImage {
         height: auto;
         }
         .linkRemoveBorder {
         border-bottom: 0 !important;
         }
         table[class=flexibleContainerCellDivider] {
         padding-bottom: 0 !important;
         padding-top: 0 !important;
         }
         body, #bodyTable {
         background-color: #E1E1E1;
         }
         #emailHeader {
         background-color: #fff;
         }
         #emailBody {
         background-color: #FFFFFF;
         }
         #emailFooter {
         background-color: #E1E1E1;
         }
         .nestedContainer {
         background-color: #F8F8F8;
         border: 1px solid #CCCCCC;
         }
         .emailButton {
         background-color: #205478;
         border-collapse: separate;
         }
         .buttonContent {
         color: #FFFFFF;
         font-family: Helvetica;
         font-size: 18px;
         font-weight: bold;
         line-height: 100%;
         padding: 15px;
         text-align: center;
         }
         .buttonContent a {
         color: #FFFFFF;
         display: block;
         text-decoration: none !important;
         border: 0 !important;
         }
         .emailCalendar {
         background-color: #FFFFFF;
         border: 1px solid #CCCCCC;
         }
         .emailCalendarMonth {
         background-color: #205478;
         color: #FFFFFF;
         font-family: 'Roboto', sans-serif;
         font-size: 16px;
         font-weight: bold;
         padding-top: 10px;
         padding-bottom: 10px;
         text-align: center;
         }
         .emailCalendarDay {
         color: #205478;
         font-family: 'Roboto', sans-serif;
         font-size: 60px;
         font-weight: bold;
         line-height: 100%;
         padding-top: 20px;
         padding-bottom: 20px;
         text-align: center;
         }
         .imageContentText {
         margin-top: 10px;
         line-height: 0;
         }
         .imageContentText a {
         line-height: 0;
         }
         #invisibleIntroduction {
         display: none !important;
         }
         span[class=ios-color-hack] a {
         color: #275100 !important;
         text-decoration: none !important;
         }
         span[class=ios-color-hack2] a {
         color: #205478 !important;
         text-decoration: none !important;
         }
         span[class=ios-color-hack3] a {
         color: #8B8B8B !important;
         text-decoration: none !important;
         }
         .a[href^='tel'], a[href^='sms'] {
         text-decoration: none !important;
         color: #606060 !important;
         pointer-events: none !important;
         cursor: default !important;
         }
         .mobile_link a[href^='tel'], .mobile_link a[href^='sms'] {
         text-decoration: none !important;
         color: #606060 !important;
         pointer-events: auto !important;
         cursor: default !important;
         }
         @media only screen and (max-width: 480px) {
         body {
         width: 100% !important;
         min-width: 100% !important;
         }
         table[id='emailHeader'],
         table[id='emailBody'],
         table[id='emailFooter'],
         table[class='flexibleContainer'],
         td[class='flexibleContainerCell'] {
         width: 100% !important;
         }
         td[class='flexibleContainerBox'], td[class='flexibleContainerBox'] table {
         display: block;
         width: 100%;
         text-align: left;
         }
         td[class='imageContent'] img {
         height: auto !important;
         width: 100% !important;
         max-width: 100% !important;
         }
         img[class='flexibleImage'] {
         height: auto !important;
         width: 100% !important;
         max-width: 100% !important;
         }
         img[class='flexibleImageSmall'] {
         height: auto !important;
         width: auto !important;
         }
         table[class='flexibleContainerBoxNext'] {
         padding-top: 10px !important;
         }
         table[class='emailButton'] {
         width: 100% !important;
         }
         td[class='buttonContent'] {
         padding: 0 !important;
         }
         td[class='buttonContent'] a {
         padding: 15px !important;
         }
         }
         @media only screen and (-webkit-device-pixel-ratio:.75) {
         }
         @media only screen and (-webkit-device-pixel-ratio:1) {
         }
         @media only screen and (-webkit-device-pixel-ratio:1.5) {
         }
         @media only screen and (min-device-width : 320px) and (max-device-width:568px) {
         }
         .blink_text {
         -webkit-animation-name: blinker;
         -webkit-animation-duration: 2s;
         -webkit-animation-timing-function: linear;
         -webkit-animation-iteration-count: infinite;
         -moz-animation-name: blinker;
         -moz-animation-duration: 2s;
         -moz-animation-timing-function: linear;
         -moz-animation-iteration-count: infinite;
         animation-name: blinker;
         animation-duration: 2s;
         animation-timing-function: linear;
         animation-iteration-count: infinite;
         color: white;
         }
         @-moz-keyframes blinker {  
         0% { opacity: 1.0; }
         50% { opacity: 0.0; }
         100% { opacity: 1.0; }
         }
         @-webkit-keyframes blinker {  
         0% { opacity: 1.0; }
         50% { opacity: 0.0; }
         100% { opacity: 1.0; }
         }
         @keyframes blinker {  
         0% { opacity: 1.0; }
         50% { opacity: 0.0; }
         100% { opacity: 1.0; }
         }
      </style>
   </head>
   <body bgcolor='#E1E1E1' leftmargin='0' marginwidth='0' topmargin='0' marginheight='0' offset='0'>
      <center style='background-color:#E1E1E1;'>
         <table border='0' cellpadding='0' cellspacing='0' height='100%' width='100%' id='bodyTable' style='table-layout: fixed;max-width:100% !important;width: 100% !important;min-width: 100% !important;'>
            <tr>
               <td align='center' valign='top' id='bodyCell'>
                  <table bgcolor='#fff' border='0' cellpadding='0' cellspacing='0' width='600' id='emailHeader' style=' border-top: 2px solid #7a7a7a;border-left: 2px solid #7a7a7a;border-right: 2px solid #7a7a7a;'>
                     <tr>
                        <td align='center' valign='top'>
                           <table border='0' cellpadding='0' cellspacing='0' width='100%'>
                              <tr>
                                 <td align='center' valign='top'>
                                    <table border='0' cellpadding='10' cellspacing='0' width='600' class='flexibleContainer'>
                                       <tr>
                                          <td valign='top' width='600' class='flexibleContainerCell'>
                                             <table align='left' border='0' cellpadding='0' cellspacing='0' width='100%'>
                                                <tr>
                                                   <td align='right' valign='middle' class='flexibleContainerBox'>
                                                      <table border='0' cellpadding='0' cellspacing='0' width='100%' style='max-width:100%;'>
                                                         <tr>
                                                            <td style='width:60%' align='left' class='textContent'>
                                                               <div style='font-family:Helvetica,Arial,sans-serif;font-size:13px;color:#828282;text-align:center;line-height:120%;'>
                                                                  <a href='#'  style='text-decoration:none;border-bottom:1px solid #828282;color:#828282;'><span style='color:#828282;'><img  style='height: 100px;'  src='https://www.healthcarebeauty.in/images/logo.png' /></span></a>
                                                               </div>
                                                            </td>
                                                            <td align='left' class='textContent'>
                                                                <p style='color: #d6962f'>Order Details</p>
                                                                <p style='color: #d6962f'>Order: " + oid + @"</p>
                                                                <p style='color: #d6962f'>Ordered Date: " + Convert.ToDateTime(date).ToString("dd/MMM/yyyy") + @"</p>
                                                                
                                                            </td>
                                                         </tr>
                                                      </table>
                                                   </td>
                                                </tr>
                                             </table>
                                          </td>
                                       </tr>
                                    </table>
                                 </td>
                              </tr>
                           </table>
                        </td>
                     </tr>
                  </table>
                  <table bgcolor='#FFFFFF' border='0' cellpadding='0' cellspacing='0' width='600' id='emailBody' style='border-left: 2px solid #7a7a7a;
                     border-right: 2px solid #7a7a7a;
                     border-bottom: 2px solid #7a7a7a;'>                    
                     <tr>
                        <td align='center' valign='top'>
                           <table border='0' cellpadding='0' cellspacing='0' width='100%' bgcolor='#fff'>
                              <tr>
                                 <td align='center' valign='top'>
                                    <table border='0' cellpadding='0' cellspacing='0' width='600' class='flexibleContainer'>
                                       <tr>
                                          <td align='center' valign='top' width='500' class='flexibleContainerCell'>
                                             <table border='0' cellpadding='30' cellspacing='0' width='100%'>
                                                <tr>
                                                   <td align='center' valign='top'>
                                                      <table border='0' cellpadding='0' cellspacing='0' width='100%'>
                                                         <tr>
                                                            <td valign='top' class='textContent'>
                                                               <h3 mc:edit='header' style='color:#333;line-height:125%;font-size:20px;font-weight:normal;margin-top:0;margin-bottom:15px;text-align:left;'>Dear " + name + @"</h3>
                                                               <div mc:edit='body' style='text-align:left;font-size:15px;margin-bottom:0;color:#333;line-height:135%;text-align:justify;'>
                                                                  <p style='font-size:16px;color:#000;line-height:24px;'>Thank You for shopping at Health Care Beauty.</p>
                                                                  <p>We specialize in premium skincare products such as glutathione skin whitening creams, capsules, injections, serums, soaps, and more. Additionally, we offer effective weight gain and weight loss supplements, ensuring quality and satisfaction with every purchase.</p>
                                                                  <p>To check your order status, please visit My Orders at www.healthcarebeauty.in</p>
                                                                  <hr>
                                                                   <ul style='list-style: none;padding: 0;
'>
                                                                     <p><b>The order will be shipped to</b></p>
                                                                     <li style='font-size:15px;margin-bottom:10px;'> <span >Name : " + name + @"</span></li>
  <li style='font-size:15px;margin-bottom:10px;'> <span >Contact : " + mobile + @"</span></li>
  <li style='font-size:15px;margin-bottom:10px;'> <span >Email : " + email + @"</span></li>
                                                                     <li style='font-size:15px;margin-bottom:10px;'><span >" + hno + @",</span></li>
                                                                     <li style='font-size:15px;margin-bottom:10px;'><span >" + loc + @",</span> </li>
                                                                     <li><span >" + city + @", Pincode:" + pin + @" </span> </li>
                                                                  </ul>
                                                                  <hr> 
                                                                  <p style='font-weight:600;font-size:18px;'>Order Details</p>
                                                                 " + productTable + @"<br>
                                                                   <h3 style='font-size:15px;margin-top:18px;font-weight:600;margin-bottom:15px;'>Regards,</h3>
                                                                  <p>HealthCareBeauty Team<br>WebMaster</p> 
                                                               </div>
                                                            </td>
                                                         </tr>
                                                      </table>
                                                   </td>
                                                </tr>
                                             </table>
                                          </td>
                                       </tr>
                                    </table>
                                 </td>
                              </tr>
                           </table>
                        </td>
                     </tr>
                     
                  </table>
                  <table bgcolor='#E1E1E1' border='0' cellpadding='0' cellspacing='0' width='500' id='Table1'>
                     <tr>
                        <td align='center' valign='top'>
                           <table border='0' cellpadding='0' cellspacing='0' width='100%'>
                              <tr>
                                 <td align='center' valign='top'>
                                    <table border='0' cellpadding='0' cellspacing='0' width='500' class='flexibleContainer'>
                                       <tr>
                                          <td align='center' valign='top' width='500' class='flexibleContainerCell'>
                                             <table border='0' cellpadding='30' cellspacing='0' width='100%'>
                                                <tr>
                                                   <td valign='top' style='padding:20px 0px 0px 0px' bgcolor='#E1E1E1'>
                                                      <div class='clearfix'></div>
                                                      <div style='font-family:Helvetica,Arial,sans-serif;font-size:13px;color:#828282;text-align:center;line-height:120%;width:50px;margin:0px auto;'>
                                                         <center><a href='https://www.facebook.com/BestHealthCareBeauty' target='_blank'><img src='https://www.healthcarebeauty.in/images/fb.png' style='width:30px;margin-right:5px;height:30px;' /></a></center>
                                                      </div>
                                                   </td>
                                                   <td valign='top' style='padding:20px 0px 0px 0px' bgcolor='#E1E1E1'>
                                                      <div class='clearfix'></div>
                                                      <div style='font-family:Helvetica,Arial,sans-serif;font-size:13px;color:#828282;text-align:center;line-height:120%;width:50px;margin:0px auto;'>
                                                         <center><a href='#' target='_blank'><img src='https://www.healthcarebeauty.in/images/in.png' style='width:30px;margin-right:5px;height:30px;' /></a></center>
                                                      </div>
                                                   </td>
                                                   <td valign='top' style='padding:20px 0px 0px 0px' bgcolor='#E1E1E1'>
                                                      <div class='clearfix'></div>
                                                      <div style='font-family:Helvetica,Arial,sans-serif;font-size:13px;color:#828282;text-align:center;line-height:120%;width:50px;margin:0px auto;'>
                                                         <center><a href='https://api.whatsapp.com/send?1=pt_BR&phone=918960443238' target='_blank'><img src='https://www.healthcarebeauty.in/images/whatsapp.png' style='width:30px;margin-right:5px;height:30px;' /></a></center>
                                                      </div>
                                                   </td>
                                                   <td valign='top' style='padding:20px 0px 0px 0px' bgcolor='#E1E1E1'>
                                                      <div class='clearfix'></div>
                                                      <div style='font-family:Helvetica,Arial,sans-serif;font-size:13px;color:#828282;text-align:center;line-height:120%;width:50px;margin:0px auto;'>
                                                         <center><a href='#' target='_blank'><img src='https://www.healthcarebeauty.in/images/li.png' style='width:30px;margin-right:5px;height:30px;' /></a></center>
                                                      </div>
                                                   </td>
                                                </tr>
                                             </table>
                                          </td>
                                       </tr>
                                    </table>
                                 </td>
                              </tr>
                           </table>
                        </td>
                     </tr>
                  </table>
                  <table bgcolor='#E1E1E1' border='0' cellpadding='0' cellspacing='0' width='500' id='emailFooter'>
                     <tr>
                        <td align='center' valign='top' style='padding-top:0px;'>
                           <table border='0' cellpadding='0' cellspacing='0' width='100%'>
                              <tr>
                                 <td align='center' valign='top'>
                                    <table border='0' cellpadding='0' cellspacing='0' width='500' class='flexibleContainer'>
                                       <tr>
                                          <td align='center' valign='top' width='500' class='flexibleContainerCell'>
                                             <table border='0' cellpadding='30' cellspacing='0' width='100%'>
                                                <tr>
                                                   <td valign='top' bgcolor='#E1E1E1' style='padding-top:20px;'>
                                                      <div class='clearfix'></div>
                                                      <div style='font-family:Helvetica,Arial,sans-serif;font-size:13px;color:#828282;text-align:center;line-height:120%;'>
                                                           <div>HealthCareBeauty Products<br />Etrade Solutions <br/>Bengalore,<br /> Karnataka, 560048. <br /><br />Copyright ©  "+ DateTime.Now.Year + @" Health Care Beauty</div>
                                                         <div style='margin-top:20px;'><a href='https://www.healthcarebeauty.in' target='_blank' style='text-decoration:none;color:#828282;'><span style='color:darkblue;'>www.healthcarebeauty.in</span></a>.</div>
                                      
                                                      </div>
                                                   </td>
                                                </tr>
                                             </table>
                                          </td>
                                       </tr>
                                    </table>
                                 </td>
                              </tr>
                           </table>
                        </td>
                     </tr>
                  </table>
               </td>
            </tr>
         </table>
      </center>
   </body>
</html>";

            #endregion
            MailMessage mail = new MailMessage();
            mail.To.Add(email);
            mail.From = new MailAddress(ConfigurationManager.AppSettings["from"], "Health Care Beauty");
            mail.Subject = "Health Care Beauty - Order Confirmation";

            mail.Body = mailbody;

            mail.IsBodyHtml = true;
            SmtpClient smtp = new SmtpClient();

            smtp.Host = ConfigurationManager.AppSettings["host"];
            smtp.Port = Convert.ToInt32(ConfigurationManager.AppSettings["port"]);
            smtp.Credentials = new System.Net.NetworkCredential
                   (ConfigurationManager.AppSettings["userName"], ConfigurationManager.AppSettings["password"]);

            smtp.EnableSsl = Convert.ToBoolean(ConfigurationManager.AppSettings["enableSsl"]);
            await Task.Run(() => smtp.Send(mail));
            return 0;
        }
        catch (Exception exx)
        {
            CommonClass.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BookingConfirmed", exx.Message);
            return 0;
        }
    }

    public static async Task<int> BookingConfirmedAdmin(string oid, string productTable, string name, string email, string mobile, string paidAmount, string hno, string loc, string city, string pin, string date)
    {
        try
        {
            #region mailbody
            string mailbody = @"<!DOCTYPE HTML PUBLIC '-//W3C//DTD XHTML 1.0 Strict//EN' 'http://www.w3.org/TR/xhtml1/DTD/xhtml1-strict.dtd'>
<html xmlns='http://www.w3.org/1999/xhtml'>
   <head>
      <meta http-equiv='Content-Type' content='text/html; charset=UTF-8' />
      <meta name='viewport' content='width=device-width, initial-scale=1.0' />
      <meta http-equiv='X-UA-Compatible' content='IE=edge,chrome=1' />
      <meta name='format-detection' content='telephone=no' />
      <title>Health Care Beauty</title>
       <link rel='stylesheet'
          href='https://fonts.googleapis.com/css?family=Tangerine'>
      <link rel='shortcut icon' href='feb.png' />
      <style type='text/css'>
        hr {
   
    height: 1px;
    
    background-color: #bf7506;
    border: none;
}
         html {
         background-color: #FFF;
         margin: 0;
         padding: 0;
         }
         @import url('https://fonts.googleapis.com/css?family=Roboto');
         body, #bodyTable, #bodyCell, #bodyCell {
         height: 100% !important;
         margin: 0;
         padding: 0;
         width: 100% !important;
         font-family: 'Roboto', sans-serif;
         }
         table {
         border-collapse: collapse;
         }
         table[id=bodyTable] {
         width: 100% !important;
         margin: auto;
         max-width: 500px !important;
         color: #7A7A7A;
         font-weight: normal;
         }
         img, a img {
         border: 0;
         outline: none;
         text-decoration: none;
         height: auto;
         line-height: 100%;
         }
         /*a {
         text-decoration: none !important;
         border-bottom: 1px solid;
         }*/
         h1, h2, h3, h4, h5, h6 {
         color: #5F5F5F;
         font-weight: normal;
         font-family: 'Roboto', sans-serif;
         font-size: 20px;
         line-height: 125%;
         text-align: Left;
         letter-spacing: normal;
         margin-top: 0;
         margin-right: 0;
         margin-bottom: 10px;
         margin-left: 0;
         padding-top: 0;
         padding-bottom: 0;
         padding-left: 0;
         padding-right: 0;
         }
         .ReadMsgBody {
         width: 100%;
         }
         .ExternalClass {
         width: 100%;
         }
         .ExternalClass, .ExternalClass p, .ExternalClass span, .ExternalClass font, .ExternalClass td, .ExternalClass div {
         line-height: 100%;
         }
         table, td {
         mso-table-lspace: 0pt;
         mso-table-rspace: 0pt;
         }
         #outlook a {
         padding: 0;
         }
         img {
         -ms-interpolation-mode: bicubic;
         display: block;
         outline: none;
         text-decoration: none;
         }
         body, table, td, p, a, li, blockquote {
         -ms-text-size-adjust: 100%;
         -webkit-text-size-adjust: 100%;
         font-weight: normal !important;
         }
         .ExternalClass td[class='ecxflexibleContainerBox'] h3 {
         padding-top: 10px !important;
         }
         h1 {
         display: block;
         font-size: 26px;
         font-style: normal;
         font-weight: normal;
         line-height: 100%;
         }
         h2 {
         display: block;
         font-size: 20px;
         font-style: normal;
         font-weight: normal;
         line-height: 120%;
         }
         h3 {
         display: block;
         font-size: 17px;
         font-style: normal;
         font-weight: normal;
         line-height: 110%;
         }
         h4 {
         display: block;
         font-size: 18px;
         font-style: italic;
         font-weight: normal;
         line-height: 100%;
         }
         .flexibleImage {
         height: auto;
         }
         .linkRemoveBorder {
         border-bottom: 0 !important;
         }
         table[class=flexibleContainerCellDivider] {
         padding-bottom: 0 !important;
         padding-top: 0 !important;
         }
         body, #bodyTable {
         background-color: #E1E1E1;
         }
         #emailHeader {
         background-color: #fff;
         }
         #emailBody {
         background-color: #FFFFFF;
         }
         #emailFooter {
         background-color: #E1E1E1;
         }
         .nestedContainer {
         background-color: #F8F8F8;
         border: 1px solid #CCCCCC;
         }
         .emailButton {
         background-color: #205478;
         border-collapse: separate;
         }
         .buttonContent {
         color: #FFFFFF;
         font-family: Helvetica;
         font-size: 18px;
         font-weight: bold;
         line-height: 100%;
         padding: 15px;
         text-align: center;
         }
         .buttonContent a {
         color: #FFFFFF;
         display: block;
         text-decoration: none !important;
         border: 0 !important;
         }
         .emailCalendar {
         background-color: #FFFFFF;
         border: 1px solid #CCCCCC;
         }
         .emailCalendarMonth {
         background-color: #205478;
         color: #FFFFFF;
         font-family: 'Roboto', sans-serif;
         font-size: 16px;
         font-weight: bold;
         padding-top: 10px;
         padding-bottom: 10px;
         text-align: center;
         }
         .emailCalendarDay {
         color: #205478;
         font-family: 'Roboto', sans-serif;
         font-size: 60px;
         font-weight: bold;
         line-height: 100%;
         padding-top: 20px;
         padding-bottom: 20px;
         text-align: center;
         }
         .imageContentText {
         margin-top: 10px;
         line-height: 0;
         }
         .imageContentText a {
         line-height: 0;
         }
         #invisibleIntroduction {
         display: none !important;
         }
         span[class=ios-color-hack] a {
         color: #275100 !important;
         text-decoration: none !important;
         }
         span[class=ios-color-hack2] a {
         color: #205478 !important;
         text-decoration: none !important;
         }
         span[class=ios-color-hack3] a {
         color: #8B8B8B !important;
         text-decoration: none !important;
         }
         .a[href^='tel'], a[href^='sms'] {
         text-decoration: none !important;
         color: #606060 !important;
         pointer-events: none !important;
         cursor: default !important;
         }
         .mobile_link a[href^='tel'], .mobile_link a[href^='sms'] {
         text-decoration: none !important;
         color: #606060 !important;
         pointer-events: auto !important;
         cursor: default !important;
         }
         @media only screen and (max-width: 480px) {
         body {
         width: 100% !important;
         min-width: 100% !important;
         }
         table[id='emailHeader'],
         table[id='emailBody'],
         table[id='emailFooter'],
         table[class='flexibleContainer'],
         td[class='flexibleContainerCell'] {
         width: 100% !important;
         }
         td[class='flexibleContainerBox'], td[class='flexibleContainerBox'] table {
         display: block;
         width: 100%;
         text-align: left;
         }
         td[class='imageContent'] img {
         height: auto !important;
         width: 100% !important;
         max-width: 100% !important;
         }
         img[class='flexibleImage'] {
         height: auto !important;
         width: 100% !important;
         max-width: 100% !important;
         }
         img[class='flexibleImageSmall'] {
         height: auto !important;
         width: auto !important;
         }
         table[class='flexibleContainerBoxNext'] {
         padding-top: 10px !important;
         }
         table[class='emailButton'] {
         width: 100% !important;
         }
         td[class='buttonContent'] {
         padding: 0 !important;
         }
         td[class='buttonContent'] a {
         padding: 15px !important;
         }
         }
         @media only screen and (-webkit-device-pixel-ratio:.75) {
         }
         @media only screen and (-webkit-device-pixel-ratio:1) {
         }
         @media only screen and (-webkit-device-pixel-ratio:1.5) {
         }
         @media only screen and (min-device-width : 320px) and (max-device-width:568px) {
         }
         .blink_text {
         -webkit-animation-name: blinker;
         -webkit-animation-duration: 2s;
         -webkit-animation-timing-function: linear;
         -webkit-animation-iteration-count: infinite;
         -moz-animation-name: blinker;
         -moz-animation-duration: 2s;
         -moz-animation-timing-function: linear;
         -moz-animation-iteration-count: infinite;
         animation-name: blinker;
         animation-duration: 2s;
         animation-timing-function: linear;
         animation-iteration-count: infinite;
         color: white;
         }
         @-moz-keyframes blinker {  
         0% { opacity: 1.0; }
         50% { opacity: 0.0; }
         100% { opacity: 1.0; }
         }
         @-webkit-keyframes blinker {  
         0% { opacity: 1.0; }
         50% { opacity: 0.0; }
         100% { opacity: 1.0; }
         }
         @keyframes blinker {  
         0% { opacity: 1.0; }
         50% { opacity: 0.0; }
         100% { opacity: 1.0; }
         }
      </style>
   </head>
   <body bgcolor='#E1E1E1' leftmargin='0' marginwidth='0' topmargin='0' marginheight='0' offset='0'>
      <center style='background-color:#E1E1E1;'>
         <table border='0' cellpadding='0' cellspacing='0' height='100%' width='100%' id='bodyTable' style='table-layout: fixed;max-width:100% !important;width: 100% !important;min-width: 100% !important;'>
            <tr>
               <td align='center' valign='top' id='bodyCell'>
                  <table bgcolor='#fff' border='0' cellpadding='0' cellspacing='0' width='600' id='emailHeader' style=' border-top: 2px solid #7a7a7a;border-left: 2px solid #7a7a7a;border-right: 2px solid #7a7a7a;'>
                     <tr>
                        <td align='center' valign='top'>
                           <table border='0' cellpadding='0' cellspacing='0' width='100%'>
                              <tr>
                                 <td align='center' valign='top'>
                                    <table border='0' cellpadding='10' cellspacing='0' width='600' class='flexibleContainer'>
                                       <tr>
                                          <td valign='top' width='600' class='flexibleContainerCell'>
                                             <table align='left' border='0' cellpadding='0' cellspacing='0' width='100%'>
                                                <tr>
                                                   <td align='right' valign='middle' class='flexibleContainerBox'>
                                                      <table border='0' cellpadding='0' cellspacing='0' width='100%' style='max-width:100%;'>
                                                         <tr>
                                                            <td style='width:60%' align='left' class='textContent'>
                                                               <div style='font-family:Helvetica,Arial,sans-serif;font-size:13px;color:#828282;text-align:center;line-height:120%;'>
                                                                  <a href='#'  style='text-decoration:none;border-bottom:1px solid #828282;color:#828282;'><span style='color:#828282;'><img  style='height: 100px;' src='https://www.healthcarebeauty.in/images/logo.png' /></span></a>
                                                               </div>
                                                            </td>
                                                            <td align='left' class='textContent'>
                                                                <p style='color: #d6962f'>Order Details</p>
                                                                <p style='color: #d6962f'>Order: " + oid + @"</p>
                                                                <p style='color: #d6962f'>Ordered Date: " + Convert.ToDateTime(date).ToString("dd/MMM/yyyy") + @"</p>
                                                                
                                                            </td>
                                                         </tr>
                                                      </table>
                                                   </td>
                                                </tr>
                                             </table>
                                          </td>
                                       </tr>
                                    </table>
                                 </td>
                              </tr>
                           </table>
                        </td>
                     </tr>
                  </table>
                  <table bgcolor='#FFFFFF' border='0' cellpadding='0' cellspacing='0' width='600' id='emailBody' style='border-left: 2px solid #7a7a7a;
                     border-right: 2px solid #7a7a7a;
                     border-bottom: 2px solid #7a7a7a;'>                    
                     <tr>
                        <td align='center' valign='top'>
                           <table border='0' cellpadding='0' cellspacing='0' width='100%' bgcolor='#fff'>
                              <tr>
                                 <td align='center' valign='top'>
                                    <table border='0' cellpadding='0' cellspacing='0' width='600' class='flexibleContainer'>
                                       <tr>
                                          <td align='center' valign='top' width='500' class='flexibleContainerCell'>
                                             <table border='0' cellpadding='30' cellspacing='0' width='100%'>
                                                <tr>
                                                   <td align='center' valign='top'>
                                                      <table border='0' cellpadding='0' cellspacing='0' width='100%'>
                                                         <tr>
                                                            <td valign='top' class='textContent'>
                                                               <h3 mc:edit='header' style='color:#333;line-height:125%;font-size:20px;font-weight:normal;margin-top:0;margin-bottom:15px;text-align:left;'>Dear Admin</h3>
                                                               <div mc:edit='body' style='text-align:left;font-size:15px;margin-bottom:0;color:#333;line-height:135%;text-align:justify;'>
                                                                  <p style='font-size:16px;color:#000;line-height:24px;'>You have received an order from the healthcarebeauty.in website</p>
                                                                  <p>If you would like to view this order, please visit at https://www.healthcarebeauty.in/admin</p>
                                                                  <hr>
                                                                  <ul style='list-style: none;padding: 0;
'>
                                                                    <p><b>The order will be shipped to</b></p>
                                                                     <li style='font-size:15px;margin-bottom:10px;'> <span >Name : " + name + @"</span></li>
  <li style='font-size:15px;margin-bottom:10px;'> <span >Contact : " + mobile + @"</span></li>
  <li style='font-size:15px;margin-bottom:10px;'> <span >Email : " + email + @"</span></li>
                                                                     <li style='font-size:15px;margin-bottom:10px;'><span >" + hno + @",</span></li>
                                                                     <li style='font-size:15px;margin-bottom:10px;'><span >" + loc + @",</span> </li>
                                                                     <li><span >" + city + @", Pincode:" + pin + @" </span> </li>
                                                                  </ul>
                                                                  <hr>
                                                                  <p style='font-weight:600;font-size:18px;'>Order Details</p>
                                                                 " + productTable + @"<br>
                                                                  <h3 style='font-size:15px;margin-top:18px;font-weight:600;margin-bottom:15px;'>Regards,</h3>
                                                                  <p>HealthCareBeauty Team<br>WebMaster</p> 
                                                               </div>
                                                            </td>
                                                         </tr>
                                                      </table>
                                                   </td>
                                                </tr>
                                             </table>
                                          </td>
                                       </tr>
                                    </table>
                                 </td>
                              </tr>
                           </table>
                        </td>
                     </tr>
                     
                  </table>
                  <table bgcolor='#E1E1E1' border='0' cellpadding='0' cellspacing='0' width='500' id='Table1'>
                     <tr>
                        <td align='center' valign='top'>
                           <table border='0' cellpadding='0' cellspacing='0' width='100%'>
                              <tr>
                                 <td align='center' valign='top'>
                                    <table border='0' cellpadding='0' cellspacing='0' width='500' class='flexibleContainer'>
                                       <tr>
                                          <td align='center' valign='top' width='500' class='flexibleContainerCell'>
                                             <table border='0' cellpadding='30' cellspacing='0' width='100%'>
                                                <tr>
                                                   <td valign='top' style='padding:20px 0px 0px 0px' bgcolor='#E1E1E1'>
                                                      <div class='clearfix'></div>
                                                      <div style='font-family:Helvetica,Arial,sans-serif;font-size:13px;color:#828282;text-align:center;line-height:120%;width:50px;margin:0px auto;'>
                                                         <center><a href='https://www.facebook.com/BestHealthCareBeauty' target='_blank'><img src='https://www.healthcarebeauty.in/images/fb.png' style='width:30px;margin-right:5px;height:30px;' /></a></center>
                                                      </div>
                                                   </td>
                                                   <td valign='top' style='padding:20px 0px 0px 0px' bgcolor='#E1E1E1'>
                                                      <div class='clearfix'></div>
                                                      <div style='font-family:Helvetica,Arial,sans-serif;font-size:13px;color:#828282;text-align:center;line-height:120%;width:50px;margin:0px auto;'>
                                                         <center><a href='#' target='_blank'><img src='https://www.healthcarebeauty.in/images/in.png' style='width:30px;margin-right:5px;height:30px;' /></a></center>
                                                      </div>
                                                   </td>
                                                   <td valign='top' style='padding:20px 0px 0px 0px' bgcolor='#E1E1E1'>
                                                      <div class='clearfix'></div>
                                                      <div style='font-family:Helvetica,Arial,sans-serif;font-size:13px;color:#828282;text-align:center;line-height:120%;width:50px;margin:0px auto;'>
                                                         <center><a href='https://api.whatsapp.com/send?1=pt_BR&phone=918960443238' target='_blank'><img src='https://www.healthcarebeauty.in/images/whatsapp.png' style='width:30px;margin-right:5px;height:30px;' /></a></center>
                                                      </div>
                                                   </td>
                                                   <td valign='top' style='padding:20px 0px 0px 0px' bgcolor='#E1E1E1'>
                                                      <div class='clearfix'></div>
                                                      <div style='font-family:Helvetica,Arial,sans-serif;font-size:13px;color:#828282;text-align:center;line-height:120%;width:50px;margin:0px auto;'>
                                                         <center><a href='#' target='_blank'><img src='https://www.healthcarebeauty.in/images/li.png' style='width:30px;margin-right:5px;height:30px;' /></a></center>
                                                      </div>
                                                   </td>
                                                </tr>
                                             </table>
                                          </td>
                                       </tr>
                                    </table>
                                 </td>
                              </tr>
                           </table>
                        </td>
                     </tr>
                  </table>
                  <table bgcolor='#E1E1E1' border='0' cellpadding='0' cellspacing='0' width='500' id='emailFooter'>
                     <tr>
                        <td align='center' valign='top' style='padding-top:0px;'>
                           <table border='0' cellpadding='0' cellspacing='0' width='100%'>
                              <tr>
                                 <td align='center' valign='top'>
                                    <table border='0' cellpadding='0' cellspacing='0' width='500' class='flexibleContainer'>
                                       <tr>
                                          <td align='center' valign='top' width='500' class='flexibleContainerCell'>
                                             <table border='0' cellpadding='30' cellspacing='0' width='100%'>
                                                <tr>
                                                   <td valign='top' bgcolor='#E1E1E1' style='padding-top:20px;'>
                                                      <div class='clearfix'></div>
                                                      <div style='font-family:Helvetica,Arial,sans-serif;font-size:13px;color:#828282;text-align:center;line-height:120%;'>
                                                           <div>HealthCareBeauty Products<br />Etrade Solutions,<br/>Bangalore,<br />Karnataka, 560048. <br /><br />Copyright © "+ DateTime.Now.Year + @" Health Care Beauty</div>
                                                         <div style='margin-top:20px;'><a href='https://www.healthcarebeauty.in' target='_blank' style='text-decoration:none;color:#828282;'><span style='color:darkblue;'>www.healthcarebeauty.in</span></a>.</div>
                                                      </div>
                                                   </td>
                                                </tr>
                                             </table>
                                          </td>
                                       </tr>
                                    </table>
                                 </td>
                              </tr>
                           </table>
                        </td>
                     </tr>
                  </table>
               </td>
            </tr>
         </table>
      </center>
   </body>
</html>";
            #endregion

            MailMessage mail = new MailMessage();
            mail.To.Add(ConfigurationManager.AppSettings["ToMail"]);
            mail.From = new MailAddress(ConfigurationManager.AppSettings["from"], "Health Care Beauty");
            mail.Subject = "Health Care Beauty - Order Confirmation";

            mail.Body = mailbody;

            mail.IsBodyHtml = true;
            SmtpClient smtp = new SmtpClient();

            smtp.Host = ConfigurationManager.AppSettings["host"];
            smtp.Port = Convert.ToInt32(ConfigurationManager.AppSettings["port"]);
            smtp.Credentials = new System.Net.NetworkCredential
                   (ConfigurationManager.AppSettings["userName"], ConfigurationManager.AppSettings["password"]);

            smtp.EnableSsl = Convert.ToBoolean(ConfigurationManager.AppSettings["enableSsl"]);
            await Task.Run(() => smtp.Send(mail));
            return 1;
        }
        catch (Exception exx)
        {

            return 0;
        }
    }

    public static int SendMailOutForDelivery(string oid, string productTable, string name, string email, string mobile, string paidAmount, string hno, string loc, string city, string pin, string date)
    {
        try
        {
            #region mailbody
            string mailbody = @"<!DOCTYPE HTML PUBLIC '-//W3C//DTD XHTML 1.0 Strict//EN' 'http://www.w3.org/TR/xhtml1/DTD/xhtml1-strict.dtd'>
<html xmlns='http://www.w3.org/1999/xhtml'>
   <head>
      <meta http-equiv='Content-Type' content='text/html; charset=UTF-8' />
      <meta name='viewport' content='width=device-width, initial-scale=1.0' />
      <meta http-equiv='X-UA-Compatible' content='IE=edge,chrome=1' />
      <meta name='format-detection' content='telephone=no' />
      <title>Health Care Beauty</title>
       <link rel='stylesheet'
          href='https://fonts.googleapis.com/css?family=Tangerine'>
      <link rel='shortcut icon' href='feb.png' />
      <style type='text/css'>
        hr {
   
    height: 1px;
    
    background-color: #bf7506;
    border: none;
}
         html {
         background-color: #FFF;
         margin: 0;
         padding: 0;
         }
         @import url('https://fonts.googleapis.com/css?family=Roboto');
         body, #bodyTable, #bodyCell, #bodyCell {
         height: 100% !important;
         margin: 0;
         padding: 0;
         width: 100% !important;
         font-family: 'Roboto', sans-serif;
         }
         table {
         border-collapse: collapse;
         }
         table[id=bodyTable] {
         width: 100% !important;
         margin: auto;
         max-width: 500px !important;
         color: #7A7A7A;
         font-weight: normal;
         }
         img, a img {
         border: 0;
         outline: none;
         text-decoration: none;
         height: auto;
         line-height: 100%;
         }
         /*a {
         text-decoration: none !important;
         border-bottom: 1px solid;
         }*/
         h1, h2, h3, h4, h5, h6 {
         color: #5F5F5F;
         font-weight: normal;
         font-family: 'Roboto', sans-serif;
         font-size: 20px;
         line-height: 125%;
         text-align: Left;
         letter-spacing: normal;
         margin-top: 0;
         margin-right: 0;
         margin-bottom: 10px;
         margin-left: 0;
         padding-top: 0;
         padding-bottom: 0;
         padding-left: 0;
         padding-right: 0;
         }
         .ReadMsgBody {
         width: 100%;
         }
         .ExternalClass {
         width: 100%;
         }
         .ExternalClass, .ExternalClass p, .ExternalClass span, .ExternalClass font, .ExternalClass td, .ExternalClass div {
         line-height: 100%;
         }
         table, td {
         mso-table-lspace: 0pt;
         mso-table-rspace: 0pt;
         }
         #outlook a {
         padding: 0;
         }
         img {
         -ms-interpolation-mode: bicubic;
         display: block;
         outline: none;
         text-decoration: none;
         }
         body, table, td, p, a, li, blockquote {
         -ms-text-size-adjust: 100%;
         -webkit-text-size-adjust: 100%;
         font-weight: normal !important;
         }
         .ExternalClass td[class='ecxflexibleContainerBox'] h3 {
         padding-top: 10px !important;
         }
         h1 {
         display: block;
         font-size: 26px;
         font-style: normal;
         font-weight: normal;
         line-height: 100%;
         }
         h2 {
         display: block;
         font-size: 20px;
         font-style: normal;
         font-weight: normal;
         line-height: 120%;
         }
         h3 {
         display: block;
         font-size: 17px;
         font-style: normal;
         font-weight: normal;
         line-height: 110%;
         }
         h4 {
         display: block;
         font-size: 18px;
         font-style: italic;
         font-weight: normal;
         line-height: 100%;
         }
         .flexibleImage {
         height: auto;
         }
         .linkRemoveBorder {
         border-bottom: 0 !important;
         }
         table[class=flexibleContainerCellDivider] {
         padding-bottom: 0 !important;
         padding-top: 0 !important;
         }
         body, #bodyTable {
         background-color: #E1E1E1;
         }
         #emailHeader {
         background-color: #fff;
         }
         #emailBody {
         background-color: #FFFFFF;
         }
         #emailFooter {
         background-color: #E1E1E1;
         }
         .nestedContainer {
         background-color: #F8F8F8;
         border: 1px solid #CCCCCC;
         }
         .emailButton {
         background-color: #205478;
         border-collapse: separate;
         }
         .buttonContent {
         color: #FFFFFF;
         font-family: Helvetica;
         font-size: 18px;
         font-weight: bold;
         line-height: 100%;
         padding: 15px;
         text-align: center;
         }
         .buttonContent a {
         color: #FFFFFF;
         display: block;
         text-decoration: none !important;
         border: 0 !important;
         }
         .emailCalendar {
         background-color: #FFFFFF;
         border: 1px solid #CCCCCC;
         }
         .emailCalendarMonth {
         background-color: #205478;
         color: #FFFFFF;
         font-family: 'Roboto', sans-serif;
         font-size: 16px;
         font-weight: bold;
         padding-top: 10px;
         padding-bottom: 10px;
         text-align: center;
         }
         .emailCalendarDay {
         color: #205478;
         font-family: 'Roboto', sans-serif;
         font-size: 60px;
         font-weight: bold;
         line-height: 100%;
         padding-top: 20px;
         padding-bottom: 20px;
         text-align: center;
         }
         .imageContentText {
         margin-top: 10px;
         line-height: 0;
         }
         .imageContentText a {
         line-height: 0;
         }
         #invisibleIntroduction {
         display: none !important;
         }
         span[class=ios-color-hack] a {
         color: #275100 !important;
         text-decoration: none !important;
         }
         span[class=ios-color-hack2] a {
         color: #205478 !important;
         text-decoration: none !important;
         }
         span[class=ios-color-hack3] a {
         color: #8B8B8B !important;
         text-decoration: none !important;
         }
         .a[href^='tel'], a[href^='sms'] {
         text-decoration: none !important;
         color: #606060 !important;
         pointer-events: none !important;
         cursor: default !important;
         }
         .mobile_link a[href^='tel'], .mobile_link a[href^='sms'] {
         text-decoration: none !important;
         color: #606060 !important;
         pointer-events: auto !important;
         cursor: default !important;
         }
         @media only screen and (max-width: 480px) {
         body {
         width: 100% !important;
         min-width: 100% !important;
         }
         table[id='emailHeader'],
         table[id='emailBody'],
         table[id='emailFooter'],
         table[class='flexibleContainer'],
         td[class='flexibleContainerCell'] {
         width: 100% !important;
         }
         td[class='flexibleContainerBox'], td[class='flexibleContainerBox'] table {
         display: block;
         width: 100%;
         text-align: left;
         }
         td[class='imageContent'] img {
         height: auto !important;
         width: 100% !important;
         max-width: 100% !important;
         }
         img[class='flexibleImage'] {
         height: auto !important;
         width: 100% !important;
         max-width: 100% !important;
         }
         img[class='flexibleImageSmall'] {
         height: auto !important;
         width: auto !important;
         }
         table[class='flexibleContainerBoxNext'] {
         padding-top: 10px !important;
         }
         table[class='emailButton'] {
         width: 100% !important;
         }
         td[class='buttonContent'] {
         padding: 0 !important;
         }
         td[class='buttonContent'] a {
         padding: 15px !important;
         }
         }
         @media only screen and (-webkit-device-pixel-ratio:.75) {
         }
         @media only screen and (-webkit-device-pixel-ratio:1) {
         }
         @media only screen and (-webkit-device-pixel-ratio:1.5) {
         }
         @media only screen and (min-device-width : 320px) and (max-device-width:568px) {
         }
         .blink_text {
         -webkit-animation-name: blinker;
         -webkit-animation-duration: 2s;
         -webkit-animation-timing-function: linear;
         -webkit-animation-iteration-count: infinite;
         -moz-animation-name: blinker;
         -moz-animation-duration: 2s;
         -moz-animation-timing-function: linear;
         -moz-animation-iteration-count: infinite;
         animation-name: blinker;
         animation-duration: 2s;
         animation-timing-function: linear;
         animation-iteration-count: infinite;
         color: white;
         }
         @-moz-keyframes blinker {  
         0% { opacity: 1.0; }
         50% { opacity: 0.0; }
         100% { opacity: 1.0; }
         }
         @-webkit-keyframes blinker {  
         0% { opacity: 1.0; }
         50% { opacity: 0.0; }
         100% { opacity: 1.0; }
         }
         @keyframes blinker {  
         0% { opacity: 1.0; }
         50% { opacity: 0.0; }
         100% { opacity: 1.0; }
         }
      </style>
   </head>
   <body bgcolor='#E1E1E1' leftmargin='0' marginwidth='0' topmargin='0' marginheight='0' offset='0'>
      <center style='background-color:#E1E1E1;'>
         <table border='0' cellpadding='0' cellspacing='0' height='100%' width='100%' id='bodyTable' style='table-layout: fixed;max-width:100% !important;width: 100% !important;min-width: 100% !important;'>
            <tr>
               <td align='center' valign='top' id='bodyCell'>
                  <table bgcolor='#fff' border='0' cellpadding='0' cellspacing='0' width='600' id='emailHeader' style=' border-top: 2px solid #7a7a7a;border-left: 2px solid #7a7a7a;border-right: 2px solid #7a7a7a;'>
                     <tr>
                        <td align='center' valign='top'>
                           <table border='0' cellpadding='0' cellspacing='0' width='100%'>
                              <tr>
                                 <td align='center' valign='top'>
                                    <table border='0' cellpadding='10' cellspacing='0' width='600' class='flexibleContainer'>
                                       <tr>
                                          <td valign='top' width='600' class='flexibleContainerCell'>
                                             <table align='left' border='0' cellpadding='0' cellspacing='0' width='100%'>
                                                <tr>
                                                   <td align='right' valign='middle' class='flexibleContainerBox'>
                                                      <table border='0' cellpadding='0' cellspacing='0' width='100%' style='max-width:100%;'>
                                                         <tr>
                                                            <td style='width:60%' align='left' class='textContent'>
                                                               <div style='font-family:Helvetica,Arial,sans-serif;font-size:13px;color:#828282;text-align:center;line-height:120%;'>
                                                                  <a href='#'  style='text-decoration:none;border-bottom:1px solid #828282;color:#828282;'><span style='color:#828282;'><img  style='height: 100px;' src='https://www.healthcarebeauty.in/images/logo.png' /></span></a>
                                                               </div>
                                                            </td>
                                                            <td align='left' class='textContent'>
                                                                <p style='color: #d6962f'>Order Details</p>
                                                                <p style='color: #d6962f'>Order: " + oid + @"</p>
                                                                <p style='color: #d6962f'>Ordered Date: " + Convert.ToDateTime(date).ToString("dd/MMM/yyyy") + @"</p>
                                                                <p style='color: #d6962f'>Payment Status: Paid</p>
                                                            </td>
                                                         </tr>
                                                      </table>
                                                   </td>
                                                </tr>
                                             </table>
                                          </td>
                                       </tr>
                                    </table>
                                 </td>
                              </tr>
                           </table>
                        </td>
                     </tr>
                  </table>
                  <table bgcolor='#FFFFFF' border='0' cellpadding='0' cellspacing='0' width='600' id='emailBody' style='border-left: 2px solid #7a7a7a;
                     border-right: 2px solid #7a7a7a;
                     border-bottom: 2px solid #7a7a7a;'>                    
                     <tr>
                        <td align='center' valign='top'>
                           <table border='0' cellpadding='0' cellspacing='0' width='100%' bgcolor='#fff'>
                              <tr>
                                 <td align='center' valign='top'>
                                    <table border='0' cellpadding='0' cellspacing='0' width='600' class='flexibleContainer'>
                                       <tr>
                                          <td align='center' valign='top' width='500' class='flexibleContainerCell'>
                                             <table border='0' cellpadding='30' cellspacing='0' width='100%'>
                                                <tr>
                                                   <td align='center' valign='top'>
                                                      <table border='0' cellpadding='0' cellspacing='0' width='100%'>
                                                         <tr>
                                                            <td valign='top' class='textContent'>
                                                               <h3 mc:edit='header' style='color:#333;line-height:125%;font-size:20px;font-weight:normal;margin-top:0;margin-bottom:15px;text-align:left;'>Dear " + name + @"</h3>
                                                               <div mc:edit='body' style='text-align:left;font-size:15px;margin-bottom:0;color:#333;line-height:135%;text-align:justify;'>
                                                                  <p style='font-size:16px;color:#000;line-height:24px;'>Your Order: " + oid + @" is out for dispatch</p><br />
                                                                   
                                                                      <p>We express respect and veneration to all our customers & we are always ready to help you with advice & guidance - big or small, just send us an Email: <b>info@healthcarebeauty.in</b>  or give a call at <b>+91 8960443238</b> and we will be happy to help!</p>  <br>                                                                    
  <h3 style='font-size:15px;margin-top:18px;font-weight:600;margin-bottom:15px;'>Regards,</h3>
                                                                  <p>HealthCareBeauty Team<br>WebMaster</p> 
                                                               </div>
                                                            </td>
                                                         </tr>
                                                      </table>
                                                   </td>
                                                </tr>
                                             </table>
                                          </td>
                                       </tr>
                                    </table>
                                 </td>
                              </tr>
                           </table>
                        </td>
                     </tr>                  
                  </table>
                  <table bgcolor='#E1E1E1' border='0' cellpadding='0' cellspacing='0' width='500' id='Table1'>
                     <tr>
                        <td align='center' valign='top'>
                           <table border='0' cellpadding='0' cellspacing='0' width='100%'>
                              <tr>
                                 <td align='center' valign='top'>
                                    <table border='0' cellpadding='0' cellspacing='0' width='500' class='flexibleContainer'>
                                       <tr>
                                          <td align='center' valign='top' width='500' class='flexibleContainerCell'>
                                             <table border='0' cellpadding='30' cellspacing='0' width='100%'>
                                                <tr>
                                                   <td valign='top' style='padding:20px 0px 0px 0px' bgcolor='#E1E1E1'>
                                                      <div class='clearfix'></div>
                                                      <div style='font-family:Helvetica,Arial,sans-serif;font-size:13px;color:#828282;text-align:center;line-height:120%;width:50px;margin:0px auto;'>
                                                         <center><a href='https://www.facebook.com/BestHealthCareBeauty' target='_blank'><img src='https://www.healthcarebeauty.in/images/fb.png' style='width:30px;margin-right:5px;height:30px;' /></a></center>
                                                      </div>
                                                   </td>
                                                   <td valign='top' style='padding:20px 0px 0px 0px' bgcolor='#E1E1E1'>
                                                      <div class='clearfix'></div>
                                                      <div style='font-family:Helvetica,Arial,sans-serif;font-size:13px;color:#828282;text-align:center;line-height:120%;width:50px;margin:0px auto;'>
                                                         <center><a href='#' target='_blank'><img src='https://www.healthcarebeauty.in/images/in.png' style='width:30px;margin-right:5px;height:30px;' /></a></center>
                                                      </div>
                                                   </td>
                                                   <td valign='top' style='padding:20px 0px 0px 0px' bgcolor='#E1E1E1'>
                                                      <div class='clearfix'></div>
                                                      <div style='font-family:Helvetica,Arial,sans-serif;font-size:13px;color:#828282;text-align:center;line-height:120%;width:50px;margin:0px auto;'>
                                                         <center><a href='https://api.whatsapp.com/send?1=pt_BR&phone=918960443238' target='_blank'><img src='https://www.healthcarebeauty.in/images/whatsapp.png' style='width:30px;margin-right:5px;height:30px;' /></a></center>
                                                      </div>
                                                   </td>
                                                   <td valign='top' style='padding:20px 0px 0px 0px' bgcolor='#E1E1E1'>
                                                      <div class='clearfix'></div>
                                                      <div style='font-family:Helvetica,Arial,sans-serif;font-size:13px;color:#828282;text-align:center;line-height:120%;width:50px;margin:0px auto;'>
                                                         <center><a href='#' target='_blank'><img src='https://www.healthcarebeauty.in/images/li.png' style='width:30px;margin-right:5px;height:30px;' /></a></center>
                                                      </div>
                                                   </td>
                                                </tr>
                                             </table>
                                          </td>
                                       </tr>
                                    </table>
                                 </td>
                              </tr>
                           </table>
                        </td>
                     </tr>
                  </table>
                  <table bgcolor='#E1E1E1' border='0' cellpadding='0' cellspacing='0' width='500' id='emailFooter'>
                     <tr>
                        <td align='center' valign='top' style='padding-top:0px;'>
                           <table border='0' cellpadding='0' cellspacing='0' width='100%'>
                              <tr>
                                 <td align='center' valign='top'>
                                    <table border='0' cellpadding='0' cellspacing='0' width='500' class='flexibleContainer'>
                                       <tr>
                                          <td align='center' valign='top' width='500' class='flexibleContainerCell'>
                                             <table border='0' cellpadding='30' cellspacing='0' width='100%'>
                                                <tr>
                                                   <td valign='top' bgcolor='#E1E1E1' style='padding-top:20px;'>
                                                      <div class='clearfix'></div>
                                                      <div style='font-family:Helvetica,Arial,sans-serif;font-size:13px;color:#828282;text-align:center;line-height:120%;'>
                                                           <div>HealthCareBeauty Products<br /> Etrade Solutions,<br/> Bangalore,<br />Karnataka, 560048. <br /><br />Copyright © "+ DateTime.Now.Year + @" Health Care Beauty</div>
                                                         <div style='margin-top:20px;'><a href='https://www.healthcarebeauty.in' target='_blank' style='text-decoration:none;color:#828282;'><span style='color:darkblue;'>www.healthcarebeauty.in</span></a>.</div>
                                                    
                                                      </div>
                                                   </td>
                                                </tr>
                                             </table>
                                          </td>
                                       </tr>
                                    </table>
                                 </td>
                              </tr>
                           </table>
                        </td>
                     </tr>
                  </table>
               </td>
            </tr>
         </table>
      </center>
   </body>
</html>";
            #endregion
            MailMessage mail = new MailMessage();
            mail.To.Add(email);

            mail.From = new MailAddress(ConfigurationManager.AppSettings["from"], "Health Care Beauty Website");
            mail.Subject = "Health Care Beauty - Order in Process";

            mail.Body = mailbody;

            mail.IsBodyHtml = true;
            SmtpClient smtp = new SmtpClient();

            smtp.Host = ConfigurationManager.AppSettings["host"];
            smtp.Port = Convert.ToInt32(ConfigurationManager.AppSettings["port"]);
            smtp.Credentials = new System.Net.NetworkCredential
                   (ConfigurationManager.AppSettings["userName"], ConfigurationManager.AppSettings["password"]);

            smtp.EnableSsl = Convert.ToBoolean(ConfigurationManager.AppSettings["enableSsl"]);
            smtp.Send(mail);
            return 1;
        }
        catch (Exception exx)
        {
            return 0;
        }
    }

    public static int SendMailDelivered(string oid, string couname, string tno, string web, string name, string email)
    {
        try
        {
            #region mailbody
            string mailbody = @"<!DOCTYPE HTML PUBLIC '-//W3C//DTD XHTML 1.0 Strict//EN' 'http://www.w3.org/TR/xhtml1/DTD/xhtml1-strict.dtd'>
<html xmlns='http://www.w3.org/1999/xhtml'>
   <head>
      <meta http-equiv='Content-Type' content='text/html; charset=UTF-8' />
      <meta name='viewport' content='width=device-width, initial-scale=1.0' />
      <meta http-equiv='X-UA-Compatible' content='IE=edge,chrome=1' />
      <meta name='format-detection' content='telephone=no' />
      <title>Health Care Beauty</title>
       <link rel='stylesheet'
          href='https://fonts.googleapis.com/css?family=Tangerine'>
      <link rel='shortcut icon' href='feb.png' />
      <style type='text/css'>
        hr {
   
    height: 1px;
    
    background-color: #bf7506;
    border: none;
}
         html {
         background-color: #FFF;
         margin: 0;
         padding: 0;
         }
         @import url('https://fonts.googleapis.com/css?family=Roboto');
         body, #bodyTable, #bodyCell, #bodyCell {
         height: 100% !important;
         margin: 0;
         padding: 0;
         width: 100% !important;
         font-family: 'Roboto', sans-serif;
         }
         table {
         border-collapse: collapse;
         }
         table[id=bodyTable] {
         width: 100% !important;
         margin: auto;
         max-width: 500px !important;
         color: #7A7A7A;
         font-weight: normal;
         }
         img, a img {
         border: 0;
         outline: none;
         text-decoration: none;
         height: auto;
         line-height: 100%;
         }
         /*a {
         text-decoration: none !important;
         border-bottom: 1px solid;
         }*/
         h1, h2, h3, h4, h5, h6 {
         color: #5F5F5F;
         font-weight: normal;
         font-family: 'Roboto', sans-serif;
         font-size: 20px;
         line-height: 125%;
         text-align: Left;
         letter-spacing: normal;
         margin-top: 0;
         margin-right: 0;
         margin-bottom: 10px;
         margin-left: 0;
         padding-top: 0;
         padding-bottom: 0;
         padding-left: 0;
         padding-right: 0;
         }
         .ReadMsgBody {
         width: 100%;
         }
         .ExternalClass {
         width: 100%;
         }
         .ExternalClass, .ExternalClass p, .ExternalClass span, .ExternalClass font, .ExternalClass td, .ExternalClass div {
         line-height: 100%;
         }
         table, td {
         mso-table-lspace: 0pt;
         mso-table-rspace: 0pt;
         }
         #outlook a {
         padding: 0;
         }
         img {
         -ms-interpolation-mode: bicubic;
         display: block;
         outline: none;
         text-decoration: none;
         }
         body, table, td, p, a, li, blockquote {
         -ms-text-size-adjust: 100%;
         -webkit-text-size-adjust: 100%;
         font-weight: normal !important;
         }
         .ExternalClass td[class='ecxflexibleContainerBox'] h3 {
         padding-top: 10px !important;
         }
         h1 {
         display: block;
         font-size: 26px;
         font-style: normal;
         font-weight: normal;
         line-height: 100%;
         }
         h2 {
         display: block;
         font-size: 20px;
         font-style: normal;
         font-weight: normal;
         line-height: 120%;
         }
         h3 {
         display: block;
         font-size: 17px;
         font-style: normal;
         font-weight: normal;
         line-height: 110%;
         }
         h4 {
         display: block;
         font-size: 18px;
         font-style: italic;
         font-weight: normal;
         line-height: 100%;
         }
         .flexibleImage {
         height: auto;
         }
         .linkRemoveBorder {
         border-bottom: 0 !important;
         }
         table[class=flexibleContainerCellDivider] {
         padding-bottom: 0 !important;
         padding-top: 0 !important;
         }
         body, #bodyTable {
         background-color: #E1E1E1;
         }
         #emailHeader {
         background-color: #fff;
         }
         #emailBody {
         background-color: #FFFFFF;
         }
         #emailFooter {
         background-color: #E1E1E1;
         }
         .nestedContainer {
         background-color: #F8F8F8;
         border: 1px solid #CCCCCC;
         }
         .emailButton {
         background-color: #205478;
         border-collapse: separate;
         }
         .buttonContent {
         color: #FFFFFF;
         font-family: Helvetica;
         font-size: 18px;
         font-weight: bold;
         line-height: 100%;
         padding: 15px;
         text-align: center;
         }
         .buttonContent a {
         color: #FFFFFF;
         display: block;
         text-decoration: none !important;
         border: 0 !important;
         }
         .emailCalendar {
         background-color: #FFFFFF;
         border: 1px solid #CCCCCC;
         }
         .emailCalendarMonth {
         background-color: #205478;
         color: #FFFFFF;
         font-family: 'Roboto', sans-serif;
         font-size: 16px;
         font-weight: bold;
         padding-top: 10px;
         padding-bottom: 10px;
         text-align: center;
         }
         .emailCalendarDay {
         color: #205478;
         font-family: 'Roboto', sans-serif;
         font-size: 60px;
         font-weight: bold;
         line-height: 100%;
         padding-top: 20px;
         padding-bottom: 20px;
         text-align: center;
         }
         .imageContentText {
         margin-top: 10px;
         line-height: 0;
         }
         .imageContentText a {
         line-height: 0;
         }
         #invisibleIntroduction {
         display: none !important;
         }
         span[class=ios-color-hack] a {
         color: #275100 !important;
         text-decoration: none !important;
         }
         span[class=ios-color-hack2] a {
         color: #205478 !important;
         text-decoration: none !important;
         }
         span[class=ios-color-hack3] a {
         color: #8B8B8B !important;
         text-decoration: none !important;
         }
         .a[href^='tel'], a[href^='sms'] {
         text-decoration: none !important;
         color: #606060 !important;
         pointer-events: none !important;
         cursor: default !important;
         }
         .mobile_link a[href^='tel'], .mobile_link a[href^='sms'] {
         text-decoration: none !important;
         color: #606060 !important;
         pointer-events: auto !important;
         cursor: default !important;
         }
         @media only screen and (max-width: 480px) {
         body {
         width: 100% !important;
         min-width: 100% !important;
         }
         table[id='emailHeader'],
         table[id='emailBody'],
         table[id='emailFooter'],
         table[class='flexibleContainer'],
         td[class='flexibleContainerCell'] {
         width: 100% !important;
         }
         td[class='flexibleContainerBox'], td[class='flexibleContainerBox'] table {
         display: block;
         width: 100%;
         text-align: left;
         }
         td[class='imageContent'] img {
         height: auto !important;
         width: 100% !important;
         max-width: 100% !important;
         }
         img[class='flexibleImage'] {
         height: auto !important;
         width: 100% !important;
         max-width: 100% !important;
         }
         img[class='flexibleImageSmall'] {
         height: auto !important;
         width: auto !important;
         }
         table[class='flexibleContainerBoxNext'] {
         padding-top: 10px !important;
         }
         table[class='emailButton'] {
         width: 100% !important;
         }
         td[class='buttonContent'] {
         padding: 0 !important;
         }
         td[class='buttonContent'] a {
         padding: 15px !important;
         }
         }
         @media only screen and (-webkit-device-pixel-ratio:.75) {
         }
         @media only screen and (-webkit-device-pixel-ratio:1) {
         }
         @media only screen and (-webkit-device-pixel-ratio:1.5) {
         }
         @media only screen and (min-device-width : 320px) and (max-device-width:568px) {
         }
         .blink_text {
         -webkit-animation-name: blinker;
         -webkit-animation-duration: 2s;
         -webkit-animation-timing-function: linear;
         -webkit-animation-iteration-count: infinite;
         -moz-animation-name: blinker;
         -moz-animation-duration: 2s;
         -moz-animation-timing-function: linear;
         -moz-animation-iteration-count: infinite;
         animation-name: blinker;
         animation-duration: 2s;
         animation-timing-function: linear;
         animation-iteration-count: infinite;
         color: white;
         }
         @-moz-keyframes blinker {  
         0% { opacity: 1.0; }
         50% { opacity: 0.0; }
         100% { opacity: 1.0; }
         }
         @-webkit-keyframes blinker {  
         0% { opacity: 1.0; }
         50% { opacity: 0.0; }
         100% { opacity: 1.0; }
         }
         @keyframes blinker {  
         0% { opacity: 1.0; }
         50% { opacity: 0.0; }
         100% { opacity: 1.0; }
         }
      </style>
   </head>
   <body bgcolor='#E1E1E1' leftmargin='0' marginwidth='0' topmargin='0' marginheight='0' offset='0'>
      <center style='background-color:#E1E1E1;'>
         <table border='0' cellpadding='0' cellspacing='0' height='100%' width='100%' id='bodyTable' style='table-layout: fixed;max-width:100% !important;width: 100% !important;min-width: 100% !important;'>
            <tr>
               <td align='center' valign='top' id='bodyCell'>
                  <table bgcolor='#fff' border='0' cellpadding='0' cellspacing='0' width='600' id='emailHeader' style=' border-top: 2px solid #7a7a7a;border-left: 2px solid #7a7a7a;border-right: 2px solid #7a7a7a;'>
                     <tr>
                        <td align='center' valign='top'>
                           <table border='0' cellpadding='0' cellspacing='0' width='100%'>
                              <tr>
                                 <td align='center' valign='top'>
                                    <table border='0' cellpadding='10' cellspacing='0' width='600' class='flexibleContainer'>
                                       <tr>
                                          <td valign='top' width='600' class='flexibleContainerCell'>
                                             <table align='left' border='0' cellpadding='0' cellspacing='0' width='100%'>
                                                <tr>
                                                   <td align='right' valign='middle' class='flexibleContainerBox'>
                                                      <table border='0' cellpadding='0' cellspacing='0' width='100%' style='max-width:100%;'>
                                                         <tr>
                                                            <td align='left' class='textContent'>
                                                               <div style='font-family:Helvetica,Arial,sans-serif;font-size:13px;color:#828282;text-align:center;line-height:120%;'>
                                                                  <a href='#'  style='text-decoration:none;border-bottom:1px solid #828282;color:#828282;'><span style='color:#828282;'><img  style='height: 100px;' src='https://www.healthcarebeauty.in/images/logo.png' /></span></a>
                                                               </div>
                                                            </td>
                                                            
                                                         </tr>
                                                      </table>
                                                   </td>
                                                </tr>
                                             </table>
                                          </td>
                                       </tr>
                                    </table>
                                 </td>
                              </tr>
                           </table>
                        </td>
                     </tr>
                  </table>
                  <table bgcolor='#FFFFFF' border='0' cellpadding='0' cellspacing='0' width='600' id='emailBody' style='border-left: 2px solid #7a7a7a;
                     border-right: 2px solid #7a7a7a;
                     border-bottom: 2px solid #7a7a7a;'>                    
                     <tr>
                        <td align='center' valign='top'>
                           <table border='0' cellpadding='0' cellspacing='0' width='100%' bgcolor='#fff'>
                              <tr>
                                 <td align='center' valign='top'>
                                    <table border='0' cellpadding='0' cellspacing='0' width='600' class='flexibleContainer'>
                                       <tr>
                                          <td align='center' valign='top' width='500' class='flexibleContainerCell'>
                                             <table border='0' cellpadding='30' cellspacing='0' width='100%'>
                                                <tr>
                                                   <td align='center' valign='top'>
                                                      <table border='0' cellpadding='0' cellspacing='0' width='100%'>
                                                         <tr>
                                                            <td valign='top' class='textContent'>
                                                               <h3 mc:edit='header' style='color:#333;line-height:125%;font-size:20px;font-weight:normal;margin-top:0;margin-bottom:15px;text-align:left;'>Dear " + name + @"</h3>
                                                               <div mc:edit='body' style='text-align:left;font-size:15px;margin-bottom:0;color:#333;line-height:135%;text-align:justify;'>
                                                                  <p style='font-size:16px;color:#000;line-height:24px;'>Your Order : " + oid + @" is dispatched through " + couname + @".</p>
                                                                     <p>You can track your consignment at " + web + @" with tracking number " + tno + @".</p>
             <p>We express respect and veneration to all our customers & we are always ready to help you with advice & guidance - big or small, just send us an Email: <b>info@healthcarebeauty.in</b>  or give a call at <b>+91 8960443238</b> and we will be happy to help!</p>  <br>                                                                    
  <h3 style='font-size:15px;margin-top:18px;font-weight:600;margin-bottom:15px;'>Regards,</h3>
                                                                  <p>HealthCareBeauty Team<br>WebMaster</p>                                                               
                                                                    </div>
                                                            </td>
                                                         </tr>
                                                      </table>
                                                   </td>
                                                </tr>
                                             </table>
                                          </td>
                                       </tr>
                                    </table>
                                 </td>
                              </tr>
                           </table>
                        </td>
                     </tr>                  
                  </table>
                  <table bgcolor='#E1E1E1' border='0' cellpadding='0' cellspacing='0' width='500' id='Table1'>
                     <tr>
                        <td align='center' valign='top'>
                           <table border='0' cellpadding='0' cellspacing='0' width='100%'>
                              <tr>
                                 <td align='center' valign='top'>
                                    <table border='0' cellpadding='0' cellspacing='0' width='500' class='flexibleContainer'>
                                       <tr>
                                          <td align='center' valign='top' width='500' class='flexibleContainerCell'>
                                             <table border='0' cellpadding='30' cellspacing='0' width='100%'>
                                                <tr>
                                                   <td valign='top' style='padding:20px 0px 0px 0px' bgcolor='#E1E1E1'>
                                                      <div class='clearfix'></div>
                                                      <div style='font-family:Helvetica,Arial,sans-serif;font-size:13px;color:#828282;text-align:center;line-height:120%;width:50px;margin:0px auto;'>
                                                         <center><a href='https://www.facebook.com/BestHealthCareBeauty' target='_blank'><img src='https://www.healthcarebeauty.in/images/fb.png' style='width:30px;margin-right:5px;height:30px;' /></a></center>
                                                      </div>
                                                   </td>
                                                   <td valign='top' style='padding:20px 0px 0px 0px' bgcolor='#E1E1E1'>
                                                      <div class='clearfix'></div>
                                                      <div style='font-family:Helvetica,Arial,sans-serif;font-size:13px;color:#828282;text-align:center;line-height:120%;width:50px;margin:0px auto;'>
                                                         <center><a href='#' target='_blank'><img src='https://www.healthcarebeauty.in/images/in.png' style='width:30px;margin-right:5px;height:30px;' /></a></center>
                                                      </div>
                                                   </td>
                                                   <td valign='top' style='padding:20px 0px 0px 0px' bgcolor='#E1E1E1'>
                                                      <div class='clearfix'></div>
                                                      <div style='font-family:Helvetica,Arial,sans-serif;font-size:13px;color:#828282;text-align:center;line-height:120%;width:50px;margin:0px auto;'>
                                                         <center><a href='https://api.whatsapp.com/send?1=pt_BR&phone=918960443238' target='_blank'><img src='https://www.healthcarebeauty.in/images/whatsapp.png' style='width:30px;margin-right:5px;height:30px;' /></a></center>
                                                      </div>
                                                   </td>
                                                   <td valign='top' style='padding:20px 0px 0px 0px' bgcolor='#E1E1E1'>
                                                      <div class='clearfix'></div>
                                                      <div style='font-family:Helvetica,Arial,sans-serif;font-size:13px;color:#828282;text-align:center;line-height:120%;width:50px;margin:0px auto;'>
                                                         <center><a href='#' target='_blank'><img src='https://www.healthcarebeauty.in/images/li.png' style='width:30px;margin-right:5px;height:30px;' /></a></center>
                                                      </div>
                                                   </td>
                                                </tr>
                                             </table>
                                          </td>
                                       </tr>
                                    </table>
                                 </td>
                              </tr>
                           </table>
                        </td>
                     </tr>
                  </table>
                  <table bgcolor='#E1E1E1' border='0' cellpadding='0' cellspacing='0' width='500' id='emailFooter'>
                     <tr>
                        <td align='center' valign='top' style='padding-top:0px;'>
                           <table border='0' cellpadding='0' cellspacing='0' width='100%'>
                              <tr>
                                 <td align='center' valign='top'>
                                    <table border='0' cellpadding='0' cellspacing='0' width='500' class='flexibleContainer'>
                                       <tr>
                                          <td align='center' valign='top' width='500' class='flexibleContainerCell'>
                                             <table border='0' cellpadding='30' cellspacing='0' width='100%'>
                                                <tr>
                                                   <td valign='top' bgcolor='#E1E1E1' style='padding-top:20px;'>
                                                      <div class='clearfix'></div>
                                                      <div style='font-family:Helvetica,Arial,sans-serif;font-size:13px;color:#828282;text-align:center;line-height:120%;'>
                                                           <div>HealthCareBeauty Products<br />Etrade Solutions,<br/>Bangalore,<br /> Karnataka, 560048. <br /><br />Copyright © 2024 Health Care Beauty</div>
                                                         <div style='margin-top:20px;'><a href='https://www.healthcarebeauty.in' target='_blank' style='text-decoration:none;color:#828282;'><span style='color:darkblue;'>www.healthcarebeauty.in</span></a>.</div>
                                                                                                              
                                                        </div>
                                                   </td>
                                                </tr>
                                             </table>
                                          </td>
                                       </tr>
                                    </table>
                                 </td>
                              </tr>
                           </table>
                        </td>
                     </tr>
                  </table>
               </td>
            </tr>
         </table>
      </center>
   </body>
</html>";
            #endregion

            MailMessage mail = new MailMessage();
            mail.To.Add(email);

            mail.From = new MailAddress(ConfigurationManager.AppSettings["from"], "Health Care Beauty Website");
            mail.Subject = "Health Care Beauty - Order Dispatched";

            mail.Body = mailbody;

            mail.IsBodyHtml = true;
            SmtpClient smtp = new SmtpClient();

            smtp.Host = ConfigurationManager.AppSettings["host"];
            smtp.Port = Convert.ToInt32(ConfigurationManager.AppSettings["port"]);
            smtp.Credentials = new System.Net.NetworkCredential
                   (ConfigurationManager.AppSettings["userName"], ConfigurationManager.AppSettings["password"]);

            smtp.EnableSsl = Convert.ToBoolean(ConfigurationManager.AppSettings["enableSsl"]);
            smtp.Send(mail);
            return 1;
        }
        catch (Exception exx)
        {
            return 0;
        }
    }

    public static int SendMailProcess(string oid, string productTable, string name, string email, string mobile, string paidAmount, string hno, string loc, string city, string pin, string date)
    {
        try
        {
            #region mailbody
            string mailbody = @"<!DOCTYPE HTML PUBLIC '-//W3C//DTD XHTML 1.0 Strict//EN' 'http://www.w3.org/TR/xhtml1/DTD/xhtml1-strict.dtd'>
<html xmlns='http://www.w3.org/1999/xhtml'>
   <head>
      <meta http-equiv='Content-Type' content='text/html; charset=UTF-8' />
      <meta name='viewport' content='width=device-width, initial-scale=1.0' />
      <meta http-equiv='X-UA-Compatible' content='IE=edge,chrome=1' />
      <meta name='format-detection' content='telephone=no' />
      <title>Health Care Beauty</title>
       <link rel='stylesheet'
          href='https://fonts.googleapis.com/css?family=Tangerine'>
      <link rel='shortcut icon' href='feb.png' />
      <style type='text/css'>
        hr {
   
    height: 1px;
    
    background-color: #bf7506;
    border: none;
}
         html {
         background-color: #FFF;
         margin: 0;
         padding: 0;
         }
         @import url('https://fonts.googleapis.com/css?family=Roboto');
         body, #bodyTable, #bodyCell, #bodyCell {
         height: 100% !important;
         margin: 0;
         padding: 0;
         width: 100% !important;
         font-family: 'Roboto', sans-serif;
         }
         table {
         border-collapse: collapse;
         }
         table[id=bodyTable] {
         width: 100% !important;
         margin: auto;
         max-width: 500px !important;
         color: #7A7A7A;
         font-weight: normal;
         }
         img, a img {
         border: 0;
         outline: none;
         text-decoration: none;
         height: auto;
         line-height: 100%;
         }
         /*a {
         text-decoration: none !important;
         border-bottom: 1px solid;
         }*/
         h1, h2, h3, h4, h5, h6 {
         color: #5F5F5F;
         font-weight: normal;
         font-family: 'Roboto', sans-serif;
         font-size: 20px;
         line-height: 125%;
         text-align: Left;
         letter-spacing: normal;
         margin-top: 0;
         margin-right: 0;
         margin-bottom: 10px;
         margin-left: 0;
         padding-top: 0;
         padding-bottom: 0;
         padding-left: 0;
         padding-right: 0;
         }
         .ReadMsgBody {
         width: 100%;
         }
         .ExternalClass {
         width: 100%;
         }
         .ExternalClass, .ExternalClass p, .ExternalClass span, .ExternalClass font, .ExternalClass td, .ExternalClass div {
         line-height: 100%;
         }
         table, td {
         mso-table-lspace: 0pt;
         mso-table-rspace: 0pt;
         }
         #outlook a {
         padding: 0;
         }
         img {
         -ms-interpolation-mode: bicubic;
         display: block;
         outline: none;
         text-decoration: none;
         }
         body, table, td, p, a, li, blockquote {
         -ms-text-size-adjust: 100%;
         -webkit-text-size-adjust: 100%;
         font-weight: normal !important;
         }
         .ExternalClass td[class='ecxflexibleContainerBox'] h3 {
         padding-top: 10px !important;
         }
         h1 {
         display: block;
         font-size: 26px;
         font-style: normal;
         font-weight: normal;
         line-height: 100%;
         }
         h2 {
         display: block;
         font-size: 20px;
         font-style: normal;
         font-weight: normal;
         line-height: 120%;
         }
         h3 {
         display: block;
         font-size: 17px;
         font-style: normal;
         font-weight: normal;
         line-height: 110%;
         }
         h4 {
         display: block;
         font-size: 18px;
         font-style: italic;
         font-weight: normal;
         line-height: 100%;
         }
         .flexibleImage {
         height: auto;
         }
         .linkRemoveBorder {
         border-bottom: 0 !important;
         }
         table[class=flexibleContainerCellDivider] {
         padding-bottom: 0 !important;
         padding-top: 0 !important;
         }
         body, #bodyTable {
         background-color: #E1E1E1;
         }
         #emailHeader {
         background-color: #fff;
         }
         #emailBody {
         background-color: #FFFFFF;
         }
         #emailFooter {
         background-color: #E1E1E1;
         }
         .nestedContainer {
         background-color: #F8F8F8;
         border: 1px solid #CCCCCC;
         }
         .emailButton {
         background-color: #205478;
         border-collapse: separate;
         }
         .buttonContent {
         color: #FFFFFF;
         font-family: Helvetica;
         font-size: 18px;
         font-weight: bold;
         line-height: 100%;
         padding: 15px;
         text-align: center;
         }
         .buttonContent a {
         color: #FFFFFF;
         display: block;
         text-decoration: none !important;
         border: 0 !important;
         }
         .emailCalendar {
         background-color: #FFFFFF;
         border: 1px solid #CCCCCC;
         }
         .emailCalendarMonth {
         background-color: #205478;
         color: #FFFFFF;
         font-family: 'Roboto', sans-serif;
         font-size: 16px;
         font-weight: bold;
         padding-top: 10px;
         padding-bottom: 10px;
         text-align: center;
         }
         .emailCalendarDay {
         color: #205478;
         font-family: 'Roboto', sans-serif;
         font-size: 60px;
         font-weight: bold;
         line-height: 100%;
         padding-top: 20px;
         padding-bottom: 20px;
         text-align: center;
         }
         .imageContentText {
         margin-top: 10px;
         line-height: 0;
         }
         .imageContentText a {
         line-height: 0;
         }
         #invisibleIntroduction {
         display: none !important;
         }
         span[class=ios-color-hack] a {
         color: #275100 !important;
         text-decoration: none !important;
         }
         span[class=ios-color-hack2] a {
         color: #205478 !important;
         text-decoration: none !important;
         }
         span[class=ios-color-hack3] a {
         color: #8B8B8B !important;
         text-decoration: none !important;
         }
         .a[href^='tel'], a[href^='sms'] {
         text-decoration: none !important;
         color: #606060 !important;
         pointer-events: none !important;
         cursor: default !important;
         }
         .mobile_link a[href^='tel'], .mobile_link a[href^='sms'] {
         text-decoration: none !important;
         color: #606060 !important;
         pointer-events: auto !important;
         cursor: default !important;
         }
         @media only screen and (max-width: 480px) {
         body {
         width: 100% !important;
         min-width: 100% !important;
         }
         table[id='emailHeader'],
         table[id='emailBody'],
         table[id='emailFooter'],
         table[class='flexibleContainer'],
         td[class='flexibleContainerCell'] {
         width: 100% !important;
         }
         td[class='flexibleContainerBox'], td[class='flexibleContainerBox'] table {
         display: block;
         width: 100%;
         text-align: left;
         }
         td[class='imageContent'] img {
         height: auto !important;
         width: 100% !important;
         max-width: 100% !important;
         }
         img[class='flexibleImage'] {
         height: auto !important;
         width: 100% !important;
         max-width: 100% !important;
         }
         img[class='flexibleImageSmall'] {
         height: auto !important;
         width: auto !important;
         }
         table[class='flexibleContainerBoxNext'] {
         padding-top: 10px !important;
         }
         table[class='emailButton'] {
         width: 100% !important;
         }
         td[class='buttonContent'] {
         padding: 0 !important;
         }
         td[class='buttonContent'] a {
         padding: 15px !important;
         }
         }
         @media only screen and (-webkit-device-pixel-ratio:.75) {
         }
         @media only screen and (-webkit-device-pixel-ratio:1) {
         }
         @media only screen and (-webkit-device-pixel-ratio:1.5) {
         }
         @media only screen and (min-device-width : 320px) and (max-device-width:568px) {
         }
         .blink_text {
         -webkit-animation-name: blinker;
         -webkit-animation-duration: 2s;
         -webkit-animation-timing-function: linear;
         -webkit-animation-iteration-count: infinite;
         -moz-animation-name: blinker;
         -moz-animation-duration: 2s;
         -moz-animation-timing-function: linear;
         -moz-animation-iteration-count: infinite;
         animation-name: blinker;
         animation-duration: 2s;
         animation-timing-function: linear;
         animation-iteration-count: infinite;
         color: white;
         }
         @-moz-keyframes blinker {  
         0% { opacity: 1.0; }
         50% { opacity: 0.0; }
         100% { opacity: 1.0; }
         }
         @-webkit-keyframes blinker {  
         0% { opacity: 1.0; }
         50% { opacity: 0.0; }
         100% { opacity: 1.0; }
         }
         @keyframes blinker {  
         0% { opacity: 1.0; }
         50% { opacity: 0.0; }
         100% { opacity: 1.0; }
         }
      </style>
   </head>
   <body bgcolor='#E1E1E1' leftmargin='0' marginwidth='0' topmargin='0' marginheight='0' offset='0'>
      <center style='background-color:#E1E1E1;'>
         <table border='0' cellpadding='0' cellspacing='0' height='100%' width='100%' id='bodyTable' style='table-layout: fixed;max-width:100% !important;width: 100% !important;min-width: 100% !important;'>
            <tr>
               <td align='center' valign='top' id='bodyCell'>
                  <table bgcolor='#fff' border='0' cellpadding='0' cellspacing='0' width='600' id='emailHeader' style=' border-top: 2px solid #7a7a7a;border-left: 2px solid #7a7a7a;border-right: 2px solid #7a7a7a;'>
                     <tr>
                        <td align='center' valign='top'>
                           <table border='0' cellpadding='0' cellspacing='0' width='100%'>
                              <tr>
                                 <td align='center' valign='top'>
                                    <table border='0' cellpadding='10' cellspacing='0' width='600' class='flexibleContainer'>
                                       <tr>
                                          <td valign='top' width='600' class='flexibleContainerCell'>
                                             <table align='left' border='0' cellpadding='0' cellspacing='0' width='100%'>
                                                <tr>
                                                   <td align='right' valign='middle' class='flexibleContainerBox'>
                                                      <table border='0' cellpadding='0' cellspacing='0' width='100%' style='max-width:100%;'>
                                                         <tr>
                                                            <td style='width:60%' align='left' class='textContent'>
                                                               <div style='font-family:Helvetica,Arial,sans-serif;font-size:13px;color:#828282;text-align:center;line-height:120%;'>
                                                                  <a href='#'  style='text-decoration:none;border-bottom:1px solid #828282;color:#828282;'><span style='color:#828282;'><img  style='height: 100px;' src='https://www.healthcarebeauty.in/images/logo.png' /></span></a>
                                                               </div>
                                                            </td>
                                                            <td align='left' class='textContent'>
                                                                <p style='color: #d6962f'>Order Details</p>
                                                                <p style='color: #d6962f'>Order: " + oid + @"</p>
                                                                <p style='color: #d6962f'>Ordered Date: " + Convert.ToDateTime(date).ToString("dd/MMM/yyyy") + @"</p>
                                                                <p style='color: #d6962f'>Payment Status: Paid</p>
                                                            </td>
                                                         </tr>
                                                      </table>
                                                   </td>
                                                </tr>
                                             </table>
                                          </td>
                                       </tr>
                                    </table>
                                 </td>
                              </tr>
                           </table>
                        </td>
                     </tr>
                  </table>
                  <table bgcolor='#FFFFFF' border='0' cellpadding='0' cellspacing='0' width='600' id='emailBody' style='border-left: 2px solid #7a7a7a;
                     border-right: 2px solid #7a7a7a;
                     border-bottom: 2px solid #7a7a7a;'>                    
                     <tr>
                        <td align='center' valign='top'>
                           <table border='0' cellpadding='0' cellspacing='0' width='100%' bgcolor='#fff'>
                              <tr>
                                 <td align='center' valign='top'>
                                    <table border='0' cellpadding='0' cellspacing='0' width='600' class='flexibleContainer'>
                                       <tr>
                                          <td align='center' valign='top' width='500' class='flexibleContainerCell'>
                                             <table border='0' cellpadding='30' cellspacing='0' width='100%'>
                                                <tr>
                                                   <td align='center' valign='top'>
                                                      <table border='0' cellpadding='0' cellspacing='0' width='100%'>
                                                         <tr>
                                                            <td valign='top' class='textContent'>
                                                               <h3 mc:edit='header' style='color:#333;line-height:125%;font-size:20px;font-weight:normal;margin-top:0;margin-bottom:15px;text-align:left;'>Dear " + name + @"</h3>
                                                               <div mc:edit='body' style='text-align:left;font-size:15px;margin-bottom:0;color:#333;line-height:135%;text-align:justify;'>
                                                                  <p style='font-size:16px;color:#000;line-height:24px;'>Your Order: " + oid + @" is in Process. </p>
                                                                              <p>We express respect and veneration to all our customers & we are always ready to help you with advice & guidance - big or small, just send us an Email: <b>info@healthcarebeauty.in</b>  or give a call at <b>+91 8960443238</b> and we will be happy to help!</p>  <br>                                                                    
  <h3 style='font-size:15px;margin-top:18px;font-weight:600;margin-bottom:15px;'>Regards,</h3>
                                                                  <p>HealthCareBeauty Team<br>WebMaster</p> 
                                                               </div>
                                                            </td>
                                                         </tr>
                                                      </table>
                                                   </td>
                                                </tr>
                                             </table>
                                          </td>
                                       </tr>
                                    </table>
                                 </td>
                              </tr>
                           </table>
                        </td>
                     </tr>                  
                  </table>
                  <table bgcolor='#E1E1E1' border='0' cellpadding='0' cellspacing='0' width='500' id='Table1'>
                     <tr>
                        <td align='center' valign='top'>
                           <table border='0' cellpadding='0' cellspacing='0' width='100%'>
                              <tr>
                                 <td align='center' valign='top'>
                                    <table border='0' cellpadding='0' cellspacing='0' width='500' class='flexibleContainer'>
                                       <tr>
                                          <td align='center' valign='top' width='500' class='flexibleContainerCell'>
                                             <table border='0' cellpadding='30' cellspacing='0' width='100%'>
                                                <tr>
                                                   <td valign='top' style='padding:20px 0px 0px 0px' bgcolor='#E1E1E1'>
                                                      <div class='clearfix'></div>
                                                      <div style='font-family:Helvetica,Arial,sans-serif;font-size:13px;color:#828282;text-align:center;line-height:120%;width:50px;margin:0px auto;'>
                                                         <center><a href='https://www.facebook.com/BestHealthCareBeauty' target='_blank'><img src='https://www.healthcarebeauty.in/images/fb.png' style='width:30px;margin-right:5px;height:30px;' /></a></center>
                                                      </div>
                                                   </td>
                                                   <td valign='top' style='padding:20px 0px 0px 0px' bgcolor='#E1E1E1'>
                                                      <div class='clearfix'></div>
                                                      <div style='font-family:Helvetica,Arial,sans-serif;font-size:13px;color:#828282;text-align:center;line-height:120%;width:50px;margin:0px auto;'>
                                                         <center><a href='#' target='_blank'><img src='https://www.healthcarebeauty.in/images/in.png' style='width:30px;margin-right:5px;height:30px;' /></a></center>
                                                      </div>
                                                   </td>
                                                   <td valign='top' style='padding:20px 0px 0px 0px' bgcolor='#E1E1E1'>
                                                      <div class='clearfix'></div>
                                                      <div style='font-family:Helvetica,Arial,sans-serif;font-size:13px;color:#828282;text-align:center;line-height:120%;width:50px;margin:0px auto;'>
                                                         <center><a href='https://api.whatsapp.com/send?1=pt_BR&phone=8960443238' target='_blank'><img src='https://www.healthcarebeauty.in/images/whatsapp.png' style='width:30px;margin-right:5px;height:30px;' /></a></center>
                                                      </div>
                                                   </td>
                                                   <td valign='top' style='padding:20px 0px 0px 0px' bgcolor='#E1E1E1'>
                                                      <div class='clearfix'></div>
                                                      <div style='font-family:Helvetica,Arial,sans-serif;font-size:13px;color:#828282;text-align:center;line-height:120%;width:50px;margin:0px auto;'>
                                                         <center><a href='#' target='_blank'><img src='https://www.healthcarebeauty.in/images/li.png' style='width:30px;margin-right:5px;height:30px;' /></a></center>
                                                      </div>
                                                   </td>
                                                </tr>
                                             </table>
                                          </td>
                                       </tr>
                                    </table>
                                 </td>
                              </tr>
                           </table>
                        </td>
                     </tr>
                  </table>
                  <table bgcolor='#E1E1E1' border='0' cellpadding='0' cellspacing='0' width='500' id='emailFooter'>
                     <tr>
                        <td align='center' valign='top' style='padding-top:0px;'>
                           <table border='0' cellpadding='0' cellspacing='0' width='100%'>
                              <tr>
                                 <td align='center' valign='top'>
                                    <table border='0' cellpadding='0' cellspacing='0' width='500' class='flexibleContainer'>
                                       <tr>
                                          <td align='center' valign='top' width='500' class='flexibleContainerCell'>
                                             <table border='0' cellpadding='30' cellspacing='0' width='100%'>
                                                <tr>
                                                   <td valign='top' bgcolor='#E1E1E1' style='padding-top:20px;'>
                                                      <div class='clearfix'></div>
                                                      <div style='font-family:Helvetica,Arial,sans-serif;font-size:13px;color:#828282;text-align:center;line-height:120%;'>
                                                         <div>HealthCareBeauty Products<br />Etrade Solutions <br/>Bangalore,<br /> Karnataka, 560048 <br /><br />Copyright © "+ DateTime.Now.Year + @" Health Care Beauty</div>
                                                         <div style='margin-top:20px;'><a href='https://www.healthcarebeauty.in' target='_blank' style='text-decoration:none;color:#828282;'><span style='color:darkblue;'>www.healthcarebeauty.in</span></a>.</div>
                                                                                                          
                                                    </div>
                                                   </td>
                                                </tr>
                                             </table>
                                          </td>
                                       </tr>
                                    </table>
                                 </td>
                              </tr>
                           </table>
                        </td>
                     </tr>
                  </table>
               </td>
            </tr>
         </table>
      </center>
   </body>
</html>";
            #endregion

            MailMessage mail = new MailMessage();
            mail.To.Add(email);

            mail.From = new MailAddress(ConfigurationManager.AppSettings["from"], "Health Care Beauty Website");
            mail.Subject = "Health Care Beauty - Order in Process";

            mail.Body = mailbody;

            mail.IsBodyHtml = true;
            SmtpClient smtp = new SmtpClient();

            smtp.Host = ConfigurationManager.AppSettings["host"];
            smtp.Port = Convert.ToInt32(ConfigurationManager.AppSettings["port"]);
            smtp.Credentials = new System.Net.NetworkCredential
                   (ConfigurationManager.AppSettings["userName"], ConfigurationManager.AppSettings["password"]);

            smtp.EnableSsl = Convert.ToBoolean(ConfigurationManager.AppSettings["enableSsl"]);
            smtp.Send(mail);
            return 1;
        }
        catch (Exception exx)
        {
            return 0;
        }
    }

    public static string urlval(string url)
    {
        string[] strArr = url.Split('-');
        string resulturl = string.Empty;
        for (int i = 0; i < strArr.Length; i++)
        {
            if (resulturl == "")
            {
                resulturl = strArr[i];
            }
            else
            {
                resulturl = resulturl + " " + strArr[i];
            }
        }
        return resulturl;
    }

    public static string seourl(string url)
    {
        string[] strArr = url.Split(' ');
        string resulturl = string.Empty;
        for (int i = 0; i < strArr.Length; i++)
        {
            if (resulturl == "")
            {
                resulturl = strArr[i];
            }
            else
            {
                resulturl = resulturl + "-" + strArr[i];
            }
        }
        return resulturl;
    }

}

public class SearchList
{
    public List<SearchListPara> sd { get; set; }
}

public class SearchListPara
{
    public string PId { get; set; }
    public string PName { get; set; }
    public string Image { get; set; }
}

public class ServiceList
{
    public List<ServiceDetails> sd { get; set; }
}


public class ServiceDetails
{
    public string id { get; set; }
    public string Name { get; set; }
    public string Primary_Email { get; set; }
    public string Secondary_Email { get; set; }
    public string Mobile { get; set; }
    public string Phone_No { get; set; }
    public string Timings { get; set; }
    public string Short_Description { get; set; }
    public string Longitude { get; set; }
    public string Latitude { get; set; }
    public string Image { get; set; }
    public string Address { get; set; }
    public string Category { get; set; }
    public string Sub_Category { get; set; }
    public string Location { get; set; }
    public string Ratings { get; set; }
    public string Reviews { get; set; }
}

public class RatingList
{
    public List<RatingDetails> rd { get; set; }
}


public class RatingDetails
{
    public string id { get; set; }
    public string Name { get; set; }
    public string message { get; set; }
    public string Ratings { get; set; }
    public string Reviews { get; set; }
}

public class TestList
{
    public List<TestDetails> fd { get; set; }
}

public class TestDetails
{
    public string name { get; set; }
    public string des { get; set; }
    public string desc { get; set; }
    public string pic { get; set; }
}


//public class CartDetails
//{
//    public string Id { get; set; }
//    public string UserId { get; set; }
//    public string ProductId { get; set; }
//    public string ProductUrl { get; set; }
//    public string ProductName { get; set; }
//    public string Qty { get; set; }
//    public string Price { get; set; }
//    public string ProImage { get; set; }
//    public string ProductCode { get; set; }
//    public string Category { get; set; }
//    public string Delivery { get; set; }
//    public DateTime AddedOn { get; set; }
//    public string AddedIp { get; set; }
//}