using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_manage_product : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strProductsList = "", strUKey = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        GetAllProducts();

    }

    public void GetAllProducts()
    {
        try
        {
            strProductsList = "";
            List<ProductPricesWithDiscount> productDetails = ProductPricesWithDiscount.GetAllProductsWithPricesAdmin(conGV).OrderByDescending(s => s.Id).ToList();
            int i = 0;
            foreach (ProductPricesWithDiscount pro in productDetails)
            {


                string sts = pro.Status == "Active" ? "<span id='sts_" + pro.Id + @"' class=' badge outline-badge-success shadow'>Published</span>" : "<span id='sts_" + pro.Id + @"' class=' badge outline-badge-warning shadow'>Draft</span>";
                string stk = pro.InStock == "Yes" ? "<span class=' badge badge-success'>In Stock</span>" : "<span class=' badge badge-danger '>Out Of Stock</span>";

                strProductsList += @"<tr>
                                                <td>" + (i + 1) + @"</td>

<td><a target='_blank' class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Preview Product' href='/shop/" + pro.ProductUrl + @"'><img src='/" + pro.SmallImage + @"' style='height:50px;' /></a></td>
<td>" + pro.ProductName + @" <br/>(" + pro.Category + @" - " + pro.SubCategory + @" - " + pro.Brand + @")</td>
<td><input type='text' class='form-control actprice' data-pid='" + pro.Pid + @"' data-id='" + pro.Id + @"' value='" + pro.ActualPrice + @"' /></td>
<td><input type='text' class='form-control disprice' data-pid='" + pro.Pid + @"' data-id='" + pro.Id + @"' value='" + pro.DiscountPrice + @"' /></td> 
<td>" + pro.ProductSize + @" : " + pro.SizeDesc + @"</td>
<td><span class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Added By : " + pro.AddedBy + @"' >" + sts + @"</span></td>
<td>" + stk + @"</td> 
</tr>";
                i++;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProducts", ex.Message);
        }
    }

    [WebMethod(EnableSession = true)]
    public static string ChangePrice(string id, string act, string dis)
    {
        string x = "";
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            if (CreateUser.CheckAccess(conGV, "manage-products.aspx", "Edit", HttpContext.Current.Request.Cookies["hcb_ec_id"].Value))
            {
                ProductPrices pro = new ProductPrices();
                pro.Id = Convert.ToInt32(id);
                pro.AddedOn = TimeStamps.UTCTime();
                pro.AddedIP = CommonModel.IPAddress();
                pro.AddedBy = HttpContext.Current.Request.Cookies["hcb_ec_id"].Value;
                pro.ActualPrice = act;
                pro.DiscountPrice = dis;
                int exec = ProductPrices.ManageProductPrices(conGV, pro);
                if (exec > 0)
                {
                    x = "Success";
                }
                else
                {
                    x = "W";
                }
            }
            else
            {
                x = "Permission";
            }
        }
        catch (Exception ex)
        {
            x = "W";
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "ChangePrice", ex.Message);
        }
        return x;
    }
     
}