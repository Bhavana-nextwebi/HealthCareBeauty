using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for HomePageFAQs
/// </summary>
public class HomePageFAQs
{
    public HomePageFAQs()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    public int Id { get; set; }
    public string Question { get; set; }
    public string Answer { get; set; }
    public string AddedBy { get; set; }
    public DateTime AddedOn { get; set; }
    public string AddedIp { get; set; }
    public string Status { get; set; }

    #region Admin Home Page FAQ Region

    /// <summary>
    /// Get all active home page FAQs from database
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <returns>List of home page FAQs</returns>
    public static List<HomePageFAQs> GetAllHomePageFAQs(SqlConnection conGV)
    {
        List<HomePageFAQs> faqs = new List<HomePageFAQs>();
        try
        {
            string query = "SELECT *, (SELECT TOP 1 UserName FROM CreateUser WHERE UserGuid = HomePageFAQs.AddedBy) AS AddedBy1 " +
                           "FROM HomePageFAQs WHERE Status = 'Active' ORDER BY Id";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                faqs = (from DataRow dr in dt.Rows
                        select new HomePageFAQs()
                        {
                            Id = Convert.ToInt32(dr["Id"]),
                            Question = Convert.ToString(dr["Question"]),
                            Answer = Convert.ToString(dr["Answer"]),
                            AddedBy = Convert.ToString(dr["AddedBy1"]),
                            AddedOn = Convert.ToDateTime(dr["AddedOn"]),
                            AddedIp = Convert.ToString(dr["AddedIp"]),
                            Status = Convert.ToString(dr["Status"])
                        }).ToList();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllHomePageFAQs", ex.Message);
        }
        return faqs;
    }

    /// <summary>
    /// Insert a new home page FAQ to database
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="faq">HomePageFAQs properties</param>
    /// <returns>Number of rows affected</returns>
    public static int InsertHomePageFAQ(SqlConnection conGV, HomePageFAQs faq)
    {
        int result = 0;
        try
        {
            string query = "INSERT INTO HomePageFAQs (Question, Answer, AddedBy, AddedOn, AddedIp, Status) " +
                           "VALUES (@Question, @Answer, @AddedBy, @AddedOn, @AddedIp, @Status)";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Question", faq.Question);
                cmd.Parameters.AddWithValue("@Answer", faq.Answer);
                cmd.Parameters.AddWithValue("@AddedBy", faq.AddedBy);
                cmd.Parameters.AddWithValue("@AddedOn", faq.AddedOn);
                cmd.Parameters.AddWithValue("@AddedIp", faq.AddedIp);
                cmd.Parameters.AddWithValue("@Status", "Active");
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "InsertHomePageFAQ", ex.Message);
        }
        return result;
    }

    /// <summary>
    /// Update an existing home page FAQ
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="faq">HomePageFAQs properties</param>
    /// <returns>Number of rows affected</returns>
    public static int UpdateHomePageFAQ(SqlConnection conGV, HomePageFAQs faq)
    {
        int result = 0;
        try
        {
            string query = "UPDATE HomePageFAQs " +
                           "SET Question = @Question, Answer = @Answer, AddedBy = @AddedBy, " +
                           "AddedOn = @AddedOn, AddedIp = @AddedIp, Status = @Status " +
                           "WHERE Id = @Id";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", faq.Id);
                cmd.Parameters.AddWithValue("@Question", faq.Question);
                cmd.Parameters.AddWithValue("@Answer", faq.Answer);
                cmd.Parameters.AddWithValue("@AddedBy", faq.AddedBy);
                cmd.Parameters.AddWithValue("@AddedOn", faq.AddedOn);
                cmd.Parameters.AddWithValue("@AddedIp", faq.AddedIp);
                cmd.Parameters.AddWithValue("@Status", "Active");
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateHomePageFAQ", ex.Message);
        }
        return result;
    }

    /// <summary>
    /// Delete (soft delete) a home page FAQ by updating status
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="faq">HomePageFAQs properties</param>
    /// <returns>Number of rows affected</returns>
    public static int DeleteHomePageFAQ(SqlConnection conGV, HomePageFAQs faq)
    {
        int result = 0;
        try
        {
            string query = "UPDATE HomePageFAQs " +
                           "SET Status = @Status, AddedOn = @AddedOn, " +
                           "AddedIp = @AddedIp, AddedBy = @AddedBy " +
                           "WHERE Id = @Id";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", faq.Id);
                cmd.Parameters.AddWithValue("@Status", "Deleted");
                cmd.Parameters.AddWithValue("@AddedOn", faq.AddedOn);
                cmd.Parameters.AddWithValue("@AddedIp", faq.AddedIp);
                cmd.Parameters.AddWithValue("@AddedBy", faq.AddedBy);
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteHomePageFAQ", ex.Message);
        }
        return result;
    }
    #endregion
}