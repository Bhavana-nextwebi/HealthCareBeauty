using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;

public partial class Admin_manage_home_page_FAQs : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strfaqTable = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        btnSave.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnSave, null) + ";");

        if (!IsPostBack)
        {
            GetAllHomePageFaqs();

            if (Request.QueryString["qid"] != null)
            {
                GetHomePageFaq();
            }
        }
    }

    public void GetAllHomePageFaqs()
    {
        try
        {
            strfaqTable = "";
            List<HomePageFAQs> faqs = HomePageFAQs.GetAllHomePageFAQs(conGV);
            int i = 0;
            foreach (HomePageFAQs faq in faqs)
            {
                strfaqTable += @"<tr>
                                                <td>" + (i + 1) + @"</td>
                                                <td>" + faq.Question + @"</td>
                                                <td>" + faq.Answer + @"</td> 
                                                <td>" + faq.AddedOn.ToString("dd/MMM/yyyy") + @"</td>
                                                <td class='text-center'>
                                                    <a href='manage-home-page-FAQs.aspx?qid=" + faq.Id + @"' class='bs-tooltip' data-id='" + faq.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Edit'>
                                                        <svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-edit'><path d='M11 4H4a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2v-7'></path><path d='M18.5 2.5a2.121 2.121 0 0 1 3 3L12 15l-4 1 1-4 9.5-9.5z'></path></svg></a>
                                                    <a href='javascript:void(0);' class='bs-tooltip deleteItem' data-id='" + faq.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Delete'>
                                                        <svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-trash-2'><polyline points='3 6 5 6 21 6'></polyline><path d='M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2'></path><line x1='10' y1='11' x2='10' y2='17'></line><line x1='14' y1='11' x2='14' y2='17'></line></svg></a>
                                                </td>
                                            </tr>";
                i++;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllHomePageFaqs", ex.Message);
        }
    }

    public void GetHomePageFaq()
    {
        try
        {
            List<HomePageFAQs> faqs = HomePageFAQs.GetAllHomePageFAQs(conGV).Where(x => x.Id == Convert.ToInt32(Request.QueryString["qid"])).ToList();
            if (faqs.Count > 0)
            {
                btnSave.Text = "Update";
                txtQuestion.Text = faqs[0].Question;
                txtAnswer.Text = faqs[0].Answer;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetHomePageFaq", ex.Message);
        }
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            string pageName = Path.GetFileName(Request.Path);
            if (Page.IsValid)
            {
                HomePageFAQs faq = new HomePageFAQs();
                faq.Question = txtQuestion.Text.Trim();
                faq.Answer = txtAnswer.Text.Trim();
                faq.AddedBy = Request.Cookies["hcb_ec_id"].Value;
                faq.AddedOn = DateTime.Now;
                faq.AddedIp = Request.UserHostAddress;

                if (btnSave.Text == "Update")
                {
                    if (CreateUser.CheckAccess(conGV, pageName, "Edit", faq.AddedBy))
                    {
                        faq.Id = Convert.ToInt32(Request.QueryString["qid"]);
                        int result = HomePageFAQs.UpdateHomePageFAQ(conGV, faq);
                        if (result > 0)
                        {
                            GetAllHomePageFaqs();
                            lblStatus.Text = "FAQ updated successfully.";
                            lblStatus.Attributes.Add("class", "alert alert-success");
                        }
                        else
                        {
                            lblStatus.Text = "There is some problem now. Please try after some time";
                            lblStatus.Attributes.Add("class", "alert alert-danger");
                        }
                    }
                    else
                    {
                        lblStatus.Text = "Access denied. Contact to your administrator";
                        lblStatus.Attributes.Add("class", "alert alert-danger");
                    }
                }
                else
                {
                    if (CreateUser.CheckAccess(conGV, pageName, "Add", faq.AddedBy))
                    {
                        int result = HomePageFAQs.InsertHomePageFAQ(conGV, faq);
                        if (result > 0)
                        {
                            GetAllHomePageFaqs();
                            txtAnswer.Text = txtQuestion.Text = "";
                            lblStatus.Text = "FAQ added successfully.";
                            lblStatus.Attributes.Add("class", "alert alert-success");
                        }
                        else
                        {
                            lblStatus.Text = "There is some problem now. Please try after some time";
                            lblStatus.Attributes.Add("class", "alert alert-danger");
                        }
                    }
                    else
                    {
                        lblStatus.Text = "Access denied. Contact to your administrator";
                        lblStatus.Attributes.Add("class", "alert alert-danger");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            lblStatus.Text = "There is some problem now. Please try after some time";
            lblStatus.Attributes.Add("class", "alert alert-danger");
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnSave_Click", ex.Message);
        }
    }

    [WebMethod(EnableSession = true)]
    public static string Delete(string id)
    {
        string x = "";
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            if (CreateUser.CheckAccess(conGV, "admin_home_faqs.aspx", "Delete", HttpContext.Current.Request.Cookies["hcb_ec_id"].Value))
            {
                HomePageFAQs faq = new HomePageFAQs();
                faq.Id = Convert.ToInt32(id);
                faq.AddedBy = HttpContext.Current.Request.Cookies["hcb_ec_id"].Value;
                faq.AddedOn = DateTime.Now;
                faq.AddedIp = HttpContext.Current.Request.UserHostAddress;

                int exec = HomePageFAQs.DeleteHomePageFAQ(conGV, faq);
                if (exec > 0)
                {
                    x = "Success";
                }
                else
                {
                    x = "W";
                }
            }
            else
            {
                x = "Permission";
            }
        }
        catch (Exception ex)
        {
            x = "W";
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteHomePageFAQ", ex.Message);
        }
        return x;
    }
}