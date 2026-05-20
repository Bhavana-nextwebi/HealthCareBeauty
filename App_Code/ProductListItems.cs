using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for ProductListItems
/// </summary>
public class ProductListItems
{
    public ProductListItems()
    {
        //
        // TODO: Add constructor logic here
        //
        
    }
    public List<item> ItemList { get; set; }
    public string Products { get; set; }
    public string TotalCount { get; set; }
    public string Status { get; set; }



}

public class item
{
    public item() { }

   public string item_id { get; set; }

    public string item_name { get; set; }
    public string affiliation { get; set; }
    public string discount { get; set; }
    public string index { get; set; }
    public string price { get; set; }
    public string quantity { get; set; }
}