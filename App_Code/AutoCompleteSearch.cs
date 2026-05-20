using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

public class AutoCompleteSearch
{

    #region AutoCompleteSearch
    public string value { get; set; }
    public string category { get; set; }
    public string Subcategory { get; set; }
    public string label { get; set; }
    public string surl { get; set; }
    public string imgurl { get; set; }
    #endregion

    #region AutoCompleteSearch Methods
    public static List<AutoCompleteSearch> GetSearchedProduct(SqlConnection conGV, string para)
    {
        List<AutoCompleteSearch> slp = new List<AutoCompleteSearch>();
        try
        {
            SqlCommand cmd_old = new SqlCommand("Select top 12 pd.*, pp.Id as Pid, pp.ActualPrice, pp.DiscountPrice, pp.ProductSize, pp.SizeDesc from ProductDetails as pd inner join  ProductPrices as pp on pp.Pid= pd.Id and pp.Id = (SELECT TOP 1 p.id FROM ProductPrices p  WHERE p.Pid = pd.Id and p.Status='Active' ORDER BY try_convert(decimal(10,2), p.DiscountPrice )) Where pd.Status='Active' and (pd.ProductName like '%'+@para+'%' or pd.Category like '%'+@para+'%' or pd.SubCategory like '%'+@para+'%')", conGV);
            SqlCommand cmd = new SqlCommand(@"Select top 12 pd.*, pp.Id as Pid, pp.ActualPrice, pp.DiscountPrice, pp.ProductSize, pp.SizeDesc from ProductDetails as pd inner join  ProductPrices as pp on pp.Pid= pd.Id and pp.Id = (SELECT TOP 1 p.id FROM ProductPrices p  WHERE p.Pid = pd.Id and p.Status='Active' ORDER BY try_convert(decimal(10,2), p.DiscountPrice )) Where pd.Status='Active' and
                                          (pd.ProductName like '%'+@para+'%' or pd.Category like '%'+@para+'%' or pd.SubCategory like '%'+@para+'%'  or exists (
     select 1 
     from string_split(pd.MetaKeys, ',') s
     where ltrim(rtrim(s.value)) like '%'+@para+'%'))", conGV);
            cmd.Parameters.AddWithValue("@para", SqlDbType.NVarChar).Value = para;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable ds = new DataTable();
            da.Fill(ds);
            if (ds.Rows.Count > 0)
            {
                foreach (DataRow row in ds.Rows)
                {
                    AutoCompleteSearch fp1 = new AutoCompleteSearch();
                    fp1.value = Convert.ToString(row["Id"]);
                    fp1.category = Convert.ToString(row["Category"]);
                    fp1.Subcategory = Convert.ToString(row["SubCategory"]);
                    fp1.imgurl = Convert.ToString(row["SmallImage"]);
                    fp1.label = Convert.ToString(row["ProductName"]);
                    fp1.surl = "/shop/" + CommonClass.seourl(Convert.ToString(row["ProductName"]));
                    slp.Add(fp1);
                }
            }
            else
            {
                AutoCompleteSearch fp1 = new AutoCompleteSearch();
                fp1.value = "";
                fp1.category = "";
                fp1.Subcategory = "";
                fp1.imgurl = "";
                fp1.label = "No results found. click here to request the product";
                fp1.surl = "/contactus";
                slp.Add(fp1);
            }
        }
        catch (Exception es)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "AutoComplete", es.Message);
        }
        return slp;
    }
    #endregion
}