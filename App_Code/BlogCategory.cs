using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for BlogCategory
/// </summary>
public class BlogCategory
{
    public BlogCategory()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public int Id { get; set; }
    public string BlogCategoryName { get; set; }
    public string CategoryUrl { get; set; }
    public int DisplayOrder { get; set; }
    public string MetaKeys { get; set; }
    public string MetaDesc { get; set; }
    public string PageTitle { get; set; }
    public string ShortDesc { get; set; }
    public string CCount { get; set; }
    public DateTime AddedOn { get; set; }
    public string AddedIP { get; set; }
    public string Status { get; set; }
    public string AddedBy { get; set; }
    public string CatCount { get; set; }
    #region Admin category region

    public static List<BlogCategory> GetAllBlogCategoryByCatURL(SqlConnection conGV,string url)
    {
        List<BlogCategory> categories = new List<BlogCategory>();
        try
        {
            string query = "Select *,(Select Count(Id) From Blogs Where BlogCategory=BlogCategory.BlogCategoryName and Status = 'Active') CatCount,(Select Top 1 UserName From CreateUser Where UserGuid=BlogCategory.AddedBy) as AddedBy1 from BlogCategory where Status='Active' and CategoryUrl=@url Order by BlogCategoryName ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                cmd.Parameters.AddWithValue("@url", SqlDbType.NVarChar).Value = url;
                DataTable dt = new DataTable();
                sda.Fill(dt);
                categories = (from DataRow dr in dt.Rows
                              select new BlogCategory()
                              {
                                  Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                  BlogCategoryName = Convert.ToString(dr["BlogCategoryName"]),
                                  CategoryUrl = Convert.ToString(dr["CategoryUrl"]),
                                  CatCount = Convert.ToString(dr["CatCount"]),
                                  PageTitle = Convert.ToString(dr["PageTitle"]),
                                  AddedBy = Convert.ToString(dr["AddedBy1"]),
                                  MetaKeys = Convert.ToString(dr["MetaKeys"]),
                                  MetaDesc = Convert.ToString(dr["MetaDesc"]),
                                  ShortDesc = Convert.ToString(dr["ShortDesc"]),
                                  DisplayOrder = Convert.ToString(dr["DisplayOrder"]) == "" ? 0 : Convert.ToInt32(Convert.ToString(dr["DisplayOrder"])),
                                  AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                  AddedIP = Convert.ToString(dr["AddedIP"]),
                                  Status = Convert.ToString(dr["Status"])
                              }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllBlogCategory", ex.Message);
        }
        return categories;
    }

    /// <summary>
    /// Get all  BlogCategory from db 
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <returns>All list</returns>
    /// 

    public static List<BlogCategory> GetAllBlogCategory(SqlConnection conGV)
    {
        List<BlogCategory> categories = new List<BlogCategory>();
        try
        {
            string query = "Select *,(Select Count(Id) From Blogs Where BlogCategory=BlogCategory.BlogCategoryName and Status = 'Active') CatCount,(Select Top 1 UserName From CreateUser Where UserGuid=BlogCategory.AddedBy) as AddedBy1 from BlogCategory where Status='Active' Order by BlogCategoryName ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                categories = (from DataRow dr in dt.Rows
                              select new BlogCategory()
                              {
                                  Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                  BlogCategoryName = Convert.ToString(dr["BlogCategoryName"]),
                                  CategoryUrl = Convert.ToString(dr["CategoryUrl"]),
                                  CatCount = Convert.ToString(dr["CatCount"]),
                                  PageTitle = Convert.ToString(dr["PageTitle"]),
                                  AddedBy = Convert.ToString(dr["AddedBy1"]),
                                  MetaKeys = Convert.ToString(dr["MetaKeys"]),
                                  MetaDesc = Convert.ToString(dr["MetaDesc"]),
                                  ShortDesc = Convert.ToString(dr["ShortDesc"]),
                                  DisplayOrder = Convert.ToString(dr["DisplayOrder"]) == "" ? 0 : Convert.ToInt32(Convert.ToString(dr["DisplayOrder"])),
                                  AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                  AddedIP = Convert.ToString(dr["AddedIP"]),
                                  Status = Convert.ToString(dr["Status"])
                              }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllBlogCategory", ex.Message);
        }
        return categories;
    }



    /// <summary>
    /// Insert an BlogCategory to database
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="cat">BlogCategory properties</param>
    /// <returns>No of rows excuted</returns>
    public static int InsertBlogCategory(SqlConnection conGV, BlogCategory cat)
    {
        int result = 0;

        try
        {
            string query = "Insert Into BlogCategory (ShortDesc,CategoryUrl,DisplayOrder,BlogCategoryName,PageTitle,MetaKeys,MetaDesc,AddedOn, AddedIP,Status,AddedBy) values(@ShortDesc,@CategoryUrl,@DisplayOrder,@BlogCategoryName,@PageTitle,@MetaKeys,@MetaDesc,@AddedOn, @AddedIP,@Status,@AddedBy) ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@BlogCategoryName", SqlDbType.NVarChar).Value = cat.BlogCategoryName;
                cmd.Parameters.AddWithValue("@PageTitle", SqlDbType.NVarChar).Value = cat.PageTitle;
                cmd.Parameters.AddWithValue("@DisplayOrder", SqlDbType.NVarChar).Value = cat.DisplayOrder;
                cmd.Parameters.AddWithValue("@CategoryUrl", SqlDbType.NVarChar).Value = cat.CategoryUrl;
                cmd.Parameters.AddWithValue("@MetaKeys", SqlDbType.NVarChar).Value = cat.MetaKeys;
                cmd.Parameters.AddWithValue("@MetaDesc", SqlDbType.NVarChar).Value = cat.MetaDesc;
                cmd.Parameters.AddWithValue("@ShortDesc", SqlDbType.NVarChar).Value = cat.ShortDesc;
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
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "InsertBlogCategory", ex.Message);
        }
        return result;
    }

    /// <summary>
    /// Update an specific BlogCategory
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="cat">BlogCategory properties</param>
    /// <returns>No of rows executed</returns>
    public static int UpdateBlogCategory(SqlConnection conGV, BlogCategory cat)
    {
        int result = 0;

        try
        {
            string query = "Update BlogCategory Set ShortDesc=@ShortDesc,CategoryUrl=@CategoryUrl, BlogCategoryName=@BlogCategoryName,DisplayOrder=@DisplayOrder,PageTitle=@PageTitle,MetaKeys=@MetaKeys,MetaDesc=@MetaDesc, AddedOn=@AddedOn, AddedIP=@AddedIP,AddedBy=@AddedBy Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = cat.Id;
                cmd.Parameters.AddWithValue("@BlogCategoryName", SqlDbType.NVarChar).Value = cat.BlogCategoryName;
                cmd.Parameters.AddWithValue("@PageTitle", SqlDbType.NVarChar).Value = cat.PageTitle;
                cmd.Parameters.AddWithValue("@CategoryUrl", SqlDbType.NVarChar).Value = cat.CategoryUrl;
                cmd.Parameters.AddWithValue("@DisplayOrder", SqlDbType.NVarChar).Value = cat.DisplayOrder;
                cmd.Parameters.AddWithValue("@MetaKeys", SqlDbType.NVarChar).Value = cat.MetaKeys;
                cmd.Parameters.AddWithValue("@MetaDesc", SqlDbType.NVarChar).Value = cat.MetaDesc;
                cmd.Parameters.AddWithValue("@ShortDesc", SqlDbType.NVarChar).Value = cat.ShortDesc;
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
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateBlogCategory", ex.Message);
        }
        return result;
    }

    /// <summary>
    /// Delete a specific BlogCategory (Update status as delete)
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="cat">BlogCategory properties</param>
    /// <returns>No of rows executed</returns>
    public static int DeleteBlogCategory(SqlConnection conGV, BlogCategory cat)
    {
        int result = 0;

        try
        {
            string query = "Update BlogCategory Set Status=@Status, AddedOn=@AddedOn, AddedIP=@AddedIP,AddedBy=@AddedBy Where Id=@Id ";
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
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteBlogCategory", ex.Message);
        }
        return result;
    }
    #endregion

}