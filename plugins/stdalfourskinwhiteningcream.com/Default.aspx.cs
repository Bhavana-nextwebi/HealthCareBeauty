using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class _Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            FillCapctha();
        }
    }

    void FillCapctha()
    {
        try
        {
            Random random = new Random();

            string combination = "0123456789";

            StringBuilder captcha = new StringBuilder();

            for (int i = 0; i < 6; i++)

                captcha.Append(combination[random.Next(combination.Length)]);

            Session["captcha"] = captcha.ToString();

            imgCaptcha.ImageUrl = "capcha1.aspx?" + DateTime.Now.Ticks.ToString();
        }

        catch
        {
            throw;
        }
    }

    protected void btnRefresh_Click1(object sender, ImageClickEventArgs e)
    {
        FillCapctha();
    }
    protected void btn_submit_Click(object sender, EventArgs e)
    {
        if (Session["captcha"].ToString() == txtCaptcha.Text)
        {
            int send = myUtility.SendEmail(txt_name.Text, txt_city.Text, txt_mobile.Text, txt_msg.Text);
            if (send == 1)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", "alert('your query has been posted successfuly.. we will get back to you soon. Thank You!');window.location='" + Request.RawUrl + "';", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", "alert('There is some problem please try after some time. Thank You!');window.location='" + Request.RawUrl + "';", true);
            }
        }
        else
        {
            lbl_captcha.Text = "Invalid Captcha";
        }
    }
}