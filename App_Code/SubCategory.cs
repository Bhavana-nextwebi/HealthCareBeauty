using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for Category
/// </summary>
public class SubCategory
{
    public SubCategory()
    {
        //
        // TODO: Add constructor logic here
        //
    }


    public int Id { get; set; }
    public string CategoryName { get; set; }
    public string Categoryurl { get; set; }
    public string H1 { get; set; }
    public string SubCategoryName { get; set; }
    public string SubCategoryUrl { get; set; }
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
    public static List<SubCategory> GetAllSubCategory(SqlConnection conGV)
    {
        List<SubCategory> categories = new List<SubCategory>();
        try
        {
            string query = "Select *, (Select Top 1 UserName From CreateUser Where UserGuid=SubCategory.AddedBy) as AddedBy1, (Select Top 1 CategoryUrl From Category Where CategoryName=SubCategory.Category) as Categoryurl from SubCategory where Status='Active' Order by DisplayOrder";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                categories = (from DataRow dr in dt.Rows
                              select new SubCategory()
                              {
                                  Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                  CategoryName = Convert.ToString(dr["Category"]),
                                  Categoryurl = Convert.ToString(dr["Categoryurl"]),
                                  H1 = Convert.ToString(dr["H1"]),
                                  SubCategoryName = Convert.ToString(dr["SubCategory"]),
                                  AddedBy = Convert.ToString(dr["AddedBy1"]),
                                  PageTitle = Convert.ToString(dr["PageTitle"]),
                                  SubCategoryUrl = Convert.ToString(dr["SubCategoryUrl"]),
                                  ShortDesc = Convert.ToString(dr["ShortDesc"]),
                                  FullDesc = Convert.ToString(dr["FullDesc"]),
                                  MetaKeys = Convert.ToString(dr["MetaKeys"]),
                                  MappedBlogs = Convert.ToString(dr["MappedBlogs"]),
                                  MetaDesc = Convert.ToString(dr["MetaDesc"]),
                                  DisplayHome = Convert.ToString(dr["DisplayHome"]),
                                  DisplayOrder = Convert.ToString(dr["DisplayOrder"]) == "" ? 0 : Convert.ToInt32(Convert.ToString(dr["DisplayOrder"])),
                                  AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                  AddedIP = Convert.ToString(dr["AddedIP"]),
                                  Status = Convert.ToString(dr["Status"]),
                                  BannerImage = Convert.ToString(dr["BannerImage"]),
                                  MobileImage = Convert.ToString(dr["MobileImage"]),
                              }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllSubCategory", ex.Message);
        }
        return categories;
    }

    public static List<SubCategory> CheckSubCatExist(SqlConnection conGV, string catname)
    {
        List<SubCategory> categories = new List<SubCategory>();
        try
        {
            string query = "Select * from SubCategory where Status='Active' and ( SubCategoryUrl=@cat ) Order by SubCategory";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@cat", SqlDbType.NVarChar).Value = catname;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                categories = (from DataRow dr in dt.Rows
                              select new SubCategory()
                              {
                                  Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                  CategoryName = Convert.ToString(dr["Category"]),
                                  H1 = Convert.ToString(dr["H1"]),
                                  SubCategoryName = Convert.ToString(dr["SubCategory"]),
                                  PageTitle = Convert.ToString(dr["PageTitle"]),
                                  SubCategoryUrl = Convert.ToString(dr["SubCategoryUrl"]),
                                  ShortDesc = Convert.ToString(dr["ShortDesc"]),
                                  FullDesc = Convert.ToString(dr["FullDesc"]),
                                  MetaKeys = Convert.ToString(dr["MetaKeys"]),
                                  MappedBlogs = Convert.ToString(dr["MappedBlogs"]),
                                  MetaDesc = Convert.ToString(dr["MetaDesc"]),
                                  DisplayHome = Convert.ToString(dr["DisplayHome"]),
                                  DisplayOrder = Convert.ToString(dr["DisplayOrder"]) == "" ? 0 : Convert.ToInt32(Convert.ToString(dr["DisplayOrder"])),
                                  AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                  AddedIP = Convert.ToString(dr["AddedIP"]),
                                  Status = Convert.ToString(dr["Status"]),
                                  BannerImage = Convert.ToString(dr["BannerImage"]),
                                  MobileImage = Convert.ToString(dr["MobileImage"]),
                              }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetSubCategoryByCategory", ex.Message);
        }
        return categories;
    }
    public static List<SubCategory> GetSubCategoryByCategory(SqlConnection conGV, string catname)
    {
        List<SubCategory> categories = new List<SubCategory>();
        try
        {
            string query = "Select * from SubCategory where Status='Active' and Category=@cat Order by SubCategory";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@cat", SqlDbType.NVarChar).Value = catname;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                categories = (from DataRow dr in dt.Rows
                              select new SubCategory()
                              {
                                  Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                  CategoryName = Convert.ToString(dr["Category"]),
                                  H1 = Convert.ToString(dr["H1"]),
                                  SubCategoryName = Convert.ToString(dr["SubCategory"]),
                                  PageTitle = Convert.ToString(dr["PageTitle"]),
                                  SubCategoryUrl = Convert.ToString(dr["SubCategoryUrl"]),
                                  ShortDesc = Convert.ToString(dr["ShortDesc"]),
                                  FullDesc = Convert.ToString(dr["FullDesc"]),
                                  MetaKeys = Convert.ToString(dr["MetaKeys"]),
                                  MappedBlogs = Convert.ToString(dr["MappedBlogs"]),
                                  MetaDesc = Convert.ToString(dr["MetaDesc"]),
                                  DisplayHome = Convert.ToString(dr["DisplayHome"]),
                                  DisplayOrder = Convert.ToString(dr["DisplayOrder"]) == "" ? 0 : Convert.ToInt32(Convert.ToString(dr["DisplayOrder"])),
                                  AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                  AddedIP = Convert.ToString(dr["AddedIP"]),
                                  Status = Convert.ToString(dr["Status"]),
                                  BannerImage = Convert.ToString(dr["BannerImage"]),
                                  MobileImage = Convert.ToString(dr["MobileImage"]),
                              }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetSubCategoryByCategory", ex.Message);
        }
        return categories;
    }


    public static List<SubCategory> GetSubCategoryUrlsByCategory(SqlConnection conGV, string catname)
    {
        List<SubCategory> categories = new List<SubCategory>();
        try
        {
            string query = "Select SubCategoryUrl from SubCategory where Status='Active' and Category=@cat";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@cat", SqlDbType.NVarChar).Value = catname;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                categories = (from DataRow dr in dt.Rows
                              select new SubCategory()
                              {
                                  SubCategoryUrl = Convert.ToString(dr["SubCategoryUrl"])
                              }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetSubCategoryUrlsByCategory", ex.Message);
        }
        return categories;
    }
    public static int InsertSubCategory(SqlConnection conGV, SubCategory cat)
    {
        int result = 0;
        try
        {
            string query = "Insert Into SubCategory (H1,BannerImage,MobileImage,SubCategoryUrl,SubCategory,ShortDesc,FullDesc,DisplayHome,DisplayOrder,Category,PageTitle,MetaKeys,MetaDesc,AddedOn, AddedIP,Status,AddedBy) values(@H1,@BannerImage,@MobileImage,@SubCategoryUrl,@SubCategory,@ShortDesc,@FullDesc,@DisplayHome,@DisplayOrder,@CategoryName,@PageTitle,@MetaKeys,@MetaDesc,@AddedOn, @AddedIP,@Status,@AddedBy) ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@CategoryName", SqlDbType.NVarChar).Value = cat.CategoryName;
                cmd.Parameters.AddWithValue("@SubCategory", SqlDbType.NVarChar).Value = cat.SubCategoryName;
                cmd.Parameters.AddWithValue("@SubCategoryUrl", SqlDbType.NVarChar).Value = cat.SubCategoryUrl;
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
    public static int UpdateSubCategory(SqlConnection conGV, SubCategory cat)
    {
        int result = 0;

        try
        {
            string query = "Update SubCategory Set H1=@H1,BannerImage=@BannerImage,MobileImage=@MobileImage,SubCategory =@SubCategoryName,ShortDesc=@ShortDesc,SubCategoryUrl=@SubCategoryUrl,FullDesc=@FullDesc,Category=@CategoryName,DisplayHome=@DisplayHome,DisplayOrder=@DisplayOrder,PageTitle=@PageTitle,MetaKeys=@MetaKeys,MetaDesc=@MetaDesc, AddedOn=@AddedOn, AddedIP=@AddedIP,AddedBy=@AddedBy Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = cat.Id;
                cmd.Parameters.AddWithValue("@CategoryName", SqlDbType.NVarChar).Value = cat.CategoryName;
                cmd.Parameters.AddWithValue("@SubCategoryName", SqlDbType.NVarChar).Value = cat.SubCategoryName;
                cmd.Parameters.AddWithValue("@SubCategoryUrl", SqlDbType.NVarChar).Value = cat.SubCategoryUrl;
                cmd.Parameters.AddWithValue("@H1", SqlDbType.NVarChar).Value = cat.H1;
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
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateSubCategory", ex.Message);
        }
        return result;
    }
    public static int DeleteSubCategory(SqlConnection conGV, SubCategory cat)
    {
        int result = 0;

        try
        {
            string query = "Update SubCategory Set Status=@Status, AddedOn=@AddedOn, AddedIP=@AddedIP,AddedBy=@AddedBy Where Id=@Id ";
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
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteSubCategory", ex.Message);
        }
        return result;
    }
    public static int UpdateMappedBlogs(SqlConnection conGV, SubCategory cat)
    {
        int result = 0;

        try
        {
            string query = "Update SubCategory Set  MappedBlogs=@MappedBlogs, AddedOn=@AddedOn, AddedIp=@AddedIp,AddedBy=@AddedBy Where Id=@Id ";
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


    public static int UpdateSubCategoryOrder(SqlConnection conGV, SubCategory pro)
    {
        int result = 0;
        try
        {
            string query = "Update SubCategory Set  DisplayOrder=@DisplayOrder Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@DisplayOrder", SqlDbType.NVarChar).Value = pro.DisplayOrder;
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = pro.Id;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateSubCategoryOrder", ex.Message);
        }
        return result;
    }
    #endregion

}



public class SubCategoryOrder
{
    public int Id { get; set; }
    public string Category { get; set; }
    public string SubCategoryName { get; set; }
    public string Image { get; set; }
}