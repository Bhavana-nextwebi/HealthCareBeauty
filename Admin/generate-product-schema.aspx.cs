using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IdentityModel.Tokens;
using System.Linq;
using System.Security.Cryptography;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;

public partial class Admin_generate_product_schema : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);

    protected void Page_Load(object sender, EventArgs e)
    {
        btnDynamic.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnDynamic, null) + ";");
        if (!IsPostBack)
        {
            GetAllProducts();
        }
    }
    protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            GridView1.PageIndex = e.NewPageIndex;
            //GetAllSitemapLink();
            GetAllProducts();
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GridView1_PageIndexChanging", ex.Message);
        }
    }

    protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            DataSet ds = new DataSet();
            ds.ReadXml(Server.MapPath("~/") + "product-schema.xml");
            ds.Tables[0].Rows.RemoveAt(e.RowIndex);
            ds.WriteXml(Server.MapPath("~/") + "product-schema.xml");
            GetAllProducts();
        }
        catch (Exception ex)
        {
            lblStatus.Text = "There is some problem now. Please try after some time";
            lblStatus.Attributes.Add("class", "alert alert-danger");
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GridView1_RowDeleting", ex.Message);
        }
    }

    protected void btnDynamic_Click(object sender, EventArgs e)
    {
        try
        {
            lblStatus.Visible = true;
            int i = 0;
            foreach (GridViewRow gd in GridView1.Rows)
            {
                System.Web.UI.WebControls.CheckBox chk = (gd.FindControl("CheckBox1") as System.Web.UI.WebControls.CheckBox);
                if (chk.Checked)
                {
                    DataSet ds = new DataSet();
                    ds.ReadXml(Server.MapPath("~/") + "product-schema.xml");
                    DataTable tbl = ds != null ? ds.Tables["item"] : null;
                    if (tbl != null)
                    {
                        string g = "http://base.google.com/ns/1.0";
                        //var xmlns = new XmlSerializerNamespaces();
                        //xmlns.Add("g", "http://base.google.com/ns/1.0");

                        XmlDocument xmlEmloyeeDoc = new XmlDocument();
                        xmlEmloyeeDoc.Load(Server.MapPath("~/") + "product-schema.xml");

                        XmlNode newSt = xmlEmloyeeDoc.GetElementsByTagName("item")[0];


                        //XmlNodeList nodes = xmlEmloyeeDoc.SelectNodes("//item[title='" + GridView1.DataKeys[gd.RowIndex].Values["ProductName"].ToString() + "']");
                        //if (nodes != null)
                        //{
                        //    for (int k = nodes.Count - 1; k >= 0; k--)
                        //    {
                        //        nodes[k].ParentNode.RemoveChild(nodes[k]);

                        //    }
                        //}
                        if (i == 0)
                        {
                            XmlNodeList nodes = xmlEmloyeeDoc.SelectNodes("//item");
                            if (nodes != null)
                            {
                                for (int k = nodes.Count - 1; k >= 0; k--)
                                {
                                    nodes[k].ParentNode.RemoveChild(nodes[k]);

                                }
                            }
                        }

                        XmlElement id = xmlEmloyeeDoc.CreateElement("g", "id", g);
                        id.InnerText = "HCB09" + Convert.ToInt32(GridView1.DataKeys[gd.RowIndex].Values["Id"]).ToString().PadLeft(4, '0');
                        XmlElement ParentElement = xmlEmloyeeDoc.CreateElement("item", newSt.NamespaceURI);
                        XmlElement title = xmlEmloyeeDoc.CreateElement("title", newSt.NamespaceURI);
                        title.InnerText = GridView1.DataKeys[gd.RowIndex].Values["ProductName"].ToString();
                        XmlElement link = xmlEmloyeeDoc.CreateElement("link", newSt.NamespaceURI);
                        link.InnerText = "https://www.healthcarebeauty.in/shop/" + GridView1.DataKeys[gd.RowIndex].Values["ProductUrl"].ToString();
                        XmlElement description = xmlEmloyeeDoc.CreateElement("description", newSt.NamespaceURI);
                        description.InnerText = GridView1.DataKeys[gd.RowIndex].Values["ProductShortDesc"].ToString();
                        XmlElement image_link = xmlEmloyeeDoc.CreateElement("g", "image_link", g);
                        image_link.InnerText = "https://www.healthcarebeauty.in/" + GridView1.DataKeys[gd.RowIndex].Values["SmallImage"].ToString();

                        XmlElement price = xmlEmloyeeDoc.CreateElement("g", "price", g);
                        //XmlElement price = xmlEmloyeeDoc.CreateElement("g:price", newSt.NamespaceURI);
                        price.InnerText = GridView1.DataKeys[gd.RowIndex].Values["Price"].ToString() + " INR";

                        XmlElement availability = xmlEmloyeeDoc.CreateElement("g", "availability", g);
                        availability.InnerText = "in_stock";
                        //XmlElement gtin = xmlEmloyeeDoc.CreateElement("g", "gtin", g);
                        //gtin.InnerText = Convert.ToString(GridView1.DataKeys[gd.RowIndex].Values["Id"]).Length == 1 ?
                        //    "1987452" + Convert.ToString(GridView1.DataKeys[gd.RowIndex].Values["Id"]) :
                        //    Convert.ToString(GridView1.DataKeys[gd.RowIndex].Values["Id"]).Length == 2 ?
                        //    "197456" + Convert.ToString(GridView1.DataKeys[gd.RowIndex].Values["Id"]) :
                        //       Convert.ToString(GridView1.DataKeys[gd.RowIndex].Values["Id"]).Length == 3 ?
                        //    "17456" + Convert.ToString(GridView1.DataKeys[gd.RowIndex].Values["Id"]) :
                        //       Convert.ToString(GridView1.DataKeys[gd.RowIndex].Values["Id"]).Length == 4 ?
                        //    "1456" + Convert.ToString(GridView1.DataKeys[gd.RowIndex].Values["Id"]) :
                        //       Convert.ToString(GridView1.DataKeys[gd.RowIndex].Values["Id"]).Length == 5 ?
                        //    "156" + Convert.ToString(GridView1.DataKeys[gd.RowIndex].Values["Id"]) :
                        //       Convert.ToString(GridView1.DataKeys[gd.RowIndex].Values["Id"]).Length == 6 ?
                        //    "16" + Convert.ToString(GridView1.DataKeys[gd.RowIndex].Values["Id"]) :
                        //       Convert.ToString(GridView1.DataKeys[gd.RowIndex].Values["Id"]).Length == 7 ?
                        //    "1" + Convert.ToString(GridView1.DataKeys[gd.RowIndex].Values["Id"]) :
                        //    Convert.ToString(GridView1.DataKeys[gd.RowIndex].Values["Id"]);

                        XmlElement sku = xmlEmloyeeDoc.CreateElement("g", "sku", g);
                        sku.InnerText = "HCB9" + Convert.ToInt32(GridView1.DataKeys[gd.RowIndex].Values["Id"]).ToString().PadLeft(4, '0'); ;


                        XmlElement mpn = xmlEmloyeeDoc.CreateElement("g", "mpn", g);
                        mpn.InnerText = "8597" + Convert.ToInt32(GridView1.DataKeys[gd.RowIndex].Values["Id"]).ToString().PadLeft(4, '0'); ;
                        XmlElement brand = xmlEmloyeeDoc.CreateElement("g", "brand", g);
                        brand.InnerText = "HCB"; //GridView1.DataKeys[gd.RowIndex].Values["Brand"].ToString();
                        XmlElement update_type = xmlEmloyeeDoc.CreateElement("g", "update_type", g);
                        update_type.InnerText = "merge";

                        ParentElement.AppendChild(id);
                        ParentElement.AppendChild(title);
                        ParentElement.AppendChild(link);
                        ParentElement.AppendChild(description);
                        ParentElement.AppendChild(image_link);
                        ParentElement.AppendChild(price);
                        ParentElement.AppendChild(availability);
                        ParentElement.AppendChild(sku);
                        ParentElement.AppendChild(mpn);
                        ParentElement.AppendChild(brand);
                        ParentElement.AppendChild(update_type);
                        XmlNode channel = xmlEmloyeeDoc.GetElementsByTagName("channel")[0];
                        channel.AppendChild(ParentElement);
                        string sPath = Server.MapPath("~/") + "product-schema.xml";
                       // Response.Write(sPath);
                       // GC.Collect();
                        xmlEmloyeeDoc.Save(sPath);

                        i++;

                    }
                    else
                    {
                        lblStatus.Text = "error";
                        lblStatus.Attributes.Add("class", "alert alert-danger");
                    }
                    //string oGuid = GridView1.DataKeys[gd.RowIndex].Values["OrderGuid"].ToString();
                    //i += Reports.DeliveredOrder(conGV, oGuid);
                    //Reports.SendToUserMail(conGV, oGuid, "deliver", "", "", "");
                }
            }
            if (i == 0)
            {
                lblStatus.Text = "Please select rows to update";
                lblStatus.Attributes.Add("class", "alert alert-danger");
            }
            else
            {
                lblStatus.Text = i + " Rows updated";
                lblStatus.Attributes.Add("class", "alert alert-success");
            }


        }
        catch (Exception ex)
        {
            lblStatus.Text = "error  " + ex;
            lblStatus.Attributes.Add("class", "alert alert-danger");
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProducts", ex.Message);
        }
    }

    public void GetAllProducts()
    {
        try
        {
            DataTable productDetails = ProductDetails.GetAllProductsDataTable(conGV);
            if (productDetails != null)
            {

                GridView1.DataSource = productDetails;
                GridView1.DataBind();
                GetAllProductSchemaLink();
            }

        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProducts", ex.Message);
        }
    }
    public void GetAllProductSchemaLink()
    {
        try
        {
            //DataSet ds = new DataSet();
            //ds.ReadXml(Server.MapPath("~/product-schema.xml"));
            XmlDocument xmlEmp = new XmlDocument();
            xmlEmp.Load(Server.MapPath("~/") + "product-schema.xml");
            if (xmlEmp != null)
            {
                for(int i = 0; i < GridView1.Rows.Count; i++)
                {
                    XmlNodeList nodes = xmlEmp.SelectNodes("//item");
                    if (nodes != null)
                    {
                        for (int k = nodes.Count - 1; k >= 0; k--)
                        {
                          XmlNode  XmlLink = xmlEmp.SelectSingleNode("//item[title='" + GridView1.DataKeys[i].Values["ProductName"].ToString() + "']");
                            if(XmlLink != null)
                            {
                                //((CheckBox)e.Row.FindControl("Check_Allow")).Checked = SomeCondition;
                                CheckBox checkBox =GridView1.Rows[i].FindControl("CheckBox1") as CheckBox;
                                checkBox.Checked = true;
                            }
                            

                        }
                    }
                }
                //GridView1.DataSource = ds;
                //GridView1.DataMember = "item";
                //GridView1.DataBind();
            
            }
            else
            {
                //GridView1.DataBind();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllSitemapLink", ex.Message);
        }
    }

}