using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for Contact
/// </summary>
public class Contact
{
    public Contact()
    {
        //
        // TODO: Add constructor logic here
        //
    }


    public int Id { get; set; } 
    public string UserName { get; set; }
    public string EmailId { get; set; }
    public string Subjects { get; set; }
    public string Product { get; set; }
    public string Comments { get; set; }
    public DateTime AddedOn { get; set; }
    public DateTime EnquiredOn { get; set; }
    public string AddedIp { get; set; }
    public string Status { get; set; }
    public string PhoneNo { get; set; }
    public string Area { get; set; }
    public string City { get; set; }
    public string CCode { get; set; }
    public string Country { get; set; }
    public string SourcePage { get; set; }
    public string ESource { get; set; }
    public string AddedBy { get; set; }
    public string FollowedBy { get; set; }
    public string RecallDate { get; set; }
    public string RecallTime { get; set; }

    #region Contact region

    /// <summary>
    /// Get all Contact from db 
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <returns>All list</returns>
    public static List<Contact> GetAllContact(SqlConnection conGV)
    {
        List<Contact> zips = new List<Contact>();
        try
        {
            string query = "Select * from ContactUs where Status !='Deleted'  Order by Id Desc ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                zips = (from DataRow dr in dt.Rows
                        select new Contact()
                        {
                            Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                            UserName = Convert.ToString(dr["UserName"]),
                            Product = Convert.ToString(dr["Product"]),
                            EmailId = Convert.ToString(dr["EmailId"]),
                            PhoneNo = Convert.ToString(dr["PhoneNo"]),
                            RecallDate = Convert.ToString(dr["RecallDate"]),
                            Area = Convert.ToString(dr["Area"]), 
                            Country = Convert.ToString(dr["Country"]),
                            CCode = Convert.ToString(dr["CCode"]),
                            FollowedBy = Convert.ToString(dr["FollowedBy"]),
                            RecallTime = Convert.ToString(dr["RecallTime"]),
                            City = Convert.ToString(dr["City"]),
                            SourcePage = Convert.ToString(dr["SourcePage"]),
                            Subjects = Convert.ToString(dr["Subjects"]),
                            Comments = Convert.ToString(dr["Comments"]),
                            AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                            EnquiredOn = Convert.ToDateTime(Convert.ToString(dr["EnquiredOn"])),
                            AddedIp = Convert.ToString(dr["AddedIp"]),
                            ESource = Convert.ToString(dr["ESource"]),
                            AddedBy = Convert.ToString(dr["AddedBy"]),
                            Status = Convert.ToString(dr["Status"])
                        }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllContact", ex.Message);
        }
        return zips;
    }

    public static List<Contact> GetSingleContactDetails(SqlConnection conGV, string id)
    {
        List<Contact> zips = new List<Contact>();
        try
        {
            string query = "Select * from ContactUs where Status !='Deleted'  and Id=@Id Order by Id Desc ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = id;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                zips = (from DataRow dr in dt.Rows
                        select new Contact()
                        {
                            Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                            UserName = Convert.ToString(dr["UserName"]),
                            Product = Convert.ToString(dr["Product"]),
                            Area = Convert.ToString(dr["Area"]), 
                            CCode = Convert.ToString(dr["CCode"]),
                            Country = Convert.ToString(dr["Country"]),
                            FollowedBy = Convert.ToString(dr["FollowedBy"]),
                            RecallTime = Convert.ToString(dr["RecallTime"]),
                            EmailId = Convert.ToString(dr["EmailId"]),
                            PhoneNo = Convert.ToString(dr["PhoneNo"]),
                            City = Convert.ToString(dr["City"]),
                            SourcePage = Convert.ToString(dr["SourcePage"]),
                            Subjects = Convert.ToString(dr["Subjects"]),
                            RecallDate = Convert.ToString(dr["RecallDate"]),
                            Comments = Convert.ToString(dr["Comments"]),
                            AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                            EnquiredOn = Convert.ToDateTime(Convert.ToString(dr["EnquiredOn"])),
                            AddedIp = Convert.ToString(dr["AddedIp"]),
                            ESource = Convert.ToString(dr["ESource"]),
                            AddedBy = Convert.ToString(dr["AddedBy"]),
                            Status = Convert.ToString(dr["Status"])
                        }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllContact", ex.Message);
        }
        return zips;
    }

    /// <summary>
    /// Insert an Contact to database
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="cat">Contact properties</param>
    /// <returns>No of rows excuted</returns>
    public static int InsertContact(SqlConnection conGV, Contact con)
    {
        int result = 0;
        try
        {
            string query = "Insert Into ContactUs (Product,UserName,PhoneNo,EmailId,Subjects,City,Comments,SourcePage,AddedOn, AddedIp,Status,ESource,EnquiredOn) values(@Product,@UserName,@PhoneNo,@EmailId,@Subjects,@City,@Comments,@SourcePage,@AddedOn, @AddedIp,@Status,@ESource,@EnquiredOn) ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@UserName", SqlDbType.NVarChar).Value = con.UserName;
                cmd.Parameters.AddWithValue("@Product", SqlDbType.NVarChar).Value = con.Product; 
                cmd.Parameters.AddWithValue("@EmailId", SqlDbType.NVarChar).Value = con.EmailId;
                cmd.Parameters.AddWithValue("@PhoneNo", SqlDbType.NVarChar).Value = con.PhoneNo;
                cmd.Parameters.AddWithValue("@Subjects", SqlDbType.NVarChar).Value = con.Subjects;
                cmd.Parameters.AddWithValue("@SourcePage", SqlDbType.NVarChar).Value = con.SourcePage;
                cmd.Parameters.AddWithValue("@Comments", SqlDbType.NVarChar).Value = con.Comments;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = con.AddedOn;
                cmd.Parameters.AddWithValue("@EnquiredOn", SqlDbType.NVarChar).Value = con.EnquiredOn;
                cmd.Parameters.AddWithValue("@City", SqlDbType.NVarChar).Value = con.City;
                cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.NVarChar).Value = con.AddedIp;
                cmd.Parameters.AddWithValue("@ESource", SqlDbType.NVarChar).Value = con.ESource; 
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = con.Status;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "InsertContact", ex.Message);
        }
        return result;
    }


    public static int InsertContactAdmin(SqlConnection conGV, Contact con)
    {
        int result = 0;
        try
        {
            string query = "Insert Into ContactUs (Area,Country,FollowedBy,RecallTime,UserName,PhoneNo,EmailId,Subjects,City,Comments,SourcePage,AddedOn, AddedIp,Status,ESource,AddedBy,RecallDate) values(@Area,@Country,@FollowedBy,@RecallTime,@UserName,@PhoneNo,@EmailId,@Subjects,@City,@Comments,@SourcePage,@AddedOn, @AddedIp,@Status,@ESource,@AddedBy,@RecallDate) ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@UserName", SqlDbType.NVarChar).Value = con.UserName;
                //cmd.Parameters.AddWithValue("@Product", SqlDbType.NVarChar).Value = con.Product;
                cmd.Parameters.AddWithValue("@EmailId", SqlDbType.NVarChar).Value = con.EmailId;
                cmd.Parameters.AddWithValue("@PhoneNo", SqlDbType.NVarChar).Value = con.PhoneNo;
                cmd.Parameters.AddWithValue("@Subjects", SqlDbType.NVarChar).Value = con.Subjects;
                cmd.Parameters.AddWithValue("@SourcePage", SqlDbType.NVarChar).Value = con.SourcePage;
                cmd.Parameters.AddWithValue("@Comments", SqlDbType.NVarChar).Value = con.Comments;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = con.AddedOn;
                cmd.Parameters.AddWithValue("@RecallDate", SqlDbType.NVarChar).Value = con.RecallDate;
                //cmd.Parameters.AddWithValue("@EnquiredOn", SqlDbType.NVarChar).Value = con.EnquiredOn; 
                cmd.Parameters.AddWithValue("@Area", SqlDbType.NVarChar).Value = con.Area;
                //cmd.Parameters.AddWithValue("@CCode", SqlDbType.NVarChar).Value = con.CCode;
                cmd.Parameters.AddWithValue("@Country", SqlDbType.NVarChar).Value = con.Country;
                cmd.Parameters.AddWithValue("@FollowedBy", SqlDbType.NVarChar).Value = con.FollowedBy;
                cmd.Parameters.AddWithValue("@RecallTime", SqlDbType.NVarChar).Value = con.RecallTime;
                cmd.Parameters.AddWithValue("@City", SqlDbType.NVarChar).Value = con.City;
                cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.NVarChar).Value = con.AddedIp;
                cmd.Parameters.AddWithValue("@ESource", SqlDbType.NVarChar).Value = con.ESource;
                cmd.Parameters.AddWithValue("@AddedBy", SqlDbType.NVarChar).Value = con.AddedBy;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = con.Status;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "InsertContact", ex.Message);
        }
        return result;
    }

    public static int UpdateContact(SqlConnection conGV, Contact con)
    {
        int result = 0;
        try
        {
            string query = "Update ContactUs Set FollowedBy=@FollowedBy,Area=@Area,Country=@Country, RecallTime=@RecallTime,UserName=@UserName,RecallDate=@RecallDate,PhoneNo=@PhoneNo,EmailId=@EmailId,City=@City,Comments=@Comments, AddedOn=@AddedOn,ESource=@ESource  Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = con.Id;
                cmd.Parameters.AddWithValue("@UserName", SqlDbType.NVarChar).Value = con.UserName;
                cmd.Parameters.AddWithValue("@EmailId", SqlDbType.NVarChar).Value = con.EmailId;
                cmd.Parameters.AddWithValue("@PhoneNo", SqlDbType.NVarChar).Value = con.PhoneNo;
                cmd.Parameters.AddWithValue("@Comments", SqlDbType.NVarChar).Value = con.Comments;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = con.AddedOn;
                cmd.Parameters.AddWithValue("@RecallDate", SqlDbType.NVarChar).Value = con.RecallDate;
                cmd.Parameters.AddWithValue("@RecallTime", SqlDbType.NVarChar).Value = con.RecallTime; 
                cmd.Parameters.AddWithValue("@Area", SqlDbType.NVarChar).Value = con.Area;
                cmd.Parameters.AddWithValue("@FollowedBy", SqlDbType.NVarChar).Value = con.FollowedBy;
                cmd.Parameters.AddWithValue("@City", SqlDbType.NVarChar).Value = con.City;
                //cmd.Parameters.AddWithValue("@CCode", SqlDbType.NVarChar).Value = con.CCode;
                cmd.Parameters.AddWithValue("@Country", SqlDbType.NVarChar).Value = con.Country;
                cmd.Parameters.AddWithValue("@ESource", SqlDbType.NVarChar).Value = con.ESource;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "InsertContact", ex.Message);
        }
        return result;
    }

    public static int ChangeContactStatus(SqlConnection conGV, Contact con)
    {
        int result = 0;

        try
        {
            string query = "Update ContactUs Set Status=@Status,RecallDate=@RecallDate,RecallTime=@RecallTime, AddedOn=@AddedOn,AddedBy=@AddedBy, AddedIp=@AddedIp Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = con.Id;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = con.Status;
                cmd.Parameters.AddWithValue("@RecallDate", SqlDbType.NVarChar).Value = con.RecallDate;
                cmd.Parameters.AddWithValue("@RecallTime", SqlDbType.NVarChar).Value = con.RecallTime;
                cmd.Parameters.AddWithValue("@AddedBy", SqlDbType.NVarChar).Value = con.AddedBy;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = con.AddedOn;
                cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.NVarChar).Value = con.AddedIp;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "ChangeContactStatus", ex.Message);
        }
        return result;
    }

    /// <summary>
    /// Delete a specific Contact (Update Contact as delete)
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="cat">zip properties</param>
    /// <returns>No of rows executed</returns>
    public static int DeleteContactOrArchive(SqlConnection conGV, Contact con)
    {
        int result = 0;

        try
        {
            string query = "Update ContactUs Set Status=@Status, AddedOn=@AddedOn, AddedIp=@AddedIp Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = con.Id;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = con.Status;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = con.AddedOn;
                cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.NVarChar).Value = con.AddedIp;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteContact", ex.Message);
        }
        return result;
    }
    #endregion

}



public class LeadTimeLine
{
    public int Id { get; set; }
    public string TimelineGuid { get; set; }
    public string LeadId { get; set; }
    public string TimelineType { get; set; }
    public string Comments { get; set; }
    public string AddedBy { get; set; }
    public string Status { get; set; }
    public string AddedIp { get; set; }
    public DateTime AddedOn { get; set; }

    #region complinace updates
    public static int InsertLeadTimeLine(SqlConnection conGV, LeadTimeLine comp)
    {
        int result = 0;
        try
        {
            string query = "Insert Into LeadTimeLine (TimelineGuid,LeadId,TimelineType,Comments,AddedOn,AddedIp, AddedBy,Status) values(@TimelineGuid,@LeadId,@TimelineType,@Comments,@AddedOn,@AddedIp, @AddedBy,@Status) ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@AddedBy", SqlDbType.NVarChar).Value = comp.AddedBy;
                cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.NVarChar).Value = comp.AddedIp;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = comp.AddedOn;
                cmd.Parameters.AddWithValue("@TimelineType", SqlDbType.NVarChar).Value = comp.TimelineType;
                cmd.Parameters.AddWithValue("@LeadId", SqlDbType.NVarChar).Value = comp.LeadId;
                cmd.Parameters.AddWithValue("@TimelineGuid", SqlDbType.NVarChar).Value = comp.TimelineGuid;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = comp.Status;
                cmd.Parameters.AddWithValue("@Comments", SqlDbType.NVarChar).Value = comp.Comments;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "InsertCompliance", ex.Message);
        }
        return result;
    }

    public static List<LeadTimeLine> GetAllLeadTimeLine(SqlConnection conGV, string compId)
    {
        List<LeadTimeLine> categories = new List<LeadTimeLine>();
        try
        {
            string query = "Select *, (Select top 1 UserName From CreateUser Where UserGuid=LeadTimeLine.AddedBy) as AddedBy1 from LeadTimeLine where Status !='Deleted' and LeadId=@LeadId";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@LeadId", SqlDbType.NVarChar).Value = compId;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                categories = (from DataRow dr in dt.Rows
                              select new LeadTimeLine()
                              {
                                  Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                  AddedBy = Convert.ToString(dr["AddedBy1"]),
                                  AddedIp = Convert.ToString(dr["AddedIp"]),
                                  Comments = Convert.ToString(dr["Comments"]),
                                  TimelineGuid = Convert.ToString(dr["TimelineGuid"]),
                                  LeadId = Convert.ToString(dr["LeadId"]),
                                  TimelineType = Convert.ToString(dr["TimelineType"]),
                                  AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                  Status = Convert.ToString(dr["Status"])
                              }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllLeadTimeLine", ex.Message);
        }
        return categories;
    }

    public static int DeleteLeadUpdate(SqlConnection conGV, LeadTimeLine comp)
    {
        int result = 0;

        try
        {
            string query = "Update LeadTimeLine Set Status=@Status, AddedOn=@AddedOn Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = comp.Id;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = "Deleted";
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = comp.AddedOn;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteLeadUpdate", ex.Message);
        }
        return result;
    }

    #endregion

}

public class LeadDocs
{
    public int Id { get; set; }
    public string LeadId { get; set; }
    public string TimelineId { get; set; }
    public string Docs { get; set; }

    #region complinace documents
    public static int InsertLeadDocs(SqlConnection conGV, LeadDocs comp)
    {
        int result = 0;

        try
        {
            string query = "Insert Into LeadDocs (LeadId,TimelineId,Docs) values(@LeadId,@TimelineId,@Docs) ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@LeadId", SqlDbType.NVarChar).Value = comp.LeadId;
                cmd.Parameters.AddWithValue("@TimelineId", SqlDbType.NVarChar).Value = comp.TimelineId;
                cmd.Parameters.AddWithValue("@Docs", SqlDbType.NVarChar).Value = comp.Docs;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "InsertLead", ex.Message);
        }
        return result;
    }

    public static List<LeadDocs> GetAllLeadDocsById(SqlConnection conGV, string id)
    {
        List<LeadDocs> categories = new List<LeadDocs>();
        try
        {
            string query = "Select * from LeadDocs where Id in (" + id + ")";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Ids", SqlDbType.NVarChar).Value = id;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                categories = (from DataRow dr in dt.Rows
                              select new LeadDocs()
                              {
                                  Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                  Docs = Convert.ToString(dr["Docs"]),
                                  TimelineId = Convert.ToString(dr["TimelineId"]),
                                  LeadId = Convert.ToString(dr["LeadId"]),
                              }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllLeadDocs", ex.Message);
        }
        return categories;
    }

    public static List<LeadDocs> GetAllLeadDocs(SqlConnection conGV, string compId, string TimelineId)
    {
        List<LeadDocs> categories = new List<LeadDocs>();
        try
        {
            string query = "Select * from LeadDocs where LeadId=@LeadId and TimelineId=@TimelineId";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@TimelineId", SqlDbType.NVarChar).Value = TimelineId;
                cmd.Parameters.AddWithValue("@LeadId", SqlDbType.NVarChar).Value = compId;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                categories = (from DataRow dr in dt.Rows
                              select new LeadDocs()
                              {
                                  Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                  Docs = Convert.ToString(dr["Docs"]),
                                  TimelineId = Convert.ToString(dr["TimelineId"]),
                                  LeadId = Convert.ToString(dr["LeadId"]),
                              }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllLeadDocs", ex.Message);
        }
        return categories;
    }

    public static List<LeadMailDocs> GetAllLeadDocsForMail(SqlConnection conGV, string compId)
    {
        List<LeadMailDocs> categories = new List<LeadMailDocs>();
        try
        {
            string query = "Select AddedOn, TimelineGuid From LeadTimeLine where LeadId=@LeadId order by AddedOn desc";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@LeadId", SqlDbType.NVarChar).Value = compId;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                categories = (from DataRow dr in dt.Rows
                              select new LeadMailDocs()
                              {
                                  DocTime = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])).ToString("dd MMM yyyy hh:mm tt"),
                                  docs = GetAllLeadDocs(conGV, compId, Convert.ToString(dr["TimelineGuid"]))
                              }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllLeadDocsForMail", ex.Message);
        }
        return categories;
    }

    public static int DeleteLeadDoc(SqlConnection conGV, string id)
    {
        int result = 0;
        try
        {
            string query = "Delete From LeadDocs Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.Int).Value = Convert.ToInt32(id);
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteLeadDoc", ex.Message);
        }
        return result;
    }

    #endregion
}

public class LeadMailDocs
{
    public string DocTime { get; set; }
    public List<LeadDocs> docs { get; set; }
}