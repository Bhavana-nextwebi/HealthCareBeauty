using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class about_us : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ToString());
    public string strIcon = "", strAllRow = "", strProductCategory = "", strProductBrands = "", strTags = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {

            ProductCategory();
            ProductBrands();
            BindAllTags();
        }
        catch (Exception ex)
        {

        }
    }

    public void BindAllTags()
    {
        try
        {
            string query = "Select * from Tag where Status='Active'";
            SqlCommand cmd = new SqlCommand(query, conGV);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    string url = "/category/" + CommonClass.seourl(dr["TagUrl"].ToString());
                    strTags += @"<li><a href='" + url + "' >" + dr["TagUrl"].ToString() + "</a></li>";
                }
            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "BindAllTags", ex.Message);
        }
    }

    public void ProductCategory()
    {
        try
        {
            string query = "Select CategoryName from  Category where Status='Active'";
            SqlCommand cmd = new SqlCommand(query, conGV);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                string catProducts = "";
                foreach (DataRow dr in dt.Rows)
                {
                    string subProducts = "";
                 //   string query1 = "Select Category,SubCategory from  SubCategory where Category='" + dr["CategoryName"] + "' and  Status='Active'";
                    string query1 = "Select Category,SubCategory from  SubCategory where Category=@Category and  Status='Active'";
                    SqlCommand cmd1 = new SqlCommand(query1, conGV);
                    cmd1.Parameters.AddWithValue("@Category", SqlDbType.NVarChar).Value = Convert.ToString(dr["CategoryName"]);

                    SqlDataAdapter sda1 = new SqlDataAdapter(cmd1);
                    DataTable dt1 = new DataTable();
                    sda1.Fill(dt1);
                    if (dt1.Rows.Count > 0)
                    {
                        foreach (DataRow dr1 in dt1.Rows)
                        {
                            string products = "";
                          //  string query2 = "Select ProductName, Category from  ProductDetails where SubCategory='" + dr1["SubCategory"] + "' and  Status='Active'";
                            string query2 = "Select ProductName, Category from  ProductDetails where SubCategory=@SubCategory and  Status='Active'";
                            SqlCommand cmd2 = new SqlCommand(query2, conGV);
                            cmd2.Parameters.AddWithValue("@SubCategory", SqlDbType.NVarChar).Value = Convert.ToString(dr1["SubCategory"]);

                            SqlDataAdapter sda2 = new SqlDataAdapter(cmd2);
                            DataTable dt2 = new DataTable();
                            sda2.Fill(dt2);
                            if (dt2.Rows.Count > 0)
                            {

                                foreach (DataRow dr2 in dt2.Rows)
                                {
                                    string pUrl = "/shop/" + CommonClass.seourl(dr2["ProductName"].ToString());
                                    products += "<li><a href='" + pUrl + "'>" + dr2["ProductName"].ToString() + "</a></li>";
                                }
                            }
                            string scUrl = "/" + CommonClass.seourl(dr1["Category"].ToString()) + "/" + CommonClass.seourl(dr1["SubCategory"].ToString());
                            subProducts += "<li><a href='" + scUrl + "'>" + dr1["SubCategory"] + "</a><ul>" + products + "</ul></li>";
                        }

                    }

                    string cUrl = "/" + CommonClass.seourl(dr["CategoryName"].ToString());
                    strProductCategory += "<li><a href='" + cUrl + "'>" + dr["CategoryName"] + "</a><ul>" + subProducts + "</ul></li>";
                }
            }
        }
        catch (Exception ex)
        {
            //Response.Write(ex.Message);
            CommonClass.CaptureException(Request.Url.PathAndQuery, "GetAllCouponCode", ex.Message);
        }
    }

    public void ProductBrands()
    {
        try
        {
            string query = "Select BrandName from  Brand  Status='Active'";
            SqlCommand cmd = new SqlCommand(query, conGV);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    string subProducts = "";
                    string query1 = "Select Brand,ProductName from  ProductDetails where Brand=@Brand";
                    SqlCommand cmd1 = new SqlCommand(query1, conGV);
                    cmd1.Parameters.AddWithValue("@Brand", SqlDbType.NVarChar).Value = Convert.ToString(dr["BrandName"]);

                    SqlDataAdapter sda1 = new SqlDataAdapter(cmd1);
                    DataTable dt1 = new DataTable();
                    sda1.Fill(dt1);
                    if (dt1.Rows.Count > 0)
                    {
                        foreach (DataRow dr1 in dt1.Rows)
                        {
                            string scUrl = "/shop/" + CommonClass.seourl(dr1["Brand"].ToString()) + "/" + CommonClass.seourl(dr1["ProductName"].ToString());
                            subProducts += "<li><a href='" + scUrl + "'>" + dr1["ProductName"] + "</a></li>";
                        }

                    }

                    string cUrl = "/brands/" + CommonClass.seourl(dr["BrandName"].ToString());
                    strProductBrands += "<li><a href='" + cUrl + "'>" + dr["BrandName"] + "</a><ul>" + subProducts + "</ul></li>";
                }
            }
        }
        catch (Exception ex)
        {
            //Response.Write(ex.Message);
            CommonClass.CaptureException(Request.Url.PathAndQuery, "GetAllCouponCode", ex.Message);
        }
    }
}