using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for CouponCode
/// </summary>
public class OfferImage
{
    public OfferImage()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    public int Id { get; set; }
    public string HyperLink { get; set; }
    public string OfferImag { get; set; }
    public string AddedBy { get; set; }
    public DateTime AddedOn { get; set; }
    public string AddedIp { get; set; }
    public string Status { get; set; }
    public static List<OfferImage> GetAllOfferImage(SqlConnection conGV)
    {
        List<OfferImage> couponCodes = new List<OfferImage>();
        try
        {
            string query = "Select *, (Select Top 1 UserName From CreateUser Where UserGuid=OfferImage.AddedBy) as AddedBy1 from OfferImage where Status='Active' Order by Id";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                couponCodes = (from DataRow dr in dt.Rows
                             select new OfferImage()
                             {
                                 Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                 HyperLink = Convert.ToString(dr["HyperLink"]),
                                 OfferImag = Convert.ToString(dr["OfferImage"]),
                                 AddedBy = Convert.ToString(dr["AddedBy"]),
                                 AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                 AddedIp = Convert.ToString(dr["AddedIp"]),
                                 Status = Convert.ToString(dr["Status"])
                             }).ToList();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllOfferImage", ex.Message);
        }
        return couponCodes;
    }

    public static int GetLastOfferId(SqlConnection conGV)
    {
        int lastId = 0;
        try
        {
            string query = "Select Id From OfferImage Where Status='Active' Order by Id Desc";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    lastId = Convert.ToInt32(Convert.ToString(dt.Rows[0]["Id"]));
                }
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetLastProductId", ex.Message);
        }
        return lastId;
    }
    public static int InsertOfferImage(SqlConnection conGV, OfferImage comp)
    {
        int result = 0;
        try
        {
            string query = "Insert Into OfferImage (HyperLink,OfferImage,AddedBy,AddedOn,AddedIp,Status) values(@HyperLink,@OfferImage,@AddedBy,@AddedOn,@AddedIp,@Status)";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@HyperLink", SqlDbType.NVarChar).Value = comp.HyperLink;
                cmd.Parameters.AddWithValue("@OfferImage", SqlDbType.NVarChar).Value = comp.OfferImag;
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
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "InsertOfferImage", ex.Message);
        }
        return result;
    }
    public static int UpdateOfferImage(SqlConnection conGV, OfferImage comp)
    {
        int result = 0;
        try
        {
            string query = "Update OfferImage set HyperLink=@HyperLink,OfferImage=@OfferImage,AddedBy=@AddedBy,AddedOn=@AddedOn,AddedIp=@AddedIp,Status=@Status where Id=@Id";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = comp.Id;
                cmd.Parameters.AddWithValue("@OfferImage", SqlDbType.NVarChar).Value = comp.OfferImag;
                cmd.Parameters.AddWithValue("@HyperLink", SqlDbType.NVarChar).Value = comp.HyperLink;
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
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateOfferImage", ex.Message);
        }
        return result;
    }
    public static int DeleteOfferImage(SqlConnection conGV, OfferImage comp)
    {
        int result = 0;
        try
        {
            string query = "Update OfferImage Set AddedBy=@AddedBy,Status=@Status, AddedOn=@AddedOn, AddedIp=@AddedIp Where Status='Active'";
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
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteOfferImage", ex.Message);
        }
        return result;
    }
}