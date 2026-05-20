using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_ReviewD : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strStatus = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request.QueryString["id"] != null)
                GetReviews();
        }
    }

    public void GetReviews()
    {
        try
        {

            AddRatings rate = AddRatings.BindRiviewDetails(conGV, Request.QueryString["Id"]).FirstOrDefault();

            if (rate != null)
            {
                txtName.Text = rate.Name;
                txtEmail.Text = rate.Email;
                txtRate.Text = rate.Ratings.ToString();
                txtMsg.Text = rate.Message;
                txtUpdatedDate.Text = Convert.ToDateTime(rate.AddedOn).ToString("dd/MMM/yyyy");
                if (rate.Status.ToLower() == "approved")
                {
                    strStatus = "<span class='badge badge-success '>Approved</span>";
                }
                else if (rate.Status.ToLower() == "rejected")
                {
                    strStatus = "<span class='badge badge-danger '>Rejected</span>";
                }
                else
                {
                    strStatus = "<span class='badge badge-warning '>Pending</span>";
                }
            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "GetReviews", ex.Message);
        }
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            int res = AddRatings.ApproveReview(conGV, Request.QueryString["id"], txtUpdatedDate.Text);
            if (res > 0)
            {
                lblStatus.Text = "Approved Successfully";
                lblStatus.Attributes.Add("class", "alert alert-success");
            }
            else
            {
                lblStatus.Text = "There is some problem. Please try after some time";
                lblStatus.Attributes.Add("class", "alert alert-danger");
            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "Button1_Click", ex.Message);
        }
    }

    protected void Button2_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            int res = AddRatings.RejectReview(conGV, Request.QueryString["id"]);

            if (res > 0)
            {
                lblStatus.Text = "Rejected Successfully";
                lblStatus.Attributes.Add("class", "alert alert-success");
            }
            else
            {
                lblStatus.Text = "There is some problem. Please try after some time";
                lblStatus.Attributes.Add("class", "alert alert-danger");
            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "Button1_Click", ex.Message);
        }
    }
}