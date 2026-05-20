using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for ProductPrices
/// </summary>
public class ProductPrices
{
    public ProductPrices()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public int Id { get; set; }
    public string Pid { get; set; }
    public string ProductSize { get; set; }
    public string SizeDesc { get; set; }
    public string ActualPrice { get; set; }
    public string DiscountPrice { get; set; }
    public string AddedBy { get; set; }
    public DateTime AddedOn { get; set; }
    public string AddedIP { get; set; }
    public string Status { get; set; }
    

    #region Admin category region

    /// <summary>
    /// Get all  category from db 
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <returns>All list</returns>
    public static List<ProductPrices> GetAllProductPrices(SqlConnection conGV)
    {
        List<ProductPrices> categories = new List<ProductPrices>();
        try
        {
            string query = "Select *, (Select Top 1 UserName From CreateUser Where UserGuid=ProductPrices.AddedBy) as AddedBy1 from ProductPrices where Status='Active' Order by Id";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                categories = (from DataRow dr in dt.Rows
                              select new ProductPrices()
                              {
                                  Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                  Pid = Convert.ToString(dr["Pid"]),
                                  ProductSize = Convert.ToString(dr["ProductSize"]),
                                  SizeDesc = Convert.ToString(dr["SizeDesc"]),
                                  ActualPrice = Convert.ToString(dr["ActualPrice"]),
                                  DiscountPrice = Convert.ToString(dr["DiscountPrice"]),
                                  AddedBy = Convert.ToString(dr["AddedBy1"]),
                                  AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                  AddedIP = Convert.ToString(dr["AddedIP"]),
                                  Status = Convert.ToString(dr["Status"])
                              }).ToList();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProductPrices", ex.Message);
        }
        return categories;
    }

    public static List<ProductPrices> GetAllProductPricesWithProductId(SqlConnection conGV,string pid)
    {
        List<ProductPrices> categories = new List<ProductPrices>();
        try
        {
            string query = "Select *, (Select Top 1 UserName From CreateUser Where UserGuid=ProductPrices.AddedBy) as AddedBy1 from ProductPrices where Status='Active' and Pid=@pid Order by Id";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                cmd.Parameters.AddWithValue("@pid",SqlDbType.NVarChar).Value=pid;   
                DataTable dt = new DataTable();
                sda.Fill(dt);
                categories = (from DataRow dr in dt.Rows
                              select new ProductPrices()
                              {
                                  Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                  Pid = Convert.ToString(dr["Pid"]),
                                  ProductSize = Convert.ToString(dr["ProductSize"]),
                                  SizeDesc = Convert.ToString(dr["SizeDesc"]),
                                  ActualPrice = Convert.ToString(dr["ActualPrice"]),
                                  DiscountPrice = Convert.ToString(dr["DiscountPrice"]),
                                  AddedBy = Convert.ToString(dr["AddedBy1"]),
                                  AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                  AddedIP = Convert.ToString(dr["AddedIP"]),
                                  Status = Convert.ToString(dr["Status"])
                              }).ToList();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProductPrices", ex.Message);
        }
        return categories;
    }





    /// <summary>
    /// Insert an category to database
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="cat">Category properties</param>
    /// <returns>No of rows excuted</returns>
    public static int InsertProductPrices(SqlConnection conGV, ProductPrices cat)
    {
        int result = 0;

        try
        {
            string query = "Insert Into ProductPrices (Pid,ProductSize,SizeDesc,ActualPrice,DiscountPrice,AddedBy,AddedOn,AddedIp,Status) values(@Pid,@ProductSize,@SizeDesc,@ActualPrice,@DiscountPrice,@AddedBy,@AddedOn,@AddedIp,@Status)";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Pid", SqlDbType.NVarChar).Value = cat.Pid;
                cmd.Parameters.AddWithValue("@ProductSize", SqlDbType.NVarChar).Value = cat.ProductSize;
                cmd.Parameters.AddWithValue("@SizeDesc", SqlDbType.NVarChar).Value = cat.SizeDesc;
                cmd.Parameters.AddWithValue("@ActualPrice", SqlDbType.NVarChar).Value = cat.ActualPrice;
                cmd.Parameters.AddWithValue("@DiscountPrice", SqlDbType.NVarChar).Value = cat.DiscountPrice;
                cmd.Parameters.AddWithValue("@AddedBy", SqlDbType.NVarChar).Value = cat.AddedBy;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = cat.AddedOn;
                cmd.Parameters.AddWithValue("@AddedIP", SqlDbType.NVarChar).Value = cat.AddedIP;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = "Active";
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "InsertProductPrices", ex.Message);
        }
        return result;
    }

    /// <summary>
    /// Update an specific category
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="cat">Category properties</param>
    /// <returns>No of rows executed</returns>
    public static int UpdateProductPrices(SqlConnection conGV, ProductPrices cat)
    {
        int result = 0;
        try
        {
            string query = "Update ProductPrices Set ProductSize=@ProductSize,SizeDesc=@SizeDesc,ActualPrice=@ActualPrice,DiscountPrice=@DiscountPrice,AddedBy=@AddedBy,AddedOn=@AddedOn,AddedIp=@AddedIp,Status=@Status where Id=@Id";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = cat.Id; 
                cmd.Parameters.AddWithValue("@ProductSize", SqlDbType.NVarChar).Value = cat.ProductSize;
                cmd.Parameters.AddWithValue("@SizeDesc", SqlDbType.NVarChar).Value = cat.SizeDesc;
                cmd.Parameters.AddWithValue("@ActualPrice", SqlDbType.NVarChar).Value = cat.ActualPrice;
                cmd.Parameters.AddWithValue("@DiscountPrice", SqlDbType.NVarChar).Value = cat.DiscountPrice;
                cmd.Parameters.AddWithValue("@AddedBy", SqlDbType.NVarChar).Value = cat.AddedBy;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = cat.AddedOn;
                cmd.Parameters.AddWithValue("@AddedIP", SqlDbType.NVarChar).Value = cat.AddedIP;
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

    public static int ManageProductPrices(SqlConnection conGV, ProductPrices cat)
    {
        int result = 0;
        try
        {
            string query = "Update ProductPrices Set ActualPrice=@ActualPrice,DiscountPrice=@DiscountPrice,AddedBy=@AddedBy,AddedOn=@AddedOn,AddedIp=@AddedIp where Id=@Id";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = cat.Id; 
                cmd.Parameters.AddWithValue("@ActualPrice", SqlDbType.NVarChar).Value = cat.ActualPrice;
                cmd.Parameters.AddWithValue("@DiscountPrice", SqlDbType.NVarChar).Value = cat.DiscountPrice;
                cmd.Parameters.AddWithValue("@AddedBy", SqlDbType.NVarChar).Value = cat.AddedBy;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = cat.AddedOn;
                cmd.Parameters.AddWithValue("@AddedIP", SqlDbType.NVarChar).Value = cat.AddedIP; 
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "ManageProductPrices", ex.Message);
        }
        return result;
    }

    /// <summary>
    /// Delete a specific category (Update status as delete)
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="cat">Category properties</param>
    /// <returns>No of rows executed</returns>
    public static int DeleteProductPrices(SqlConnection conGV, ProductPrices cat)
    {
        int result = 0;

        try
        {
            string query = "Update ProductPrices Set Status=@Status, AddedOn=@AddedOn, AddedIP=@AddedIP,AddedBy=@AddedBy Where Id=@Id ";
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
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteProductPrices", ex.Message);
        }
        return result;
    }
    #endregion
}