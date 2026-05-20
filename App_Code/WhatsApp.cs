using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for CouponCode
/// </summary>
public class WhatsApp
{
    public WhatsApp()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    public int Id { get; set; }
    public string Mobile { get; set; }
    public DateTime AddedOn { get; set; }
    public string Status { get; set; }
    public static List<WhatsApp> GetAllWhatsAppNums(SqlConnection conGV)
    {
        List<WhatsApp> couponCodes = new List<WhatsApp>();
        try
        {
            string query = "Select * from WhatsApp where Status='Active' Order by Id";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                couponCodes = (from DataRow dr in dt.Rows
                             select new WhatsApp()
                             {
                                 Mobile = Convert.ToString(dr["Mobile"]),
                                 AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                 Status = Convert.ToString(dr["Status"])
                             }).ToList();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllWhatsAppNums", ex.Message);
        }
        return couponCodes;
    }
    public static int InsertWhatsApp(SqlConnection conGV, WhatsApp comp)
    {
        int result = 0;

        try
        {
            string query = "Insert Into WhatsApp (Mobile,AddedOn,Status) values(@Mobile,@AddedOn,@Status)";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Mobile", SqlDbType.NVarChar).Value = comp.Mobile;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = comp.AddedOn;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = comp.Status;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "InsertWhatsApp", ex.Message);
        }
        return result;
    }
    public static int DeleteWhatsApp(SqlConnection conGV, WhatsApp comp)
    {
        int result = 0;
        try
        {
            string query = "Update WhatsApp Set Status=@Status, AddedOn=@AddedOn Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = comp.Id;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = comp.Status;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = comp.AddedOn;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteWhatsApp", ex.Message);
        }
        return result;
    }
}