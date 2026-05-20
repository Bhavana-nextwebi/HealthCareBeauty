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

public partial class Admin_product_review : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strIcon = "", strdoc = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindAllProduct();
        }
    }

    /// <summary>
    /// Bind All posted ad
    /// </summary>
    public void BindAllProduct()
    { 
        try
        { 
            List<AddRatings> ratings = AddRatings.BindAllRiview(conGV); 
            if (ratings.Count > 0)
            {
                GridView1.DataSource = ratings;
                GridView1.DataBind();
                GridView1.Visible = true;
                GridView1.HeaderRow.TableSection = TableRowSection.TableHeader;  
            }
            else
            {
                GridView1.Visible = false; 
            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "BindAllProduct", ex.Message);
        }
    }

 


    public override void VerifyRenderingInServerForm(Control control)
    {
        /* Verifies that the control is rendered */
    }

    protected void btnExport_Click(object sender, EventArgs e)
    {
        Response.ClearContent();
        Response.Buffer = true;
        Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "Reviews.xls"));
        Response.ContentType = "application/ms-excel";
        StringWriter sw = new StringWriter();
        HtmlTextWriter htw = new HtmlTextWriter(sw);
        GridView1.AllowPaging = false;
        BindAllProduct();
        GridView1.RenderControl(htw);
        Response.Write(sw.ToString());
        Response.End();
    }

    /// <summary>
    /// Specific posted ad delete
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    //protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
    //{
    //    lblStatus.Visible = true;
    //    try
    //    {
    //        string id = GridView1.DataKeys[e.RowIndex].Value.ToString();
    //        int exec = AddRatings.DeleteReview(conGV, id);
    //        if (exec > 0)
    //        {
    //            lblStatus.Text = "deleted successfully";
    //            lblStatus.Attributes.Add("class", "alert alert-success");
    //            BindAllProduct();
    //        }
    //        else
    //        {
    //            lblStatus.Text = "There is some problem. Please try after some time";
    //            lblStatus.Attributes.Add("class", "alert alert-danger");
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        CommonClass.CaptureException(Request.Url.PathAndQuery, "GridView1_RowDeleting", ex.Message);
    //        lblStatus.Text = "There is some problem. Please try after some time";
    //        lblStatus.Attributes.Add("class", "alert alert-danger");
    //    }
    //}

    /// <summary>
    /// posted ad Grid page change
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            GridView1.PageIndex = e.NewPageIndex;
            BindAllProduct();
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "GridView1_PageIndexChanging", ex.Message);
        }
    }


    /// <summary>
    /// Search posted ad
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        BindAllProduct();
    }
    [WebMethod(EnableSession = true)]
    public static string Delete(string id)
    {
        string x = "";
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            AddRatings rat = new AddRatings();
            rat.Id = Convert.ToInt32(id);
           // rat.AddedOn = DateTime.UtcNow;
            rat.Added_IP = CommonModel.IPAddress();
            int exec = AddRatings.DeleteRating(conGV, rat);
            if (exec > 0)
            {
                x = "Success";
            }
            else
            {
                x = "W";
            }
        }
        catch (Exception ex)
        {
            x = "W";
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "Delete", ex.Message);
        }
        return x;
    }
}