using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

public class AboutHealthcare
{
    #region AboutHealthcare Properties
    public int Id { get; set; }
    public string AboutHc { get; set; }
    public string AddedBy { get; set; }
    public DateTime AddedOn { get; set; }
    public string AddedIp { get; set; }
    #endregion
    #region AboutHealthcare Methods
    public static List<AboutHealthcare> GetAboutHealthcare(SqlConnection conGV)
    {
        List<AboutHealthcare> products = new List<AboutHealthcare>();
        try
        {
            string query = "Select * from HealthcareAbout Order by Id desc";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                products = (from DataRow dr in dt.Rows
                            select new AboutHealthcare()
                            {
                                Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                AboutHc = Convert.ToString(dr["AboutHc"])
                            }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAboutHealthcare", ex.Message);
        }
        return products;
    }
    public static int InsertAboutHealthcare(SqlConnection conGV, AboutHealthcare pro)
    {
        int result = 0;

        try
        {
            string query = "Insert Into HealthcareAbout (AboutHc,AddedBy,AddedOn,AddedIp) values(@AboutHc,@AddedBy,@AddedOn,@AddedIp)";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@AboutHc", SqlDbType.NVarChar).Value = pro.AboutHc;
                cmd.Parameters.AddWithValue("@AddedBy", SqlDbType.NVarChar).Value = pro.AddedBy;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = CommonClass.ISTINIDAtime();
                cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.NVarChar).Value = CommonClass.IPAddress();
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "InsertAboutHealthcare", ex.Message);
        }
        return result;
    }
    public static int UpdateAboutHealthcare(SqlConnection conGV, AboutHealthcare pro)
    {
        int result = 0;
        try
        {
            string query = "update HealthcareAbout set AboutHc=@AboutHc,AddedBy=@AddedBy,AddedOn=@AddedOn,AddedIp=@AddedIp";
            SqlCommand cmd = new SqlCommand(query, conGV);
            cmd.Parameters.AddWithValue("@AboutHc", SqlDbType.NVarChar).Value = pro.AboutHc;
            cmd.Parameters.AddWithValue("@AddedBy", SqlDbType.NVarChar).Value = pro.AddedBy;
            cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = CommonClass.ISTINIDAtime();
            cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.NVarChar).Value = CommonClass.IPAddress();
            conGV.Open();
            result = cmd.ExecuteNonQuery();
            conGV.Close();
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateAboutHealthcare", ex.Message);
        }
        return result;
    }
    #endregion
}