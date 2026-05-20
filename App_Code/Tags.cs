using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for Category
/// </summary>
public class Tag
{
    public Tag()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    public int Id { get; set; }
    public string CategoryId { get; set; }
    public string CategoryName { get; set; }
    public string TagName { get; set; }
    public string TagUrl { get; set; }
    public string H1 { get; set; }
    public string DisplayHome { get; set; }
    public int DisplayOrder { get; set; }
    public string MetaKeys { get; set; }
    public string MetaDesc { get; set; }
    public string PageTitle { get; set; }
    public string CCount { get; set; }
    public DateTime AddedOn { get; set; }
    public string AddedIP { get; set; }
    public string Status { get; set; }
    public string AddedBy { get; set; }
    public string ShortDesc { get; set; }
    public string FullDesc { get; set; }
    public string BannerImage { get; set; }
    public string MobileImage { get; set; }
    public string MappedBlogs { get; set; }

    #region Admin category region

    /// <summary>
    /// Get all  category from db 
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <returns>All list</returns>
    public static List<Tag> GetAllTags(SqlConnection conGV)
    {
        List<Tag> categories = new List<Tag>();
        try
        {
            string query = "Select *, (Select Top 1 UserName From CreateUser Where UserGuid=Tag.AddedBy) as AddedBy1, (select top 1 CategoryName from Category where Id=Tag.CategoryId) as CategoryName from Tag where Status='Active' Order by TagName";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                categories = (from DataRow dr in dt.Rows
                              select new Tag()
                              {
                                  Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                  CategoryId = Convert.ToString(dr["CategoryId"]),
                                  CategoryName = Convert.ToString(dr["CategoryName"]),
                                  TagName = Convert.ToString(dr["TagName"]),
                                  H1 = Convert.ToString(dr["H1"]),
                                  AddedBy = Convert.ToString(dr["AddedBy1"]),
                                  PageTitle = Convert.ToString(dr["PageTitle"]),
                                  TagUrl = Convert.ToString(dr["TagUrl"]),
                                  ShortDesc = Convert.ToString(dr["ShortDesc"]),
                                  MappedBlogs = Convert.ToString(dr["MappedBlogs"]),
                                  FullDesc = Convert.ToString(dr["FullDesc"]),
                                  MetaKeys = Convert.ToString(dr["MetaKeys"]),
                                  MetaDesc = Convert.ToString(dr["MetaDesc"]),
                                  DisplayHome = Convert.ToString(dr["DisplayHome"]),
                                  DisplayOrder = Convert.ToString(dr["DisplayOrder"]) == "" ? 0 : Convert.ToInt32(Convert.ToString(dr["DisplayOrder"])),
                                  AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                  AddedIP = Convert.ToString(dr["AddedIP"]),
                                  Status = Convert.ToString(dr["Status"]),
                                  BannerImage = Convert.ToString(dr["BannerImage"]),
                                  MobileImage = Convert.ToString(dr["MobileImage"])
                              }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllCategory", ex.Message);
        }
        return categories;
    }
    public static List<Tag> GetAllTagsByTagURL(SqlConnection conGV, string url)
    {
        List<Tag> categories = new List<Tag>();
        try
        {
            string query = "Select *, (Select Top 1 UserName From CreateUser Where UserGuid=Tag.AddedBy) as AddedBy1 from Tag where Status='Active' and TagUrl=@TagUrl Order by TagName";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                cmd.Parameters.AddWithValue("@TagUrl", SqlDbType.NVarChar).Value = url;
                DataTable dt = new DataTable();
                sda.Fill(dt);
                categories = (from DataRow dr in dt.Rows
                              select new Tag()
                              {
                                  Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                  TagName = Convert.ToString(dr["TagName"]),
                                  H1 = Convert.ToString(dr["H1"]),
                                  AddedBy = Convert.ToString(dr["AddedBy1"]),
                                  PageTitle = Convert.ToString(dr["PageTitle"]),
                                  TagUrl = Convert.ToString(dr["TagUrl"]),
                                  ShortDesc = Convert.ToString(dr["ShortDesc"]),
                                  MappedBlogs = Convert.ToString(dr["MappedBlogs"]),
                                  FullDesc = Convert.ToString(dr["FullDesc"]),
                                  MetaKeys = Convert.ToString(dr["MetaKeys"]),
                                  MetaDesc = Convert.ToString(dr["MetaDesc"]),
                                  DisplayHome = Convert.ToString(dr["DisplayHome"]),
                                  DisplayOrder = Convert.ToString(dr["DisplayOrder"]) == "" ? 0 : Convert.ToInt32(Convert.ToString(dr["DisplayOrder"])),
                                  AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                  AddedIP = Convert.ToString(dr["AddedIP"]),
                                  Status = Convert.ToString(dr["Status"]),
                                  BannerImage = Convert.ToString(dr["BannerImage"]),
                                  MobileImage = Convert.ToString(dr["MobileImage"])
                              }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllCategory", ex.Message);
        }
        return categories;
    }

    /// <summary>
    /// Insert an category to database
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="cat">Category properties</param>
    /// <returns>No of rows excuted</returns>
    public static int InsertTag(SqlConnection conGV, Tag cat)
    {
        int result = 0;

        try
        {
            string query = "Insert Into Tag (CategoryId, H1,BannerImage,MobileImage,ShortDesc,FullDesc,DisplayHome,DisplayOrder,TagName,PageTitle,MetaKeys,MetaDesc,AddedOn, AddedIP,Status,AddedBy,TagUrl) values(@CategoryId, @H1,@BannerImage,@MobileImage,@ShortDesc,@FullDesc,@DisplayHome,@DisplayOrder,@TagName,@PageTitle,@MetaKeys,@MetaDesc,@AddedOn, @AddedIP,@Status,@AddedBy,@TagUrl) ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@CategoryId", SqlDbType.NVarChar).Value = cat.CategoryId;
                cmd.Parameters.AddWithValue("@TagName", SqlDbType.NVarChar).Value = cat.TagName;
                cmd.Parameters.AddWithValue("@TagUrl", SqlDbType.NVarChar).Value = cat.TagUrl;
                cmd.Parameters.AddWithValue("@H1", SqlDbType.NVarChar).Value = cat.H1;
                cmd.Parameters.AddWithValue("@ShortDesc", SqlDbType.NVarChar).Value = cat.ShortDesc;
                cmd.Parameters.AddWithValue("@FullDesc", SqlDbType.NVarChar).Value = cat.FullDesc;
                cmd.Parameters.AddWithValue("@PageTitle", SqlDbType.NVarChar).Value = cat.PageTitle;
                cmd.Parameters.AddWithValue("@DisplayHome", SqlDbType.NVarChar).Value = cat.DisplayHome;
                cmd.Parameters.AddWithValue("@DisplayOrder", SqlDbType.NVarChar).Value = cat.DisplayOrder;
                cmd.Parameters.AddWithValue("@MetaKeys", SqlDbType.NVarChar).Value = cat.MetaKeys;
                cmd.Parameters.AddWithValue("@MetaDesc", SqlDbType.NVarChar).Value = cat.MetaDesc;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = cat.AddedOn;
                cmd.Parameters.AddWithValue("@AddedIP", SqlDbType.NVarChar).Value = cat.AddedIP;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = "Active";
                cmd.Parameters.AddWithValue("@AddedBy", SqlDbType.NVarChar).Value = cat.AddedBy;
                cmd.Parameters.AddWithValue("@BannerImage", SqlDbType.NVarChar).Value = cat.BannerImage;
                cmd.Parameters.AddWithValue("@MobileImage", SqlDbType.NVarChar).Value = cat.MobileImage;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "InsertCategory", ex.Message);
        }
        return result;
    }

    /// <summary>
    /// Update an specific category
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="cat">Category properties</param>
    /// <returns>No of rows executed</returns>
    public static int UpdateTag(SqlConnection conGV, Tag cat)
    {
        int result = 0;

        try
        {
            string query = "Update Tag Set CategoryId=@CategoryId, H1=@H1,BannerImage=@BannerImage,MobileImage=@MobileImage,ShortDesc=@ShortDesc,TagUrl=@TagUrl,FullDesc=@FullDesc,TagName=@TagName,DisplayHome=@DisplayHome,DisplayOrder=@DisplayOrder,PageTitle=@PageTitle,MetaKeys=@MetaKeys,MetaDesc=@MetaDesc, AddedOn=@AddedOn, AddedIP=@AddedIP,AddedBy=@AddedBy Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = cat.Id;
                cmd.Parameters.AddWithValue("@CategoryId", SqlDbType.NVarChar).Value = cat.CategoryId;
                cmd.Parameters.AddWithValue("@TagName", SqlDbType.NVarChar).Value = cat.TagName;
                cmd.Parameters.AddWithValue("@H1", SqlDbType.NVarChar).Value = cat.H1;
                cmd.Parameters.AddWithValue("@TagUrl", SqlDbType.NVarChar).Value = cat.TagUrl;
                cmd.Parameters.AddWithValue("@PageTitle", SqlDbType.NVarChar).Value = cat.PageTitle;
                cmd.Parameters.AddWithValue("@ShortDesc", SqlDbType.NVarChar).Value = cat.ShortDesc;
                cmd.Parameters.AddWithValue("@FullDesc", SqlDbType.NVarChar).Value = cat.FullDesc;
                cmd.Parameters.AddWithValue("@AddedBy", SqlDbType.NVarChar).Value = cat.AddedBy;
                cmd.Parameters.AddWithValue("@DisplayHome", SqlDbType.NVarChar).Value = cat.DisplayHome;
                cmd.Parameters.AddWithValue("@DisplayOrder", SqlDbType.NVarChar).Value = cat.DisplayOrder;
                cmd.Parameters.AddWithValue("@MetaKeys", SqlDbType.NVarChar).Value = cat.MetaKeys;
                cmd.Parameters.AddWithValue("@MetaDesc", SqlDbType.NVarChar).Value = cat.MetaDesc;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = cat.AddedOn;
                cmd.Parameters.AddWithValue("@AddedIP", SqlDbType.NVarChar).Value = cat.AddedIP;
                cmd.Parameters.AddWithValue("@BannerImage", SqlDbType.NVarChar).Value = cat.BannerImage;
                cmd.Parameters.AddWithValue("@MobileImage", SqlDbType.NVarChar).Value = cat.MobileImage;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateCategory", ex.Message);
        }
        return result;
    }

    /// <summary>
    /// Delete a specific category (Update status as delete)
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="cat">Category properties</param>
    /// <returns>No of rows executed</returns>
    public static int DeleteTag(SqlConnection conGV, Tag cat)
    {
        int result = 0;

        try
        {
            string query = "Update Tag Set Status=@Status, AddedOn=@AddedOn, AddedIP=@AddedIP,AddedBy=@AddedBy Where Id=@Id ";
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
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteTag", ex.Message);
        }
        return result;
    }
    public static int UpdateMappedBlogs(SqlConnection conGV, Tag cat)
    {
        int result = 0;

        try
        {
            string query = "Update Tag Set  MappedBlogs=@MappedBlogs, AddedOn=@AddedOn, AddedIp=@AddedIp,AddedBy=@AddedBy Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = cat.Id;
                cmd.Parameters.AddWithValue("@MappedBlogs", SqlDbType.NVarChar).Value = cat.MappedBlogs;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = cat.AddedOn;
                cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.NVarChar).Value = cat.AddedIP;
                cmd.Parameters.AddWithValue("@AddedBy", SqlDbType.NVarChar).Value = cat.AddedBy;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateMappedBlogs", ex.Message);
        }
        return result;
    }

    #endregion

}
public class TagOrder
{
    public int Id { get; set; }
    public string Category { get; set; }
    public string ProductName { get; set; }
    public string Image { get; set; }
    public string DiscountPrice { get; set; }
    public string InStock { get; set; }
}