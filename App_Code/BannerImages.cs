using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for BannerImages
/// </summary>
public class BannerImages
{
    public BannerImages()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    public int Id { get; set; }
    public string BannerImage { get; set; }
    public string AddedBy { get; set; }
    public DateTime AddedOn { get; set; }
    public string AddedIp { get; set; }
    public string Status { get; set; }

    /// <summary>
    /// Get Banner Images
    /// </summary>
    /// <param name="conGV">Connection String</param>
    /// <returns></returns>
    public static List<BannerImages> GetBannerImage(SqlConnection conGV)
    {
        List<BannerImages> products = new List<BannerImages>();
        try
        {
            string query = "Select * from BannerImages Order by Id desc";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                products = (from DataRow dr in dt.Rows
                            select new BannerImages()
                            {
                                Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                BannerImage = Convert.ToString(dr["BannerImage"]),
                                AddedBy = Convert.ToString(dr["AddedBy"]),
                                AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"]))
                            }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetBannerImage", ex.Message);
        }
        return products;
    }

    /// <summary>
    /// InsertBannerImage
    /// </summary>
    /// <param name="conGV">Connection</param>
    /// <param name="pro">Banner Properties</param>
    /// <returns>integer</returns>
    public static int InsertBannerImage(SqlConnection conGV, BannerImages pro)
    {
        int result = 0;

        try
        {
            string query = "Insert Into BannerImages (BannerImage,AddedBy,AddedOn,AddedIp,Status) values(@BannerImage,@AddedBy,@AddedOn,@AddedIp,@Status) ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@BannerImage", SqlDbType.NVarChar).Value = pro.BannerImage;
                cmd.Parameters.AddWithValue("@AddedBy", SqlDbType.NVarChar).Value = pro.AddedBy;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = pro.AddedOn;
                cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.NVarChar).Value = pro.AddedIp;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = pro.Status;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "InsertBannerImage", ex.Message);
        }
        return result;
    }

    /// <summary>
    /// DeleteBannerImage
    /// </summary>
    /// <param name="conGV">connection</param>
    /// <param name="id">id</param>
    /// <returns></returns>
    public static int DeleteBannerImage(SqlConnection conGV, int id)
    {
        int result = 0;
        try
        {
            string query = "Delete From BannerImages Where Id=@Id";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = id;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteBannerImage", ex.Message);
        }
        return result;
    }
}