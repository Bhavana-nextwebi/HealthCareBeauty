using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for CouponCode
/// </summary>
public class FestivalTimer
{
    public FestivalTimer()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    public int Id { get; set; }
    public string OfferText { get; set; }
    public string GradientColor { get; set; }
    public string OfferExpiryDate { get; set; }
    public string StripAnimation { get; set; }
    public string StripBackground { get; set; }
    public string StripColor { get; set; }
    public string AddedBy { get; set; }
    public DateTime AddedOn { get; set; }
    public string AddedIp { get; set; }
    public string Status { get; set; }
    public static List<FestivalTimer> GetAllOfferTimer(SqlConnection conGV)
    {
        List<FestivalTimer> couponCodes = new List<FestivalTimer>();
        try
        {
            string query = "Select *, (Select Top 1 UserName From CreateUser Where UserGuid=FestivalTimer.AddedBy) as AddedBy1 from FestivalTimer where Status='Active' Order by Id";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                couponCodes = (from DataRow dr in dt.Rows
                             select new FestivalTimer()
                             {
                                 Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                 OfferText = Convert.ToString(dr["OfferText"]),
                                 GradientColor = Convert.ToString(dr["GradientColor"]),
                                 OfferExpiryDate = Convert.ToString(dr["OfferExpiryDate"]),
                                 StripAnimation = Convert.ToString(dr["StripAnimation"]),
                                 StripBackground = Convert.ToString(dr["StripBackground"]),
                                 StripColor = Convert.ToString(dr["StripColor"]),
                                 AddedBy = Convert.ToString(dr["AddedBy"]),
                                 AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                 AddedIp = Convert.ToString(dr["AddedIp"]),
                                 Status = Convert.ToString(dr["Status"])
                             }).ToList();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllOfferTimer", ex.Message);
        }
        return couponCodes;
    }

    public static int GetLastOfferId(SqlConnection conGV)
    {
        int lastId = 0;
        try
        {
            string query = "Select Id From FestivalTimer Where Status='Active' Order by Id Desc";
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
    public static int InsertOfferTimer(SqlConnection conGV, FestivalTimer comp)
    {
        int result = 0;
        try
        {
            string query = "Insert Into FestivalTimer (OfferText,GradientColor,OfferExpiryDate,StripAnimation,StripBackground,StripColor,AddedBy,AddedOn,AddedIp,Status) values(@OfferText,@GradientColor,@OfferExpiryDate,@StripAnimation,@StripBackground,@StripColor,@AddedBy,@AddedOn,@AddedIp,@Status)";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@OfferText", SqlDbType.NVarChar).Value = comp.OfferText;
                cmd.Parameters.AddWithValue("@GradientColor", SqlDbType.NVarChar).Value = comp.GradientColor;
                cmd.Parameters.AddWithValue("@OfferExpiryDate", SqlDbType.NVarChar).Value = comp.OfferExpiryDate;
                cmd.Parameters.AddWithValue("@StripAnimation", SqlDbType.NVarChar).Value = comp.StripAnimation;
                cmd.Parameters.AddWithValue("@StripBackground", SqlDbType.NVarChar).Value = comp.StripBackground;
                cmd.Parameters.AddWithValue("@StripColor", SqlDbType.NVarChar).Value = comp.StripColor;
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
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "InsertOfferTimer", ex.Message);
        }
        return result;
    }
    public static int UpdateOfferTimer(SqlConnection conGV, FestivalTimer comp)
    {
        int result = 0;
        try
        {
            string query = "Update FestivalTimer set OfferText=@OfferText,GradientColor=@GradientColor,OfferExpiryDate=@OfferExpiryDate,StripAnimation=@StripAnimation,StripBackground=@StripBackground,StripColor=@StripColor,AddedBy=@AddedBy,AddedOn=@AddedOn,AddedIp=@AddedIp,Status=@Status where Id=@Id";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = comp.Id;
                cmd.Parameters.AddWithValue("@OfferText", SqlDbType.NVarChar).Value = comp.OfferText;
                cmd.Parameters.AddWithValue("@GradientColor", SqlDbType.NVarChar).Value = comp.GradientColor;
                cmd.Parameters.AddWithValue("@OfferExpiryDate", SqlDbType.NVarChar).Value = comp.OfferExpiryDate;
                cmd.Parameters.AddWithValue("@StripAnimation", SqlDbType.NVarChar).Value = comp.StripAnimation;
                cmd.Parameters.AddWithValue("@StripBackground", SqlDbType.NVarChar).Value = comp.StripBackground;
                cmd.Parameters.AddWithValue("@StripColor", SqlDbType.NVarChar).Value = comp.StripColor;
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
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateOfferTimer", ex.Message);
        }
        return result;
    }
    public static int DeleteOfferTimer(SqlConnection conGV, FestivalTimer comp)
    {
        int result = 0;
        try
        {
            string query = "Update FestivalTimer Set AddedBy=@AddedBy,Status=@Status, AddedOn=@AddedOn, AddedIp=@AddedIp Where Status='Active'";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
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