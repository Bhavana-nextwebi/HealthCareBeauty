using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class StDalfourFilipinaBeautyFairnessCream : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void btn_submit_Click(object sender, EventArgs e)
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
}