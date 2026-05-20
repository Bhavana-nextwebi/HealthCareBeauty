using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Configuration;
using System.Data;

public partial class Admin_OrderDetails : System.Web.UI.Page
{
    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ToString());
    protected void Page_Load(object sender, EventArgs e)
    {
        PopulateSupplier();
    }
    protected void PopulateSupplier()
    {
        try
        {
            con.Open();
            SqlCommand cmd = new SqlCommand(@"select CAST(ROUND(
    TRY_CAST(oi.quantity AS DECIMAL(10,2)) * 
    TRY_CAST(pp.DiscountPrice AS DECIMAL(10,2))
, 0) AS INT) AS TotalPrice, pd.id,pd.SmallImage,pd.ProductName,oi.quantity,pp.DiscountPrice,HOverImage from OrderDetails oi inner join ProductDetails pd on oi.ProductId=pd.id inner join ProductPrices pp on oi.PriceId=pp.Id where oi.OrderId=@OrderId select *, b.Name as BuyerName, b.Email as BuyerEmail, b.Contact as BuyerContact from orders o inner join Buyers b on b.BuyerId=o.UserGuid and b.OrderId=o.OrderId where o.OrderId=@OrderId", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@OrderId", SqlDbType.NVarChar).Value = Convert.ToString(Request.QueryString["id"]);
            DataSet ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables.Count > 0)
            {
                GridView1.DataSource = ds.Tables[0];
                GridView1.DataBind();
                foreach (DataRow row in ds.Tables[1].Rows)
                {
                    sp_bno.InnerHtml = Convert.ToString(row["BookingNo"]);
                    sp_email.InnerHtml = Convert.ToString(row["BuyerEmail"]);
                    sp_name.InnerHtml = Convert.ToString(row["BuyerName"]);
                    sp_mobile.InnerHtml = Convert.ToString(row["BuyerContact"]);
                    sp_city.InnerHtml = Convert.ToString(row["City"]);
                    sp_pincode.InnerHtml = Convert.ToString(row["Pincode"]);
                    sp_address.InnerHtml = Convert.ToString(row["Locality"]);
                    sp_landmark.InnerHtml = Convert.ToString(row["Landmark"]);                   
                    sp_orderedon.InnerHtml = Convert.ToString(row["AddedOn"]);
                    sp_pm.InnerHtml = Convert.ToString(row["PaymentMode"]);
                    sp_os.InnerHtml = Convert.ToString(row["BookingStatus"]);
                    sp_ta.InnerHtml = Convert.ToString(row["TotalPrice"]);
                }
            }

        }
        catch (Exception es)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "PopulateSupplier", es.Message);
        }
        finally
        {
            con.Close();
        }
    }
}