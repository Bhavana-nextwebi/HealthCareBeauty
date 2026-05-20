using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for CouponCode
/// </summary>
public class ShipingCharges
{
    public ShipingCharges()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    public int Id { get; set; }
    public string OrderAmount { get; set; }
    public string ShippingAmount { get; set; }
    public string AddedBy { get; set; }
    public DateTime AddedOn { get; set; }
    public string AddedIp { get; set; }
    public string Status { get; set; }
    public static List<ShipingCharges> GetAllShippingCodes(SqlConnection conGV)
    {
        List<ShipingCharges> couponCodes = new List<ShipingCharges>();
        try
        {
            string query = "Select *, (Select Top 1 UserName From CreateUser Where UserGuid=ShipingCharges.AddedBy) as AddedBy1 from ShipingCharges where Status='Active' Order by Id";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                couponCodes = (from DataRow dr in dt.Rows
                             select new ShipingCharges()
                             {
                                 Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                 OrderAmount = Convert.ToString(dr["OrderAmount"]),
                                 ShippingAmount = Convert.ToString(dr["ShippingAmount"]),
                                 AddedBy = Convert.ToString(dr["AddedBy"]),
                                 AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                 AddedIp = Convert.ToString(dr["AddedIp"]),
                                 Status = Convert.ToString(dr["Status"])
                             }).ToList();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllShippingCodes", ex.Message);
        }
        return couponCodes;
    }
    public static int InsertShippingCode(SqlConnection conGV, ShipingCharges comp)
    {
        int result = 0;

        try
        {
            string query = "Insert Into ShipingCharges (OrderAmount,ShippingAmount,AddedBy,AddedOn,AddedIp,Status) values(@OrderAmount,@ShippingAmount,@AddedBy,@AddedOn,@AddedIp,@Status)";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@OrderAmount", SqlDbType.NVarChar).Value = comp.OrderAmount;
                cmd.Parameters.AddWithValue("@ShippingAmount", SqlDbType.NVarChar).Value = comp.ShippingAmount;
                cmd.Parameters.AddWithValue("@AddedBy", SqlDbType.NVarChar).Value = comp.AddedBy;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = comp.AddedOn;
                cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.NVarChar).Value = comp.AddedIp;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = comp.Status;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "InsertShippingCode", ex.Message);
        }
        return result;
    }
    public static int UpdateShippingCode(SqlConnection conGV, ShipingCharges comp)
    {
        int result = 0;
        try
        {
            string query = "Update ShipingCharges set OrderAmount=@OrderAmount,ShippingAmount=@ShippingAmount,AddedBy=@AddedBy,AddedOn=@AddedOn,AddedIp=@AddedIp,Status=@Status where Id=@Id";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = comp.Id;
                cmd.Parameters.AddWithValue("@OrderAmount", SqlDbType.NVarChar).Value = comp.OrderAmount;
                cmd.Parameters.AddWithValue("@ShippingAmount", SqlDbType.NVarChar).Value = comp.ShippingAmount;
                cmd.Parameters.AddWithValue("@AddedBy", SqlDbType.NVarChar).Value = comp.AddedBy;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = comp.AddedOn;
                cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.NVarChar).Value = comp.AddedIp;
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
    public static int DeleteShippinCode(SqlConnection conGV, ShipingCharges comp)
    {
        int result = 0;
        try
        {
            string query = "Update ShipingCharges Set AddedBy=@AddedBy,Status=@Status, AddedOn=@AddedOn, AddedIp=@AddedIp Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = comp.Id;
                cmd.Parameters.AddWithValue("@AddedBy", SqlDbType.NVarChar).Value = comp.AddedBy;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = comp.Status;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = comp.AddedOn;
                cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.NVarChar).Value = comp.AddedIp;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteShippinCode", ex.Message);
        }
        return result;
    }
}