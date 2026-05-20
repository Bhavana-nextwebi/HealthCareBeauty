using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for ProCouponCode
/// </summary>
public class ProCouponCode
{
    public ProCouponCode()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    public int Id { get; set; }
    public string CouponType { get; set; }
    public string CouponValueType { get; set; }
    public string ProductName { get; set; }
    public string MinimumOrder { get; set; }
    public string MaximumOrder { get; set; }
    public string CouponCod { get; set; }
    public string CouponValue { get; set; }
    public string CouponTitle { get; set; }
    public string CouponPrice { get; set; }
    public DateTime ExpireyDate { get; set; }
    public string NoOfUsages { get; set; }
    public string Description { get; set; }
    public string AddedBy { get; set; }
    public DateTime AddedOn { get; set; }
    public string AddedIP { get; set; }
    public string Status { get; set; }
    public string UsedNo { get; set; }

    public static List<ProCouponCode> GetAllProCouponCode(SqlConnection conGV)
    {
        List<ProCouponCode> ProCouponCodes = new List<ProCouponCode>();
        try
        {
            string query = "Select *, (Select Top 1 UserName From CreateUser Where UserGuid=AddCouponCode.AddedBy) as AddedBy1 from AddCouponCode where Status='Active' Order by CouponCod";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                ProCouponCodes = (from DataRow dr in dt.Rows
                                  select new ProCouponCode()
                                  {
                                      Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                      CouponType = Convert.ToString(dr["CouponType"]),
                                      CouponTitle = Convert.ToString(dr["CouponTitle"]),
                                      CouponValueType = Convert.ToString(dr["CouponValueType"]),
                                      ProductName = Convert.ToString(dr["ProductName"]),
                                      MinimumOrder = Convert.ToString(dr["MinimumOrder"]),
                                      MaximumOrder = Convert.ToString(dr["MaximumOrder"]),
                                      CouponCod = Convert.ToString(dr["CouponCod"]),
                                      CouponValue = Convert.ToString(dr["CouponValue"]),
                                      CouponPrice = Convert.ToString(dr["CouponPrice"]),
                                      ExpireyDate = Convert.ToDateTime(Convert.ToString(dr["ExpireyDate"])),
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
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProCouponCodes", ex.Message);
        }
        return ProCouponCodes;
    }

    public static List<ProCouponCode> GetValidCoupon(SqlConnection conGV, string coupon)
    {
        List<ProCouponCode> ProCouponCodes = new List<ProCouponCode>();
        try
        {
            string query = "Select *, (Select Count(id) from Orders where Coupon=@CouponCode and PaymentStatus != 'Initiated') as UsedNo from AddCouponCode where CouponCod=@CouponCode and status='Active'";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@CouponCode", SqlDbType.NVarChar).Value = coupon;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                ProCouponCodes = (from DataRow dr in dt.Rows
                                  select new ProCouponCode()
                                  {
                                      Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                      CouponType = Convert.ToString(dr["CouponType"]),
                                      CouponTitle = Convert.ToString(dr["CouponTitle"]),
                                      ProductName = Convert.ToString(dr["ProductName"]),
                                      MinimumOrder = Convert.ToString(dr["MinimumOrder"]),
                                      MaximumOrder = Convert.ToString(dr["MaximumOrder"]),
                                      CouponCod = Convert.ToString(dr["CouponCod"]),
                                      CouponValueType = Convert.ToString(dr["CouponValueType"]),
                                      CouponValue = Convert.ToString(dr["CouponValue"]),
                                      CouponPrice = Convert.ToString(dr["CouponPrice"]),
                                      UsedNo = Convert.ToString(dr["UsedNo"]),
                                      ExpireyDate = Convert.ToDateTime(Convert.ToString(dr["ExpireyDate"])),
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
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProCouponCodes", ex.Message);
        }
        return ProCouponCodes;
    }
    public static int InsertProCouponCode(SqlConnection conGV, ProCouponCode comp)
    {
        int result = 0;
        try
        {
            string query = "Insert Into AddCouponCode (CouponTitle,CouponPrice,CouponValueType,CouponType,ProductName,MinimumOrder,MaximumOrder,CouponCod,CouponValue,ExpireyDate,NoOfUsages,Description,AddedBy,AddedOn,AddedIP,Status) values(@CouponTitle,@CouponPrice,@CouponValueType,@CouponType,@ProductName,@MinimumOrder,@MaximumOrder,@CouponCod,@CouponValue,@ExpireyDate,@NoOfUsages,@Description,@AddedBy,@AddedOn,@AddedIP,@Status)";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@CouponType", SqlDbType.NVarChar).Value = comp.CouponType;
                cmd.Parameters.AddWithValue("@CouponValueType", SqlDbType.NVarChar).Value = comp.CouponValueType;
                cmd.Parameters.AddWithValue("@ProductName", SqlDbType.NVarChar).Value = comp.ProductName;
                cmd.Parameters.AddWithValue("@CouponPrice", SqlDbType.NVarChar).Value = comp.CouponPrice;
                cmd.Parameters.AddWithValue("@CouponTitle", SqlDbType.NVarChar).Value = comp.CouponTitle;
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
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "InsertProCouponCode", ex.Message);
        }
        return result;
    }
    public static int UpdateProCouponCode(SqlConnection conGV, ProCouponCode comp)
    {
        int result = 0;
        try
        {
            string query = "Update AddCouponCode set CouponTitle=@CouponTitle,CouponPrice=@CouponPrice,CouponType=@CouponType,CouponValueType=@CouponValueType,ProductName=@ProductName,MinimumOrder=@MinimumOrder,MaximumOrder=@MaximumOrder,CouponCod=@CouponCod,CouponValue=@CouponValue,ExpireyDate=@ExpireyDate,NoOfUsages=@NoOfUsages,Description=@Description,AddedBy=@AddedBy,AddedOn=@AddedOn,AddedIP=@AddedIP,Status=@Status where Id=@Id";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = comp.Id;
                cmd.Parameters.AddWithValue("@CouponValueType", SqlDbType.NVarChar).Value = comp.CouponValueType;
                cmd.Parameters.AddWithValue("@CouponPrice", SqlDbType.NVarChar).Value = comp.CouponPrice;
                cmd.Parameters.AddWithValue("@CouponType", SqlDbType.NVarChar).Value = comp.CouponType;
                cmd.Parameters.AddWithValue("@ProductName", SqlDbType.NVarChar).Value = comp.ProductName;
                cmd.Parameters.AddWithValue("@MinimumOrder", SqlDbType.NVarChar).Value = comp.MinimumOrder;
                cmd.Parameters.AddWithValue("@MaximumOrder", SqlDbType.NVarChar).Value = comp.MaximumOrder;
                cmd.Parameters.AddWithValue("@CouponCod", SqlDbType.NVarChar).Value = comp.CouponCod;
                cmd.Parameters.AddWithValue("@CouponTitle", SqlDbType.NVarChar).Value = comp.CouponTitle;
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
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "InsertProCouponCode", ex.Message);
        }
        return result;
    }
    public static int DeleteProCouponCode(SqlConnection conGV, ProCouponCode comp)
    {
        int result = 0;
        try
        {
            string query = "Update AddCouponCode Set AddedBy=@AddedBy,Status=@Status, AddedOn=@AddedOn, AddedIP=@AddedIP Where Id=@Id ";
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
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteProCouponCode", ex.Message);
        }
        return result;
    }
}

public class AppliedCoupon
{
    public string ActSubTotal { get; set; }
    public string SubTotal { get; set; }
    public string TotalSavings { get; set; }
    public string Shipping { get; set; }
    public string Discount { get; set; }
    public string FinalAmount { get; set; }
    public string CouponStatus { get; set; }
}