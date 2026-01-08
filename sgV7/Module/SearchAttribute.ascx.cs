using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Module_SearchAttribute : System.Web.UI.UserControl
{
    public int? catId;
    public string XmlAll;
    //---------------------------------صفحه لیست خصوصیات موردنظر برای جستجو و جستجو بر روی محصولات براساس خصوصیات موردنظر-----------------------
    protected void Page_Load(object sender, EventArgs e)
    {
      
        if (!IsPostBack)
        {
            DataTable dt = new DataTable();
            if (catId == 0)
            {
                catId = null;
            }
            if (catId != null)
            {
                dt = Portal.ProductDetail.SelectProductDetailShowSearch(catId, 1);
                repProductDetail.DataSource = dt;
               // if (dt.Rows.Count != 0)
                
                repProductDetail.DataBind();
                
                if (dt.Rows.Count == 0)
                {
                    divSearchAttribute.Visible = false;
                    divsearch.Visible = false;
                }
            }
            else
            {
                divSearchAttribute.Visible = false;
                divsearch.Visible = false;
            }
        }

    }
    protected void repProductDetail_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            HiddenField hfAttribute = (HiddenField)e.Item.FindControl("hfAttribute");
            CheckBoxList chValueList = (CheckBoxList)e.Item.FindControl("chboxValueList");
            chValueList.DataSource = Portal.ProductDetail.DetailValues_SelectAll(null, null, Convert.ToInt32(hfAttribute.Value));
            chValueList.DataTextField = "ValueName";
            chValueList.DataValueField = "Id";
            chValueList.DataBind();           
        }
    }
    protected void btnsearch_Click(object sender, EventArgs e)
    {
      // for (int i = 0; i < repProductDetail.Items.Count; i++)
        //{
       
   //string XmlAll = ""; 
        string xmlValue = "";
        int count = 0;
        XmlAll = "<root>"; 
       
        foreach (RepeaterItem ri in repProductDetail.Items)
            {
                
            CheckBoxList chValueList = (CheckBoxList)ri.FindControl("chboxValueList");
              HiddenField hfAttribute = (HiddenField)ri.FindControl("hfAttribute");
             
            //CheckBox chk = (CheckBox)ri.FindControl("chkItem");
            //HiddenField hd = (HiddenField)ri.FindControl("hdItem");
             // repProductDetail.Items[i]["Id"].ToString()
             
             //XmlAll += "<Item><Id>"+ hfAttribute.Value+"</Id>";
              //XmlAll += "<Item>";
            for(int j=0;j<chValueList.Items.Count;j++)
            {  
                if(chValueList.Items[j].Selected==true)
                {
                    xmlValue += "<Item><v>"+chValueList.Items[j].Value+"</v></Item>";
                    count =count+ 1;
                }
               
            } 
             //if (xmlValue != "")
             //   {
             //       XmlAll = XmlAll + xmlValue;
             //       XmlAll += "</Item>";
             //   }
             
            
        }
        if (xmlValue != "")
        {
            xmlValue += "<c>" +count + "</c>";
            XmlAll = XmlAll + xmlValue;
            XmlAll += "</root>";
        }
        if(xmlValue == "")
            XmlAll = "";
        //DataTable dt = Portal.ProductDetail.SelectProductAttribute(catId, XmlAll);
    }

    protected override Boolean OnBubbleEvent(Object sender, System.EventArgs args)
    {
        CommandEventArgs e = (CommandEventArgs)args;

        if (e != null)
        {
            if (string.Equals(e.CommandName, "Search", StringComparison.OrdinalIgnoreCase))
            {
                btnsearch_Click(null,null);
            }
         
        }

        base.OnBubbleEvent(sender, e);
        return false;
    }

}