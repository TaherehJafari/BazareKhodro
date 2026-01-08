using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class SenfGroupInfo : System.Web.UI.Page
{
    protected int? ProvId
    {
        get
        {
            if (ViewState["ProvId"] != null && ViewState["ProvId"].ToString() != string.Empty)
                return Convert.ToInt32(ViewState["ProvId"].ToString());
            else
                return null;
        }
        set { ViewState["ProvId"] = value; }
    }
    protected int? SId
    {
        get
        {
            if (ViewState["SId"] != null && ViewState["SId"].ToString() != string.Empty)
                return Convert.ToInt32(ViewState["SId"].ToString());
            else
                return null;
        }
        set { ViewState["SId"] = value; }
    }
    private int? CityId
    {
        get
        {
            if (ViewState["CityId"] != null && ViewState["CityId"].ToString() != string.Empty)
                return Convert.ToInt32(ViewState["CityId"].ToString());
            else
                return null;
        }
        set { ViewState["CityId"] = value; }
    }
    private int? ChildId { 
        get{
            if (ViewState["ChildId"] != null && ViewState["ChildId"].ToString() != string.Empty)
                return Convert.ToInt32(ViewState["ChildId"].ToString());
            else
                return null;
        }
        set { ViewState["ChildId"] = value; }
    }
    private int? CatId { 
        get{ if (ViewState["CatId"] != null && ViewState["CatId"].ToString() != string.Empty)
                return Convert.ToInt32(ViewState["CatId"].ToString());
            else
                return null;
        }
        set { ViewState["CatId"] = value; }
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if(!IsPostBack)
        {
            if ((Request["SId"] != null && Convert.ToInt32(Request["SId"]) > 0) ||
                (RouteData.Values["SId"] != null && Convert.ToInt32(RouteData.Values["SId"]) > 0))
            {
                SId = (Request["SId"] != null) ? Convert.ToInt32(Request["SId"]) : Convert.ToInt32(RouteData.Values["SId"]);
                if ((Request["PId"] != null) || RouteData.Values["PId"] != null)
                {
                    ProvId = (Request["PId"] != null) ? Convert.ToInt32(Request["PId"]) : Convert.ToInt32(RouteData.Values["PId"]);
                    if ((Request["CId"] != null) || RouteData.Values["CId"] != null)
                    {
                        CityId = (Request["CId"] != null) ? Convert.ToInt32(Request["CId"]) : Convert.ToInt32(RouteData.Values["CId"]);
                    }
                }
                DataTable dtInfo = SenfCategory.SelectAll(null, null, new object[] { "Id", SId });
                if (dtInfo != null && dtInfo.Rows.Count > 0)
                {
                    Page.Title = dtInfo.Rows[0]["Title"].ToString();
                    Page.MetaKeywords = dtInfo.Rows[0]["Keyword"].ToString();
                    Page.MetaDescription = dtInfo.Rows[0]["Description"].ToString();

                    if (Convert.ToBoolean(dtInfo.Rows[0]["ShowCity"]))
                        BindDropDown(dtInfo.Rows[0]["Title"].ToString() + " ");
                    else
                    {
                        ddlProvience.Visible = false;
                        divLabel.Visible = false;
                    }
                    lblTitle2.Text = hlLink.Text = dtInfo.Rows[0]["Title"].ToString();
                    lblTitle2.NavigateUrl = Request.Url.ToString();
                    hlLink.NavigateUrl = Request.Url.ToString();
                    if (ProvId == null)
                    {
                        lblText1.Text = dtInfo.Rows[0]["Text1"].ToString();
                        Page.Title = dtInfo.Rows[0]["Title"].ToString();
                    }
                    else
                    {
                        DataTable dt = new DataTable();
                        string tt = string.Empty;
                        if (CityId != null)
                        {
                            dt = SenfProcedures.GetParent(Convert.ToInt32(CityId));
                            ddlProvience.Visible = false;
                            tt = dt.AsEnumerable().Where(myRow => myRow.Field<int>("IdParent") != 0).Select(myRow => myRow.Field<string>("Title")).FirstOrDefault();
                        }
                        else
                        {
                            dt = SenfProcedures.GetParent(Convert.ToInt32(ProvId));
                            tt = dt.AsEnumerable().Where(myRow => myRow.Field<int>("IdParent") == 0).Select(myRow => myRow.Field<string>("Title")).FirstOrDefault();
                        }
                        hfPTitle.Value = dt.AsEnumerable().Where(myRow => myRow.Field<int>("IdParent") == 0).Select(myRow => myRow.Field<string>("Title")).FirstOrDefault();
                        lblText1.Text = dtInfo.Rows[0]["Text2"].ToString().ToLower().Replace("aaaa", tt);
                        lblTitle2.Text +=  " در " + tt;
                        hlLink.Text +=  " در " + tt;
                        Page.Title = dtInfo.Rows[0]["Title"].ToString() + " در " + tt;
                        Page.MetaKeywords = dtInfo.Rows[0]["Keyword1"].ToString().Replace("aaaa", tt);
                        Page.MetaDescription = dtInfo.Rows[0]["Description1"].ToString().Replace("aaaa", tt);
                    }

                    ChildId = Convert.ToInt32(dtInfo.Rows[0]["SubGroupId"].ToString());
                    CatId = Convert.ToInt32(dtInfo.Rows[0]["CategoryId"].ToString());
                    NewCompany(CatId, ChildId, ProvId, CityId, 1, null, null);
                }

                DataTable dtExc = SenfCategory.SelectAll(null, null);
                if (dtExc != null && dtExc.Rows.Count > 0)
                {
                    rptRelated.DataSource = dtExc;
                    rptRelated.DataBind();
                }
                else
                    pnlRelatedSenf.Visible = false;
            }
        }
    }
    #region splitMoney
    /// <summary>
    /// جدا کردن سه رقمی قیمت
    /// </summary>
    /// <param name="Money"></param>
    /// <returns></returns>
    public static string SplitMoney(string Money)
    {
        string Value = "";
        while (Money.Length > 3)
        {
            Value = Money.Substring(Money.Length - 3, 3) + Value;
            Value = ',' + Value;

            Money = Money.Substring(0, Money.Length - 3);
        }
        if (Money.Length != 0)
            Value = Money + Value;
        return Value;

    }
    #endregion splitMoney
    public void NewCompany(int? CategotyId, int? ChaildId, int? Province, int? City, int Start, Int16? Type, int? CountHeadrer)
    {
        int totalPages = 0;
        DataTable dtc1 = SenfProcedures.GetCountListCompanyTemp(CategotyId, ChaildId, Province, City, Type, true);
        if (dtc1 != null)
            if (dtc1.Rows.Count > 0)
            {
                int totalall = Convert.ToInt32(dtc1.Rows[0]["Count"].ToString());
                lblRowCount.Text = SplitMoney(totalall.ToString());
            }
        DataTable dtc = SenfProcedures.GetCountListCompanyTemp(CategotyId, ChaildId, Province, City, Type);
        if (dtc != null)
            if (dtc.Rows.Count > 0)
                totalPages = Convert.ToInt32(dtc.Rows[0]["Count"].ToString());

        DataTable dt = SenfProcedures.GetListCompany(CategotyId, ChaildId, Province, City, (Start - 1) * 20, Type);
        DataColumnCollection columns = dt.Columns;
        if (!columns.Contains("City"))
        {
            grdProduct.Columns[2].Visible = false;
        }
        if (!columns.Contains("CatGroup"))
        {
            grdProduct.Columns[1].Visible = false;
        }
        else
        {
            foreach (DataRow dr in dt.Rows)
                dr["CatGroup"] = dr["CatGroup"].ToString().Replace(dr["CatGroup"].ToString().Split('_')[1], lblTitle2.Text);
        }
        grdProduct.DataSource = dt;
        grdProduct.DataBind();

        if (totalPages != 0 && totalPages > 10)
        {
            PopulatePager(totalPages, Start, 9);
            Paging.Visible = true;
        }
        else
        {
            Paging.Visible = false;
        }
    }
    public void BindDropDown(string Title)
    {
        DataTable dtOstan = SenfProcedures.SelectAllParent(ProvId == null ? 0 : ProvId, 1);
        foreach (DataRow dr in dtOstan.Rows)
            dr["Title"] = Title + dr["Title"];
        ddlProvience.DataSource = dtOstan;
        ddlProvience.DataTextField = "Title";
        ddlProvience.DataValueField = "Id";
        ddlProvience.DataBind();
        if (ProvId == null)
            ddlProvience.Items.Insert(0, new ListItem("انتخاب استان", ""));
        else
            ddlProvience.Items.Insert(0, new ListItem("انتخاب شهرستان", ""));

        rptLbels.DataSource = dtOstan;
        rptLbels.DataBind();
    }
    public string getText(string html)
    {
        Regex r = new Regex(@"[\?\!\:\؟\;\,\،\-\.\\\/\)\(\@\~\|\^\*\&\%\#\+]", RegexOptions.IgnoreCase); return r.Replace(html, " ");
    }
    protected void grdProduct_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HyperLink hf = (HyperLink)e.Row.FindControl("HpCompany");

            hf.NavigateUrl = HttpUtility.UrlDecode(GetRouteUrl("SenfCompany", new { TitleCompany = getText(((System.Data.DataRowView)(e.Row.DataItem)).Row["Title"].ToString()).TrimEnd(' ').TrimStart(' ').Replace(' ', '-'), IdCompany = ((System.Data.DataRowView)(e.Row.DataItem)).Row["Id"] }));
        }
    }
    protected void lnkPage_Click(object sender, EventArgs e)
    {
        LinkButton ctrl = ((LinkButton)sender);
        int pageIndex = int.Parse(ctrl.CommandArgument);
        NewCompany(CatId, ChildId, ProvId, CityId, pageIndex, null, null);
    }
    private void PopulatePager(int recordCount, int currentPage, int CountPage)
    {
        double dblPageCount = (double)((decimal)recordCount / 25);
        int pageCount = (int)Math.Ceiling(dblPageCount);

        int StartPage = (currentPage % CountPage != 0 ? currentPage - (currentPage % CountPage) : currentPage - CountPage) + 1;
        int End = StartPage + CountPage < pageCount ? StartPage + CountPage : pageCount;

        if (End > 1)
        {
            List<ListItem> pages = new List<ListItem>();
            if (pageCount > 0)
            {
                pages.Add(new ListItem("شروع", "1", currentPage > 1));
                pages.Add(new ListItem("قبلی", (currentPage - 1).ToString(), currentPage > StartPage));

                for (int i = StartPage; i <= End; i++)
                {
                    pages.Add(new ListItem(i.ToString(), i.ToString(), i != currentPage));
                }

                pages.Add(new ListItem("بعدی", (currentPage + 1).ToString(), currentPage < End));
                pages.Add(new ListItem("پایان", pageCount.ToString(), currentPage < pageCount));
            }
            rptPager.DataSource = pages;
            rptPager.DataBind();
        }
    }
    protected void ddlProvience_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlProvience.SelectedItem.Value != "")
        {
            int SId = (Request["SId"] != null) ? Convert.ToInt32(Request["SId"]) : Convert.ToInt32(RouteData.Values["SId"]);
            if (ProvId == null)
                Response.Redirect("SenfGroupInfo.aspx?SId=" + SId + "&PId=" + ddlProvience.SelectedItem.Value);
            else
                Response.Redirect("SenfGroupInfo.aspx?SId=" + SId + "&PId=" + ProvId + "&CId=" + ddlProvience.SelectedItem.Value);
        }
    }
    protected void rptRelated_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if(e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            if(hfPTitle.Value != string.Empty)
            {
                Label lblWhere = e.Item.FindControl("lblWhere") as Label;
                lblWhere.Text = " " + hfPTitle.Value;

                HyperLink hlImage = e.Item.FindControl("hlImage") as HyperLink;
                hlImage.NavigateUrl += "&PId=" + ProvId;
            }
        }
    }
}