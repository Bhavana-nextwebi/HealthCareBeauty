using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Policy;
using System.Web;

/// <summary>
/// Summary description for Blogs
/// </summary>
public class Blogs
{
    public Blogs()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public int Id { get; set; }
    public string BlogCategory { get; set; }
    public string BlogAuthor { get; set; }
    public string BlogName { get; set; }
    public string BlogUrl { get; set; }
    public DateTime PostedOn { get; set; }
    public string PageTitle { get; set; }
    public string MetaKeys { get; set; }
    public string MetaDesc { get; set; }
    public string ShortDesc { get; set; }
    public string Sources { get; set; }
    public string FullDesc { get; set; }
    public string SmallImg { get; set; }
    public string BigImg { get; set; }
    public DateTime AddedOn { get; set; }
    public string AddedIP { get; set; }
    public string AddedBy { get; set; }
    public string Status { get; set; }
    public string TotalCount { get; set; }

    #region Blog region

    /// <summary>
    /// Get all  Blogs from db 
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <returns>All list</returns>
    /// 

    #region frontend

    public static List<Blogs> GetTop5RecBlogByCat(SqlConnection conGV, string cat)
    {
        List<Blogs> blogs = new List<Blogs>();
        try
        {
            string query = "Select top 6 *,(Select Top 1 UserName From CreateUser Where UserGuid=Blogs.AddedBy) as AddedBy1  from Blogs where Status='Active' and BlogCategory=@cat order by id desc";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                cmd.Parameters.AddWithValue("@cat", SqlDbType.NVarChar).Value = cat;
                DataTable dt = new DataTable();
                sda.Fill(dt);
                blogs = (from DataRow dr in dt.Rows
                         select new Blogs()
                         {
                             Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                             BlogCategory = Convert.ToString(dr["BlogCategory"]),
                             BlogAuthor = Convert.ToString(dr["BlogAuthor"]),
                             BlogName = Convert.ToString(dr["BlogName"]),
                             BlogUrl = Convert.ToString(dr["BlogUrl"]),
                             PostedOn = Convert.ToDateTime(Convert.ToString(dr["PostedOn"])),
                             PageTitle = Convert.ToString(dr["PageTitle"]),
                             MetaKeys = Convert.ToString(dr["MetaKeys"]),
                             MetaDesc = Convert.ToString(dr["MetaDesc"]),
                             ShortDesc = Convert.ToString(dr["ShortDesc"]),
                             Sources = Convert.ToString(dr["Sources"]),
                             FullDesc = Convert.ToString(dr["FullDesc"]),
                             SmallImg = Convert.ToString(dr["SmallImg"]),
                             BigImg = Convert.ToString(dr["BigImg"]),
                             AddedBy = Convert.ToString(dr["AddedBy1"]),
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
    public static List<Blogs> GetTop5RecBlog(SqlConnection conGV, string url)
    {
        List<Blogs> blogs = new List<Blogs>();
        try
        {
            string query = "Select top 5 *,(Select Top 1 UserName From CreateUser Where UserGuid=Blogs.AddedBy) as AddedBy1  from Blogs where Status='Active' and BlogUrl!=@url order by id desc";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                cmd.Parameters.AddWithValue("@url", SqlDbType.NVarChar).Value = url;
                DataTable dt = new DataTable();
                sda.Fill(dt);
                blogs = (from DataRow dr in dt.Rows
                         select new Blogs()
                         {
                             Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                             BlogCategory = Convert.ToString(dr["BlogCategory"]),
                             BlogAuthor = Convert.ToString(dr["BlogAuthor"]),
                             BlogName = Convert.ToString(dr["BlogName"]),
                             BlogUrl = Convert.ToString(dr["BlogUrl"]),
                             PostedOn = Convert.ToDateTime(Convert.ToString(dr["PostedOn"])),
                             PageTitle = Convert.ToString(dr["PageTitle"]),
                             MetaKeys = Convert.ToString(dr["MetaKeys"]),
                             MetaDesc = Convert.ToString(dr["MetaDesc"]),
                             ShortDesc = Convert.ToString(dr["ShortDesc"]),
                             Sources = Convert.ToString(dr["Sources"]),
                             FullDesc = Convert.ToString(dr["FullDesc"]),
                             SmallImg = Convert.ToString(dr["SmallImg"]),
                             BigImg = Convert.ToString(dr["BigImg"]),
                             AddedBy = Convert.ToString(dr["AddedBy1"]),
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
    public static List<Blogs> GetTop5Blog(SqlConnection conGV)
    {
        List<Blogs> blogs = new List<Blogs>();
        try
        {
            string query = "Select Top 5 *,(Select Top 1 UserName From CreateUser Where UserGuid=Blogs.AddedBy) as AddedBy1  from Blogs where Status='Active' order by id desc";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                blogs = (from DataRow dr in dt.Rows
                         select new Blogs()
                         {
                             Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                             BlogCategory = Convert.ToString(dr["BlogCategory"]),
                             BlogAuthor = Convert.ToString(dr["BlogAuthor"]),
                             BlogName = Convert.ToString(dr["BlogName"]),
                             BlogUrl = Convert.ToString(dr["BlogUrl"]),
                             PostedOn = Convert.ToDateTime(Convert.ToString(dr["PostedOn"])),
                             PageTitle = Convert.ToString(dr["PageTitle"]),
                             MetaKeys = Convert.ToString(dr["MetaKeys"]),
                             MetaDesc = Convert.ToString(dr["MetaDesc"]),
                             ShortDesc = Convert.ToString(dr["ShortDesc"]),
                             Sources = Convert.ToString(dr["Sources"]),
                             FullDesc = Convert.ToString(dr["FullDesc"]),
                             SmallImg = Convert.ToString(dr["SmallImg"]),
                             BigImg = Convert.ToString(dr["BigImg"]),
                             AddedBy = Convert.ToString(dr["AddedBy1"]),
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
    public static List<Blogs> GetTop4Blog(SqlConnection conGV)
    {
        List<Blogs> blogs = new List<Blogs>();
        try
        {
            string query = "Select Top 4 *,(Select Top 1 UserName From CreateUser Where UserGuid=Blogs.AddedBy) as AddedBy1  from Blogs where Status='Active' order by id desc";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                blogs = (from DataRow dr in dt.Rows
                         select new Blogs()
                         {
                             Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                             BlogCategory = Convert.ToString(dr["BlogCategory"]),
                             BlogAuthor = Convert.ToString(dr["BlogAuthor"]),
                             BlogName = Convert.ToString(dr["BlogName"]),
                             BlogUrl = Convert.ToString(dr["BlogUrl"]),
                             PostedOn = Convert.ToDateTime(Convert.ToString(dr["PostedOn"])),
                             PageTitle = Convert.ToString(dr["PageTitle"]),
                             MetaKeys = Convert.ToString(dr["MetaKeys"]),
                             MetaDesc = Convert.ToString(dr["MetaDesc"]),
                             ShortDesc = Convert.ToString(dr["ShortDesc"]),
                             Sources = Convert.ToString(dr["Sources"]),
                             FullDesc = Convert.ToString(dr["FullDesc"]),
                             SmallImg = Convert.ToString(dr["SmallImg"]),
                             BigImg = Convert.ToString(dr["BigImg"]),
                             AddedBy = Convert.ToString(dr["AddedBy1"]),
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
    public static List<Blogs> GetAllBlogByCat(SqlConnection conGV, string cat)
    {
        List<Blogs> blogs = new List<Blogs>();
        try
        {
            string query = "Select *,(Select Top 1 UserName From CreateUser Where UserGuid=Blogs.AddedBy) as AddedBy1  from Blogs where Status='Active' and BlogCategory=@cat order by id desc";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                cmd.Parameters.AddWithValue("@cat", SqlDbType.NVarChar).Value = cat;
                DataTable dt = new DataTable();
                sda.Fill(dt);
                blogs = (from DataRow dr in dt.Rows
                         select new Blogs()
                         {
                             Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                             BlogCategory = Convert.ToString(dr["BlogCategory"]),
                             BlogAuthor = Convert.ToString(dr["BlogAuthor"]),
                             BlogName = Convert.ToString(dr["BlogName"]),
                             BlogUrl = Convert.ToString(dr["BlogUrl"]),
                             PostedOn = Convert.ToDateTime(Convert.ToString(dr["PostedOn"])),
                             PageTitle = Convert.ToString(dr["PageTitle"]),
                             MetaKeys = Convert.ToString(dr["MetaKeys"]),
                             MetaDesc = Convert.ToString(dr["MetaDesc"]),
                             ShortDesc = Convert.ToString(dr["ShortDesc"]),
                             Sources = Convert.ToString(dr["Sources"]),
                             FullDesc = Convert.ToString(dr["FullDesc"]),
                             SmallImg = Convert.ToString(dr["SmallImg"]),
                             BigImg = Convert.ToString(dr["BigImg"]),
                             AddedBy = Convert.ToString(dr["AddedBy1"]),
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
    #endregion

    public static List<Blogs> GetAllBlog(SqlConnection conGV)
    {
        List<Blogs> blogs = new List<Blogs>();
        try
        {
            string query = "Select *,(Select Top 1 UserName From CreateUser Where UserGuid=Blogs.AddedBy) as AddedBy1  from Blogs where Status='Active'";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                blogs = (from DataRow dr in dt.Rows
                         select new Blogs()
                         {
                             Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                             BlogCategory = Convert.ToString(dr["BlogCategory"]),
                             BlogAuthor = Convert.ToString(dr["BlogAuthor"]),
                             BlogName = Convert.ToString(dr["BlogName"]),
                             BlogUrl = Convert.ToString(dr["BlogUrl"]),
                             PostedOn = Convert.ToDateTime(Convert.ToString(dr["PostedOn"])),
                             PageTitle = Convert.ToString(dr["PageTitle"]),
                             MetaKeys = Convert.ToString(dr["MetaKeys"]),
                             MetaDesc = Convert.ToString(dr["MetaDesc"]),
                             ShortDesc = Convert.ToString(dr["ShortDesc"]),
                             Sources = Convert.ToString(dr["Sources"]),
                             FullDesc = Convert.ToString(dr["FullDesc"]),
                             SmallImg = Convert.ToString(dr["SmallImg"]),
                             BigImg = Convert.ToString(dr["BigImg"]),
                             AddedBy = Convert.ToString(dr["AddedBy1"]),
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

    public static List<Blogs> GetAllBlogUrl(SqlConnection conGV)
    {
        List<Blogs> blogs = new List<Blogs>();
        try
        {
            string query = "Select BlogUrl  from Blogs where Status='Active'";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                blogs = (from DataRow dr in dt.Rows
                         select new Blogs()
                         {
                             BlogUrl = Convert.ToString(dr["BlogUrl"]),
                         }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllBlog", ex.Message);
        }
        return blogs;
    }


    public static List<Blogs> GetAllBlogWithPagination(SqlConnection conGV, int PageNo)
    {
        List<Blogs> blogs = new List<Blogs>();
        try
        {
            string query = "Select top (@NoOfItems) * from (select ROW_NUMBER() OVER(Order by TRY_CONVERT(DATE, PostedOn) DESC) RowNum, (Select Count(Id) \r\nfrom blogs where status='Active') as\r\nTotalCount,* from  blogs where status='Active')\r\nas x WHERE RowNum >(6 * (@pNo - 1))";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                cmd.Parameters.AddWithValue("@NoOfItems", SqlDbType.Int).Value = 16;
                cmd.Parameters.AddWithValue("@pNo", SqlDbType.Int).Value = PageNo;

                DataTable dt = new DataTable();
                sda.Fill(dt);
                blogs = (from DataRow dr in dt.Rows
                         select new Blogs()
                         {
                             Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                             BlogCategory = Convert.ToString(dr["BlogCategory"]),
                             BlogAuthor = Convert.ToString(dr["BlogAuthor"]),
                             BlogName = Convert.ToString(dr["BlogName"]),
                             BlogUrl = Convert.ToString(dr["BlogUrl"]),
                             PostedOn = Convert.ToDateTime(Convert.ToString(dr["PostedOn"])),
                             PageTitle = Convert.ToString(dr["PageTitle"]),
                             MetaKeys = Convert.ToString(dr["MetaKeys"]),
                             MetaDesc = Convert.ToString(dr["MetaDesc"]),
                             ShortDesc = Convert.ToString(dr["ShortDesc"]),
                             Sources = Convert.ToString(dr["Sources"]),
                             FullDesc = Convert.ToString(dr["FullDesc"]),
                             SmallImg = Convert.ToString(dr["SmallImg"]),
                             BigImg = Convert.ToString(dr["BigImg"]),
                             AddedBy = Convert.ToString(dr["AddedBy"]),
                             AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                             AddedIP = Convert.ToString(dr["AddedIP"]),
                             Status = Convert.ToString(dr["Status"]),
                             TotalCount = Convert.ToString(dr["TotalCount"]),
                         }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllBlog", ex.Message);
        }
        return blogs;
    }

    public static List<Blogs> GetAllBlogByCatWithPagination(SqlConnection conGV, int PageNo, string cat)
    {
        List<Blogs> blogs = new List<Blogs>();
        try
        {
            string query = "Select top (@NoOfItems) * from (select ROW_NUMBER() OVER(Order by TRY_CONVERT(DATE, PostedOn) DESC) RowNum, (Select Count(Id) \r\nfrom blogs where status='Active' and BlogCategory=@cat) as\r\nTotalCount,* from  blogs where status='Active' and BlogCategory=@cat)\r\nas x WHERE RowNum >(6 * (@pNo - 1))";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                cmd.Parameters.AddWithValue("@NoOfItems", SqlDbType.Int).Value = 16;
                cmd.Parameters.AddWithValue("@pNo", SqlDbType.Int).Value = PageNo;
                cmd.Parameters.AddWithValue("@cat", SqlDbType.NVarChar).Value = cat;


                DataTable dt = new DataTable();
                sda.Fill(dt);
                blogs = (from DataRow dr in dt.Rows
                         select new Blogs()
                         {
                             Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                             BlogCategory = Convert.ToString(dr["BlogCategory"]),
                             BlogAuthor = Convert.ToString(dr["BlogAuthor"]),
                             BlogName = Convert.ToString(dr["BlogName"]),
                             BlogUrl = Convert.ToString(dr["BlogUrl"]),
                             PostedOn = Convert.ToDateTime(Convert.ToString(dr["PostedOn"])),
                             PageTitle = Convert.ToString(dr["PageTitle"]),
                             MetaKeys = Convert.ToString(dr["MetaKeys"]),
                             MetaDesc = Convert.ToString(dr["MetaDesc"]),
                             ShortDesc = Convert.ToString(dr["ShortDesc"]),
                             Sources = Convert.ToString(dr["Sources"]),
                             FullDesc = Convert.ToString(dr["FullDesc"]),
                             SmallImg = Convert.ToString(dr["SmallImg"]),
                             BigImg = Convert.ToString(dr["BigImg"]),
                             AddedBy = Convert.ToString(dr["AddedBy"]),
                             AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                             AddedIP = Convert.ToString(dr["AddedIP"]),
                             Status = Convert.ToString(dr["Status"]),
                             TotalCount = Convert.ToString(dr["TotalCount"]),
                         }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllBlogByCatWithPagination", ex.Message);
        }
        return blogs;
    }

    public static List<Blogs> GetAllBlogMapped(SqlConnection conGV, string ids)
    {
        List<Blogs> blogs = new List<Blogs>();
        try
        {
            string query = "Select *,(Select Top 1 UserName From CreateUser Where UserGuid=Blogs.AddedBy) as AddedBy1  from Blogs where Status='Active' and Id in (" + ids.TrimEnd(',').Trim() + ")";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);

                DataTable dt = new DataTable();
                sda.Fill(dt);
                blogs = (from DataRow dr in dt.Rows
                         select new Blogs()
                         {
                             Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                             BlogCategory = Convert.ToString(dr["BlogCategory"]),
                             BlogAuthor = Convert.ToString(dr["BlogAuthor"]),
                             BlogName = Convert.ToString(dr["BlogName"]),
                             BlogUrl = Convert.ToString(dr["BlogUrl"]),
                             PostedOn = Convert.ToDateTime(Convert.ToString(dr["PostedOn"])),
                             PageTitle = Convert.ToString(dr["PageTitle"]),
                             MetaKeys = Convert.ToString(dr["MetaKeys"]),
                             MetaDesc = Convert.ToString(dr["MetaDesc"]),
                             ShortDesc = Convert.ToString(dr["ShortDesc"]),
                             Sources = Convert.ToString(dr["Sources"]),
                             FullDesc = Convert.ToString(dr["FullDesc"]),
                             SmallImg = Convert.ToString(dr["SmallImg"]),
                             BigImg = Convert.ToString(dr["BigImg"]),
                             AddedBy = Convert.ToString(dr["AddedBy1"]),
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
    /// Get a single  blog for a partcular id
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="id">Blog Id</param>
    /// <returns>Get a single blog</returns>
    public static List<Blogs> GetBlog(SqlConnection conGV, int id)
    {
        List<Blogs> blogs = new List<Blogs>();
        try
        {
            string query = "Select * from Blogs Where Status='Active' and Id=@Id";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = id;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                blogs = (from DataRow dr in dt.Rows
                         select new Blogs()
                         {
                             Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                             BlogCategory = Convert.ToString(dr["BlogCategory"]),
                             BlogAuthor = Convert.ToString(dr["BlogAuthor"]),
                             BlogName = Convert.ToString(dr["BlogName"]),
                             BlogUrl = Convert.ToString(dr["BlogUrl"]),
                             PostedOn = Convert.ToDateTime(Convert.ToString(dr["PostedOn"])),
                             PageTitle = Convert.ToString(dr["PageTitle"]),
                             MetaKeys = Convert.ToString(dr["MetaKeys"]),
                             MetaDesc = Convert.ToString(dr["MetaDesc"]),
                             ShortDesc = Convert.ToString(dr["ShortDesc"]),
                             Sources = Convert.ToString(dr["Sources"]),
                             FullDesc = Convert.ToString(dr["FullDesc"]),
                             SmallImg = Convert.ToString(dr["SmallImg"]),
                             BigImg = Convert.ToString(dr["BigImg"]),
                             AddedBy = Convert.ToString(dr["AddedBy"]),
                             AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                             AddedIP = Convert.ToString(dr["AddedIP"]),
                             Status = Convert.ToString(dr["Status"])
                         }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetBlog", ex.Message);
        }
        return blogs;
    }

    public static List<Blogs> GetBlogByUrl(SqlConnection conGV, string bUrl)
    {
        List<Blogs> blogs = new List<Blogs>();
        try
        {
            string query = "Select * from Blogs Where Status='Active' and (BlogUrl=@BlogUrl or BlogName=@BlogName)";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@BlogUrl", SqlDbType.NVarChar).Value = bUrl;
                cmd.Parameters.AddWithValue("@BlogName", SqlDbType.NVarChar).Value = bUrl;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                blogs = (from DataRow dr in dt.Rows
                         select new Blogs()
                         {
                             Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                             BlogCategory = Convert.ToString(dr["BlogCategory"]),
                             BlogAuthor = Convert.ToString(dr["BlogAuthor"]),
                             BlogName = Convert.ToString(dr["BlogName"]),
                             BlogUrl = Convert.ToString(dr["BlogUrl"]),
                             PostedOn = Convert.ToDateTime(Convert.ToString(dr["PostedOn"])),
                             PageTitle = Convert.ToString(dr["PageTitle"]),
                             MetaKeys = Convert.ToString(dr["MetaKeys"]),
                             MetaDesc = Convert.ToString(dr["MetaDesc"]),
                             ShortDesc = Convert.ToString(dr["ShortDesc"]),
                             Sources = Convert.ToString(dr["Sources"]),
                             FullDesc = Convert.ToString(dr["FullDesc"]),
                             SmallImg = Convert.ToString(dr["SmallImg"]),
                             BigImg = Convert.ToString(dr["BigImg"]),
                             AddedBy = Convert.ToString(dr["AddedBy"]),
                             AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                             AddedIP = Convert.ToString(dr["AddedIP"]),
                             Status = Convert.ToString(dr["Status"])
                         }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetBlog", ex.Message);
        }
        return blogs;
    }


    /// <summary>
    /// Get a single  blog for a partcular blog name or blog url
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="id">Blog Id</param>
    /// <returns>Get a single blog</returns>
    public static List<Blogs> GetBlogByName(SqlConnection conGV, string blog)
    {
        List<Blogs> blogs = new List<Blogs>();
        try
        {
            string query = "Select * from Blogs Where Status='Active' and (BlogUrl=@BlogUrl or BlogName=@BlogName)";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@BlogName", SqlDbType.NVarChar).Value = blog;
                cmd.Parameters.AddWithValue("@BlogUrl", SqlDbType.NVarChar).Value = blog;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                blogs = (from DataRow dr in dt.Rows
                         select new Blogs()
                         {
                             Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                             BlogCategory = Convert.ToString(dr["BlogCategory"]),
                             BlogAuthor = Convert.ToString(dr["BlogAuthor"]),
                             BlogName = Convert.ToString(dr["BlogName"]),
                             BlogUrl = Convert.ToString(dr["BlogUrl"]),
                             PostedOn = Convert.ToDateTime(Convert.ToString(dr["PostedOn"])),
                             PageTitle = Convert.ToString(dr["PageTitle"]),
                             MetaKeys = Convert.ToString(dr["MetaKeys"]),
                             MetaDesc = Convert.ToString(dr["MetaDesc"]),
                             ShortDesc = Convert.ToString(dr["ShortDesc"]),
                             Sources = Convert.ToString(dr["Sources"]),
                             FullDesc = Convert.ToString(dr["FullDesc"]),
                             SmallImg = Convert.ToString(dr["SmallImg"]),
                             BigImg = Convert.ToString(dr["BigImg"]),
                             AddedBy = Convert.ToString(dr["AddedBy"]),
                             AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                             AddedIP = Convert.ToString(dr["AddedIP"]),
                             Status = Convert.ToString(dr["Status"])
                         }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetBlog", ex.Message);
        }
        return blogs;
    }

    /// <summary>
    /// Insert an blog to database
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="cat">blog properties</param>
    /// <returns>No of rows excuted</returns>
    public static int WriteBlog(SqlConnection conGV, Blogs blog)
    {
        int result = 0;

        try
        {
            string query = "Insert Into Blogs (BlogCategory,BlogAuthor,BlogName,BlogUrl,PostedOn,PageTitle,MetaKeys,MetaDesc,Sources,ShortDesc,FullDesc,SmallImg,BigImg,AddedOn,AddedIP,AddedBy,Status) values(@BlogCategory,@BlogAuthor,@BlogName,@BlogUrl,@PostedOn,@PageTitle,@MetaKeys,@MetaDesc,@Sources,@ShortDesc,@FullDesc,@SmallImg,@BigImg,@AddedOn,@AddedIP,@AddedBy,@Status)";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@BlogCategory", SqlDbType.NVarChar).Value = blog.BlogCategory;
                cmd.Parameters.AddWithValue("@BlogName", SqlDbType.NVarChar).Value = blog.BlogName;
                cmd.Parameters.AddWithValue("@BlogAuthor", SqlDbType.NVarChar).Value = blog.BlogAuthor;
                cmd.Parameters.AddWithValue("@BlogUrl", SqlDbType.NVarChar).Value = blog.BlogUrl;
                cmd.Parameters.AddWithValue("@PostedOn", SqlDbType.NVarChar).Value = blog.PostedOn;
                cmd.Parameters.AddWithValue("@MetaKeys", SqlDbType.NVarChar).Value = blog.MetaKeys;
                cmd.Parameters.AddWithValue("@MetaDesc", SqlDbType.NVarChar).Value = blog.MetaDesc;
                cmd.Parameters.AddWithValue("@PageTitle", SqlDbType.NVarChar).Value = blog.PageTitle;
                cmd.Parameters.AddWithValue("@Sources", SqlDbType.NVarChar).Value = blog.Sources;
                cmd.Parameters.AddWithValue("@ShortDesc", SqlDbType.NVarChar).Value = blog.ShortDesc;
                cmd.Parameters.AddWithValue("@FullDesc", SqlDbType.NVarChar).Value = blog.FullDesc;
                cmd.Parameters.AddWithValue("@SmallImg", SqlDbType.NVarChar).Value = blog.SmallImg;
                cmd.Parameters.AddWithValue("@BigImg", SqlDbType.NVarChar).Value = blog.BigImg;
                cmd.Parameters.AddWithValue("@AddedBy", SqlDbType.NVarChar).Value = blog.AddedBy;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = blog.AddedOn;
                cmd.Parameters.AddWithValue("@AddedIP", SqlDbType.NVarChar).Value = blog.AddedIP;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = "Active";
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "InsertWriteBlogs", ex.Message);
        }
        return result;
    }

    /// <summary>
    /// Update an specific blog
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="cat">blog properties</param>
    /// <returns>No of rows executed</returns>
    public static int UpdateBlog(SqlConnection conGV, Blogs blog)
    {
        int result = 0;

        try
        {
            string query = "Update Blogs Set BlogCategory=@BlogCategory,BlogAuthor=@BlogAuthor,BlogName=@BlogName,BlogUrl=@BlogUrl,PostedOn=@PostedOn,PageTitle=@PageTitle,MetaKeys=@MetaKeys,MetaDesc=@MetaDesc,Sources=@Sources,ShortDesc=@ShortDesc,FullDesc=@FullDesc,SmallImg=@SmallImg,BigImg=@BigImg,AddedOn=@AddedOn,AddedIP=@AddedIP,AddedBy=@AddedBy,Status=@Status Where Id =@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = blog.Id;
                cmd.Parameters.AddWithValue("@BlogName", SqlDbType.NVarChar).Value = blog.BlogName;
                cmd.Parameters.AddWithValue("@BlogCategory", SqlDbType.NVarChar).Value = blog.BlogCategory;
                cmd.Parameters.AddWithValue("@BlogAuthor", SqlDbType.NVarChar).Value = blog.BlogAuthor;
                cmd.Parameters.AddWithValue("@BlogUrl", SqlDbType.NVarChar).Value = blog.BlogUrl;
                cmd.Parameters.AddWithValue("@PostedOn", SqlDbType.NVarChar).Value = blog.PostedOn;
                cmd.Parameters.AddWithValue("@MetaKeys", SqlDbType.NVarChar).Value = blog.MetaKeys;
                cmd.Parameters.AddWithValue("@MetaDesc", SqlDbType.NVarChar).Value = blog.MetaDesc;
                cmd.Parameters.AddWithValue("@PageTitle", SqlDbType.NVarChar).Value = blog.PageTitle;
                cmd.Parameters.AddWithValue("@Sources", SqlDbType.NVarChar).Value = blog.Sources;
                cmd.Parameters.AddWithValue("@ShortDesc", SqlDbType.NVarChar).Value = blog.ShortDesc;
                cmd.Parameters.AddWithValue("@FullDesc", SqlDbType.NVarChar).Value = blog.FullDesc;
                cmd.Parameters.AddWithValue("@SmallImg", SqlDbType.NVarChar).Value = blog.SmallImg;
                cmd.Parameters.AddWithValue("@BigImg", SqlDbType.NVarChar).Value = blog.BigImg;
                cmd.Parameters.AddWithValue("@AddedBy", SqlDbType.NVarChar).Value = blog.AddedBy;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = blog.AddedOn;
                cmd.Parameters.AddWithValue("@AddedIP", SqlDbType.NVarChar).Value = blog.AddedIP;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = "Active";
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateBlog", ex.Message);
        }
        return result;
    }

    /// <summary>
    /// Delete a specific blog (Update status as delete)
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="cat">blog properties</param>
    /// <returns>No of rows executed</returns>
    public static int DeleteBlog(SqlConnection conGV, Blogs cat)
    {
        int result = 0;

        try
        {
            string query = "Update Blogs Set Status=@Status,AddedBy=@AddedBy, AddedOn=@AddedOn, AddedIP=@AddedIP Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = cat.Id;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = "Deleted";
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = cat.AddedOn;
                cmd.Parameters.AddWithValue("@AddedBy", SqlDbType.NVarChar).Value = cat.AddedBy;
                cmd.Parameters.AddWithValue("@AddedIP", SqlDbType.NVarChar).Value = cat.AddedIP;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteBlog", ex.Message);
        }
        return result;
    }
    #endregion
}

public class BlogArticle
{
    public int Id { get; set; }
    public string BlogId { get; set; }
    public string ArticleTitle { get; set; }
    public string ArticleDescription { get; set; }
    public string AddedBy { get; set; }
    public DateTime AddedOn { get; set; }
    public string AddedIp { get; set; }
    public string Status { get; set; }


    #region Admin BlogArticle region

    /// <summary>
    /// Get all blog images from table
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <param name="pid">product id</param>
    /// <returns>All blog image rows</returns>
    public static List<BlogArticle> GetBlogArticles(SqlConnection conGV, string pid)
    {
        List<BlogArticle> products = new List<BlogArticle>();
        try
        {
            string query = "Select * from BlogArticle where BlogId=@BlogId Order by Id desc ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                cmd.Parameters.AddWithValue("@BlogId", SqlDbType.NVarChar).Value = pid;
                DataTable dt = new DataTable();
                sda.Fill(dt);
                products = (from DataRow dr in dt.Rows
                            select new BlogArticle()
                            {
                                Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                BlogId = Convert.ToString(dr["BlogId"]),
                                ArticleTitle = Convert.ToString(dr["ArticleTitle"]),
                                ArticleDescription = Convert.ToString(dr["ArticleDescription"]),
                                AddedIp = Convert.ToString(dr["AddedIp"]),
                                AddedBy = Convert.ToString(dr["AddedBy"]),
                                Status = Convert.ToString(dr["Status"]),
                                AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"]))
                            }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllBlogImage", ex.Message);
        }
        return products;
    }

    public static List<BlogArticle> GetAllBlogArticles(SqlConnection conGV)
    {
        List<BlogArticle> products = new List<BlogArticle>();
        try
        {
            string query = "Select * from BlogArticle where Status='Active' Order by Id desc ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                products = (from DataRow dr in dt.Rows
                            select new BlogArticle()
                            {
                                Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                BlogId = Convert.ToString(dr["BlogId"]),
                                ArticleTitle = Convert.ToString(dr["ArticleTitle"]),
                                ArticleDescription = Convert.ToString(dr["ArticleDescription"]),
                                AddedIp = Convert.ToString(dr["AddedIp"]),
                                AddedBy = Convert.ToString(dr["AddedBy"]),
                                AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"]))
                            }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllBlogImage", ex.Message);
        }
        return products;
    }

    /// <summary>
    /// Insert images to blog gallery table
    /// </summary>
    /// <param name="conGV"></param>
    /// <param name="pro">blog gallery properties</param>
    /// <returns>No of rows executed</returns>
    public static int InsertBlogArticle(SqlConnection conGV, BlogArticle pro)
    {
        int result = 0;

        try
        {
            string query = "Insert Into BlogArticle (BlogId,ArticleTitle,ArticleDescription,AddedBy,AddedOn,AddedIp,Status) values(@BlogId,@ArticleTitle,@ArticleDescription,@AddedBy,@AddedOn,@AddedIp,@Status) ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@BlogId", SqlDbType.NVarChar).Value = pro.BlogId;
                cmd.Parameters.AddWithValue("@ArticleTitle", SqlDbType.NVarChar).Value = pro.ArticleTitle;
                cmd.Parameters.AddWithValue("@ArticleDescription", SqlDbType.NVarChar).Value = pro.ArticleDescription;
                cmd.Parameters.AddWithValue("@AddedBy", SqlDbType.NVarChar).Value = pro.AddedBy;
                cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.NVarChar).Value = pro.AddedIp;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = pro.AddedOn;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = pro.Status;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "InsertBlogArticle", ex.Message);
        }
        return result;
    }

    public static int UpdateBlogArticle(SqlConnection conGV, BlogArticle pro)
    {
        int result = 0;

        try
        {
            string query = "Update BlogArticle set BlogId=@BlogId,ArticleTitle=@ArticleTitle,ArticleDescription=@ArticleDescription,AddedBy=@AddedBy,AddedOn=@AddedOn,AddedIp=@AddedIp,Status=@Status where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = pro.Id;
                cmd.Parameters.AddWithValue("@BlogId", SqlDbType.NVarChar).Value = pro.BlogId;
                cmd.Parameters.AddWithValue("@ArticleTitle", SqlDbType.NVarChar).Value = pro.ArticleTitle;
                cmd.Parameters.AddWithValue("@ArticleDescription", SqlDbType.NVarChar).Value = pro.ArticleDescription;
                cmd.Parameters.AddWithValue("@AddedBy", SqlDbType.NVarChar).Value = pro.AddedBy;
                cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.NVarChar).Value = pro.AddedIp;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = pro.AddedOn;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = pro.Status;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateBlogArticle", ex.Message);
        }
        return result;
    }
    /// <summary>
    /// Delete images from BlogGallery table
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="id">id of the row</param>
    /// <returns>no of rows executed</returns>
    public static int DeleteBlogArticle(SqlConnection conGV, BlogArticle cat)
    {
        int result = 0;

        try
        {
            string query = "Update BlogArticle Set Status=@Status,AddedBy=@AddedBy,AddedOn=@AddedOn,AddedIP=@AddedIP Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = cat.Id;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = "Deleted";
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = cat.AddedOn;
                cmd.Parameters.AddWithValue("@AddedBy", SqlDbType.NVarChar).Value = cat.AddedBy;
                cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.NVarChar).Value = cat.AddedIp;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteBlogArticle", ex.Message);
        }
        return result;
    }
    #endregion
}