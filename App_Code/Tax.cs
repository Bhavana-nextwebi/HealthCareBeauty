using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for CouponCode
/// </summary>
public class Tax
{
    public Tax()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    public int Id { get; set; }
    public string CGST { get; set; }
    public string SGST { get; set; }
    public string IGST { get; set; }
    public string AddedBy { get; set; }
    public DateTime AddedOn { get; set; }
    public string AddedIp { get; set; }
    public string Status { get; set; }
    public static List<Tax> GetAllTaxes(SqlConnection conGV)
    {
        List<Tax> couponCodes = new List<Tax>();
        try
        {
            string query = "Select *, (Select Top 1 UserName From CreateUser Where UserGuid=Tax.AddedBy) as AddedBy1 from Tax where Status='Active' Order by Id";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                couponCodes = (from DataRow dr in dt.Rows
                             select new Tax()
                             {
                                 Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                 CGST = Convert.ToString(dr["CGST"]),
                                 SGST = Convert.ToString(dr["SGST"]),
                                 IGST = Convert.ToString(dr["IGST"]),
                                 AddedBy = Convert.ToString(dr["AddedBy"]),
                                 AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                 AddedIp = Convert.ToString(dr["AddedIp"]),
                                 Status = Convert.ToString(dr["Status"])
                             }).ToList();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllTaxs", ex.Message);
        }
        return couponCodes;
    }
    public static int InsertTax(SqlConnection conGV, Tax comp)
    {
        int result = 0;

        try
        {
            string query = "Insert Into Tax (CGST,SGST,IGST,AddedBy,AddedOn,AddedIp,Status) values(@CGST,@SGST,@IGST,@AddedBy,@AddedOn,@AddedIp,@Status)";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@CGST", SqlDbType.NVarChar).Value = comp.CGST;
                cmd.Parameters.AddWithValue("@SGST", SqlDbType.NVarChar).Value = comp.SGST;
                cmd.Parameters.AddWithValue("@IGST", SqlDbType.NVarChar).Value = comp.IGST;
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
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "InsertTax", ex.Message);
        }
        return result;
    }
    public static int UpdateTax(SqlConnection conGV, Tax comp)
    {
        int result = 0;
        try
        {
            string query = "Update Tax set CGST=@CGST,SGST=@SGST,IGST=@IGST,AddedBy=@AddedBy,AddedOn=@AddedOn,AddedIp=@AddedIp,Status=@Status where Id=@Id";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = comp.Id;
                cmd.Parameters.AddWithValue("@CGST", SqlDbType.NVarChar).Value = comp.CGST;
                cmd.Parameters.AddWithValue("@SGST", SqlDbType.NVarChar).Value = comp.SGST;
                cmd.Parameters.AddWithValue("@IGST", SqlDbType.NVarChar).Value = comp.IGST;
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
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateTax", ex.Message);
        }
        return result;
    }
    public static int DeleteTax(SqlConnection conGV, Tax comp)
    {
        int result = 0;
        try
        {
            string query = "Update Tax Set AddedBy=@AddedBy,Status=@Status, AddedOn=@AddedOn, AddedIp=@AddedIp Where Id=@Id ";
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
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteTax", ex.Message);
        }
        return result;
    }
}