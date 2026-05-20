using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using RestSharp;
using System.Configuration;

/// <summary>
/// Summary description for GoogleCaptchaVerify
/// </summary>
public class GoogleCaptchaVerify
{
    public GoogleCaptchaVerify()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public static bool ReCaptchaPassed(string gRecaptchaResponse)
    {
        string sec = ConfigurationManager.AppSettings["GoogleCaptchSecret"];

        var client = new RestClient("https://www.google.com/recaptcha/api/siteverify?secret=6Lfov9IaAAAAACmQOFrvyXoRXkfBUocKEcPSPrQd&response=" + gRecaptchaResponse);
        var request = new RestRequest(Method.POST);
        IRestResponse response = client.Execute(request);

        //var res = httpClient.GetAsync($"https://www.google.com/recaptcha/api/siteverify?secret=your secret key no quotes&response={gRecaptchaResponse}").Result;

        if (response.StatusCode != System.Net.HttpStatusCode.OK)
            return false;

        string JSONres = response.Content;
        dynamic JSONdata = Newtonsoft.Json.Linq.JObject.Parse(JSONres);

        if (JSONdata.success != "true" || JSONdata.score <= 0.5m)
            return false;

        return true;
    }

}