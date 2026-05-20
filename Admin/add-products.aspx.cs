using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class _add_products : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strThumbImage = "", strMobileImage = "", strCourseSylabus = "", strInternImage1 = "", strInternImage2 = "", strCertImage = "", strCourseImage = "", strBannerImage = "", strCategory = "";
    public string strProdPrices = "", strProdSeo = "", strProdFaqs = "", strProdImages = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        btnSave.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnSave, null) + ";");
        btnSeo.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnSeo, null) + ";");

        if (!IsPostBack)
        {
            BindSellers();
            BindCategories();

            GetAllBrands();
            idPid.Value = Guid.NewGuid().ToString();
            if (Request.QueryString["id"] != null)
            {
                idTabGeneral.Visible = idTabPrices.Visible = idTabGallery.Visible = idTabSeo.Visible = idTabFaqs.Visible = idRelResources.Visible = true;
                GetProductDetails();
            }
        }

    }

    #region Product region
    public void GetProductDetails()
    {
        try
        {
            List<ProductDetails> categories = ProductDetails.GetAllProductsById(conGV, Request.QueryString["id"]);
            if (categories.Count > 0)
            {
                btnSave.Text = "Update";
                ddlCategory.SelectedIndex = categories[0].Category == "" ? 0 : ddlCategory.Items.IndexOf(ddlCategory.Items.FindByText(categories[0].Category));
                ddlCategory_SelectedIndexChanged(null, null);
                ddlSubCatg.SelectedIndex = categories[0].SubCategory == "" ? 0 : ddlSubCatg.Items.IndexOf(ddlSubCatg.Items.FindByText(categories[0].SubCategory));
                ddlBrand.SelectedIndex = categories[0].Brand == "" ? 0 : ddlBrand.Items.IndexOf(ddlBrand.Items.FindByText(categories[0].Brand));
                ddlDeliveredBy.SelectedIndex = categories[0].DeliveredBy == "" ? 0 : ddlDeliveredBy.Items.IndexOf(ddlDeliveredBy.Items.FindByText(categories[0].DeliveredBy));
                ddlSeller.SelectedIndex = categories[0].SellerGuid == "" ? 0 : ddlSeller.Items.IndexOf(ddlSeller.Items.FindByValue(categories[0].SellerGuid));
                txtPTitle.Text = categories[0].PageTitle;
                txtMKeys.Text = categories[0].MetaKeys;
                txtMetaDesc.Text = categories[0].MetaDesc;
                txtBrandPgTitle.Text = categories[0].BrandPageTitle;
                txtBMkeys.Text = categories[0].BrandMetaKeys;
                txtBMetaDesc.Text = categories[0].BrandMetaDesc;

                txtProdName.Text = categories[0].ProductName;
                txtURL.Text = categories[0].ProductUrl;
                txtShortDesc.Text = categories[0].ProductShortDesc;
                txtImgTitle.Text = categories[0].ImageTitle;
                txtAltTags.Text = categories[0].AltTags;
                chbBestSelling.Checked = categories[0].BestSelling == "Yes" ? true : false;
                chbHighRecomnd.Checked = categories[0].HighlyRecomended == "Yes" ? true : false;
                chkInStock.Checked = categories[0].InStock == "Yes" ? true : false;
                chbDispHome.Checked = categories[0].Status == "Active" ? true : false;
                txtHowToUse.Text = categories[0].HowToUse;
                txtFullDesc.Text = categories[0].FullDesc;
                if (categories[0].SmallImage.Trim() != "")
                {
                    strBannerImage = "<img src='/" + categories[0].SmallImage.Trim() + "' style='max-height:60px;' />";
                    lblIndustrialInternImage1.Text = categories[0].SmallImage.Trim();
                }
                if (categories[0].HOverImage.Trim() != "")
                {
                    strMobileImage = "<img src='/" + categories[0].HOverImage.Trim() + "' style='max-height:60px;' />";
                    lblIndustrialInternImage2.Text = categories[0].HOverImage.Trim();
                }

                GetAllTags(categories[0].Category_Id);
                foreach (string s in categories[0].ProductTags.Split('|'))
                {
                    foreach (ListItem li in lstTags.Items)
                    {
                        if (s.Trim() == li.Text.Trim())
                            li.Selected = true;
                    }
                }

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetCategory", ex.Message);
        }
    }
    public void BindCategories()
    {
        try
        {
            List<Category> comps = Category.GetAllCategory(conGV).OrderBy(s => s.CategoryName).ToList();
            ddlCategory.Items.Clear();
            if (comps.Count > 0)
            {
                ddlCategory.DataSource = comps;
                ddlCategory.DataValueField = "Id";
                ddlCategory.DataTextField = "CategoryName";
                ddlCategory.DataBind();

            }
            ddlCategory.Items.Insert(0, new ListItem("Select Category", "0"));
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindCategories", ex.Message);
        }
    }

    public void BindSellers()
    {
        try
        {
            List<HCBSeller> comps = HCBSeller.GetAllHCBSeller(conGV);
            ddlSeller.Items.Clear();
            if (comps.Count > 0)
            {
                ddlSeller.DataSource = comps;
                ddlSeller.DataValueField = "SellerGuid";
                ddlSeller.DataTextField = "SellerBusinessName";
                ddlSeller.DataBind();

            }
            ddlSeller.Items.Insert(0, new ListItem("Select Seller", "0"));
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindCategories", ex.Message);
        }
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            string pageName = Path.GetFileName(Request.Path);
            if (Page.IsValid)
            {
                string tag = "";
                foreach (ListItem tags in lstTags.Items)
                {
                    if (tags.Selected)
                    {
                        tag += tags.Text.Trim() + "|";
                    }
                }
                ProductDetails cat = new ProductDetails();
                string ind1 = UploadInternImage1();
                if (ind1 == "Format")
                {
                    lblStatus.Text = "Invalid image format. .png, .jpeg, .jpg, .gif formats are required";
                    lblStatus.Attributes.Add("class", "alert alert-danger");
                    return;
                }
                string ind2 = UploadInternImage2();
                if (ind2 == "Format")
                {
                    lblStatus.Text = "Invalid image format. .png, .jpeg, .jpg, .gif formats are required";
                    lblStatus.Attributes.Add("class", "alert alert-danger");
                    return;
                }
                if (btnSave.Text == "Update")
                {
                    if (CreateUser.CheckAccess(conGV, pageName, "Edit", Request.Cookies["hcb_ec_id"].Value))
                    {
                        cat.Id = Convert.ToInt32(Request.QueryString["id"]);
                        cat.Category = ddlCategory.SelectedIndex > 0 ? ddlCategory.SelectedItem.Text.Trim() : "";
                        cat.SubCategory = ddlSubCatg.SelectedIndex > 0 ? ddlSubCatg.SelectedItem.Text.Trim() : "";
                        cat.Brand = ddlBrand.SelectedIndex > 0 ? ddlBrand.SelectedItem.Text.Trim() : "";
                        cat.DeliveredBy = ddlDeliveredBy.SelectedIndex > 0 ? ddlDeliveredBy.SelectedItem.Text.Trim() : "";
                        cat.ProductName = txtProdName.Text;
                        cat.ProductUrl = txtURL.Text;
                        cat.ProductTags = tag;
                        cat.ProductShortDesc = txtShortDesc.Text;
                        cat.ImageTitle = txtImgTitle.Text;
                        cat.AltTags = txtAltTags.Text;
                        cat.PageTitle = txtPTitle.Text;
                        cat.MetaKeys = txtMKeys.Text;
                        cat.MetaDesc = txtMetaDesc.Text;
                        cat.BrandPageTitle = txtBrandPgTitle.Text;
                        cat.BrandMetaKeys = txtBMkeys.Text;
                        cat.BrandMetaDesc = txtBMetaDesc.Text;
                        cat.InStock = chkInStock.Checked ? "Yes" : "No";
                        cat.BestSelling = chbBestSelling.Checked ? "Yes" : "No";
                        cat.HighlyRecomended = chbHighRecomnd.Checked ? "Yes" : "No";
                        cat.HowToUse = txtHowToUse.Text;
                        cat.FullDesc = txtFullDesc.Text;
                        cat.SmallImage = ind1;
                        cat.HOverImage = ind2;
                        cat.Category_Id = ddlCategory.SelectedValue;
                        cat.Sub_CatId = ddlSubCatg.SelectedValue;
                        cat.HairConcern = "";
                        cat.SkinConcern = "";
                        cat.HomeTags = "";
                        cat.Quality = "";
                        cat.UseIns = "";
                        cat.Facts = "";
                        cat.Specification = "";
                        cat.AddedBy = Request.Cookies["hcb_ec_id"].Value;
                        cat.AddedOn = TimeStamps.UTCTime();
                        cat.AddedIp = CommonModel.IPAddress();
                        cat.Status = chbDispHome.Checked ? "Active" : "Draft";
                        cat.SellerGuid = ddlSeller.SelectedItem.Value;
                        int result = ProductDetails.UpdateProductDetails(conGV, cat);
                        if (result > 0)
                        {
                            lblStatus.Text = "Product Updated successfully.";
                            lblStatus.Attributes.Add("class", "alert alert-success");
                            GetProductDetails();
                        }
                        else
                        {
                            lblStatus.Text = "There is some problem now. Please try after some time";
                            lblStatus.Attributes.Add("class", "alert alert-danger");
                        }
                    }
                    else
                    {
                        lblStatus.Text = "Access denied. Contact to your administrator";
                        lblStatus.Attributes.Add("class", "alert alert-danger");
                    }
                }
                else
                {
                    if (CreateUser.CheckAccess(conGV, pageName, "Add", Request.Cookies["hcb_ec_id"].Value))
                    {
                        string pGuid = idPid.Value;

                        cat.ProductGuid = pGuid;
                        cat.ProductId = "PTR000" + GetMaxId();
                        cat.Category = ddlCategory.SelectedIndex > 0 ? ddlCategory.SelectedItem.Text.Trim() : "";
                        cat.SubCategory = ddlSubCatg.SelectedIndex > 0 ? ddlSubCatg.SelectedItem.Text.Trim() : "";
                        cat.Brand = ddlBrand.SelectedIndex > 0 ? ddlBrand.SelectedItem.Text.Trim() : "";
                        cat.DeliveredBy = ddlDeliveredBy.SelectedIndex > 0 ? ddlDeliveredBy.SelectedItem.Text.Trim() : "";
                        cat.ProductName = txtProdName.Text;
                        cat.ProductUrl = txtURL.Text;
                        cat.ProductTags = tag;
                        cat.ProductShortDesc = txtShortDesc.Text;
                        cat.ImageTitle = txtImgTitle.Text;
                        cat.AltTags = txtAltTags.Text;
                        cat.PageTitle = "";
                        cat.MetaKeys = "";
                        cat.MetaDesc = "";
                        cat.BrandPageTitle = "";
                        cat.BrandMetaKeys = "";
                        cat.BrandMetaDesc = "";
                        cat.InStock = chkInStock.Checked ? "Yes" : "No";
                        cat.BestSelling = chbBestSelling.Checked ? "Yes" : "No";
                        cat.HighlyRecomended = chbHighRecomnd.Checked ? "Yes" : "No";
                        cat.HowToUse = txtHowToUse.Text;
                        cat.FullDesc = txtFullDesc.Text;
                        cat.SmallImage = ind1;
                        cat.HOverImage = ind2;
                        cat.BrandOrder = "1000";
                        cat.CategoryOrder = "1000";
                        cat.TagOrder = "1000";
                        cat.SubCategoryOrder = "1000";
                        cat.Category_Id = ddlCategory.SelectedValue;
                        cat.Sub_CatId = ddlSubCatg.SelectedValue;
                        cat.HairConcern = "";
                        cat.SkinConcern = "";
                        cat.HomeTags = "";
                        cat.Quality = "";
                        cat.UseIns = "";
                        cat.Facts = "";
                        cat.Specification = "";
                        cat.AddedBy = Request.Cookies["hcb_ec_id"].Value;
                        cat.AddedOn = TimeStamps.UTCTime();
                        cat.AddedIp = CommonModel.IPAddress();
                        cat.Status = "Draft";
                        cat.SellerGuid = ddlSeller.SelectedItem.Value;
                        int result = ProductDetails.InsertProductDetails(conGV, cat);
                        if (result > 0)
                        {
                            lblStatus.Text = "Product added successfully.";
                            lblStatus.Attributes.Add("class", "alert alert-success");
                            int id = ProductDetails.GetLastProductId(conGV, pGuid);
                            Response.Redirect("add-products.aspx?id=" + id);
                        }
                        else
                        {
                            lblStatus.Text = "There is some problem now. Please try after some time";
                            lblStatus.Attributes.Add("class", "alert alert-danger");
                        }
                    }
                    else
                    {
                        lblStatus.Text = "Access denied. Contact to your administrator";
                        lblStatus.Attributes.Add("class", "alert alert-danger");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            lblStatus.Text = "There is some problem now. Please try after some time";
            lblStatus.Attributes.Add("class", "alert alert-danger");
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnSave_Click", ex.Message);
        }
    }
    public string GetMaxId()
    {
        string x = "";
        try
        {
            SqlCommand cmd = new SqlCommand("select ISNULL(MAX(Id),0)+1 as Mid from ProductDetails", conGV);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                x = dt.Rows[0]["Mid"].ToString();
            }
        }
        catch (Exception ex)
        {

        }
        return x;
    }
    public string UploadInternImage1()
    {
        #region upload image
        string thumbImage = "";
        try
        {
            if (fuIndSamll.HasFile)
            {
                Random rnd = new Random();
                int rndNext = rnd.Next(1000, 9999);
                string fileExtension = Path.GetExtension(fuIndSamll.PostedFile.FileName.ToLower()), ImageGuid1 = txtProdName.Text.Replace(" ", "-").Replace(".", "").Replace("*", "").Replace(":", "").Replace("?", "").Replace(";", "").Replace("|", "") + "-thumb-" + rndNext.ToString();
                // string iconPath = Server.MapPath(".") + "\\../UploadImages\\" + ImageGuid1 + "" + fileExtension;
                string iconPath = Server.MapPath("~/UploadImages/" + ImageGuid1 + fileExtension);
                if ((fileExtension == ".jpg" || fileExtension == ".jpeg" || fileExtension == ".png" || fileExtension == ".gif" || fileExtension == ".webp"))
                {
                    try
                    {
                        if (File.Exists(Server.MapPath("~/" + Convert.ToString(lblIndustrialInternImage1.Text))))
                        {
                            File.Delete(Server.MapPath("~/" + Convert.ToString(lblIndustrialInternImage1.Text)));
                        }
                    }
                    catch (Exception ex)
                    {
                        ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "delete-UploadInternImage1", ex.Message);

                    }

                   

                    System.Drawing.Bitmap bmpPostedImageBig = new System.Drawing.Bitmap(fuIndSamll.PostedFile.InputStream);
                    System.Drawing.Image objImagesmallBig = CommonModel.ScaleImageBig(bmpPostedImageBig, bmpPostedImageBig.Height, bmpPostedImageBig.Width);
                    //CommonModel.SaveJpeg(iconPath, objImagesmallBig, 80);
                    try
                    {
                        CommonModel.SaveJpeg(iconPath, objImagesmallBig, 80);
                    }
                    catch (Exception ex)
                    {
                        ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "SaveJpeg", ex.Message);

                    }
                    thumbImage = "UploadImages/" + ImageGuid1 + "" + fileExtension;
                }
                else
                {
                    return "Format";
                }
            }
            else
            {
                thumbImage = lblIndustrialInternImage1.Text;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UploadInternImage1", ex.Message);

        }
        #endregion
        return thumbImage;
    }
    public string UploadInternImage2()
    {
        string thumbImage = "";
        #region upload image
        try
        {
           
            if (fuIndThumb.HasFile)
            {
                Random rnd = new Random();
                int rndNext = rnd.Next(1000, 9999);
                string fileExtension = Path.GetExtension(fuIndThumb.PostedFile.FileName.ToLower()), ImageGuid1 = txtProdName.Text.Replace(" ", "-").Replace(".", "").Replace("*", "").Replace(":", "").Replace("?", "").Replace(";", "").Replace("|", "") + "-big-" + rndNext.ToString(); ;
                //string iconPath = Server.MapPath(".") + "\\../UploadImages\\" + ImageGuid1 + "" + fileExtension;
                string iconPath = Server.MapPath("~/UploadImages/" + ImageGuid1 + fileExtension);
                if ((fileExtension == ".jpg" || fileExtension == ".jpeg" || fileExtension == ".png" || fileExtension == ".gif" || fileExtension == ".webp"))
                {
                    try
                    {
                        if (File.Exists(Server.MapPath("~/" + Convert.ToString(lblIndustrialInternImage2.Text))))
                        {
                            File.Delete(Server.MapPath("~/" + Convert.ToString(lblIndustrialInternImage2.Text)));
                        }
                    }
                    catch (Exception ex)
                    {
                        ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "delete-UploadInternImage2", ex.Message);

                    }

                    System.Drawing.Bitmap bmpPostedImageBig = new System.Drawing.Bitmap(fuIndThumb.PostedFile.InputStream);
                    System.Drawing.Image objImagesmallBig = CommonModel.ScaleImageBig(bmpPostedImageBig, bmpPostedImageBig.Height, bmpPostedImageBig.Width);
                    //CommonModel.SaveJpeg(iconPath, objImagesmallBig, 80);
                    try
                    {
                        CommonModel.SaveJpeg(iconPath, objImagesmallBig, 80);
                    }
                    catch (Exception ex)
                    {
                        ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "SaveJpeg", ex.Message);

                    }
                    thumbImage = "UploadImages/" + ImageGuid1 + "" + fileExtension;
                }
                else
                {
                    return "Format";
                }
            }
            else
            {
                thumbImage = lblIndustrialInternImage2.Text;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UploadInternImage2", ex.Message);

        }
        #endregion
        return thumbImage;
    }
    protected void ddlCategory_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetAllSubCategories();
        GetAllTags(ddlCategory.SelectedItem.Value);
    }
    public void GetAllSubCategories()
    {
        try
        {
            List<SubCategory> batches = SubCategory.GetAllSubCategory(conGV).Where(x => x.CategoryName == ddlCategory.SelectedItem.Text).OrderBy(s => s.SubCategoryName).ToList();
            ddlSubCatg.Items.Clear();
            if (batches.Count > 0)
            {
                ddlSubCatg.DataSource = batches;
                ddlSubCatg.DataValueField = "Id";
                ddlSubCatg.DataTextField = "SubCategoryName";
                ddlSubCatg.DataBind();
            }
            ddlSubCatg.Items.Insert(0, new ListItem("Select SubCategory", ""));
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllSubCategories", ex.Message);
        }
    }
    public void GetAllBrands()
    {
        try
        {
            List<Brand> brands = Brand.GetAllBrand(conGV).OrderBy(s => s.BrandName).ToList();
            ddlBrand.Items.Clear();
            if (brands.Count > 0)
            {
                ddlBrand.DataSource = brands;
                ddlBrand.DataValueField = "Id";
                ddlBrand.DataTextField = "BrandName";
                ddlBrand.DataBind();
            }
            ddlBrand.Items.Insert(0, new ListItem("Select Brand", ""));
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllSubCategories", ex.Message);
        }
    }
    public void GetAllTags(string cat)
    {
        try
        {
            List<Tag> batches = Tag.GetAllTags(conGV).Where(c => c.CategoryId == cat).OrderBy(s => s.TagName).ToList();
            lstTags.Items.Clear();
            if (batches.Count > 0)
            {
                lstTags.DataSource = batches;
                lstTags.DataValueField = "Id";
                lstTags.DataTextField = "TagName";
                lstTags.DataBind();
            }
            lstTags.Items.Insert(0, new ListItem("Select Tags", ""));
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllTags", ex.Message);
        }
    }
    #endregion

    #region Product Prices
    [WebMethod]
    public static string GetEditedProductPrices(string id)
    {
        string prcs = "";
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            List<ProductPrices> categories = ProductPrices.GetAllProductPrices(conGV).Where(x => x.Pid == id).ToList();
            int i = 0;
            foreach (ProductPrices pro in categories)
            {
                prcs += @"<tr>
                                                <td>" + (i + 1) + @"</td>
<td>" + pro.ProductSize + @"</td>
<td>" + pro.ActualPrice + @"</td>
<td>" + pro.DiscountPrice + @"</td>
<td><span class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Written By : " + pro.AddedBy + @"' >" + pro.AddedOn.ToString("dd/MMM/yyyy") + @"</td>
<td class='text-center'> 
                                                    <a href='javascript:void();'  class='bs-tooltip editPrice' data-id='" + pro.Id + @"' data-pid='" + pro.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Edit'>
                                                        <svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-edit'><path d='M11 4H4a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2v-7'></path><path d='M18.5 2.5a2.121 2.121 0 0 1 3 3L12 15l-4 1 1-4 9.5-9.5z'></path></svg></a>
                                                    <a href='javascript:void(0);' class='bs-tooltip deleteppItem warning confirm' data-id='" + pro.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Delete'>
                                                        <svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-trash-2'><polyline points='3 6 5 6 21 6'></polyline><path d='M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2'></path><line x1='10' y1='11' x2='10' y2='17'></line><line x1='14' y1='11' x2='14' y2='17'></line></svg></a>
                                                </td>

                                            </tr>";
                i++;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProducts", ex.Message);
        }
        return prcs;
    }

    [WebMethod]
    public static ProductPrices GetEditedPrices(string id)
    {
        ProductPrices prices = new ProductPrices();
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            prices = ProductPrices.GetAllProductPrices(conGV).Where(x => x.Id == Convert.ToInt32(id)).FirstOrDefault();
        }
        catch (Exception ex)
        {
            prices = null;
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetEditedPrices", ex.Message);
        }
        return prices;
    }

    [WebMethod]
    public static string SaveProductPrice(string pid, string ps, string sd, string ap, string dp, string s, string pr_id)
    {
        string x = "";
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            ProductPrices cat = new ProductPrices();
            cat.Pid = pid;
            cat.ProductSize = ps;
            cat.SizeDesc = sd;
            cat.ActualPrice = ap;
            cat.DiscountPrice = dp;
            cat.AddedBy = HttpContext.Current.Request.Cookies["hcb_ec_id"].Value;
            cat.AddedIP = CommonModel.IPAddress();
            cat.AddedOn = TimeStamps.UTCTime();
            cat.Status = "Active";
            if (s == "1")
            {
                if (CreateUser.CheckAccess(conGV, "add-products.aspx", "Edit", HttpContext.Current.Request.Cookies["hcb_ec_id"].Value))
                {
                    cat.Id = Convert.ToInt32(pr_id);
                    int result = ProductPrices.UpdateProductPrices(conGV, cat);
                    if (result > 0)
                    {
                        x = "Success";
                    }
                    else
                    {
                        x = "Error";
                    }
                }
                else
                {
                    x = "Permission";
                }
            }
            else
            {
                if (CreateUser.CheckAccess(conGV, "add-products.aspx", "Add", HttpContext.Current.Request.Cookies["hcb_ec_id"].Value))
                {
                    cat.Pid = pid;
                    int result = ProductPrices.InsertProductPrices(conGV, cat);
                    if (result > 0)
                    {
                        x = "Success";
                    }
                    else
                    {
                        x = "Error";
                    }
                }
                else
                {
                    x = "Permission";
                }
            }
        }
        catch (Exception ex)
        {
            x = "Error";
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnSave_Click", ex.Message);
        }
        return x;
    }

    [WebMethod(EnableSession = true)]
    public static string DeleteProductPrices(string id)
    {
        string x = "";
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            if (CreateUser.CheckAccess(conGV, "add-products.aspx", "Delete", HttpContext.Current.Request.Cookies["hcb_ec_id"].Value))
            {
                ProductPrices pro = new ProductPrices();
                pro.Id = Convert.ToInt32(id);
                pro.AddedOn = TimeStamps.UTCTime();
                pro.AddedIP = CommonModel.IPAddress();
                pro.AddedBy = HttpContext.Current.Request.Cookies["hcb_ec_id"].Value;
                int exec = ProductPrices.DeleteProductPrices(conGV, pro);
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
    #endregion

    #region product FAQS
    [WebMethod]
    public static FAQs GetEditedFAQs(string id)
    {
        FAQs f = new FAQs();
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            f = FAQs.GetAllProductFAQ(conGV).Where(x => x.Id == Convert.ToInt32(id)).FirstOrDefault();

        }
        catch (Exception ex)
        {
            f = null;
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetEditedFAQs", ex.Message);
        }
        return f;
    }

    [WebMethod]
    public static string GetAllProductsFaqs(string pid)
    {
        string faqs = "";
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            List<FAQs> productDetails = FAQs.GetAllProductFAQ(conGV).Where(s => s.Pid == pid).OrderByDescending(a => a.Id).ToList();
            int i = 0;
            foreach (FAQs pro in productDetails)
            {
                faqs += @"<tr>
                                                <td>" + (i + 1) + @"</td>
<td>" + pro.Question + @"</td>
<td>" + pro.Answer + @"</td>
<td><span class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Written By : " + pro.AddedBy + @"' >" + pro.AddedOn.ToString("dd/MMM/yyyy") + @"</td>
<td class='text-center'> 
                                                    <a href='javascript:void();' class='bs-tooltip editFaq' data-pid='" + pro.Pid + @"' data-id='" + pro.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Edit'>
                                                        <svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-edit'><path d='M11 4H4a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2v-7'></path><path d='M18.5 2.5a2.121 2.121 0 0 1 3 3L12 15l-4 1 1-4 9.5-9.5z'></path></svg></a>
                                                    <a href='javascript:void(0);' class='bs-tooltip deletepfaqItem warning confirm' data-id='" + pro.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Delete'>
                                                        <svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-trash-2'><polyline points='3 6 5 6 21 6'></polyline><path d='M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2'></path><line x1='10' y1='11' x2='10' y2='17'></line><line x1='14' y1='11' x2='14' y2='17'></line></svg></a>
                                                </td>

                                            </tr>";
                i++;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProducts", ex.Message);
        }
        return faqs;
    }

    //protected void btnFAQ_Click(object sender, EventArgs e)
    //{
    //    lblProdFaqs.Visible = true;
    //    try
    //    {
    //        string pageName = Path.GetFileName(Request.Path);
    //        if (Page.IsValid)
    //        {
    //            FAQs cat = new FAQs();
    //            if (btnFAQ.Text == "Update")
    //            {
    //                if (CreateUser.CheckAccess(conGV, pageName, "Edit", Request.Cookies["hcb_ec_id"].Value))
    //                {
    //                    cat.Id = Convert.ToInt32(Request.QueryString["pfaqid"]);
    //                    cat.Pid = Convert.ToString(Request.QueryString["id"]);
    //                    cat.Question = txtQues.Text;
    //                    cat.Answer = txtAnswer.Text;
    //                    cat.AddedBy = Request.Cookies["hcb_ec_id"].Value;
    //                    cat.AddedIp = CommonModel.IPAddress();
    //                    cat.AddedOn = TimeStamps.UTCTime();
    //                    cat.Status = "Active";
    //                    int result = FAQs.UpdateProductFaq(conGV, cat);
    //                    if (result > 0)
    //                    {
    //                        GetAllProductsFaqs();
    //                        txtAnswer.Text = txtQues.Text = "";
    //                        lblProdFaqs.Text = "Product Faqs Updated successfully.";
    //                        lblProdFaqs.Attributes.Add("class", "alert alert-success");
    //                    }
    //                    else
    //                    {
    //                        lblProdFaqs.Text = "There is some problem now. Please try after some time";
    //                        lblProdFaqs.Attributes.Add("class", "alert alert-danger");
    //                    }
    //                }
    //                else
    //                {
    //                    lblProdFaqs.Text = "Access denied. Contact to your administrator";
    //                    lblProdFaqs.Attributes.Add("class", "alert alert-danger");
    //                }
    //            }
    //            else
    //            {
    //                if (CreateUser.CheckAccess(conGV, pageName, "Add", Request.Cookies["hcb_ec_id"].Value))
    //                {
    //                    cat.Pid = Request.QueryString["id"];
    //                    cat.Question = txtQues.Text;
    //                    cat.Answer = txtAnswer.Text;
    //                    cat.AddedBy = Request.Cookies["hcb_ec_id"].Value;
    //                    cat.AddedIp = CommonModel.IPAddress();
    //                    cat.AddedOn = TimeStamps.UTCTime();
    //                    cat.Status = "Active";
    //                    int result = FAQs.InsertProductFAQs(conGV, cat);
    //                    if (result > 0)
    //                    {
    //                        GetAllProductsFaqs();
    //                        txtAnswer.Text = txtQues.Text = "";
    //                        lblProdFaqs.Text = "Product Faqs added successfully.";
    //                        lblProdFaqs.Attributes.Add("class", "alert alert-success");
    //                    }
    //                    else
    //                    {
    //                        lblProdFaqs.Text = "There is some problem now. Please try after some time";
    //                        lblProdFaqs.Attributes.Add("class", "alert alert-danger");
    //                    }
    //                }
    //                else
    //                {
    //                    lblProdFaqs.Text = "Access denied. Contact to your administrator";
    //                    lblProdFaqs.Attributes.Add("class", "alert alert-danger");
    //                }
    //            }
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        lblProdFaqs.Text = "There is some problem now. Please try after some time";
    //        lblProdFaqs.Attributes.Add("class", "alert alert-danger");
    //        ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnSave_Click", ex.Message);
    //    }
    //}

    [WebMethod]
    public static string SaveFAQs(string pid, string q, string a, string s)
    {
        string x = "";
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            FAQs cat = new FAQs();
            cat.Question = q;
            cat.Answer = a;
            cat.AddedBy = HttpContext.Current.Request.Cookies["hcb_ec_id"].Value;
            cat.AddedIp = CommonModel.IPAddress();
            cat.AddedOn = TimeStamps.UTCTime();
            if (s == "1")
            {
                cat.Status = "Active";
                if (CreateUser.CheckAccess(conGV, "add-products.aspx", "Edit", HttpContext.Current.Request.Cookies["hcb_ec_id"].Value))
                {
                    cat.Id = Convert.ToInt32(pid);
                    int result = FAQs.UpdateProductFaq(conGV, cat);
                    if (result > 0)
                    {
                        x = "Success";
                    }
                    else
                    {
                        x = "Error";
                    }
                }
                else
                {
                    x = "Permission";
                }
            }
            else
            {
                if (CreateUser.CheckAccess(conGV, "add-products.aspx", "Add", HttpContext.Current.Request.Cookies["hcb_ec_id"].Value))
                {
                    cat.Pid = pid;
                    int result = FAQs.InsertProductFAQs(conGV, cat);
                    if (result > 0)
                    {
                        x = "Success";
                    }
                    else
                    {
                        x = "Error";
                    }
                }
                else
                {
                    x = "Permission";
                }
            }
        }
        catch (Exception ex)
        {
            x = "Error";
        }
        return x;
    }

    [WebMethod(EnableSession = true)]
    public static string DeleteProductFaqs(string id)
    {
        string x = "";
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            if (CreateUser.CheckAccess(conGV, "add-products.aspx", "Delete", HttpContext.Current.Request.Cookies["hcb_ec_id"].Value))
            {
                FAQs pro = new FAQs();
                pro.Id = Convert.ToInt32(id);
                pro.AddedOn = TimeStamps.UTCTime();
                pro.AddedIp = CommonModel.IPAddress();
                pro.AddedBy = HttpContext.Current.Request.Cookies["hcb_ec_id"].Value;
                pro.Status = "Deleted";
                int exec = FAQs.DeleteProductFaq(conGV, pro);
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
    #endregion

    #region product Seo
    protected void btnSeo_Click(object sender, EventArgs e)
    {
        lblProdSeo.Visible = true;
        try
        {
            string pageName = Path.GetFileName(Request.Path);
            if (Page.IsValid)
            {
                ProductDetails cat = new ProductDetails();
                //if (btnSeo.Text == "Update")
                //{
                //    if (CreateUser.CheckAccess(conGV, pageName, "Edit", Request.Cookies["hcb_ec_id"].Value))
                //    {
                //        cat.Id = Convert.ToInt32(Request.QueryString["pseoid"]);
                //        cat.Pid = Convert.ToString(Request.QueryString["id"]);
                //        cat.PageTitle = txtPTitle.Text;
                //        cat.BrandPageTitle = txtBrandPgTitle.Text;
                //        cat.Mkeys = txtMKeys.Text;
                //        cat.Mdesc = txtMetaDesc.Text;
                //        cat.BrandMkeys = txtBMkeys.Text;
                //        cat.BrandMdesc = txtBMetaDesc.Text;
                //        cat.AddedBy = Request.Cookies["hcb_ec_id"].Value;
                //        cat.AddedIp = CommonModel.IPAddress();
                //        cat.AddedOn = TimeStamps.UTCTime();
                //        cat.Status = "Active";
                //        int result = ProductSeo.UpdateProductSEO(conGV, cat);
                //        if (result > 0)
                //        {
                //            GetAllProductsSeo();
                //            lblProdSeo.Text = "Product Seo Updated successfully.";
                //            lblProdSeo.Attributes.Add("class", "alert alert-success");
                //        }
                //        else
                //        {
                //            lblProdSeo.Text = "There is some problem now. Please try after some time";
                //            lblProdSeo.Attributes.Add("class", "alert alert-danger");
                //        }
                //    }
                //    else
                //    {
                //        lblProdSeo.Text = "Access denied. Contact to your administrator";
                //        lblProdSeo.Attributes.Add("class", "alert alert-danger");
                //    }
                //}
                //else
                //{
                if (CreateUser.CheckAccess(conGV, pageName, "Add", Request.Cookies["hcb_ec_id"].Value))
                {
                    cat.Id = Convert.ToInt32(Request.QueryString["id"]);
                    cat.PageTitle = txtPTitle.Text;
                    cat.BrandPageTitle = txtBrandPgTitle.Text;
                    cat.MetaKeys = txtMKeys.Text;
                    cat.MetaDesc = txtMetaDesc.Text;
                    cat.BrandMetaKeys = txtBMkeys.Text;
                    cat.BrandMetaDesc = txtBMetaDesc.Text;
                    cat.AddedBy = Request.Cookies["hcb_ec_id"].Value;
                    cat.AddedIp = CommonModel.IPAddress();
                    cat.AddedOn = TimeStamps.UTCTime();
                    // cat.MetaRobotIndex = ChkRobot.Checked ? "Yes" : "No";
                    cat.Status = "Active";
                    int result = ProductDetails.UpdateProductSeoDetails(conGV, cat);
                    if (result > 0)
                    {
                        //txtPTitle.Text = txtBrandPgTitle.Text = txtBMkeys.Text = txtBMetaDesc.Text = txtMKeys.Text = txtMetaDesc.Text = "";

                        lblProdSeo.Text = "Product SEO Updated successfully.";
                        lblProdSeo.Attributes.Add("class", "alert alert-success");
                    }
                    else
                    {
                        lblProdSeo.Text = "There is some problem now. Please try after some time";
                        lblProdSeo.Attributes.Add("class", "alert alert-danger");
                    }
                }
                else
                {
                    lblProdSeo.Text = "Access denied. Contact to your administrator";
                    lblProdSeo.Attributes.Add("class", "alert alert-danger");
                }
                //}
            }
        }
        catch (Exception ex)
        {
            lblProdSeo.Text = "There is some problem now. Please try after some time";
            lblProdSeo.Attributes.Add("class", "alert alert-danger");
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnSave_Click", ex.Message);
        }
    }

    [WebMethod(EnableSession = true)]
    public static string DeleteProductSeo(string id)
    {
        string x = "";
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            if (CreateUser.CheckAccess(conGV, "add-products.aspx", "Delete", HttpContext.Current.Request.Cookies["hcb_ec_id"].Value))
            {
                ProductSeo pro = new ProductSeo();
                pro.Id = Convert.ToInt32(id);
                pro.AddedOn = TimeStamps.UTCTime();
                pro.AddedIp = CommonModel.IPAddress();
                pro.AddedBy = HttpContext.Current.Request.Cookies["hcb_ec_id"].Value;
                pro.Status = "Deleted";
                int exec = ProductSeo.DeleteProductSeo(conGV, pro);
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
    #endregion

    #region product images
    public void GetAllEditedBannerImages()
    {
        try
        {
            strProdImages = "";
            List<ProductGallery> categories = ProductGallery.GetAllProductGallery(conGV).Where(x => x.Pid == Request.QueryString["id"]).ToList();
            int i = 0;
            foreach (ProductGallery img in categories)
            {
                strProdImages += @"<tr>
                                                <td>" + (i + 1) + @"</td>
                                                <td><img src='/" + img.Images + @"' style='max-height:50px;' /></td>
                                                <td>" + img.AddedOn.ToString("dd/MMM/yyyy") + @"</td>
                                                <td class='text-center'> 
                                                     <a href='javascript:void(0);' class='bs-tooltip deletePImgItem' data-id='" + img.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Delete'>
                                                        <svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-trash-2'><polyline points='3 6 5 6 21 6'></polyline><path d='M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2'></path><line x1='10' y1='11' x2='10' y2='17'></line><line x1='14' y1='11' x2='14' y2='17'></line></svg></a>
                                                </td>

                                            </tr>";
                i++;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProductImages", ex.Message);
        }
    }
    #endregion

    [WebMethod]
    public static List<ProductGallery> GetProductGalleries(string id)
    {

        List<ProductGallery> gal = new List<ProductGallery>();
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            gal = ProductGallery.GetAllProductGalleryByProductId(conGV, id).OrderBy(x => x.GalleryOrder).ToList();
        }
        catch (Exception ex)
        {

        }
        return gal;
    }

    [WebMethod(EnableSession = true)]
    public static string DeleteGallery(string id)
    {
        string x = "";
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            if (CreateUser.CheckAccess(conGV, "add-products.aspx", "Delete", HttpContext.Current.Request.Cookies["hcb_ec_id"].Value))
            {
                ProductGallery productGallery = new ProductGallery();
                productGallery.Id = Convert.ToInt32(id);
                productGallery.AddedOn = TimeStamps.UTCTime();
                productGallery.AddedIp = CommonModel.IPAddress();
                productGallery.AddedBy = HttpContext.Current.Request.Cookies["hcb_ec_id"].Value;
                productGallery.Status = "Deleted";
                int exec = ProductGallery.DeleteProductGallery(conGV, productGallery);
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
    public static int ImageOrderUpdate(string package)
    {
        int status = 1;

        string[] str = package.Split('|');
        SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
        try
        {
            if (CreateUser.CheckAccess(conGV, "add-products.aspx", "Edit", HttpContext.Current.Request.Cookies["hcb_ec_id"].Value))
            {
                for (int i = 0; i < str.Length; i++)
                {
                    ProductGallery catG = new ProductGallery();
                    catG.Id = str[i] == "" ? 0 : Convert.ToInt32(str[i]);
                    catG.GalleryOrder = i;
                    ProductGallery.UpdateGalleryOrderB(conGV, catG);
                }
                status = 0;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "ImageOrderUpdate", ex.Message);
            status = 1;
        }

        return status;
    }

    [WebMethod]
    public static List<ProductResouces> GetProductResources(string id)
    {

        List<ProductResouces> gal = new List<ProductResouces>();
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            gal = ProductResouces.GetAllProductResoucesByProductId(conGV, id).OrderBy(x => x.GalleryOrder).ToList();
        }
        catch (Exception ex)
        {

        }
        return gal;
    }

    [WebMethod(EnableSession = true)]
    public static string DeleteResource(string id)
    {
        string x = "";
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            if (CreateUser.CheckAccess(conGV, "add-products.aspx", "Delete", HttpContext.Current.Request.Cookies["hcb_ec_id"].Value))
            {
                ProductResouces productGallery = new ProductResouces();
                productGallery.Id = Convert.ToInt32(id);
                productGallery.AddedOn = TimeStamps.UTCTime();
                productGallery.AddedIp = CommonModel.IPAddress();
                productGallery.AddedBy = HttpContext.Current.Request.Cookies["hcb_ec_id"].Value;
                productGallery.Status = "Deleted";
                int exec = ProductResouces.DeleteProductResouces(conGV, productGallery);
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