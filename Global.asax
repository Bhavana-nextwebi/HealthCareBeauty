<%@ Application Language="C#" %>
<%@ Import Namespace="System.Web.Routing" %>

<script RunAt="server">

    void Application_Start(object sender, EventArgs e)
    {
        RegisterProducts(RouteTable.Routes);
    }

    void RegisterProducts(RouteCollection routes)
    {
        routes.Clear();
        routes.Ignore("{resource}.axd/{*pathInfo}");
        routes.MapPageRoute("404", "404", "~/404.aspx");

        routes.MapPageRoute("Category", "{CName}", "~/products.aspx");
        routes.MapPageRoute("Brand", "brands/{Brand}", "~/by-brands.aspx");
        routes.MapPageRoute("Blogs", "Blogs/{BName}", "~/blog-detail.aspx");
        routes.MapPageRoute("BlogCategory", "Blog-Category/{BCName}", "~/blog-category.aspx");
        routes.MapPageRoute("Tags", "Category/{TagName}", "~/tags.aspx");
        routes.MapPageRoute("Product", "shop/{ProductName}", "~/product-detail.aspx");
        routes.MapPageRoute("Reviews", "review/{ProductName}", "~/Reviews.aspx");
        routes.MapPageRoute("SubCategory", "{Category}/{SubCategory}", "~/products-list.aspx");
        routes.MapPageRoute("Products", "shop/{Category}/{ProductName}", "~/brand-detail.aspx");
    }

    void Application_End(object sender, EventArgs e)
    {
        //  Code that runs on application shutdown
    }

    void Application_Error(object sender, EventArgs e)
    {
        // Code that runs when an unhandled error occurs
    }

    void Session_Start(object sender, EventArgs e)
    {
        // Code that runs when a new session is started

    }

    void Session_End(object sender, EventArgs e)
    {
        // Code that runs when a session ends. 
        // Note: The Session_End event is raised only when the sessionstate mode
        // is set to InProc in the Web.config file. If session mode is set to StateServer 
        // or SQLServer, the event is not raised.

    }
    protected void Application_BeginRequest(Object sender, EventArgs e)
    {
        Response.AddHeader("X-Frame-Options", "DENY");
        // if (HttpContext.Current.Request.Url.ToString().Contains("/shop/vita-glow-night-cream-for-skin-whitening-with-in-7-days"))
        if (HttpContext.Current.Request.Url.ToString() == "https://www.healthcarebeauty.in/shop/vita-glow-night-cream-for-skin-whitening-result-within-7-days-authentic-(30g)")
        {
            // new line here
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.Status = "301 Moved Permanently";
            HttpContext.Current.Response.AddHeader("Location", "https://www.healthcarebeauty.in/shop/vita-glow-night-cream-for-skin-whitening-with-in-7-days");
        }

        // Get the current URL
        string currentUrl = Request.Url.ToString();
        string lowercaseUrl = currentUrl.ToLowerInvariant();

        if (currentUrl.Contains(".asmx") || currentUrl.Contains(".js") || currentUrl.Contains(".css") || currentUrl.Contains(".js") || currentUrl.Contains(".aspx/"))
        {

        }
        //else
        //{
        //    string path = Request.Url.AbsolutePath.ToLowerInvariant();

        //    // Case 1: Redirect default.aspx to root (only if it's not already the clean root)
        //    if (path.Contains("healthcarebeauty.in/default.aspx"))
        //    {
        //        Response.RedirectPermanent("https://www.healthcarebeauty.in", true);
        //    }
        //    // Case 2: Redirect to lowercase if not already lowercase
        //    else if (!currentUrl.Equals(lowercaseUrl, StringComparison.Ordinal))
        //    {
        //        Response.RedirectPermanent(lowercaseUrl, true);
        //    }
        //}
        //// Check if the URL is already lowercase
        else if (!currentUrl.Equals(lowercaseUrl, StringComparison.Ordinal))
        {
            // Exclude certain paths or file extensions
            string path = Request.Url.ToString();
            // Redirect to the lowercase URL
            if (!currentUrl.ToLower().Contains("healthcarebeauty.in/default.aspx") && currentUrl.ToLower() != "https://www.healthcarebeauty.in/" && currentUrl.ToLower() != "https://www.healthcarebeauty.in")
            {

                Response.RedirectPermanent(lowercaseUrl, true);
            }
        }
    }
</script>
