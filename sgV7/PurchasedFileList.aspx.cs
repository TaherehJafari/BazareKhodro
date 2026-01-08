using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Xml.Linq;

public partial class PurchasedFileList : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["UserId"] != null)
            {
                Bindgrid();
            }
            else
            {
                Response.Redirect("Login.aspx");
            }
            //if (ViewState["ShowopPage"] != null)
            //{
            //    DataTable dt = (DataTable)ViewState["ShowopPage"];

            //    DataView dv = dt.DefaultView;
            //    dv.Sort = "Number asc";
            //    DataTable sortedDT = dv.ToTable();
            //    rpShowTopPage.DataSource = sortedDT;
            //    rpShowTopPage.DataBind();
            //}
        }
    }
    protected void grdProductOrder_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "FactorRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenFactor('{0}')", e.CommandArgument), true);
        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }
    public void Bindgrid(bool Paging = true)
    {
        int totalPages = Portal.ProductOrder.GetCountClient(new object[] { "Id", Function.GetIntegerValue(Session["UserId"].ToString()), "TrackingCode", Function.GetNullString(txtTrackingCode.Text), "FileMode", 1 });
        int Start = ((PagingControl1.CurrentPage * PagingControl1.PageSize) - PagingControl1.PageSize);
        int End = PagingControl1.PageSize;
        repListProduct.DataSource = Portal.ProductOrder.FileList(Start, End, new object[] { "UserId", Function.GetIntegerValue(Session["UserId"].ToString()), "TrackingCode",
            Function.GetNullString(txtTrackingCode.Text), "FileMode", 1, "PayStatus", 1 });
        repListProduct.DataBind();

        PagingControl1.TotalRecordsCount = totalPages;
        PagingControl1.BuildPages();
    }
    protected void repListProduct_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            HyperLink hfImg = (HyperLink)e.Item.FindControl("hfImg");
            string Title = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Title"].ToString();
            string ID = ((System.Data.DataRowView)(e.Item.DataItem)).Row["ProductId"].ToString();
            string NavigateUrl = Page.GetRouteUrl("ProductDetail", new { Name = Encrypt.EncodeText(Title), ProductId = ID });
            hfImg.NavigateUrl = NavigateUrl;
            HyperLink hlShow = (HyperLink)e.Item.FindControl("hlShow");
            hlShow.NavigateUrl = NavigateUrl;

            Repeater rpShowTopPage = e.Item.FindControl("rpShowTopPage") as Repeater;
            DataTable dt = Portal.ProductDetail.ShowTopPage(Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "CategoryId")), Function.GetIntegerValue(DataBinder.Eval(e.Item.DataItem, "ProductId")));
            rpShowTopPage.DataSource = dt;
            rpShowTopPage.DataBind();

            #region HoverImages
            string HoverImages = ((System.Data.DataRowView)(e.Item.DataItem)).Row["HoverImages"].ToString();
            if (HoverImages != string.Empty)
            {
                System.Web.UI.WebControls.Image imgProduct = (System.Web.UI.WebControls.Image)e.Item.FindControl("imgProduct");
                imgProduct.ImageUrl = "~/Upload/Image/Small/" + HoverImages;
            }
            #endregion
        }
    }
    protected void rpPChield_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            string value = "";
            switch (Convert.ToInt16(DataBinder.Eval(e.Item.DataItem, "Type")))
            {
                case 1:
                    Label txtValue = (Label)e.Item.FindControl("lblValue");
                    txtValue.Visible = true;
                    value = txtValue.Text;
                    break;

                case 2:
                    System.Web.UI.WebControls.Image img = (System.Web.UI.WebControls.Image)e.Item.FindControl("imgValue");
                    img.Visible = true;
                    if (DataBinder.Eval(e.Item.DataItem, "ChbValue").ToString() == "True")
                        value = Resources.Resource.HasProduct;
                    else
                        value = Resources.Resource.doesNotHaveProduct;
                    break;
                case 3:
                case 5:
                    Label rep = (Label)e.Item.FindControl("lblValueDetail");

                    DataTable dt = Portal.ProductDetail.DetailValuesClient_SelectAll(Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "Id")), Function.GetIntegerValue(HttpContext.Current.Request.RequestContext.RouteData.Values["ProductId"]), 0);
                    if (dt.Rows.Count > 0)
                    {
                        IEnumerable<string> Key = dt.AsEnumerable().Select(r => (r.Field<string>("Link") != null ? "<a target='_blank'  href=" + string.Format("'{0}'", (r.Field<string>("Link")).ToLower().StartsWith("http") ? r.Field<string>("Link").ToString() : ("http://" + r.Field<string>("Link")).ToString()) + ">" + string.Format("{0}", r.Field<string>("ValueName")) + "</a>" : string.Format("{0}", r.Field<string>("ValueName"))));
                        value = string.Join(" ، ", Key);
                        rep.Text = value;
                    }

                    break;
            }

            if (value == "" && Convert.ToBoolean(DataBinder.Eval(e.Item.DataItem, "ShowTopPage")))
            {
                HtmlGenericControl dvMain = (HtmlGenericControl)e.Item.FindControl("dvMain");
                dvMain.Visible = false;
            }
            if (Convert.ToBoolean(DataBinder.Eval(e.Item.DataItem, "ShowTopPage")))
            {
                if (ViewState["ShowopPage"] == null)
                {
                    DataTable dtshowtoppage = new DataTable();
                    dtshowtoppage.Columns.Add("Title");
                    dtshowtoppage.Columns.Add("Value");
                    dtshowtoppage.Columns.Add("Number");
                    dtshowtoppage.Rows.Add(DataBinder.Eval(e.Item.DataItem, "Title").ToString(), value, DataBinder.Eval(e.Item.DataItem, "Number").ToString());
                    ViewState["ShowopPage"] = dtshowtoppage;
                }
                else
                {
                    ((DataTable)ViewState["ShowopPage"]).Rows.Add(DataBinder.Eval(e.Item.DataItem, "Title").ToString(), value, DataBinder.Eval(e.Item.DataItem, "Number").ToString());
                }

                DataTable dt = (DataTable)ViewState["ShowopPage"];
                DataView dv = dt.DefaultView;
                dv.Sort = "Number asc";
                DataTable sortedDT = dv.ToTable();
                Repeater rptChild = sender as Repeater;
                RepeaterItem ListProductItem = rptChild.Parent.Parent.BindingContainer as RepeaterItem;
                Repeater rpShowTopPage = ListProductItem.FindControl("rpShowTopPage") as Repeater;
                rpShowTopPage.DataSource = sortedDT;
                rpShowTopPage.DataBind();
            }
        }
    }
}