using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for UserDetails
/// </summary>
public class UserDetails
{
    public UserDetails()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public int Id { get; set; }
    public string UserGuid { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string EmailId { get; set; }
    public string Password { get; set; }
    public string ContactNo { get; set; }
    public string Education { get; set; }
    public string ProfileImage { get; set; }
    public string City { get; set; }
    public string Experience { get; set; }
    public string DOB { get; set; }
    public string Status { get; set; }
    public string FbId { get; set; }
    public string GoogleId { get; set; }
    public string Subscribed { get; set; }
    public string ForgotId { get; set; }
    public DateTime LastLoggedIn { get; set; }
    public DateTime AddedDateTime { get; set; }
    public string LastLoggedIp { get; set; }
    public string AddedIP { get; set; }
    public string AddedBy { get; set; }

    /// <summary>
    /// Register a new user to the site
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <param name="userDetails">Registration properties</param>
    /// <returns>No of rows excuted</returns>
    public static int CreateUser(SqlConnection conGV, UserDetails userDetails)
    {
        int x = 0;
        try
        {
            SqlCommand cmd = new SqlCommand("insert into UserDetails (Education, ProfileImage, City,Experience,UserGuid, FirstName,LastName,EmailId,ContactNo,Pwd,DOB,Status,FbId,GoogleId,Subscribed,ForgotId,AddedDateTime,AddedIP,AddedBy) values(@Education, @ProfileImage, @City,@Experience,@UserGuid,@FirstName,@LastName,@EmailId,@ContactNo,@Pwd,@DOB,@Status,@FbId,@GoogleId,@Subscribed,@ForgotId,@AddedDateTime,@AddedIP,@AddedBy)", conGV);
            cmd.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = userDetails.UserGuid;
            cmd.Parameters.AddWithValue("@Education", SqlDbType.NVarChar).Value = userDetails.Education;
            cmd.Parameters.AddWithValue("@City", SqlDbType.NVarChar).Value = userDetails.City;
            cmd.Parameters.AddWithValue("@ProfileImage", SqlDbType.NVarChar).Value = userDetails.ProfileImage;
            cmd.Parameters.AddWithValue("@Experience", SqlDbType.NVarChar).Value = userDetails.Experience;
            cmd.Parameters.AddWithValue("@FirstName", SqlDbType.NVarChar).Value = userDetails.FirstName;
            cmd.Parameters.AddWithValue("@LastName", SqlDbType.NVarChar).Value = userDetails.LastName;
            cmd.Parameters.AddWithValue("@EmailId", SqlDbType.NVarChar).Value = userDetails.EmailId;
            cmd.Parameters.AddWithValue("@ContactNo", SqlDbType.NVarChar).Value = userDetails.ContactNo;
            cmd.Parameters.AddWithValue("@Pwd", SqlDbType.NVarChar).Value = userDetails.Password;
            cmd.Parameters.AddWithValue("@DOB", SqlDbType.NVarChar).Value = userDetails.DOB;
            cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = userDetails.Status;
            cmd.Parameters.AddWithValue("@FbId", SqlDbType.NVarChar).Value = userDetails.FbId;
            cmd.Parameters.AddWithValue("@GoogleId", SqlDbType.NVarChar).Value = userDetails.GoogleId;
            cmd.Parameters.AddWithValue("@Subscribed", SqlDbType.NVarChar).Value = userDetails.Subscribed;
            cmd.Parameters.AddWithValue("@ForgotId", SqlDbType.NVarChar).Value = userDetails.ForgotId;
            cmd.Parameters.AddWithValue("@AddedDateTime", SqlDbType.NVarChar).Value = userDetails.AddedDateTime;
            cmd.Parameters.AddWithValue("@AddedIP", SqlDbType.NVarChar).Value = userDetails.AddedIP;
            cmd.Parameters.AddWithValue("@AddedBy", SqlDbType.NVarChar).Value = userDetails.AddedBy;
            conGV.Open();
            x = cmd.ExecuteNonQuery();
            conGV.Close();
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "RegisterUser", ex.Message);
        }
        return x;
    }

    /// <summary>
    /// Update logged in user details
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <param name="userDetails">Registration properties</param>
    /// <returns>No of rows excuted</returns>
    public static int UpdateUser(SqlConnection conGV, UserDetails userDetails)
    {
        int x = 0;
        try
        {
            SqlCommand cmd = new SqlCommand("Update UserDetails Set City=@City,Experience=@Experience,Education=@Education,FirstName=@FirstName,LastName=@LastName, DOB=@DOB,AddedDateTime=@AddedDateTime,AddedIP=@AddedIP Where UserGuid=@UserGuid ", conGV);
            cmd.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = userDetails.UserGuid;
            cmd.Parameters.AddWithValue("@Education", SqlDbType.NVarChar).Value = userDetails.Education;
            cmd.Parameters.AddWithValue("@City", SqlDbType.NVarChar).Value = userDetails.City;
            cmd.Parameters.AddWithValue("@Experience", SqlDbType.NVarChar).Value = userDetails.Experience;
            cmd.Parameters.AddWithValue("@FirstName", SqlDbType.NVarChar).Value = userDetails.FirstName;
            cmd.Parameters.AddWithValue("@LastName", SqlDbType.NVarChar).Value = userDetails.LastName;
            cmd.Parameters.AddWithValue("@DOB", SqlDbType.NVarChar).Value = userDetails.DOB;
            cmd.Parameters.AddWithValue("@AddedDateTime", SqlDbType.NVarChar).Value = userDetails.AddedDateTime;
            cmd.Parameters.AddWithValue("@AddedIP", SqlDbType.NVarChar).Value = userDetails.AddedIP;
            conGV.Open();
            x = cmd.ExecuteNonQuery();
            conGV.Close();
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateUser", ex.Message);

        }
        return x;
    }

    public static int UpdateUserByAdmin(SqlConnection conGV, UserDetails userDetails)
    {
        int x = 0;
        try
        {
            SqlCommand cmd = new SqlCommand("Update UserDetails Set Pwd=@Pwd,City=@City,ProfileImage=@ProfileImage,Experience=@Experience,Education=@Education,FirstName=@FirstName,LastName=@LastName, DOB=@DOB,AddedDateTime=@AddedDateTime,AddedIP=@AddedIP Where UserGuid=@UserGuid ", conGV);
            cmd.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = userDetails.UserGuid;
            cmd.Parameters.AddWithValue("@Education", SqlDbType.NVarChar).Value = userDetails.Education;
            cmd.Parameters.AddWithValue("@City", SqlDbType.NVarChar).Value = userDetails.City;
            cmd.Parameters.AddWithValue("@Experience", SqlDbType.NVarChar).Value = userDetails.Experience;
            cmd.Parameters.AddWithValue("@FirstName", SqlDbType.NVarChar).Value = userDetails.FirstName;
            cmd.Parameters.AddWithValue("@LastName", SqlDbType.NVarChar).Value = userDetails.LastName;
            cmd.Parameters.AddWithValue("@DOB", SqlDbType.NVarChar).Value = userDetails.DOB;
            cmd.Parameters.AddWithValue("@Pwd", SqlDbType.NVarChar).Value = userDetails.Password;
            cmd.Parameters.AddWithValue("@ProfileImage", SqlDbType.NVarChar).Value = userDetails.ProfileImage;
            cmd.Parameters.AddWithValue("@AddedDateTime", SqlDbType.NVarChar).Value = userDetails.AddedDateTime;
            cmd.Parameters.AddWithValue("@AddedIP", SqlDbType.NVarChar).Value = userDetails.AddedIP;
            conGV.Open();
            x = cmd.ExecuteNonQuery();
            conGV.Close();
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateUser", ex.Message);

        }
        return x;
    }

    public static int UpdateAsVerifed(SqlConnection conGV, string uGuid)
    {
        int x = 0;
        try
        {
            SqlCommand cmd1 = new SqlCommand("Update UserDetails Set Status='Verified' Where UserGuid=@UserGuid", conGV);
            cmd1.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = uGuid;
            conGV.Open();
            x = cmd1.ExecuteNonQuery();
            conGV.Close();
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "RegisterUser", ex.Message);
        }
        return x;
    }

    public static int ChangeUserStatusByAdmin(SqlConnection conGV, UserDetails userDetails)
    {
        int x = 0;
        try
        {
            SqlCommand cmd1 = new SqlCommand("Update UserDetails Set Status=@Status,AddedIP=@AddedIP,AddedDateTime=@AddedDateTime,AddedBy=@AddedBy Where UserGuid=@UserGuid", conGV);
            cmd1.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = userDetails.UserGuid;
            cmd1.Parameters.AddWithValue("@AddedIP", SqlDbType.NVarChar).Value = userDetails.AddedIP;
            cmd1.Parameters.AddWithValue("@AddedBy", SqlDbType.NVarChar).Value = userDetails.AddedBy;
            cmd1.Parameters.AddWithValue("@AddedDateTime", SqlDbType.NVarChar).Value = userDetails.AddedDateTime;
            cmd1.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = userDetails.Status;
            conGV.Open();
            x = cmd1.ExecuteNonQuery();
            conGV.Close();
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "RegisterUser", ex.Message);
        }
        return x;
    }

    public static int ChangeUserStatusAdmin(SqlConnection conGV, string uGuid, string Status)
    {
        int x = 0;
        try
        {
            SqlCommand cmd1 = new SqlCommand("Update UserDetails Set Status=@Status Where UserGuid=@UserGuid", conGV);
            cmd1.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = uGuid;
            cmd1.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = Status;
            conGV.Open();
            x = cmd1.ExecuteNonQuery();
            conGV.Close();
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "RegisterUser", ex.Message);
        }
        return x;
    }

    public static int ChangeUserImage(SqlConnection conGV, string uGuid, string img)
    {
        int x = 0;
        try
        {
            SqlCommand cmd1 = new SqlCommand("Update UserDetails Set ProfileImage=@ProfileImage Where UserGuid=@UserGuid", conGV);
            cmd1.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = uGuid;
            cmd1.Parameters.AddWithValue("@ProfileImage", SqlDbType.NVarChar).Value = img;
            conGV.Open();
            x = cmd1.ExecuteNonQuery();
            conGV.Close();
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "ChangeUserImage", ex.Message);
        }
        return x;
    }

    /// <summary>
    /// Change password for user 
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <param name="address">User properties</param>
    /// <param name="nPassword">New password by user</param>
    /// <returns>status</returns>
    public static string ChangePassword(SqlConnection conGV, UserDetails details, string nPassword)
    {
        string x = "";
        try
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand("select Pwd from UserDetails where UserGuid=@UserGuid", conGV);
            cmd.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = details.UserGuid;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                string pwd = CommonModel.Decrypt(dt.Rows[0]["Pwd"].ToString());
                if (pwd == details.Password)
                {
                    SqlCommand cmdUpdate = new SqlCommand("Update UserDetails Set Pwd=@Pwd  Where UserGuid=@UserGuid ", conGV);
                    cmdUpdate.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = details.UserGuid;
                    cmdUpdate.Parameters.AddWithValue("@Pwd", SqlDbType.NVarChar).Value = CommonModel.Encrypt(nPassword);
                    conGV.Open();
                    int exec = cmdUpdate.ExecuteNonQuery();
                    conGV.Close();
                    x = exec > 0 ? "Success" : "Error";
                }
                else
                {
                    x = "MisMatch";
                }
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "ChangePassword", ex.Message);
            x = "Error";
        }
        return x;
    }

    /// <summary>
    /// Update new password for user
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <param name="cPassword">user new password</param>
    /// <param name="uGuid">Userguid to identify</param>
    /// <returns>Status</returns>
    public static string PasswordReset(SqlConnection conGV, string cPassword, string uGuid)
    {
        string res = "";
        try
        {

            SqlCommand cmdUpdate = new SqlCommand("Update UserDetails Set Pwd=@Pwd,ForgotId=@ForgotId, Status='Verified'  Where UserGuid=@UserGuid ", conGV);
            cmdUpdate.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = uGuid;
            cmdUpdate.Parameters.AddWithValue("@ForgotId", SqlDbType.NVarChar).Value = "";

            cmdUpdate.Parameters.AddWithValue("@Pwd", SqlDbType.NVarChar).Value = CommonModel.Encrypt(cPassword);
            conGV.Open();
            int exec = cmdUpdate.ExecuteNonQuery();
            conGV.Close();
            res = exec > 0 ? "Updated" : "Error";
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "ChangePassword", ex.Message);
            res = ex.Message;
        }
        return res;
    }

    /// <summary>
    /// Check user guid with Forgot id
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <param name="cPassword">user new password</param>
    /// <param name="uGuid">Userguid to identify</param>
    /// <returns>Status</returns>
    public static string CheckPasswordResetId(SqlConnection conGV, string ForgotId)
    {
        string res = "";
        try
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand("select UserGuid from UserDetails where ForgotId=@ForgotId", conGV);
            cmd.Parameters.AddWithValue("@ForgotId", SqlDbType.NVarChar).Value = ForgotId;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                res = Convert.ToString(dt.Rows[0]["UserGuid"]);
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "CheckPasswordResetId", ex.Message);
        }
        return res;
    }

    /// <summary>
    /// Get current logged in user details
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <param name="uGuid">UserGuid param</param>
    /// <returns>user details</returns>
    public static List<UserDetails> GetLoggedUser(SqlConnection conGV, string uGuid)
    {
        List<UserDetails> details = new List<UserDetails>();
        try
        {
            string query = "select * from UserDetails where UserGuid=@UserGuid";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = uGuid;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                details = (from DataRow dr in dt.Rows
                           select new UserDetails()
                           {
                               Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                               AddedDateTime = Convert.ToDateTime(Convert.ToString(dr["AddedDateTime"])),
                               ContactNo = Convert.ToString(dr["ContactNo"]),
                               AddedIP = Convert.ToString(dr["AddedIP"]),
                               DOB = Convert.ToString(dr["DOB"]),
                               EmailId = Convert.ToString(dr["EmailId"]),
                               FbId = Convert.ToString(dr["FbId"]),
                               Password = Convert.ToString(dr["Pwd"]),
                               FirstName = Convert.ToString(dr["FirstName"]),
                               ForgotId = Convert.ToString(dr["ForgotId"]),
                               GoogleId = Convert.ToString(dr["GoogleId"]),
                               LastLoggedIn = Convert.ToString(dr["LastLoggedIn"]) != "" ? Convert.ToDateTime(Convert.ToString(dr["LastLoggedIn"])) : TimeStamps.UTCTime(),
                               LastLoggedIp = Convert.ToString(dr["LastLoggedIp"]),
                               LastName = Convert.ToString(dr["LastName"]),
                               Subscribed = Convert.ToString(dr["Subscribed"]),
                               City = Convert.ToString(dr["City"]),
                               Education = Convert.ToString(dr["Education"]),
                               Experience = Convert.ToString(dr["Experience"]),
                               ProfileImage = Convert.ToString(dr["ProfileImage"]),
                               UserGuid = Convert.ToString(dr["UserGuid"]),
                               Status = Convert.ToString(dr["Status"])
                           }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetLoggedUser", ex.Message);
        }
        return details;
    }

    public static List<UserDetails> GetAllUserDetails(SqlConnection conGV)
    {
        List<UserDetails> details = new List<UserDetails>();
        try
        {
            string query = "select * from UserDetails Order by Id Desc";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                details = (from DataRow dr in dt.Rows
                           select new UserDetails()
                           {
                               Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                               AddedDateTime = Convert.ToDateTime(Convert.ToString(dr["AddedDateTime"])),
                               ContactNo = Convert.ToString(dr["ContactNo"]),
                               AddedIP = Convert.ToString(dr["AddedIP"]),
                               DOB = Convert.ToString(dr["DOB"]),
                               EmailId = Convert.ToString(dr["EmailId"]),
                               FbId = Convert.ToString(dr["FbId"]),
                               FirstName = Convert.ToString(dr["FirstName"]),
                               ForgotId = Convert.ToString(dr["ForgotId"]),
                               GoogleId = Convert.ToString(dr["GoogleId"]),
                               LastLoggedIn = Convert.ToString(dr["LastLoggedIn"]) != "" ? Convert.ToDateTime(Convert.ToString(dr["LastLoggedIn"])) : Convert.ToDateTime(Convert.ToString(dr["AddedDateTime"])),
                               LastLoggedIp = Convert.ToString(dr["LastLoggedIp"]),
                               LastName = Convert.ToString(dr["LastName"]),
                               Subscribed = Convert.ToString(dr["Subscribed"]),
                               UserGuid = Convert.ToString(dr["UserGuid"]),
                               City = Convert.ToString(dr["City"]),
                               Education = Convert.ToString(dr["Education"]),
                               Experience = Convert.ToString(dr["Experience"]),
                               ProfileImage = Convert.ToString(dr["ProfileImage"]),
                               Status = Convert.ToString(dr["Status"])
                           }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetLoggedUser", ex.Message);
        }
        return details;
    }




    /// <summary>
    /// Check if user already exist
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <param name="eMail">Email Id</param>
    /// <returns>User if exist</returns>
    public static UserDetails CheckUserByEmail(SqlConnection conGV, string eMail)
    {
        UserDetails details = new UserDetails();
        try
        {
            DataTable dt = new DataTable();
            using (SqlCommand cmd = new SqlCommand("select FirstName,UserGuid,Status, EmailId from UserDetails where EmailId=@EmailId and Status != 'Deleted'", conGV))
            {
                cmd.Parameters.AddWithValue("@EmailId", SqlDbType.NVarChar).Value = eMail;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    details.FirstName = Convert.ToString(dt.Rows[0]["FirstName"]);
                    details.EmailId = Convert.ToString(dt.Rows[0]["EmailId"]);
                    details.UserGuid = Convert.ToString(dt.Rows[0]["UserGuid"]);
                    details.Status = Convert.ToString(dt.Rows[0]["Status"]);
                }
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "CheckUserByEmail", ex.Message);
        }
        return details;
    }

    /// <summary>
    /// Update users last login detailss
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <param name="uid">User guid</param>
    /// <returns>No of rows executed</returns>
    public static int UpdateLastLogDetails(SqlConnection conGV, string uid)
    {
        int x = 0;
        try
        {
            using (SqlCommand cmd = new SqlCommand("Update UserDetails Set LastLoggedIn=@LastLoggedIn,LastLoggedIp=@LastLoggedIp Where UserGuid=@UserGuid ", conGV))
            {
                cmd.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = uid;
                cmd.Parameters.AddWithValue("@LastLoggedIn", SqlDbType.NVarChar).Value = TimeStamps.UTCTime();
                cmd.Parameters.AddWithValue("@LastLoggedIp", SqlDbType.NVarChar).Value = CommonModel.IPAddress();
                conGV.Open();
                x = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateLastLogDetails", ex.Message);
        }
        return x;
    }

    /// <summary>
    /// Update users forgot id for password reset
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <param name="uid">User guid</param>
    /// <returns>No of rows executed</returns>
    public static int SetForgotId(SqlConnection conGV, string uid, string fId)
    {
        int x = 0;
        try
        {
            using (SqlCommand cmd = new SqlCommand("Update UserDetails Set ForgotId=@ForgotId where UserGuid=@UserGuid ", conGV))
            {
                cmd.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = uid;
                cmd.Parameters.AddWithValue("@ForgotId", SqlDbType.NVarChar).Value = fId;
                cmd.Parameters.AddWithValue("@AddedDateTime", SqlDbType.NVarChar).Value = TimeStamps.UTCTime();
                cmd.Parameters.AddWithValue("@AddedIP", SqlDbType.NVarChar).Value = CommonModel.IPAddress();
                conGV.Open();
                x = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateLastLogDetails", ex.Message);
        }
        return x;
    }

    /// <summary>
    /// User login method to verify login
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <param name="uid">User id</param>
    /// <param name="pwd">Password</param>
    /// <returns>"User" if matched with userid and password</returns>
    public static UserDetails UserLogin(SqlConnection conGV, string uid, string pwd)
    {
        UserDetails result = new UserDetails();
        try
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand("select Pwd,UserGuid,Status,FirstName from UserDetails where EmailId=@EmailId and Pwd=@Pwd and Status != 'Deleted'", conGV);
            cmd.Parameters.AddWithValue("@EmailId", SqlDbType.NVarChar).Value = uid;
            cmd.Parameters.AddWithValue("@Pwd", SqlDbType.NVarChar).Value = pwd;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                result.FirstName = Convert.ToString(dt.Rows[0]["FirstName"]);
                result.Status = Convert.ToString(dt.Rows[0]["Status"]);
                result.UserGuid = Convert.ToString(dt.Rows[0]["UserGuid"]);
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UserLogin", ex.Message);
        }
        return result;
    }

}



public class UserReferral
{
    public int Id { get; set; }
    public string UserName { get; set; }
    public string ContactNo { get; set; }
    public string City { get; set; }
    public string ReferralCode { get; set; }
    public string RMax { get; set; }
    public DateTime AddedOn { get; set; }
    public string AddedIp { get; set; }
    public string ReferredBy { get; set; }
    public string ReferredByName { get; set; }
    public string Status { get; set; }

    public static List<UserReferral> GetAllReferred(SqlConnection conGV)
    {
        List<UserReferral> details = new List<UserReferral>();
        try
        {
            string query = "select *, (Select top 1 FirstName From UserDetails Where UserGuid=UserReferral.ReferredBy) as ReferredByName from UserReferral Where Status='Active'";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                details = (from DataRow dr in dt.Rows
                           select new UserReferral()
                           {
                               Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                               AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                               City = Convert.ToString(dr["City"]),
                               AddedIp = Convert.ToString(dr["AddedIp"]),
                               ContactNo = Convert.ToString(dr["ContactNo"]),
                               ReferredByName = Convert.ToString(dr["ReferredByName"]),
                               ReferralCode = Convert.ToString(dr["ReferralCode"]),
                               RMax = Convert.ToString(dr["RMax"]),
                               ReferredBy = Convert.ToString(dr["ReferredBy"]),
                               UserName = Convert.ToString(dr["UserName"]),
                               Status = Convert.ToString(dr["Status"])
                           }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllReferred", ex.Message);
        }
        return details;
    }

    public static List<UserReferral> CheckIfExist(SqlConnection conGV, string mob)
    {
        List<UserReferral> details = new List<UserReferral>();
        try
        {
            string query = "select * from UserReferral Where Status='Active' and ContactNo like '%'+@ContactNo+'%'";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@ContactNo", SqlDbType.NVarChar).Value = mob;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                details = (from DataRow dr in dt.Rows
                           select new UserReferral()
                           {
                               Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                               AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                               City = Convert.ToString(dr["City"]),
                               AddedIp = Convert.ToString(dr["AddedIp"]),
                               ContactNo = Convert.ToString(dr["ContactNo"]),
                               ReferralCode = Convert.ToString(dr["ReferralCode"]),
                               RMax = Convert.ToString(dr["RMax"]),
                               ReferredBy = Convert.ToString(dr["ReferredBy"]),
                               UserName = Convert.ToString(dr["UserName"]),
                               Status = Convert.ToString(dr["Status"])
                           }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllReferred", ex.Message);
        }
        return details;
    }

    public static int InsertReferral(SqlConnection conGV, UserReferral detail)
    {
        int x = 0;
        try
        {
            using (SqlCommand cmd = new SqlCommand("Insert into UserReferral (UserName,City,ContactNo,ReferralCode,RMax, AddedOn,AddedIp,ReferredBy,Status ) values (@UserName,@City,@ContactNo,@ReferralCode,@RMax, @AddedOn,@AddedIp,@ReferredBy,@Status)", conGV))
            {
                cmd.Parameters.AddWithValue("@UserName", SqlDbType.NVarChar).Value = detail.UserName;
                cmd.Parameters.AddWithValue("@City", SqlDbType.NVarChar).Value = detail.City;
                cmd.Parameters.AddWithValue("@ContactNo", SqlDbType.NVarChar).Value = detail.ContactNo;
                cmd.Parameters.AddWithValue("@ReferralCode", SqlDbType.NVarChar).Value = detail.ReferralCode;
                cmd.Parameters.AddWithValue("@RMax", SqlDbType.NVarChar).Value = detail.RMax;
                cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.NVarChar).Value = detail.AddedIp;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = detail.AddedOn;
                cmd.Parameters.AddWithValue("@ReferredBy", SqlDbType.NVarChar).Value = detail.ReferredBy;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = detail.Status;
                conGV.Open();
                x = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "InsertReferral", ex.Message);
        }
        return x;
    }

    public static int DeleteReferral(SqlConnection conGV, UserReferral detail)
    {
        int x = 0;
        try
        {
            using (SqlCommand cmd = new SqlCommand("Update UserReferral Set AddedOn=@AddedOn,AddedIp=@AddedIp,Status=@Status Where Id=@Id", conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = detail.Id; 
                cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.NVarChar).Value = detail.AddedIp;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = detail.AddedOn; 
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = detail.Status;
                conGV.Open();
                x = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteReferral", ex.Message);
        }
        return x;
    }

    public static string GetRMax(SqlConnection conGV)
    {
        string x = "";
        try
        {

            SqlCommand cmd3 = new SqlCommand("Select Max(try_convert(decimal, RMax)) as mid from UserReferral", conGV);
            SqlDataAdapter sda3 = new SqlDataAdapter(cmd3);
            DataTable dt3 = new DataTable();
            sda3.Fill(dt3);
            if (dt3.Rows.Count > 0)
            {
                string cc = Convert.ToString(dt3.Rows[0]["mid"]);
                if (cc == "")
                {
                    cc = "0000";
                }
                x = (Convert.ToInt32(cc) + 1).ToString();
                if (x.Length <= 4)
                {
                    x = Convert.ToInt32(x).ToString("0000");
                }
            }

        }
        catch (Exception ex)
        {
            x = "0001";
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetRMax", ex.Message);
        }
        return x;
    }
}