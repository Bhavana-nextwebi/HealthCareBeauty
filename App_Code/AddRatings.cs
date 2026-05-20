using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for AddRatings
/// </summary>
public class AddRatings
{
    public AddRatings()
    {
        //
        // TODO: Add constructor logic here
        //
       
    }
    public int Id { get; set; }
    public string ProductId { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string Message { get; set; }
    public int Ratings { get; set; }
    public DateTime AddedOn { get; set; }
    public string Added_IP { get; set; }
    public string Status { get; set; }
    public string Count { get; set; }
    public string ProductName { get; set; }


    public static List<AddRatings> BindAllProductRiview(SqlConnection conGV, string pid)
    {
        List<AddRatings> orders = new List<AddRatings>();
        try
        {
            string query = "select *, (Select top 1 ProductName from ProductDetails Where Id=AddRatings.ProductId) as ProductName from AddRatings where ProductId=@ProductId";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@ProductId", SqlDbType.NVarChar).Value = pid;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                orders = (from DataRow dr in dt.Rows
                          select new AddRatings()
                          {
                              Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                              ProductId = Convert.ToString(dr["ProductId"]),
                              Name = Convert.ToString(dr["Name"]),
                              ProductName = Convert.ToString(dr["ProductName"]),
                              AddedOn = Convert.ToDateTime(Convert.ToString(dr["Added_On"])),
                              Added_IP = Convert.ToString(dr["Added_IP"]),
                              Message = Convert.ToString(dr["Message"]),
                              Email = Convert.ToString(dr["Email"]),
                              Ratings = Convert.ToString(dr["Ratings"]) == "" ? 0 : Convert.ToInt32(Convert.ToString(dr["Ratings"])),
                              Status = Convert.ToString(dr["Status"]),
                              Count = "5",
                          }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindAllRiview", ex.Message);
        }
        return orders;
    }

    public static List<AddRatings> BindRiviewDetails(SqlConnection conGV, string id)
    {
        List<AddRatings> orders = new List<AddRatings>();
        try
        {
            string query = "select *, (Select top 1 ProductName from ProductDetails Where Id=AddRatings.ProductId) as ProductName from AddRatings where Id=@Id";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = id;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                orders = (from DataRow dr in dt.Rows
                          select new AddRatings()
                          {
                              Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                              ProductId = Convert.ToString(dr["ProductId"]),
                              Name = Convert.ToString(dr["Name"]),
                              ProductName = Convert.ToString(dr["ProductName"]),
                              AddedOn = Convert.ToDateTime(Convert.ToString(dr["Added_On"])),
                              Added_IP = Convert.ToString(dr["Added_IP"]),
                              Message = Convert.ToString(dr["Message"]),
                              Email = Convert.ToString(dr["Email"]),
                              Ratings = Convert.ToString(dr["Ratings"]) == "" ? 0 : Convert.ToInt32(Convert.ToString(dr["Ratings"])),
                              Status = Convert.ToString(dr["Status"]),
                              Count = "5",
                          }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindAllRiview", ex.Message);
        }
        return orders;
    }

    public static List<AddRatings> BindAllRiview(SqlConnection conGV)
    {
        List<AddRatings> orders = new List<AddRatings>();
        try
        {
            string query = "select *, (Select top 1 ProductName from ProductDetails Where Id=AddRatings.ProductId) as ProductName from AddRatings Where Status !='Deleted' Order by Id Desc";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                orders = (from DataRow dr in dt.Rows
                          select new AddRatings()
                          {
                              Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                              ProductId = Convert.ToString(dr["ProductId"]),
                              Name = Convert.ToString(dr["Name"]),
                              ProductName = Convert.ToString(dr["ProductName"]),
                              AddedOn = Convert.ToDateTime(Convert.ToString(dr["Added_On"])),
                              Added_IP = Convert.ToString(dr["Added_IP"]),
                              Message = Convert.ToString(dr["Message"]),
                              Email = Convert.ToString(dr["Email"]),
                              Ratings = Convert.ToString(dr["Ratings"]) == "" ? 0 : Convert.ToInt32(Convert.ToString(dr["Ratings"])),
                              Status = Convert.ToString(dr["Status"]),
                              Count = "5",
                          }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindAllRiview", ex.Message);
        }
        return orders;
    }

    public static List<AddRatings> BindAllRiviewSeller(SqlConnection conGV, string seller)
    {
        List<AddRatings> orders = new List<AddRatings>();
        try
        {
            string query = "select *, (Select top 1 ProductName from ProductDetails Where Id=AddRatings.ProductId) as ProductName from AddRatings Where ProductId in (Select Id from  ProductDetails Where Id=AddRatings.ProductId and SellerGuid=@SellerGuid) Order by Id Desc";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@SellerGuid", SqlDbType.NVarChar).Value = seller;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                orders = (from DataRow dr in dt.Rows
                          select new AddRatings()
                          {
                              Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                              ProductId = Convert.ToString(dr["ProductId"]),
                              Name = Convert.ToString(dr["Name"]),
                              ProductName = Convert.ToString(dr["ProductName"]),
                              AddedOn = Convert.ToDateTime(Convert.ToString(dr["Added_On"])),
                              Added_IP = Convert.ToString(dr["Added_IP"]),
                              Message = Convert.ToString(dr["Message"]),
                              Email = Convert.ToString(dr["Email"]),
                              Ratings = Convert.ToString(dr["Ratings"]) == "" ? 0 : Convert.ToInt32(Convert.ToString(dr["Ratings"])),
                              Status = Convert.ToString(dr["Status"]),
                              Count = "5",
                          }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindAllRiview", ex.Message);
        }
        return orders;
    }
    public static List<AddRatings> BindAllTop3Reviews(SqlConnection conGV)
    {
        List<AddRatings> orders = new List<AddRatings>();
        try
        {
            string query = "select top 3 *, (Select Count(Id) From AddRatings where Status='Approved') As rcount from AddRatings where Status='Approved' order by id desc";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                orders = (from DataRow dr in dt.Rows
                          select new AddRatings()
                          {
                              Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                              ProductId = Convert.ToString(dr["ProductId"]),
                              Name = Convert.ToString(dr["Name"]),
                              AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                              Added_IP = Convert.ToString(dr["Added_IP"]),
                              Message = Convert.ToString(dr["Message"]),
                              Email = Convert.ToString(dr["Email"]),
                              Ratings = Convert.ToString(dr["Ratings"]) == "" ? 0 : Convert.ToInt32(Convert.ToString(dr["Ratings"])),
                              Status = Convert.ToString(dr["Status"]),
                              Count = Convert.ToString(dr["rcount"]),
                          }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindAllRiview", ex.Message);
        }
        return orders;
    }
    public static int WriteReview(SqlConnection conGV, AddRatings rev)
    {
        int x = 0;
        try
        {
            SqlCommand cmd = new SqlCommand("Insert into AddRatings (ProductId,Name,Ratings,Email, Message, Added_On,Added_IP,Status) values (@ProductId,@Name,@Ratings,@Email,@Message,@Added_On,@Added_IP,@Status)", conGV);
            cmd.Parameters.AddWithValue("@ProductId", SqlDbType.NVarChar).Value = rev.ProductId;
            cmd.Parameters.AddWithValue("@Name", SqlDbType.NVarChar).Value = rev.Name;
            cmd.Parameters.AddWithValue("@Ratings", SqlDbType.NVarChar).Value = rev.Ratings;
            cmd.Parameters.AddWithValue("@Email", SqlDbType.NVarChar).Value = rev.Email;
            cmd.Parameters.AddWithValue("@Message", SqlDbType.NVarChar).Value = rev.Message;
            cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = "Pending";
            cmd.Parameters.AddWithValue("@Added_On", SqlDbType.NVarChar).Value = TimeStamps.UTCTime();
            cmd.Parameters.AddWithValue("@Added_IP", SqlDbType.DateTime).Value = CommonModel.IPAddress();
            conGV.Open();
            x = cmd.ExecuteNonQuery();
            conGV.Close();
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "WriteReview", ex.Message);
        }
        return x;
    }

    public static int ApproveReview(SqlConnection conGV, string id, string adOn)
    {
        int x = 0;
        try
        {
            SqlCommand cmd = new SqlCommand("Update AddRatings Set Status=@Status,Added_On=@AddedOn,Added_IP=@AddedIp Where Id=@id", conGV);
            cmd.Parameters.AddWithValue("@id", SqlDbType.NVarChar).Value = id;
            cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = "Approved";
            cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = adOn;
            cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.DateTime).Value = CommonModel.IPAddress();
            conGV.Open();
            x = cmd.ExecuteNonQuery();
            conGV.Close();

        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "ApproveReview", ex.Message);
        }
        return x;
    }

    public static int RejectReview(SqlConnection conGV, string id)
    {
        int x = 0;
        try
        {
            SqlCommand cmd = new SqlCommand("Update AddRatings Set Status=@Status,Added_On=@AddedOn,Added_IP=@AddedIp Where Id=@id", conGV);
            cmd.Parameters.AddWithValue("@id", SqlDbType.NVarChar).Value = id;
            cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = "Rejected";
            cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = TimeStamps.UTCTime();
            cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.DateTime).Value = CommonModel.IPAddress();
            conGV.Open();
            x = cmd.ExecuteNonQuery();
            conGV.Close();

        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "RejectReview", ex.Message);
        }
        return x;
    }

    public static int DeleteReview(SqlConnection conGV, string id)
    {
        int x = 0;
        try
        {
            SqlCommand cmd = new SqlCommand("Delete From AddRatings Where Id=@id", conGV);
            cmd.Parameters.AddWithValue("@id", SqlDbType.NVarChar).Value = id; 
            conGV.Open();
            x = cmd.ExecuteNonQuery();
            conGV.Close();

        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteReview", ex.Message);
        }
        return x;
    }
    public static int DeleteRating(SqlConnection conGV, AddRatings rat)
    {
        int result = 0;
        try
        {
            string query = "Update AddRatings Set Status=@Status,Added_IP=@Added_IP Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = rat.Id;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = "Deleted";
                //cmd.Parameters.AddWithValue("@Added_On", SqlDbType.NVarChar).Value = rat.Added_On;
                cmd.Parameters.AddWithValue("@Added_IP", SqlDbType.NVarChar).Value = rat.Added_IP;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteRating", ex.Message);
        }
        return result;
    }
}