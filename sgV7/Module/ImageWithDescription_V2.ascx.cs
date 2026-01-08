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

public partial class Module_ImageWithDescription_V2 : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Cssclass == null)
                Cssclass = "img-responsive Image";
          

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
        catch
        {
        
        }
    }

    protected void rpImage_ItemCreated(object sender, RepeaterItemEventArgs e)
    {
        //if ((e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem) && e.Item.DataItem != null)
        //{
        //    if (CustomDesign != null && CustomDesign.Length > 0)
        //    {
        //        HyperLink hf = (HyperLink)e.Item.FindControl("HyperLink1");
        //        if(hypClass!=null)
        //         hf.Attributes.Add("class", hypClass);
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
        //    if (TagaClass != null && TagaClass.Length > 0)
        //    {
        //        HyperLink hf = (HyperLink)e.Item.FindControl("HyperLink1");
        //        hf.Attributes.Add("class", TagaClass);
        //    }

        //}
    }
    public int? Top { get; set; }
    public int PublicId { get; set; }
    public int? BoxId { get; set; }
    public int? FkId { get; set; }
    public string Cssclass {get;set; }
    public string CustomDesign { get; set; }
    public bool? ShowTitle { get; set; }
    public string TagaClass { get; set; }
    public string div1class { get; set; }
    public string div2class { get; set; }
    public string div3class { get; set; }
    public string figureclass { get; set; }
    public string figcaption1class { get; set; }
    public string figcaption2class { get; set; }
    public string divDescriptionClass { get; set; }
    public string pDescriptionClass { get; set; }
    public string hypClass { get; set; }





}