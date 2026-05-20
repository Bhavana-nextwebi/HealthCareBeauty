 using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Drawing;
using System.Net;
using System.IO;
using System.Data.SqlClient;
using System.Configuration;
using System.Data;

/// <summary>
/// Summary description for productInfo
/// </summary>
public class productInfo
{
	public productInfo()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    public DateTime ISTINIDAtime()
    {
        //
        // TODO: Add constructor logic here
        //
        DateTime localTime;
        DateTime utcTime = DateTime.UtcNow;
        TimeZoneInfo tzi = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
        localTime = TimeZoneInfo.ConvertTimeFromUtc(utcTime, tzi); // convert from utc to local
        return localTime;
    }
    public static System.Drawing.Image ScaleImageSmall(System.Drawing.Image image, int maxHeight)
    {
        var ratio = (double)maxHeight / image.Height;
        //  var newWidth = (int)(image.Width * ratio);
        // var newHeight = (int)(image.Height * ratio);

        var newWidth = 60;
        var newHeight = 60;


        var newImage = new Bitmap(newWidth, newHeight);
        using (var g = Graphics.FromImage(newImage))
        {
            g.DrawImage(image, 0, 0, newWidth, newHeight);
        }
        return newImage;
    }
    public static System.Drawing.Image ScaleImageBlog(System.Drawing.Image image, int maxHeight)
    {
        var ratio = (double)maxHeight / image.Height;
        //  var newWidth = (int)(image.Width * ratio);
        // var newHeight = (int)(image.Height * ratio);

        var newWidth = 500;
        var newHeight = 200;


        var newImage = new Bitmap(newWidth, newHeight);
        using (var g = Graphics.FromImage(newImage))
        {
            g.DrawImage(image, 0, 0, newWidth, newHeight);
        }
        return newImage;
    }
    public static System.Drawing.Image ScaleImageBig(System.Drawing.Image image, int maxHeight)
    {
        var ratio = (double)maxHeight / image.Height;
        //  var newWidth = (int)(image.Width * ratio);
        // var newHeight = (int)(image.Height * ratio);

        var newWidth = 250;
        var newHeight = 250;


        var newImage = new Bitmap(newWidth, newHeight);
        using (var g = Graphics.FromImage(newImage))
        {
            g.DrawImage(image, 0, 0, newWidth, newHeight);
        }
        return newImage;
    }
    public static System.Drawing.Image other(System.Drawing.Image image, int maxHeight)
    {
        var ratio = (double)maxHeight / image.Height;
        //  var newWidth = (int)(image.Width * ratio);
        // var newHeight = (int)(image.Height * ratio);

        var newWidth = 500;
        var newHeight = 500;


        var newImage = new Bitmap(newWidth, newHeight);
        using (var g = Graphics.FromImage(newImage))
        {
            g.DrawImage(image, 0, 0, newWidth, newHeight);
        }
        return newImage;
    }
    public string SendMoagicPositionSMS(string strMobileno, string strPassword,string orderid)
    {
        string strResponseResult = string.Empty;
        string strStreemResponse = string.Empty;
        string strStreemResponse2 = string.Empty;
        try
        {
            HttpWebRequest myHttpWebRequest = null;
            HttpWebResponse myHttpWebResponse = null;
            StreamReader strStreemReader = null;
            myHttpWebRequest = (HttpWebRequest)HttpWebRequest.Create(@"http://sms.ciphertrivia.com//api/web2sms.php?workingkey=15802vgs22e70e8gt62j8&to=" + strMobileno + "&sender=MGCPRO&message=Dear Customer, Thanks for your order no " + orderid + ". Please enter the 4 digit OTP no " + strPassword + " to confirm your order. Regards, beautyplushealth.in");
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
    public string callMeBack(string name, string mobileNumber, string time)
    {
        string strResponseResult = string.Empty;
        string strStreemResponse = string.Empty;
        string strStreemResponse2 = string.Empty;
        try
        {
            HttpWebRequest myHttpWebRequest = null;
            HttpWebResponse myHttpWebResponse = null;
            StreamReader strStreemReader = null;
            myHttpWebRequest = (HttpWebRequest)HttpWebRequest.Create("http://sms.ciphertrivia.com//api/web2sms.php?workingkey=15802vgs22e70e8gt62j8&to=9739607881&sender=MGCPRO&message=" + name + " has requested for call me back option. mobile no " + mobileNumber + ". Call Date-Time : " + time + " FWG.in");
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
    public string Contact(string name, string mobileNumber, string time, string city, string message, string senderNo, string senderid)
    {
        string strResponseResult = string.Empty;
        string strStreemResponse = string.Empty;
        string strStreemResponse2 = string.Empty;
        try
        {
            HttpWebRequest myHttpWebRequest = null;
            HttpWebResponse myHttpWebResponse = null;
            StreamReader strStreemReader = null;
            myHttpWebRequest = (HttpWebRequest)HttpWebRequest.Create("http://sms.ciphertrivia.com//api/web2sms.php?workingkey=15802vgs22e70e8gt62j8&to=" + senderNo + "&sender=" + senderid + "&message=" + name + "  has posted query on " + time + ", contact no " + mobileNumber + ", City " + city + ", Message ?" + "Check mail");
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
    static SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["con2"].ToString());
    public static int queryRequest(string pin_no, string admin_pin, string message, string datetime, string type, string sitename)
    {
        int rslt = 0;
        try
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("insert into reporting values(@pin_no,@admin_pin,@message,@datetime,@type,@other,@other1,@other2,@other3,@other4,@other5)", con);
            cmd.Parameters.AddWithValue("@pin_no", SqlDbType.VarChar).Value = pin_no;
            cmd.Parameters.Add("@admin_pin", SqlDbType.VarChar).Value = admin_pin;
            cmd.Parameters.Add("@message", SqlDbType.VarChar).Value = message;
            cmd.Parameters.Add("@datetime", SqlDbType.VarChar).Value = datetime;
            cmd.Parameters.Add("@type", SqlDbType.VarChar).Value = type;
            cmd.Parameters.Add("@other", SqlDbType.VarChar).Value = "Pending";
            cmd.Parameters.Add("@other1", SqlDbType.VarChar).Value = sitename;
            cmd.Parameters.Add("@other2", SqlDbType.VarChar).Value = "";
            cmd.Parameters.Add("@other3", SqlDbType.VarChar).Value = "";
            cmd.Parameters.Add("@other4", SqlDbType.VarChar).Value = "";
            cmd.Parameters.Add("@other5", SqlDbType.VarChar).Value = "";

            cmd.ExecuteNonQuery();
            rslt = 1;
        }
        catch (Exception ex)
        {
            rslt = 0;
        }
        finally
        {
            con.Close();
        }
        return rslt;
    }


    public string ReplySMS(string mobileNumber)
    {
        string strResponseResult = string.Empty;
        string strStreemResponse = string.Empty;
        string strStreemResponse2 = string.Empty;
        try
        {
            HttpWebRequest myHttpWebRequest = null;
            HttpWebResponse myHttpWebResponse = null;
            StreamReader strStreemReader = null;
            myHttpWebRequest = (HttpWebRequest)HttpWebRequest.Create("http://sms.ciphertrivia.com//api/web2sms.php?workingkey=15802vgs22e70e8gt62j8&to=" + mobileNumber + "&sender=MGCPRO&message=Dear User, Thanks for posting your query on fastweightgaincapsules.in, My name is Ayesha I am your personal consultant, soon I will contact to you. meanwhile for any query or consultation/clarification please call me any time at +919739607881.");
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

}