using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for CartDetails
/// </summary>
public class CartDetails
{
    public CartDetails()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public int Id { get; set; }
    public string UserId { get; set; }
    public int ProductId { get; set; }
    public int PriceId { get; set; }
    public string ProductName { get; set; }
    public string ItemNo { get; set; }
    public string ProductSize { get; set; }
    public string SizeDesc { get; set; }
    public string TaxGroup { get; set; }
    public int Qty { get; set; }
    public string ProductUrl { get; set; }
    public string ActualPrice { get; set; }
    public string DiscountPrice { get; set; }
    public string ProductImage { get; set; }
    public string ShippingFee { get; set; }
    public string SameDayShippingFee { get; set; }
    public DateTime AddedOn { get; set; }
    public string AddedIp { get; set; }
    public bool IsUser { get; set; }
    public List<ShipingCharges> lstShip { get; set; }

    /// <summary>
    /// Get cart details from database
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <returns>Returns all cart for each user or visitor</returns>
    public static List<CartDetails> GetCartDetails(SqlConnection conGV)
    {
        List<CartDetails> cart = new List<CartDetails>();
        try
        {
            
            string uid = HttpContext.Current.Request.Cookies["hc_i"] == null ? HttpContext.Current.Request.Cookies["hc_v"].Value : HttpContext.Current.Request.Cookies["hc_i"].Value;

            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand("Select c.*,pp.DiscountPrice as DP1,pp.ActualPrice as AP1, pd.ProductName, pd.SmallImage, pd.ProductId as ItemNo   from CartDetails as c inner join ProductDetails pd on pd.Id = c.ProductId inner join ProductPrices as pp on pp.Id = c.PriceId where c.UserId = @UserGuid", conGV);

            //Select pd.Id as ProductId, pd.Category, pd.ProductName, pd.ProductUrl, pd.ThumbImage, pd.ItemNo, pp.ActualPrice, pp.DiscountPrice, pp.Id as PriceId, pp.ProductSize from ProductDetails as pd inner join ProductPrices as pp on pp.ProductId = pd.Id Where pd.Status='Active' and pp.Status='Active' and pd.Id=@PId  and pp.Id=@PrId
            cmd.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = uid;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    CartDetails product = new CartDetails();
                    product.Id = Convert.ToInt32(Convert.ToString(dr["Id"]));
                    product.UserId = Convert.ToString(dr["UserId"]);
                    product.ProductId = Convert.ToInt32(Convert.ToString(dr["ProductId"]));
                    product.ProductUrl = "shop/"+Convert.ToString(dr["ProductUrl"]);
                    product.ProductImage = Convert.ToString(dr["SmallImage"]);
                    product.ProductName = Convert.ToString(dr["ProductName"]);
                    product.TaxGroup = "";
                    product.ItemNo = Convert.ToString(dr["ItemNo"]);
                    product.ProductSize = Convert.ToString(dr["ProductSize"]);
                    product.SizeDesc = Convert.ToString(dr["SizeDesc"]);
                    product.PriceId = Convert.ToInt32(Convert.ToString(dr["PriceId"]));
                    product.ActualPrice = Convert.ToString(dr["AP1"]);
                    product.DiscountPrice = Convert.ToString(dr["DP1"]);
                    product.ShippingFee =   "0";
                    product.lstShip =   ShipingCharges.GetAllShippingCodes(conGV);
                    product.SameDayShippingFee = "0"; 
                    product.Qty = Convert.ToInt32(Convert.ToString(dr["Qty"]));
                    cart.Add(product);
                }
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetCartDetails", ex.Message);
        }
        return cart;
    }

    /// <summary>
    /// Save information to cart
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <param name="inputs">cart properties</param>
    /// <returns>no of rows executed</returns>
    public static int SaveCart(SqlConnection conGV, CartInputs inputs)
    {
        int x = 0;
        try
        {
            DataTable dt = new DataTable();
            SqlCommand cmd2 = new SqlCommand("Select pd.Id as ProductId, pd.Category, pd.ProductName, pd.ProductUrl, pd.SmallImage, pd.ProductId as ItemNo,pp.SizeDesc, pp.ActualPrice, pp.DiscountPrice, pp.Id as PriceId, pp.ProductSize from ProductDetails as pd inner join ProductPrices as pp on pp.Pid = pd.Id Where pd.Status='Active' and pp.Status='Active' and pd.Id=@PId  and pp.Id=@PrId", conGV);
            cmd2.Parameters.AddWithValue("@PId", SqlDbType.NVarChar).Value = inputs.id;
            cmd2.Parameters.AddWithValue("@PrId", SqlDbType.NVarChar).Value = inputs.p_id;
            SqlDataAdapter da = new SqlDataAdapter(cmd2);
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                SqlCommand cmd = new SqlCommand("insert into CartDetails (UserId, ProductId,PriceId,ProductName,Qty,ItemNo,ProductSize,ProductUrl,ActualPrice,DiscountPrice,ProductImage,AddedOn,AddedIp,IsUser) values(@UserId, @ProductId,@PriceId,@ProductName,@Qty,@ItemNo,@ProductSize,@ProductUrl,@ActualPrice,@DiscountPrice,@ProductImage,@AddedOn,@AddedIp,@IsUser)", conGV);
                cmd.Parameters.AddWithValue("@UserId", SqlDbType.NVarChar).Value = inputs.uguid;
                cmd.Parameters.AddWithValue("@ProductId", SqlDbType.NVarChar).Value = Convert.ToString(dt.Rows[0]["ProductId"]);
                cmd.Parameters.AddWithValue("@PriceId", SqlDbType.NVarChar).Value = Convert.ToString(dt.Rows[0]["PriceId"]);
                cmd.Parameters.AddWithValue("@ProductName", SqlDbType.NVarChar).Value = Convert.ToString(dt.Rows[0]["ProductName"]);

                cmd.Parameters.AddWithValue("@ItemNo", SqlDbType.NVarChar).Value = Convert.ToString(dt.Rows[0]["ItemNo"]);
                cmd.Parameters.AddWithValue("@ProductSize", SqlDbType.NVarChar).Value = Convert.ToString(dt.Rows[0]["ProductSize"]);
                cmd.Parameters.AddWithValue("@SizeDesc", SqlDbType.NVarChar).Value = Convert.ToString(dt.Rows[0]["SizeDesc"]);
                cmd.Parameters.AddWithValue("@Qty", SqlDbType.NVarChar).Value = inputs.qty;
                cmd.Parameters.AddWithValue("@ProductUrl", SqlDbType.NVarChar).Value = Convert.ToString(dt.Rows[0]["ProductUrl"]);
                cmd.Parameters.AddWithValue("@ActualPrice", SqlDbType.NVarChar).Value = Convert.ToString(dt.Rows[0]["ActualPrice"]);
                cmd.Parameters.AddWithValue("@DiscountPrice", SqlDbType.NVarChar).Value = Convert.ToString(dt.Rows[0]["DiscountPrice"]);
                cmd.Parameters.AddWithValue("@ProductImage", SqlDbType.NVarChar).Value = Convert.ToString(dt.Rows[0]["SmallImage"]);
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = TimeStamps.UTCTime();
                cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.DateTime).Value = CommonModel.IPAddress();
                cmd.Parameters.AddWithValue("@IsUser", SqlDbType.Bit).Value = inputs.isUser;
                conGV.Open();
                x = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "SaveCart", ex.Message);
        }
        return x;
    }

    /// <summary>
    /// Delete rows from cart
    /// </summary>
    /// <param name="id">row id</param>
    /// <param name="conGV">DB connection</param>
    /// <returns>no of rows executed</returns>
    public static int DeleteCart(string id, SqlConnection conGV)
    {
        int x = 0;
        try
        {
            SqlCommand cmd = new SqlCommand("Delete from CartDetails where id=@id", conGV);
            cmd.Parameters.AddWithValue("@id", SqlDbType.NVarChar).Value = id;
            conGV.Open();
            x = cmd.ExecuteNonQuery();
            conGV.Close();
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteCart", ex.Message);
        }
        return x;
    }

    /// <summary>
    /// Update cart for particular product
    /// </summary>
    /// <param name="cart_">cart proprties</param>
    /// <param name="conGV">DB connection</param>
    /// <returns>no of rows executed</returns>
    public static int UpdateCart(CartDetails cart_, SqlConnection conGV)
    {
        int x = 0;
        try
        {
            SqlCommand cmd = new SqlCommand("Update CartDetails Set Qty=@Qty,AddedOn=@AddedOn,AddedIp=@AddedIp where id=@id", conGV);
            cmd.Parameters.AddWithValue("@id", SqlDbType.NVarChar).Value = cart_.Id;
            cmd.Parameters.AddWithValue("@Qty", SqlDbType.NVarChar).Value = cart_.Qty;
            cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = TimeStamps.UTCTime();
            cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.DateTime).Value = CommonModel.IPAddress();
            conGV.Open();
            x = cmd.ExecuteNonQuery();
            conGV.Close();
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateCart", ex.Message);
        }
        return x;
    }

    /// <summary>
    /// Update cart for logged in user
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <param name="uid">Current user id (Visitor id)</param>
    /// <param name="nGuid">New User id (Logged in id)</param>
    /// <returns></returns>
    public static int UpdateCartAfterLogin(SqlConnection conGV, string uid, string nGuid)
    {
        int x = 0;
        try
        {
            SqlCommand cmd = new SqlCommand("Update CartDetails Set UserId=@NUserId, IsUser=@IsUser Where UserId=@UserId", conGV);
            cmd.Parameters.AddWithValue("@UserId", SqlDbType.NVarChar).Value = uid;
            cmd.Parameters.AddWithValue("@NUserId", SqlDbType.NVarChar).Value = nGuid;
            cmd.Parameters.AddWithValue("@IsUser", SqlDbType.Bit).Value = true;
            conGV.Open();
            x = cmd.ExecuteNonQuery();
            conGV.Close();
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateCartAfterLogin", ex.Message);
        }
        return x;
    }

    /// <summary>
    /// Removed all items from cart
    /// </summary>
    /// <param name="conGV">DB connection </param>
    /// <param name="uid">User id </param>
    /// <returns>no of rows executed</returns>
    public static int RemoveAllItemsFromCart(SqlConnection conGV, string uid)
    {
        int x = 0;
        try
        {
            // string uid = HttpContext.Current.Request.Cookies["hc_v"] != null ? HttpContext.Current.Request.Cookies["hc_v"].Value : HttpContext.Current.Request.Cookies["dg_v"].Value;
            SqlCommand cmd = new SqlCommand("Delete From CartDetails Where UserId=@UserId", conGV);
            cmd.Parameters.AddWithValue("@UserId", SqlDbType.NVarChar).Value = uid;
            conGV.Open();
            x = cmd.ExecuteNonQuery();
            conGV.Close();
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "RemoveAllItemsFromCart", ex.Message);
        }
        return x;
    }
    public static int DeleteCheckoutDetails(SqlConnection conGV, string uid)
    {
        int x = 0;
        try
        {
            SqlCommand cmd = new SqlCommand("Delete From CheckoutDetails Where UserId=@UserId", conGV);
            cmd.Parameters.AddWithValue("@UserId", SqlDbType.NVarChar).Value = uid;
            conGV.Open();
            x = cmd.ExecuteNonQuery();
            conGV.Close();
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteCheckoutDetails", ex.Message);
        }
        return x;
    }
    public static CheckoutDetails GetCheckoutDetails(SqlConnection conGV, string uid)
    {
        CheckoutDetails details = new CheckoutDetails();
        try
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand("Select * from CheckoutDetails where UserGuid = @UserGuid", conGV);
            cmd.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = uid;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                details.Id = Convert.ToString(dt.Rows[0]["Id"]);
                details.UserGuid = Convert.ToString(dt.Rows[0]["UserGuid"]);
                details.GreetingCardText = Convert.ToString(dt.Rows[0]["GreetingCardText"]);
                details.EstDelDate = Convert.ToDateTime(Convert.ToString(dt.Rows[0]["EstDelDate"]));
                details.CouponCode = Convert.ToString(dt.Rows[0]["CouponCode"]);
                details.AddedOn = Convert.ToDateTime(Convert.ToString(dt.Rows[0]["AddedOn"]));
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetCheckoutDetails", ex.Message);
        }
        return details;
    }
    public static int AddCheckoutDetails(SqlConnection conGV, CheckoutDetails cd)
    {
        int x = 0;
        try
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand(" Select * from CheckoutDetails where UserGuid = @UserGuid", conGV);
            cmd.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = cd.UserGuid;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                SqlCommand cmd1 = new SqlCommand("Update CheckoutDetails set EstDelDate=@EstDelDate, GreetingCardText=@GreetingCardText,CouponCode=@CouponCode,AddedOn=@AddedOn where UserGuid=@UserGuid ", conGV);
                cmd1.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = cd.UserGuid;
                cmd1.Parameters.AddWithValue("@EstDelDate", SqlDbType.NVarChar).Value = cd.EstDelDate;
                cmd1.Parameters.AddWithValue("@GreetingCardText", SqlDbType.NVarChar).Value = cd.GreetingCardText;
                cmd1.Parameters.AddWithValue("@CouponCode", SqlDbType.NVarChar).Value = cd.CouponCode;
                cmd1.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = cd.AddedOn;
                conGV.Open();
                x = cmd1.ExecuteNonQuery();
                conGV.Close();
            }
            else
            {
                SqlCommand cmd1 = new SqlCommand("Insert into CheckoutDetails (UserGuid, EstDelDate, GreetingCardText,CouponCode,AddedOn) values (@UserGuid, @EstDelDate, @GreetingCardText,@CouponCode,@AddedOn)", conGV);
                cmd1.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = cd.UserGuid;
                cmd1.Parameters.AddWithValue("@EstDelDate", SqlDbType.NVarChar).Value = cd.EstDelDate;
                cmd1.Parameters.AddWithValue("@GreetingCardText", SqlDbType.NVarChar).Value = cd.GreetingCardText;
                cmd1.Parameters.AddWithValue("@CouponCode", SqlDbType.NVarChar).Value = cd.CouponCode;
                cmd1.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = cd.AddedOn;
                conGV.Open();
                x = cmd1.ExecuteNonQuery();
                conGV.Close();
            }

        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "AddCheckoutDetails", ex.Message);
        }
        return x;
    }
}

public class CartInputs
{
    public string id { get; set; }
    public string p_id { get; set; }
    public string qty { get; set; }
    public string uguid { get; set; }
    public bool isUser { get; set; }
}

public class CheckoutDetails
{
    public string Id { get; set; }
    public string UserGuid { get; set; }
    public DateTime EstDelDate { get; set; }
    public string GreetingCardText { get; set; }
    public string CouponCode { get; set; }
    public DateTime AddedOn { get; set; }
}