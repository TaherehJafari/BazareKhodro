using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Configuration;
using Portal;
using System.Web.Routing;
using System.Web.UI.HtmlControls;

public partial class Module_ImagewithDiv : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
           // if (Cssclass == null)
                //Cssclass = "img-responsive Image";
          

            Int16 PublicIdBox = 0;
             DataTable dt=new DataTable();
            if (BoxId == null)
            {
                dt = Portal.Image.SelectAllClient(PublicId, FkId, Top,null,true);
            }
            else
                dt = BoxSettings.SelectAllTableClient(BoxId,null,ref PublicIdBox);

            if (dt.Rows.Count > 0)
            {
                rpImage.DataSource = dt;
                rpImage.DataBind();
            }
            else

            {

                PlaceHolder plc = (PlaceHolder)Parent.FindControl("PlcBannerImage");
                if (plc != null)
                    plc.Visible = false;
            }
        }
        catch(Exception xe)
        {
        
        }
    }

    protected void rpImage_ItemCreated(object sender, RepeaterItemEventArgs e)
    {
        //if ((e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem) && e.Item.DataItem != null)
        //{
        //    HyperLink hf = (HyperLink)e.Item.FindControl("HyperLink1");
        //    HtmlGenericControl divManage = e.Item.FindControl("divManage") as HtmlGenericControl;
        //    HtmlGenericControl divDescription = e.Item.FindControl("divDescription") as HtmlGenericControl;
        //    if (((System.Data.DataRowView)(e.Item.DataItem)).Row["Description"] != null && ((System.Data.DataRowView)(e.Item.DataItem)).Row["Description"].ToString().Length > 0)
        //    {
        //        divManegeClass = "nivo-html-caption";
        //        divManage.Attributes.Add("class", divManegeClass);
        //    }
          
        //    if (CustomDesign != null && CustomDesign.Length > 0)
        //    {
                
        //        hf.Attributes.Add("class", "BranfTaga");
        //        HtmlGenericControl divunderLine = e.Item.FindControl("divunderLine") as HtmlGenericControl;
        //        divunderLine.Visible = true;
               
                
        //        System.Web.UI.WebControls.Image img = (System.Web.UI.WebControls.Image)e.Item.FindControl("Image1");
        //        img.Attributes.Add("data-src", (((System.Data.DataRowView)(e.Item.DataItem)).Row["Image"].ToString().ToLower().StartsWith("http")) ? ((System.Data.DataRowView)(e.Item.DataItem)).Row["Image"].ToString() : ("~/Upload/Image/Large/" + ((System.Data.DataRowView)(e.Item.DataItem)).Row["Image"].ToString()));
        //        img.Attributes.Add("class", "workingwith-logo");
        //        img.Attributes.Add("onmouseenter", "mouseIN(this)");
        //        img.Attributes.Add("onmouseout", "mouseOUT(this)");
        //    }
        //    if (ShowTitle != null && (bool)ShowTitle)
        //    {
        //        HtmlGenericControl divTitle = e.Item.FindControl("divTitle") as HtmlGenericControl;
        //        divTitle.Visible = true;
        //    }
        //    if (ShowDes != null && (bool)ShowDes)
        //    {

        //        divDescription.Visible = true;

        //    }
        //    else
        //        divDescription.Attributes.Add("style", "display:none");
        //    if (TagaClass != null && TagaClass.Length > 0)
        //    {
               
        //        hf.Attributes.Add("class", TagaClass);
        //    }

        //}
    }
    public int? Top { get; set; }
    public int PublicId { get; set; }
    public int? BoxId { get; set; }
    public int? FkId { get; set; }
    public string Cssclass {get;set; }
    public string div1Class { get; set; }
    public string div2Class { get; set; }
    public string div3Class { get; set; }
    public bool? ShowTitle { get; set; }
    public bool? ShowDes { get; set; }
    public string Width { get; set; }
    public string Height { get; set; }


}