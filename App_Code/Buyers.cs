using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for Blogs
/// </summary>
public class Buyers
{
    public Buyers()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public int Id { get; set; }
    public string BuyerId { get; set; }
    public string OrderId { get; set; }
    public string BuyerType { get; set; }
    public string Name { get; set; }
    public string Contact { get; set; }
    public string Email { get; set; }
    public string HouseNo { get; set; }
    public string Locality { get; set; }
    public string State { get; set; }
    public string City { get; set; }
    public string Country { get; set; }
    public string LandMark { get; set; }
    public string Pincode { get; set; }
    public string AltContact { get; set; }
    public string RecName { get; set; }
    public string RecCno { get; set; }
    public DateTime AddedOn { get; set; }
    public string AddedIP { get; set; }
    public string Status { get; set; }

    #region Blog region

    /// <summary>
    /// Get all  Blogs from db 
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <returns>All list</returns>
    public static List<Buyers> GetAllBlog(SqlConnection conGV)
    {
        List<Buyers> blogs = new List<Buyers>();
        try
        {
            string query = "Select * from Buyers where Status='Active'";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                blogs = (from DataRow dr in dt.Rows
                         select new Buyers()
                         {
                             Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                             BuyerId = Convert.ToString(dr["BuyerId"]),
                             OrderId = Convert.ToString(dr["OrderId"]),
                             BuyerType = Convert.ToString(dr["BuyerType"]),
                             Name = Convert.ToString(dr["Name"]),
                             Contact = Convert.ToString(dr["Contact"]),
                             Email = Convert.ToString(dr["Email"]),
                             HouseNo = Convert.ToString(dr["HouseNo"]),
                             Locality = Convert.ToString(dr["Locality"]),
                             State = Convert.ToString(dr["State"]),
                             City = Convert.ToString(dr["City"]),
                             Country = Convert.ToString(dr["Country"]),
                             LandMark = Convert.ToString(dr["LandMark"]),
                             Pincode = Convert.ToString(dr["Pincode"]),
                             AltContact = Convert.ToString(dr["AltContact"]),
                             RecName = Convert.ToString(dr["RecName"]),
                             RecCno = Convert.ToString(dr["RecCno"]),
                             AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                             AddedIP = Convert.ToString(dr["AddedIP"]),
                             Status = Convert.ToString(dr["Status"])
                         }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllBlog", ex.Message);
        }
        return blogs;
    }
    /// <summary>
    /// Insert an blog to database
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="cat">Buyers properties</param>
    /// <returns>No of rows excuted</returns>
    public static int InsertBuyers(SqlConnection conGV, Buyers blog)
    {
        int result = 0;

        try
        {
            string query = "Insert Into Buyers (BuyerId,OrderId,BuyerType,Name,Contact,Email,HouseNo,Locality,State,City,Country,LandMark,Pincode,AltContact,RecName,RecCno,AddedOn,AddedIP,Status) values(@BuyerId,@OrderId,@BuyerType,@Name,@Contact,@Email,@HouseNo,@Locality,@State,@City,@Country,@LandMark,@Pincode,@AltContact,@RecName,@RecCno,@AddedOn,@AddedIP,@Status)";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@BuyerId", SqlDbType.NVarChar).Value = blog.BuyerId;
                cmd.Parameters.AddWithValue("@OrderId", SqlDbType.NVarChar).Value = blog.OrderId;
                cmd.Parameters.AddWithValue("@BuyerType", SqlDbType.NVarChar).Value = blog.BuyerType;
                cmd.Parameters.AddWithValue("@Name", SqlDbType.NVarChar).Value = blog.Name;
                cmd.Parameters.AddWithValue("@Contact", SqlDbType.NVarChar).Value = blog.Contact;
                cmd.Parameters.AddWithValue("@AltContact", SqlDbType.NVarChar).Value = blog.AltContact;
                cmd.Parameters.AddWithValue("@Email", SqlDbType.NVarChar).Value = blog.Email;
                cmd.Parameters.AddWithValue("@HouseNo", SqlDbType.NVarChar).Value = blog.HouseNo;
                cmd.Parameters.AddWithValue("@Locality", SqlDbType.NVarChar).Value = blog.Locality;
                cmd.Parameters.AddWithValue("@State", SqlDbType.NVarChar).Value = blog.State;
                cmd.Parameters.AddWithValue("@City", SqlDbType.NVarChar).Value = blog.City;
                cmd.Parameters.AddWithValue("@Country", SqlDbType.NVarChar).Value = blog.Country;
                cmd.Parameters.AddWithValue("@LandMark", SqlDbType.NVarChar).Value = blog.LandMark;
                cmd.Parameters.AddWithValue("@Pincode", SqlDbType.NVarChar).Value = blog.Pincode;
                cmd.Parameters.AddWithValue("@RecName", SqlDbType.NVarChar).Value = blog.RecName;
                cmd.Parameters.AddWithValue("@RecCno", SqlDbType.NVarChar).Value = blog.RecCno;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = blog.AddedOn;
                cmd.Parameters.AddWithValue("@AddedIP", SqlDbType.NVarChar).Value = blog.AddedIP;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = blog.Status;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "InsertBuyers", ex.Message);
        }
        return result;
    }
    /// <summary>
    /// Delete a specific blog (Update status as delete)
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="cat">blog properties</param>
    /// <returns>No of rows executed</returns>
    public static int DeleteBuyer(SqlConnection conGV, Buyers cat)
    {
        int result = 0;
        try
        {
            string query = "Update Buyers Set Status=@Status, AddedOn=@AddedOn, AddedIP=@AddedIP Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = cat.Id;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = "Deleted";
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = cat.AddedOn;
                cmd.Parameters.AddWithValue("@AddedIP", SqlDbType.NVarChar).Value = cat.AddedIP;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteBuyer", ex.Message);
        }
        return result;
    }
    #endregion
}