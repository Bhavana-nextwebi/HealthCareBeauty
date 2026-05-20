using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for OutOfStockEnq
/// </summary>
public class OutOfStockEnq
{
    public OutOfStockEnq()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public int Id { get; set; }
    public string UserName { get; set; }
    public string Mobile { get; set; }
    public string SUrl { get; set; }
    public DateTime AddedOn { get; set; }
    public string AddedIP { get; set; }

    public static List<OutOfStockEnq> BindAllRequests(SqlConnection conGV)
    {
        List<OutOfStockEnq> req = new List<OutOfStockEnq>();
        try
        {
            string query = "select *  from OutOfStockEnq Order by Id Desc";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                req = (from DataRow dr in dt.Rows
                          select new OutOfStockEnq()
                          {
                              Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                              AddedIP = Convert.ToString(dr["AddedIP"]),
                              Mobile = Convert.ToString(dr["Mobile"]),
                              SUrl = Convert.ToString(dr["SUrl"]),
                              AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                              UserName = Convert.ToString(dr["UserName"]) 
                          }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindAllRequests", ex.Message);
        }
        return req;
    }

    public static int InsertOutOfStockEnq(SqlConnection conGV, OutOfStockEnq rev)
    {
        int x = 0;
        try
        {
            SqlCommand cmd = new SqlCommand("Insert into OutOfStockEnq (UserName,Mobile,SUrl,AddedOn,AddedIP) values (@UserName,@Mobile,@SUrl,@AddedOn,@AddedIP)", conGV);
            cmd.Parameters.AddWithValue("@UserName", SqlDbType.NVarChar).Value = rev.UserName;
            cmd.Parameters.AddWithValue("@Mobile", SqlDbType.NVarChar).Value = rev.Mobile;
            cmd.Parameters.AddWithValue("@SUrl", SqlDbType.NVarChar).Value = rev.SUrl; 
            cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = TimeStamps.UTCTime();
            cmd.Parameters.AddWithValue("@AddedIP", SqlDbType.DateTime).Value = CommonModel.IPAddress();
            conGV.Open();
            x = cmd.ExecuteNonQuery();
            conGV.Close();
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "InsertOutOfStockEnq", ex.Message);
        }
        return x;
    }

    public static int DeleteOutOfStockEnq(SqlConnection conGV, string Id)
    {
        int x = 0;
        try
        {
            SqlCommand cmd = new SqlCommand("Delete From OutOfStockEnq Where Id=@Id", conGV);
            cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = Id; 
            conGV.Open();
            x = cmd.ExecuteNonQuery();
            conGV.Close();
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteOutOfStockEnq", ex.Message);
        }
        return x;
    }

}