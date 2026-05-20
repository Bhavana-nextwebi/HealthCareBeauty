using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_dashboard : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strTotalSales = "", strTotalProduct = "", strContact = "", strTotalOrder = "", strTotalCustomer = "", strOrders = "", strReviews = "", strBlogs = "", strEmails = "";
    public string strDemo = "", strMonths = "", strQEnroll = "", strTrainer = "", strLeadTimeline = "", strMonthEnquiry = "", strToday = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            DateTime dTime = TimeStamps.UTCTime();
            BindLast12Month();
            strTotalSales = DashBoard.GetTotalSales(conGV).ToString(".##");
            strTotalProduct = DashBoard.GetProductCount(conGV).ToString();
            strTotalOrder = DashBoard.GetOrderCount(conGV).ToString();
            strTotalCustomer = DashBoard.GetBrandCount(conGV).ToString();
            strBlogs = DashBoard.NoOfBlogs(conGV).ToString();
            strContact = DashBoard.NoOfContacts(conGV).ToString();
            strMonthEnquiry = DashBoard.MonthsOrder(conGV, dTime.Month.ToString(), dTime.Year.ToString()).ToString();
            strToday = DashBoard.TodaysOrder(conGV, dTime.ToString("dd/MMM/yyyy")).ToString();
            BindTop10();
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "Page_Load", ex.Message);
        }
    }

    public void BindLast12Month()
    {
        try
        {
            int yr = DateTime.Now.Year;
            for (int i = 0; i < 12; i++)
            {
                strMonths += "<a class='dropdown-item' data-mmm='" + DateTime.Now.AddMonths(-(i)).ToString("MMM") + "' data-mon='" + DateTime.Now.AddMonths(-(i)).Month + "' data-yr='" + DateTime.Now.AddMonths(-(i)).ToString("yyyy") + "' href='javascript:void(0);'>" + DateTime.Now.AddMonths(-(i)).ToString("MMM") + " " + DateTime.Now.AddMonths(-(i)).ToString("yyyy") + "</a>";
            }
        }
        catch (Exception ec)
        {

        }
    }

    public string BindName(string nm)
    {
        try
        {
            if (nm == "")
            {
                nm = "--";
            }
            else if (nm.Split(' ').Length > 1)
            {
                nm = nm.Split(' ')[0].Substring(0, 1) + nm.Split(' ')[1].Substring(0, 1);
            }
            else if (nm.Length > 1)
            {
                nm = nm.Substring(0, 2);
            }
            else
            {
                nm = (nm + nm);
            }
        }
        catch (Exception ex)
        {

        }
        return nm;
    }


    public void BindTop10()
    {
        try
        {
            strOrders = "";
            List<Orders> orders = DashBoard.GetLast10Orders(conGV).OrderByDescending(s => s.Id).Take(5).ToList();
            int i = 0;
            foreach (Orders ord in orders)
            {

                string pStatus = "";
                switch (ord.PaymentStatus)
                {
                    case "Initiated":
                        pStatus = "rate-dec";
                        break;
                    case "Paid":
                        pStatus = "rate-inc";
                        break;
                    case "Failed":
                        pStatus = "rate-dec";
                        break;

                }

                strOrders += @"<div class='transactions-list'>
                            <div class='t-item'>
                                <div class='t-company-name'>
                                    <div class='t-icon'>
                                        <div class='icon'>
                                           " + BindName(ord.Name).ToUpper() + @"
                                        </div>
                                    </div>
                                    <div class='t-name'>
                                        <h4><a href='/receipt.aspx?id=" + ord.OrderId + @"' target='_blank'>" + ord.Name + @" (" + ord.Contact + @")</a></h4>
                                        <p class='meta-date'>" + ord.AddedOn.ToString("dd MMM yyyy hh:mm tt") + @"</p>
                                    </div>

                                </div>
                                <div class='t-rate " + pStatus + @"'>
                                    <p><span>₹" + ord.TotalPrice + @"</span></p>
                                </div>
                            </div>
                        </div>";
                i++;

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindTop10", ex.Message);
        }
    }

    [WebMethod(EnableSession = true)]
    public static MonthlyChart DashBoardD()
    {
        SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
        MonthlyChart slp = DashBoard.GetMonthlyValue(conGV);
        return slp;
    }

    [WebMethod(EnableSession = true)]
    public static MonthlyChart DashBoardMonths(string mnth, string yr)
    {
        SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
        MonthlyChart slp = DashBoard.DashBoardOther(conGV, mnth, yr);
        return slp;
    }



}