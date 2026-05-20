using Google.Apis.AnalyticsData.v1beta.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class realtime_google_analytics : System.Web.UI.Page
{
    public string strAnalyticsData = "";
    protected async void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            await LoadAnalyticsData("", "", ""); // Default filter
        }
    }
    protected async void btnFilter_Click(object sender, EventArgs e)
    {
        string pagePath = txtPageFilter.Text.Trim();
        string country = txtLocationFilter.Text.Trim();
        string deviceCategory = ddlDevice.SelectedValue; // Get selected device




        await LoadAnalyticsData(pagePath, country, deviceCategory);
    }

    protected async void ddlDateRange_SelectedIndexChanged(object sender, EventArgs e)
    {


        string pagePath = txtPageFilter.Text.Trim();
        string country = txtLocationFilter.Text.Trim();

        string deviceCategory = ddlDevice.SelectedValue; // Get selected device

        await LoadAnalyticsData(pagePath, country, deviceCategory);
    }
    protected void ddlDevice_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddlDateRange_SelectedIndexChanged(sender, e); // Reuse logic
    }



    private async Task LoadAnalyticsData(string pagePath, string country, string deviceCategory)
    {
        var analyticsData = await AnalyticsService.FetchRealtimeUserEngagementData(pagePath, country, deviceCategory);


        if (analyticsData != null && analyticsData.Rows != null)
        {
            int i = 0;
            foreach (Row row in analyticsData.Rows)
            {

                strAnalyticsData += @"<tr>
                                  <td>" + (i + 1) + @"</td>       
                                  <td>" + row.DimensionValues[0].Value + @"</td>
                                  <td>" + row.DimensionValues[1].Value + @"</td>
                                  <td>" + row.DimensionValues[2].Value + @"</td>
                                  <td>" + row.MetricValues[0].Value + @"</td>
                              
                              </tr>";
                i++;
            }


        }
    }


}
