using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for Reports
/// </summary>
public class Reports : Orders
{
    public Reports()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public string UserName { get; set; }
    public string EmailId { get; set; }
    public string ContactNo { get; set; }
    public string AltContact { get; set; }
    public string City { get; set; }
    public string States { get; set; }


    public static List<Reports> GetAllOrdersReport(SqlConnection conGV)
    {
        List<Reports> categories = new List<Reports>();
        try
        {
            string query = " Select o.*, b.Name as UserName, b.Email as EmailId, b.Contact as ContactNo, b.AltContact, b.City, b.State  from Orders as o inner join Buyers as b on o.OrderId = b.OrderId where o.Status !='Deleted'";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                categories = (from DataRow dr in dt.Rows
                              select new Reports()
                              {
                                  Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                  UserGuid = Convert.ToString(dr["UserGuid"]),
                                  BookingNo = Convert.ToString(dr["BookingNo"]),
                                  OrderId = Convert.ToString(dr["OrderId"]),
                                  Name = Convert.ToString(dr["Name"]),
                                  Email = Convert.ToString(dr["Email"]),
                                  Contact = Convert.ToString(dr["Contact"]),
                                  Pax = Convert.ToString(dr["Pax"]),
                                  PaymentStatus = Convert.ToString(dr["PaymentStatus"]),
                                  BookingStatus = Convert.ToString(dr["BookingStatus"]),
                                  SubTotal = Convert.ToString(dr["SubTotal"]),
                                  TotalPrice = Convert.ToString(dr["TotalPrice"]),
                                  Discount = Convert.ToString(dr["Discount"]),
                                  PaymentMode = Convert.ToString(dr["PaymentMode"]),
                                  ShipAmt = Convert.ToString(dr["ShipAmt"]),
                                  PaymentId = Convert.ToString(dr["PaymentId"]),
                                  Coupon = Convert.ToString(dr["Coupon"]),
                                  Tax = Convert.ToString(dr["Tax"]),
                                  TaxPer = Convert.ToString(dr["TaxPer"]),
                                  CourierName = Convert.ToString(dr["CourierName"]),
                                  TrackNo = Convert.ToString(dr["TrackNo"]),
                                  WebSite = Convert.ToString(dr["WebSite"]),
                                  MaxId = Convert.ToString(dr["MaxId"]),
                                  Status = Convert.ToString(dr["Status"]),
                                  AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                  AddedIp = Convert.ToString(dr["AddedIp"]),
                                  LastUpdatedOn = Convert.ToString(dr["LastUpdatedOn"]),
                                  AdvanceAmount = Convert.ToString(dr["AdvanceAmount"]),
                                  BalanceAmount = Convert.ToString(dr["BalanceAmount"]),
                                  AltContact = Convert.ToString(dr["AltContact"]),
                                  City = Convert.ToString(dr["City"]),
                                  ContactNo = Convert.ToString(dr["ContactNo"]),
                                  EmailId = Convert.ToString(dr["EmailId"]),
                                  States = Convert.ToString(dr["State"]),
                                  UserName = Convert.ToString(dr["UserName"]),
                                  Active = Convert.ToString(dr["Active"])
                              }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllOrdersReport", ex.Message);
        }
        return categories;
    }
    public static List<SellerOrder> GetAllSellerOrdersReport(SqlConnection conGV, string seller)
    {

        List<SellerOrder> categories = new List<SellerOrder>();
        try
        {
            string query = "Select o.Id,o.OrderId, o.BookingNo, o.BookingStatus, o.AdvanceAmount, o.BalanceAmount, o.TotalPrice, o.PaymentStatus,o.UserGuid, o.PaymentMode,o.AddedOn,o.LastUpdatedOn, od.Price, od.PriceId, od.ProductName, od.Quantity, b.Name as UserName, b.Email as EmailId, b.Contact as ContactNo, b.AltContact, b.City, b.State  from Orders as o inner join Buyers as b on o.OrderId = b.OrderId inner join OrderDetails as od on od.OrderId = o.OrderId where o.Status !='Deleted' and o.Status !='Initiated' and od.ProductId in (Select Id from ProductDetails Where SellerGuid=@SellerGuid and Id=od.ProductId) order by o.Id desc";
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
                                  AdvanceAmount = Convert.ToString(dr["AdvanceAmount"]),
                                  BalanceAmount = Convert.ToString(dr["BalanceAmount"]),
                                  TotalPrice = Convert.ToString(dr["TotalPrice"]),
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

    public static int DispatchOrder(SqlConnection conGV, string oid, string trck, string cname, string lnk)
    {
        int result = 0;

        try
        {
            string query = "Update Orders Set CourierName=@CourierName,TrackNo=@TrackNo,WebSite=@WebSite, BookingStatus=@BookingStatus,LastUpdatedOn=@LastUpdatedOn Where OrderId=@OrderId ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@OrderId", SqlDbType.NVarChar).Value = oid;
                cmd.Parameters.AddWithValue("@BookingStatus", SqlDbType.NVarChar).Value = "Dispatched";
                cmd.Parameters.AddWithValue("@CourierName", SqlDbType.NVarChar).Value = cname;
                cmd.Parameters.AddWithValue("@TrackNo", SqlDbType.NVarChar).Value = trck;
                cmd.Parameters.AddWithValue("@WebSite", SqlDbType.NVarChar).Value = lnk;
                cmd.Parameters.AddWithValue("@LastUpdatedOn", SqlDbType.NVarChar).Value = TimeStamps.UTCTime();
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdatePaymentStatus", ex.Message);
        }
        return result;
    }

    public static int DeliveredOrder(SqlConnection conGV, string oid)
    {
        int result = 0;

        try
        {
            string query = "Update Orders Set   BookingStatus=@BookingStatus,LastUpdatedOn=@LastUpdatedOn Where OrderId=@OrderId ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@OrderId", SqlDbType.NVarChar).Value = oid;
                cmd.Parameters.AddWithValue("@BookingStatus", SqlDbType.NVarChar).Value = "Delivered";
                cmd.Parameters.AddWithValue("@LastUpdatedOn", SqlDbType.NVarChar).Value = TimeStamps.UTCTime();
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdatePaymentStatus", ex.Message);
        }
        return result;
    }

    public static int CancelOrder(SqlConnection conGV, string oid)
    {
        int result = 0;

        try
        {
            string query = "Update Orders Set  BookingStatus=@BookingStatus,LastUpdatedOn=@LastUpdatedOn Where OrderId=@OrderId ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@OrderId", SqlDbType.NVarChar).Value = oid;
                cmd.Parameters.AddWithValue("@BookingStatus", SqlDbType.NVarChar).Value = "Cencelled";
                cmd.Parameters.AddWithValue("@LastUpdatedOn", SqlDbType.NVarChar).Value = TimeStamps.UTCTime();
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdatePaymentStatus", ex.Message);
        }
        return result;
    }
    public static int DeleteOrder(SqlConnection conGV, string oid)
    {
        int result = 0;

        try
        {
            string query = "Update Orders Set   BookingStatus=@BookingStatus,LastUpdatedOn=@LastUpdatedOn Where OrderId=@OrderId ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@OrderId", SqlDbType.NVarChar).Value = oid;
                cmd.Parameters.AddWithValue("@BookingStatus", SqlDbType.NVarChar).Value = "Deleted";
                cmd.Parameters.AddWithValue("@LastUpdatedOn", SqlDbType.NVarChar).Value = TimeStamps.UTCTime();
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdatePaymentStatus", ex.Message);
        }
        return result;
    }

    public static string PackageDetails(SqlConnection conGV, string bid)
    {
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

    public static void SendEmailOut(SqlConnection conGV, string orderid)
    {
        try
        {
            string dis = "";
            string query = "Select o.*,b.HouseNo,b.Locality,b.City,b.PinCode, b.Name as Name1, b.Email as Email1, b.Contact as Contact1 from Orders o inner join Buyers b on b.OrderId=o.OrderId where o.OrderId=@OrderId ";
            SqlCommand cmd = new SqlCommand(query, conGV);
            cmd.Parameters.AddWithValue("@OrderId", SqlDbType.NVarChar).Value = orderid;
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

                string package = PackageDetails(conGV, Convert.ToString(dt.Rows[0]["OrderId"]));
                string table = "<table width='100%' border='1'><tr style='background: #c07003;color: #fff;text-align:center'><th>Item</th><th>Quantity</th><th>Price</th><th>Total</th></tr>" + package + "<tr><td colspan='3' align='right'>Sub Total</td><td align='center'>₹" + dt.Rows[0]["SubTotal"] + @"</td></tr><tr><td colspan='3' align='right'>Shipping Charge</td><td align='center'>₹" + dt.Rows[0]["ShipAmt"] + @"</td></tr>" + dis + @"<tr><td colspan='3' align='right'>Order Total</td><td align='center'>₹" + dt.Rows[0]["TotalPrice"] + @"</td></tr></table>";


                ///Email
                CommonClass.SendMailOutForDelivery(Convert.ToString(dt.Rows[0]["BookingNo"]), table + "<br />", Convert.ToString(dt.Rows[0]["Name1"]), Convert.ToString(dt.Rows[0]["Email1"]), Convert.ToString(dt.Rows[0]["Contact1"]), Convert.ToString(dt.Rows[0]["TotalPrice"]), Convert.ToString(dt.Rows[0]["HouseNo"]), Convert.ToString(dt.Rows[0]["Locality"]), Convert.ToString(dt.Rows[0]["City"]), Convert.ToString(dt.Rows[0]["PinCode"]), Convert.ToString(dt.Rows[0]["AddedOn"]));


            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdatePaymentStatus", ex.Message);
        }

    }

}

public class SellerOrder
{
    public int Id { get; set; }
    public string OrderId { get; set; }
    public string BookingNo { get; set; }
    public string BookingStatus { get; set; }
    public string PaymentStatus { get; set; }
    public string UserGuid { get; set; }
    public string PaymentMode { get; set; }
    public string Price { get; set; }
    public string PriceId { get; set; }
    public string ProductName { get; set; }
    public string Quantity { get; set; }
    public string UserName { get; set; }
    public string TotalPrice { get; set; }
    public string BalanceAmount { get; set; }
    public string AdvanceAmount { get; set; }
    public string EmailId { get; set; }
    public string ContactNo { get; set; }
    public string AltContact { get; set; }
    public string City { get; set; }
    public string States { get; set; }
    public DateTime AddedOn { get; set; }
    public DateTime LastUpdatedOn { get; set; }
}