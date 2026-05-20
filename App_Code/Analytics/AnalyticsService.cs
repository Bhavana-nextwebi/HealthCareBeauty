using Google.Apis.Auth.OAuth2;
using Google.Apis.AnalyticsData.v1beta;
using Google.Apis.AnalyticsData.v1beta.Data;
using Google.Apis.Services;
using System;
using System.IO;
using System.Threading.Tasks;
using System.Web;
using System.Threading;
using System.Configuration;
using System.Collections.Generic;

public class AnalyticsService
{
    private static AnalyticsDataService _analyticsService;



    public static AnalyticsDataService GetService()
    {
        if (_analyticsService == null)
        {
            throw new Exception("Google Analytics service is not initialized. Call InitializeServiceAsync() first.");
        }
        return _analyticsService;
    }
    public static async Task InitializeServiceAsync()
    {
        if (_analyticsService == null)
        {
            try
            {
                string jsonPath = System.Web.HttpContext.Current.Server.MapPath("~/App_Code/Analytics/optimistic-keel-396106-f9bb9cb3701f.json");

                GoogleCredential credential;
                using (var stream = new FileStream(jsonPath, FileMode.Open, FileAccess.Read))
                {
                    credential = await GoogleCredential.FromStreamAsync(stream, CancellationToken.None);
                }

                _analyticsService = new AnalyticsDataService(new BaseClientService.Initializer
                {
                    HttpClientInitializer = credential,
                    ApplicationName = "Healthcare Beauty"
                });
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to initialize Google Analytics service: " + ex.Message);
            }
        }
    }

    public static async Task<RunReportResponse> FetchUserEngagementData(string startDate, string endDate, string pagePath, string country, string deviceCategory)
    {
        try
        {
            await InitializeServiceAsync();
            var service = GetService();
            string propertyId = ConfigurationManager.AppSettings["GA4PropertyId"];

            var request = new RunReportRequest
            {
                Dimensions = new List<Dimension>
            {
                new Dimension { Name = "pagePath" },
                new Dimension { Name = "country" },
                new Dimension { Name = "deviceCategory" }
            },
                Metrics = new[]
                {
                new Metric { Name = "screenPageViews" },
                new Metric { Name = "averageSessionDuration" },
                new Metric { Name = "engagedSessions" },
                new Metric { Name = "totalUsers" },
                new Metric { Name = "newUsers" },
                new Metric { Name = "bounceRate" }
            },
                DateRanges = new[] { new DateRange { StartDate = startDate, EndDate = endDate } }
            };

            // Create filter expressions only if filters are provided
            List<FilterExpression> filters = new List<FilterExpression>();

            if (!string.IsNullOrEmpty(pagePath))
            {
                filters.Add(new FilterExpression
                {
                    Filter = new Filter
                    {
                        FieldName = "pagePath",
                        StringFilter = new StringFilter { MatchType = "CONTAINS", Value = pagePath }
                    }
                });
            }

            if (!string.IsNullOrEmpty(country))
            {
                filters.Add(new FilterExpression
                {
                    Filter = new Filter
                    {
                        FieldName = "country",
                        StringFilter = new StringFilter { MatchType = "EXACT", Value = country }
                    }
                });
            }

            if (!string.IsNullOrEmpty(deviceCategory))
            {
                filters.Add(new FilterExpression
                {
                    Filter = new Filter
                    {
                        FieldName = "deviceCategory",
                        StringFilter = new StringFilter { MatchType = "EXACT", Value = deviceCategory }
                    }
                });
            }

            // Only set DimensionFilter if there are filters to apply
            if (filters.Count > 0)
            {
                request.DimensionFilter = new FilterExpression
                {
                    AndGroup = new FilterExpressionList
                    {
                        Expressions = filters
                    }
                };
            }

            return await service.Properties.RunReport(request, "properties/" + propertyId).ExecuteAsync();
        }
        catch (Exception ex)
        {
            throw new Exception("Error fetching analytics data: " + ex.Message);
        }
    }

    public static async Task<RunRealtimeReportResponse> FetchRealtimeUserEngagementData(string unifiedScreenName, string country, string deviceCategory)
    {
        try
        {
            await InitializeServiceAsync();
            var service = GetService();
            string propertyId = ConfigurationManager.AppSettings["GA4PropertyId"];

            var request = new RunRealtimeReportRequest
            {
                Dimensions = new List<Dimension>
            {
                new Dimension { Name = "unifiedScreenName" },
                new Dimension { Name = "country" },
                new Dimension { Name = "deviceCategory" }
            },
                Metrics = new[]
                {
                 new Metric { Name = "activeUsers" }
            }
            };

            // Create filter expressions only if filters are provided
            List<FilterExpression> filters = new List<FilterExpression>();

            if (!string.IsNullOrEmpty(unifiedScreenName))
            {
                filters.Add(new FilterExpression
                {
                    Filter = new Filter
                    {
                        FieldName = "unifiedScreenName",
                        StringFilter = new StringFilter { MatchType = "CONTAINS", Value = unifiedScreenName }
                    }
                });
            }

            if (!string.IsNullOrEmpty(country))
            {
                filters.Add(new FilterExpression
                {
                    Filter = new Filter
                    {
                        FieldName = "country",
                        StringFilter = new StringFilter { MatchType = "EXACT", Value = country }
                    }
                });
            }

            if (!string.IsNullOrEmpty(deviceCategory))
            {
                filters.Add(new FilterExpression
                {
                    Filter = new Filter
                    {
                        FieldName = "deviceCategory",
                        StringFilter = new StringFilter { MatchType = "EXACT", Value = deviceCategory }
                    }
                });
            }

            // Only set DimensionFilter if there are filters to apply
            if (filters.Count > 0)
            {
                request.DimensionFilter = new FilterExpression
                {
                    AndGroup = new FilterExpressionList
                    {
                        Expressions = filters
                    }
                };
            }

            return await service.Properties.RunRealtimeReport(request, "properties/" + propertyId).ExecuteAsync();
        }
        catch (Exception ex)
        {
            throw new Exception("Error fetching analytics data: " + ex.Message);
        }
    }



}
