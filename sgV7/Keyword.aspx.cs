using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using Portal;

public partial class ListNews : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            int Id=0;

            if (RouteData.Values.Count > 0)
            {
                if (RouteData.Values["Id"] != null)
                {
                    Id = Convert.ToInt32(RouteData.Values["Id"]);
                }

                DataTable dt = Portal.Keyword.SelectRow((int)Id);
                if (dt.Rows.Count > 0)
                {
                    Page.Title = dt.Rows[0]["Title"].ToString();
                    lblTitle.Text =dt.Rows[0]["Title"].ToString();
                    Page.MetaKeywords = dt.Rows[0]["Keyword"].ToString();
                    Page.MetaDescription = dt.Rows[0]["MetaDescription"].ToString();
                    lblDescription.Text = dt.Rows[0]["Description"].ToString();
                    BindKeyword(Id);

                    Bindrepeater();
                }
            }    
        }
    }


    public void Bindrepeater()
    {
        int Id = Convert.ToInt32(RouteData.Values["Id"]);
        int totalPages = 0;
        DataTable dt = new DataTable();
        totalPages = Portal.Keyword.CountAllReletedKeyword( Id);
              if (totalPages != 0)
        {
            int Start = ((PagingControl1.CurrentPage * PagingControl1.PageSize) - PagingControl1.PageSize);




            PagingControl1.TotalRecordsCount = totalPages;
            //build control
            PagingControl1.BuildPages();


            DataTable dtselect = Portal.Keyword.SelectAllKeyword(Id, Start, PagingControl1.PageSize);
            rpList.DataSource = dtselect;
            rpList.DataBind();



            //   GetPagingDone(PageIndex, totalPages, 20, 9,Id);
        }
        else
        {


            //"موردی یافت نشد";
            PagingControl1.Visible = false;
        }

    }



    protected void rpList_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if ((e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem) && e.Item.DataItem != null)
        {
            HyperLink hf = (HyperLink)e.Item.FindControl("Url");
            HiddenField hfId = (HiddenField)e.Item.FindControl("HFId");
            System.Web.UI.WebControls.Image img = (System.Web.UI.WebControls.Image)e.Item.FindControl("Img");

            switch (Convert.ToInt16(((System.Data.DataRowView)(e.Item.DataItem)).Row["Type"]))
            {
                case ((int)EnumHelper.EnumTableType.BlogPost):
                    hf.NavigateUrl = (GetRouteUrl("BlogPosts", new { Title = Encrypt.EncodeText(((System.Data.DataRowView)(e.Item.DataItem)).Row["Title"].ToString()), Id = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"] }));
                    img.ImageUrl =  "~/Upload/BlogPosts/Small/" + ((System.Data.DataRowView)(e.Item.DataItem)).Row["Image"].ToString();
                    break;
                case ((int)EnumHelper.EnumTableType.Category):
                    hf.NavigateUrl = GetRouteUrl("Category", new { CategoryId = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"] });
                    img.ImageUrl = "~/Upload/Category/Small/" + ((System.Data.DataRowView)(e.Item.DataItem)).Row["Image"].ToString();
                    break;
                case ((int)EnumHelper.EnumTableType.GalleryFilm):
                    hf.NavigateUrl = GetRouteUrl("Film", new { Id = hfId.Value });
                    img.ImageUrl = "~/Upload/Film/Small/" + ((System.Data.DataRowView)(e.Item.DataItem)).Row["Image"].ToString();
                    break;
                case (int)EnumHelper.EnumTableType.GalleryImage:
                    hf.NavigateUrl = GetRouteUrl("ListGallery", new { ListGalleryId = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"] });
                    img.ImageUrl = "~/Upload/Image/Small/" + ((System.Data.DataRowView)(e.Item.DataItem)).Row["Image"].ToString();
                    break;
                case (int)EnumHelper.EnumTableType.Menu:
                    hf.NavigateUrl = Page.GetRouteUrl("Menu", new { Title = Encrypt.EncodeText(((System.Data.DataRowView)(e.Item.DataItem)).Row["Title"].ToString()), Id = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"] });
                    img.ImageUrl = "~/Upload/Menu/Small/" + ((System.Data.DataRowView)(e.Item.DataItem)).Row["Image"].ToString();
                    break;
                case (int)EnumHelper.EnumTableType.News:
                     hf.NavigateUrl = GetRouteUrl("News", new { Title = Encrypt.EncodeText(((System.Data.DataRowView)(e.Item.DataItem)).Row["Title"].ToString()), Id = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"] });
                     img.ImageUrl = "~/Upload/News/Small/" + ((System.Data.DataRowView)(e.Item.DataItem)).Row["Image"].ToString();
                     break;
                case (int)EnumHelper.EnumTableType.Product:
                    hf.NavigateUrl = Page.GetRouteUrl("ProductDetail", new { Name = Encrypt.EncodeText(((System.Data.DataRowView)(e.Item.DataItem)).Row["Title"].ToString()), ProductId = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"] });
                    img.ImageUrl = "~/Upload/Image/Small/" + ((System.Data.DataRowView)(e.Item.DataItem)).Row["Image"].ToString();
                    break;
          
            }


        //    HyperLink hf = (HyperLink)e.Item.FindControl("Url");


        //    if (Convert.ToInt16(((System.Data.DataRowView)(e.Item.DataItem)).Row["Type"]) == 2)
        //        hf.NavigateUrl = HttpUtility.UrlDecode(GetRouteUrl("News", new { Title = HttpContext.Current.Server.UrlEncode(((System.Data.DataRowView)(e.Item.DataItem)).Row["Title"].ToString()).TrimEnd(' ').TrimStart(' ').Replace(' ', '-'), Id = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"] }));

        //    if (Convert.ToInt16(((System.Data.DataRowView)(e.Item.DataItem)).Row["Type"]) == 3)
        //    {
        //        string Page = ((System.Data.DataRowView)(e.Item.DataItem)).Row["PageId"].ToString();
        //        hf.NavigateUrl = Page.ToLower().StartsWith("http") ? Page : (Page.ToLower().StartsWith("/") ? Page : "http://" + Page);
        //    }

        //    //  hf.NavigateUrl = ((System.Data.DataRowView)(e.Item.DataItem)).Row["PageId"].ToString().ToLower().StartsWith("http") ? ((System.Data.DataRowView)(e.Item.DataItem)).Row["PageId"].ToString() : ((System.Data.DataRowView)(e.Item.DataItem)).Row["PageId"].ToString().ToLower().StartsWith("/") ? ((System.Data.DataRowView)(e.Item.DataItem)).Row["PageId"].ToString() : "http://" + ((System.Data.DataRowView)(e.Item.DataItem)).Row["PageId"].ToString();


      }
    }

    protected override bool OnBubbleEvent(object source, EventArgs args)
    {
        CommandEventArgs e = (CommandEventArgs)args;

        if (e != null)
        {
            //Go to Next Page
            if (string.Equals(e.CommandName, "MoveNext", StringComparison.OrdinalIgnoreCase))
            {
                Bindrepeater();
            }
            //Go to Previous Page
            else if (string.Equals(e.CommandName, "MovePrev", StringComparison.OrdinalIgnoreCase))
            {
                Bindrepeater();
            }
            //Go to First Page
            else if (string.Equals(e.CommandName, "MoveFirst", StringComparison.OrdinalIgnoreCase))
            {
                Bindrepeater();
            }
            //Go to Last Page
            else if (string.Equals(e.CommandName, "MoveLast", StringComparison.OrdinalIgnoreCase))
            {
                Bindrepeater();
            }
            //Go to Page Number ...
            else if (string.Equals(e.CommandName, "GoToPage", StringComparison.OrdinalIgnoreCase))
            {
                Bindrepeater();
            }

        }

        return base.OnBubbleEvent(source, e);
    }




    #region BindKeyword

    public void BindKeyword(int Id)
    {
        DataTable dt = Portal.Keyword.SelectAllReletedKeyword((int)EnumHelper.EnumTableType.ReletedKeyword, Id);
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




}