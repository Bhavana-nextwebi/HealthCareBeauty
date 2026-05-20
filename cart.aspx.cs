using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class cart : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strPackage = "", strU = "",strItemList="";
    protected void Page_Load(object sender, EventArgs e)
    {
        Page.MetaDescription = "Discover all your beauty products at Cart. Shop online for everything you need to enhance your beauty.";
        //if (!IsPostBack)
        //{
        //    GetPackages();
        //}
        //GetPackages();
        GetUserCart();
    }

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

    //[WebMethod]
    //public static string RemovePackagesfromCart()
    //{
    //    string x = "Failed";
    //    try
    //    {
    //        if (HttpContext.Current.Session["Items"] != null)
    //        {
    //            HttpContext.Current.Session["Items"] = "";
    //        }
    //        x = "Success";
    //    }
    //    catch (Exception ex)
    //    {

    //    }

    //    return x;
    //}

    //private string urlval(string url)
    //{
    //    string[] strArr = url.Split('-');
    //    string resulturl = string.Empty;
    //    for (int i = 0; i < strArr.Length; i++)
    //    {
    //        if (resulturl == "")
    //        {
    //            resulturl = strArr[i];
    //        }
    //        else
    //        {
    //            resulturl = resulturl + " " + strArr[i];
    //        }
    //    }
    //    return resulturl;
    //}
    //private string seourl(string url)
    //{
    //    string[] strArr = url.Split(' ');
    //    string resulturl = string.Empty;
    //    for (int i = 0; i < strArr.Length; i++)
    //    {
    //        if (resulturl == "")
    //        {
    //            resulturl = strArr[i];
    //        }
    //        else
    //        {
    //            resulturl = resulturl + "-" + strArr[i];
    //        }
    //    }
    //    return resulturl;
    //}
    //public void GetPackages()
    //{
    //    try
    //    {
    //        lblPrice.Text = "";
    //        if (HttpContext.Current.Session["Items"] != null)
    //        {
    //            decimal finalTotal = 0, ttlP = 0, ttl = 0, ship = 0;
    //            string BldPkg = "";
    //            string cud = Convert.ToString(HttpContext.Current.Session["Items"]);
    //            if (cud != "")
    //            {
    //                foreach (string pk in cud.Split('|'))
    //                {
    //                    if (pk != "")
    //                    {
    //                       // divPro.Visible = true;
    //                        //string url = "/" + seourl(pk.Split(',')[5]) + "/" + pk.Split(',')[7] + "/" + seourl(pk.Split(',')[2]);
    //                        decimal price = (Convert.ToDecimal(pk.Split(',')[1]) * Convert.ToDecimal(pk.Split(',')[3]));
    //                        ttlP += price;
    //                        strU = seourl(pk.Split(',')[7]);
    //                        BldPkg += @"<tr class='alert'>
    //                                    <td class='product-item-img'><img src='/" + pk.Split(',')[4] + @"' alt=''></td>
    //						<td class='product-item-name'>" + pk.Split(',')[2] + @"</td>
    //						<td class='product-item-price'><i class='fa fa-inr' ></i> " + pk.Split(',')[3] + @"</td>
    //						<td class='product-item-quantity'>
    //                                    <span><button type='button' class='addcart cminus' id='" + pk.Split(',')[0] + @"'>-</button></span><span class='addcart1 qtycart' id='" + pk.Split(',')[0] + @"'><input readonly='true' id='qty' type='text' class='addcart2' value='" + pk.Split(',')[1] + @"' /></span><span><button type='button' class='addcart cplus' id='" + pk.Split(',')[0] + @"'> + </button></span>
    //                                    </td>
    //						<td class='product-item-totle'><i class='fa fa-inr' ></i> " + price + @"</td>
    //						<td class='product-item-close'><a href='javascript:void(0);' data-dismiss='alert' class='fa fa-times deletecart' id='" + pk.Split(',')[0] + @"'></a></td>
    //					</tr>";
    //                    }
    //                    else
    //                    {
    //                       // divPro.Visible = false;
    //                    }
    //                }

    //                if(ttlP != 0)
    //                {
    //                    //decimal gst = ((ttlP / Convert.ToDecimal(100)) * Convert.ToDecimal(18));
    //                    DataTable dt = new DataTable();
    //                    SqlCommand cmd = new SqlCommand("select * from AddDelivery where '" + ttlP + "' <= try_convert(decimal,OrderValue)", conGV);
    //                    SqlDataAdapter da = new SqlDataAdapter(cmd);
    //                    da.Fill(dt);
    //                    if (dt.Rows.Count > 0)
    //                    {
    //                        ship = Convert.ToDecimal(dt.Rows[0]["Amount"]);
    //                    }

    //                    ttl = ttlP;
    //                    lblship.Text = ship.ToString();
    //                    decimal.TryParse(lblship.Text, out ship);
    //                    decimal.TryParse(lblPrice.Text, out finalTotal);
    //                    lblPrice.Text = Math.Round((ttl + finalTotal + ship)).ToString();
    //                    Label1.Text = Math.Round((ttl + finalTotal)).ToString();
    //                    strPackage = "" + BldPkg + "";
    //                }
    //            }
    //        }
    //        else
    //        {
    //          //  divPro.Visible = false;
    //            strPackage = "<div class='col-md-12'><b style='color:red;'>No Items Available</b></div>";
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        Response.Write(ex.Message);
    //    }
    //}
}