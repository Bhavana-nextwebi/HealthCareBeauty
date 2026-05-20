using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for HCBSeller
/// </summary>
public class HCBSeller
{
    public HCBSeller()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public int Id { get; set; }
    public string SellerGuid { get; set; }
    public string SellerCode { get; set; }
    public string SellerBusinessName { get; set; }
    public string ContactPersonName { get; set; }
    public string Mobile { get; set; }
    public string EmailAddress { get; set; }
    public string SellerCodeMax { get; set; }
    public string SellerUserId { get; set; }
    public string Pwd { get; set; }
    public string HouseNo { get; set; }
    public string Street { get; set; }
    public string City { get; set; }
    public string Country { get; set; }
    public string Pincode { get; set; }
    public string SellerPhoto { get; set; }
    public string AboutSeller { get; set; }
    public string AddedIp { get; set; }
    public DateTime AddedOn { get; set; }
    public DateTime UpdatedOn { get; set; }
    public string Status { get; set; }
    public string AddedBy { get; set; }
    public string LastLoggedIp { get; set; }
    public string LastLoggedOn { get; set; }
    public string PassKey { get; set; }
    public string PassKeyOn { get; set; }
    public string PassKeyIp { get; set; }

    #region Admin category region

    /// <summary>
    /// Get all  category from db 
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <returns>All list</returns>
    public static List<HCBSeller> GetAllHCBSeller(SqlConnection conGV)
    {
        List<HCBSeller> categories = new List<HCBSeller>();
        try
        {
            string query = "Select * from HCBSeller where Status !='Deleted' Order by SellerBusinessName";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                categories = (from DataRow dr in dt.Rows
                              select new HCBSeller()
                              {
                                  Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                  SellerBusinessName = Convert.ToString(dr["SellerBusinessName"]),
                                  AboutSeller = Convert.ToString(dr["AboutSeller"]),
                                  AddedIp = Convert.ToString(dr["AddedIp"]),
                                  SellerPhoto = Convert.ToString(dr["SellerPhoto"]),
                                  City = Convert.ToString(dr["City"]),
                                  ContactPersonName = Convert.ToString(dr["ContactPersonName"]),
                                  Country = Convert.ToString(dr["Country"]),
                                  EmailAddress = Convert.ToString(dr["EmailAddress"]),
                                  HouseNo = Convert.ToString(dr["HouseNo"]),
                                  Mobile = Convert.ToString(dr["Mobile"]),
                                  Pincode = Convert.ToString(dr["Pincode"]),
                                  SellerCode = Convert.ToString(dr["SellerCode"]),
                                  SellerCodeMax = Convert.ToString(dr["SellerCodeMax"]),
                                  AddedBy = Convert.ToString(dr["AddedBy"]),
                                  SellerGuid = Convert.ToString(dr["SellerGuid"]),
                                  UpdatedOn = Convert.ToDateTime(Convert.ToString(dr["UpdatedOn"])),
                                  Street = Convert.ToString(dr["Street"]),
                                  AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                  LastLoggedOn = Convert.ToString(dr["LastLoggedOn"]),
                                  LastLoggedIp = Convert.ToString(dr["LastLoggedIp"]),
                                  PassKey = Convert.ToString(dr["PassKey"]),
                                  PassKeyOn = Convert.ToString(dr["PassKeyOn"]),
                                  PassKeyIp = Convert.ToString(dr["PassKeyIp"]),
                                  Pwd = Convert.ToString(dr["Pwd"]),
                                  SellerUserId = Convert.ToString(dr["SellerUserId"]),
                                  Status = Convert.ToString(dr["Status"])
                              }).ToList();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllHCBSeller", ex.Message);
        }
        return categories;
    }
    public static List<HCBSeller> GetHCBSellerDetails(SqlConnection conGV, string id)
    {
        List<HCBSeller> categories = new List<HCBSeller>();
        try
        {
            string query = "Select * from HCBSeller where Status !='Deleted' and Id=@Id Order by SellerBusinessName";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = id;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                categories = (from DataRow dr in dt.Rows
                              select new HCBSeller()
                              {
                                  Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                  SellerBusinessName = Convert.ToString(dr["SellerBusinessName"]),
                                  AboutSeller = Convert.ToString(dr["AboutSeller"]),
                                  AddedIp = Convert.ToString(dr["AddedIp"]),
                                  SellerPhoto = Convert.ToString(dr["SellerPhoto"]),
                                  City = Convert.ToString(dr["City"]),
                                  ContactPersonName = Convert.ToString(dr["ContactPersonName"]),
                                  Country = Convert.ToString(dr["Country"]),
                                  EmailAddress = Convert.ToString(dr["EmailAddress"]),
                                  HouseNo = Convert.ToString(dr["HouseNo"]),
                                  Mobile = Convert.ToString(dr["Mobile"]),
                                  Pincode = Convert.ToString(dr["Pincode"]),
                                  SellerCode = Convert.ToString(dr["SellerCode"]),
                                  SellerCodeMax = Convert.ToString(dr["SellerCodeMax"]),
                                  AddedBy = Convert.ToString(dr["AddedBy"]),
                                  SellerGuid = Convert.ToString(dr["SellerGuid"]),
                                  UpdatedOn = Convert.ToDateTime(Convert.ToString(dr["UpdatedOn"])),
                                  Street = Convert.ToString(dr["Street"]),
                                  AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                  LastLoggedOn = Convert.ToString(dr["LastLoggedOn"]),
                                  LastLoggedIp = Convert.ToString(dr["LastLoggedIp"]),
                                  PassKey = Convert.ToString(dr["PassKey"]),
                                  PassKeyOn = Convert.ToString(dr["PassKeyOn"]),
                                  PassKeyIp = Convert.ToString(dr["PassKeyIp"]),
                                  Pwd = Convert.ToString(dr["Pwd"]),
                                  SellerUserId = Convert.ToString(dr["SellerUserId"]),
                                  Status = Convert.ToString(dr["Status"])
                              }).ToList();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllHCBSeller", ex.Message);
        }
        return categories;
    }

    public static string GetSellerMax(SqlConnection conGV)
    {
        string x = "";
        try
        {

            SqlCommand cmd3 = new SqlCommand("Select Max(try_convert(decimal, SellerCodeMax)) as mid from HCBSeller", conGV);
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
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetSellerMax", ex.Message);
        }
        return x;
    }
    /// <summary>
    /// Insert an category to database
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="cat">Category properties</param>
    /// <returns>No of rows excuted</returns>
    public static int InsertHCBSeller(SqlConnection conGV, HCBSeller cat)
    {
        int result = 0;

        try
        {
            string query = "Insert Into HCBSeller (PassKey, PassKeyOn, PassKeyIp, SellerUserId, Pwd,AboutSeller,AddedBy,AddedIp,AddedOn,City,ContactPersonName,Country,EmailAddress,HouseNo,Mobile,Pincode, SellerBusinessName,SellerCode,SellerCodeMax,SellerGuid,SellerPhoto,Status,Street,UpdatedOn) values(@PassKey, @PassKeyOn, @PassKeyIp, @SellerUserId, @Pwd,@AboutSeller,@AddedBy,@AddedIp,@AddedOn,@City,@ContactPersonName,@Country,@EmailAddress,@HouseNo,@Mobile,@Pincode, @SellerBusinessName,@SellerCode,@SellerCodeMax,@SellerGuid,@SellerPhoto,@Status,@Street,@UpdatedOn) ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@AboutSeller", SqlDbType.NVarChar).Value = cat.AboutSeller;
                cmd.Parameters.AddWithValue("@AddedBy", SqlDbType.NVarChar).Value = cat.AddedBy;
                cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.NVarChar).Value = cat.AddedIp;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = cat.AddedOn;
                cmd.Parameters.AddWithValue("@City", SqlDbType.NVarChar).Value = cat.City;
                cmd.Parameters.AddWithValue("@ContactPersonName", SqlDbType.NVarChar).Value = cat.ContactPersonName;
                cmd.Parameters.AddWithValue("@Country", SqlDbType.NVarChar).Value = cat.Country;
                cmd.Parameters.AddWithValue("@EmailAddress", SqlDbType.NVarChar).Value = cat.EmailAddress;
                cmd.Parameters.AddWithValue("@HouseNo", SqlDbType.NVarChar).Value = cat.HouseNo;
                cmd.Parameters.AddWithValue("@Mobile", SqlDbType.NVarChar).Value = cat.Mobile;
                cmd.Parameters.AddWithValue("@Pincode", SqlDbType.NVarChar).Value = cat.Pincode;
                cmd.Parameters.AddWithValue("@SellerBusinessName", SqlDbType.NVarChar).Value = cat.SellerBusinessName;
                cmd.Parameters.AddWithValue("@SellerCode", SqlDbType.NVarChar).Value = cat.SellerCode;
                cmd.Parameters.AddWithValue("@SellerCodeMax", SqlDbType.NVarChar).Value = cat.SellerCodeMax;
                cmd.Parameters.AddWithValue("@SellerGuid", SqlDbType.NVarChar).Value = cat.SellerGuid;
                cmd.Parameters.AddWithValue("@SellerPhoto", SqlDbType.NVarChar).Value = cat.SellerPhoto;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = cat.Status;
                cmd.Parameters.AddWithValue("@Street", SqlDbType.NVarChar).Value = cat.Street;
                cmd.Parameters.AddWithValue("@UpdatedOn", SqlDbType.NVarChar).Value = cat.UpdatedOn;
                cmd.Parameters.AddWithValue("@PassKey", SqlDbType.NVarChar).Value = cat.PassKey;
                cmd.Parameters.AddWithValue("@PassKeyOn", SqlDbType.NVarChar).Value = cat.PassKeyOn;
                cmd.Parameters.AddWithValue("@PassKeyIp", SqlDbType.NVarChar).Value = cat.PassKeyIp;
                cmd.Parameters.AddWithValue("@SellerUserId", SqlDbType.NVarChar).Value = cat.SellerUserId;
                cmd.Parameters.AddWithValue("@Pwd", SqlDbType.NVarChar).Value = cat.Pwd;

                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "InsertHCBSeller", ex.Message);
        }
        return result;
    }

    /// <summary>
    /// Update an specific category
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="cat">Category properties</param>
    /// <returns>No of rows executed</returns>
    public static int UpdateHCBSeller(SqlConnection conGV, HCBSeller cat)
    {
        int result = 0;

        try
        {
            string query = "Update HCBSeller Set PassKey=@PassKey, PassKeyOn=@PassKeyOn, PassKeyIp=@PassKeyIp, SellerUserId=@SellerUserId, Pwd=@Pwd, SellerPhoto=@SellerPhoto,AboutSeller=@AboutSeller, AddedBy=@AddedBy,AddedIp=@AddedIp,City=@City,ContactPersonName=@ContactPersonName,Country=@Country,EmailAddress=@EmailAddress,HouseNo=@HouseNo,Mobile=@Mobile,Pincode=@Pincode, SellerBusinessName=@SellerBusinessName,Street=@Street,UpdatedOn=@UpdatedOn Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = cat.Id;
                cmd.Parameters.AddWithValue("@AboutSeller", SqlDbType.NVarChar).Value = cat.AboutSeller;
                cmd.Parameters.AddWithValue("@AddedBy", SqlDbType.NVarChar).Value = cat.AddedBy;
                cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.NVarChar).Value = cat.AddedIp;
                cmd.Parameters.AddWithValue("@City", SqlDbType.NVarChar).Value = cat.City;
                cmd.Parameters.AddWithValue("@ContactPersonName", SqlDbType.NVarChar).Value = cat.ContactPersonName;
                cmd.Parameters.AddWithValue("@Country", SqlDbType.NVarChar).Value = cat.Country;
                cmd.Parameters.AddWithValue("@EmailAddress", SqlDbType.NVarChar).Value = cat.EmailAddress;
                cmd.Parameters.AddWithValue("@HouseNo", SqlDbType.NVarChar).Value = cat.HouseNo;
                cmd.Parameters.AddWithValue("@Mobile", SqlDbType.NVarChar).Value = cat.Mobile;
                cmd.Parameters.AddWithValue("@Pincode", SqlDbType.NVarChar).Value = cat.Pincode;
                cmd.Parameters.AddWithValue("@SellerBusinessName", SqlDbType.NVarChar).Value = cat.SellerBusinessName;
                cmd.Parameters.AddWithValue("@Street", SqlDbType.NVarChar).Value = cat.Street;
                cmd.Parameters.AddWithValue("@SellerPhoto", SqlDbType.NVarChar).Value = cat.SellerPhoto;
                cmd.Parameters.AddWithValue("@UpdatedOn", SqlDbType.NVarChar).Value = cat.UpdatedOn;
                cmd.Parameters.AddWithValue("@SellerUserId", SqlDbType.NVarChar).Value = cat.SellerUserId;
                cmd.Parameters.AddWithValue("@Pwd", SqlDbType.NVarChar).Value = cat.Pwd;
                cmd.Parameters.AddWithValue("@PassKey", SqlDbType.NVarChar).Value = cat.PassKey;
                cmd.Parameters.AddWithValue("@PassKeyOn", SqlDbType.NVarChar).Value = cat.PassKeyOn;
                cmd.Parameters.AddWithValue("@PassKeyIp", SqlDbType.NVarChar).Value = cat.PassKeyIp;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateHCBSeller", ex.Message);
        }
        return result;
    }

    public static int ChangeSellerStatus(SqlConnection conGV, HCBSeller cat)
    {
        int result = 0;

        try
        {
            string query = "Update HCBSeller Set  Status=@Status, UpdatedOn=@UpdatedOn, AddedIp=@AddedIp,AddedBy=@AddedBy Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = cat.Id;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = cat.Status;
                cmd.Parameters.AddWithValue("@UpdatedOn", SqlDbType.NVarChar).Value = cat.UpdatedOn;
                cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.NVarChar).Value = cat.AddedIp;
                cmd.Parameters.AddWithValue("@AddedBy", SqlDbType.NVarChar).Value = cat.AddedBy;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateMappedBlogs", ex.Message);
        }
        return result;
    }


    public static HCBSeller Login(SqlConnection conGV, HCBSeller loginInputs)
    {
        HCBSeller login = new HCBSeller();
        try
        {
            string query = "Select * from HCBSeller where SellerUserId=@UserId and Pwd=@Pwd";
            SqlCommand cmd = new SqlCommand(query, conGV);
            cmd.Parameters.AddWithValue("@UserId", SqlDbType.NVarChar).Value = loginInputs.SellerUserId;
            cmd.Parameters.AddWithValue("@Pwd", SqlDbType.NVarChar).Value = loginInputs.Pwd;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                login.SellerGuid = Convert.ToString(dt.Rows[0]["SellerGuid"]);
                login.PassKey = Convert.ToString(dt.Rows[0]["PassKey"]);
                login.Status = Convert.ToString(dt.Rows[0]["Status"]);
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "Login", ex.Message);
        }
        return login;
    }

    public static void UpdateLastLoginTime(SqlConnection conGV, string uid)
    {
        try
        {
            string query = "Update HCBSeller Set LastLoggedOn=@LastLoggedOn,LastLoggedIp=@LastLoggedIp where SellerGuid=@SellerGuid ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@LastLoggedOn", SqlDbType.NVarChar).Value = TimeStamps.UTCTime();
                cmd.Parameters.AddWithValue("@LastLoggedIp", SqlDbType.NVarChar).Value = CommonModel.IPAddress();
                cmd.Parameters.AddWithValue("@SellerGuid", SqlDbType.NVarChar).Value = uid;
                conGV.Open();
                cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateLastLoginTime", ex.Message);
        }

    }

    public static string CheckPassKey(SqlConnection conGV, string uid)
    {
        string login = "";
        try
        {
            string query = "Select * from HCBSeller where SellerGuid=@UserGuid ";
            SqlCommand cmd = new SqlCommand(query, conGV);
            cmd.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = uid;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                login = Convert.ToString(dt.Rows[0]["PassKey"]);
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "CheckResetLink", ex.Message);
        }
        return login;
    }

    public static HCBSeller Login2(SqlConnection conGV, HCBSeller loginInputs)
    {
        HCBSeller login = new HCBSeller();
        try
        {
            string query = "Select * from CreateUser where SellerGuid=@UserId and Pwd=@Pwd";
            SqlCommand cmd = new SqlCommand(query, conGV);
            cmd.Parameters.AddWithValue("@UserId", SqlDbType.NVarChar).Value = loginInputs.SellerUserId;
            cmd.Parameters.AddWithValue("@Pwd", SqlDbType.NVarChar).Value = loginInputs.Pwd;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                login.SellerGuid = Convert.ToString(dt.Rows[0]["SellerGuid"]);
                login.PassKey = Convert.ToString(dt.Rows[0]["PassKey"]);
                login.Status = Convert.ToString(dt.Rows[0]["Status"]);
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "Login2", ex.Message);
        }
        return login;
    }

    public static string ChangePassword(SqlConnection conGV, string aId, string nPwd)
    {
        string change = "";
        try
        {

            string query = "Update HCBSeller Set pwd=@pwd, PassKey=@PassKey,PassKeyOn=@PassKeyOn where SellerGuid=@SellerGuid ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Pwd", SqlDbType.NVarChar).Value = nPwd;
                cmd.Parameters.AddWithValue("@SellerGuid", SqlDbType.NVarChar).Value = aId;
                cmd.Parameters.AddWithValue("@PassKey", SqlDbType.NVarChar).Value = Guid.NewGuid().ToString();
                cmd.Parameters.AddWithValue("@PassKeyOn", SqlDbType.NVarChar).Value = TimeStamps.UTCTime();
                conGV.Open();
                int x = cmd.ExecuteNonQuery();
                conGV.Close();
                if (x > 0)
                {
                    change = "Success";
                }

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "CheckResetLink", ex.Message);
        }
        return change;
    }
    #endregion
}