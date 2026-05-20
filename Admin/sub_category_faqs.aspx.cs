using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_sub_category_faqs : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strCategory = "", strSubCategory = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        btnSave.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnSave, null) + ";");
        if (Request.QueryString["id"] != null)
        {
            GetSubCategoryDetails();
            GetAllSubCategoryFaqs();
            if (!IsPostBack)
            {
                if (Request.QueryString["qid"] != null)
                {
                    GetSubCategory();
                }
            }
        }
        else
        {
            Response.Redirect("sub_category.aspx");
        }
    }
    public void GetSubCategoryDetails()
    {
        try
        {
            List<SubCategory> categories = SubCategory.GetAllSubCategory(conGV).Where(x => x.Id == Convert.ToInt32(Request.QueryString["id"])).ToList();
            if (categories.Count > 0)
            {
                strSubCategory = categories[0].SubCategoryName;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetSubCategoryDetails", ex.Message);
        }
    }
    public void GetAllSubCategoryFaqs()
    {
        try
        {
            strCategory = "";
            List<SubCategoryFAQs> categories = SubCategoryFAQs.GetAllSubCategoryFAQs(conGV, strSubCategory);
            int i = 0;
            foreach (SubCategoryFAQs cat in categories)
            {
                strCategory += @"<tr>
                                                <td>" + (i + 1) + @"</td>
                                                <td>" + cat.Question + @"</td>
                                                <td>" + cat.Answer + @"</td> 
                                                <td>" + cat.AddedOn.ToString("dd/MMM/yyyy") + @"</td>
                                                <td class='text-center'>
                                                    <a href='sub_category_faqs.aspx?id="+ Request.QueryString["id"] + @"&qid=" + cat.Id + @"' class='bs-tooltip' data-id='" + cat.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Edit'>
                                                        <svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-edit'><path d='M11 4H4a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2v-7'></path><path d='M18.5 2.5a2.121 2.121 0 0 1 3 3L12 15l-4 1 1-4 9.5-9.5z'></path></svg></a>
                                                    <a href='javascript:void(0);' class='bs-tooltip deleteItem' data-id='" + cat.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Delete'>
                                                        <svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-trash-2'><polyline points='3 6 5 6 21 6'></polyline><path d='M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2'></path><line x1='10' y1='11' x2='10' y2='17'></line><line x1='14' y1='11' x2='14' y2='17'></line></svg></a>
                                                </td>

                                            </tr>";
                i++;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllCategory", ex.Message);
        }
    }
    public void GetSubCategory()
    {
        try
        {
            List<SubCategoryFAQs> categories = SubCategoryFAQs.GetAllSubCategoryFAQs(conGV, strSubCategory).Where(x => x.Id == Convert.ToInt32(Request.QueryString["qid"])).ToList();
            if (categories.Count > 0)
            {
                btnSave.Text = "Update";
                txtQuestion.Text = categories[0].Question;
                txtAnswer.Text = categories[0].Answer;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetSubCategory", ex.Message);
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
                SubCategoryFAQs cat = new SubCategoryFAQs();
                cat.Question = txtQuestion.Text.Trim();
                cat.Answer = txtAnswer.Text.Trim();
                cat.Subcategory = strSubCategory;
                cat.AddedBy = Request.Cookies["hcb_ec_id"].Value;
                if (btnSave.Text == "Update")
                {
                    if (CreateUser.CheckAccess(conGV, pageName, "Edit", cat.AddedBy))
                    {
                        cat.Id = Convert.ToInt32(Request.QueryString["qid"]);
                        int result = SubCategoryFAQs.UpdateSubCategoryFAQs(conGV, cat);
                        if (result > 0)
                        {
                            GetAllSubCategoryFaqs();
                            lblStatus.Text = "Faq updated successfully.";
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
                    if (CreateUser.CheckAccess(conGV, pageName, "Add", cat.AddedBy))
                    {
                        int result = SubCategoryFAQs.InsertSubCategoryFAQss(conGV, cat);
                        if (result > 0)
                        {
                            GetAllSubCategoryFaqs();
                            txtAnswer.Text=txtQuestion.Text = "";
                            lblStatus.Text = "Faq added successfully.";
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
            if (CreateUser.CheckAccess(conGV, "sub_category_faqs.aspx", "Delete", HttpContext.Current.Request.Cookies["hcb_ec_id"].Value))
            {
                SubCategoryFAQs cat = new SubCategoryFAQs();
                cat.Id = Convert.ToInt32(id);
                cat.AddedBy = HttpContext.Current.Request.Cookies["hcb_ec_id"].Value;
                int exec = SubCategoryFAQs.DeleteSubCategoryFAQs(conGV, cat);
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
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteP", ex.Message);
        }
        return x;
    }
}