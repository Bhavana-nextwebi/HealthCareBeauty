using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for CouponCode
/// </summary>
public class CouponCode
{
    public CouponCode()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    public int Id { get; set; }
    public string CouponType { get; set; }
    public string ProductName { get; set; }
    public string MinimumOrder { get; set; }
    public string MaximumOrder { get; set; }
    public string CouponCod { get; set; }
    public string CouponValue { get; set; }
    public string ExpireyDate { get; set; }
    public string NoOfUsages { get; set; }
    public string Description { get; set; }
    public string AddedBy { get; set; }
    public DateTime AddedOn { get; set; }
    public string AddedIP { get; set; }
    public string Status { get; set; }
    public string UsedNo { get; set; }

    public static List<CouponCode> GetAllCouponCode(SqlConnection conGV)
    {
        List<CouponCode> couponCodes = new List<CouponCode>();
        try
        {
            string query = "Select *, (Select Top 1 UserName From CreateUser Where UserGuid=CouponCode.AddedBy) as AddedBy1 from CouponCode where Status='Active' Order by CouponCod";

            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                couponCodes = (from DataRow dr in dt.Rows
                             select new CouponCode()
                             {
                                 Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                 CouponType = Convert.ToString(dr["CouponType"]),
                                 ProductName = Convert.ToString(dr["ProductName"]),
                                 MinimumOrder = Convert.ToString(dr["MinimumOrder"]),
                                 MaximumOrder = Convert.ToString(dr["MaximumOrder"]),
                                 CouponCod = Convert.ToString(dr["CouponCod"]),
                                 CouponValue = Convert.ToString(dr["CouponValue"]),
                                 ExpireyDate = Convert.ToString(dr["ExpireyDate"]),
                                 NoOfUsages = Convert.ToString(dr["NoOfUsages"]),
                                 Description = Convert.ToString(dr["Description"]),
                                 AddedBy = Convert.ToString(dr["AddedBy"]),
                                 AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                 AddedIP = Convert.ToString(dr["AddedIP"]),
                                 Status = Convert.ToString(dr["Status"])
                             }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllcouponCodes", ex.Message);
        }
        return couponCodes;
    }

    public static List<CouponCode> GetValidCoupon(SqlConnection conGV,string coupon,string expDate)
    {
        List<CouponCode> couponCodes = new List<CouponCode>();
        try
        {
            string query = "Select *, (Select Count(id) from Orders where Coupon=@CouponCode and BookingStatus != 'Initiated') as UsedNo from CouponCode where CouponCod=@CouponCode and status='Active' and try_convert(date, ExpireyDate) >= @ExpireyDate";

            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@CouponCode", SqlDbType.NVarChar).Value = coupon;
                cmd.Parameters.AddWithValue("@ExpireyDate", SqlDbType.NVarChar).Value = expDate;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                couponCodes = (from DataRow dr in dt.Rows
                               select new CouponCode()
                               {
                                   Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                   CouponType = Convert.ToString(dr["CouponType"]),
                                   ProductName = Convert.ToString(dr["ProductName"]),
                                   MinimumOrder = Convert.ToString(dr["MinimumOrder"]),
                                   MaximumOrder = Convert.ToString(dr["MaximumOrder"]),
                                   CouponCod = Convert.ToString(dr["CouponCod"]),
                                   CouponValue = Convert.ToString(dr["CouponValue"]),
                                   ExpireyDate = Convert.ToString(dr["ExpireyDate"]),
                                   NoOfUsages = Convert.ToString(dr["NoOfUsages"]),
                                   Description = Convert.ToString(dr["Description"]),
                                   AddedBy = Convert.ToString(dr["AddedBy"]),
                                   AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                   AddedIP = Convert.ToString(dr["AddedIP"]),
                                   UsedNo = Convert.ToString(dr["UsedNo"]),
                                   Status = Convert.ToString(dr["Status"])
                               }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllcouponCodes", ex.Message);
        }
        return couponCodes;
    }
    public static int InsertCouponCode(SqlConnection conGV, CouponCode comp)
    {
        int result = 0;
        try
        {
            string query = "Insert Into CouponCode (CouponType,ProductName,MinimumOrder,MaximumOrder,CouponCod,CouponValue,ExpireyDate,NoOfUsages,Description,AddedBy,AddedOn,AddedIP,Status) values(@CouponType,@ProductName,@MinimumOrder,@MaximumOrder,@CouponCod,@CouponValue,@ExpireyDate,@NoOfUsages,@Description,@AddedBy,@AddedOn,@AddedIP,@Status)";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@CouponType", SqlDbType.NVarChar).Value = comp.CouponType;
                cmd.Parameters.AddWithValue("@ProductName", SqlDbType.NVarChar).Value = comp.ProductName;
                cmd.Parameters.AddWithValue("@MinimumOrder", SqlDbType.NVarChar).Value = comp.MinimumOrder;
                cmd.Parameters.AddWithValue("@MaximumOrder", SqlDbType.NVarChar).Value = comp.MaximumOrder;
                cmd.Parameters.AddWithValue("@CouponCod", SqlDbType.NVarChar).Value = comp.CouponCod;
                cmd.Parameters.AddWithValue("@CouponValue", SqlDbType.NVarChar).Value = comp.CouponValue;
                cmd.Parameters.AddWithValue("@ExpireyDate", SqlDbType.NVarChar).Value = comp.ExpireyDate;
                cmd.Parameters.AddWithValue("@NoOfUsages", SqlDbType.NVarChar).Value = comp.NoOfUsages;
                cmd.Parameters.AddWithValue("@Description", SqlDbType.NVarChar).Value = comp.Description;
                cmd.Parameters.AddWithValue("@AddedBy", SqlDbType.NVarChar).Value = comp.AddedBy;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = comp.AddedOn;
                cmd.Parameters.AddWithValue("@AddedIP", SqlDbType.NVarChar).Value = comp.AddedIP;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = comp.Status;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "InsertCouponCode", ex.Message);
        }
        return result;
    }
    public static int UpdateCouponCode(SqlConnection conGV, CouponCode comp)
    {
        int result = 0;
        try
        {
            string query = "Update CouponCode set CouponType=@CouponType,ProductName=@ProductName,MinimumOrder=@MinimumOrder,MaximumOrder=@MaximumOrder,CouponCod=@CouponCod,CouponValue=@CouponValue,ExpireyDate=@ExpireyDate,NoOfUsages=@NoOfUsages,Description=@Description,AddedBy=@AddedBy,AddedOn=@AddedOn,AddedIP=@AddedIP,Status=@Status where Id=@Id";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = comp.Id;
                cmd.Parameters.AddWithValue("@CouponType", SqlDbType.NVarChar).Value = comp.CouponType;
                cmd.Parameters.AddWithValue("@ProductName", SqlDbType.NVarChar).Value = comp.ProductName;
                cmd.Parameters.AddWithValue("@MinimumOrder", SqlDbType.NVarChar).Value = comp.MinimumOrder;
                cmd.Parameters.AddWithValue("@MaximumOrder", SqlDbType.NVarChar).Value = comp.MaximumOrder;
                cmd.Parameters.AddWithValue("@CouponCod", SqlDbType.NVarChar).Value = comp.CouponCod;
                cmd.Parameters.AddWithValue("@CouponValue", SqlDbType.NVarChar).Value = comp.CouponValue;
                cmd.Parameters.AddWithValue("@ExpireyDate", SqlDbType.NVarChar).Value = comp.ExpireyDate;
                cmd.Parameters.AddWithValue("@NoOfUsages", SqlDbType.NVarChar).Value = comp.NoOfUsages;
                cmd.Parameters.AddWithValue("@Description", SqlDbType.NVarChar).Value = comp.Description;
                cmd.Parameters.AddWithValue("@AddedBy", SqlDbType.NVarChar).Value = comp.AddedBy;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = comp.AddedOn;
                cmd.Parameters.AddWithValue("@AddedIP", SqlDbType.NVarChar).Value = comp.AddedIP;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = comp.Status;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "InsertCouponCode", ex.Message);
        }
        return result;
    }
    public static int DeleteCouponCode(SqlConnection conGV, CouponCode comp)
    {
        int result = 0;
        try
        {
            string query = "Update CouponCode Set AddedBy=@AddedBy,Status=@Status, AddedOn=@AddedOn, AddedIP=@AddedIP Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = comp.Id;
                cmd.Parameters.AddWithValue("@AddedBy", SqlDbType.NVarChar).Value = comp.AddedBy;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = comp.Status;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = comp.AddedOn;
                cmd.Parameters.AddWithValue("@AddedIP", SqlDbType.NVarChar).Value = comp.AddedIP;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteCouponCode", ex.Message);
        }
        return result;
    }
}