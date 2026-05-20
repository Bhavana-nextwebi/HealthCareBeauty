using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for DashBoard
/// </summary>
public class DashBoard
{
    public DashBoard()
    {
        //
        // TODO: Add constructor logic here
        //
    }



    /// <summary>
    /// Get all  orders from db 
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <returns>All list</returns>
    public static List<Orders> GetLast10Orders(SqlConnection conGV)
    {
        List<Orders> orders = new List<Orders>();
        try
        {
            string query = @"Select top 10 o.*,  
                  b.Name as Name1, b.Email as Email1, b.Contact as Contact1, b.HouseNo as Address11, b.Locality as Address21, b.City as City1, b.Country as Country1, b.Pincode as Zip1, b.State as States 
                  from Orders as o Left join Buyers as b on b.OrderId = o.OrderId  Where (o.BookingStatus != 'Deleted'  or o.BookingStatus is  null) order by o.id desc";

            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                orders = (from DataRow dr in dt.Rows
                          select new Orders()
                          {
                              Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                              AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                              LastUpdatedOn = Convert.ToString(dr["LastUpdatedOn"]),
                              AdvanceAmount = Convert.ToString(dr["AdvanceAmount"]),
                              BalanceAmount = Convert.ToString(dr["BalanceAmount"]),
                              OrderId = Convert.ToString(dr["OrderId"]),
                              BookingNo = Convert.ToString(dr["BookingNo"]),
                              PaymentId = Convert.ToString(dr["PaymentId"]),
                              PaymentMode = Convert.ToString(dr["PaymentMode"]),
                              PaymentStatus = Convert.ToString(dr["PaymentStatus"]),
                              BookingStatus = Convert.ToString(dr["BookingStatus"]),
                              SubTotal = Convert.ToString(dr["SubTotal"]) == "" ? "0" : Convert.ToString(dr["SubTotal"]),
                              TotalPrice = Convert.ToString(dr["TotalPrice"]) == "" ? "0" : Convert.ToString(dr["TotalPrice"]),
                              UserGuid = Convert.ToString(dr["UserGuid"]),
                              Name = Convert.ToString(dr["Name1"]),
                              Email = Convert.ToString(dr["Email1"]),
                              Contact = Convert.ToString(dr["Contact1"])
                          }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetLast10Orders", ex.Message);
        }
        return orders;
    }


    public static decimal GetTotalSales(SqlConnection conGV)
    {
        decimal x = 0;
        try
        {
            string query = " Select Sum(try_convert(decimal, TotalPrice)) as TotalPrice from Orders Where  BookingStatus != 'Initiated' and  BookingStatus != 'Deleted'";
            SqlCommand cmd = new SqlCommand(query, conGV);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                decimal cnt = 0;
                decimal.TryParse(Convert.ToString(dt.Rows[0]["TotalPrice"]), out cnt);
                x = cnt;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetTotalSales", ex.Message);
        }
        return x;
    }


    public static int GetOrderCount(SqlConnection conGV)
    {
        int x = 0;
        try
        {
            string query = " Select * from Orders Where  BookingStatus!= 'Initiated' and BookingStatus!= 'Deleted'";
            SqlCommand cmd = new SqlCommand(query, conGV);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            x = dt.Rows.Count;
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetOrderCount", ex.Message);
        }
        return x;
    }

    public static int GetProductCount(SqlConnection conGV)
    {
        int x = 0;
        try
        {
            string query = "Select * from ProductDetails Where  Status != 'Deleted'";
            SqlCommand cmd = new SqlCommand(query, conGV);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            x = dt.Rows.Count;
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetCourseCount", ex.Message);
        }
        return x;
    }
    public static int GetBrandCount(SqlConnection conGV)
    {
        int x = 0;
        try
        {
            string query = " Select * from Brand Where Status='Active'";
            SqlCommand cmd = new SqlCommand(query, conGV);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            x = dt.Rows.Count;
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetBrandCount", ex.Message);
        }
        return x;
    }


    public static decimal NoOfBlogs(SqlConnection conGV)
    {
        decimal x = 0;
        try
        {
            string query = " Select Count(Id) as cntB from Blogs Where  Status != 'Deleted'";
            SqlCommand cmd = new SqlCommand(query, conGV);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                decimal cnt = 0;
                decimal.TryParse(Convert.ToString(dt.Rows[0]["cntB"]), out cnt);
                x = cnt;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetTotalSales", ex.Message);
        }
        return x;
    }

    public static decimal NoOfContacts(SqlConnection conGV)
    {
        decimal x = 0;
        try
        {
            string query = " Select Count(Id) as cntB from ContactUs Where  Status != 'Deleted'";
            SqlCommand cmd = new SqlCommand(query, conGV);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                decimal cnt = 0;
                decimal.TryParse(Convert.ToString(dt.Rows[0]["cntB"]), out cnt);
                x = cnt;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetTotalSales", ex.Message);
        }
        return x;
    }

    public static decimal TodaysOrder(SqlConnection conGV, string tDay)
    {
        decimal x = 0;
        try
        {
            string query = " Select Count(Id) as cntB from Orders Where  PaymentStatus = 'Paid' and Try_Convert(date, AddedOn)=@tDay";
            SqlCommand cmd = new SqlCommand(query, conGV);
            cmd.Parameters.AddWithValue("@tDay", SqlDbType.NVarChar).Value = tDay;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                decimal cnt = 0;
                decimal.TryParse(Convert.ToString(dt.Rows[0]["cntB"]), out cnt);
                x = cnt;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "NoOfEmailSubscribed", ex.Message);
        }
        return x;
    }

    public static decimal MonthsOrder(SqlConnection conGV, string mnth, string yr)
    {
        decimal x = 0;
        try
        {
            string query = " Select Count(Id) as cntB from Orders Where  PaymentStatus = 'Paid' and (Month(AddedOn) = @mnth and Year(AddedOn) = @yr)";
            SqlCommand cmd = new SqlCommand(query, conGV);
            cmd.Parameters.AddWithValue("@mnth", SqlDbType.NVarChar).Value = mnth;
            cmd.Parameters.AddWithValue("@yr", SqlDbType.NVarChar).Value = yr;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                decimal cnt = 0;
                decimal.TryParse(Convert.ToString(dt.Rows[0]["cntB"]), out cnt);
                x = cnt;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "NoOfEmailSubscribed", ex.Message);
        }
        return x;
    }

    public static MonthlyChart GetMonthlyValue(SqlConnection conGV)
    {
        MonthlyChart chart = new MonthlyChart();
        try
        { 

            int[] oSts = new int[6];
            int initiated = 0, inprocess = 0, dispatched = 0, delivered = 0, cancelled = 0, pending = 0, failed = 0;
            DateTime ddd = TimeStamps.UTCTime();
            DateTime stDate = new DateTime(ddd.Year, ddd.Month, 1);
            DateTime newStDate = new DateTime(ddd.Year, ddd.Month, DateTime.DaysInMonth(ddd.Year, ddd.Month));
            int tDays_ = DateTime.DaysInMonth(ddd.Year, ddd.Month);


            string query1 = @"Select top 1 (Select Count(Id) from Orders Where BookingStatus='Initiated' ) As Initiated,
	(Select Count(Id) from Orders Where BookingStatus='Delivered' ) As Delivered, 
	(Select Count(Id) from Orders Where BookingStatus='In Process' ) As InProcess, 
		(Select Count(Id) from Orders Where BookingStatus='Dispatched' ) As Dispatched, 
		(Select Count(Id) from Orders Where BookingStatus='Pending' ) As Pending, 
(Select Count(Id) from Orders Where BookingStatus='Failed' ) As Failed, 
		(Select Count(Id) from Orders Where BookingStatus='Cancelled' ) As Cancelled from Orders ";
            SqlCommand cmd1 = new SqlCommand(query1, conGV);
            SqlDataAdapter sda1 = new SqlDataAdapter(cmd1);
            DataTable dt1 = new DataTable();
            sda1.Fill(dt1);
            if (dt1.Rows.Count > 0)
            {
                int.TryParse(Convert.ToString(dt1.Rows[0]["Initiated"]), out initiated);
                int.TryParse(Convert.ToString(dt1.Rows[0]["Delivered"]), out delivered);
                int.TryParse(Convert.ToString(dt1.Rows[0]["InProcess"]), out inprocess);
                int.TryParse(Convert.ToString(dt1.Rows[0]["Dispatched"]), out dispatched);
                int.TryParse(Convert.ToString(dt1.Rows[0]["Cancelled"]), out cancelled);
                int.TryParse(Convert.ToString(dt1.Rows[0]["Failed"]), out failed);
                oSts[0] = initiated;
                oSts[1] = inprocess;
                oSts[2] = dispatched;
                oSts[3] = delivered;
                oSts[4] = cancelled;
                oSts[5] = failed;
            }
            else
            {
                oSts[0] = 0;
                oSts[1] = 0;
                oSts[2] = 0;
                oSts[3] = 0;
                oSts[4] = 0;
                oSts[5] = 0;
            }
            chart.OrderStatus = oSts;

            string query = " Select Sum(TRY_CONVERT(decimal(10,2), TotalPrice)) SaleAmount,  Count(TRY_CONVERT(decimal(10,2), TotalPrice)) SaleAmount, Day(AddedOn) Day_,  Month(AddedOn) Month_, Year(AddedOn) Year_ from Orders Where (TRY_CONVERT(date, AddedOn) Between @StartDate and @EndDate) and (BookingStatus !='Deleted' or BookingStatus is null) and BookingStatus !='Cancelled'  and  BookingStatus !='Pending' and BookingStatus !='Initiated'  and BookingStatus != 'Failed' Group By Day(AddedOn), Month(AddedOn),  Year(AddedOn)  order by Year(AddedOn) Desc, Month(AddedOn), Day(AddedOn) desc";
            SqlCommand cmd = new SqlCommand(query, conGV);
            cmd.Parameters.AddWithValue("@StartDate", SqlDbType.NVarChar).Value = stDate.ToString("dd/MMM/yyyy");
            cmd.Parameters.AddWithValue("@EndDate", SqlDbType.NVarChar).Value = newStDate.ToString("dd/MMM/yyyy");
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                int i = 0;
                string[] dmons = new string[tDays_];
                decimal[] sMts = new decimal[tDays_];
                for (DateTime dtts = stDate; dtts <= newStDate;)
                {
                    var calls = dt.AsEnumerable().Where(v => ((v.Field<int>("Month_") == dtts.Month) && (v.Field<int>("Year_") == dtts.Year) && (v.Field<int>("Day_") == dtts.Day)));
                    if (calls.Count() > 0)
                    {
                        var sl = calls.Select(x => new { SaleAmount = x.Field<decimal>("SaleAmount") }).FirstOrDefault();

                        decimal saleAmt = sl != null ? sl.SaleAmount : 0;
                        dmons[i] = dtts.ToString("dd MMM yy");
                        sMts[i] = saleAmt;
                    }
                    else
                    {
                        dmons[i] = dtts.ToString("dd MMM yy");
                        sMts[i] = 0;
                    }
                    i++;
                    dtts = dtts.AddDays(1);
                }

                chart.MonthNYear = dmons;
                chart.MonthNYearSale = sMts;


            }
            else
            {
                string[] dmons = new string[tDays_];
                decimal[] sMts = new decimal[tDays_];
                int i = 0;
                for (DateTime dtts = stDate; dtts <= newStDate;)
                {
                    dmons[i] = dtts.ToString("dd MMM yy");
                    sMts[i] = 0;
                    i++;
                    dtts = dtts.AddDays(1);
                }
                chart.MonthNYear = dmons;
                chart.MonthNYearSale = sMts;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetMonthlyValue", ex.Message);
        }
        return chart;
    }

    public static MonthlyChart DashBoardOther(SqlConnection conGV, string mn, string yr)
    {
        MonthlyChart chart = new MonthlyChart();
        try
        {
        
            DateTime stDate = new DateTime(Convert.ToInt32(yr), Convert.ToInt32(mn), 1);
            DateTime newStDate = new DateTime(Convert.ToInt32(yr), Convert.ToInt32(mn), DateTime.DaysInMonth(Convert.ToInt32(yr), Convert.ToInt32(mn)));
            int tDays_ = DateTime.DaysInMonth(Convert.ToInt32(yr), Convert.ToInt32(mn));


            string query = " Select Sum(TRY_CONVERT(decimal(10,2), TotalPrice)) SaleAmount,  Count(TRY_CONVERT(decimal(10,2), TotalPrice)) SaleAmount, Day(AddedOn) Day_,  Month(AddedOn) Month_, Year(AddedOn) Year_ from Orders Where (TRY_CONVERT(date, AddedOn) Between @StartDate and @EndDate) and (BookingStatus !='Deleted' or BookingStatus is null) and BookingStatus !='Cancelled'  and  BookingStatus !='Pending' and BookingStatus !='Initiated'  and BookingStatus != 'Failed' Group By Day(AddedOn), Month(AddedOn),  Year(AddedOn)  order by Year(AddedOn) Desc, Month(AddedOn), Day(AddedOn) desc";
            SqlCommand cmd = new SqlCommand(query, conGV);
            cmd.Parameters.AddWithValue("@StartDate", SqlDbType.NVarChar).Value = stDate.ToString("dd/MMM/yyyy");
            cmd.Parameters.AddWithValue("@EndDate", SqlDbType.NVarChar).Value = newStDate.ToString("dd/MMM/yyyy");
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                int i = 0;
                string[] dmons = new string[tDays_];
                decimal[] sMts = new decimal[tDays_];
                for (DateTime dtts = stDate; dtts <= newStDate;)
                {
                    var calls = dt.AsEnumerable().Where(v => ((v.Field<int>("Month_") == dtts.Month) && (v.Field<int>("Year_") == dtts.Year) && (v.Field<int>("Day_") == dtts.Day)));
                    if (calls.Count() > 0)
                    {
                        var sl = calls.Select(x => new { SaleAmount = x.Field<decimal>("SaleAmount") }).FirstOrDefault();

                        decimal saleAmt = sl != null ? sl.SaleAmount : 0;
                        dmons[i] = dtts.ToString("dd MMM yy");
                        sMts[i] = saleAmt;
                    }
                    else
                    {
                        dmons[i] = dtts.ToString("dd MMM yy");
                        sMts[i] = 0;
                    }
                    i++;
                    dtts = dtts.AddDays(1);
                }

                chart.MonthNYear = dmons;
                chart.MonthNYearSale = sMts;


            }
            else
            {
                string[] dmons = new string[tDays_];
                decimal[] sMts = new decimal[tDays_];
                int i = 0;
                for (DateTime dtts = stDate; dtts <= newStDate;)
                {
                    dmons[i] = dtts.ToString("dd MMM yy");
                    sMts[i] = 0;
                    i++;
                    dtts = dtts.AddDays(1);
                }
                chart.MonthNYear = dmons;
                chart.MonthNYearSale = sMts;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetMonthlyValue", ex.Message);
        }
        return chart;
    }


}

public class MonthlyChart
{
    public string[] MonthNYear { get; set; }
    public decimal[] MonthNYearSale { get; set; }
    public int[] OrderStatus { get; set; }

}