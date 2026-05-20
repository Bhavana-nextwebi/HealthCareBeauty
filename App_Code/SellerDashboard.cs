using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for SellerDashboard
/// </summary>
public class SellerDashboard
{
    public SellerDashboard()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    public static decimal GetTotalSales(SqlConnection conGV, string seller)
    {
        decimal x = 0;
        try
        {
            string query = " Select Sum(try_convert(decimal, TotalPrice)) as TotalPrice from Orders Where  BookingStatus != 'Initiated' and  BookingStatus != 'Deleted'  and OrderId in (Select distinct OrderId From OrderDetails as od Inner join ProductDetails as pd on pd.Id=od.ProductId Where pd.SellerGuid=@SellerGuid)";
            SqlCommand cmd = new SqlCommand(query, conGV);
            cmd.Parameters.AddWithValue("@SellerGuid", SqlDbType.NVarChar).Value = seller;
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

    public static int GetOrderCount(SqlConnection conGV, string seller)
    {
        int x = 0;
        try
        {
            string query = " Select * from Orders Where  BookingStatus!= 'Initiated' and BookingStatus!= 'Deleted' and OrderId in (Select distinct OrderId From OrderDetails as od Inner join ProductDetails as pd on pd.Id=od.ProductId Where pd.SellerGuid=@SellerGuid)";
            SqlCommand cmd = new SqlCommand(query, conGV);
            cmd.Parameters.AddWithValue("@SellerGuid", SqlDbType.NVarChar).Value = seller;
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

    public static int GetProductCount(SqlConnection conGV, string seller)
    {
        int x = 0;
        try
        {
            string query = "Select * from ProductDetails Where Status != 'Deleted' and SellerGuid=@SellerGuid";
            SqlCommand cmd = new SqlCommand(query, conGV);
            cmd.Parameters.AddWithValue("@SellerGuid", SqlDbType.NVarChar).Value = seller;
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
    public static decimal TodaysOrder(SqlConnection conGV, string seller, string tDay)
    {
        decimal x = 0;
        try
        {
            string query = " Select Count(Id) as cntB from Orders Where  PaymentStatus = 'Paid' and Try_Convert(date, AddedOn)=@tDay  and OrderId in (Select distinct OrderId From OrderDetails as od Inner join ProductDetails as pd on pd.Id=od.ProductId Where pd.SellerGuid=@SellerGuid)";
            SqlCommand cmd = new SqlCommand(query, conGV);
            cmd.Parameters.AddWithValue("@tDay", SqlDbType.NVarChar).Value = tDay;
            cmd.Parameters.AddWithValue("@SellerGuid", SqlDbType.NVarChar).Value = seller;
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

    public static List<SellerOrder> GetLast10SellerOrders(SqlConnection conGV, string seller)
    {

        List<SellerOrder> categories = new List<SellerOrder>();
        try
        {
            string query = "Select top 5 o.Id,o.OrderId, o.BookingNo, o.BookingStatus, o.PaymentStatus,o.UserGuid, o.PaymentMode,o.AddedOn,o.LastUpdatedOn, od.Price, od.PriceId, od.ProductName, od.Quantity, b.Name as UserName, b.Email as EmailId, b.Contact as ContactNo, b.AltContact, b.City, b.State  from Orders as o inner join Buyers as b on o.OrderId = b.OrderId inner join OrderDetails as od on od.OrderId = o.OrderId where o.Status !='Deleted' and o.Status !='Initiated' and od.ProductId in (Select Id from ProductDetails Where SellerGuid=@SellerGuid and Id=od.ProductId) Order by o.Id Desc";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@SellerGuid", SqlDbType.NVarChar).Value = seller;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                categories = (from DataRow dr in dt.Rows
                              select new SellerOrder()
                              {
                                  Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                  UserGuid = Convert.ToString(dr["UserGuid"]),
                                  AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                  LastUpdatedOn = Convert.ToDateTime(Convert.ToString(dr["LastUpdatedOn"])),
                                  BookingNo = Convert.ToString(dr["BookingNo"]),
                                  PaymentStatus = Convert.ToString(dr["PaymentStatus"]),
                                  OrderId = Convert.ToString(dr["OrderId"]),
                                  Price = Convert.ToString(dr["Price"]),
                                  PriceId = Convert.ToString(dr["PriceId"]),
                                  ProductName = Convert.ToString(dr["ProductName"]),
                                  Quantity = Convert.ToString(dr["Quantity"]),
                                  BookingStatus = Convert.ToString(dr["BookingStatus"]),
                                  PaymentMode = Convert.ToString(dr["PaymentMode"]),
                                  AltContact = Convert.ToString(dr["AltContact"]),
                                  City = Convert.ToString(dr["City"]),
                                  ContactNo = Convert.ToString(dr["ContactNo"]),
                                  EmailId = Convert.ToString(dr["EmailId"]),
                                  States = Convert.ToString(dr["State"]),
                                  UserName = Convert.ToString(dr["UserName"])
                              }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllOrdersReport", ex.Message);
        }
        return categories;
    }

    public static MonthlyChart GetMonthlyValue(SqlConnection conGV, string seller)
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


            string query1 = @"GetSellerOrderStatusStats";
            SqlCommand cmd1 = new SqlCommand(query1, conGV);
            cmd1.Parameters.AddWithValue("@SellerGuid", SqlDbType.NVarChar).Value = seller;
            cmd1.CommandType = CommandType.StoredProcedure;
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

            string query = " Select Sum(TRY_CONVERT(decimal(10,2), Price)) SaleAmount,  Count(TRY_CONVERT(decimal(10,2), Price)) SaleAmount, Day(AddedOn) Day_,  Month(AddedOn) Month_, Year(AddedOn) Year_ from Orders as o inner join OrderDetails as od on od.OrderId= o.OrderId Where (TRY_CONVERT(date, AddedOn) Between @StartDate and @EndDate) and (BookingStatus !='Deleted' or BookingStatus is null) and BookingStatus !='Cancelled'  and  BookingStatus !='Pending' and BookingStatus !='Initiated'  and BookingStatus != 'Failed' and od.ProductId in (Select Id from ProductDetails Where SellerGuid = @SellerGuid and Id=od.ProductId) Group By Day(AddedOn), Month(AddedOn),  Year(AddedOn)  order by Year(AddedOn) Desc, Month(AddedOn), Day(AddedOn) desc";
            SqlCommand cmd = new SqlCommand(query, conGV);
            cmd.Parameters.AddWithValue("@StartDate", SqlDbType.NVarChar).Value = stDate.ToString("dd/MMM/yyyy");
            cmd.Parameters.AddWithValue("@EndDate", SqlDbType.NVarChar).Value = newStDate.ToString("dd/MMM/yyyy");
            cmd.Parameters.AddWithValue("@SellerGuid", SqlDbType.NVarChar).Value = seller;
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

    public static MonthlyChart DashBoardOther(SqlConnection conGV, string seller, string mn, string yr)
    {
        MonthlyChart chart = new MonthlyChart();
        try
        {

            DateTime stDate = new DateTime(Convert.ToInt32(yr), Convert.ToInt32(mn), 1);
            DateTime newStDate = new DateTime(Convert.ToInt32(yr), Convert.ToInt32(mn), DateTime.DaysInMonth(Convert.ToInt32(yr), Convert.ToInt32(mn)));
            int tDays_ = DateTime.DaysInMonth(Convert.ToInt32(yr), Convert.ToInt32(mn));


            string query = " Select Sum(TRY_CONVERT(decimal(10,2), Price)) SaleAmount,  Count(TRY_CONVERT(decimal(10,2), Price)) SaleAmount, Day(AddedOn) Day_,  Month(AddedOn) Month_, Year(AddedOn) Year_ from Orders as o inner join OrderDetails as od on od.OrderId= o.OrderId Where (TRY_CONVERT(date, AddedOn) Between @StartDate and @EndDate) and (BookingStatus !='Deleted' or BookingStatus is null) and BookingStatus !='Cancelled'  and  BookingStatus !='Pending' and BookingStatus !='Initiated'  and BookingStatus != 'Failed' and od.ProductId in (Select Id from ProductDetails Where SellerGuid = @SellerGuid and Id=od.ProductId) Group By Day(AddedOn), Month(AddedOn),  Year(AddedOn)  order by Year(AddedOn) Desc, Month(AddedOn), Day(AddedOn) desc";
            SqlCommand cmd = new SqlCommand(query, conGV);
            cmd.Parameters.AddWithValue("@StartDate", SqlDbType.NVarChar).Value = stDate.ToString("dd/MMM/yyyy");
            cmd.Parameters.AddWithValue("@EndDate", SqlDbType.NVarChar).Value = newStDate.ToString("dd/MMM/yyyy");
            cmd.Parameters.AddWithValue("@SellerGuid", SqlDbType.NVarChar).Value = seller;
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