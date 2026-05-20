using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Xml.Linq;

/// <summary>
/// Summary description for GetMasterStaticFiles
/// </summary>
/// 

public class StaticPageData
{
    public string Segment { get; set; }
    public string PageURL { get; set; }
}

public class SitemapEntry
{
    public string loc { get; set; }
    public string lastmod { get; set; }
    public string priority { get; set; }
    public string SourceFile { get; set; } // Optional: show which sitemap it came from

    public bool ImproperLink { get; set; }  // Optional: flag for improper links
}

public class FolderWithFilesAndXMLData
{
    public string FolderName { get; set; }
    public string FileName { get; set; }
    public string FileURL { get; set; }
    public string XMLData { get; set; }
}

public class FileNameWithFolderName
{
    public string FolderName { get; set; }
    public string FileName { get; set; }
}


public class FolderWithFiles
{
    public string FolderName { get; set; }
    public List<string> Files { get; set; }
}


public class GetMasterStaticFiles
{

    public static List<string> DoNotFetchFolderList = new List<string>
    {
        ".vs",
        ".git",
        "app_code",
        "assets",
        "bin",
        "documents",
        "emaildoc",
        "estimator",
        "images",
        "img",
        "js",
        "nxadm",
        "orders",
        "packages",
        "resources",
        "uploadimages",
        "webservices"
    };

    public static List<string> DoNotFetchFileExtensionList = new List<string>
    {
       ".user.ini",
       ".gitattributes",
       ".gitignore",
       ".cs",
       ".exclude",
       ".htaccess",
       ".htpasswd",
       ".json",
       ".sln",
       ".ascx",
       ".txt",
       ".xml",
       ".asax",
       ".ashx",
       ".config",
       ".yaml",
       ".master",
       "blogs-inner.aspx",
       "case-inner.aspx"
    };
    public GetMasterStaticFiles()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    public static List<FolderWithFilesAndXMLData> GetAllStaticMasterFilesWithXMLData()
    {
        SqlConnection conNW = new SqlConnection(ConfigurationManager.ConnectionStrings["conNW"].ConnectionString);



        List<FileNameWithFolderName> XMLFolderData = GetAllStaticXMLMasterFilesWithFolderName();

        List<FolderWithFilesAndXMLData> masterFileData = new List<FolderWithFilesAndXMLData>();
        try
        {
            string rootPath = HttpContext.Current.Server.MapPath("~");

            // 1. Add files directly in the root folder
            foreach (var file in Directory.GetFiles(rootPath))
            {

                string rtflNam = Path.GetFileName(file).ToLower();

                if (!DoNotFetchFileExtensionList.Any(ext => rtflNam.Contains(ext)))
                {

                    FolderWithFilesAndXMLData folderWithFilesAndXMLData = new FolderWithFilesAndXMLData();
                    folderWithFilesAndXMLData.FolderName = "root";
                    folderWithFilesAndXMLData.FileName = rtflNam;
                    folderWithFilesAndXMLData.FileURL = ConfigurationManager.AppSettings["domain"] + rtflNam;

                    if (XMLFolderData.Count > 0)
                    {
                        foreach (FileNameWithFolderName folderFile in XMLFolderData)
                        {
                            if (IsUrlInSitemap(folderFile.FileName, folderWithFilesAndXMLData.FileURL))
                            {
                                folderWithFilesAndXMLData.XMLData += folderFile.FileName + "|";

                            }
                        }
                        folderWithFilesAndXMLData.XMLData = folderWithFilesAndXMLData.XMLData == null ? "" : folderWithFilesAndXMLData.XMLData.Trim('|');

                    }


                    masterFileData.Add(folderWithFilesAndXMLData);
                }
            }


            // 2. Loop through each subfolder
            //foreach (var folder in Directory.GetDirectories(rootPath))
            //{
            //    string folderName = Path.GetFileName(folder).ToLower();
            //    if (!DoNotFetchFolderList.Contains(folderName.ToLower()))
            //    {
            //        //var folderName = Path.GetFileName(folder);
            //        var files = new List<string>();

            //        if (Directory.GetFiles(folder).Count() > 0)
            //        {
            //            foreach (var file in Directory.GetFiles(folder))
            //            {
            //                string flNam = Path.GetFileName(file).ToLower();
            //                if (!DoNotFetchFileExtensionList.Any(ext => flNam.Contains(ext)))
            //                {
            //                    FolderWithFilesAndXMLData folderWithFilesAndXMLData = new FolderWithFilesAndXMLData();
            //                    folderWithFilesAndXMLData.FolderName = folderName;
            //                    folderWithFilesAndXMLData.FileName = flNam;
            //                    folderWithFilesAndXMLData.FileURL = ConfigurationManager.AppSettings["domain"] + folderName + "/" + flNam;

            //                    if (XMLFolderData.Count > 0)
            //                    {
            //                        foreach (FileNameWithFolderName folderFile in XMLFolderData)
            //                        {

            //                            if (IsUrlInSitemap(folderFile.FileName, folderWithFilesAndXMLData.FileURL))
            //                            {
            //                                folderWithFilesAndXMLData.XMLData += folderFile.FileName + "|";

            //                            }

            //                        }
            //                    }

            //                    folderWithFilesAndXMLData.XMLData = folderWithFilesAndXMLData.XMLData == null ? "" : folderWithFilesAndXMLData.XMLData.Trim('|');

            //                    masterFileData.Add(folderWithFilesAndXMLData);


            //                }
            //            }
            //        }
            //    }
            //}

            //#region blog

            //var BlogList = Blogs.GetAllBlogListSiteMap(conNW, "");
            //for (int i = 0; i < BlogList.Rows.Count; i++)
            //{
            //    string BlogUrl = ConfigurationManager.AppSettings["domain"] + "blog/" + Convert.ToString(BlogList.Rows[i]["BlogUrl"]);

            //    FolderWithFilesAndXMLData folderWithFilesAndXMLData = new FolderWithFilesAndXMLData();
            //    folderWithFilesAndXMLData.FolderName = "root/blog(dynamic)";
            //    folderWithFilesAndXMLData.FileURL = BlogUrl;

            //    if (XMLFolderData.Count > 0)
            //    {
            //        foreach (FileNameWithFolderName folderFile in XMLFolderData)
            //        {

            //            if (IsUrlInSitemap(folderFile.FileName, folderWithFilesAndXMLData.FileURL))
            //            {
            //                folderWithFilesAndXMLData.XMLData += folderFile.FileName + "|";

            //            }

            //        }
            //    }

            //    folderWithFilesAndXMLData.XMLData = folderWithFilesAndXMLData.XMLData == null ? "" : folderWithFilesAndXMLData.XMLData.Trim('|');

            //    masterFileData.Add(folderWithFilesAndXMLData);
            //}

            //#endregion

            //#region career category
            //var jobCategoryList = JobCategory.GetAllJobCategory(conNW);
            //foreach (JobCategory job in jobCategoryList)
            //{
            //    string jobCatUrl = ConfigurationManager.AppSettings["domain"] + "jobs/" + Convert.ToString(job.CategoryUrl);
            //    FolderWithFilesAndXMLData folderWithFilesAndXMLData = new FolderWithFilesAndXMLData();
            //    folderWithFilesAndXMLData.FolderName = "root/jobs(dynamic)";
            //    folderWithFilesAndXMLData.FileURL = jobCatUrl;

            //    if (XMLFolderData.Count > 0)
            //    {
            //        foreach (FileNameWithFolderName folderFile in XMLFolderData)
            //        {

            //            if (IsUrlInSitemap(folderFile.FileName, folderWithFilesAndXMLData.FileURL))
            //            {
            //                folderWithFilesAndXMLData.XMLData += folderFile.FileName + "|";

            //            }

            //        }
            //    }

            //    folderWithFilesAndXMLData.XMLData = folderWithFilesAndXMLData.XMLData == null ? "" : folderWithFilesAndXMLData.XMLData.Trim('|');

            //    masterFileData.Add(folderWithFilesAndXMLData);
            //}
            //#endregion


            //#region career
            //var CareerList = NextwebiCareer.GetAllJobsSitemap(conNW);
            //for (int i = 0; i < CareerList.Rows.Count; i++)
            //{
            //    string jobUrl = ConfigurationManager.AppSettings["domain"] + "job/" + Convert.ToString(CareerList.Rows[i]["JobUrl"]);
            //    FolderWithFilesAndXMLData folderWithFilesAndXMLData = new FolderWithFilesAndXMLData();
            //    folderWithFilesAndXMLData.FolderName = "root/job(dynamic)";
            //    folderWithFilesAndXMLData.FileURL = jobUrl;

            //    if (XMLFolderData.Count > 0)
            //    {
            //        foreach (FileNameWithFolderName folderFile in XMLFolderData)
            //        {

            //            if (IsUrlInSitemap(folderFile.FileName, folderWithFilesAndXMLData.FileURL))
            //            {
            //                folderWithFilesAndXMLData.XMLData += folderFile.FileName + "|";

            //            }

            //        }
            //    }

            //    folderWithFilesAndXMLData.XMLData = folderWithFilesAndXMLData.XMLData == null ? "" : folderWithFilesAndXMLData.XMLData.Trim('|');

            //    masterFileData.Add(folderWithFilesAndXMLData);
            //}
            //#endregion

            //#region portfolio
            //var PortFolioList = PortfolioDetails.GetAllPrtfoliosSiteMap(conNW, "");
            //for (int i = 0; i < PortFolioList.Rows.Count; i++)
            //{
            //  string portfolioURL=  ConfigurationManager.AppSettings["domain"] + "portfolio/" + Convert.ToString(PortFolioList.Rows[i]["ClientUrl"]);

            //    FolderWithFilesAndXMLData folderWithFilesAndXMLData = new FolderWithFilesAndXMLData();
            //    folderWithFilesAndXMLData.FolderName = "root/portfolio(dynamic)";
            //    folderWithFilesAndXMLData.FileURL = portfolioURL;

            //    if (XMLFolderData.Count > 0)
            //    {
            //        foreach (FileNameWithFolderName folderFile in XMLFolderData)
            //        {

            //            if (IsUrlInSitemap(folderFile.FileName, folderWithFilesAndXMLData.FileURL))
            //            {
            //                folderWithFilesAndXMLData.XMLData += folderFile.FileName + "|";

            //            }

            //        }
            //    }

            //    folderWithFilesAndXMLData.XMLData = folderWithFilesAndXMLData.XMLData == null ? "" : folderWithFilesAndXMLData.XMLData.Trim('|');

            //    masterFileData.Add(folderWithFilesAndXMLData);
            //}
            //#endregion


        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllStaticMasterFiles", ex.Message);
        }
        return masterFileData;
    }

    public static List<FileNameWithFolderName> GetAllStaticMasterFilesWithFolderName()
    {


        List<FileNameWithFolderName> folderData = new List<FileNameWithFolderName>();
        try
        {
            string rootPath = HttpContext.Current.Server.MapPath("~");

            // 1. Add files directly in the root folder
            foreach (var file in Directory.GetFiles(rootPath))
            {

                string rtflNam = Path.GetFileName(file).ToLower();

                if (!DoNotFetchFileExtensionList.Any(ext => rtflNam.Contains(ext)))
                {
                    folderData.Add(new FileNameWithFolderName
                    {
                        FolderName = "root",
                        FileName = rtflNam
                    });
                }
            }



            // 2. Loop through each subfolder
            foreach (var folder in Directory.GetDirectories(rootPath))
            {
                string folderName = Path.GetFileName(folder).ToLower();
                if (!DoNotFetchFolderList.Contains(folderName.ToLower()))
                {
                    //var folderName = Path.GetFileName(folder);

                    if (Directory.GetFiles(folder).Count() > 0)
                    {
                        foreach (var file in Directory.GetFiles(folder))
                        {
                            string flNam = Path.GetFileName(file).ToLower();
                            if (!DoNotFetchFileExtensionList.Any(ext => flNam.Contains(ext)))
                            {
                                folderData.Add(new FileNameWithFolderName
                                {
                                    FolderName = folderName,
                                    FileName = folderName + "/" + flNam
                                });
                            }
                        }
                    }
                }
            }

        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllStaticMasterFiles", ex.Message);
        }
        return folderData;
    }

    public static List<FileNameWithFolderName> GetAllStaticXMLMasterFilesWithFolderName()
    {
        List<FileNameWithFolderName> folderData = new List<FileNameWithFolderName>();

        try
        {
            string rootPath = HttpContext.Current.Server.MapPath("~");


            // 1. Add files directly in the root folder
            List<string> rootFiles = new List<string>();
            foreach (var file in Directory.GetFiles(rootPath))
            {

                string rtflNam = Path.GetFileName(file).ToLower();

                if (rtflNam.Contains(".xml"))
                {
                    folderData.Add(new FileNameWithFolderName
                    {
                        FolderName = "root",
                        FileName = rtflNam
                    });
                }
            }



            // 2. Loop through each subfolder
            foreach (var folder in Directory.GetDirectories(rootPath))
            {
                string folderName = Path.GetFileName(folder).ToLower();
                if (!DoNotFetchFolderList.Contains(folderName.ToLower()))
                {

                    if (Directory.GetFiles(folder).Count() > 0)
                    {
                        foreach (var file in Directory.GetFiles(folder))
                        {
                            string flNam = Path.GetFileName(file).ToLower();
                            if (flNam.Contains(".xml"))
                            {
                                folderData.Add(new FileNameWithFolderName
                                {
                                    FolderName = folderName,
                                    FileName = folderName + "/" + flNam
                                });
                            }
                        }
                    }
                }
            }

        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllStaticXMLMasterFiles", ex.Message);
        }
        return folderData;
    }

    public static bool IsUrlInSitemap(string targetUrl)
    {
        bool isUrlFound = false;
        try
        {
            List<FileNameWithFolderName> XMLFolderData = GetAllStaticXMLMasterFilesWithFolderName();


            if (XMLFolderData == null || XMLFolderData.Count == 0)
            {
                return isUrlFound; // No XML files found
            }
            else
            {
                foreach (var file in XMLFolderData)
                {

                    string rootPath = HttpContext.Current.Server.MapPath("~");
                    string xmlFilePath = rootPath + "/" + file.FileName;
                    XDocument sitemap = XDocument.Load(xmlFilePath);

                    var urls = sitemap.Descendants()
                                      .Where(e => e.Name.LocalName == "loc")
                                      .Select(e => e.Value.Trim());

                    isUrlFound = urls.Contains(targetUrl, StringComparer.OrdinalIgnoreCase);
                    if (isUrlFound)
                    {
                        return isUrlFound;
                    }
                }
            }

        }
        catch (Exception ex)
        {
            // Handle exception or log
            return isUrlFound;
        }

        return isUrlFound;
    }

    public static bool DeleteUrlFromSitemap(string targetUrl, string xmlFile)
    {
        bool isDeleted = false;
        try
        {


            string rootPath = HttpContext.Current.Server.MapPath("~");
            string xmlFilePath = Path.Combine(rootPath, xmlFile);

            if (!File.Exists(xmlFilePath))
            {
                return false; // File does not exist
            }

            XDocument sitemap = XDocument.Load(xmlFilePath);

            // Find the <url> element that contains a <loc> with targetUrl
            var urlElement = sitemap.Descendants()
                                    .Where(e => e.Name.LocalName == "url")
                                    .FirstOrDefault(url => url.Elements()
                                    .Any(loc => loc.Name.LocalName == "loc" &&
                                     string.Equals(loc.Value.Trim(), targetUrl, StringComparison.OrdinalIgnoreCase)));

            if (urlElement != null)
            {
                urlElement.Remove(); // Remove the entire <url> node
                sitemap.Save(xmlFilePath); // Save the updated XML
                isDeleted = true;
                return isDeleted; // Deletion successful
            }

        }
        catch (Exception ex)
        {
            // Handle exception (e.g., log it)
            return false;
        }

        return isDeleted;
    }

    public static bool DeleteUrlFromAllSitemaps(string targetUrl)
    {
        bool isDeleted = false;
        try
        {
            List<FileNameWithFolderName> XMLFolderData = GetAllStaticXMLMasterFilesWithFolderName();

            if (XMLFolderData == null || XMLFolderData.Count == 0)
                return false; // No XML files found

            foreach (var file in XMLFolderData)
            {
                string rootPath = HttpContext.Current.Server.MapPath("~");
                string xmlFilePath = Path.Combine(rootPath, file.FileName);

                if (!File.Exists(xmlFilePath))
                    continue;

                XDocument sitemap = XDocument.Load(xmlFilePath);

                // Find all matching <url> elements with targetUrl in <loc>
                var matchingUrlElements = sitemap.Descendants()
                                                 .Where(e => e.Name.LocalName == "url" &&
                                                             e.Elements().Any(loc =>
                                                                 loc.Name.LocalName == "loc" &&
                                                                 string.Equals(loc.Value.Trim(), targetUrl, StringComparison.OrdinalIgnoreCase)))
                                                 .ToList();

                if (matchingUrlElements.Any())
                {
                    foreach (var urlElement in matchingUrlElements)
                    {
                        urlElement.Remove();
                    }

                    sitemap.Save(xmlFilePath); // Save changes to this XML file
                    isDeleted = true; // At least one deletion occurred
                }
            }
        }
        catch (Exception ex)
        {
            // Handle exception (e.g., log it)
            return false;
        }

        return isDeleted;
    }

    public static bool IsUrlInSitemap(string xmlFilePath, string targetUrl)
    {
        try
        {
            string rootPath = HttpContext.Current.Server.MapPath("~");

            xmlFilePath = rootPath + "/" + xmlFilePath;

            XDocument sitemap = XDocument.Load(xmlFilePath);

            var urls = sitemap.Descendants()
                              .Where(e => e.Name.LocalName == "loc")
                              .Select(e => e.Value.Trim());

            return urls.Contains(targetUrl, StringComparer.OrdinalIgnoreCase);
        }
        catch (Exception ex)
        {
            // Handle exception or log
            return false;
        }
    }

    public static void AppendToSitemapXml(StaticPageData[] urlsToAdd, string relativeXmlPath)
    {

        if (urlsToAdd == null || urlsToAdd.Count() == 0 || string.IsNullOrWhiteSpace(relativeXmlPath))
        {
            return;
        }

        // Resolve physical path
        string sitemapPath = HttpContext.Current.Server.MapPath("~/" + relativeXmlPath);


        // Load existing content or create new
        string existingContent = "";
        bool fileExists = File.Exists(sitemapPath);
        HashSet<string> existingUrls = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        if (fileExists)
        {
            existingContent = File.ReadAllText(sitemapPath);
            MatchCollection urlMatches = Regex.Matches(existingContent, @"<loc>(.*?)</loc>");
            foreach (Match match in urlMatches)
            {
                string locValue = HttpUtility.HtmlDecode(match.Groups[1].Value).Trim();
                existingUrls.Add(locValue);
            }
        }
        else
        {
            return; // No existing file to append to
        }

        // Prepare new <url> entries
        string timestamp = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:sszzz");
        StringBuilder newUrlNodes = new StringBuilder();

        foreach (StaticPageData rawUrl in urlsToAdd)
        {
            string encodedUrl = HttpUtility.HtmlEncode(rawUrl.PageURL.Trim());
            if (existingUrls.Contains(rawUrl.PageURL.Trim()))
                continue;

            string priority = "0.6";
            switch (rawUrl.Segment.ToLower())
            {
                case "services":
                    priority = "0.80";
                    break;
                case "technologies":
                    priority = "0.80";
                    break;
                case "solutions":
                    priority = "0.70";
                    break;
                case "hire":
                    priority = "0.70";
                    break;
                default:
                    priority = "0.60";
                    break;
            }

            newUrlNodes.AppendLine("  <url>");
            newUrlNodes.AppendLine("  <loc>"+encodedUrl+@"</loc>");
            newUrlNodes.AppendLine("    <lastmod>"+ timestamp + @"</lastmod>");
            newUrlNodes.AppendLine("    <priority>"+ priority + @"</priority>");
            newUrlNodes.AppendLine("  </url>");
        }

        if (newUrlNodes.Length == 0)
        {
            return; // No new URLs to append
        }

        StringBuilder finalContent = new StringBuilder();

        if (fileExists)
        {
            // Remove closing </urlset> to append before it
            int closingIndex = existingContent.LastIndexOf("</urlset>", StringComparison.OrdinalIgnoreCase);
            if (closingIndex > -1)
            {
                string contentBeforeEnd = existingContent.Substring(0, closingIndex);
                finalContent.Append(contentBeforeEnd);
                finalContent.AppendLine(newUrlNodes.ToString());
                finalContent.AppendLine("</urlset>");
            }
            else
            {
                // Fallback to rebuild if malformed
                finalContent.AppendLine(@"<?xml version=""1.0"" encoding=""UTF-8""?>");
                finalContent.AppendLine(@"<urlset xmlns=""http://www.sitemaps.org/schemas/sitemap/0.9"" xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xsi:schemaLocation=""http://www.sitemaps.org/schemas/sitemap/0.9 http://www.sitemaps.org/schemas/sitemap/0.9/sitemap.xsd"">");
                finalContent.AppendLine(newUrlNodes.ToString());
                finalContent.AppendLine("</urlset>");
            }
        }


        // Save file
        File.WriteAllText(sitemapPath, finalContent.ToString(), Encoding.UTF8);
    }


    public static void GenerateSitemapXml(StaticPageData[] urls, string sitemapFileName)
    {
        if (urls == null || urls.Count() == 0 || string.IsNullOrWhiteSpace(sitemapFileName))
            return;

        // Ensure filename ends with .xml
        if (!sitemapFileName.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
        {
            sitemapFileName += ".xml";
        }

        // Physical path of sitemap folder (create if doesn't exist)
        string sitemapFolder = HttpContext.Current.Server.MapPath("~/sitemap/");
        if (!Directory.Exists(sitemapFolder))
        {
            Directory.CreateDirectory(sitemapFolder);
        }

        string sitemapPath = Path.Combine(sitemapFolder, sitemapFileName);

        string timestamp = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:sszzz");

        // Start XML content
        StringBuilder sb = new StringBuilder();
        sb.AppendLine(@"<?xml version=""1.0"" encoding=""UTF-8""?>");
        sb.AppendLine(@"<urlset xmlns=""http://www.sitemaps.org/schemas/sitemap/0.9"" xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xsi:schemaLocation=""http://www.sitemaps.org/schemas/sitemap/0.9 http://www.sitemaps.org/schemas/sitemap/0.9/sitemap.xsd"">");

        foreach (StaticPageData url in urls)
        {
            string encodedUrl = HttpUtility.HtmlEncode(url.PageURL);
            string priority = "0.6";
            switch (url.Segment.ToLower())
            {
                case "services":
                    priority = "0.80";
                    break;
                case "technologies":
                    priority = "0.80";
                    break;
                case "solutions":
                    priority = "0.70";
                    break;
                case "hire":
                    priority = "0.70";
                    break;
                default:
                    priority = "0.60";
                    break;
            }
            sb.AppendLine("  <url>");
            sb.AppendLine("    <loc>"+ encodedUrl + @"</loc>");
            sb.AppendLine("    <lastmod>"+ timestamp + @"</lastmod>");
            sb.AppendLine("    <priority>"+ priority + @"</priority>");
            sb.AppendLine("  </url>");
        }

        sb.AppendLine("</urlset>");

        // Save XML to file
        File.WriteAllText(sitemapPath, sb.ToString(), Encoding.UTF8);
    }


    public static string GetLinkedXML(string pageURL)
    {
        string linkedXML = string.Empty;
        try
        {
            List<FileNameWithFolderName> XMLFolderData = GetAllStaticXMLMasterFilesWithFolderName();
            if (XMLFolderData.Count > 0)
            {
                foreach (FileNameWithFolderName folderFile in XMLFolderData)
                {
                    if (IsUrlInSitemap(folderFile.FileName, pageURL))
                    {
                        linkedXML += folderFile.FileName + "|";

                    }
                }
                linkedXML = linkedXML == string.Empty ? "" : linkedXML.Trim('|');

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetLinkedXML", ex.Message);
        }
        return linkedXML;
    }
    public static List<FolderWithFiles> GetAllStaticMasterFiles()
    {


        List<FolderWithFiles> folderData = new List<FolderWithFiles>();
        try
        {
            string rootPath = HttpContext.Current.Server.MapPath("~");

            // 1. Add files directly in the root folder
            List<string> rootFiles = new List<string>();
            foreach (var file in Directory.GetFiles(rootPath))
            {

                string rtflNam = Path.GetFileName(file).ToLower();

                if (!DoNotFetchFileExtensionList.Any(ext => rtflNam.Contains(ext)))
                {

                    rootFiles.Add(ConfigurationManager.AppSettings["domain"] + rtflNam);
                }
            }

            folderData.Add(new FolderWithFiles
            {
                FolderName = "📁 Root Folder",
                Files = rootFiles
            });

            // 2. Loop through each subfolder
            foreach (var folder in Directory.GetDirectories(rootPath))
            {
                string folderName = Path.GetFileName(folder).ToLower();
                if (!DoNotFetchFolderList.Contains(folderName.ToLower()))
                {
                    //var folderName = Path.GetFileName(folder);
                    var files = new List<string>();
                    bool folderHasFiles = false;

                    if (Directory.GetFiles(folder).Count() > 0)
                    {
                        foreach (var file in Directory.GetFiles(folder))
                        {
                            string flNam = Path.GetFileName(file).ToLower();
                            if (!DoNotFetchFileExtensionList.Any(ext => flNam.Contains(ext)))
                            {
                                folderHasFiles = true;
                                files.Add(ConfigurationManager.AppSettings["domain"] + folderName + "/" + flNam);
                            }
                        }
                    }

                    if (!folderHasFiles)
                    {
                        continue; // Skip folders without files
                    }

                    folderData.Add(new FolderWithFiles
                    {
                        FolderName = ConfigurationManager.AppSettings["domain"] + folderName,
                        Files = files
                    });

                }
            }

        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllStaticMasterFiles", ex.Message);
        }
        return folderData;
    }

    public static List<FolderWithFiles> GetAllStaticXMLMasterFiles()
    {
        List<FolderWithFiles> folderData = new List<FolderWithFiles>();

        try
        {
            string rootPath = HttpContext.Current.Server.MapPath("~");


            // 1. Add files directly in the root folder
            List<string> rootFiles = new List<string>();
            foreach (var file in Directory.GetFiles(rootPath))
            {

                string rtflNam = Path.GetFileName(file).ToLower();

                if (rtflNam.Contains(".xml"))
                {
                    rootFiles.Add(ConfigurationManager.AppSettings["domain"] + rtflNam);
                }
            }

            folderData.Add(new FolderWithFiles
            {
                FolderName = "📁 Root Folder",
                Files = rootFiles
            });

            // 2. Loop through each subfolder
            foreach (var folder in Directory.GetDirectories(rootPath))
            {
                string folderName = Path.GetFileName(folder).ToLower();
                if (!DoNotFetchFolderList.Contains(folderName.ToLower()))
                {
                    //var folderName = Path.GetFileName(folder);
                    var files = new List<string>();
                    bool folderHasFiles = false;

                    if (Directory.GetFiles(folder).Count() > 0)
                    {
                        foreach (var file in Directory.GetFiles(folder))
                        {
                            string flNam = Path.GetFileName(file).ToLower();
                            if (flNam.Contains(".xml"))
                            {
                                folderHasFiles = true;
                                files.Add(ConfigurationManager.AppSettings["domain"] + folderName + "/" + flNam);
                            }
                        }
                    }

                    if (!folderHasFiles)
                    {
                        continue; // Skip folders without files
                    }

                    folderData.Add(new FolderWithFiles
                    {
                        FolderName = ConfigurationManager.AppSettings["domain"] + folderName,
                        Files = files
                    });

                }
            }

        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllStaticXMLMasterFiles", ex.Message);
        }
        return folderData;
    }
}