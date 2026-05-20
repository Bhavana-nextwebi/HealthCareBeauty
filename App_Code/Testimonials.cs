using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for CouponCode
/// </summary>
public class Testimonials
{
    public Testimonials()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    public int Id { get; set; }
    public string TestimonialName { get; set; }
    public string Designation { get; set; }
    public string Image { get; set; }
    public string Message { get; set; }
    public string AddedBy { get; set; }
    public DateTime AddedOn { get; set; }
    public string AddedIp { get; set; }
    public string Status { get; set; }

    public static List<Testimonials> GetAllTestimonials(SqlConnection conGV)
    {
        List<Testimonials> couponCodes = new List<Testimonials>();
        try
        {
            string query = "Select *, (Select Top 1 UserName From CreateUser Where UserGuid=Testimonials.AddedBy) as AddedBy1 from Testimonials where Status='Active' Order by Id";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                couponCodes = (from DataRow dr in dt.Rows
                             select new Testimonials()
                             {
                                 Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                 TestimonialName = Convert.ToString(dr["TestimonialName"]),
                                 Designation = Convert.ToString(dr["Designation"]),
                                 Image = Convert.ToString(dr["Image"]),
                                 Message = Convert.ToString(dr["Message"]),
                                 AddedBy = Convert.ToString(dr["AddedBy"]),
                                 AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                 AddedIp = Convert.ToString(dr["AddedIp"]),
                                 Status = Convert.ToString(dr["Status"])
                             }).ToList();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllTestimonials", ex.Message);
        }
        return couponCodes;
    }
    public static int InsertTestimonials(SqlConnection conGV, Testimonials comp)
    {
        int result = 0;
        try
        {
            string query = "Insert Into Testimonials (TestimonialName,Designation,Image,Message,AddedBy,AddedOn,AddedIp,Status) values(@TestimonialName,@Designation,@Image,@Message,@AddedBy,@AddedOn,@AddedIp,@Status)";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@TestimonialName", SqlDbType.NVarChar).Value = comp.TestimonialName;
                cmd.Parameters.AddWithValue("@Designation", SqlDbType.NVarChar).Value = comp.Designation;
                cmd.Parameters.AddWithValue("@Image", SqlDbType.NVarChar).Value = comp.Image;
                cmd.Parameters.AddWithValue("@Message", SqlDbType.NVarChar).Value = comp.Message;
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
    public static int UpdateTestimonials(SqlConnection conGV, Testimonials comp)
    {
        int result = 0;
        try
        {
            string query = "Update Testimonials set TestimonialName=@TestimonialName,Designation=@Designation,Image=@Image,Message=@Message,AddedBy=@AddedBy,AddedOn=@AddedOn,AddedIp=@AddedIp,Status=@Status where Id=@Id";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = comp.Id;
                cmd.Parameters.AddWithValue("@TestimonialName", SqlDbType.NVarChar).Value = comp.TestimonialName;
                cmd.Parameters.AddWithValue("@Designation", SqlDbType.NVarChar).Value = comp.Designation;
                cmd.Parameters.AddWithValue("@Image", SqlDbType.NVarChar).Value = comp.Image;
                cmd.Parameters.AddWithValue("@Message", SqlDbType.NVarChar).Value = comp.Message;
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
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateTestimonials", ex.Message);
        }
        return result;
    }
    public static int DeleteTestimonials(SqlConnection conGV, Testimonials comp)
    {
        int result = 0;
        try
        {
            string query = "Update Testimonials Set AddedBy=@AddedBy,Status=@Status, AddedOn=@AddedOn, AddedIp=@AddedIp Where Id=@Id ";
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
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteTestimonials", ex.Message);
        }
        return result;
    }
}