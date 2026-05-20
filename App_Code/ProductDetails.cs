using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for ProductDetails
/// </summary>
public class ProductDetails
{
    public ProductDetails()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    public int Id { get; set; }
    public string ProductGuid { get; set; }
    public string Category { get; set; }
    public string SubCategory { get; set; }
    public string Brand { get; set; }
    public string DeliveredBy { get; set; }
    public string ProductName { get; set; }
    public string ProductUrl { get; set; }
    public string ProductTags { get; set; }
    public string ProductShortDesc { get; set; }
    public string ImageTitle { get; set; }
    public string AltTags { get; set; }
    public string PageTitle { get; set; }
    public string MetaKeys { get; set; }
    public string MetaDesc { get; set; }
    public string BrandPageTitle { get; set; }
    public string BrandMetaKeys { get; set; }
    public string BrandMetaDesc { get; set; }
    public string InStock { get; set; }
    public string BestSelling { get; set; }
    public string HighlyRecomended { get; set; }
    public string HowToUse { get; set; }
    public string FullDesc { get; set; }
    public string SmallImage { get; set; }
    public string HOverImage { get; set; }
    public string AlternativeProduct { get; set; }
    public string DiscountPrice { get; set; }
    public string BrandOrder { get; set; }
    public string CategoryOrder { get; set; }
    public string TagOrder { get; set; }
    public string SubCategoryOrder { get; set; }
    public string ProductId { get; set; }
    public string Category_Id { get; set; }
    public string Sub_CatId { get; set; }
    public string HairConcern { get; set; }
    public string SkinConcern { get; set; }
    public string HomeTags { get; set; }
    public string Quality { get; set; }
    public string UseIns { get; set; }
    public string Facts { get; set; }
    public string Specification { get; set; }
    public string AddedBy { get; set; }
    public DateTime AddedOn { get; set; }
    public string AddedIp { get; set; }
    public string Status { get; set; }
    public string SellerGuid { get; set; }
    public string IsFeatured { get; set; }
    public static List<ProductDetails> GetAllProducts(SqlConnection conGV)
    {
        List<ProductDetails> productDetails = new List<ProductDetails>();
        try
        {
            string query = "Select *,(Select Top 1 UserName From CreateUser Where UserGuid=ProductDetails.AddedBy) as AddedBy1,(Select Top 1 DiscountPrice From ProductPrices Where Pid=try_convert(nvarchar,ProductDetails.Id)) as discount from ProductDetails where Status!='Deleted'  Order by  Id desc";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                productDetails = (from DataRow dr in dt.Rows
                                  select new ProductDetails()
                                  {
                                      Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                      Category = Convert.ToString(dr["Category"]),
                                      SubCategory = Convert.ToString(dr["SubCategory"]),
                                      Brand = Convert.ToString(dr["Brand"]),
                                      DeliveredBy = Convert.ToString(dr["DeliveredBy"]),
                                      SellerGuid = Convert.ToString(dr["SellerGuid"]),
                                      ProductName = Convert.ToString(dr["ProductName"]),
                                      ProductUrl = Convert.ToString(dr["ProductUrl"]),
                                      ProductTags = Convert.ToString(dr["ProductTags"]),
                                      ProductShortDesc = Convert.ToString(dr["ProductShortDesc"]),
                                      ImageTitle = Convert.ToString(dr["ImageTitle"]),
                                      AltTags = Convert.ToString(dr["AltTags"]),
                                      PageTitle = Convert.ToString(dr["PageTitle"]),
                                      MetaKeys = Convert.ToString(dr["MetaKeys"]),
                                      MetaDesc = Convert.ToString(dr["MetaDesc"]),
                                      BrandPageTitle = Convert.ToString(dr["BrandPageTitle"]),
                                      BrandMetaKeys = Convert.ToString(dr["BrandMetaKeys"]),
                                      BrandMetaDesc = Convert.ToString(dr["BrandMetaDesc"]),
                                      InStock = Convert.ToString(dr["InStock"]),
                                      BestSelling = Convert.ToString(dr["BestSelling"]),
                                      HighlyRecomended = Convert.ToString(dr["HighlyRecomended"]),
                                      HowToUse = Convert.ToString(dr["HowToUse"]),
                                      FullDesc = Convert.ToString(dr["FullDesc"]),
                                      SmallImage = Convert.ToString(dr["SmallImage"]),
                                      HOverImage = Convert.ToString(dr["HOverImage"]),
                                      BrandOrder = Convert.ToString(dr["BrandOrder"]),
                                      CategoryOrder = Convert.ToString(dr["CategoryOrder"]),
                                      SubCategoryOrder = Convert.ToString(dr["SubCategoryOrder"]),
                                      TagOrder = Convert.ToString(dr["TagOrder"]),
                                      DiscountPrice = Convert.ToString(dr["discount"]),
                                      AddedBy = Convert.ToString(dr["AddedBy1"]),
                                      AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                      AddedIp = Convert.ToString(dr["AddedIp"]),
                                      AlternativeProduct = Convert.ToString(dr["AlternativeProduct"]),
                                      Status = Convert.ToString(dr["Status"]),
                                      ProductId = Convert.ToString(dr["ProductId"]),
                                      Category_Id = Convert.ToString(dr["Category_Id"]),
                                      Sub_CatId = Convert.ToString(dr["Sub_CatId"]),
                                      HairConcern = Convert.ToString(dr["HairConcern"]),
                                      SkinConcern = Convert.ToString(dr["SkinConcern"]),
                                      HomeTags = Convert.ToString(dr["HomeTags"]),
                                      Quality = Convert.ToString(dr["Quality"]),
                                      UseIns = Convert.ToString(dr["UseIns"]),
                                      Facts = Convert.ToString(dr["Facts"]),
                                      Specification = Convert.ToString(dr["Specification"]),
                                      IsFeatured = Convert.ToString(dr["IsFeatured"])

                                  }).ToList();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProductDetails", ex.Message);
        }
        return productDetails;
    }
    public static List<ProductDetails> GetAllProductUrls(SqlConnection conGV)
    {
        List<ProductDetails> productDetails = new List<ProductDetails>();
        try
        {
            string query = "Select ProductUrl from ProductDetails where Status!='Deleted' Order by  Id desc";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                productDetails = (from DataRow dr in dt.Rows
                                  select new ProductDetails()
                                  {
                                      ProductUrl = Convert.ToString(dr["ProductUrl"])
                                  }).ToList();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProductDetails", ex.Message);
        }
        return productDetails;
    }
    public static DataTable GetAllProductsDataTable(SqlConnection conGV)
    {
        DataTable productDetails = new DataTable();
        try
        {
            string query = "Select *,(Select Top 1 UserName From CreateUser Where UserGuid=ProductDetails.AddedBy) UpdatedBy1,(select Top 1  DiscountPrice from ProductPrices Where Pid=ProductDetails.Id order by DiscountPrice) as Price from ProductDetails where Status!='Deleted'";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                productDetails = dt;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProducts", ex.Message);
        }
        return productDetails;
    }

    public static List<ProductDetails> GetAllProductsubcatorder(SqlConnection conGV)
    {
        List<ProductDetails> productDetails = new List<ProductDetails>();
        try
        {
            string query = "Select *,(Select Top 1 UserName From CreateUser Where UserGuid=ProductDetails.AddedBy) as AddedBy1,(Select Top 1 DiscountPrice From ProductPrices Where Pid=try_convert(nvarchar,ProductDetails.Id)) as discount from ProductDetails where Status!='Deleted'  Order by InStock desc,SubCategoryOrder  ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                productDetails = (from DataRow dr in dt.Rows
                                  select new ProductDetails()
                                  {
                                      Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                      Category = Convert.ToString(dr["Category"]),
                                      SubCategory = Convert.ToString(dr["SubCategory"]),
                                      Brand = Convert.ToString(dr["Brand"]),
                                      DeliveredBy = Convert.ToString(dr["DeliveredBy"]),
                                      SellerGuid = Convert.ToString(dr["SellerGuid"]),
                                      ProductName = Convert.ToString(dr["ProductName"]),
                                      ProductUrl = Convert.ToString(dr["ProductUrl"]),
                                      ProductTags = Convert.ToString(dr["ProductTags"]),
                                      ProductShortDesc = Convert.ToString(dr["ProductShortDesc"]),
                                      ImageTitle = Convert.ToString(dr["ImageTitle"]),
                                      AltTags = Convert.ToString(dr["AltTags"]),
                                      PageTitle = Convert.ToString(dr["PageTitle"]),
                                      MetaKeys = Convert.ToString(dr["MetaKeys"]),
                                      MetaDesc = Convert.ToString(dr["MetaDesc"]),
                                      BrandPageTitle = Convert.ToString(dr["BrandPageTitle"]),
                                      BrandMetaKeys = Convert.ToString(dr["BrandMetaKeys"]),
                                      BrandMetaDesc = Convert.ToString(dr["BrandMetaDesc"]),
                                      InStock = Convert.ToString(dr["InStock"]),
                                      BestSelling = Convert.ToString(dr["BestSelling"]),
                                      HighlyRecomended = Convert.ToString(dr["HighlyRecomended"]),
                                      HowToUse = Convert.ToString(dr["HowToUse"]),
                                      FullDesc = Convert.ToString(dr["FullDesc"]),
                                      SmallImage = Convert.ToString(dr["SmallImage"]),
                                      HOverImage = Convert.ToString(dr["HOverImage"]),
                                      BrandOrder = Convert.ToString(dr["BrandOrder"]),
                                      CategoryOrder = Convert.ToString(dr["CategoryOrder"]),
                                      SubCategoryOrder = Convert.ToString(dr["SubCategoryOrder"]),
                                      TagOrder = Convert.ToString(dr["TagOrder"]),
                                      DiscountPrice = Convert.ToString(dr["discount"]),
                                      AddedBy = Convert.ToString(dr["AddedBy1"]),
                                      AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                      AddedIp = Convert.ToString(dr["AddedIp"]),
                                      AlternativeProduct = Convert.ToString(dr["AlternativeProduct"]),
                                      Status = Convert.ToString(dr["Status"]),
                                      ProductId = Convert.ToString(dr["ProductId"]),
                                      Category_Id = Convert.ToString(dr["Category_Id"]),
                                      Sub_CatId = Convert.ToString(dr["Sub_CatId"]),
                                      HairConcern = Convert.ToString(dr["HairConcern"]),
                                      SkinConcern = Convert.ToString(dr["SkinConcern"]),
                                      HomeTags = Convert.ToString(dr["HomeTags"]),
                                      Quality = Convert.ToString(dr["Quality"]),
                                      UseIns = Convert.ToString(dr["UseIns"]),
                                      Facts = Convert.ToString(dr["Facts"]),
                                      Specification = Convert.ToString(dr["Specification"])
                                  }).ToList();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProductsubcatorder", ex.Message);
        }
        return productDetails;
    }
    public static List<ProductDetails> GetAllProductsById(SqlConnection conGV, string id)
    {
        List<ProductDetails> productDetails = new List<ProductDetails>();
        try
        {
            string query = "Select *,(Select Top 1 UserName From CreateUser Where UserGuid=ProductDetails.AddedBy) as AddedBy1,(Select Top 1 DiscountPrice From ProductPrices Where Pid=try_convert(nvarchar,ProductDetails.Id)) as discount from ProductDetails where Status!='Deleted' and Id=@Id Order by Id desc";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = id;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                productDetails = (from DataRow dr in dt.Rows
                                  select new ProductDetails()
                                  {
                                      Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                      Category = Convert.ToString(dr["Category"]),
                                      SubCategory = Convert.ToString(dr["SubCategory"]),
                                      Brand = Convert.ToString(dr["Brand"]),
                                      DeliveredBy = Convert.ToString(dr["DeliveredBy"]),
                                      SellerGuid = Convert.ToString(dr["SellerGuid"]),
                                      ProductName = Convert.ToString(dr["ProductName"]),
                                      ProductUrl = Convert.ToString(dr["ProductUrl"]),
                                      ProductTags = Convert.ToString(dr["ProductTags"]),
                                      ProductShortDesc = Convert.ToString(dr["ProductShortDesc"]),
                                      ImageTitle = Convert.ToString(dr["ImageTitle"]),
                                      AltTags = Convert.ToString(dr["AltTags"]),
                                      PageTitle = Convert.ToString(dr["PageTitle"]),
                                      MetaKeys = Convert.ToString(dr["MetaKeys"]),
                                      MetaDesc = Convert.ToString(dr["MetaDesc"]),
                                      BrandPageTitle = Convert.ToString(dr["BrandPageTitle"]),
                                      BrandMetaKeys = Convert.ToString(dr["BrandMetaKeys"]),
                                      BrandMetaDesc = Convert.ToString(dr["BrandMetaDesc"]),
                                      InStock = Convert.ToString(dr["InStock"]),
                                      BestSelling = Convert.ToString(dr["BestSelling"]),
                                      HighlyRecomended = Convert.ToString(dr["HighlyRecomended"]),
                                      HowToUse = Convert.ToString(dr["HowToUse"]),
                                      FullDesc = Convert.ToString(dr["FullDesc"]),
                                      SmallImage = Convert.ToString(dr["SmallImage"]),
                                      HOverImage = Convert.ToString(dr["HOverImage"]),
                                      BrandOrder = Convert.ToString(dr["BrandOrder"]),
                                      CategoryOrder = Convert.ToString(dr["CategoryOrder"]),
                                      TagOrder = Convert.ToString(dr["TagOrder"]),
                                      DiscountPrice = Convert.ToString(dr["discount"]),
                                      AddedBy = Convert.ToString(dr["AddedBy1"]),
                                      AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                      AddedIp = Convert.ToString(dr["AddedIp"]),
                                      AlternativeProduct = Convert.ToString(dr["AlternativeProduct"]),
                                      Status = Convert.ToString(dr["Status"]),
                                      ProductId = Convert.ToString(dr["ProductId"]),
                                      Category_Id = Convert.ToString(dr["Category_Id"]),
                                      Sub_CatId = Convert.ToString(dr["Sub_CatId"]),
                                      HairConcern = Convert.ToString(dr["HairConcern"]),
                                      SkinConcern = Convert.ToString(dr["SkinConcern"]),
                                      HomeTags = Convert.ToString(dr["HomeTags"]),
                                      Quality = Convert.ToString(dr["Quality"]),
                                      UseIns = Convert.ToString(dr["UseIns"]),
                                      Facts = Convert.ToString(dr["Facts"]),
                                      Specification = Convert.ToString(dr["Specification"])
                                  }).ToList();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProductDetails", ex.Message);
        }
        return productDetails;
    }
    public static List<ProductDetails> GetAllProductsBySeller(SqlConnection conGV, string seller)
    {
        List<ProductDetails> productDetails = new List<ProductDetails>();
        try
        {
            string query = "Select *,(Select Top 1 UserName From CreateUser Where UserGuid=ProductDetails.AddedBy) as AddedBy1,(Select Top 1 DiscountPrice From ProductPrices Where Pid=try_convert(nvarchar,ProductDetails.Id)) as discount from ProductDetails where Status!='Deleted' and SellerGuid=@SellerGuid Order by Id desc";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@SellerGuid", SqlDbType.NVarChar).Value = seller;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                productDetails = (from DataRow dr in dt.Rows
                                  select new ProductDetails()
                                  {
                                      Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                      Category = Convert.ToString(dr["Category"]),
                                      SubCategory = Convert.ToString(dr["SubCategory"]),
                                      Brand = Convert.ToString(dr["Brand"]),
                                      DeliveredBy = Convert.ToString(dr["DeliveredBy"]),
                                      SellerGuid = Convert.ToString(dr["SellerGuid"]),
                                      ProductName = Convert.ToString(dr["ProductName"]),
                                      ProductUrl = Convert.ToString(dr["ProductUrl"]),
                                      ProductTags = Convert.ToString(dr["ProductTags"]),
                                      ProductShortDesc = Convert.ToString(dr["ProductShortDesc"]),
                                      ImageTitle = Convert.ToString(dr["ImageTitle"]),
                                      AltTags = Convert.ToString(dr["AltTags"]),
                                      PageTitle = Convert.ToString(dr["PageTitle"]),
                                      MetaKeys = Convert.ToString(dr["MetaKeys"]),
                                      MetaDesc = Convert.ToString(dr["MetaDesc"]),
                                      BrandPageTitle = Convert.ToString(dr["BrandPageTitle"]),
                                      BrandMetaKeys = Convert.ToString(dr["BrandMetaKeys"]),
                                      BrandMetaDesc = Convert.ToString(dr["BrandMetaDesc"]),
                                      InStock = Convert.ToString(dr["InStock"]),
                                      BestSelling = Convert.ToString(dr["BestSelling"]),
                                      HighlyRecomended = Convert.ToString(dr["HighlyRecomended"]),
                                      HowToUse = Convert.ToString(dr["HowToUse"]),
                                      FullDesc = Convert.ToString(dr["FullDesc"]),
                                      SmallImage = Convert.ToString(dr["SmallImage"]),
                                      HOverImage = Convert.ToString(dr["HOverImage"]),
                                      BrandOrder = Convert.ToString(dr["BrandOrder"]),
                                      CategoryOrder = Convert.ToString(dr["CategoryOrder"]),
                                      TagOrder = Convert.ToString(dr["TagOrder"]),
                                      DiscountPrice = Convert.ToString(dr["discount"]),
                                      AddedBy = Convert.ToString(dr["AddedBy1"]),
                                      AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                      AddedIp = Convert.ToString(dr["AddedIp"]),
                                      AlternativeProduct = Convert.ToString(dr["AlternativeProduct"]),
                                      Status = Convert.ToString(dr["Status"]),
                                      ProductId = Convert.ToString(dr["ProductId"]),
                                      Category_Id = Convert.ToString(dr["Category_Id"]),
                                      Sub_CatId = Convert.ToString(dr["Sub_CatId"]),
                                      HairConcern = Convert.ToString(dr["HairConcern"]),
                                      SkinConcern = Convert.ToString(dr["SkinConcern"]),
                                      HomeTags = Convert.ToString(dr["HomeTags"]),
                                      Quality = Convert.ToString(dr["Quality"]),
                                      UseIns = Convert.ToString(dr["UseIns"]),
                                      Facts = Convert.ToString(dr["Facts"]),
                                      Specification = Convert.ToString(dr["Specification"])
                                  }).ToList();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProductDetails", ex.Message);
        }
        return productDetails;
    }
    public static List<ProductDetails> GetAllProductsBySellerPorductId(SqlConnection conGV, string seller, string id)
    {
        List<ProductDetails> productDetails = new List<ProductDetails>();
        try
        {
            string query = "Select *,(Select Top 1 UserName From CreateUser Where UserGuid=ProductDetails.AddedBy) as AddedBy1,(Select Top 1 DiscountPrice From ProductPrices Where Pid=try_convert(nvarchar,ProductDetails.Id)) as discount from ProductDetails where Status!='Deleted' and Id=@Id and SellerGuid=@SellerGuid Order by Id desc";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@SellerGuid", SqlDbType.NVarChar).Value = seller;
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = id;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                productDetails = (from DataRow dr in dt.Rows
                                  select new ProductDetails()
                                  {
                                      Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                      Category = Convert.ToString(dr["Category"]),
                                      SubCategory = Convert.ToString(dr["SubCategory"]),
                                      Brand = Convert.ToString(dr["Brand"]),
                                      DeliveredBy = Convert.ToString(dr["DeliveredBy"]),
                                      SellerGuid = Convert.ToString(dr["SellerGuid"]),
                                      ProductName = Convert.ToString(dr["ProductName"]),
                                      ProductUrl = Convert.ToString(dr["ProductUrl"]),
                                      ProductTags = Convert.ToString(dr["ProductTags"]),
                                      ProductShortDesc = Convert.ToString(dr["ProductShortDesc"]),
                                      ImageTitle = Convert.ToString(dr["ImageTitle"]),
                                      AltTags = Convert.ToString(dr["AltTags"]),
                                      PageTitle = Convert.ToString(dr["PageTitle"]),
                                      MetaKeys = Convert.ToString(dr["MetaKeys"]),
                                      MetaDesc = Convert.ToString(dr["MetaDesc"]),
                                      BrandPageTitle = Convert.ToString(dr["BrandPageTitle"]),
                                      BrandMetaKeys = Convert.ToString(dr["BrandMetaKeys"]),
                                      BrandMetaDesc = Convert.ToString(dr["BrandMetaDesc"]),
                                      InStock = Convert.ToString(dr["InStock"]),
                                      BestSelling = Convert.ToString(dr["BestSelling"]),
                                      HighlyRecomended = Convert.ToString(dr["HighlyRecomended"]),
                                      HowToUse = Convert.ToString(dr["HowToUse"]),
                                      FullDesc = Convert.ToString(dr["FullDesc"]),
                                      SmallImage = Convert.ToString(dr["SmallImage"]),
                                      HOverImage = Convert.ToString(dr["HOverImage"]),
                                      BrandOrder = Convert.ToString(dr["BrandOrder"]),
                                      CategoryOrder = Convert.ToString(dr["CategoryOrder"]),
                                      TagOrder = Convert.ToString(dr["TagOrder"]),
                                      DiscountPrice = Convert.ToString(dr["discount"]),
                                      AddedBy = Convert.ToString(dr["AddedBy1"]),
                                      AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                      AddedIp = Convert.ToString(dr["AddedIp"]),
                                      AlternativeProduct = Convert.ToString(dr["AlternativeProduct"]),
                                      Status = Convert.ToString(dr["Status"]),
                                      ProductId = Convert.ToString(dr["ProductId"]),
                                      Category_Id = Convert.ToString(dr["Category_Id"]),
                                      Sub_CatId = Convert.ToString(dr["Sub_CatId"]),
                                      HairConcern = Convert.ToString(dr["HairConcern"]),
                                      SkinConcern = Convert.ToString(dr["SkinConcern"]),
                                      HomeTags = Convert.ToString(dr["HomeTags"]),
                                      Quality = Convert.ToString(dr["Quality"]),
                                      UseIns = Convert.ToString(dr["UseIns"]),
                                      Facts = Convert.ToString(dr["Facts"]),
                                      Specification = Convert.ToString(dr["Specification"])
                                  }).ToList();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProductDetails", ex.Message);
        }
        return productDetails;
    }
    public static List<ProductDetails> GetProductByName_Url_Id(SqlConnection conGV, string n_u_i)
    {
        List<ProductDetails> productDetails = new List<ProductDetails>();
        try
        {
            decimal ids = 0;
            decimal.TryParse(n_u_i, out ids);

            string query = "Select *,(Select Top 1 UserName From CreateUser Where UserGuid=ProductDetails.AddedBy) as AddedBy1,(Select Top 1 DiscountPrice From ProductPrices Where Pid=ProductDetails.Id) as discount from ProductDetails where Status!='Deleted' and (ProductUrl=@ProductUrl or ProductName=@ProductName or Id=@Id) Order by Id desc";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = ids;
                cmd.Parameters.AddWithValue("@ProductName", SqlDbType.NVarChar).Value = ids;
                cmd.Parameters.AddWithValue("@ProductUrl", SqlDbType.NVarChar).Value = ids;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                productDetails = (from DataRow dr in dt.Rows
                                  select new ProductDetails()
                                  {
                                      Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                      Category = Convert.ToString(dr["Category"]),
                                      SubCategory = Convert.ToString(dr["SubCategory"]),
                                      SellerGuid = Convert.ToString(dr["SellerGuid"]),
                                      Brand = Convert.ToString(dr["Brand"]),
                                      DeliveredBy = Convert.ToString(dr["DeliveredBy"]),
                                      ProductName = Convert.ToString(dr["ProductName"]),
                                      ProductUrl = Convert.ToString(dr["ProductUrl"]),
                                      ProductTags = Convert.ToString(dr["ProductTags"]),
                                      ProductShortDesc = Convert.ToString(dr["ProductShortDesc"]),
                                      ImageTitle = Convert.ToString(dr["ImageTitle"]),
                                      AltTags = Convert.ToString(dr["AltTags"]),
                                      PageTitle = Convert.ToString(dr["PageTitle"]),
                                      MetaKeys = Convert.ToString(dr["MetaKeys"]),
                                      MetaDesc = Convert.ToString(dr["MetaDesc"]),
                                      BrandPageTitle = Convert.ToString(dr["BrandPageTitle"]),
                                      BrandMetaKeys = Convert.ToString(dr["BrandMetaKeys"]),
                                      BrandMetaDesc = Convert.ToString(dr["BrandMetaDesc"]),
                                      InStock = Convert.ToString(dr["InStock"]),
                                      BestSelling = Convert.ToString(dr["BestSelling"]),
                                      HighlyRecomended = Convert.ToString(dr["HighlyRecomended"]),
                                      HowToUse = Convert.ToString(dr["HowToUse"]),
                                      FullDesc = Convert.ToString(dr["FullDesc"]),
                                      SmallImage = Convert.ToString(dr["SmallImage"]),
                                      HOverImage = Convert.ToString(dr["HOverImage"]),
                                      BrandOrder = Convert.ToString(dr["BrandOrder"]),
                                      CategoryOrder = Convert.ToString(dr["CategoryOrder"]),
                                      TagOrder = Convert.ToString(dr["TagOrder"]),
                                      DiscountPrice = Convert.ToString(dr["discount"]),
                                      AddedBy = Convert.ToString(dr["AddedBy1"]),
                                      AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                      AddedIp = Convert.ToString(dr["AddedIp"]),
                                      AlternativeProduct = Convert.ToString(dr["AlternativeProduct"]),
                                      Status = Convert.ToString(dr["Status"]),
                                      ProductId = Convert.ToString(dr["ProductId"]),
                                      Category_Id = Convert.ToString(dr["Category_Id"]),
                                      Sub_CatId = Convert.ToString(dr["Sub_CatId"]),
                                      HairConcern = Convert.ToString(dr["HairConcern"]),
                                      SkinConcern = Convert.ToString(dr["SkinConcern"]),
                                      HomeTags = Convert.ToString(dr["HomeTags"]),
                                      Quality = Convert.ToString(dr["Quality"]),
                                      UseIns = Convert.ToString(dr["UseIns"]),
                                      Facts = Convert.ToString(dr["Facts"]),
                                      Specification = Convert.ToString(dr["Specification"])
                                  }).ToList();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProductDetails", ex.Message);
        }
        return productDetails;
    }
    public static int FeatureOrUnFeatureProduct(SqlConnection conGV, ProductDetails product)
    {
        int result = 0;

        try
        {
            string query = "UPDATE ProductDetails SET IsFeatured=@IsFeatured, AddedOn=@AddedOn, AddedIp=@AddedIp, AddedBy=@AddedBy WHERE Id=@Id";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = product.Id;
                cmd.Parameters.AddWithValue("@IsFeatured", SqlDbType.NVarChar).Value = product.IsFeatured;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = product.AddedOn;
                cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.NVarChar).Value = product.AddedIp;
                cmd.Parameters.AddWithValue("@AddedBy", SqlDbType.NVarChar).Value = product.AddedBy;

                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "FeatureOrUnFeatureProduct", ex.Message);
        }

        return result;
    }

    public static int PublishOrUnPublishProduct(SqlConnection conGV, ProductDetails course)
    {
        int result = 0;

        try
        {
            string query = "Update ProductDetails Set Status=@Status, AddedOn=@AddedOn, AddedIp=@AddedIp,AddedBy=@AddedBy Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = course.Id;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = course.Status;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = course.AddedOn;
                cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.NVarChar).Value = course.AddedIp;
                cmd.Parameters.AddWithValue("@AddedBy", SqlDbType.NVarChar).Value = course.AddedBy;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "PublishOrUnPublishCourse", ex.Message);
        }
        return result;
    }

    public static int ProductStockUpdate(SqlConnection conGV, ProductDetails pro)
    {
        int result = 0;

        try
        {
            string query = "Update ProductDetails Set InStock=@InStock, AddedOn=@AddedOn, AddedIp=@AddedIp,AddedBy=@AddedBy Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = pro.Id;
                cmd.Parameters.AddWithValue("@InStock", SqlDbType.NVarChar).Value = pro.InStock;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = pro.AddedOn;
                cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.NVarChar).Value = pro.AddedIp;
                cmd.Parameters.AddWithValue("@AddedBy", SqlDbType.NVarChar).Value = pro.AddedBy;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "PublishOrUnPublishCourse", ex.Message);
        }
        return result;
    }
    public static int InsertProductDetails(SqlConnection conGV, ProductDetails cat)
    {
        int result = 0;
        try
        {
            string query = "Insert Into ProductDetails (SellerGuid,ProductId,ProductGuid,Category,SubCategory,Brand,DeliveredBy,ProductName,ProductUrl,ProductTags,ProductShortDesc,ImageTitle,AltTags,PageTitle,MetaKeys,MetaDesc,BrandPageTitle,BrandMetaKeys,BrandMetaDesc,InStock,BestSelling,HighlyRecomended,HowToUse,FullDesc,SmallImage,HOverImage,AddedBy,AddedOn,AddedIp,Status,AlternativeProduct,BrandOrder,CategoryOrder,TagOrder,SubCategoryOrder,Category_Id,Sub_CatId,HairConcern,SkinConcern,HomeTags,Quality,UseIns,Facts,Specification) values(@SellerGuid,@ProductId,@ProductGuid,@Category,@SubCategory,@Brand,@DeliveredBy,@ProductName,@ProductUrl,@ProductTags,@ProductShortDesc,@ImageTitle,@AltTags,@PageTitle,@MetaKeys,@MetaDesc,@BrandPageTitle,@BrandMetaKeys,@BrandMetaDesc,@InStock,@BestSelling,@HighlyRecomended,@HowToUse,@FullDesc,@SmallImage,@HOverImage,@AddedBy,@AddedOn,@AddedIp,@Status,@AlternativeProduct,@BrandOrder,@CategoryOrder,@TagOrder,@SubCategoryOrder,@Category_Id,@Sub_CatId,@HairConcern,@SkinConcern,@HomeTags,@Quality,@UseIns,@Facts,@Specification)";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@SellerGuid", SqlDbType.VarChar).Value = cat.SellerGuid;
                cmd.Parameters.AddWithValue("@ProductId", SqlDbType.VarChar).Value = cat.ProductId;
                cmd.Parameters.AddWithValue("@ProductGuid", SqlDbType.NVarChar).Value = cat.ProductGuid;
                cmd.Parameters.AddWithValue("@Category", SqlDbType.NVarChar).Value = cat.Category;
                cmd.Parameters.AddWithValue("@SubCategory", SqlDbType.NVarChar).Value = cat.SubCategory;
                cmd.Parameters.AddWithValue("@Brand", SqlDbType.NVarChar).Value = cat.Brand;
                cmd.Parameters.AddWithValue("@DeliveredBy", SqlDbType.NVarChar).Value = cat.DeliveredBy;
                cmd.Parameters.AddWithValue("@ProductName", SqlDbType.NVarChar).Value = cat.ProductName;
                cmd.Parameters.AddWithValue("@ProductUrl", SqlDbType.NVarChar).Value = cat.ProductUrl;
                cmd.Parameters.AddWithValue("@ProductTags", SqlDbType.NVarChar).Value = cat.ProductTags;
                cmd.Parameters.AddWithValue("@ProductShortDesc", SqlDbType.NVarChar).Value = cat.ProductShortDesc;
                cmd.Parameters.AddWithValue("@ImageTitle", SqlDbType.NVarChar).Value = cat.ImageTitle;
                cmd.Parameters.AddWithValue("@AltTags", SqlDbType.NVarChar).Value = cat.AltTags;
                cmd.Parameters.AddWithValue("@PageTitle", SqlDbType.NVarChar).Value = cat.PageTitle;
                cmd.Parameters.AddWithValue("@MetaKeys", SqlDbType.NVarChar).Value = cat.MetaKeys;
                cmd.Parameters.AddWithValue("@MetaDesc", SqlDbType.NVarChar).Value = cat.MetaDesc;
                cmd.Parameters.AddWithValue("@BrandPageTitle", SqlDbType.NVarChar).Value = cat.BrandPageTitle;
                cmd.Parameters.AddWithValue("@BrandMetaKeys", SqlDbType.NVarChar).Value = cat.BrandMetaKeys;
                cmd.Parameters.AddWithValue("@BrandMetaDesc", SqlDbType.NVarChar).Value = cat.BrandMetaDesc;
                cmd.Parameters.AddWithValue("@InStock", SqlDbType.NVarChar).Value = cat.InStock;
                cmd.Parameters.AddWithValue("@BestSelling", SqlDbType.NVarChar).Value = cat.BestSelling;
                cmd.Parameters.AddWithValue("@HighlyRecomended", SqlDbType.NVarChar).Value = cat.HighlyRecomended;
                cmd.Parameters.AddWithValue("@HowToUse", SqlDbType.NVarChar).Value = cat.HowToUse;
                cmd.Parameters.AddWithValue("@FullDesc", SqlDbType.NVarChar).Value = cat.FullDesc;
                cmd.Parameters.AddWithValue("@SmallImage", SqlDbType.NVarChar).Value = cat.SmallImage;
                cmd.Parameters.AddWithValue("@HOverImage", SqlDbType.NVarChar).Value = cat.HOverImage;
                cmd.Parameters.AddWithValue("@BrandOrder", SqlDbType.NVarChar).Value = cat.BrandOrder;
                cmd.Parameters.AddWithValue("@CategoryOrder", SqlDbType.NVarChar).Value = cat.CategoryOrder;
                cmd.Parameters.AddWithValue("@TagOrder", SqlDbType.NVarChar).Value = cat.TagOrder;
                cmd.Parameters.AddWithValue("@SubCategoryOrder", SqlDbType.NVarChar).Value = cat.SubCategoryOrder;
                cmd.Parameters.AddWithValue("@AddedBy", SqlDbType.NVarChar).Value = cat.AddedBy;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = cat.AddedOn;
                cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.NVarChar).Value = cat.AddedIp;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = "Active";
                cmd.Parameters.AddWithValue("@AlternativeProduct", SqlDbType.NVarChar).Value = "";
                cmd.Parameters.AddWithValue("@Category_Id", SqlDbType.NVarChar).Value = cat.Category_Id;
                cmd.Parameters.AddWithValue("@Sub_CatId", SqlDbType.NVarChar).Value = cat.Sub_CatId;
                cmd.Parameters.AddWithValue("@HairConcern", SqlDbType.NVarChar).Value = "";
                cmd.Parameters.AddWithValue("@SkinConcern", SqlDbType.NVarChar).Value = "";
                cmd.Parameters.AddWithValue("@HomeTags", SqlDbType.NVarChar).Value = "";
                cmd.Parameters.AddWithValue("@Quality", SqlDbType.NVarChar).Value = "";
                cmd.Parameters.AddWithValue("@UseIns", SqlDbType.NVarChar).Value = "";
                cmd.Parameters.AddWithValue("@Facts", SqlDbType.NVarChar).Value = "";
                cmd.Parameters.AddWithValue("@Specification", SqlDbType.NVarChar).Value = "";
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "InsertProductDetails", ex.Message);
        }
        return result;
    }
    public static int UpdateProductSeoDetails(SqlConnection conGV, ProductDetails cat)
    {
        int result = 0;
        try
        {
            string query = "Update ProductDetails Set  PageTitle=@PageTitle,MetaKeys=@MetaKeys,MetaDesc=@MetaDesc,BrandPageTitle=@BrandPageTitle,BrandMetaKeys=@BrandMetaKeys,BrandMetaDesc=@BrandMetaDesc,AddedBy=@AddedBy,AddedOn=@AddedOn,AddedIp=@AddedIp,Status=@Status Where Id =@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = cat.Id;
                cmd.Parameters.AddWithValue("@PageTitle", SqlDbType.NVarChar).Value = cat.PageTitle;
                cmd.Parameters.AddWithValue("@MetaKeys", SqlDbType.NVarChar).Value = cat.MetaKeys;
                cmd.Parameters.AddWithValue("@MetaDesc", SqlDbType.NVarChar).Value = cat.MetaDesc;
                cmd.Parameters.AddWithValue("@BrandPageTitle", SqlDbType.NVarChar).Value = cat.BrandPageTitle;
                cmd.Parameters.AddWithValue("@BrandMetaKeys", SqlDbType.NVarChar).Value = cat.BrandMetaKeys;
                cmd.Parameters.AddWithValue("@BrandMetaDesc", SqlDbType.NVarChar).Value = cat.BrandMetaDesc;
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
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateProductSeoDetails", ex.Message);
        }
        return result;
    }
    public static int UpdateProductDetails(SqlConnection conGV, ProductDetails cat)
    {
        int result = 0;
        try
        {
            string query = "Update ProductDetails Set SellerGuid=@SellerGuid, Category=@Category,SubCategory=@SubCategory,Brand=@Brand,DeliveredBy=@DeliveredBy,ProductName=@ProductName,ProductUrl=@ProductUrl,ProductTags=@ProductTags,ProductShortDesc=@ProductShortDesc,ImageTitle=@ImageTitle,AltTags=@AltTags,PageTitle=@PageTitle,MetaKeys=@MetaKeys,MetaDesc=@MetaDesc,BrandPageTitle=@BrandPageTitle,BrandMetaKeys=@BrandMetaKeys,BrandMetaDesc=@BrandMetaDesc,InStock=@InStock,BestSelling=@BestSelling,HighlyRecomended=@HighlyRecomended,HowToUse=@HowToUse,FullDesc=@FullDesc,SmallImage=@SmallImage,HOverImage=@HOverImage,AddedBy=@AddedBy,AddedOn=@AddedOn,AddedIp=@AddedIp,Status=@Status,AlternativeProduct=@AlternativeProduct,Category_Id=@Category_Id,Sub_CatId=@Sub_CatId,HairConcern=@HairConcern,SkinConcern=@SkinConcern,HomeTags=@HomeTags,Quality=@Quality,UseIns=@UseIns,Facts=@Facts,Specification=@Specification Where Id =@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = cat.Id;
                cmd.Parameters.AddWithValue("@Category", SqlDbType.NVarChar).Value = cat.Category;
                cmd.Parameters.AddWithValue("@SubCategory", SqlDbType.NVarChar).Value = cat.SubCategory;
                cmd.Parameters.AddWithValue("@Brand", SqlDbType.NVarChar).Value = cat.Brand;
                cmd.Parameters.AddWithValue("@DeliveredBy", SqlDbType.NVarChar).Value = cat.DeliveredBy;
                cmd.Parameters.AddWithValue("@ProductName", SqlDbType.NVarChar).Value = cat.ProductName;
                cmd.Parameters.AddWithValue("@ProductUrl", SqlDbType.NVarChar).Value = cat.ProductUrl;
                cmd.Parameters.AddWithValue("@ProductTags", SqlDbType.NVarChar).Value = cat.ProductTags;
                cmd.Parameters.AddWithValue("@ProductShortDesc", SqlDbType.NVarChar).Value = cat.ProductShortDesc;
                cmd.Parameters.AddWithValue("@ImageTitle", SqlDbType.NVarChar).Value = cat.ImageTitle;
                cmd.Parameters.AddWithValue("@AltTags", SqlDbType.NVarChar).Value = cat.AltTags;
                cmd.Parameters.AddWithValue("@PageTitle", SqlDbType.NVarChar).Value = cat.PageTitle;
                cmd.Parameters.AddWithValue("@MetaKeys", SqlDbType.NVarChar).Value = cat.MetaKeys;
                cmd.Parameters.AddWithValue("@MetaDesc", SqlDbType.NVarChar).Value = cat.MetaDesc;
                cmd.Parameters.AddWithValue("@BrandPageTitle", SqlDbType.NVarChar).Value = cat.BrandPageTitle;
                cmd.Parameters.AddWithValue("@BrandMetaKeys", SqlDbType.NVarChar).Value = cat.BrandMetaKeys;
                cmd.Parameters.AddWithValue("@BrandMetaDesc", SqlDbType.NVarChar).Value = cat.BrandMetaDesc;
                cmd.Parameters.AddWithValue("@InStock", SqlDbType.NVarChar).Value = cat.InStock;
                cmd.Parameters.AddWithValue("@BestSelling", SqlDbType.NVarChar).Value = cat.BestSelling;
                cmd.Parameters.AddWithValue("@HighlyRecomended", SqlDbType.NVarChar).Value = cat.HighlyRecomended;
                cmd.Parameters.AddWithValue("@HowToUse", SqlDbType.NVarChar).Value = cat.HowToUse;
                cmd.Parameters.AddWithValue("@FullDesc", SqlDbType.NVarChar).Value = cat.FullDesc;
                cmd.Parameters.AddWithValue("@SmallImage", SqlDbType.NVarChar).Value = cat.SmallImage;
                cmd.Parameters.AddWithValue("@HOverImage", SqlDbType.NVarChar).Value = cat.HOverImage;
                cmd.Parameters.AddWithValue("@AddedBy", SqlDbType.NVarChar).Value = cat.AddedBy;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = cat.AddedOn;
                cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.NVarChar).Value = cat.AddedIp;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = "Active";
                cmd.Parameters.AddWithValue("@AlternativeProduct", SqlDbType.NVarChar).Value = "";
                cmd.Parameters.AddWithValue("@Category_Id", SqlDbType.NVarChar).Value = cat.Category_Id;
                cmd.Parameters.AddWithValue("@Sub_CatId", SqlDbType.NVarChar).Value = cat.Sub_CatId;
                cmd.Parameters.AddWithValue("@SellerGuid", SqlDbType.NVarChar).Value = cat.SellerGuid;
                cmd.Parameters.AddWithValue("@HairConcern", SqlDbType.NVarChar).Value = "";
                cmd.Parameters.AddWithValue("@SkinConcern", SqlDbType.NVarChar).Value = "";
                cmd.Parameters.AddWithValue("@HomeTags", SqlDbType.NVarChar).Value = "";
                cmd.Parameters.AddWithValue("@Quality", SqlDbType.NVarChar).Value = "";
                cmd.Parameters.AddWithValue("@UseIns", SqlDbType.NVarChar).Value = "";
                cmd.Parameters.AddWithValue("@Facts", SqlDbType.NVarChar).Value = "";
                cmd.Parameters.AddWithValue("@Specification", SqlDbType.NVarChar).Value = "";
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
    public static int DeleteProductDetails(SqlConnection conGV, ProductDetails cat)
    {
        int result = 0;

        try
        {
            string query = "Update ProductDetails Set Status=@Status, AddedOn=@AddedOn, AddedIp=@AddedIp,AddedBy=@AddedBy Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = cat.Id;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = cat.Status;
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
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteProductDetails", ex.Message);
        }
        return result;
    }
    public static int GetLastProductId(SqlConnection conGV, string pGuid)
    {
        int lastId = 0;
        try
        {
            string query = "Select Id From ProductDetails Where Status='Active' and ProductGuid=@ProductGuid Order by Id Desc";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@ProductGuid", SqlDbType.NVarChar).Value = pGuid;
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
    public static int UpdateAlternateProducts(SqlConnection conGV, ProductDetails cat)
    {
        int result = 0;

        try
        {
            string query = "Update ProductDetails Set  AlternativeProduct=@AlternativeProduct,Status=@Status, AddedOn=@AddedOn, AddedIp=@AddedIp,AddedBy=@AddedBy Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = cat.Id;
                cmd.Parameters.AddWithValue("@AlternativeProduct", SqlDbType.NVarChar).Value = cat.AlternativeProduct;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = cat.Status;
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
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteProductDetails", ex.Message);
        }
        return result;
    }
    public static int UpdateCategoryOrder(SqlConnection conGV, ProductDetails pro)
    {
        int result = 0;
        try
        {
            string query = "Update ProductDetails Set  CategoryOrder=@CategoryOrder Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@CategoryOrder", SqlDbType.NVarChar).Value = pro.CategoryOrder;
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = pro.Id;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateProductOrder", ex.Message);
        }
        return result;
    }

    public static int UpdateBrandOrder(SqlConnection conGV, ProductDetails pro)
    {
        int result = 0;
        try
        {
            string query = "Update ProductDetails Set  BrandOrder=@BrandOrder Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@BrandOrder", SqlDbType.NVarChar).Value = pro.BrandOrder;
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = pro.Id;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateProductOrder", ex.Message);
        }
        return result;
    }

    public static int UpdateTagOrder(SqlConnection conGV, ProductDetails pro)
    {
        int result = 0;
        try
        {
            string query = "Update ProductDetails Set  TagOrder=@TagOrder Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@TagOrder", SqlDbType.NVarChar).Value = pro.TagOrder;
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = pro.Id;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateTagOrder", ex.Message);
        }
        return result;
    }

    public static int UpdateSubCategoryOrder(SqlConnection conGV, ProductDetails pro)
    {
        int result = 0;
        try
        {
            string query = "Update ProductDetails Set  SubCategoryOrder=@SubCategoryOrder Where Id=@Id";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@SubCategoryOrder", SqlDbType.NVarChar).Value = pro.SubCategoryOrder;
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = pro.Id;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateTagOrder", ex.Message);
        }
        return result;
    }


    public static List<ProductDetails> GetAllProductsWithFilter(SqlConnection conGV, string category, string delivery, string inStock, string higRecom, string price)
    {
        List<ProductDetails> productDetails = new List<ProductDetails>();
        try
        {
            string query = "select pd.*,(select top 1 * from ProductPrices p WHERE  p.Status='Active' ORDER BY try_convert(decimal(10,2), p.DiscountPrice)) from ProductDetails as pd inner join ProductPrices as pp on pp.Pid=pd.Id where pd.Status='Active' and pd.Category='Injections' and (@deliveredBy='' or pd.DeliveredBy=@deliveredBy)and (@InStock='' or pd.InStock=@InStock) and (@HighRecomended='' or pd.HighlyRecomended=@HighRecomended)";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                cmd.Parameters.AddWithValue("@category", SqlDbType.NVarChar).Value = category;
                cmd.Parameters.AddWithValue("@deliveredBy", SqlDbType.NVarChar).Value = delivery;
                cmd.Parameters.AddWithValue("@InStock", SqlDbType.NVarChar).Value = inStock;
                cmd.Parameters.AddWithValue("@HighRecomended", SqlDbType.NVarChar).Value = higRecom;
                cmd.Parameters.AddWithValue("@price", SqlDbType.NVarChar).Value = price;
                DataTable dt = new DataTable();
                sda.Fill(dt);
                productDetails = (from DataRow dr in dt.Rows
                                  select new ProductDetails()
                                  {
                                      Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                      Category = Convert.ToString(dr["Category"]),
                                      SubCategory = Convert.ToString(dr["SubCategory"]),
                                      SellerGuid = Convert.ToString(dr["SellerGuid"]),
                                      Brand = Convert.ToString(dr["Brand"]),
                                      DeliveredBy = Convert.ToString(dr["DeliveredBy"]),
                                      ProductName = Convert.ToString(dr["ProductName"]),
                                      ProductUrl = Convert.ToString(dr["ProductUrl"]),
                                      ProductTags = Convert.ToString(dr["ProductTags"]),
                                      ProductShortDesc = Convert.ToString(dr["ProductShortDesc"]),
                                      ImageTitle = Convert.ToString(dr["ImageTitle"]),
                                      AltTags = Convert.ToString(dr["AltTags"]),
                                      PageTitle = Convert.ToString(dr["PageTitle"]),
                                      MetaKeys = Convert.ToString(dr["MetaKeys"]),
                                      MetaDesc = Convert.ToString(dr["MetaDesc"]),
                                      BrandPageTitle = Convert.ToString(dr["BrandPageTitle"]),
                                      BrandMetaKeys = Convert.ToString(dr["BrandMetaKeys"]),
                                      BrandMetaDesc = Convert.ToString(dr["BrandMetaDesc"]),
                                      InStock = Convert.ToString(dr["InStock"]),
                                      BestSelling = Convert.ToString(dr["BestSelling"]),
                                      HighlyRecomended = Convert.ToString(dr["HighlyRecomended"]),
                                      HowToUse = Convert.ToString(dr["HowToUse"]),
                                      FullDesc = Convert.ToString(dr["FullDesc"]),
                                      SmallImage = Convert.ToString(dr["SmallImage"]),
                                      HOverImage = Convert.ToString(dr["HOverImage"]),
                                      BrandOrder = Convert.ToString(dr["BrandOrder"]),
                                      CategoryOrder = Convert.ToString(dr["CategoryOrder"]),
                                      TagOrder = Convert.ToString(dr["TagOrder"]),
                                      DiscountPrice = Convert.ToString(dr["discount"]),
                                      AddedBy = Convert.ToString(dr["AddedBy1"]),
                                      AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                      AddedIp = Convert.ToString(dr["AddedIp"]),
                                      AlternativeProduct = Convert.ToString(dr["AlternativeProduct"]),
                                      Status = Convert.ToString(dr["Status"]),
                                      ProductId = Convert.ToString(dr["ProductId"]),
                                      Category_Id = Convert.ToString(dr["Category_Id"]),
                                      Sub_CatId = Convert.ToString(dr["Sub_CatId"]),
                                      HairConcern = Convert.ToString(dr["HairConcern"]),
                                      SkinConcern = Convert.ToString(dr["SkinConcern"]),
                                      HomeTags = Convert.ToString(dr["HomeTags"]),
                                      Quality = Convert.ToString(dr["Quality"]),
                                      UseIns = Convert.ToString(dr["UseIns"]),
                                      Facts = Convert.ToString(dr["Facts"]),
                                      Specification = Convert.ToString(dr["Specification"])
                                  }).ToList();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProductDetails", ex.Message);
        }
        return productDetails;
    }
}



/// <summary>
/// Summary description for ProductDetails
/// </summary>

public class ProductPricesWithDiscount
{
    public ProductPricesWithDiscount()
    {

    }
    public int Id { get; set; }
    public string SellerGuid { get; set; }
    public string ProductGuid { get; set; }
    public string Category { get; set; }
    public string SubCategory { get; set; }
    public string Brand { get; set; }
    public string DeliveredBy { get; set; }
    public string ProductName { get; set; }
    public string ProductUrl { get; set; }
    public string ProductTags { get; set; }
    public string ProductShortDesc { get; set; }
    public string ImageTitle { get; set; }
    public string AltTags { get; set; }
    public string PageTitle { get; set; }
    public string MetaKeys { get; set; }
    public string MetaDesc { get; set; }

    public string BrandPageTitle { get; set; }
    public string BrandMetaKeys { get; set; }
    public string BrandMetaDesc { get; set; }
    public string InStock { get; set; }
    public string BestSelling { get; set; }
    public string HighlyRecomended { get; set; }
    public string HowToUse { get; set; }
    public string FullDesc { get; set; }
    public string SmallImage { get; set; }
    public string HOverImage { get; set; }
    public string AlternativeProduct { get; set; }
    public decimal ProductRatings { get; set; }
    public int BrandOrder { get; set; }
    public int CategoryOrder { get; set; }
    public int TagOrder { get; set; }
    public int SubCategoryOrder { get; set; }
    public string ProductId { get; set; }
    public string Category_Id { get; set; }
    public string Sub_CatId { get; set; }
    public string HairConcern { get; set; }
    public string SkinConcern { get; set; }
    public string HomeTags { get; set; }
    public string Quality { get; set; }
    public string UseIns { get; set; }
    public string Facts { get; set; }
    public string Specification { get; set; }
    public string AddedBy { get; set; }
    public DateTime AddedOn { get; set; }
    public string AddedIp { get; set; }
    public string Status { get; set; }
    public string Pid { get; set; }
    public string ActualPrice { get; set; }
    public string DiscountPrice { get; set; }
    public string ProductSize { get; set; }
    public string SizeDesc { get; set; }
    public string TotalCount { get; set; }


    public string IsFeatured { get; set; }



    //New Frontend function
    #region Frontend Function
    public static List<ProductPricesWithDiscount> GetTop10ProductsBySubCatWithPrices(SqlConnection conGV, string cat)
    {
        List<ProductPricesWithDiscount> productDetails = new List<ProductPricesWithDiscount>();
        try
        {
            string query = "Select top 10 pd.*, pp.Id as Pid, pp.ActualPrice, pp.DiscountPrice, pp.ProductSize, pp.SizeDesc from ProductDetails as pd inner join  ProductPrices as pp on pp.Pid= pd.Id and pp.Id = (SELECT TOP 1 p.id FROM ProductPrices p  WHERE p.Pid = pd.Id and p.Status='Active' ORDER BY try_convert(decimal(10,2), p.DiscountPrice )) Where pd.Status='Active' and pd.SubCategory=@subCat and InStock='Yes' and IsFeatured='Yes' and BestSelling='Yes' Order by Try_Convert(int,pd.SubCategoryOrder) ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                cmd.Parameters.AddWithValue("@subCat", SqlDbType.NVarChar).Value = cat;

                DataTable dt = new DataTable();
                sda.Fill(dt);
                productDetails = (from DataRow dr in dt.Rows
                                  select new ProductPricesWithDiscount()
                                  {
                                      Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                      Category = Convert.ToString(dr["Category"]),
                                      Pid = Convert.ToString(dr["Pid"]),
                                      SubCategory = Convert.ToString(dr["SubCategory"]),
                                      SellerGuid = Convert.ToString(dr["SellerGuid"]),
                                      Brand = Convert.ToString(dr["Brand"]),
                                      DeliveredBy = Convert.ToString(dr["DeliveredBy"]),
                                      ProductName = Convert.ToString(dr["ProductName"]),
                                      ProductUrl = Convert.ToString(dr["ProductUrl"]),
                                      ProductTags = Convert.ToString(dr["ProductTags"]),
                                      ProductShortDesc = Convert.ToString(dr["ProductShortDesc"]),
                                      ImageTitle = Convert.ToString(dr["ImageTitle"]),
                                      AltTags = Convert.ToString(dr["AltTags"]),
                                      PageTitle = Convert.ToString(dr["PageTitle"]),
                                      MetaKeys = Convert.ToString(dr["MetaKeys"]),
                                      MetaDesc = Convert.ToString(dr["MetaDesc"]),
                                      BrandPageTitle = Convert.ToString(dr["BrandPageTitle"]),
                                      BrandMetaKeys = Convert.ToString(dr["BrandMetaKeys"]),
                                      BrandMetaDesc = Convert.ToString(dr["BrandMetaDesc"]),
                                      InStock = Convert.ToString(dr["InStock"]),
                                      BestSelling = Convert.ToString(dr["BestSelling"]),
                                      HighlyRecomended = Convert.ToString(dr["HighlyRecomended"]),
                                      HowToUse = Convert.ToString(dr["HowToUse"]),
                                      FullDesc = Convert.ToString(dr["FullDesc"]),
                                      SmallImage = Convert.ToString(dr["SmallImage"]),
                                      HOverImage = Convert.ToString(dr["HOverImage"]),
                                      SubCategoryOrder = Convert.ToString(dr["SubCategoryOrder"]) == "" ? 0 : Convert.ToInt32(Convert.ToString(dr["SubCategoryOrder"])),
                                      BrandOrder = Convert.ToString(dr["BrandOrder"]) == "" ? 0 : Convert.ToInt32(Convert.ToString(dr["BrandOrder"])),
                                      CategoryOrder = Convert.ToString(dr["CategoryOrder"]) == "" ? 0 : Convert.ToInt32(Convert.ToString(dr["CategoryOrder"])),
                                      TagOrder = Convert.ToString(dr["TagOrder"]) == "" ? 0 : Convert.ToInt32(Convert.ToString(dr["TagOrder"])),
                                      ActualPrice = Convert.ToString(dr["ActualPrice"]),
                                      DiscountPrice = Convert.ToString(dr["DiscountPrice"]),
                                      AddedBy = Convert.ToString(dr["AddedBy"]),
                                      AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                      AddedIp = Convert.ToString(dr["AddedIp"]),
                                      AlternativeProduct = Convert.ToString(dr["AlternativeProduct"]),
                                      Status = Convert.ToString(dr["Status"]),
                                      ProductId = Convert.ToString(dr["ProductId"]),
                                      Category_Id = Convert.ToString(dr["Category_Id"]),
                                      Sub_CatId = Convert.ToString(dr["Sub_CatId"]),
                                      HairConcern = Convert.ToString(dr["HairConcern"]),
                                      SkinConcern = Convert.ToString(dr["SkinConcern"]),
                                      HomeTags = Convert.ToString(dr["HomeTags"]),
                                      Quality = Convert.ToString(dr["Quality"]),
                                      UseIns = Convert.ToString(dr["UseIns"]),
                                      Facts = Convert.ToString(dr["Facts"]),
                                      Specification = Convert.ToString(dr["Specification"]),
                                      IsFeatured = Convert.ToString(dr["IsFeatured"])


                                  }).ToList();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllSkinWhiteningProductsWithPrices", ex.Message);
        }
        return productDetails;
    }


    #endregion Frontend Function
    //New Frontend function










    public static List<ProductPricesWithDiscount> GetAllProductsWithPrices(SqlConnection conGV)
    {
        List<ProductPricesWithDiscount> productDetails = new List<ProductPricesWithDiscount>();
        try
        {
            string query = "Select pd.*, pp.Id as Pid, pp.ActualPrice, pp.DiscountPrice, pp.ProductSize, pp.SizeDesc from ProductDetails as pd inner join  ProductPrices as pp on pp.Pid= pd.Id and pp.Id = (SELECT TOP 1 p.id FROM ProductPrices p  WHERE p.Pid = pd.Id and p.Status='Active' ORDER BY try_convert(decimal(10,2), p.DiscountPrice )) Where pd.Status='Active'";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                productDetails = (from DataRow dr in dt.Rows
                                  select new ProductPricesWithDiscount()
                                  {
                                      Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                      Category = Convert.ToString(dr["Category"]),
                                      Pid = Convert.ToString(dr["Pid"]),
                                      SubCategory = Convert.ToString(dr["SubCategory"]),
                                      SellerGuid = Convert.ToString(dr["SellerGuid"]),
                                      Brand = Convert.ToString(dr["Brand"]),
                                      DeliveredBy = Convert.ToString(dr["DeliveredBy"]),
                                      ProductName = Convert.ToString(dr["ProductName"]),
                                      ProductUrl = Convert.ToString(dr["ProductUrl"]),
                                      ProductTags = Convert.ToString(dr["ProductTags"]),
                                      ProductShortDesc = Convert.ToString(dr["ProductShortDesc"]),
                                      ImageTitle = Convert.ToString(dr["ImageTitle"]),
                                      AltTags = Convert.ToString(dr["AltTags"]),
                                      PageTitle = Convert.ToString(dr["PageTitle"]),
                                      MetaKeys = Convert.ToString(dr["MetaKeys"]),
                                      MetaDesc = Convert.ToString(dr["MetaDesc"]),
                                      BrandPageTitle = Convert.ToString(dr["BrandPageTitle"]),
                                      BrandMetaKeys = Convert.ToString(dr["BrandMetaKeys"]),
                                      BrandMetaDesc = Convert.ToString(dr["BrandMetaDesc"]),
                                      InStock = Convert.ToString(dr["InStock"]),
                                      BestSelling = Convert.ToString(dr["BestSelling"]),
                                      HighlyRecomended = Convert.ToString(dr["HighlyRecomended"]),
                                      HowToUse = Convert.ToString(dr["HowToUse"]),
                                      FullDesc = Convert.ToString(dr["FullDesc"]),
                                      SmallImage = Convert.ToString(dr["SmallImage"]),
                                      HOverImage = Convert.ToString(dr["HOverImage"]),
                                      SubCategoryOrder = Convert.ToString(dr["SubCategoryOrder"]) == "" ? 0 : Convert.ToInt32(Convert.ToString(dr["SubCategoryOrder"])),
                                      BrandOrder = Convert.ToString(dr["BrandOrder"]) == "" ? 0 : Convert.ToInt32(Convert.ToString(dr["BrandOrder"])),
                                      CategoryOrder = Convert.ToString(dr["CategoryOrder"]) == "" ? 0 : Convert.ToInt32(Convert.ToString(dr["CategoryOrder"])),
                                      TagOrder = Convert.ToString(dr["TagOrder"]) == "" ? 0 : Convert.ToInt32(Convert.ToString(dr["TagOrder"])),
                                      ActualPrice = Convert.ToString(dr["ActualPrice"]),
                                      DiscountPrice = Convert.ToString(dr["DiscountPrice"]),
                                      AddedBy = Convert.ToString(dr["AddedBy"]),
                                      AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                      AddedIp = Convert.ToString(dr["AddedIp"]),
                                      AlternativeProduct = Convert.ToString(dr["AlternativeProduct"]),
                                      Status = Convert.ToString(dr["Status"]),
                                      ProductId = Convert.ToString(dr["ProductId"]),
                                      Category_Id = Convert.ToString(dr["Category_Id"]),
                                      Sub_CatId = Convert.ToString(dr["Sub_CatId"]),
                                      HairConcern = Convert.ToString(dr["HairConcern"]),
                                      SkinConcern = Convert.ToString(dr["SkinConcern"]),
                                      HomeTags = Convert.ToString(dr["HomeTags"]),
                                      Quality = Convert.ToString(dr["Quality"]),
                                      UseIns = Convert.ToString(dr["UseIns"]),
                                      Facts = Convert.ToString(dr["Facts"]),
                                      Specification = Convert.ToString(dr["Specification"]),
                                  }).ToList();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProductDetails", ex.Message);
        }
        return productDetails;
    }


    public static List<ProductPricesWithDiscount> GetAllProductsWithPricesAdmin(SqlConnection conGV)
    {
        List<ProductPricesWithDiscount> productDetails = new List<ProductPricesWithDiscount>();
        try
        {
            string query = "Select pd.*, pp.Id as Pid, pp.ActualPrice, pp.DiscountPrice, pp.ProductSize, pp.SizeDesc from ProductDetails as pd inner join  ProductPrices as pp on pp.Pid= pd.Id and pp.Id = (SELECT TOP 1 p.id FROM ProductPrices p  WHERE p.Pid = pd.Id and p.Status='Active' ORDER BY try_convert(decimal(10,2), p.DiscountPrice )) Where pd.Status !='Deleted'";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                productDetails = (from DataRow dr in dt.Rows
                                  select new ProductPricesWithDiscount()
                                  {
                                      Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                      Category = Convert.ToString(dr["Category"]),
                                      SellerGuid = Convert.ToString(dr["SellerGuid"]),
                                      Pid = Convert.ToString(dr["Pid"]),
                                      SubCategory = Convert.ToString(dr["SubCategory"]),
                                      Brand = Convert.ToString(dr["Brand"]),
                                      ProductName = Convert.ToString(dr["ProductName"]),
                                      ProductUrl = Convert.ToString(dr["ProductUrl"]),
                                      ProductShortDesc = Convert.ToString(dr["ProductShortDesc"]),
                                      ImageTitle = Convert.ToString(dr["ImageTitle"]),
                                      InStock = Convert.ToString(dr["InStock"]),
                                      SmallImage = Convert.ToString(dr["SmallImage"]),
                                      HOverImage = Convert.ToString(dr["HOverImage"]),
                                      ActualPrice = Convert.ToString(dr["ActualPrice"]),
                                      DiscountPrice = Convert.ToString(dr["DiscountPrice"]),
                                      ProductSize = Convert.ToString(dr["ProductSize"]),
                                      SizeDesc = Convert.ToString(dr["SizeDesc"]),
                                      AddedBy = Convert.ToString(dr["AddedBy"]),
                                      AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                      AddedIp = Convert.ToString(dr["AddedIp"]),
                                      AlternativeProduct = Convert.ToString(dr["AlternativeProduct"]),
                                      Status = Convert.ToString(dr["Status"]),
                                      ProductId = Convert.ToString(dr["ProductId"]),
                                  }).ToList();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProductDetails", ex.Message);
        }
        return productDetails;
    }
    public static List<ProductPricesWithDiscount> GetAllProductsWithPricesSeller(SqlConnection conGV, string seller)
    {
        List<ProductPricesWithDiscount> productDetails = new List<ProductPricesWithDiscount>();
        try
        {
            string query = "Select pd.*, pp.Id as Pid, pp.ActualPrice, pp.DiscountPrice, pp.ProductSize, pp.SizeDesc from ProductDetails as pd inner join  ProductPrices as pp on pp.Pid= pd.Id and pp.Id = (SELECT TOP 1 p.id FROM ProductPrices p  WHERE p.Pid = pd.Id and p.Status='Active' ORDER BY try_convert(decimal(10,2), p.DiscountPrice )) Where pd.Status !='Deleted' and pd.SellerGuid=@SellerGuid";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@SellerGuid", SqlDbType.NVarChar).Value = seller;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                productDetails = (from DataRow dr in dt.Rows
                                  select new ProductPricesWithDiscount()
                                  {
                                      Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                      Category = Convert.ToString(dr["Category"]),
                                      SellerGuid = Convert.ToString(dr["SellerGuid"]),
                                      Pid = Convert.ToString(dr["Pid"]),
                                      SubCategory = Convert.ToString(dr["SubCategory"]),
                                      Brand = Convert.ToString(dr["Brand"]),
                                      ProductName = Convert.ToString(dr["ProductName"]),
                                      ProductUrl = Convert.ToString(dr["ProductUrl"]),
                                      ProductShortDesc = Convert.ToString(dr["ProductShortDesc"]),
                                      ImageTitle = Convert.ToString(dr["ImageTitle"]),
                                      InStock = Convert.ToString(dr["InStock"]),
                                      SmallImage = Convert.ToString(dr["SmallImage"]),
                                      HOverImage = Convert.ToString(dr["HOverImage"]),
                                      ActualPrice = Convert.ToString(dr["ActualPrice"]),
                                      DiscountPrice = Convert.ToString(dr["DiscountPrice"]),
                                      ProductSize = Convert.ToString(dr["ProductSize"]),
                                      SizeDesc = Convert.ToString(dr["SizeDesc"]),
                                      AddedBy = Convert.ToString(dr["AddedBy"]),
                                      AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                      AddedIp = Convert.ToString(dr["AddedIp"]),
                                      AlternativeProduct = Convert.ToString(dr["AlternativeProduct"]),
                                      Status = Convert.ToString(dr["Status"]),
                                      ProductId = Convert.ToString(dr["ProductId"]),
                                  }).ToList();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProductDetails", ex.Message);
        }
        return productDetails;
    }
    public static List<ProductPricesWithDiscount> GetProductWithPrices(SqlConnection conGV, string pName)
    {
        List<ProductPricesWithDiscount> productDetails = new List<ProductPricesWithDiscount>();
        try
        {
            string query = "Select pd.*, pp.Id as Pid, pp.ActualPrice, pp.DiscountPrice, pp.ProductSize, pp.SizeDesc from ProductDetails as pd inner join  ProductPrices as pp on pp.Pid= pd.Id and pp.Id = (SELECT TOP 1 p.id FROM ProductPrices p  WHERE p.Pid = pd.Id and p.Status='Active' ORDER BY try_convert(decimal(10,2), p.DiscountPrice )) Where pd.Status !='Deleted' and (pd.ProductName=@ProductName or pd.ProductUrl=@ProductUrl)";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@ProductName", SqlDbType.NVarChar).Value = pName;
                cmd.Parameters.AddWithValue("@ProductUrl", SqlDbType.NVarChar).Value = pName;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                productDetails = (from DataRow dr in dt.Rows
                                  select new ProductPricesWithDiscount()
                                  {
                                      Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                      Pid = Convert.ToString(dr["Pid"]),
                                      Category = Convert.ToString(dr["Category"]),
                                      SubCategory = Convert.ToString(dr["SubCategory"]),
                                      SellerGuid = Convert.ToString(dr["SellerGuid"]),
                                      Brand = Convert.ToString(dr["Brand"]),
                                      DeliveredBy = Convert.ToString(dr["DeliveredBy"]),
                                      ProductName = Convert.ToString(dr["ProductName"]),
                                      ProductUrl = Convert.ToString(dr["ProductUrl"]),
                                      ProductTags = Convert.ToString(dr["ProductTags"]),
                                      ProductShortDesc = Convert.ToString(dr["ProductShortDesc"]),
                                      ImageTitle = Convert.ToString(dr["ImageTitle"]),
                                      AltTags = Convert.ToString(dr["AltTags"]),
                                      PageTitle = Convert.ToString(dr["PageTitle"]),
                                      MetaKeys = Convert.ToString(dr["MetaKeys"]),
                                      MetaDesc = Convert.ToString(dr["MetaDesc"]),
                                      BrandPageTitle = Convert.ToString(dr["BrandPageTitle"]),
                                      BrandMetaKeys = Convert.ToString(dr["BrandMetaKeys"]),
                                      BrandMetaDesc = Convert.ToString(dr["BrandMetaDesc"]),
                                      InStock = Convert.ToString(dr["InStock"]),
                                      BestSelling = Convert.ToString(dr["BestSelling"]),
                                      HighlyRecomended = Convert.ToString(dr["HighlyRecomended"]),
                                      HowToUse = Convert.ToString(dr["HowToUse"]),
                                      FullDesc = Convert.ToString(dr["FullDesc"]),
                                      SmallImage = Convert.ToString(dr["SmallImage"]),
                                      HOverImage = Convert.ToString(dr["HOverImage"]),
                                      SubCategoryOrder = Convert.ToString(dr["SubCategoryOrder"]) == "" ? 0 : Convert.ToInt32(Convert.ToString(dr["SubCategoryOrder"])),
                                      BrandOrder = Convert.ToString(dr["BrandOrder"]) == "" ? 0 : Convert.ToInt32(Convert.ToString(dr["BrandOrder"])),
                                      CategoryOrder = Convert.ToString(dr["CategoryOrder"]) == "" ? 0 : Convert.ToInt32(Convert.ToString(dr["CategoryOrder"])),
                                      TagOrder = Convert.ToString(dr["TagOrder"]) == "" ? 0 : Convert.ToInt32(Convert.ToString(dr["TagOrder"])),
                                      ActualPrice = Convert.ToString(dr["ActualPrice"]),
                                      DiscountPrice = Convert.ToString(dr["DiscountPrice"]),
                                      AddedBy = Convert.ToString(dr["AddedBy"]),
                                      AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                      AddedIp = Convert.ToString(dr["AddedIp"]),
                                      AlternativeProduct = Convert.ToString(dr["AlternativeProduct"]),
                                      Status = Convert.ToString(dr["Status"]),
                                      ProductId = Convert.ToString(dr["ProductId"]),
                                      Category_Id = Convert.ToString(dr["Category_Id"]),
                                      Sub_CatId = Convert.ToString(dr["Sub_CatId"]),
                                      HairConcern = Convert.ToString(dr["HairConcern"]),
                                      SkinConcern = Convert.ToString(dr["SkinConcern"]),
                                      HomeTags = Convert.ToString(dr["HomeTags"]),
                                      Quality = Convert.ToString(dr["Quality"]),
                                      UseIns = Convert.ToString(dr["UseIns"]),
                                      Facts = Convert.ToString(dr["Facts"]),
                                      Specification = Convert.ToString(dr["Specification"]),
                                  }).ToList();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProductDetails", ex.Message);
        }
        return productDetails;
    }

    public static List<ProductPricesWithDiscount> GetProductWithPricesWithId(SqlConnection conGV, string id)
    {
        List<ProductPricesWithDiscount> productDetails = new List<ProductPricesWithDiscount>();
        try
        {
            string query = "Select pd.*, pp.Id as Pid, pp.ActualPrice, pp.DiscountPrice, pp.ProductSize, pp.SizeDesc from ProductDetails as pd inner join  ProductPrices as pp on pp.Pid= pd.Id and pp.Id = (SELECT TOP 1 p.id FROM ProductPrices p  WHERE p.Pid = pd.Id and p.Status='Active' ORDER BY try_convert(decimal(10,2), p.DiscountPrice )) Where pd.Status='Active' and (pd.Id=@Id)";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = id;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                productDetails = (from DataRow dr in dt.Rows
                                  select new ProductPricesWithDiscount()
                                  {
                                      Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                      Pid = Convert.ToString(dr["Pid"]),
                                      Category = Convert.ToString(dr["Category"]),
                                      SellerGuid = Convert.ToString(dr["SellerGuid"]),
                                      SubCategory = Convert.ToString(dr["SubCategory"]),
                                      Brand = Convert.ToString(dr["Brand"]),
                                      DeliveredBy = Convert.ToString(dr["DeliveredBy"]),
                                      ProductName = Convert.ToString(dr["ProductName"]),
                                      ProductUrl = Convert.ToString(dr["ProductUrl"]),
                                      ProductTags = Convert.ToString(dr["ProductTags"]),
                                      ProductShortDesc = Convert.ToString(dr["ProductShortDesc"]),
                                      ImageTitle = Convert.ToString(dr["ImageTitle"]),
                                      AltTags = Convert.ToString(dr["AltTags"]),
                                      PageTitle = Convert.ToString(dr["PageTitle"]),
                                      MetaKeys = Convert.ToString(dr["MetaKeys"]),
                                      MetaDesc = Convert.ToString(dr["MetaDesc"]),
                                      BrandPageTitle = Convert.ToString(dr["BrandPageTitle"]),
                                      BrandMetaKeys = Convert.ToString(dr["BrandMetaKeys"]),
                                      BrandMetaDesc = Convert.ToString(dr["BrandMetaDesc"]),
                                      InStock = Convert.ToString(dr["InStock"]),
                                      BestSelling = Convert.ToString(dr["BestSelling"]),
                                      HighlyRecomended = Convert.ToString(dr["HighlyRecomended"]),
                                      HowToUse = Convert.ToString(dr["HowToUse"]),
                                      FullDesc = Convert.ToString(dr["FullDesc"]),
                                      SmallImage = Convert.ToString(dr["SmallImage"]),
                                      HOverImage = Convert.ToString(dr["HOverImage"]),
                                      SubCategoryOrder = Convert.ToString(dr["SubCategoryOrder"]) == "" ? 0 : Convert.ToInt32(Convert.ToString(dr["SubCategoryOrder"])),
                                      BrandOrder = Convert.ToString(dr["BrandOrder"]) == "" ? 0 : Convert.ToInt32(Convert.ToString(dr["BrandOrder"])),
                                      CategoryOrder = Convert.ToString(dr["CategoryOrder"]) == "" ? 0 : Convert.ToInt32(Convert.ToString(dr["CategoryOrder"])),
                                      TagOrder = Convert.ToString(dr["TagOrder"]) == "" ? 0 : Convert.ToInt32(Convert.ToString(dr["TagOrder"])),
                                      ActualPrice = Convert.ToString(dr["ActualPrice"]),
                                      DiscountPrice = Convert.ToString(dr["DiscountPrice"]),
                                      AddedBy = Convert.ToString(dr["AddedBy"]),
                                      AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                      AddedIp = Convert.ToString(dr["AddedIp"]),
                                      AlternativeProduct = Convert.ToString(dr["AlternativeProduct"]),
                                      Status = Convert.ToString(dr["Status"]),
                                      ProductId = Convert.ToString(dr["ProductId"]),
                                      Category_Id = Convert.ToString(dr["Category_Id"]),
                                      Sub_CatId = Convert.ToString(dr["Sub_CatId"]),
                                      HairConcern = Convert.ToString(dr["HairConcern"]),
                                      SkinConcern = Convert.ToString(dr["SkinConcern"]),
                                      HomeTags = Convert.ToString(dr["HomeTags"]),
                                      Quality = Convert.ToString(dr["Quality"]),
                                      UseIns = Convert.ToString(dr["UseIns"]),
                                      Facts = Convert.ToString(dr["Facts"]),
                                      Specification = Convert.ToString(dr["Specification"]),
                                  }).ToList();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProductDetails", ex.Message);
        }
        return productDetails;
    }

    public static List<ProductPricesWithDiscount> GetAllProductsWithBrandFilters(SqlConnection conGV, string pageName, string catg, string deliver, string instock, string highRecom, string minPric, string maxPrice)
    {
        List<ProductPricesWithDiscount> productDetails = new List<ProductPricesWithDiscount>();
        try
        {
            using (SqlCommand cmd = new SqlCommand("GetAllProductsWithFilters", conGV))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@category", SqlDbType.NVarChar).Value = catg;
                cmd.Parameters.AddWithValue("@PName", SqlDbType.NVarChar).Value = pageName;
                cmd.Parameters.AddWithValue("@deliveredBy", SqlDbType.NVarChar).Value = deliver;
                cmd.Parameters.AddWithValue("@InStock", SqlDbType.NVarChar).Value = instock;
                cmd.Parameters.AddWithValue("@HighRecomended", SqlDbType.NVarChar).Value = highRecom;
                cmd.Parameters.AddWithValue("@minPrice", SqlDbType.NVarChar).Value = minPric;
                cmd.Parameters.AddWithValue("@maxPrice", SqlDbType.NVarChar).Value = maxPrice;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);

                DataTable dt = new DataTable();
                sda.Fill(dt);
                productDetails = (from DataRow dr in dt.Rows
                                  select new ProductPricesWithDiscount()
                                  {
                                      Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                      Category = Convert.ToString(dr["Category"]),
                                      Pid = Convert.ToString(dr["Pid"]),
                                      SellerGuid = Convert.ToString(dr["SellerGuid"]),
                                      SubCategory = Convert.ToString(dr["SubCategory"]),
                                      Brand = Convert.ToString(dr["Brand"]),
                                      DeliveredBy = Convert.ToString(dr["DeliveredBy"]),
                                      ProductName = Convert.ToString(dr["ProductName"]),
                                      ProductUrl = Convert.ToString(dr["ProductUrl"]),
                                      ProductTags = Convert.ToString(dr["ProductTags"]),
                                      ProductShortDesc = Convert.ToString(dr["ProductShortDesc"]),
                                      ImageTitle = Convert.ToString(dr["ImageTitle"]),
                                      AltTags = Convert.ToString(dr["AltTags"]),
                                      PageTitle = Convert.ToString(dr["PageTitle"]),
                                      MetaKeys = Convert.ToString(dr["MetaKeys"]),
                                      MetaDesc = Convert.ToString(dr["MetaDesc"]),
                                      BrandPageTitle = Convert.ToString(dr["BrandPageTitle"]),
                                      BrandMetaKeys = Convert.ToString(dr["BrandMetaKeys"]),
                                      BrandMetaDesc = Convert.ToString(dr["BrandMetaDesc"]),
                                      InStock = Convert.ToString(dr["InStock"]),
                                      BestSelling = Convert.ToString(dr["BestSelling"]),
                                      HighlyRecomended = Convert.ToString(dr["HighlyRecomended"]),
                                      HowToUse = Convert.ToString(dr["HowToUse"]),
                                      FullDesc = Convert.ToString(dr["FullDesc"]),
                                      SmallImage = Convert.ToString(dr["SmallImage"]),
                                      HOverImage = Convert.ToString(dr["HOverImage"]),
                                      ProductRatings = Convert.ToString(dr["ProductRatings"]) == "" ? 0 : Convert.ToDecimal(Convert.ToString(dr["ProductRatings"])),
                                      SubCategoryOrder = Convert.ToString(dr["SubCategoryOrder"]) == "" ? 0 : Convert.ToInt32(Convert.ToString(dr["SubCategoryOrder"])),
                                      BrandOrder = Convert.ToString(dr["BrandOrder"]) == "" ? 0 : Convert.ToInt32(Convert.ToString(dr["BrandOrder"])),
                                      CategoryOrder = Convert.ToString(dr["CategoryOrder"]) == "" ? 0 : Convert.ToInt32(Convert.ToString(dr["CategoryOrder"])),
                                      TagOrder = Convert.ToString(dr["TagOrder"]) == "" ? 0 : Convert.ToInt32(Convert.ToString(dr["TagOrder"])),
                                      ActualPrice = Convert.ToString(dr["ActualPrice"]),
                                      DiscountPrice = Convert.ToString(dr["DiscountPrice"]),
                                      AddedBy = Convert.ToString(dr["AddedBy"]),
                                      AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                      AddedIp = Convert.ToString(dr["AddedIp"]),
                                      AlternativeProduct = Convert.ToString(dr["AlternativeProduct"]),
                                      Status = Convert.ToString(dr["Status"]),
                                      ProductId = Convert.ToString(dr["ProductId"]),
                                      Category_Id = Convert.ToString(dr["Category_Id"]),
                                      Sub_CatId = Convert.ToString(dr["Sub_CatId"]),
                                      HairConcern = Convert.ToString(dr["HairConcern"]),
                                      SkinConcern = Convert.ToString(dr["SkinConcern"]),
                                      HomeTags = Convert.ToString(dr["HomeTags"]),
                                      Quality = Convert.ToString(dr["Quality"]),
                                      UseIns = Convert.ToString(dr["UseIns"]),
                                      Facts = Convert.ToString(dr["Facts"]),
                                      Specification = Convert.ToString(dr["Specification"]),
                                  }).ToList();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProductDetails", ex.Message);
        }
        return productDetails;
    }

    public static List<ProductPricesWithDiscount> GetAllProductsWithBrandFiltersWithPagination(SqlConnection conGV, string pageName, string mainCategory, string catg, string deliver, string instock, string highRecom, string minPric, string maxPrice, int PageNo, int NoOfItems)
    {
        List<ProductPricesWithDiscount> productDetails = new List<ProductPricesWithDiscount>();
        try
        {
            using (SqlCommand cmd = new SqlCommand("GetAllProductsWithFiltersWithPagination", conGV))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@pNo", SqlDbType.NVarChar).Value = PageNo;
                cmd.Parameters.AddWithValue("@NoOfItems", SqlDbType.NVarChar).Value = NoOfItems;
                cmd.Parameters.AddWithValue("@mainCategory", SqlDbType.NVarChar).Value = mainCategory;
                cmd.Parameters.AddWithValue("@category", SqlDbType.NVarChar).Value = catg;
                cmd.Parameters.AddWithValue("@PName", SqlDbType.NVarChar).Value = pageName;
                cmd.Parameters.AddWithValue("@deliveredBy", SqlDbType.NVarChar).Value = deliver;
                cmd.Parameters.AddWithValue("@InStock", SqlDbType.NVarChar).Value = instock;
                cmd.Parameters.AddWithValue("@HighRecomended", SqlDbType.NVarChar).Value = highRecom;
                cmd.Parameters.AddWithValue("@minPrice", SqlDbType.NVarChar).Value = minPric;
                cmd.Parameters.AddWithValue("@maxPrice", SqlDbType.NVarChar).Value = maxPrice;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);

                DataTable dt = new DataTable();
                sda.Fill(dt);
                productDetails = (from DataRow dr in dt.Rows
                                  select new ProductPricesWithDiscount()
                                  {
                                      Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                      Category = Convert.ToString(dr["Category"]),
                                      Pid = Convert.ToString(dr["Pid"]),
                                      SellerGuid = Convert.ToString(dr["SellerGuid"]),
                                      SubCategory = Convert.ToString(dr["SubCategory"]),
                                      Brand = Convert.ToString(dr["Brand"]),
                                      DeliveredBy = Convert.ToString(dr["DeliveredBy"]),
                                      ProductName = Convert.ToString(dr["ProductName"]),
                                      ProductUrl = Convert.ToString(dr["ProductUrl"]),
                                      ProductTags = Convert.ToString(dr["ProductTags"]),
                                      ProductShortDesc = Convert.ToString(dr["ProductShortDesc"]),
                                      ImageTitle = Convert.ToString(dr["ImageTitle"]),
                                      AltTags = Convert.ToString(dr["AltTags"]),
                                      PageTitle = Convert.ToString(dr["PageTitle"]),
                                      MetaKeys = Convert.ToString(dr["MetaKeys"]),
                                      MetaDesc = Convert.ToString(dr["MetaDesc"]),
                                      BrandPageTitle = Convert.ToString(dr["BrandPageTitle"]),
                                      BrandMetaKeys = Convert.ToString(dr["BrandMetaKeys"]),
                                      BrandMetaDesc = Convert.ToString(dr["BrandMetaDesc"]),
                                      InStock = Convert.ToString(dr["InStock"]),
                                      BestSelling = Convert.ToString(dr["BestSelling"]),
                                      HighlyRecomended = Convert.ToString(dr["HighlyRecomended"]),
                                      HowToUse = Convert.ToString(dr["HowToUse"]),
                                      FullDesc = Convert.ToString(dr["FullDesc"]),
                                      SmallImage = Convert.ToString(dr["SmallImage"]),
                                      HOverImage = Convert.ToString(dr["HOverImage"]),
                                      ProductRatings = Convert.ToString(dr["ProductRatings"]) == "" ? 0 : Convert.ToDecimal(Convert.ToString(dr["ProductRatings"])),
                                      SubCategoryOrder = Convert.ToString(dr["SubCategoryOrder"]) == "" ? 0 : Convert.ToInt32(Convert.ToString(dr["SubCategoryOrder"])),
                                      BrandOrder = Convert.ToString(dr["BrandOrder"]) == "" ? 0 : Convert.ToInt32(Convert.ToString(dr["BrandOrder"])),
                                      CategoryOrder = Convert.ToString(dr["CategoryOrder"]) == "" ? 0 : Convert.ToInt32(Convert.ToString(dr["CategoryOrder"])),
                                      TagOrder = Convert.ToString(dr["TagOrder"]) == "" ? 0 : Convert.ToInt32(Convert.ToString(dr["TagOrder"])),
                                      ActualPrice = Convert.ToString(dr["ActualPrice"]),
                                      DiscountPrice = Convert.ToString(dr["DiscountPrice"]),
                                      AddedBy = Convert.ToString(dr["AddedBy"]),
                                      AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                      AddedIp = Convert.ToString(dr["AddedIp"]),
                                      AlternativeProduct = Convert.ToString(dr["AlternativeProduct"]),
                                      Status = Convert.ToString(dr["Status"]),
                                      ProductId = Convert.ToString(dr["ProductId"]),
                                      Category_Id = Convert.ToString(dr["Category_Id"]),
                                      Sub_CatId = Convert.ToString(dr["Sub_CatId"]),
                                      HairConcern = Convert.ToString(dr["HairConcern"]),
                                      SkinConcern = Convert.ToString(dr["SkinConcern"]),
                                      HomeTags = Convert.ToString(dr["HomeTags"]),
                                      Quality = Convert.ToString(dr["Quality"]),
                                      UseIns = Convert.ToString(dr["UseIns"]),
                                      Facts = Convert.ToString(dr["Facts"]),
                                      Specification = Convert.ToString(dr["Specification"]),
                                      TotalCount = Convert.ToString(dr["TotalCount"]),
                                  }).ToList();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProductDetails", ex.Message);
        }
        return productDetails;
    }

}