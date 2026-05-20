using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for Orders
/// </summary>
public class Orders
{
    public Orders()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public int Id { get; set; }
    public string OrderId { get; set; }
    public string UserGuid { get; set; }
    public string BookingNo { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string Contact { get; set; }
    public string Pax { get; set; }
    public string PaymentStatus { get; set; }
    public string BookingStatus { get; set; }
    public string SubTotal { get; set; }
    public string TotalPrice { get; set; }
    public string Discount { get; set; }
    public string PaymentMode { get; set; }
    public string ShipAmt { get; set; }
    public string PaymentId { get; set; }
    public string Coupon { get; set; }
    public string Tax { get; set; }
    public string TaxPer { get; set; }
    public string CourierName { get; set; }
    public string TrackNo { get; set; }
    public string WebSite { get; set; }
    public string MaxId { get; set; }
    public string Status { get; set; }
    public DateTime AddedOn { get; set; }
    public string AddedIp { get; set; }
    public string LastUpdatedOn { get; set; }
    public string AdvanceAmount { get; set; }
    public string BalanceAmount { get; set; }
    public string Active { get; set; }



    public static List<Orders> GetAllOrders(SqlConnection conGV)
    {
        List<Orders> categories = new List<Orders>();
        try
        {
            string query = "Select * from Orders where Status !='Deleted'";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                categories = (from DataRow dr in dt.Rows
                              select new Orders()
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
                                  LastUpdatedOn = Convert.ToString(dr["RMax"]),
                                  AdvanceAmount = Convert.ToString(dr["PayType"]),
                                  BalanceAmount = Convert.ToString(dr["SubId"]),
                                  Active = Convert.ToString(dr["Active"])
                              }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllPageGroup", ex.Message);
        }
        return categories;
    }
    public static List<Orders> GetAllOrdersBasedOnGuid(SqlConnection conGV, string Oguid)
    {
        List<Orders> categories = new List<Orders>();
        try
        {
            string query = "Select * from Orders where OrderId =@OrderId";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@OrderGuid", SqlDbType.NVarChar).Value = Oguid;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                categories = (from DataRow dr in dt.Rows
                              select new Orders()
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
                                  LastUpdatedOn = Convert.ToString(dr["RMax"]),
                                  AdvanceAmount = Convert.ToString(dr["PayType"]),
                                  BalanceAmount = Convert.ToString(dr["SubId"]),
                                  Active = Convert.ToString(dr["Active"])
                              }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllPageGroup", ex.Message);
        }
        return categories;
    }
    public static int CreateOrderDetails(SqlConnection conGV, Orders ord)
    {
        int result = 0;
        try
        {
            string query = "Insert Into Orders (OrderId,BookingNo,UserGuid,Name,Email,Contact,Pax,PaymentStatus,BookingStatus,SubTotal,TotalPrice,Discount,PaymentMode,ShipAmt,PaymentId,Coupon,Tax,TaxPer,CourierName,TrackNo,WebSite,MaxId,Status,AddedOn,AddedIp,LastUpdatedOn,AdvanceAmount,BalanceAmount) values(@OrderId,@BookingNo,@UserGuid,@Name,@Email,@Contact,@Pax,@PaymentStatus,@BookingStatus,@SubTotal,@TotalPrice,@Discount,@PaymentMode,@ShipAmt,@PaymentId,@Coupon,@Tax,@TaxPer,@CourierName,@TrackNo,@WebSite,@MaxId,@Status,@AddedOn,@AddedIp,@LastUpdatedOn,@AdvanceAmount,@BalanceAmount)";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@OrderId", SqlDbType.NVarChar).Value = ord.OrderId;
                cmd.Parameters.AddWithValue("@BookingNo", SqlDbType.NVarChar).Value = ord.BookingNo;
                cmd.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = ord.UserGuid;
                cmd.Parameters.AddWithValue("@Name", SqlDbType.NVarChar).Value = ord.Name;
                cmd.Parameters.AddWithValue("@Email", SqlDbType.NVarChar).Value = ord.Email;
                cmd.Parameters.AddWithValue("@Contact", SqlDbType.NVarChar).Value = ord.Contact;
                cmd.Parameters.AddWithValue("@Pax", SqlDbType.NVarChar).Value = ord.Pax;
                cmd.Parameters.AddWithValue("@PaymentStatus", SqlDbType.NVarChar).Value = ord.PaymentStatus;
                cmd.Parameters.AddWithValue("@BookingStatus", SqlDbType.NVarChar).Value = ord.BookingStatus;
                cmd.Parameters.AddWithValue("@SubTotal", SqlDbType.NVarChar).Value = ord.SubTotal;
                cmd.Parameters.AddWithValue("@TotalPrice", SqlDbType.NVarChar).Value = ord.TotalPrice;
                cmd.Parameters.AddWithValue("@Tax", SqlDbType.NVarChar).Value = ord.Tax;
                cmd.Parameters.AddWithValue("@Discount", SqlDbType.NVarChar).Value = ord.Discount;
                cmd.Parameters.AddWithValue("@PaymentMode", SqlDbType.NVarChar).Value = ord.PaymentMode;
                cmd.Parameters.AddWithValue("@ShipAmt", SqlDbType.NVarChar).Value = ord.ShipAmt;
                cmd.Parameters.AddWithValue("@PaymentId", SqlDbType.NVarChar).Value = ord.PaymentId;
                cmd.Parameters.AddWithValue("@Coupon", SqlDbType.NVarChar).Value = ord.Coupon;
                cmd.Parameters.AddWithValue("@TaxPer", SqlDbType.NVarChar).Value = ord.TaxPer;
                cmd.Parameters.AddWithValue("@CourierName", SqlDbType.NVarChar).Value = ord.CourierName;
                cmd.Parameters.AddWithValue("@TrackNo", SqlDbType.NVarChar).Value = ord.TrackNo;
                cmd.Parameters.AddWithValue("@WebSite", SqlDbType.NVarChar).Value = ord.WebSite;
                cmd.Parameters.AddWithValue("@MaxId", SqlDbType.NVarChar).Value = ord.MaxId;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = ord.Status;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = ord.AddedOn;
                cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.NVarChar).Value = ord.AddedIp;
                cmd.Parameters.AddWithValue("@LastUpdatedOn", SqlDbType.NVarChar).Value = ord.LastUpdatedOn;
                cmd.Parameters.AddWithValue("@AdvanceAmount", SqlDbType.NVarChar).Value = ord.AdvanceAmount;
                cmd.Parameters.AddWithValue("@BalanceAmount", SqlDbType.NVarChar).Value = ord.BalanceAmount;
                cmd.Parameters.AddWithValue("@Active", SqlDbType.NVarChar).Value = ord.Active;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "CreateOrderDetails", ex.Message);
        }
        finally
        {
            conGV.Close();
        }
        return result;
    }
    public static int UpdatePaymentStatus(SqlConnection conGV, Orders ord)
    {
        int result = 0;

        try
        {
            string query = "Update Orders Set PaymentStatus=@PaymentStatus,BookingStatus=@BookingStatus,Status=@Status Where OrderId=@OrderId ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@OrderId", SqlDbType.NVarChar).Value = ord.OrderId;
                cmd.Parameters.AddWithValue("@PaymentStatus", SqlDbType.NVarChar).Value = ord.PaymentStatus;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = ord.Status;
                cmd.Parameters.AddWithValue("@BookingStatus", SqlDbType.NVarChar).Value = ord.BookingStatus ?? "";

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
    public static int DeleteOrderDetails(SqlConnection conGV, Orders ord)
    {
        int result = 0;
        try
        {
            string query = "Update Orders Set Active=@Active,AddedIp=@AddedIp,AddedOn=@AddedOn  Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = ord.Id;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = ord.AddedOn;
                cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.NVarChar).Value = ord.AddedIp;
                cmd.Parameters.AddWithValue("@Active", SqlDbType.NVarChar).Value = "No";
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
    public static string GetOrderId(SqlConnection conGV, string id)
    {
        string x = "";
        try
        {

            string query = "Select BookingNo from Orders where OrderId=@id";
            SqlCommand cmd = new SqlCommand(query, conGV);
            cmd.Parameters.AddWithValue("@id", SqlDbType.NVarChar).Value = id;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                x = dt.Rows[0]["BookingNo"].ToString();
            }

        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetOrderId", ex.Message);
        }
        return x;
    }

    public static string GetOMax(SqlConnection conGV)
    {
        string x = "";
        try
        {

            SqlCommand cmd3 = new SqlCommand("Select Max(try_convert(decimal, OMax)) as mid from Orders", conGV);
            SqlDataAdapter sda3 = new SqlDataAdapter(cmd3);
            DataTable dt3 = new DataTable();
            sda3.Fill(dt3);
            if (dt3.Rows.Count > 0)
            {
                string cc = Convert.ToString(dt3.Rows[0]["mid"]);
                if (cc == "")
                {
                    cc = "0000";
                }
                x = (Convert.ToInt32(cc) + 1).ToString();
                if (x.Length <= 4)
                {
                    x = Convert.ToInt32(x).ToString("0000");
                }
            }

        }
        catch (Exception ex)
        {
            x = "0001";
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetOMax", ex.Message);
        }
        return x;
    }





    //   public static string GetRMax(SqlConnection conGV)
    //   {
    //       string x = "";
    //       try
    //       {

    //           SqlCommand cmd3 = new SqlCommand("Select Max(try_convert(decimal, RMax)) as mid from Orders", conGV);
    //           SqlDataAdapter sda3 = new SqlDataAdapter(cmd3);
    //           DataTable dt3 = new DataTable();
    //           sda3.Fill(dt3);
    //           if (dt3.Rows.Count > 0)
    //           {
    //               string cc = Convert.ToString(dt3.Rows[0]["mid"]);
    //               if (cc == "")
    //               {
    //                   cc = "0000";
    //               }
    //               x = (Convert.ToInt32(cc) + 1).ToString();
    //               if (x.Length <= 4)
    //               {
    //                   x = Convert.ToInt32(x).ToString("0000");
    //               }
    //           }

    //       }
    //       catch (Exception ex)
    //       {
    //           x = "0001";
    //           ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetRMax", ex.Message);
    //       }
    //       return x;
    //   }

    //   public static string GetOrderSubid(SqlConnection conGV, string OGuid)
    //   {
    //       string x = "";
    //       try
    //       {

    //           SqlCommand cmd3 = new SqlCommand("Select Top 1 SubId  from Orders Where OrderGuid=@OrderGuid", conGV);
    //           cmd3.Parameters.AddWithValue("@OrderGuid", SqlDbType.NVarChar).Value = OGuid;
    //           SqlDataAdapter sda3 = new SqlDataAdapter(cmd3);
    //           DataTable dt3 = new DataTable();
    //           sda3.Fill(dt3);
    //           if (dt3.Rows.Count > 0)
    //           {
    //               x = Convert.ToString(dt3.Rows[0]["SubId"]);
    //           }
    //       }
    //       catch (Exception ex)
    //       {

    //           ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetOrderSubid", ex.Message);
    //       }
    //       return x;
    //   }

    //   public static string OrderDetails(SqlConnection conGV, string oGuid)
    //   {
    //       string pTable = "";
    //       try
    //       {
    //           string query = "Select * from Orders where OrderGuid= @OrderGuid";
    //           SqlCommand cmd = new SqlCommand(query, conGV);
    //           cmd.Parameters.AddWithValue("@OrderGuid", SqlDbType.NVarChar).Value = oGuid;
    //           SqlDataAdapter sda = new SqlDataAdapter(cmd);
    //           DataTable dt = new DataTable();
    //           sda.Fill(dt);
    //           if (dt.Rows.Count > 0)
    //           {
    //               foreach (DataRow dr in dt.Rows)
    //               {

    //                   decimal p1 = Convert.ToDecimal(Convert.ToString(dr["FinalPrice"]) == "" ? "0" : Convert.ToString(dr["FinalPrice"]));

    //                   decimal qty = Convert.ToDecimal(1);
    //                   decimal price = ((p1) * qty);
    //                   pTable += @"<tr valign='middle'><td align='left' valign='middle' style='float:left;width:60%;margin-bottom:10px;margin-top:20px;margin-bottom:25px;line-height:25px;' class='flexibleContainerCell'>
    //                                                                   <span style='font-size:16px;'><b>" + dr["CourseName"] + @"</b></span><br />

    //                                                               </td>
    //                                                               <td align='left' valign='middle' style='float:left;width:20%;margin-bottom:10px;margin-top:20px;text-align:center' class='flexibleContainerCell'>1</td>
    //                                                               <td align='left' valign='middle' style='float:left;width:20%;margin-bottom:10px;margin-top:20px;text-align:center' class='flexibleContainerCell'>₹" + price + @" </td>
    //</tr>";

    //               }

    //               pTable = @"<tr style='border-bottom:1px solid #573e40!important;margin-bottom:10px'>
    //                                                               <th align='left' valign='top' style='border-bottom:1px solid #573e40!important;float:left;width:60%;color:#573e40;margin-bottom:10px;font-size:18px;font-weight:500' class='flexibleContainerCell'>ITEM NAME </th>
    //                                                               <th align='left' valign='top' style='border-bottom:1px solid #573e40!important;float:left;width:20%;color:#573e40;margin-bottom:10px;font-size:18px;font-weight:500;text-align:center' class='flexibleContainerCell'> QUANTITY </th>
    //                                                               <th align='left' valign='top' style='border-bottom:1px solid #573e40!important;float:left;width:20%;color:#573e40;margin-bottom:10px;font-size:18px;font-weight:500;text-align:center' class='flexibleContainerCell'> SUB TOTAL </th>

    //                                                           </tr>" + pTable + "";
    //           }
    //       }
    //       catch (Exception ex)
    //       {

    //       }
    //       return pTable;
    //   }

    //   public static void SendToUser(SqlConnection conGV, string oGuid)
    //   {
    //       try
    //       {
    //           string query = "Select * from Orders Where OrderGuid=@OrderGuid";
    //           SqlCommand cmd = new SqlCommand(query, conGV);
    //           cmd.Parameters.AddWithValue("@OrderGuid", SqlDbType.NVarChar).Value = oGuid;
    //           SqlDataAdapter sda = new SqlDataAdapter(cmd);
    //           DataTable dt = new DataTable();
    //           sda.Fill(dt);
    //           if (dt.Rows.Count > 0)
    //           {
    //               string pType = "Payment Gateway";
    //               string pTable = OrderDetails(conGV, oGuid);
    //               decimal discount = 0;
    //               string discountD = "";
    //               decimal.TryParse(Convert.ToString(dt.Rows[0]["Discount"]), out discount);

    //               if (discount > 0)
    //               {
    //                   discountD = "<tr style='padding-bottom:5px;border-top:1px solid #856869'><th align='left' valign='top' style='float:left;width:46%;color:#856869;font-size:15px;padding:1%;' class='flexibleContainerCell'> Discount ('" + Convert.ToString(dt.Rows[0]["DiscountCode"]) + "') </th><th align='left' valign='top' style='float:left;width:46%;color:#856869;font-size:15px;text-align:right;padding:1%;' class='flexibleContainerCell'>₹" + Convert.ToString(dt.Rows[0]["Discount"]) + "</th></tr>";
    //               }

    //               string table = pTable + "<tr style='padding-bottom:5px;border-top:1px solid #856869'><th align='left' valign='top' style='border-top: 1px solid #573e40!important;float:left;width:46%;color:#856869;font-size:15px;padding:1%;' class='flexibleContainerCell'> Sub Total </th><th align='left' valign='top' style='border-top: 1px solid #573e40!important;float:left;width:46%;color:#856869;font-size:15px;text-align:right;padding:1%;' class='flexibleContainerCell'>₹" + Convert.ToString(dt.Rows[0]["SubTotal"]) + "</th></tr>" +
    //                   discountD +
    //                   "<tr style='padding-bottom:15px;'><td style='border-bottom: 1px solid #573e40!important;'><br /></td></tr>" +
    //                   "<tr style='padding-bottom:5px;border-top:1px solid #856869'><th align='left' valign='top' style='float:left;width:46%;color:#856869;font-size:15px;padding:1%;' class='flexibleContainerCell'>  Grand Total </th><th align='left' valign='top' style='float:left;width:46%;color:#856869;font-size:15px;text-align:right;padding:1%;' class='flexibleContainerCell'>₹" + Convert.ToString(dt.Rows[0]["FinalPrice"]) + "</th></tr>";

    //               Emails.BookingConfirmed(Convert.ToString(dt.Rows[0]["OrderId"]), table + "", Convert.ToString(dt.Rows[0]["BuyerName"]), Convert.ToString(dt.Rows[0]["BuyerEmail"]), Convert.ToString(dt.Rows[0]["FinalPrice"]), pType);
    //               Emails.BookingConfirmedAdmin(Convert.ToString(dt.Rows[0]["OrderId"]), table + "", Convert.ToString(dt.Rows[0]["BuyerName"]), Convert.ToString(dt.Rows[0]["BuyerEmail"]), Convert.ToString(dt.Rows[0]["FinalPrice"]), pType);
    //           }

    //       }
    //       catch (Exception ex)
    //       {
    //           ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "SendToUser", ex.Message);
    //       }
    //   }
}


public class OrderDetails
{
    public int Id { get; set; }
    public string OrderId { get; set; }
    public string ProductId { get; set; }
    public string PriceId { get; set; }
    public string Price { get; set; }
    public string ProductName { get; set; }
    public string Quantity { get; set; }

    public static List<OrderDetails> GetAllOrdersDetailsByOrderId(SqlConnection conGV, string OrderId)
    {
        List<OrderDetails> categories = new List<OrderDetails>();
        try
        {
            string query = "Select * from OrderDetails where OrderId=@OrderId";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                cmd.Parameters.AddWithValue("@OrderId", SqlDbType.NVarChar).Value = OrderId;
                DataTable dt = new DataTable();
                sda.Fill(dt);
                categories = (from DataRow dr in dt.Rows
                              select new OrderDetails()
                              {
                                  Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                  OrderId = Convert.ToString(dr["OrderId"]),
                                  ProductId = Convert.ToString(dr["ProductId"]),
                                  Price = Convert.ToString(dr["Price"]),
                                  PriceId = Convert.ToString(dr["PriceId"]),
                                  ProductName = Convert.ToString(dr["ProductName"]),
                                  Quantity = Convert.ToString(dr["Quantity"])
                              }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllPageGroup", ex.Message);
        }
        return categories;
    }

    public static List<OrderDetails> GetAllOrdersDetails(SqlConnection conGV)
    {
        List<OrderDetails> categories = new List<OrderDetails>();
        try
        {
            string query = "Select * from OrderDetails";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                categories = (from DataRow dr in dt.Rows
                              select new OrderDetails()
                              {
                                  Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                  OrderId = Convert.ToString(dr["OrderId"]),
                                  ProductId = Convert.ToString(dr["ProductId"]),
                                  Price = Convert.ToString(dr["Price"]),
                                  PriceId = Convert.ToString(dr["PriceId"]),
                                  ProductName = Convert.ToString(dr["ProductName"]),
                                  Quantity = Convert.ToString(dr["Quantity"])
                              }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllPageGroup", ex.Message);
        }
        return categories;
    }
    public static int CreateOrderDetails(SqlConnection conGV, OrderDetails ord)
    {
        int result = 0;
        try
        {
            string query = "Insert Into OrderDetails (OrderId,ProductId,Price,ProductName,Quantity,PriceId) values(@OrderId,@ProductId,@Price,@ProductName,@Quantity,@PriceId)";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@OrderId", SqlDbType.NVarChar).Value = ord.OrderId;
                cmd.Parameters.AddWithValue("@PriceId", SqlDbType.NVarChar).Value = ord.PriceId;
                cmd.Parameters.AddWithValue("@ProductId", SqlDbType.NVarChar).Value = ord.ProductId;
                cmd.Parameters.AddWithValue("@Price", SqlDbType.NVarChar).Value = ord.Price;
                cmd.Parameters.AddWithValue("@ProductName", SqlDbType.NVarChar).Value = ord.ProductName;
                cmd.Parameters.AddWithValue("@Quantity", SqlDbType.NVarChar).Value = ord.Quantity;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "CreateOrderDetails", ex.Message);
        }
        finally
        {
            conGV.Close();
        }
        return result;
    }
}

public class CustomerOrder
{

    public int Id { get; set; }
    public string OrderId { get; set; }
    public string UserGuid { get; set; }
    public string BookingNo { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string Contact { get; set; }
    public string Pax { get; set; }
    public string PaymentStatus { get; set; }
    public string BookingStatus { get; set; }
    public string SubTotal { get; set; }
    public string TotalPrice { get; set; }
    public string Discount { get; set; }
    public string PaymentMode { get; set; }
    public string ShipAmt { get; set; }
    public string PaymentId { get; set; }
    public string Coupon { get; set; }
    public string Tax { get; set; }
    public string TaxPer { get; set; }
    public string CourierName { get; set; }
    public string TrackNo { get; set; }
    public string WebSite { get; set; }
    public string MaxId { get; set; }
    public string Status { get; set; }
    public DateTime AddedOn { get; set; }
    public string AddedIp { get; set; }
    public string LastUpdatedOn { get; set; }
    public string AdvanceAmount { get; set; }
    public string BalanceAmount { get; set; }
    public string Active { get; set; }
    public string HouseNo { get; set; }
    public string Locality { get; set; }
    public string State { get; set; }
    public string City { get; set; }
    public string PinCode { get; set; }
    public string Name1 { get; set; }
    public string Email1 { get; set; }
    public string Contact1 { get; set; }

    public static List<CustomerOrder> GetAllOrdersWithCustDetails(SqlConnection conGV, string oId)
    {
        List<CustomerOrder> categories = new List<CustomerOrder>();
        try
        {
            string query = "Select o.*,b.HouseNo,b.Locality,b.City,b.State,b.PinCode, b.Name as Name1, b.Email as Email1, b.Contact as Contact1 from Orders o inner join Buyers b on b.OrderId=o.OrderId where o.OrderId=@OrderId";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@OrderId", SqlDbType.NVarChar).Value = oId;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                categories = (from DataRow dr in dt.Rows
                              select new CustomerOrder()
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
                                  HouseNo = Convert.ToString(dr["HouseNo"]),
                                  Active = Convert.ToString(dr["Active"]),
                                  Locality = Convert.ToString(dr["Locality"]),
                                  City = Convert.ToString(dr["City"]),
                                  State = Convert.ToString(dr["State"]),
                                  PinCode = Convert.ToString(dr["PinCode"]),
                                  Name1 = Convert.ToString(dr["Name1"]),
                                  Contact1 = Convert.ToString(dr["Contact1"]),
                                  Email1 = Convert.ToString(dr["Email1"])
                              }).ToList();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllOrdersWithCustDetails", ex.Message);
        }
        return categories;
    }
}