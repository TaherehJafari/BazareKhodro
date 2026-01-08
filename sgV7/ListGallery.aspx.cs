using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
public partial class ListGallery : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
         if (!IsPostBack)
        {
            //if (System.Configuration.ConfigurationSettings.AppSettings["Master"] == "Temp222Master")
            //{
            //    this.Master.FindControl("PanelChild").Visible = true;
            //    this.Master.FindControl("PanelMain").Visible = false;
            //    this.Master.FindControl("PanelFooter").Visible = false;
            //    BindDataHolder3(RouteData.Values["ListGalleryId"] != null ? Convert.ToInt32(RouteData.Values["ListGalleryId"]) : 0);
            //}
            //else
            //{
                //this.Master.FindControl("ContentPlaceHolder3").Visible = false;
                BindData(RouteData.Values["ListGalleryId"] != null ? Convert.ToInt32(RouteData.Values["ListGalleryId"]) : 0);
           // }
               
        }

    }

    public void BindData(int? ParentId=0)
    {


        if (ParentId != 0)
        {
            int a = Portal.GalleryImage.GetCount(new object[] { "IdParent", ParentId, "IsImage", false });
            if (a == 0)
            {
                plcGallery.Visible = true;
                plcParent.Visible = false;

                DataTable dt = Portal.TbPublic.SelectAll(null, null, null, null, "ListGallery", true);


                switch (Convert.ToInt32(dt.Rows[0]["Value"].ToString()))
                {
                    case 1:
                        Module_GallerySlid GallerySlide = (Module_GallerySlid)Page.LoadControl("~/Module/GallerySlid.ascx");
                        GallerySlide.ParentId =Convert.ToInt32(ParentId);
                        plcGallery.Controls.Add(GallerySlide);
                        break;

                    case 2:
                        Module_GalleryPopup GalleryPopup = (Module_GalleryPopup)Page.LoadControl("~/Module/GalleryPopup.ascx");
                        GalleryPopup.ParentId = Convert.ToInt32(ParentId);
                        plcGallery.Controls.Add(GalleryPopup);
                        break;

                    case 3:
                        Module_GalleryWithZoomImage GalleryWithZoomImage = (Module_GalleryWithZoomImage)Page.LoadControl("~/Module/GalleryWithZoomImage.ascx");
                        GalleryWithZoomImage.ParentId = Convert.ToInt32(ParentId);
                        plcGallery.Controls.Add(GalleryWithZoomImage);
                        break;

                    case 4:
                        Module_GalleryZoomwall GalleryZoomwall = (Module_GalleryZoomwall)Page.LoadControl("~/Module/GalleryZoomwall.ascx");
                        GalleryZoomwall.ParentId = Convert.ToInt32(ParentId);
                        plcGallery.Controls.Add(GalleryZoomwall);
                        break;

                    case 5:
                        Module_GallerySlid113 Module_GallerySlid113 = (Module_GallerySlid113)Page.LoadControl("~/Module/GallerySlid113.ascx");
                        Module_GallerySlid113.ParentId = Convert.ToInt32(ParentId);
                        plcGallery.Controls.Add(Module_GallerySlid113);
                        break;



                }
            }
            else
            {
                dataList.DataSource = Portal.GalleryImage.SelectAllClient(null, null, new object[] { "IdParent", ParentId });
                dataList.DataBind();
            }
        }
        else
        {

            dataList.DataSource = Portal.GalleryImage.SelectAllClient(null, null, new object[] { "IdParent", ParentId });
            dataList.DataBind();
        }
    }
    //public void BindDataHolder3(int? ParentId = 0)
    //{


    //    if (ParentId != 0)
    //    {
    //        int a = Portal.GalleryImage.GetCount(new object[] { "IdParent", ParentId, "IsImage", false });
    //        if (a == 0)
    //        {
    //            plcGalleryHolder3.Visible = true;
    //            plcParentHolder3.Visible = false;

    //            DataTable dt = Portal.TbPublic.SelectAll(null, null, null, null, "ListGallery", true);


    //            switch (Convert.ToInt32(dt.Rows[0]["Value"].ToString()))
    //            {
    //                case 1:
    //                    Module_GallerySlid GallerySlide = (Module_GallerySlid)Page.LoadControl("~/Module/GallerySlid.ascx");
    //                    GallerySlide.ParentId = Convert.ToInt32(ParentId);
    //                    plcGalleryHolder3.Controls.Add(GallerySlide);
    //                    break;

    //                case 2:
    //                    Module_GalleryPopup GalleryPopup = (Module_GalleryPopup)Page.LoadControl("~/Module/GalleryPopup.ascx");
    //                    GalleryPopup.ParentId = Convert.ToInt32(ParentId);
    //                    plcGalleryHolder3.Controls.Add(GalleryPopup);
    //                    break;

    //                case 3:
    //                    Module_GalleryWithZoomImage GalleryWithZoomImage = (Module_GalleryWithZoomImage)Page.LoadControl("~/Module/GalleryWithZoomImage.ascx");
    //                    GalleryWithZoomImage.ParentId = Convert.ToInt32(ParentId);
    //                    plcGalleryHolder3.Controls.Add(GalleryWithZoomImage);
    //                    break;

    //                case 4:
    //                    Module_GalleryZoomwall GalleryZoomwall = (Module_GalleryZoomwall)Page.LoadControl("~/Module/GalleryZoomwall.ascx");
    //                    GalleryZoomwall.ParentId = Convert.ToInt32(ParentId);
    //                    plcGalleryHolder3.Controls.Add(GalleryZoomwall);
    //                    break;

    //                case 5:
    //                    Module_GallerySlid113 Module_GallerySlid113 = (Module_GallerySlid113)Page.LoadControl("~/Module/GallerySlid113.ascx");
    //                    Module_GallerySlid113.ParentId = Convert.ToInt32(ParentId);
    //                    plcGalleryHolder3.Controls.Add(Module_GallerySlid113);
    //                    break;



    //            }
    //        }
    //        else
    //        {
    //            dataListHolder3.DataSource = Portal.GalleryImage.SelectAllClient(null, null, new object[] { "IdParent", ParentId });
    //            dataListHolder3.DataBind();
    //        }
    //    }
    //    else
    //    {

    //        dataListHolder3.DataSource = Portal.GalleryImage.SelectAllClient(null, null, new object[] { "IdParent", ParentId });
    //        dataListHolder3.DataBind();
    //    }
    //}
    protected void dataList_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        Binddata(Convert.ToInt32(e.CommandArgument));

        if (e.CommandName == "GalleryImage")
        {

            int a = Portal.GalleryImage.GetCount(new object[] { "IdParent", e.CommandArgument, "IsImage", false });
            if (a == 0)
            {
                plcGallery.Visible = true;
                plcParent.Visible = false;

                DataTable dt = Portal.TbPublic.SelectAll(null, null, null, null, "ListGallery", true);


                switch (Convert.ToInt32(dt.Rows[0]["Value"].ToString()))
                {
                    case 1:    
                        Module_GallerySlid GallerySlide = (Module_GallerySlid)Page.LoadControl("~/Module/GallerySlid.ascx");
                    
                        GallerySlide.ParentId = Convert.ToInt32(e.CommandArgument);
                        GallerySlide.DataBind();
                        plcGallery.Controls.Add(GallerySlide);
                        break;

                    case 2:
                        Module_GalleryPopup GalleryPopup = (Module_GalleryPopup)Page.LoadControl("~/Module/GalleryPopup.ascx");
                        GalleryPopup.ParentId = Convert.ToInt32(e.CommandArgument);
                        plcGallery.Controls.Add(GalleryPopup);
                        break;

                    case 3:
                        Module_GalleryWithZoomImage GalleryWithZoomImage = (Module_GalleryWithZoomImage)Page.LoadControl("~/Module/GalleryWithZoomImage.ascx");
                        GalleryWithZoomImage.ParentId = Convert.ToInt32(e.CommandArgument);
                        plcGallery.Controls.Add(GalleryWithZoomImage);
                        break;

                    case 4:
                        Module_GalleryZoomwall GalleryZoomwall = (Module_GalleryZoomwall)Page.LoadControl("~/Module/GalleryZoomwall.ascx");
                        GalleryZoomwall.ParentId = Convert.ToInt32(e.CommandArgument);
                        plcGallery.Controls.Add(GalleryZoomwall);
                        break;

                    case 5:
                        Module_GallerySlid113 Module_GallerySlid113 = (Module_GallerySlid113)Page.LoadControl("~/Module/GallerySlid113.ascx");
                        Module_GallerySlid113.ParentId = Convert.ToInt32(e.CommandArgument);
                        plcGallery.Controls.Add(Module_GallerySlid113);
                        break;
                }
            }

            else
            {
                BindData(Convert.ToInt32(e.CommandArgument));

                plcGallery.Visible = false;
                plcParent.Visible = true;

            }
        }
    }
    //protected void dataListHolder3_ItemCommand(object source, RepeaterCommandEventArgs e)
    //{
    //    BindDataHolder3(Convert.ToInt32(e.CommandArgument));

    //    if (e.CommandName == "GalleryImage")
    //    {

    //        int a = Portal.GalleryImage.GetCount(new object[] { "IdParent", e.CommandArgument, "IsImage", false });
    //        if (a == 0)
    //        {
    //            plcGalleryHolder3.Visible = true;
    //            plcParentHolder3.Visible = false;

    //            DataTable dt = Portal.TbPublic.SelectAll(null, null, null, null, "ListGallery", true);


    //            switch (Convert.ToInt32(dt.Rows[0]["Value"].ToString()))
    //            {
    //                case 1:
    //                    Module_GallerySlid GallerySlide = (Module_GallerySlid)Page.LoadControl("~/Module/GallerySlid.ascx");

    //                    GallerySlide.ParentId = Convert.ToInt32(e.CommandArgument);
    //                    GallerySlide.DataBind();
    //                    plcGalleryHolder3.Controls.Add(GallerySlide);
    //                    break;

    //                case 2:
    //                    Module_GalleryPopup GalleryPopup = (Module_GalleryPopup)Page.LoadControl("~/Module/GalleryPopup.ascx");
    //                    GalleryPopup.ParentId = Convert.ToInt32(e.CommandArgument);
    //                    plcGalleryHolder3.Controls.Add(GalleryPopup);
    //                    break;

    //                case 3:
    //                    Module_GalleryWithZoomImage GalleryWithZoomImage = (Module_GalleryWithZoomImage)Page.LoadControl("~/Module/GalleryWithZoomImage.ascx");
    //                    GalleryWithZoomImage.ParentId = Convert.ToInt32(e.CommandArgument);
    //                    plcGalleryHolder3.Controls.Add(GalleryWithZoomImage);
    //                    break;

    //                case 4:
    //                    Module_GalleryZoomwall GalleryZoomwall = (Module_GalleryZoomwall)Page.LoadControl("~/Module/GalleryZoomwall.ascx");
    //                    GalleryZoomwall.ParentId = Convert.ToInt32(e.CommandArgument);
    //                    plcGalleryHolder3.Controls.Add(GalleryZoomwall);
    //                    break;

    //                case 5:
    //                    Module_GallerySlid113 Module_GallerySlid113 = (Module_GallerySlid113)Page.LoadControl("~/Module/GallerySlid113.ascx");
    //                    Module_GallerySlid113.ParentId = Convert.ToInt32(e.CommandArgument);
    //                    plcGalleryHolder3.Controls.Add(Module_GallerySlid113);
    //                    break;
    //            }
    //        }

    //        else
    //        {
    //            BindDataHolder3(Convert.ToInt32(e.CommandArgument));

    //            plcGalleryHolder3.Visible = false;
    //            plcParentHolder3.Visible = true;

    //        }
    //    }
    //}
    public void Binddata(int Id)
    {
        BindKeyword(Id);
        DataTable dt = Portal.GalleryImage.GetParent(Id);
        for (int i = 0; i < dt.Rows.Count; i++)
        {

            HyperLink hf = new HyperLink();
            hf.NavigateUrl =GetRouteUrl("ListGallery", new { ListGalleryId = dt.Rows[i]["Id"] });
         
            hf.Text = dt.Rows[i]["Title"].ToString();
            hfRoot.Controls.Add(hf);
            LiteralControl lt = new LiteralControl();
            if (i != dt.Rows.Count - 1)
                lt.Text = " >";
            hfRoot.Controls.Add(lt);
        }
    }
    //public void BinddataHolder3(int Id)
    //{
    //    BindKeywordHolder3(Id);
    //    DataTable dt = Portal.GalleryImage.GetParent(Id);
    //    for (int i = 0; i < dt.Rows.Count; i++)
    //    {

    //        HyperLink hf = new HyperLink();
    //        hf.NavigateUrl = GetRouteUrl("ListGallery", new { ListGalleryId = dt.Rows[i]["Id"] });

    //        hf.Text = dt.Rows[i]["Title"].ToString();
    //        hfRootHolder3.Controls.Add(hf);
    //        LiteralControl lt = new LiteralControl();
    //        if (i != dt.Rows.Count - 1)
    //            lt.Text = " >";
    //        hfRootHolder3.Controls.Add(lt);
    //    }
    //}
    #region BindKeyword
    public void BindKeyword(int Id)
    {
        DataTable dt = Portal.Keyword.SelectAllReletedKeyword((int)EnumHelper.EnumTableType.GalleryImage, Id);
        if (dt.Rows.Count > 0)
        {
            plcKeyword.Visible = true;
            rpKeyword.DataSource = dt;
            rpKeyword.DataBind();

        }
        else
            plcKeyword.Visible = false;
    }

    protected void rpKeyword_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if ((e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem) && e.Item.DataItem != null)
        {
            HyperLink hf = (HyperLink)e.Item.FindControl("Url");


            if (Convert.ToInt16(((System.Data.DataRowView)(e.Item.DataItem)).Row["Type"]) == 2)
                hf.NavigateUrl = GetRouteUrl("Keyword", new { Title = Encrypt.EncodeText(((System.Data.DataRowView)(e.Item.DataItem)).Row["Title"].ToString()), Id = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"] });

            if (Convert.ToInt16(((System.Data.DataRowView)(e.Item.DataItem)).Row["Type"]) == 3)
            {
                string Page = ((System.Data.DataRowView)(e.Item.DataItem)).Row["PageId"].ToString();
                hf.NavigateUrl = Page.ToLower().StartsWith("http") ? Page : (Page.ToLower().StartsWith("/") ? Page : "http://" + Page);
            }

            //  hf.NavigateUrl = ((System.Data.DataRowView)(e.Item.DataItem)).Row["PageId"].ToString().ToLower().StartsWith("http") ? ((System.Data.DataRowView)(e.Item.DataItem)).Row["PageId"].ToString() : ((System.Data.DataRowView)(e.Item.DataItem)).Row["PageId"].ToString().ToLower().StartsWith("/") ? ((System.Data.DataRowView)(e.Item.DataItem)).Row["PageId"].ToString() : "http://" + ((System.Data.DataRowView)(e.Item.DataItem)).Row["PageId"].ToString();



        }
    }

    #endregion BindKeyword
    //#region BindKeywordHolder3
    //public void BindKeywordHolder3(int Id)
    //{
    //    DataTable dt = Portal.Keyword.SelectAllReletedKeyword((int)EnumHelper.EnumTableType.GalleryImage, Id);
    //    if (dt.Rows.Count > 0)
    //    {
    //        plcKeywordHolder3.Visible = true;
    //        rpKeywordHolder3.DataSource = dt;
    //        rpKeywordHolder3.DataBind();

    //    }
    //    else
    //        plcKeywordHolder3.Visible = false;
    //}

    //protected void rpKeywordHolder3_ItemDataBound(object sender, RepeaterItemEventArgs e)
    //{
    //    if ((e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem) && e.Item.DataItem != null)
    //    {
    //        HyperLink hf = (HyperLink)e.Item.FindControl("Url");


    //        if (Convert.ToInt16(((System.Data.DataRowView)(e.Item.DataItem)).Row["Type"]) == 2)
    //            hf.NavigateUrl = GetRouteUrl("Keyword", new { Title = Encrypt.EncodeText(((System.Data.DataRowView)(e.Item.DataItem)).Row["Title"].ToString()), Id = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"] });

    //        if (Convert.ToInt16(((System.Data.DataRowView)(e.Item.DataItem)).Row["Type"]) == 3)
    //        {
    //            string Page = ((System.Data.DataRowView)(e.Item.DataItem)).Row["PageId"].ToString();
    //            hf.NavigateUrl = Page.ToLower().StartsWith("http") ? Page : (Page.ToLower().StartsWith("/") ? Page : "http://" + Page);
    //        }

    //        //  hf.NavigateUrl = ((System.Data.DataRowView)(e.Item.DataItem)).Row["PageId"].ToString().ToLower().StartsWith("http") ? ((System.Data.DataRowView)(e.Item.DataItem)).Row["PageId"].ToString() : ((System.Data.DataRowView)(e.Item.DataItem)).Row["PageId"].ToString().ToLower().StartsWith("/") ? ((System.Data.DataRowView)(e.Item.DataItem)).Row["PageId"].ToString() : "http://" + ((System.Data.DataRowView)(e.Item.DataItem)).Row["PageId"].ToString();



    //    }
    //}

    //#endregion BindKeyword
}
