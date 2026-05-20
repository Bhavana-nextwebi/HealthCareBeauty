using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for BlogTags
/// </summary>
public class BlogAuthors
{
    public BlogAuthors()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public int Id { get; set; }
    public string AuthorName { get; set; }
    public string AuthorDesc { get; set; }
    public string AuthorImage { get; set; }
    public DateTime AddedOn { get; set; }
    public string AddedIP { get; set; }
    public string Status { get; set; }
    public string AddedBy { get; set; }

    #region Admin blog tags region

    /// <summary>
    /// Get all  BlogTags from db 
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <returns>All list</returns>
    public static List<BlogAuthors> GetAllBlogAuthors(SqlConnection conGV)
    {
        List<BlogAuthors> categories = new List<BlogAuthors>();
        try
        {
            string query = "Select *,(Select Top 1 UserName From CreateUser Where UserGuid=BlogAuthors.AddedBy) as AddedBy1 from BlogAuthors where Status='Active' Order by AuthorName ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                categories = (from DataRow dr in dt.Rows
                              select new BlogAuthors()
                              {
                                  Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                  AuthorName = Convert.ToString(dr["AuthorName"]),
                                  AuthorDesc = Convert.ToString(dr["AuthorDesc"]),
                                  AuthorImage = Convert.ToString(dr["AuthorImage"]),
                                  AddedBy = Convert.ToString(dr["AddedBy1"]),
                                  AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                  AddedIP = Convert.ToString(dr["AddedIP"]),
                                  Status = Convert.ToString(dr["Status"])
                              }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllBlogAuthors", ex.Message);
        }
        return categories;
    }



    /// <summary>
    /// Insert an BlogTags to database
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="cat">BlogTags properties</param>
    /// <returns>No of rows excuted</returns>
    public static int InsertBlogAuthor(SqlConnection conGV, BlogAuthors cat)
    {
        int result = 0;

        try
        {
            string query = "Insert Into BlogAuthors (AuthorName,AuthorDesc,AuthorImage,AddedOn,AddedIP,Status,AddedBy) values(@AuthorName,@AuthorDesc,@AuthorImage,@AddedOn,@AddedIP,@Status,@AddedBy) ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@AuthorName", SqlDbType.NVarChar).Value = cat.AuthorName;
                cmd.Parameters.AddWithValue("@AuthorDesc", SqlDbType.NVarChar).Value = cat.AuthorDesc;
                cmd.Parameters.AddWithValue("@AuthorImage", SqlDbType.NVarChar).Value = cat.AuthorImage;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = cat.AddedOn;
                cmd.Parameters.AddWithValue("@AddedIP", SqlDbType.NVarChar).Value = cat.AddedIP;
                cmd.Parameters.AddWithValue("@AddedBy", SqlDbType.NVarChar).Value = cat.AddedBy;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = "Active";
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "InsertBlogAuthors", ex.Message);
        }
        return result;
    }

    /// <summary>
    /// Update an specific BlogTags
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="cat">BlogTags properties</param>
    /// <returns>No of rows executed</returns>
    public static int UpdateBlogAuthors(SqlConnection conGV, BlogAuthors cat)
    {
        int result = 0;

        try
        {
            string query = "Update BlogAuthors Set AuthorName=@AuthorName,AuthorDesc=@AuthorDesc,AuthorImage=@AuthorImage,AddedOn=@AddedOn,AddedIP=@AddedIP,Status=@Status,AddedBy=@AddedBy Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = cat.Id;
                cmd.Parameters.AddWithValue("@AuthorName", SqlDbType.NVarChar).Value = cat.AuthorName;
                cmd.Parameters.AddWithValue("@AuthorDesc", SqlDbType.NVarChar).Value = cat.AuthorDesc;
                cmd.Parameters.AddWithValue("@AuthorImage", SqlDbType.NVarChar).Value = cat.AuthorImage;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = cat.AddedOn;
                cmd.Parameters.AddWithValue("@AddedIP", SqlDbType.NVarChar).Value = cat.AddedIP;
                cmd.Parameters.AddWithValue("@AddedBy", SqlDbType.NVarChar).Value = cat.AddedBy;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = "Active";
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateBlogAuthors", ex.Message);
        }
        return result;
    }

    /// <summary>
    /// Delete a specific BlogTags (Update status as delete)
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="cat">BlogTags properties</param>
    /// <returns>No of rows executed</returns>
    public static int DeleteBlogAuthor(SqlConnection conGV, BlogAuthors cat)
    {
        int result = 0;

        try
        {
            string query = "Update BlogAuthors Set Status=@Status, AddedOn=@AddedOn, AddedIP=@AddedIP,AddedBy=@AddedBy Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = cat.Id;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = "Deleted";
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = cat.AddedOn;
                cmd.Parameters.AddWithValue("@AddedIP", SqlDbType.NVarChar).Value = cat.AddedIP;
                cmd.Parameters.AddWithValue("@AddedBy", SqlDbType.NVarChar).Value = cat.AddedBy;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteBlogAuthors", ex.Message);
        }
        return result;
    }
    #endregion

}