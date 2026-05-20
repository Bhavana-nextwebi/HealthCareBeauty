using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class brand_detail_old : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ToString());
    public string prid = "", strProducts = "", strPName = "", strWeight = "", strBr = "", strImg = "", strDesc = "", strRev = "", strActual = "", strDiscount = "", strRatingCount = "";
    public string strFacts = "", strInside = "", strQuality = "", strCart = "", strStock = "", strRituals = "", strProductName = "", strShortDesc = "", strPercentage = "", strTags = "", strBrandnCat = "", strBrandnCatUrl = "";
    public string strPId = "", strFAQ = "", strFaq2 = "", strProductId = "", strRevCount = "", strBrandnSubCat = "", strBrandnSubCatUrl = "", strPImage = "";
    protected void Page_Load(object sender, EventArgs e)
    {

        strPName = urlval(Convert.ToString(RouteData.Values["ProductName"]));
        strBr = urlval(Convert.ToString(RouteData.Values["Category"]));


        GetProductDetailsByBrand();
        GetProductImages();
        GetReviews();
    }

    public void GetReviews()
    {
        try
        {
            strRev = "";
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand("select *, (Select Count(Id) From AddRatings where Status='Approved' and ProductId=@ProductId) As TotalR from AddRatings where Status='Approved' and ProductId=@ProductId", conGV);
            cmd.Parameters.AddWithValue("@ProductId", SqlDbType.NVarChar).Value = strPId;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                strRevCount = Convert.ToString(dt.Rows[0]["TotalR"]);
                foreach (DataRow dr in dt.Rows)
                {
                    decimal rate = 0;
                    decimal.TryParse(Convert.ToString(dr["Ratings"]), out rate);
                    strRev += @"<li class='comment'> <div class='comment-body'> <div class='comment-author vcard'> 
                                                                                                    <cite class='fn'>" + dr["Name"] + @"</cite> <span class='says'>says:</span>
                                                                                                </div>
                                                                                                <div class='comment-meta'><a href='#'>&nbsp;" + Convert.ToDateTime(dr["Added_On"]).ToString("MMMM dd, yyyy") + @" </a> </div>

                                                                                                <div class='ratings'>
                                                                                                    <div class='rating-box'>
                                                                                                        <div style='width: " + (rate * 20) + @"%' class='rating'></div>
                                                                                                    </div> 
                                                                                                </div> 
                                                                                                <p> " + dr["Message"] + @"
                                                                                                </p>

                                                                                            </div> 
                                                                                        </li>";
                }
            } 
            else
            {
                strRevCount = dt.Rows.Count.ToString();
            }
        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
            CommonClass.CaptureException(Request.Url.PathAndQuery, "GetReviews", ex.Message);
        }
    }

    public void GetProductImages()
    {
        try
        {
            string img = "", main = "", climg = "";
            string query = "select * from Add_Images i inner join Add_Products p on p.Id=i.ProductId where p.ProductId=@PId";
            SqlCommand cmd = new SqlCommand(query, conGV);
            cmd.Parameters.AddWithValue("@PId", SqlDbType.NVarChar).Value = strProductId;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    img += @"<li class=' ' id='mainNav'><a href='#" + dr["Id"] + @"' class='active1'>
                              <img src = '/" + dr["Image"] + @"' alt='" + dr["AltTag"] + @"' /></a></li>";
                    main += @"<li id='" + dr["Id"] + @"' class='page-section'>
                                                <a href = '/" + dr["Image"] + @"' class='lsb-preview draggable' data-lsb-group='header'>
                                                    <img src = '/" + dr["Image"] + @"' title='" + dr["ImageTitle"] + @"' alt='" + dr["AltTag"] + @"' ></a></li>";

                    climg += @"<li class='page-section'>
                                                <a href = '/" + dr["Image"] + @"' class='lsb-preview draggable' data-lsb-group='header'>
                                                    <img src = '/" + dr["Image"] + @"' title='" + dr["ImageTitle"] + @"' alt='" + dr["AltTag"] + @"' ></a></li>";
                }
                strImg = @"<div class='col-md-3 hidden-xs'>
                                              <div class='cart sticky-top'>
                                            <ul class='left-slide  one1 navigation'>" + img + @"</ul>
                                        </div>
                                    </div><div class='col-md-12 col-lg-9 gallery'>
                                        <ul class='left-slide navigation hidden-xs'>" + main + @"</ul>
                                        <ul class='left-slide navigation hidden-md owl-carousel'>" + climg + @"</ul>
                                    </div>";
            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "GetProductImages", ex.Message);
        }
    }
     
    public void GetFaq()
    {
        try
        {
            string query = "Select * from AddFAQ where ProductId=@ProductId ";
            SqlCommand cmd = new SqlCommand(query, conGV);
            cmd.Parameters.AddWithValue("@ProductId", SqlDbType.NVarChar).Value = strPId;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                int i = 0;
                foreach (DataRow dr in dt.Rows)
                {
                    string comma = dt.Rows.Count == (i + 1) ? "" : ",";
                    // strFAQ += "{ \"@type\":\"Question\",\"name\":\"" + dr["question"] + "\",\"acceptedAnswer\":{ \"@type\":\"Answer\",\"text\":\"" + dr["answer"] + "\"}} " + comma;

                    strFaq2 += @"<div class='panel'> <div class='acod-head'>
                                                                                    <h6 class='acod-title'>
                                                                                        <a href='#' data-toggle='collapse' data-target='#faq" + dr["id"] + @"' class='' aria-expanded='true'>" + (i + 1) + @". " + dr["question"] + @"</a> </h6>
                                                                                </div>
                                                                                <div id='faq" + dr["id"] + @"' class='acod-body collapse show' data-parent='#accordion1' style=''>
                                                                                    <div class='acod-content'>" + dr["answer"] + @"</div>
                                                                                </div>
                                                                            </div>";

                    i++;
                }
            }
            else
            {
                // strFAQ = "{ \"@type\":\"Question\",\"name\":\"Is there any side effect ? \",\"acceptedAnswer\":{ \"@type\":\"Answer\",\"text\":\"No.There is no side effect.\"}}";

                strFaq2 += @"<div class='panel'> <div class='acod-head'  itemscope itemprop='mainEntity' itemtype='https://schema.org/Question'>
<h6 class='acod-title'  itemprop='name' ><a href='#' data-toggle='collapse' data-target='#faq1' class='' aria-expanded='true'>1. How fast will it take for one to experience skin whitening after taking Glutathione tablets?</a> </h6>
</div><div id='faq1' class='acod-body collapse show' data-parent='#accordion1' style='' itemscope itemprop='acceptedAnswer' itemtype='https://schema.org/Answer'><div class='acod-content' itemprop='text'>Duration of regular systemic impact on an average individual:<br/>
Fair to mediocre brown Complexion – 1 to 3 Months<br/>
Dark Brown Complexion – 1 to 6 Months<br/>
Extremely dark Complexion – 6 to 12 months<br/>
Black Complexion – 12 to 24 months</div></div></div>

<div class='panel'> <div class='acod-head'  itemscope itemprop='mainEntity' itemtype='https://schema.org/Question'>
<h6 class='acod-title'  itemprop='name' ><a href='#' data-toggle='collapse' data-target='#faq2' class='' aria-expanded='true'>2. Why some people get results quickly and others take a long time while using glutathione products?</a> </h6>
</div><div id='faq2' class='acod-body collapse show' data-parent='#accordion1' style='' itemscope itemprop='acceptedAnswer' itemtype='https://schema.org/Answer'><div class='acod-content' itemprop='text'>Everybody has different metabolism and body weight. The fact that some people see results quickly is because their bodies have absorbed the components well and that's why it gives them a fast result.</div></div></div>

<div class='panel'> <div class='acod-head'  itemscope itemprop='mainEntity' itemtype='https://schema.org/Question'>
<h6 class='acod-title'  itemprop='name' ><a href='#' data-toggle='collapse' data-target='#faq3' class='' aria-expanded='true'>3. What is the recommended dosage of glutathione to achieve faster and visible results?</a> </h6>
</div><div id='faq3' class='acod-body collapse show' data-parent='#accordion1' style='' itemscope itemprop='acceptedAnswer' itemtype='https://schema.org/Answer'><div class='acod-content' itemprop='text'>To achieve a faster result the right dosage for several people must be based on his/her body weight and skin tone. The standard dosage is 20-40mg per kilogram of body weight for 3 to 6 months.</div></div></div>

<div class='panel'> <div class='acod-head'  itemscope itemprop='mainEntity' itemtype='https://schema.org/Question'>
<h6 class='acod-title'  itemprop='name' ><a href='#' data-toggle='collapse' data-target='#faq4' class='' aria-expanded='true'>4. Do you think it is right to take a higher dosage of GLUTATHIONE  TABLETS?</a> </h6>
</div><div id='faq4' class='acod-body collapse show' data-parent='#accordion1' style='' itemscope itemprop='acceptedAnswer' itemtype='https://schema.org/Answer'><div class='acod-content' itemprop='text'>There is no such thing as overdosage in whitening supplements. Fundamentally Glutathione is given at a daily dose of more than 500mg to certain patients. GLUTATHIONE and its components are all supplements; they are in existence in our body. They are water-soluble which just means that if there's anything in excess, it will be just excreted through urine or bile.
Some people with darker skin tone report that taking GLUTATHIONE along with vitamin C for three to six months or more lightens the color of their skin.</div></div></div>

<div class='panel'> <div class='acod-head'  itemscope itemprop='mainEntity' itemtype='https://schema.org/Question'>
<h6 class='acod-title'  itemprop='name' ><a href='#' data-toggle='collapse' data-target='#faq5' class='' aria-expanded='true'>5. Is it ok to continue some whitening cream or gel along with GLUTATHIONE TABLETS?</a> </h6>
</div><div id='faq5' class='acod-body collapse show' data-parent='#accordion1' style='' itemscope itemprop='acceptedAnswer' itemtype='https://schema.org/Answer'><div class='acod-content' itemprop='text'>There is no problem if you continue using your usual skincare regimen (creams, lotions) but once the whitening process has started you might not need to purchase any creams to apply on skin. GLUTATHIONE  TABLET alone is ok and you will see it for yourself.</div></div></div>

<div class='panel'> <div class='acod-head'  itemscope itemprop='mainEntity' itemtype='https://schema.org/Question'>
<h6 class='acod-title'  itemprop='name' ><a href='#' data-toggle='collapse' data-target='#faq6' class='' aria-expanded='true'>6. How does the GLUTATHIONE TABLETS process start? Can it give an equal skin tone all over?</a> </h6>
</div><div id='faq6' class='acod-body collapse show' data-parent='#accordion1' style='' itemscope itemprop='acceptedAnswer' itemtype='https://schema.org/Answer'><div class='acod-content' itemprop='text'>The reason why skin becomes white by using GLUTATHIONE TABLETS is that it reverses the dark melanin pigments turning to a light pigment and reduces melanocytes which produce melanin. Less the melanin, whiter the skin. The whitening process starts inside the skin going outside, that's the reason why it takes time to be able to see an initial change in your skin tone. The whitening process goes head to foot meaning that you will have a white even skin tone in your whole body.</div></div></div>

<div class='panel'> <div class='acod-head'  itemscope itemprop='mainEntity' itemtype='https://schema.org/Question'>
<h6 class='acod-title'  itemprop='name' ><a href='#' data-toggle='collapse' data-target='#faq7' class='' aria-expanded='true'>7. How do I consider GLUTATHIONE  TABLETS? Is it a drug, vitamin, or supplement?</a> </h6>
</div><div id='faq7' class='acod-body collapse show' data-parent='#accordion1' style='' itemscope itemprop='acceptedAnswer' itemtype='https://schema.org/Answer'><div class='acod-content' itemprop='text'>GLUTATHIONE  TABLETS can be considered as food/dietary supplements. This is not a drug and so there are no known contradictions and precautions to be taken into consideration.</div></div></div>

<div class='panel'> <div class='acod-head'  itemscope itemprop='mainEntity' itemtype='https://schema.org/Question'>
<h6 class='acod-title'  itemprop='name' ><a href='#' data-toggle='collapse' data-target='#faq8' class='' aria-expanded='true'>8. Is it ok to take it along with my other medication? Is there anything I avoid when taking GLUTATHIONE  TABLETS?</a> </h6>
</div><div id='faq8' class='acod-body collapse show' data-parent='#accordion1' style='' itemscope itemprop='acceptedAnswer' itemtype='https://schema.org/Answer'><div class='acod-content' itemprop='text'>GLUTATHIONE TABLETS shouldn't be taken by people taking the anti-psychotic drug and chemotherapeutic drug. Avoid taking alcoholic beverages; the appearance of alcohol in the stomach is one reason for your body to not fully grasp the whitening pill.</div></div></div>

<div class='panel'> <div class='acod-head'  itemscope itemprop='mainEntity' itemtype='https://schema.org/Question'>
<h6 class='acod-title'  itemprop='name' ><a href='#' data-toggle='collapse' data-target='#faq9' class='' aria-expanded='true'>9. Once I have achieved the skin tone I want, is it ok to stop taking GLUTATHIONE TABLETS or should I continue it?</a> </h6>
</div><div id='faq9' class='acod-body collapse show' data-parent='#accordion1' style='' itemscope itemprop='acceptedAnswer' itemtype='https://schema.org/Answer'><div class='acod-content' itemprop='text'>It is advisable to continue taking even though you have achieved the skin tone you want. Take 1 tablet a day as maintenance.</div></div></div>

<div class='panel'> <div class='acod-head'  itemscope itemprop='mainEntity' itemtype='https://schema.org/Question'>
<h6 class='acod-title'  itemprop='name' ><a href='#' data-toggle='collapse' data-target='#faq10' class='' aria-expanded='true'>10. Are the whitening effects of GLUTATHIONE TABLETS permanent? Will my skin go back to its original color once I quit it?</a> </h6>
</div><div id='faq10' class='acod-body collapse show' data-parent='#accordion1' style='' itemscope itemprop='acceptedAnswer' itemtype='https://schema.org/Answer'><div class='acod-content' itemprop='text'>Its whitening effects are permanent only if you will maintain it (by avoiding exposure to sunlight). You won't go back to your original skin color even if you stop taking these supplements, however, there is a tendency for you to be tan or darken your skin if you expose yourself to sunlight and other harsh elements.</div></div></div>

<div class='panel'> <div class='acod-head'  itemscope itemprop='mainEntity' itemtype='https://schema.org/Question'>
<h6 class='acod-title'  itemprop='name' ><a href='#' data-toggle='collapse' data-target='#faq11' class='' aria-expanded='true'>11. Will exposure to sun affect the whitening or is it bad when I am taking GLUTATHIONE TABLETS?</a> </h6>
</div><div id='faq11' class='acod-body collapse show' data-parent='#accordion1' style='' itemscope itemprop='acceptedAnswer' itemtype='https://schema.org/Answer'><div class='acod-content' itemprop='text'>Sunlight provides vitamin D but it is not safe for our skin to be exposed from it for the fact that our ozone layer is much depleted and so will not protect us from UV rays. Disclosure to sunlight will indirectly affect the whitening process since it enhances the melanin pigments to the skin, thus, it might delay the whitening process. It's not bad to be exposed to sunlight but at least have protection and be certain, not to be exposed for a long period.</div></div></div>

<div class='panel'> <div class='acod-head'  itemscope itemprop='mainEntity' itemtype='https://schema.org/Question'>
<h6 class='acod-title'  itemprop='name' ><a href='#' data-toggle='collapse' data-target='#faq12' class='' aria-expanded='true'>12. What if I am taking GLUTATHIONE  TABLETS and am exposed to sunlight, what should I do?</a> </h6>
</div><div id='faq12' class='acod-body collapse show' data-parent='#accordion1' style='' itemscope itemprop='acceptedAnswer' itemtype='https://schema.org/Answer'><div class='acod-content' itemprop='text'>Apply sunblock or sunscreen lotion that has an SPF of 45-60. It will shield you from the harmful effects of the sun.</div></div></div>

<div class='panel'> <div class='acod-head'  itemscope itemprop='mainEntity' itemtype='https://schema.org/Question'>
<h6 class='acod-title'  itemprop='name' ><a href='#' data-toggle='collapse' data-target='#faq13' class='' aria-expanded='true'>13. Is there any unfortunate side effect from long time use of GLUTATHIONE TABLETS?</a> </h6>
</div><div id='faq13' class='acod-body collapse show' data-parent='#accordion1' style='' itemscope itemprop='acceptedAnswer' itemtype='https://schema.org/Answer'><div class='acod-content' itemprop='text'>There are no side effects or interactions known with oral administration of GLUTATHIONE TABLETS even in its continued use.</div></div></div>

<div class='panel'> <div class='acod-head'  itemscope itemprop='mainEntity' itemtype='https://schema.org/Question'>
<h6 class='acod-title'  itemprop='name' ><a href='#' data-toggle='collapse' data-target='#faq14' class='' aria-expanded='true'>14. Can slimming pills be taken along with GLUTATHIONE TABLETS?</a> </h6>
</div><div id='faq14' class='acod-body collapse show' data-parent='#accordion1' style='' itemscope itemprop='acceptedAnswer' itemtype='https://schema.org/Answer'><div class='acod-content' itemprop='text'>L-GLUTATHIONE is recognized as a supplement and therefore safe to be used with other medications, vitamins, or supplements.</div></div></div>

<div class='panel'> <div class='acod-head'  itemscope itemprop='mainEntity' itemtype='https://schema.org/Question'>
<h6 class='acod-title'  itemprop='name' ><a href='#' data-toggle='collapse' data-target='#faq15' class='' aria-expanded='true'>15. Is it safe to be taken by young teens who want to be white?</a> </h6>
</div><div id='faq15' class='acod-body collapse show' data-parent='#accordion1' style='' itemscope itemprop='acceptedAnswer' itemtype='https://schema.org/Answer'><div class='acod-content' itemprop='text'>Yes, it is safe to be taken by young teens from age 14 years and to all ages who also want to be white. Henceforth, the right dosage should be taken into consideration.</div></div></div>

<div class='panel'> <div class='acod-head'  itemscope itemprop='mainEntity' itemtype='https://schema.org/Question'>
<h6 class='acod-title'  itemprop='name' ><a href='#' data-toggle='collapse' data-target='#faq16' class='' aria-expanded='true'>16. How long will it take to gain results?</a> </h6>
</div><div id='faq16' class='acod-body collapse show' data-parent='#accordion1' style='' itemscope itemprop='acceptedAnswer' itemtype='https://schema.org/Answer'><div class='acod-content' itemprop='text'>Following is the standard duration for each skin color:
Medium brown skin: 1-3 months<br/>
Dark brown skin: 3-6 months<br/>
Very dark skin: 6-12 months<br/>
Black skin: 2 years or more</div></div></div>

";

            }
        }
        catch (Exception ex)
        {

        }
    }

    public void GetProductDetailsByBrand()
    {
        try
        {
            string actp = "", stock = "", stk = "";
            string query = "Select * from Add_Products where ProductName=@ProductName and Brand=@Brand";
            SqlCommand cmd = new SqlCommand(query, conGV);
            cmd.Parameters.AddWithValue("@ProductName", SqlDbType.NVarChar).Value = strPName;
            cmd.Parameters.AddWithValue("@Brand", SqlDbType.NVarChar).Value = strBr;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);

      

            if (dt.Rows.Count > 0)
            {

                strProductId = dt.Rows[0]["ProductId"].ToString();
                strPId = dt.Rows[0]["Id"].ToString();
                GetFaq();
                strProductName = dt.Rows[0]["ProductName"].ToString();
                strActual = dt.Rows[0]["ActualPrice"].ToString();
                strDiscount = dt.Rows[0]["Price"].ToString();
                strRatingCount = "8" + dt.Rows[0]["Id"].ToString();
                strBrandnCat = dt.Rows[0]["Brand"].ToString();
                strBrandnCatUrl = "brands/" + CommonClass.seourl(dt.Rows[0]["Brand"].ToString());
                strBrandnSubCat = dt.Rows[0]["Sub_Category"].ToString();
                strBrandnSubCatUrl = CommonClass.seourl(dt.Rows[0]["Category"].ToString()) + "/" + CommonClass.seourl(dt.Rows[0]["Sub_Category"].ToString());

                decimal act = 0, dis = 0;
                decimal.TryParse(dt.Rows[0]["ActualPrice"].ToString(), out act);
                decimal.TryParse(dt.Rows[0]["Price"].ToString(), out dis);

                strPercentage = Math.Round(Convert.ToDecimal(100) - (dis / (act / Convert.ToDecimal(100)))).ToString() + "%";


                if (dt.Rows[0]["Stock"].ToString() == "Yes")
                {
                    strStock = "<b>In Stock</b>";
                    strCart = @"<button class='site-button radius-no paddcart' id='" + dt.Rows[0]["Id"] + @"'><i class='ti-shopping-cart'></i>Add To Cart</button>";
                }
                else
                {
                    strStock = "";
                    strCart = @"<a class='site-button radius-no' style='color:white;opacity: 0.5;'><i class='ti-shopping-cart'></i>Out Of Stock</a>";
                }


                strShortDesc = Convert.ToString(dt.Rows[0]["Short_Description"]);

                int tCount = 1;
                foreach (string tag in Convert.ToString(dt.Rows[0]["Tags"]).Split('|'))
                {

                    string comma = tCount == Convert.ToString(dt.Rows[0]["Tags"]).Split('|').Count() ? "" : ", ";
                    strTags += "<a href='/Category/" + CommonClass.seourl(tag) + "'>" + tag + "</a>" + comma;
                    tCount++;

                }

                strDesc = Convert.ToString(dt.Rows[0]["Description"]);
                strInside = Convert.ToString(dt.Rows[0]["UseIns"]);
                strRituals = Convert.ToString(dt.Rows[0]["Specification"]);
                strQuality = Convert.ToString(dt.Rows[0]["Quality"]);
                strFacts = Convert.ToString(dt.Rows[0]["Facts"]);

                Page.Title = dt.Rows[0]["BrandTitle"].ToString();
                Page.MetaKeywords = dt.Rows[0]["BrandMetaKey"].ToString();
                Page.MetaDescription = dt.Rows[0]["BrandMetaDesc"].ToString();

                HtmlMeta metaUrl = new HtmlMeta();
                metaUrl.Attributes.Add("property", "og:url");
                metaUrl.Content = "https://www.healthcarebeauty.in/shop/" + CommonClass.seourl(dt.Rows[0]["Brand"].ToString()) + "/" + CommonClass.seourl(dt.Rows[0]["ProductName"].ToString());
                MetaPlaceHolder.Controls.Add(metaUrl);

                HtmlMeta metaType = new HtmlMeta();
                metaType.Attributes.Add("property", "og:type");
                metaType.Content = "website";
                MetaPlaceHolder.Controls.Add(metaType);

                HtmlMeta metaTitle = new HtmlMeta();
                metaTitle.Attributes.Add("property", "og:title");
                metaTitle.Content = Convert.ToString(dt.Rows[0]["BrandTitle"]);
                MetaPlaceHolder.Controls.Add(metaTitle);

                HtmlMeta metaDesc = new HtmlMeta();
                metaDesc.Attributes.Add("property", "og:description");
                metaDesc.Content = Convert.ToString(dt.Rows[0]["BrandMetaDesc"]);
                MetaPlaceHolder.Controls.Add(metaDesc);

                HtmlMeta metaImage = new HtmlMeta();
                metaImage.Attributes.Add("property", "og:image");
                metaImage.Content = "https://www.healthcarebeauty.in/" + Convert.ToString(dt.Rows[0]["Thumb_Img"]);
                MetaPlaceHolder.Controls.Add(metaImage);

                var link = new HtmlLink();
                link.Href = "https://www.healthcarebeauty.in/shop/" + CommonClass.seourl(dt.Rows[0]["Brand"].ToString()) + "/" + CommonClass.seourl(dt.Rows[0]["ProductName"].ToString());
                link.Attributes.Add("rel", "canonical");
                MetaPlaceHolder.Controls.Add(link);

            }
            else
            {
                Response.Redirect("https://www.healthcarebeauty.in");
            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "GetProductDetailsByBrand", ex.Message);
        }
    }

    public string GetRatings(string pid)
    {
        string x = "";
        try
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand("select (select Avg(Convert(int,ratings)) from AddRatings where  Status='Approved' and ProductId=@PId) as avgr,(select COUNT(id) from AddRatings where  Status='Approved' and ProductId=@PId) as rcount from AddRatings where  Status='Approved' and ProductId=@PId", conGV);
            cmd.Parameters.AddWithValue("@PId", SqlDbType.NVarChar).Value = pid;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    string rev = "";
                    if (dr["avgr"].ToString() == "1")
                    {
                        rev = "<i class='fa fa-star'></i><i class='fa fa-star-o'></i><i class='fa fa-star-o'></i><i class='fa fa-star-o'></i><i class='fa fa-star-o'></i>";
                    }
                    if (dr["avgr"].ToString() == "2")
                    {
                        rev = "<i class='fa fa-star'></i><i class='fa fa-star'></i><i class='fa fa-star-o'></i><i class='fa fa-star-o'></i><i class='fa fa-star-o'></i>";
                    }
                    if (dr["avgr"].ToString() == "3")
                    {
                        rev = "<i class='fa fa-star'></i><i class='fa fa-star'></i><i class='fa fa-star'></i><i class='fa fa-star-o'></i><i class='fa fa-star-o'></i>";
                    }
                    if (dr["avgr"].ToString() == "4")
                    {
                        rev = "<i class='fa fa-star'></i><i class='fa fa-star'></i><i class='fa fa-star'></i><i class='fa fa-star'></i><i class='fa fa-star-o'></i>";
                    }
                    if (dr["avgr"].ToString() == "5")
                    {
                        rev = "<i class='fa fa-star'></i><i class='fa fa-star'></i><i class='fa fa-star'></i><i class='fa fa-star'></i><i class='fa fa-star'></i>";
                    }
                    x += @"<div class='shop-item-rating'><a href='#reviews'>
                                            <span class='rating-bx'>
                                            " + rev + @"
                                            </span>
                                            <span> (" + dt.Rows[0]["rcount"] + @")</span></a>
                                        </div>";
                }
            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "GetRatings", ex.Message);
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

    protected void btnRev_Click(object sender, EventArgs e)
    {
        try
        {
            SqlCommand cmd = new SqlCommand("insert into AddRatings (ProductId,Name, Email,Message,Ratings,Added_on, Added_IP) values(@ProductId,@Name,@Email,@Message,@Ratings,@Added_on,@Added_IP)", conGV);
            cmd.Parameters.AddWithValue("@ProductId", SqlDbType.NVarChar).Value = strPId;
            cmd.Parameters.AddWithValue("@Name", SqlDbType.NVarChar).Value = txtNameR.Text;
            cmd.Parameters.AddWithValue("@Email", SqlDbType.NVarChar).Value = txtEmailR.Text;
            cmd.Parameters.AddWithValue("@Message", SqlDbType.NVarChar).Value = txtrev.InnerText;
            cmd.Parameters.AddWithValue("@Ratings", SqlDbType.NVarChar).Value = rating.CurrentRating;
            cmd.Parameters.AddWithValue("@Added_on", SqlDbType.DateTime).Value = CommonClass.ISTINIDAtime();
            cmd.Parameters.AddWithValue("@Added_IP", SqlDbType.NVarChar).Value = CommonClass.IPAddress();
            conGV.Open();
            int res = cmd.ExecuteNonQuery();
            conGV.Close();
            if (res > 0)
            {
                GetReviews();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", "alert('Thank You, For Your ratings...!');", true);
                txtNameR.Text = txtEmailR.Text = txtrev.InnerText = "";
            }
        }
        catch (Exception ex)
        {
            CommonClass.CaptureException(Request.Url.PathAndQuery, "btnRate_Click", ex.Message);
        }
    }
}