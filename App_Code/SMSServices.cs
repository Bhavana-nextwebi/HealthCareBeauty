using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;

public class SMSServices
{
    public string WorkingKey { get; set; }
    public string SenderName { get; set; }
    public string EntityId { get; set; }
    public string SMSType { get; set; }
    public static string SendOrderSuccess(string strMobileno, string oid)
    {
        string strStreemResponse = string.Empty;
        string strResponseResult = string.Empty;
        try
        {
            HttpWebRequest myHttpWebRequest = null;
            HttpWebResponse myHttpWebResponse = null;
            StreamReader strStreemReader = null;
            myHttpWebRequest = (HttpWebRequest)HttpWebRequest.Create(@"https://nextwebi.co.in/fe/api/v1/send?username=healthcarebeauty.trans&password=JROE7&unicode=false&from=HLCBTY&to=" + strMobileno + "&text=Greetings from healthcarebeauty your order have been placed successfully on healthcarebeauty.in your order id is " + oid + @" thank you for shopping with trust.&dltContentId=1707165234076287742");
            myHttpWebRequest.Method = "GET";
            myHttpWebRequest.ContentType = "text/xml; encoding='utf-8'";
            myHttpWebResponse = (HttpWebResponse)myHttpWebRequest.GetResponse();
            strStreemReader = new StreamReader(myHttpWebResponse.GetResponseStream());
            strStreemResponse = strStreemReader.ReadToEnd();
            string[] strmsgid = strStreemResponse.Split('=');
        }
        catch (Exception ex)
        {
            strResponseResult = ex.Message;
            CommonClass.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "SendOrderSuccess", ex.Message);
        }
        return strResponseResult;
    }

    //public static string SendOrderOutForDelivery(SqlConnection conGV, string strMobileno, string oid, string trkURL, string trkCode)
    //{
    //    string strStreemResponse = string.Empty;
    //    string strResponseResult = string.Empty;
    //    try
    //    {
    //        SMSServices res = GetAllSMSServices(conGV).Where(s => s.SMSType == "OrderOutForDelivery").FirstOrDefault();
    //        if (res != null)
    //        {
    //            //Your one time password(OTP) is 1234. Do not share this OTP with any one. Regards, FreeBroke.
    //            HttpWebRequest myHttpWebRequest = null;
    //            HttpWebResponse myHttpWebResponse = null;
    //            StreamReader strStreemReader = null;
    //            myHttpWebRequest = (HttpWebRequest)HttpWebRequest.Create(@"https://nextwebi.co.in/fe/api/v1/send?username=nextwebi.trans&password=uvhB4&unicode=false&from=NXTWBI&to=" + strMobileno + "&text=Greetings from Nextwebi, your order " + oid + @" is out for delivery. tracking url " + trkURL + @" tracking code " + trkCode + @"&dltContentId=1707164914349127349");
    //            myHttpWebRequest.Method = "GET";
    //            myHttpWebRequest.ContentType = "text/xml; encoding='utf-8'";
    //            myHttpWebResponse = (HttpWebResponse)myHttpWebRequest.GetResponse();
    //            strStreemReader = new StreamReader(myHttpWebResponse.GetResponseStream());
    //            strStreemResponse = strStreemReader.ReadToEnd();
    //            string[] strmsgid = strStreemResponse.Split('=');
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        strResponseResult = ex.Message;
    //        CommonInterface.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "SendOrderOutForDelivery", ex.Message);
    //    }
    //    return strResponseResult;
    //}
    //public static string SendDelivered(SqlConnection conGV, string strMobileno, string oid, string oDate)
    //{
    //    string strStreemResponse = string.Empty;
    //    string strResponseResult = string.Empty;
    //    try
    //    {
    //        SMSServices res = GetAllSMSServices(conGV).Where(s => s.SMSType == "Delivered").FirstOrDefault();
    //        if (res != null)
    //        {
    //            //Your one time password(OTP) is 1234. Do not share this OTP with any one. Regards, FreeBroke.
    //            HttpWebRequest myHttpWebRequest = null;
    //            HttpWebResponse myHttpWebResponse = null;
    //            StreamReader strStreemReader = null;
    //            myHttpWebRequest = (HttpWebRequest)HttpWebRequest.Create(@"https://nextwebi.co.in/fe/api/v1/send?username=nextwebi.trans&password=uvhB4&unicode=false&from=NXTWBI&to=" + strMobileno + @"&text=Greetings from NEXTWEBI your order " + oid + @" is delivered successfully on " + oDate + @" thanks for shopping with us.&dltContentId=1707164914357221983");
    //            myHttpWebRequest.Method = "GET";
    //            myHttpWebRequest.ContentType = "text/xml; encoding='utf-8'";
    //            myHttpWebResponse = (HttpWebResponse)myHttpWebRequest.GetResponse();
    //            strStreemReader = new StreamReader(myHttpWebResponse.GetResponseStream());
    //            strStreemResponse = strStreemReader.ReadToEnd();
    //            string[] strmsgid = strStreemResponse.Split('=');
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        strResponseResult = ex.Message;
    //        CommonInterface.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "SendDelivered", ex.Message);
    //    }
    //    return strResponseResult;
    //}    //public static string SendOrderOutForDelivery(SqlConnection conGV, string strMobileno, string oid, string trkURL, string trkCode)
    //{
    //    string strStreemResponse = string.Empty;
    //    string strResponseResult = string.Empty;
    //    try
    //    {
    //        SMSServices res = GetAllSMSServices(conGV).Where(s => s.SMSType == "OrderOutForDelivery").FirstOrDefault();
    //        if (res != null)
    //        {
    //            //Your one time password(OTP) is 1234. Do not share this OTP with any one. Regards, FreeBroke.
    //            HttpWebRequest myHttpWebRequest = null;
    //            HttpWebResponse myHttpWebResponse = null;
    //            StreamReader strStreemReader = null;
    //            myHttpWebRequest = (HttpWebRequest)HttpWebRequest.Create(@"https://nextwebi.co.in/fe/api/v1/send?username=nextwebi.trans&password=uvhB4&unicode=false&from=NXTWBI&to=" + strMobileno + "&text=Greetings from Nextwebi, your order " + oid + @" is out for delivery. tracking url " + trkURL + @" tracking code " + trkCode + @"&dltContentId=1707164914349127349");
    //            myHttpWebRequest.Method = "GET";
    //            myHttpWebRequest.ContentType = "text/xml; encoding='utf-8'";
    //            myHttpWebResponse = (HttpWebResponse)myHttpWebRequest.GetResponse();
    //            strStreemReader = new StreamReader(myHttpWebResponse.GetResponseStream());
    //            strStreemResponse = strStreemReader.ReadToEnd();
    //            string[] strmsgid = strStreemResponse.Split('=');
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        strResponseResult = ex.Message;
    //        CommonInterface.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "SendOrderOutForDelivery", ex.Message);
    //    }
    //    return strResponseResult;
    //}
    //public static string SendDelivered(SqlConnection conGV, string strMobileno, string oid, string oDate)
    //{
    //    string strStreemResponse = string.Empty;
    //    string strResponseResult = string.Empty;
    //    try
    //    {
    //        SMSServices res = GetAllSMSServices(conGV).Where(s => s.SMSType == "Delivered").FirstOrDefault();
    //        if (res != null)
    //        {
    //            //Your one time password(OTP) is 1234. Do not share this OTP with any one. Regards, FreeBroke.
    //            HttpWebRequest myHttpWebRequest = null;
    //            HttpWebResponse myHttpWebResponse = null;
    //            StreamReader strStreemReader = null;
    //            myHttpWebRequest = (HttpWebRequest)HttpWebRequest.Create(@"https://nextwebi.co.in/fe/api/v1/send?username=nextwebi.trans&password=uvhB4&unicode=false&from=NXTWBI&to=" + strMobileno + @"&text=Greetings from NEXTWEBI your order " + oid + @" is delivered successfully on " + oDate + @" thanks for shopping with us.&dltContentId=1707164914357221983");
    //            myHttpWebRequest.Method = "GET";
    //            myHttpWebRequest.ContentType = "text/xml; encoding='utf-8'";
    //            myHttpWebResponse = (HttpWebResponse)myHttpWebRequest.GetResponse();
    //            strStreemReader = new StreamReader(myHttpWebResponse.GetResponseStream());
    //            strStreemResponse = strStreemReader.ReadToEnd();
    //            string[] strmsgid = strStreemResponse.Split('=');
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        strResponseResult = ex.Message;
    //        CommonInterface.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "SendDelivered", ex.Message);
    //    }
    //    return strResponseResult;
    //}
}