using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_order_report : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strOrders = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        btnCancel.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnCancel, null) + ";");
        btnDelete.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnDelete, null) + ";");
        btnDelivered.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnDelivered, null) + ";");
        btnDispatch.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnDispatch, null) + ";");
        btnExport.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnExport, null) + ";");
        if (!IsPostBack)
        {
            if (Request.QueryString["t"] == "Today")
            {
                ddlDay.SelectedIndex = 1;
            }
            if (Request.QueryString["s"] == "Paid")
            {
                ddlPStatus.SelectedIndex = 2;
            }
            BindDetailedReport();
        }
    }

    public List<Reports> BindDetailedReport()
    {
        List<Reports> orders = null;
        try
        {
            strOrders = "";
            // Reports.GetaAllOrders(conGV).OrderByDescending(s => s.Id).ToList();
            if (ddlPStatus.SelectedIndex > 0 || ddlStatus.SelectedIndex > 0 || ddlDay.SelectedIndex > 0 || txtFrom.Text != "" || txtTo.Text != "")
            {
                DateTime startDate = TimeStamps.UTCTime().AddDays(-30);
                DateTime endDate = TimeStamps.UTCTime();
                if (ddlDay.SelectedIndex > 0)
                {
                    switch (ddlDay.SelectedIndex)
                    {
                        case 1:
                            startDate = TimeStamps.UTCTime().AddDays(-1);
                            endDate = TimeStamps.UTCTime();
                            break;
                        case 2:
                            startDate = TimeStamps.UTCTime().AddDays(-7);
                            endDate = TimeStamps.UTCTime();
                            break;
                        case 3:
                            startDate = TimeStamps.UTCTime().AddDays(-30);
                            endDate = TimeStamps.UTCTime();
                            break;
                    }
                }
                if (txtFrom.Text != "" && txtTo.Text != "")
                {
                    orders = Reports.GetAllOrdersReport(conGV).Where(s => s.BookingStatus != "Deleted" & (s.AddedOn.Date >= Convert.ToDateTime(txtFrom.Text).Date && s.AddedOn.Date <= Convert.ToDateTime(txtTo.Text).Date) && (ddlDay.SelectedItem.Value == "" || (s.AddedOn.Date >= startDate.Date && s.AddedOn.Date <= endDate.Date)) && (ddlStatus.SelectedItem.Value == "" || s.BookingStatus == ddlStatus.SelectedItem.Value) && (ddlPStatus.SelectedItem.Value == "" || s.PaymentStatus == ddlPStatus.SelectedItem.Value)).OrderByDescending(s => s.Id).ToList();
                }
                else
                {
                    orders = Reports.GetAllOrdersReport(conGV).Where(s => s.BookingStatus != "Deleted" & (ddlDay.SelectedItem.Value == "" || (s.AddedOn.Date >= startDate.Date && s.AddedOn.Date <= endDate.Date)) && (ddlStatus.SelectedItem.Value == "" || s.BookingStatus == ddlStatus.SelectedItem.Value) && (ddlPStatus.SelectedItem.Value == "" || s.PaymentStatus == ddlPStatus.SelectedItem.Value)).OrderByDescending(s => s.Id).ToList();
                }
            }
            else
            {
                orders = Reports.GetAllOrdersReport(conGV).Where(s => s.BookingStatus != "Deleted").OrderByDescending(s => s.Id).ToList();
            }
            if (orders.Count > 0)
            {
                myTable.DataSource = orders;
                myTable.DataBind();
                myTable.Visible = true;
                myTable.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {
                myTable.Visible = false;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindDetailedReport", ex.Message);
        }
        return orders;
    }

    protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        try
        {

        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GridView1_RowDeleting", ex.Message);
        }
    }

    protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            myTable.PageIndex = e.NewPageIndex;
            BindDetailedReport();
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GridView1_PageIndexChanging", ex.Message);
        }
    }

    protected void myTable_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string status = myTable.DataKeys[e.Row.RowIndex].Values["BookingStatus"].ToString();
                string Pstatus = myTable.DataKeys[e.Row.RowIndex].Values["PaymentStatus"].ToString();
                Label lbl = (Label)e.Row.FindControl("lblOrderStatus");
                Label lblP = (Label)e.Row.FindControl("lblPaymentStatus");
                lbl.Text = status;
                lblP.Text = Pstatus;

                switch (status)
                {
                    case "Initiated":
                        lbl.Attributes.Add("class", " shadow badge outline-badge-warning");
                        break;
                    case "Pending":
                        lbl.Attributes.Add("class", " badge outline-badge-secondary shadow");
                        break;
                    case "In Process":
                        lbl.Attributes.Add("class", " badge outline-badge-info shadow");
                        break;
                    case "Cancelled":
                        lbl.Attributes.Add("class", " shadow badge outline-badge-danger");
                        break;
                    case "Dispatched":
                        lbl.Attributes.Add("class", " shadow badge outline-badge-primary");
                        break;
                    case "Delivered":
                        lbl.Attributes.Add("class", " shadow badge outline-badge-success");
                        break;
                }

                switch (Pstatus)
                {
                    case "Initiated":
                        lblP.Attributes.Add("class", " shadow badge badge-warning");
                        break;
                    case "Failed":
                        lblP.Attributes.Add("class", " shadow badge badge-danger");
                        break;
                    case "Paid":
                        lblP.Attributes.Add("class", " shadow badge badge-success");
                        break;
                }

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "myTable_RowDataBound", ex.Message);
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        BindDetailedReport();
    }

    protected void btnDispatch_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            if (Page.IsValid)
            {
                int i = 0;
                foreach (GridViewRow gd in myTable.Rows)
                {
                    CheckBox chk = (gd.FindControl("CheckBox1") as CheckBox);
                    if (chk.Checked)
                    {
                        string oGuid = myTable.DataKeys[gd.RowIndex].Values["OrderId"].ToString();
                        i += Reports.DispatchOrder(conGV, oGuid, txtAwbNumber.Text, txtCourierName.Text, txtLink.Text);
                        //Reports.SendEmailOut(conGV, oGuid);

                    }
                }
                lblStatus.Text = i + " Rows updated";
                lblStatus.Attributes.Add("class", "alert alert-success");
                BindDetailedReport();
            }
        }
        catch (Exception ex)
        {
            lblStatus.Text = ex.Message;
            lblStatus.Attributes.Add("class", "alert alert-danger");
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnDispatch_Click", ex.Message);
        }
    }

    protected void btnDelivered_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            int i = 0;
            foreach (GridViewRow gd in myTable.Rows)
            {
                CheckBox chk = (gd.FindControl("CheckBox1") as CheckBox);
                if (chk.Checked)
                {
                    string oGuid = myTable.DataKeys[gd.RowIndex].Values["OrderId"].ToString();
                    i += Reports.DeliveredOrder(conGV, oGuid);
                    //Reports.SendToUserMail(conGV, oGuid, "deliver", "", "", "");
                }
            }
            lblStatus.Text = i + " Rows updated";
            lblStatus.Attributes.Add("class", "alert alert-success");
            BindDetailedReport();

        }
        catch (Exception ex)
        {
            lblStatus.Text = ex.Message;
            lblStatus.Attributes.Add("class", "alert alert-danger");
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnDelivered_Click", ex.Message);
        }
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            int i = 0;
            foreach (GridViewRow gd in myTable.Rows)
            {
                CheckBox chk = (gd.FindControl("CheckBox1") as CheckBox);
                if (chk.Checked)
                {
                    string oGuid = myTable.DataKeys[gd.RowIndex].Values["OrderId"].ToString();
                    i += Reports.CancelOrder(conGV, oGuid);
                    //Reports.SendToUserMail(conGV, oGuid, "cancel", "", "", "");
                }
            }
            lblStatus.Text = i + " Rows updated";
            lblStatus.Attributes.Add("class", "alert alert-success");
            BindDetailedReport();

        }
        catch (Exception ex)
        {
            lblStatus.Text = ex.Message;
            lblStatus.Attributes.Add("class", "alert alert-danger");
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnCancel_Click", ex.Message);
        }
    }

    protected void btnDelete_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            int i = 0;
            foreach (GridViewRow gd in myTable.Rows)
            {
                CheckBox chk = (gd.FindControl("CheckBox1") as CheckBox);
                if (chk.Checked)
                {
                    string oGuid = myTable.DataKeys[gd.RowIndex].Values["OrderId"].ToString();
                    i += Reports.DeleteOrder(conGV, oGuid);
                }
            }
            lblStatus.Text = i + " Rows updated";
            lblStatus.Attributes.Add("class", "alert alert-success");
            BindDetailedReport();

        }
        catch (Exception ex)
        {
            lblStatus.Text = ex.Message;
            lblStatus.Attributes.Add("class", "alert alert-danger");
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnDelete_Click", ex.Message);
        }
    }

    public override void VerifyRenderingInServerForm(Control control)
    {
        /* Verifies that the control is rendered */
    }

    protected void btnExport_Click(object sender, EventArgs e)
    {
        try
        {
            Response.ClearContent();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "Orders.xls"));
            Response.ContentType = "application/ms-excel";
            StringWriter sw = new StringWriter();
            HtmlTextWriter htw = new HtmlTextWriter(sw);
            GridView GridView1 = new GridView();

            GridView1.AllowPaging = false;
            GridView1.DataSource = BindDetailedReport();
            GridView1.DataBind();

            GridView1.RenderControl(htw);
            Response.Write(sw.ToString());
            Response.End();
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnExport_Click", ex.Message);
        }
    }
    [WebMethod(EnableSession = true)]
    public static string MarkAsPaid(string OrderId)
    {
        string result = "";
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            var ord = new Orders()
            {
                OrderId = OrderId,
                PaymentStatus = "Paid",
                Status = "Success",
                BookingStatus = "In Process",
            };
            SendToUser(OrderId);
            var exe = Reports.UpdatePaymentStatus(conGV, ord);
            if(exe > 0)
            {
                result = "Success";
            }
            else
            {
                result = "Failed";
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "MarkAsPaid", ex.Message);
        }
        return result;
    }

    public static void SendToUser(string bid)
    {
        SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
        try
        {
            string dis = "";
            string query = "Select o.*,b.HouseNo,b.Locality,b.City,b.PinCode, b.Name as Name1, b.Email as Email1, b.Contact as Contact1 from Orders o inner join Buyers b on b.OrderId=o.OrderId where o.OrderId=@OrderId ";
            SqlCommand cmd = new SqlCommand(query, conGV);
            cmd.Parameters.AddWithValue("@OrderId", SqlDbType.NVarChar).Value = bid;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {

                if (Convert.ToString(dt.Rows[0]["Discount"]) != "")
                {
                    dis = @"<tr><td colspan='3' align='right'>Discount</td><td align='center'>₹" + dt.Rows[0]["Discount"] + @"</td></tr>";
                }
                else
                {
                    dis = "";
                }

                string adv = "", blnc = "";

                if (Convert.ToString(dt.Rows[0]["PaymentMode"]).ToLower() == "cod20")
                {
                    adv = @"<tr><td colspan='3' align='right'>Advance booking amount paid</td><td align='center'>₹" + dt.Rows[0]["AdvanceAmount"] + @"</td></tr>";
                    blnc = @"<tr><td colspan='3' align='right'>COD</td><td align='center'>₹" + dt.Rows[0]["BalanceAmount"] + @"</td></tr>";
                }


                string package = PackageDetails(Convert.ToString(dt.Rows[0]["OrderId"]));
                string table = "<table width='100%' border='1'><tr style='background: #c07003;color: #fff;text-align:center'><th>Item</th><th>Quantity</th><th>Price</th><th>Total</th></tr>" + package + "<tr><td colspan='3' align='right'>Sub Total</td><td align='center'>₹" + dt.Rows[0]["SubTotal"] + @"</td></tr><tr><td colspan='3' align='right'>Shipping Charge</td><td align='center'>₹" + dt.Rows[0]["ShipAmt"] + @"</td></tr>" + dis + @"<tr><td colspan='3' align='right'>Order Total</td><td align='center'>₹" + dt.Rows[0]["TotalPrice"] + @"</td></tr>" + adv + blnc + "</table>";

                //// Text message
                //CommonClass.SendOrderSuccessFull(Convert.ToString(dt.Rows[0]["Name"]), Convert.ToString(dt.Rows[0]["Contact"]), Convert.ToString(dt.Rows[0]["BookingNo"]));

                var cnt1 = Convert.ToString(dt.Rows[0]["Contact1"]);
                ///Email
                CommonClass.BookingConfirmed(Convert.ToString(dt.Rows[0]["BookingNo"]), table + "<br />", Convert.ToString(dt.Rows[0]["Name1"]), Convert.ToString(dt.Rows[0]["Email1"]), cnt1, Convert.ToString(dt.Rows[0]["TotalPrice"]), Convert.ToString(dt.Rows[0]["HouseNo"]), Convert.ToString(dt.Rows[0]["Locality"]), Convert.ToString(dt.Rows[0]["City"]), Convert.ToString(dt.Rows[0]["PinCode"]), Convert.ToString(dt.Rows[0]["AddedOn"]));
                CommonClass.BookingConfirmedAdmin(Convert.ToString(dt.Rows[0]["BookingNo"]), table + "<br />", Convert.ToString(dt.Rows[0]["Name1"]), Convert.ToString(dt.Rows[0]["Email1"]), cnt1, Convert.ToString(dt.Rows[0]["TotalPrice"]), Convert.ToString(dt.Rows[0]["HouseNo"]), Convert.ToString(dt.Rows[0]["Locality"]), Convert.ToString(dt.Rows[0]["City"]), Convert.ToString(dt.Rows[0]["PinCode"]), Convert.ToString(dt.Rows[0]["AddedOn"]));

                //SMS
                if (cnt1 != "" && cnt1.Length >= 10)
                {
                    SMSServices.SendOrderSuccess(cnt1, Convert.ToString(dt.Rows[0]["BookingNo"]));
                }

            }
        }
        catch (Exception ex)
        {

        }
    }

    public static string PackageDetails(string bid)
    {
        SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
        string pck = "";
        try
        {

            string query = "Select b.*, p.ProductName from OrderDetails as b inner join ProductDetails as p on p.id = b.ProductId where b.OrderId =@OrderId";
            SqlCommand cmd = new SqlCommand(query, conGV);
            cmd.Parameters.AddWithValue("@OrderId", SqlDbType.NVarChar).Value = bid;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    pck += "<tr><td align='center'>" + dr["ProductName"] + "</td><td align='center'> " + dr["Quantity"] + "</td><td align='center'>&#8377;" + dr["Price"] + "</td><td align='center'>&#8377;" + (Convert.ToDecimal(dr["Price"]) * Convert.ToDecimal(dr["Quantity"])) + "</td></tr>";
                }
            }
        }
        catch (Exception ex)
        {

        }
        return pck;
    }

}