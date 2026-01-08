using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Module_ImageWithTimer : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            Int16 PublicIdBox = 0;
            DataTable dt = new DataTable();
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
    public int? Top { get; set; }
    public int PublicId { get; set; }
    public int? BoxId { get; set; }

    public int? FkId { get; set; }
    protected void rpImage_DataBinding(object sender, EventArgs e)
    {

    }
    protected void rpImage_ItemCreated(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            if (e.Item.DataItem != null)
            {
                if (DataBinder.Eval(e.Item.DataItem, "ExpireDate").ToString() != "")
                {
                    HiddenField LblComingSoon = (HiddenField)e.Item.FindControl("hdDate");

                    // DateTime Expiredate = Convert.ToDateTime(DataBinder.Eval(e.Item.DataItem, "Expiredate"));


                    Int64 Nowdate = 0;
                    var st = new DateTime(1970, 1, 1);
                    TimeSpan t = (DateTime.Now.ToUniversalTime() - st);
                    Nowdate = (Int64)(t.TotalMilliseconds + 0.5);


                    Int64 Expiredate = 0;

                    TimeSpan tExpiredate = (Convert.ToDateTime(DataBinder.Eval(e.Item.DataItem, "ExpireDate")).ToUniversalTime() - st);
                    Expiredate = (Int64)(tExpiredate.TotalMilliseconds + 0.5);

                    long check = Expiredate / 1000 - Nowdate / 1000;
                    if (check > 0)
                        LblComingSoon.Value = check.ToString();
                    else
                        LblComingSoon.Visible = false;
                }
            }

        }
    }
}