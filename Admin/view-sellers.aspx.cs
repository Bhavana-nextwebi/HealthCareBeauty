using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_view_sellers : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strUserDetails = "", strUKey = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        GetAllUsers();
    }

    public void GetAllUsers()
    {
        try
        {
            strUserDetails = "";
            List<HCBSeller> cas = HCBSeller.GetAllHCBSeller(conGV).ToList();
            int i = 0;
            foreach (HCBSeller ca in cas)
            {
                string lastlogged = ca.LastLoggedOn == "" ? "No Logs found" : "Last logged at : " + Convert.ToDateTime(ca.LastLoggedOn).ToString("dd MMM yyyy hh:mm tt") + @", Last logged IP : " + ca.LastLoggedIp + @"";
                string ft1 = ca.Status == "Blocked" ? "checked" : "";

                string sts = ca.Status == "Blocked" ? "<span id='sts_" + ca.Id + @"' class=' badge outline-badge-danger shadow'>Blocked</span>" : "<span id='sts_" + ca.Id + @"' class=' badge outline-badge-success shadow'>Active</span>";

                string chk = @"<label class='switch s-icons s-outline s-outline-info mr-2'>
    <input type='checkbox' data-id='" + ca.Id + @"' class='markBlocked' id='chk_" + ca.Id + @"' " + ft1 + @">
    <span class='slider round'></span>
</label>";
                strUserDetails += @"<tr>
                                                <td>" + (i + 1) + @"</td>  
<td>" + ca.SellerBusinessName + @"</td>
<td>" + ca.ContactPersonName + @"</td>
<td>" + ca.EmailAddress + @"</td>
<td>" + ca.Mobile + @"</td> 
<td>" + sts + @"</td> 
  <td><a href='javascript:void();' class='bs-tooltip' data-id='" + ca.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='" + lastlogged + @"'>" + ca.AddedOn + @"</a></td>  
 
<td>" + chk + @"</td>    <td class='text-center'>

                                                    <a href='add-seller.aspx?id=" + ca.Id + @"' class='bs-tooltip' data-id='" + ca.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Edit'>
                                                        <svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-edit'><path d='M11 4H4a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2v-7'></path><path d='M18.5 2.5a2.121 2.121 0 0 1 3 3L12 15l-4 1 1-4 9.5-9.5z'></path></svg></a>
                                                    <a href='javascript:void(0);' class='bs-tooltip deleteItem' data-id='" + ca.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Delete'>
                                                        <svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-trash-2'><polyline points='3 6 5 6 21 6'></polyline><path d='M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2'></path><line x1='10' y1='11' x2='10' y2='17'></line><line x1='14' y1='11' x2='14' y2='17'></line></svg></a>
                                                </td>

                                            </tr>";
                i++;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllUsers", ex.Message);
        }
    }

    [WebMethod(EnableSession = true)]
    public static string Delete(string id)
    {
        string x = "";
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            if (CreateUser.CheckAccess(conGV, "view-sellers.aspx", "Delete", HttpContext.Current.Request.Cookies["hcb_ec_id"].Value))
            {
                HCBSeller cat = new HCBSeller();
                cat.Id = Convert.ToInt32(id);
                cat.UpdatedOn = TimeStamps.UTCTime();
                cat.Status = "Deleted";
                cat.AddedBy = HttpContext.Current.Request.Cookies["hcb_ec_id"].Value;
                cat.AddedIp = CommonModel.IPAddress();
                int exec = HCBSeller.ChangeSellerStatus(conGV, cat);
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
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "Delete", ex.Message);
        }
        return x;
    }


    [WebMethod(EnableSession = true)]
    public static string BlockUsers(string id, string ftr)
    {
        string x = "";
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            if (CreateUser.CheckAccess(conGV, "view-sellers.aspx", "Edit", HttpContext.Current.Request.Cookies["hcb_ec_id"].Value))
            {
                HCBSeller cat = new HCBSeller();
                cat.Id = Convert.ToInt32(id);
                cat.UpdatedOn = TimeStamps.UTCTime();
                cat.AddedBy = HttpContext.Current.Request.Cookies["hcb_ec_id"].Value;
                cat.AddedIp = CommonModel.IPAddress();
                int exec = 0;
                if (ftr == "Yes")
                {
                    cat.Status = "Blocked";
                    exec = HCBSeller.ChangeSellerStatus(conGV, cat);
                }
                else
                {
                    cat.Status = "Active";
                    exec = HCBSeller.ChangeSellerStatus(conGV, cat);
                }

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
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "Delete", ex.Message);
        }
        return x;
    }

}