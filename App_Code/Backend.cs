using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Data.SqlClient;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Text;
using System.IO;
using System.Net.Mail;

/// <summary>
/// Summary description for Backend
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
[System.Web.Script.Services.ScriptService]
public class Backend : System.Web.Services.WebService
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ToString());
    public Backend()
    {
    }

    [WebMethod(EnableSession = true)]
    public string PriceCalc(string id, string qty)
    {
        string rprice = "";
        try
        {
            int status = 0;
            SqlCommand cmd = new SqlCommand("select * from ProductDetails where Id=@Id", conGV);
            cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = id;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                rprice = rprice + dt.Rows[0]["Id"].ToString() + "," + qty + "," + dt.Rows[0]["ProductName"].ToString() + "," + dt.Rows[0]["Price"].ToString() + "," + dt.Rows[0]["Thumb_Img"] + "," + dt.Rows[0]["ProductId"] + "," + dt.Rows[0]["Delivery"] + "," + dt.Rows[0]["Category"];
                try
                {
                    string[] str = Convert.ToString(Session["Items"]).Split('|');
                    for (int i = 0; i < (str.Length); i++)
                    {
                        string[] str1 = str[i].Split(',');
                        if (str1[0].Trim() == id.Trim())
                        {
                            status = 1;
                            Session["Items"] = "";
                            qty = Convert.ToString(int.Parse(str1[1]) + (int.Parse(qty)));
                            for (int j = 0; j < (str.Length); j++)
                            {
                                if (j != i)
                                {
                                    Session["Items"] = Convert.ToString(Session["Items"]) + "|" + str[j];
                                }
                            }
                            break;
                        }
                    }
                }
                catch (Exception ex)
                {

                }

                if (status == 1)
                {
                    Session["Items"] = Convert.ToString(Session["Items"]) + "|" + id + "," + qty + "," + dt.Rows[0][5].ToString() + "," + dt.Rows[0][7].ToString() + "," + dt.Rows[0][9].ToString() + "," + dt.Rows[0][4].ToString() + "," + dt.Rows[0][20].ToString() + "," + dt.Rows[0][2].ToString();
                }
                else
                {
                    Session["Items"] = Convert.ToString(Session["Items"]) + "|" + rprice;
                }
            }
        }
        catch (Exception es)
        {
            throw es;
        }
        finally
        {

        }
        return Session["Items"].ToString();
    }

    [WebMethod]
    public List<CartDetails> AddToCart(string id, string p_id, string qty)
    {
        List<CartDetails> cart = new List<CartDetails>();
        try
        {
            cart = CartDetails.GetCartDetails(conGV);
            string tp = "Save";
            for (int i = 0; i < cart.Count; i++)
            {
                var crt = cart[i];
                if (crt != null)
                {
                    if (crt.ProductId == Convert.ToInt32(id) && crt.PriceId == Convert.ToInt32(p_id))
                    {
                        CartDetails details = new CartDetails();
                        details.Id = crt.Id;
                        details.Qty = Convert.ToInt32(qty) + crt.Qty;
                        details.AddedOn = TimeStamps.UTCTime();
                        details.AddedIp = CommonModel.IPAddress();
                        CartDetails.UpdateCart(details, conGV);
                        tp = "Update";
                    }
                }
            }

            if (tp == "Save")
            {
                bool isUser = HttpContext.Current.Request.Cookies["hc_v"] == null ? false : true;
                string uid = HttpContext.Current.Request.Cookies["hc_v"] != null ? HttpContext.Current.Request.Cookies["hc_v"].Value : HttpContext.Current.Request.Cookies["dg_v"].Value;
                CartInputs ci = new CartInputs();
                ci.id = id;
                ci.p_id = p_id;
                ci.qty = qty;
                ci.isUser = isUser;
                ci.uguid = uid;
                int x = CartDetails.SaveCart(conGV, ci);
            }
            cart = CartDetails.GetCartDetails(conGV).Where(crt => crt.ProductId == Convert.ToInt32(id) && crt.PriceId == Convert.ToInt32(p_id)).ToList();
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "AddToCart", ex.Message);
        }

        return cart;
    }

    [WebMethod]
    public List<CartDetails> AddOtherToCart(string id, string p_id, string qty, string dVal)
    {
        List<CartDetails> cart = new List<CartDetails>();
        try
        {
            cart = CartDetails.GetCartDetails(conGV);
            string tp = "Save";
            for (int i = 0; i < cart.Count; i++)
            {
                var crt = cart[i];
                if (crt != null)
                {
                    if (crt.ProductId == Convert.ToInt32(id) && crt.PriceId == Convert.ToInt32(p_id))
                    {
                        CartDetails details = new CartDetails();
                        details.Id = crt.Id;
                        details.Qty = Convert.ToInt32(qty) + crt.Qty;
                        details.AddedOn = TimeStamps.UTCTime();
                        details.AddedIp = CommonModel.IPAddress();
                        CartDetails.UpdateCart(details, conGV);
                        tp = "Update";
                    }
                }
            }

            if (tp == "Save")
            {
                bool isUser = HttpContext.Current.Request.Cookies["hc_v"] == null ? false : true;
                string uid = HttpContext.Current.Request.Cookies["hc_v"] != null ? HttpContext.Current.Request.Cookies["hc_v"].Value : HttpContext.Current.Request.Cookies["dg_v"].Value;
                CartInputs ci = new CartInputs();
                ci.id = id;
                ci.p_id = p_id;
                ci.qty = qty;
                ci.isUser = isUser;
                ci.uguid = uid;
                int x = CartDetails.SaveCart(conGV, ci);
            }
            cart = CartDetails.GetCartDetails(conGV);
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "AddToCart", ex.Message);
        }

        return cart;
    }

    [WebMethod]
    public List<CartDetails> GetUserCart()
    {
        List<CartDetails> newCart = new List<CartDetails>();
        try
        {
            newCart = CartDetails.GetCartDetails(conGV);
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetUserCart", ex.Message);
        }
        return newCart;
    }   
    
    [WebMethod]
    public List<ProductDetails> GetProductDetailById(string id)
    {
        List<ProductDetails> newCart = new List<ProductDetails>();
        try
        {
            newCart = ProductDetails.GetAllProductsById(conGV,id);
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetProductDetailById", ex.Message);
        }
        return newCart;
    }

    [WebMethod]
    public string CheckCartItem()
    {
        string x = "No";
        try
        {
            string uid = HttpContext.Current.Request.Cookies["hc_v"] != null ? HttpContext.Current.Request.Cookies["hc_v"].Value : HttpContext.Current.Request.Cookies["dg_v"].Value;
            //List<CartDetails> newCart = CartDetails.GetCartDetails(conGV).Where(obj => ((obj.PType.ToLower() == "case") && (obj.UserId == uid))).ToList();
            //if (newCart.Count > 0)
            //{
            //    x = "Yes";
            //}
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "CheckCartItem", ex.Message);
        }
        return x;
    }

    [WebMethod]
    public List<CartDetails> UpdateCart(string id, string qty)
    {
        List<CartDetails> newCart = new List<CartDetails>();
        try
        {
            CartDetails details = new CartDetails();
            details.Id = Convert.ToInt32(id);
            details.Qty = Convert.ToInt32(qty);
            details.AddedOn = TimeStamps.UTCTime();
            details.AddedIp = CommonModel.IPAddress();
            CartDetails.UpdateCart(details, conGV);
            newCart = CartDetails.GetCartDetails(conGV);
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateCart", ex.Message);
        }

        return newCart;
    }

    [WebMethod]
    public List<CartDetails> RemoveCart(string id)
    {
        List<CartDetails> newCart = new List<CartDetails>();
        try
        {
            CartDetails.DeleteCart(id, conGV);
            newCart = CartDetails.GetCartDetails(conGV);
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "RemoveCart", ex.Message);
        }

        return newCart;
    }

    [WebMethod]
    public List<CartDetails> GetCartDetailsToRemoveCart(string id)
    {
        List<CartDetails> newCart = new List<CartDetails>();
        try
        {
            newCart = CartDetails.GetCartDetails(conGV).Where(x=>x.Id==Convert.ToInt32(id)).ToList();
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetCartDetailsToRemoveCart", ex.Message);
        }

        return newCart;
    }


    //[WebMethod]
    //public List<CartDetails> AddToCart(string id,string pid, string qty)
    //{
    //    List<CartDetails> cart = new List<CartDetails>();
    //    List<CartDetails> newCart = new List<CartDetails>();
    //    try
    //    {
    //        newCart = CommonClass.GetCartFromDB();
    //        string tp = "Save";
    //        for (int i = 0; i < newCart.Count; i++)
    //        {
    //            var crt = newCart[i];
    //            if (crt != null)
    //            {
    //                if (crt.ProductId == id)
    //                {
    //                    SqlCommand cmdU = new SqlCommand("Update HealthCart Set Qty=@Qty,AddedOn=@AddedOn,AddedIp=@AddedIp Where id=@id", conGV);
    //                    cmdU.Parameters.AddWithValue("@id", SqlDbType.NVarChar).Value = crt.Id;
    //                    cmdU.Parameters.AddWithValue("@Qty", SqlDbType.NVarChar).Value = (Convert.ToInt32(qty) + Convert.ToInt32(crt.Qty)).ToString();
    //                    cmdU.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = CommonClass.ISTINIDAtime();
    //                    cmdU.Parameters.AddWithValue("@AddedIp", SqlDbType.DateTime).Value = CommonClass.IPAddress();
    //                    conGV.Open();
    //                    int res = cmdU.ExecuteNonQuery();
    //                    conGV.Close();
    //                    tp = "Update";
    //                }
    //            }
    //        }
    //        if (tp == "Save")
    //        {
    //            DataTable dt = new DataTable();
    //            SqlCommand cmd = new SqlCommand("Select  * from ProductDetails where id = @id", conGV);
    //            cmd.Parameters.AddWithValue("@id", SqlDbType.NVarChar).Value = id;
    //            SqlDataAdapter da = new SqlDataAdapter(cmd);
    //            da.Fill(dt);
    //            if (dt.Rows.Count > 0)
    //            {
    //                CartDetails product = new CartDetails();

    //                product.ProductId = Convert.ToString(dt.Rows[0]["Id"]);
    //                product.ProductUrl = seourl(Convert.ToString(dt.Rows[0]["Category"])) + "/" + seourl(Convert.ToString(dt.Rows[0]["ProductName"]));
    //                product.ProImage = Convert.ToString(dt.Rows[0]["Thumb_Img"]);
    //                product.ProductName = Convert.ToString(dt.Rows[0]["ProductName"]);
    //                product.Delivery = Convert.ToString(dt.Rows[0]["Delivery"]);
    //                product.ProductCode = Convert.ToString(dt.Rows[0]["ProductId"]);
    //                product.Price = Convert.ToString(dt.Rows[0]["Price"]);
    //                product.Category = Convert.ToString(dt.Rows[0]["Category"]);
    //                product.Qty = qty;
    //                CartSave(product);
    //            }
    //        }
    //        cart = CommonClass.GetCartFromDB();
    //    }
    //    catch (Exception ex)
    //    {
    //        CommonClass.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "AddToCart", ex.Message);
    //    }

    //    return cart;
    //}

    //[WebMethod]
    //public List<CartDetails> GetUserCart()
    //{
    //    List<CartDetails> newCart = new List<CartDetails>();
    //    try
    //    {
    //        newCart = CommonClass.GetCartFromDB();
    //    }
    //    catch (Exception ex)
    //    {
    //        CommonClass.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetUserCart", ex.Message);
    //    }
    //    return newCart;
    //}

    [WebMethod]
    public string GetCartCount()
    {
        string cnt = "";
        try
        {
            int cn = 0;
            foreach (var cntt in CartDetails.GetCartDetails(conGV))
                cn += Convert.ToInt32(cntt.Qty);
            cnt = cn.ToString();

        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetCartCount", ex.Message);
        }
        return cnt;
    }

    //[WebMethod]
    //public List<CartDetails> UpdateCart(string id, string qty)
    //{
    //    List<CartDetails> newCart = new List<CartDetails>();
    //    try
    //    {
    //        SqlCommand cmd = new SqlCommand("Update HealthCart Set Qty=@Qty,AddedOn=@AddedOn,AddedIp=@AddedIp Where id=@id", conGV);
    //        cmd.Parameters.AddWithValue("@id", SqlDbType.NVarChar).Value = id;
    //        cmd.Parameters.AddWithValue("@Qty", SqlDbType.NVarChar).Value = qty;
    //        cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = CommonClass.ISTINIDAtime();
    //        cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.DateTime).Value = CommonClass.IPAddress();
    //        conGV.Open();
    //        int res = cmd.ExecuteNonQuery();
    //        conGV.Close();
    //        newCart = CommonClass.GetCartFromDB();
    //    }
    //    catch (Exception ex)
    //    {
    //        CommonClass.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateCart", ex.Message);
    //    }

    //    return newCart;
    //}

    //[WebMethod]
    //public List<CartDetails> RemoveCart(string id)
    //{
    //    List<CartDetails> newCart = new List<CartDetails>();
    //    try
    //    {
    //        SqlCommand cmd = new SqlCommand("Delete From HealthCart Where id=@id", conGV);
    //        cmd.Parameters.AddWithValue("@id", SqlDbType.NVarChar).Value = id;
    //        conGV.Open();
    //        int res = cmd.ExecuteNonQuery();
    //        conGV.Close();
    //        newCart = CommonClass.GetCartFromDB();
    //    }
    //    catch (Exception ex)
    //    {
    //        CommonClass.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "RemoveCart", ex.Message);
    //    }

    //    return newCart;
    //}

    //public void CartSave(CartDetails cart)
    //{
    //    try
    //    {
    //        bool isUser = false;
    //        string uid = HttpContext.Current.Request.Cookies["hc_v"].Value;

    //        SqlCommand cmd = new SqlCommand("insert into HealthCart (UserId,ProductUrl,ProductId,ProductName,Qty,Price,ProImage,ProductCode,Category,Delivery,AddedOn,AddedIp,IsUser) values(@UserId,@ProductUrl,@ProductId,@ProductName,@Qty,@Price,@ProImage,@ProductCode,@Category,@Delivery,@AddedOn,@AddedIp,@IsUser)", conGV);
    //        cmd.Parameters.AddWithValue("@UserId", SqlDbType.NVarChar).Value = uid;
    //        cmd.Parameters.AddWithValue("@ProductUrl", SqlDbType.NVarChar).Value = cart.ProductUrl;
    //        cmd.Parameters.AddWithValue("@ProductId", SqlDbType.NVarChar).Value = cart.ProductId;
    //        cmd.Parameters.AddWithValue("@ProductName", SqlDbType.NVarChar).Value = cart.ProductName;
    //        cmd.Parameters.AddWithValue("@Qty", SqlDbType.NVarChar).Value = cart.Qty;
    //        cmd.Parameters.AddWithValue("@Price", SqlDbType.NVarChar).Value = cart.Price;
    //        cmd.Parameters.AddWithValue("@ProImage", SqlDbType.NVarChar).Value = cart.ProImage;
    //        cmd.Parameters.AddWithValue("@ProductCode", SqlDbType.NVarChar).Value = cart.ProductCode;
    //        cmd.Parameters.AddWithValue("@Category", SqlDbType.NVarChar).Value = cart.Category;
    //        cmd.Parameters.AddWithValue("@Delivery", SqlDbType.NVarChar).Value = cart.Delivery;
    //        cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = CommonClass.ISTINIDAtime();
    //        cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.DateTime).Value = CommonClass.IPAddress();
    //        cmd.Parameters.AddWithValue("@IsUser", SqlDbType.Bit).Value = isUser;
    //        conGV.Open();
    //        int res = cmd.ExecuteNonQuery();
    //        conGV.Close();
    //    }
    //    catch (Exception ex)
    //    {
    //        CommonClass.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "CartSave", ex.Message);
    //    }
    //}

    //[WebMethod(EnableSession = true)]
    //public string GetCartDetails()
    //{
    //    string rprice = "";
    //    try
    //    {
    //        rprice = Session["Items"].ToString();

    //    }
    //    catch (Exception es)
    //    {

    //    }
    //    finally
    //    {

    //    }
    //    return rprice;
    //}

    //[WebMethod(EnableSession = true)]
    //public string EditCart(string Id, string quantity)
    //{
    //    string rprice = "";
    //    try
    //    {
    //        int status = 0;
    //        SqlCommand cmd = new SqlCommand("select * from ProductDetails where Id in(" + Id + ")", conGV);
    //        SqlDataAdapter da = new SqlDataAdapter(cmd);
    //        DataTable dt = new DataTable();
    //        da.Fill(dt);
    //        if (dt.Rows.Count > 0)
    //        {
    //            rprice = rprice + dt.Rows[0]["Id"].ToString() + "," + quantity + "," + dt.Rows[0]["ProductName"].ToString() + "," + dt.Rows[0]["Price"].ToString() + "," + dt.Rows[0]["Thumb_Img"] + "," + dt.Rows[0]["ProductId"] + "," + dt.Rows[0]["Delivery"] + "," + dt.Rows[0]["Category"];
    //            try
    //            {
    //                string[] str = Convert.ToString(Session["Items"]).Split('|');
    //                for (int i = 0; i < (str.Length); i++)
    //                {
    //                    string[] str1 = str[i].Split(',');
    //                    if (str1[0].Trim() == Id.Trim())
    //                    {
    //                        status = 1;
    //                        Session["Items"] = "";
    //                        //quantity = Convert.ToString(int.Parse(str1[1]) + (int.Parse(quantity)));
    //                        for (int j = 0; j < (str.Length); j++)
    //                        {
    //                            if (j != i)
    //                            {
    //                                Session["Items"] = Convert.ToString(Session["Items"]) + "|" + str[j];
    //                            }
    //                        }
    //                        break;
    //                    }
    //                }
    //            }
    //            catch (Exception ex)
    //            {

    //            }

    //            if (status == 1)
    //            {
    //                Session["Items"] = Convert.ToString(Session["Items"]) + "|" + Id + "," + quantity + "," + dt.Rows[0][5].ToString() + "," + dt.Rows[0][7].ToString() + "," + dt.Rows[0][9].ToString() + "," + dt.Rows[0][4].ToString() + "," + dt.Rows[0][20].ToString() + "," + dt.Rows[0][2].ToString();
    //            }
    //            else
    //            {
    //                Session["Items"] = Convert.ToString(Session["Items"]) + "|" + rprice;
    //            }
    //        }
    //    }
    //    catch (Exception es)
    //    {
    //        throw es;
    //    }
    //    finally
    //    {

    //    }
    //    return Session["Items"].ToString();
    //}

    //[WebMethod(EnableSession = true)]
    //public string ClearItem(string Id)
    //{
    //    try
    //    {
    //        string[] str = Convert.ToString(Session["Items"]).Split('|');
    //        for (int i = 0; i < (str.Length); i++)
    //        {
    //            string[] str1 = str[i].Split(',');
    //            if (str1[0].Trim() == Id.Trim())
    //            {
    //                Session["Items"] = "";
    //                for (int j = 0; j < (str.Length); j++)
    //                {
    //                    if (j != i)
    //                    {
    //                        Session["Items"] = Convert.ToString(Session["Items"]) + "|" + str[j];
    //                    }
    //                }
    //                break;
    //            }
    //        }
    //    }
    //    catch (Exception es)
    //    {
    //        throw;
    //    }
    //    return Session["Items"].ToString();
    //}

    [WebMethod(EnableSession = true)]
    public string BindImg(string id)
    {
        string x = "";
        try
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand("select * from ProductDetails where Id=" + id + "", conGV);
            //cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = id;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                x = "Success" + "|" + dt.Rows[0]["Big_Img"].ToString();
            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindImg", ex.Message);
        }
        return x;
    }

    [WebMethod(EnableSession = true)]
    public string BindProductImg(string id, string color)
    {
        string x = "";
        try
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand("select * from Add_Images where ProductId=" + id + " and Color='" + color + "'", conGV);
            //cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = id;
            //cmd.Parameters.AddWithValue("@Color", SqlDbType.NVarChar).Value = color;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                x = "Success" + "|" + dt.Rows[0]["Image"].ToString();
            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindImg", ex.Message);
        }
        return x;
    }

    [WebMethod(EnableSession = true)]
    public string AddEnquiry(string id, string name, string email, string cno, string product)
    {
        string x = "";
        try
        {
            SqlCommand cmd = new SqlCommand("insert into AddEnquiry (ProductID,Name, Email,Contact,Product,Added_on, Added_IP) values(@ProductID,@Name,@Email,@Contact,@Product,@Added_on,@Added_IP)", conGV);
            cmd.Parameters.AddWithValue("@ProductID", SqlDbType.NVarChar).Value = id;
            cmd.Parameters.AddWithValue("@Name", SqlDbType.NVarChar).Value = name;
            cmd.Parameters.AddWithValue("@Email", SqlDbType.NVarChar).Value = email;
            cmd.Parameters.AddWithValue("@Contact", SqlDbType.NVarChar).Value = cno;
            cmd.Parameters.AddWithValue("@Message", SqlDbType.NVarChar).Value = product;
            cmd.Parameters.AddWithValue("@Added_on", SqlDbType.DateTime).Value = CommonClass.ISTINIDAtime();
            cmd.Parameters.AddWithValue("@Added_IP", SqlDbType.NVarChar).Value = CommonClass.IPAddress();
            conGV.Open();
            int res = cmd.ExecuteNonQuery();
            conGV.Close();
            if (res > 0)
            {
                x = "Success";
            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "AddEnquiry", ex.Message);
        }
        return x;
    }


    public string urlval(string url)
    {
        string[] strArr = url.Split('-');
        string resulturl = string.Empty;
        for (int i = 0; i < strArr.Length; i++)
        {
            if (resulturl == "")
            {
                resulturl = strArr[i];
            }
            else
            {
                resulturl = resulturl + " " + strArr[i];
            }
        }
        return resulturl;
    }
    public string seourl(string url)
    {
        string[] strArr = url.Split(' ');
        string resulturl = string.Empty;
        for (int i = 0; i < strArr.Length; i++)
        {
            if (resulturl == "")
            {
                resulturl = strArr[i];
            }
            else
            {
                resulturl = resulturl + "-" + strArr[i];
            }
        }
        return resulturl;
    }

    [WebMethod(EnableSession = true)]
    public List<SearchListPara> Acomp(string para)
    {
        List<SearchListPara> slp = new List<SearchListPara>();
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ToString());
        try
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT top 7  ProductId,Sub_Category,ProductName,Thumb_Img FROM ProductDetails where ProductName like '%'+@para+'%' or Sub_Category like '%'+@para+'%' or Category like '%'+@para+'%' or Brand  like '%'+@para+'%'  order by convert(int,OrderBy) ASC ", con);
            cmd.Parameters.AddWithValue("@para", SqlDbType.NVarChar).Value = para;
            SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataSet ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    SearchListPara fp = new SearchListPara();
                    fp.PId = CommonClass.seourl(Convert.ToString(row["Sub_Category"]));
                    fp.PName = Convert.ToString(row["ProductName"]);
                    fp.Image = Convert.ToString(row["Thumb_Img"]);
                    slp.Add(fp);
                }
            }
        }
        catch (Exception es)
        {
            CommonClass.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "Acomp", es.Message);
        }
        return slp;
    }

    [WebMethod(EnableSession = true)]
    public string SendOTP(string mobile)
    {
        SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ToString());
        string x = "";
        try
        {
            SqlCommand cm = new SqlCommand("select * from User_Details where Contact='" + mobile + "'", Con);
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cm);
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                Random rnd = new Random();
                int otp = rnd.Next(1000, 9999);
                CommonClass.sendOTP(mobile, otp.ToString());
                SqlCommand cmd = new SqlCommand("Update User_Details set OTP='" + otp + "' where Contact='" + mobile + "'", Con);
                Con.Open();
                int res = cmd.ExecuteNonQuery();
                Con.Close();
                if (res > 0)
                {
                    x = "Success";
                }
                else
                {
                    x = "fail";
                }
            }
            else
            {
                x = "fail";
            }
        }
        catch (Exception ex)
        {
            x = "fail";
        }
        return x;
    }

    [WebMethod(EnableSession = true)]
    public string VerifyOTP(string otp, string id)
    {
        SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ToString());
        string x = "";
        try
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand("select * from User_Details where OTP='" + otp + "' and User_Guid='" + id + "'", Con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                SqlCommand cmd1 = new SqlCommand("update User_Details set Status='Verified' where User_Guid='" + dt.Rows[0]["User_Guid"] + "'", Con);
                Con.Open();
                int res = cmd1.ExecuteNonQuery();
                Con.Close();

                HttpCookie cookie = new HttpCookie("user_guid");
                cookie.Value = dt.Rows[0]["User_Guid"].ToString();
                cookie.Expires = DateTime.Now.AddYears(1);
                HttpContext.Current.Response.Cookies.Add(cookie);
                x = "Success";

                //DataTable et = new DataTable();
                //SqlCommand cm = new SqlCommand("select * from User_Details where User_Guid='" + dt.Rows[0]["User_Guid"] + "'", conGV);
                //SqlDataAdapter de = new SqlDataAdapter(cm);
                //de.Fill(et);
                //if(et.Rows.Count > 0)
                //{
                //    if(et.Rows[0]["Email_Status"].ToString() == "Verified")
                //    {
                //        HttpCookie cookie = new HttpCookie("user_guid");
                //        cookie.Value = dt.Rows[0]["User_Guid"].ToString();
                //        cookie.Expires = DateTime.Now.AddYears(1);
                //        HttpContext.Current.Response.Cookies.Add(cookie);
                //        x = "Success";
                //    }
                //    else
                //    {
                //        x = "Fail";
                //    }
                //}  
            }
        }
        catch (Exception ex)
        {
            x = "fail";
        }
        return x;
    }

    [WebMethod(EnableSession = true)]
    public string VerifyStatus(string id)
    {
        SqlConnection Con = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ToString());
        string x = "";
        try
        {
            DataTable dt = new DataTable();
            SqlCommand cm = new SqlCommand("select * from User_Details where User_Guid='" + id + "'", conGV);
            SqlDataAdapter de = new SqlDataAdapter(cm);
            de.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                if (dt.Rows[0]["Email_Status"].ToString() == "Verified")
                {
                    HttpCookie cookie = new HttpCookie("user_guid");
                    cookie.Value = dt.Rows[0]["User_Guid"].ToString();
                    cookie.Expires = DateTime.Now.AddYears(1);
                    HttpContext.Current.Response.Cookies.Add(cookie);
                    x = "Success";
                }
                else
                {
                    x = "Fail";
                }
            }
        }
        catch (Exception ex)
        {
            x = "fail";
        }
        return x;
    }

    [WebMethod(EnableSession = true)]
    public List<AutoCompleteSearch> AutoComplete(string type, string para)
    {
        List<AutoCompleteSearch> slp = AutoCompleteSearch.GetSearchedProduct(conGV, para);
        return slp;
    }

    #region Coupon Code
    [WebMethod(EnableSession = true)]
    public List<ProCouponCode> GetCouponcode()
    {
        List<ProCouponCode> newCop = new List<ProCouponCode>();
        try
        {
            newCop = ProCouponCode.GetAllProCouponCode(conGV).Where(s => s.ExpireyDate.Date >= TimeStamps.UTCTime()).ToList();
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetCouponcode", ex.Message);
        }
        return newCop;
    }

    [WebMethod]
    public AppliedCoupon ValidateCoupon(string coupon)
    {
        AppliedCoupon coup = new AppliedCoupon();
        try
        {
            var cds = CartDetails.GetCartDetails(conGV);
            decimal subTotal = 0, actualSubTotal = 0;
            // ProCouponCode pdc = ProCouponCode.GetAllProCouponCode(con).Where(s => s.CouponCod == cpnselected.Trim() && s.Id == Convert.ToInt32(cpnid)).SingleOrDefault();
            ProCouponCode pdc = ProCouponCode.GetValidCoupon(conGV, coupon).SingleOrDefault();
            foreach (CartDetails cd in cds)
            {
                decimal prc = 0, actPrc = 0;
                decimal.TryParse(cd.DiscountPrice, out prc);
                decimal.TryParse(cd.ActualPrice, out actPrc);
                subTotal += (prc * cd.Qty);
                actualSubTotal += (actPrc * cd.Qty);
            }

            coup.ActSubTotal = actualSubTotal.ToString();
            coup.SubTotal = subTotal.ToString();
            coup.TotalSavings = (actualSubTotal - subTotal).ToString();
            coup.Shipping = subTotal >= 999 ? "0" : "100";


            string uid = HttpContext.Current.Request.Cookies["hc_i"] != null ? HttpContext.Current.Request.Cookies["hc_v"].Value : HttpContext.Current.Request.Cookies["hc_i"] != null ? HttpContext.Current.Request.Cookies["hc_i"].Value : "";
            if (pdc != null)
            {
                decimal used = 0, minValue = 0;
                decimal.TryParse(pdc.MinimumOrder, out minValue);
                decimal.TryParse(pdc.UsedNo, out used);
                decimal maxUse = 0;
                decimal.TryParse(pdc.NoOfUsages, out maxUse);
                decimal couponAmount = 0, cpnvalue = 0;

                if (pdc.CouponValueType == "Percentage")
                {
                    decimal per = 0;
                    decimal.TryParse(pdc.CouponValue, out per);
                    couponAmount = subTotal * (per / (decimal)100);
                }
                else if (pdc.CouponValueType == "Value")
                {
                    decimal.TryParse(pdc.CouponValue, out couponAmount);
                }
                coup.Discount = couponAmount.ToString();
                coup.FinalAmount = subTotal >= 999 ? (subTotal - couponAmount).ToString() : ((subTotal - couponAmount) + 100).ToString();
                coup.CouponStatus = "Valid";
                coup.TotalSavings = subTotal >= 999 ? ((actualSubTotal - subTotal) + couponAmount + 100).ToString() : ((actualSubTotal - subTotal) + couponAmount).ToString();
                coup.Shipping = subTotal >= 999 ? "0" : "100";
                //coupon expiry check
                if (pdc.ExpireyDate.Date < TimeStamps.UTCTime().Date)
                {
                    coup.FinalAmount = subTotal >= 999 ? subTotal.ToString() : (subTotal + 100).ToString();
                    coup.Discount = "0";
                    coup.CouponStatus = "Coupon Expired";
                    return coup;
                }

                //coupon minimum order value
                if (subTotal < minValue)
                {
                    coup.FinalAmount = subTotal >= 999 ? subTotal.ToString() : (subTotal + 100).ToString();
                    coup.Discount = "0";
                    couponAmount = 0;
                    coup.TotalSavings = subTotal >= 999 ? ((actualSubTotal - subTotal) + couponAmount + 100).ToString() : ((actualSubTotal - subTotal) + couponAmount).ToString();

                    coup.CouponStatus = "Minimum Order Value Should be ₹" + minValue;
                    return coup;
                }

                //cart amount should be greater than coupon value
                if (subTotal < couponAmount)
                {
                    coup.FinalAmount = subTotal >= 999 ? subTotal.ToString() : (subTotal + 100).ToString();
                    coup.Discount = "0";
                    couponAmount = 0;
                    coup.TotalSavings = subTotal >= 999 ? ((actualSubTotal - subTotal) + couponAmount + 100).ToString() : ((actualSubTotal - subTotal) + couponAmount).ToString();

                    coup.CouponStatus = "Cart Amount Should Be Greater Than Coupon Amount";
                    return coup;
                }

                if (pdc.CouponType == "Products")
                {
                    foreach (CartDetails cd in cds)
                    {
                        //check if other products are there in cart
                        if (cd.ProductName != pdc.ProductName)
                        {
                            coup.FinalAmount = subTotal >= 999 ? subTotal.ToString() : (subTotal + 100).ToString();
                            coup.Discount = "0";
                            coup.CouponStatus = "Coupon Can Not Be Applied To Some Product In Cart";
                            return coup;
                        }
                    }
                }


                //if (pdc.ExpireyDate.Date >= TimeStamps.UTCTime().Date && used <= maxUse && couponAmount >= cpnvalue)
                //{
                //    //List<CartDetails> cds = CartDetails.GetCartDetails(conGV).Where(s => s.UserId == uid).ToList();
                //    if (pdc.CouponType == "All")
                //    {
                //        x = "Couponvalid";

                //    }
                //    else if (pdc.CouponType == "Products")
                //    {
                //        if (pdc.ProductName == "All")
                //        {
                //            x = "Couponvalid";
                //        }
                //        else
                //        {
                //            if (cds.Count > 0)
                //            {
                //                foreach (CartDetails cd in cds)
                //                {
                //                    //if (cd.ProductName.ToLower() == pname.ToLower())
                //                    //{
                //                    //    x = "ProCouponvalid";
                //                    //}
                //                }
                //            }
                //            else
                //            {
                //                x = "couponval";
                //            }
                //        }
                //    }
                //    else if (pdc.CouponType == "Coupon Total Price Offer")
                //    {
                //        x = "Couponvalid";
                //    }
                //}
            }
            else
            {
                coup.FinalAmount = subTotal >= 999 ? subTotal.ToString() : (subTotal + 100).ToString();
                coup.Discount = "0";
                coup.CouponStatus = "Invalid Coupon Code";
            }

        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "ValidateCoupon", ex.Message);
        }
        return coup;
    }

    [WebMethod]
    public AppliedCoupon RemoveCoupon()
    {
        AppliedCoupon coup = new AppliedCoupon();
        try
        {
            var cds = CartDetails.GetCartDetails(conGV);
            decimal subTotal = 0, actualSubTotal = 0;
            foreach (CartDetails cd in cds)
            {
                decimal prc = 0, actPrc = 0;
                decimal.TryParse(cd.ActualPrice, out actPrc);
                decimal.TryParse(cd.DiscountPrice, out prc);
                subTotal += (prc * cd.Qty);
                actualSubTotal += (actPrc * cd.Qty);
            }

            coup.ActSubTotal = actualSubTotal.ToString();
            coup.SubTotal = subTotal.ToString();
            coup.Shipping = subTotal >= 999 ? "0" : "100";
            coup.CouponStatus = "Success";
            coup.FinalAmount = subTotal >= 999 ? subTotal.ToString() : (subTotal + 100).ToString();
            coup.Discount = "0";
            coup.TotalSavings = subTotal >= 999 ? ((actualSubTotal - subTotal) + 100).ToString() : (actualSubTotal - subTotal).ToString();
        }
        catch (Exception ex)
        {

        }
        return coup;
    }
    #endregion
}