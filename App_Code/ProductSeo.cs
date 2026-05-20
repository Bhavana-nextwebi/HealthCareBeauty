using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for ProductPrices
/// </summary>
public class ProductSeo
{
    public ProductSeo()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public int Id { get; set; }
    public string Pid { get; set; }
    public string PageTitle { get; set; }
    public string Mkeys { get; set; }
    public string Mdesc { get; set; }
    public string BrandPageTitle { get; set; }
    public string BrandMkeys { get; set; }
    public string BrandMdesc { get; set; }
    public string AddedBy { get; set; }
    public DateTime AddedOn { get; set; }
    public string AddedIp { get; set; }
    public string Status { get; set; }
    

    #region Admin category region

    /// <summary>
    /// Get all  category from db 
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <returns>All list</returns>
    public static List<ProductSeo> GetAllProductSeo(SqlConnection conGV)
    {
        List<ProductSeo> categories = new List<ProductSeo>();
        try
        {
            string query = "Select *, (Select Top 1 UserName From CreateUser Where UserGuid=ProductSeo.AddedBy) as AddedBy1 from ProductSeo where Status='Active' Order by Id";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                categories = (from DataRow dr in dt.Rows
                              select new ProductSeo()
                              {
                                  Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                  Pid = Convert.ToString(dr["Pid"]),
                                  PageTitle = Convert.ToString(dr["PageTitle"]),
                                  Mkeys = Convert.ToString(dr["Mkeys"]),
                                  Mdesc = Convert.ToString(dr["Mdesc"]),
                                  BrandPageTitle = Convert.ToString(dr["BrandPageTitle"]),
                                  BrandMkeys = Convert.ToString(dr["BrandMkeys"]),
                                  BrandMdesc = Convert.ToString(dr["BrandMdesc"]),
                                  AddedBy = Convert.ToString(dr["AddedBy1"]),
                                  AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                  AddedIp = Convert.ToString(dr["AddedIp"]),
                                  Status = Convert.ToString(dr["Status"])
                              }).ToList();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProductSeo", ex.Message);
        }
        return categories;
    }



    /// <summary>
    /// Insert an category to database
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="cat">Category properties</param>
    /// <returns>No of rows excuted</returns>
    public static int InsertProductSeo(SqlConnection conGV, ProductSeo cat)
    {
        int result = 0;

        try
        {
            string query = "Insert Into ProductSeo (Pid,PageTitle,Mkeys,Mdesc,BrandPageTitle,BrandMkeys,BrandMdesc,AddedBy,AddedOn,AddedIp,Status) values(@Pid,@PageTitle,@Mkeys,@Mdesc,@BrandPageTitle,@BrandMkeys,@BrandMdesc,@AddedBy,@AddedOn,@AddedIp,@Status)";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Pid", SqlDbType.NVarChar).Value = cat.Pid;
                cmd.Parameters.AddWithValue("@PageTitle", SqlDbType.NVarChar).Value = cat.PageTitle;
                cmd.Parameters.AddWithValue("@Mkeys", SqlDbType.NVarChar).Value = cat.Mkeys;
                cmd.Parameters.AddWithValue("@Mdesc", SqlDbType.NVarChar).Value = cat.Mdesc;
                cmd.Parameters.AddWithValue("@BrandPageTitle", SqlDbType.NVarChar).Value = cat.BrandPageTitle;
                cmd.Parameters.AddWithValue("@BrandMkeys", SqlDbType.NVarChar).Value = cat.BrandMkeys;
                cmd.Parameters.AddWithValue("@BrandMdesc", SqlDbType.NVarChar).Value = cat.BrandMdesc;
                cmd.Parameters.AddWithValue("@AddedBy", SqlDbType.NVarChar).Value = cat.AddedBy;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = cat.AddedOn;
                cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.NVarChar).Value = cat.AddedIp;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = "Active";
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "InsertProductSeo", ex.Message);
        }
        return result;
    }

    /// <summary>
    /// Update an specific category
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="cat">Category properties</param>
    /// <returns>No of rows executed</returns>
    public static int UpdateProductSEO(SqlConnection conGV, ProductSeo cat)
    {
        int result = 0;
        try
        {
            string query = "Update ProductSeo Set Pid=@Pid,PageTitle=@PageTitle,Mkeys=@Mkeys,Mdesc=@Mdesc,BrandPageTitle=@BrandPageTitle,BrandMkeys=@BrandMkeys,BrandMdesc=@BrandMdesc,AddedBy=@AddedBy,AddedOn=@AddedOn,AddedIp=@AddedIp,Status=@Status Where Id =@Id and Pid=@Pid ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = cat.Id;
                cmd.Parameters.AddWithValue("@Pid", SqlDbType.NVarChar).Value = cat.Pid;
                cmd.Parameters.AddWithValue("@PageTitle", SqlDbType.NVarChar).Value = cat.PageTitle;
                cmd.Parameters.AddWithValue("@Mkeys", SqlDbType.NVarChar).Value = cat.Mkeys;
                cmd.Parameters.AddWithValue("@Mdesc", SqlDbType.NVarChar).Value = cat.Mdesc;
                cmd.Parameters.AddWithValue("@BrandPageTitle", SqlDbType.NVarChar).Value = cat.BrandPageTitle;
                cmd.Parameters.AddWithValue("@BrandMkeys", SqlDbType.NVarChar).Value = cat.BrandMkeys;
                cmd.Parameters.AddWithValue("@BrandMdesc", SqlDbType.NVarChar).Value = cat.BrandMdesc;
                cmd.Parameters.AddWithValue("@AddedBy", SqlDbType.NVarChar).Value = cat.AddedBy;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = cat.AddedOn;
                cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.NVarChar).Value = cat.AddedIp;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = "Active";
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateProductPrices", ex.Message);
        }
        return result;
    }

    /// <summary>
    /// Delete a specific category (Update status as delete)
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="cat">Category properties</param>
    /// <returns>No of rows executed</returns>
    public static int DeleteProductSeo(SqlConnection conGV, ProductSeo cat)
    {
        int result = 0;

        try
        {
            string query = "Update ProductSeo Set Status=@Status, AddedOn=@AddedOn, AddedIp=@AddedIp,AddedBy=@AddedBy Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = cat.Id;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = "Deleted";
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = cat.AddedOn;
                cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.NVarChar).Value = cat.AddedIp;
                cmd.Parameters.AddWithValue("@AddedBy", SqlDbType.NVarChar).Value = cat.AddedBy;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteProductSeo", ex.Message);
        }
        return result;
    }
    #endregion
}