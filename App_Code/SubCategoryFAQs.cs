using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

public class SubCategoryFAQs
{
    #region SubCategoryFAQs Properties
    public int Id { get; set; }
    public string Subcategory { get; set; }
    public string Question { get; set; }
    public string Answer { get; set; }
    public string AddedBy { get; set; }
    public DateTime AddedOn { get; set; }
    public string AddedIp { get; set; }
    public string Status { get; set; }
    #endregion

    #region SubCategoryFAQs Methods
    public static List<SubCategoryFAQs> GetAllSubCategoryFAQs(SqlConnection conGV,string subid)
    {
        List<SubCategoryFAQs> categories = new List<SubCategoryFAQs>();
        try
        {
            string query = "Select *, (Select Top 1 UserName From CreateUser Where UserGuid=SubCategoryFAQs.AddedBy) as AddedBy1 from SubCategoryFAQs where Status='Active' and SubCategory=@sub  Order by Id";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@sub", SqlDbType.NVarChar).Value = subid;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                categories = (from DataRow dr in dt.Rows
                              select new SubCategoryFAQs()
                              {
                                  Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                  Subcategory = Convert.ToString(dr["SubCategory"]),
                                  Question = Convert.ToString(dr["Question"]),
                                  Answer = Convert.ToString(dr["Answer"]),
                                  AddedBy = Convert.ToString(dr["AddedBy1"]),
                                  AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                  AddedIp = Convert.ToString(dr["AddedIp"]),
                                  Status = Convert.ToString(dr["Status"])
                              }).ToList();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllSubCategoryFAQs", ex.Message);
        }
        return categories;
    }
    public static int InsertSubCategoryFAQss(SqlConnection conGV, SubCategoryFAQs cat)
    {
        int result = 0;
        try
        {
            string query = "Insert Into SubCategoryFAQs (Subcategory,Question,Answer,AddedBy,AddedOn,AddedIp,Status) values (@Subcategory,@Question,@Answer,@AddedBy,@AddedOn,@AddedIp,@Status)";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Subcategory", SqlDbType.NVarChar).Value = cat.Subcategory;
                cmd.Parameters.AddWithValue("@Question", SqlDbType.NVarChar).Value = cat.Question;
                cmd.Parameters.AddWithValue("@Answer", SqlDbType.NVarChar).Value = cat.Answer;
                cmd.Parameters.AddWithValue("@AddedBy", SqlDbType.NVarChar).Value = cat.AddedBy;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = CommonClass.ISTINIDAtime();
                cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.NVarChar).Value = CommonClass.IPAddress();
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = "Active";
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "InsertSubCategoryFAQss", ex.Message);
        }
        return result;
    }
    public static int UpdateSubCategoryFAQs(SqlConnection conGV, SubCategoryFAQs cat)
    {
        int result = 0;
        try
        {
            string query = "Update SubCategoryFAQs Set Subcategory=@Subcategory,Question=@Question,Answer=@Answer,AddedBy=@AddedBy,AddedOn=@AddedOn,AddedIp=@AddedIp Where Id=@Id";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = cat.Id;
                cmd.Parameters.AddWithValue("@Subcategory", SqlDbType.NVarChar).Value = cat.Subcategory;
                cmd.Parameters.AddWithValue("@Question", SqlDbType.NVarChar).Value = cat.Question;
                cmd.Parameters.AddWithValue("@Answer", SqlDbType.NVarChar).Value = cat.Answer;
                cmd.Parameters.AddWithValue("@AddedBy", SqlDbType.NVarChar).Value = cat.AddedBy;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = CommonClass.ISTINIDAtime();
                cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.NVarChar).Value = CommonClass.IPAddress();
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateSubCategoryFAQs", ex.Message);
        }
        return result;
    }
    public static int DeleteSubCategoryFAQs(SqlConnection conGV, SubCategoryFAQs cat)
    {
        int result = 0;
        try
        {
            string query = "Update SubCategoryFAQs Set Status=@Status, AddedOn=@AddedOn, AddedIp=@AddedIp,AddedBy=@AddedBy Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = cat.Id;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = "Deleted";
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = CommonClass.ISTINIDAtime();
                cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.NVarChar).Value = CommonClass.IPAddress();
                cmd.Parameters.AddWithValue("@AddedBy", SqlDbType.NVarChar).Value = cat.AddedBy;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteSubCategoryFAQs", ex.Message);
        }
        return result;
    }
    #endregion
}