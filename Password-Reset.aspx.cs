using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class privacy_policy : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ToString());
    public string strCat = "", strSCat = "", strname = "", strCats = "", strCats1 = "", strCats2 = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request.Cookies["user_guid"] != null)
            {
                GetDetails();
                bflog.Visible = false;
                Log.Visible = true;
            }
            else
            {
                bflog.Visible = true;
                Log.Visible = false;
            }
            GetAllCategory();
            GetCategory();
        }
    }

    protected void btnChange_Click(object sender, EventArgs e)
    {
        Label1.Visible = true;
        try
        {
           // SqlCommand cm = new SqlCommand("update User_Details set Pwd=HASHBYTES('SHA2_512','" + txtPswd.Text + "') where User_Guid=@User_Guid", conGV);
            SqlCommand cm = new SqlCommand("update User_Details set Pwd=@Password where User_Guid=@User_Guid", conGV);
            cm.Parameters.AddWithValue("@User_Guid", SqlDbType.NVarChar).Value = Request.QueryString["id"];
            cm.Parameters.AddWithValue("@Password", SqlDbType.NVarChar).Value =CommonModel.Encrypt(txtPswd.Text);
            conGV.Open();
            int res = cm.ExecuteNonQuery();
            conGV.Close();
            if (res > 0)
            {
                Label1.Text = "Password Changed Successfully....";
                Label1.Attributes.Add("class", "alert alert-success");
            }
            else
            {
                Label1.Text = "There Is Some Error Some Error Please Try After Sometime..";
                Label1.Attributes.Add("class", "alert alert-danger");
            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "btnChange_Click", ex.Message);
        }
    }

    public void GetDetails()
    {
        try
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand("select * from user_details where user_guid=@user_guid", conGV);
            cmd.Parameters.AddWithValue("@user_guid", SqlDbType.NVarChar).Value = Request.Cookies["user_guid"].Value.ToString();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                strname = dt.Rows[0]["Name"].ToString();
            }
        }
        catch (Exception ex)
        {

            throw;
        }
    }

    protected void lnklogout_Click(object sender, EventArgs e)
    {
        Session.Abandon();
        Session.Clear();
        Response.Cookies["user_guid"].Expires = DateTime.Now.AddDays(-5);
        Response.Redirect("/");
    }

    public void GetCategory()
    {
        try
        {
            string cat = ""; string url = "";
            string query = "Select * from Add_Category where id in(4,5,6)";
            SqlCommand cmd = new SqlCommand(query, conGV);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    url = "";
                    cat += @"<li><a href='" + url + @"'>" + dr["Category"] + @" <i class='fa fa-chevron-down'></i></a>
                                        <ul class='sub-menu left'>
                                        " + GetSubCategory(dr["Id"].ToString()) + @"
                                        </ul>
                                    </li>";
                }
                // strSCat = @"<ul class='nav navbar-nav'>" + cat + @"</ul>";
            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "GetCategory", ex.Message);
        }
    }

    public void GetAllCategory()
    {
        try
        {
            string cat = ""; string url = "";
            string query = "Select * from Add_Category";
            SqlCommand cmd = new SqlCommand(query, conGV);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                //foreach (DataRow dr in dt.Rows)
                //{
                // url = "/" + seourl(dr["Category"].ToString());
                strCat = @"<ul class='sub-menu'>
                                        " + GetSubCategory("Skin Care") + @"
                                        </ul>";
                strSCat = @"<ul class='sub-menu'>
                                        " + GetSubCategory("Hair Care") + @"
                                        </ul>";
                strCats = @"<ul class='sub-menu left'>
                                        " + GetSubCategory("Ayurvedic Makeup") + @"
                                        </ul>";
                strCats1 = @"<ul class='sub-menu left'>
                                        " + GetSubCategory("Mommy And Baby Care") + @"
                                        </ul>";
                strCats2 = @"<ul class='sub-menu left'>
                                        " + GetSubCategory("Soaps") + @"
                                        </ul>";
                //}
                //strCat = @"<ul class='nav navbar-nav'>" + cat + @"</ul>";
            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "GetAllCategory", ex.Message);
        }
    }

    public string GetSubCategory(string cat)
    {
        string x = "";
        try
        {
            string query = "Select * from Add_SubCategory where Category='" + cat + "' order by Convert(int,OrderBy)";
            SqlCommand cmd = new SqlCommand(query, conGV);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    string url = "/" + seourl(dr["Category"].ToString()) + "/" + seourl(dr["Sub_Category"].ToString());
                    x += "<li><a href='" + url + @"' class='dez-page'>" + dr["Sub_Category"] + @"</a></li>";
                }
            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "GetSubCategory", ex.Message);
        }
        return x;
    }

    public string GetSubCat(string id)
    {
        string x = "";
        try
        {
            string y = "";
            string query = "Select * from Add_SubCategory where Category_Id=1";
            SqlCommand cmd = new SqlCommand(query, conGV);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                string strsc = "";
                int i = 0;
                foreach (DataRow dr in dt.Rows)
                {
                    string url = "/" + seourl(dr["Category"].ToString()) + "/" + seourl(dr["Sub_Category"].ToString());
                    string cat = "";
                    if (strsc == dr["Type"].ToString())
                    {
                        cat = "";
                    }
                    else
                    {
                        cat = @"<li class='w50'><h3>" + dr["Type"] + @"</h3>";
                    }
                    y += cat + @"<p><a href='" + url + "' class='dez-page'>" + dr["Sub_Category"] + @"</a></p>";
                    strsc = dr["Type"].ToString();
                    i++;
                }
                x += @"" + y + @"</li>";
            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "GetSubCat", ex.Message);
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
}