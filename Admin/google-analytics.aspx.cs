using Google.Apis.AnalyticsData.v1beta.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class google_analytics : System.Web.UI.Page
{
    public string strAnalyticsData = "";
    protected async void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            await LoadAnalyticsData("7daysAgo", "today", "", "",""); // Default filter
        }
    }
    protected async void btnFilter_Click(object sender, EventArgs e)
    {
        string pagePath = txtPageFilter.Text.Trim();
        string country = txtLocationFilter.Text.Trim();
        string deviceCategory = ddlDevice.SelectedValue; // Get selected device


        string selectedValue = ddlDateRange.SelectedValue;
        string startDate = "";
        string endDate = "today"; // Default end date

        if (selectedValue == "yearToDate")
        {
            // Get first day of the current year in "YYYY-MM-DD" format
            startDate = new DateTime(DateTime.UtcNow.Year, 1, 1).ToString("yyyy-MM-dd");
        }
        else
        {
            startDate = selectedValue; // Uses "7daysAgo", "14daysAgo", etc.
        }

        await LoadAnalyticsData(startDate, endDate, pagePath, country, deviceCategory);
    }

    protected async void ddlDateRange_SelectedIndexChanged(object sender, EventArgs e)
    {
        string selectedValue = ddlDateRange.SelectedValue;
        string startDate = "";
        string endDate = "today"; // Default end date

        if (selectedValue == "yearToDate")
        {
            // Get first day of the current year in "YYYY-MM-DD" format
            startDate = new DateTime(DateTime.UtcNow.Year, 1, 1).ToString("yyyy-MM-dd");
        }
        else
        {
            startDate = selectedValue; // Uses "7daysAgo", "14daysAgo", etc.
        }

        string pagePath = txtPageFilter.Text.Trim();
        string country = txtLocationFilter.Text.Trim();

        string deviceCategory = ddlDevice.SelectedValue; // Get selected device

        await LoadAnalyticsData(startDate, endDate, pagePath, country, deviceCategory);
    }
    protected void ddlDevice_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddlDateRange_SelectedIndexChanged(sender, e); // Reuse logic
    }



    private async Task LoadAnalyticsData(string startDate, string endDate, string pagePath, string country,string deviceCategory)
    {
        var analyticsData = await AnalyticsService.FetchUserEngagementData(startDate, endDate, pagePath, country,deviceCategory);

        if (analyticsData != null && analyticsData.Rows != null)
        {
            int i = 0;
            foreach (Row row in analyticsData.Rows)
            {
                decimal avgSession = 0;
                decimal.TryParse(row.MetricValues[1].Value, out avgSession);
                strAnalyticsData += @"<tr>
                                        <td>" + (i+1 )+ @"</td>       
		                                <td>" + row.DimensionValues[0].Value + @"</td>
		                                <td>"+ row.DimensionValues[1].Value + @"</td>
		                                <td>"+ row.DimensionValues[2].Value + @"</td>
		                                <td>"+ row.MetricValues[0].Value + @"</td>
		                                <td>"+ Math.Round(avgSession,2) + @"</td>
		                                <td>"+ row.MetricValues[2].Value + @"</td>
		                                <td>"+ row.MetricValues[3].Value + @"</td>
		                                <td>"+ row.MetricValues[4].Value + @"</td>
		                            </tr>";
                i++;
            }


        }
    }
}