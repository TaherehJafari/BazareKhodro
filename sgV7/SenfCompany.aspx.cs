using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class SenfCompany : System.Web.UI.Page
{
    private int? ProvId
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
    private int? ChildId
    {
        get
        {
            if (ViewState["ChildId"] != null && ViewState["ChildId"].ToString() != string.Empty)
                return Convert.ToInt32(ViewState["ChildId"].ToString());
            else
                return null;
        }
        set { ViewState["ChildId"] = value; }
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (RouteData.Values.Count > 0)
            {
                try
                {
                    if (Request.Cookies["RefererCookie"] != null)
                        Response.Cookies["RefererCookie"].Expires = DateTime.Now.AddDays(-1);

                    HttpCookie MyCookie = new HttpCookie("RefererCookie", Server.UrlEncode(Request.RawUrl.ToString()));
                    MyCookie.Expires = DateTime.Now.AddHours(1);
                    Response.Cookies.Add(MyCookie);

                    BindInfo();
                }
                catch(Exception Ex)
                { }
            }
        }
    }
    public string base64Encode(string data)
    {
        try
        {
            byte[] encData_byte = new byte[data.Length];
            encData_byte = System.Text.Encoding.UTF8.GetBytes(data);
            string encodedData = Convert.ToBase64String(encData_byte);
            return encodedData;
        }
        catch (Exception e)
        {
            throw new Exception("Error in base64Encode" + e.Message);
        }
    }
    //بایند کردن اطلاعات شرکت
    public void BindInfo()
    {
        int Id = Convert.ToInt32(RouteData.Values["IdCompany"]);
        DataTable dt = SenfProcedures.ProductSelectRow(Id);
        DataTable dtGrop = null;
        DataTable dtKewors = new DataTable();
        dtKewors.Columns.Add("Title");

        string Title = null;
        string Ostan = string.Empty;
        string City = string.Empty;
        string Grop = string.Empty;
        string SubGroup = string.Empty;//SenfCategory.SelectAll(null,null,new object[] { "SubGroupId", Id }).Rows[0]["Title"].ToString();

        if (dt != null)
        {
            if (dt.Rows.Count > 0)
            {
                Title = dt.Rows[0]["Title"].ToString().Trim();
                int IdParent = 0;
                if (RouteData.Values["IdParent"] == null)
                    IdParent = SenfProcedures.ProductSelectParent(Id);
                else
                    IdParent = Convert.ToInt32(RouteData.Values["IdParent"]);

                #region پر کردن ریپیتر با تمامی پرنت های دسته انتخاب شده
                DataTable dtParent = SenfProcedures.CategoryGetParentMaster(Id);
                if (dtParent != null)
                {
                    Ostan = dtParent.Select("IdTypeCategory=1")[0]["Title"].ToString();
                    City = dtParent.Select("IdTypeCategory=2")[0]["Title"].ToString();
                    //Grop = dtParent.Select("IdTypeCategory=3").Count() != 0 ? dtParent.Select("IdTypeCategory=3")[0]["Title"].ToString() : dtParent.Select("IdTypeCategory=5")[0]["Title"].ToString();
                    //SubGroup = dtParent.Select("IdTypeCategory=4").Count() != 0 ? dtParent.Select("IdTypeCategory=4")[0]["Title"].ToString() : dtParent.Select("IdTypeCategory=6")[0]["Title"].ToString();

                    ProvId = Convert.ToInt32(dtParent.Select("IdTypeCategory=1")[0]["Id"].ToString());
                    CityId = Convert.ToInt32(dtParent.Select("IdTypeCategory=2")[0]["Id"].ToString());
                    //string GropId = dtParent.Select("IdTypeCategory=3").Count() != 0 ? dtParent.Select("IdTypeCategory=3")[0]["Id"].ToString() : dtParent.Select("IdTypeCategory=5")[0]["Id"].ToString();
                    string SubGroupId = dtParent.Select("IdTypeCategory=4").Count() != 0 ? dtParent.Select("IdTypeCategory=4")[0]["Id"].ToString() : dtParent.Select("IdTypeCategory=6")[0]["Id"].ToString();
                    SubGroup = SenfCategory.SelectAll(null, null, new object[] { "SubGroupId", SubGroupId }).Rows[0]["Title"].ToString();
                    foreach (DataRow dr in dtParent.Rows)
                        if (dr["Id"].ToString() == SubGroupId)
                            dr["Title"] = SubGroup;

                    dtParent.AsEnumerable().Where(r => r.Field<Int16>("IdTypeCategory") == 5).ToList().ForEach(row => row.Delete());
                    dtParent.AcceptChanges();

                    DataTable dtSenfCat = SenfCategory.SelectAll(null, null, new object[] { "SubGroupId", SubGroupId, "Visible", 1 });
                    if (dtSenfCat != null && dtSenfCat.Rows.Count > 0)
                    {
                        ChildId = Convert.ToInt32(dtSenfCat.Rows[0]["Id"].ToString());
                        lblText3.Text = dtSenfCat.Rows[0]["Text3"].ToString().ToLower().Replace("aaaa", City).Replace("bbbb", SubGroup);
                    }

                    if (dtParent.Rows.Count > 0)
                    {
                        this.Title = HttpUtility.UrlDecode(Title + " - " + SubGroup);
                        hflink.Text = Title + " - " + SubGroup;
                        hflink.NavigateUrl = HttpUtility.UrlDecode(GetRouteUrl("SenfCompany", new { TitleCompany = getText(Title).TrimEnd(' ').TrimStart(' ').Replace(' ', '-'), IdCompany = dt.Rows[0]["Id"] }));

                        if (dtParent.Select("IdTypeCategory=3 or IdTypeCategory=5").Count() == 2)
                        {
                            DataRow[] dr = dtParent.Select("IdTypeCategory<>3 and IdTypeCategory<>4");
                            dtGrop = dr.CopyToDataTable();
                            rpParent.DataSource = dtGrop;
                        }
                        else
                        {
                            rpParent.DataSource = dtParent;
                        }
                        rpParent.DataBind();
                    }
                }
                #endregion

                lblNameAdress.Text = " آدرس " + " " + Title + ":";
                txtAddress.Text = dt.Rows[0]["Adress"].ToString();
                lblVisit.Text = dt.Rows[0]["VisitProduct"].ToString();

                if (Convert.ToInt16(dt.Rows[0]["Type"]) == 0 || (Convert.ToInt16(dt.Rows[0]["Type"]) == 2))// نوع 0 اطلاعات قدیمی نوع 2 اطلاعاتی که کاربر وارد کرده  
                {
                    if (Session["UserId"] == null)
                    {
                        lblTell.Visible = true;
                        lblMobile.Visible = true;
                        ImgTell.Visible = false;
                        ImgMobil.Visible = false;
                    }
                    else
                    {
                        lblTell.Visible = false;
                        lblMobile.Visible = false;

                        if (Convert.ToInt16(dt.Rows[0]["Type"]) == 0)
                            plcOlddata.Visible = true;

                        if (dt.Rows[0]["Phone"].ToString() != "")
                        {
                            ImgTell.Visible = true;
                            ImgTell.ImageUrl = "~/Handler.ashx?Type=" + HttpContext.Current.Server.UrlEncode(base64Encode(dt.Rows[0]["Phone"].ToString()));
                        }
                        else
                        {
                            ImgTell.Visible = false;
                        }
                        if (dt.Rows[0]["Mobile"].ToString() != "")
                        {
                            ImgMobil.Visible = true;
                            ImgMobil.ImageUrl = "~/Handler.ashx?Type=" + HttpContext.Current.Server.UrlEncode(base64Encode(dt.Rows[0]["Mobile"].ToString()));
                        }
                        else
                        {
                            ImgMobil.Visible = false;
                        }
                    }
                }

                if (Convert.ToInt16(dt.Rows[0]["Type"]) == 1 || (Convert.ToInt16(dt.Rows[0]["Type"]) == 3) || (Convert.ToInt16(dt.Rows[0]["Type"]) == 4) ||
                    Convert.ToInt16(dt.Rows[0]["Type"]) == 5 || (Convert.ToInt16(dt.Rows[0]["Type"]) == 6) || (Convert.ToInt16(dt.Rows[0]["Type"]) == 7) ||
                    Convert.ToInt16(dt.Rows[0]["Type"]) == 8 || (Convert.ToInt16(dt.Rows[0]["Type"]) == 9))
                {
                    lblMobile.Text = "شما مجوز لازم برای مشاهده موبایل را ندارید";
                    lblTell.Text = "شما مجوز لازم برای مشاهده تلفن را ندارید";
                    ImgTell.Visible = false;
                    ImgMobil.Visible = false;
                    //txtEditPhone.Visible = false;
                    //txtEditMobile.Visible = false;
                    //lblCantEditMobile.Visible = true;
                    //lblCantEditPhone.Visible = true;
                    //txtEditPhone.Text = string.Empty;
                    //txtEditMobile.Text = string.Empty;
                }

                if (dt.Rows[0]["Descriptin"].ToString() != "")
                {
                    lblDesc.Text = dt.Rows[0]["Descriptin"].ToString();
                    //txtEditDescription.Text = lblDesc.Text.Trim();
                }
                else
                    divDescription.Visible = false;

                if (dt.Rows[0]["WebSite"].ToString() != "")
                {
                    hfWebsait.Attributes.Add("Target", "_blank");
                    //txtEditWebsite.Text = hfWebsait.Text = dt.Rows[0]["WebSite"].ToString();
                    hfWebsait.NavigateUrl = dt.Rows[0]["WebSite"].ToString().StartsWith("http") ? dt.Rows[0]["WebSite"].ToString().Trim() : "http://" + dt.Rows[0]["WebSite"].ToString().Trim().ToLower();
                }
                else
                    divWebSait.Visible = false;

                if (dt.Rows[0]["Email"].ToString() != "")
                {
                    ImgEmail.ImageUrl = "~/Handler.ashx?Type=" + HttpContext.Current.Server.UrlEncode(base64Encode(dt.Rows[0]["Email"].ToString()));
                    //txtEditEmail.Text = dt.Rows[0]["Email"].ToString();
                }
                else
                {
                    divEmail.Visible = false;
                    ImgEmail.Visible = false;
                }

                #region Bind Image
                DataTable Dt_Galley = SenfProcedures.ProductImageSelectRowProduct(Id, 13);
                if (Dt_Galley.Rows.Count > 0)
                {
                    DataRow[] Img = Dt_Galley.Select("IsShow=" + true);
                    if (Img.Count() > 0)
                    {
                        ImgDefualt.ImageUrl = "http://senf.ir/Upload/Image/Large/" + Img[0]["Image"].ToString();
                        LinkImage.NavigateUrl = "http://senf.ir/Upload/Image/Large/" + Img[0]["Image"].ToString();

                        ImgDefualt.ToolTip = Img[0]["Title"].ToString();
                    }
                    else
                        ImgDefualt.Visible = false;

                    repGallery.DataSource = Dt_Galley;
                    repGallery.DataBind();
                }
                else
                    plcImage.Visible = false;
                #endregion Bind Image

                #region updateCountVisit
                //----------------------insert visiteProduct-------------
                DataRow Dr_visit = SenfProcedures.ProductUpdateVisit(Id);
                //----------------------productProperty-----------------------------
                #endregion
                DataTable dtExc = SenfCategory.SelectAll(null, null, new object[] { });
                if (dtExc != null && dtExc.Rows.Count > 0)
                {
                    rptRelated.DataSource = dtExc;
                    rptRelated.DataBind();
                }
                else
                    pnlRelatedSenf.Visible = false;
            }
            Page.MetaKeywords = dt.Rows[0]["Title"].ToString() + "," + dt.Rows[0]["Title"] + " در " + Ostan + "," + dt.Rows[0]["Title"] +
                " در " + City + "," + dt.Rows[0]["Title"] + " به مدیریت " + dt.Rows[0]["Manager"];
            Page.MetaDescription = dt.Rows[0]["Title"].ToString() + "," + dt.Rows[0]["Title"] + " در استان " + Ostan + " شهر " + City + "," + dt.Rows[0]["Title"] +
                " به مدیریت " + dt.Rows[0]["Manager"];

            string Url = "~/SenfGroupInfo.aspx?SId=" + ChildId;
            hlGroup.Text = SubGroup;
            hlGroup.NavigateUrl = Url;

            hlGroupInProv.Text = SubGroup + " در " + Ostan;
            hlGroupInProv.NavigateUrl = Url + "&PId=" + ProvId;

            hlGroupInCity.Text = SubGroup + " در " + City;
            hlGroupInCity.NavigateUrl = Url + "&PId=" + ProvId + "&CId=" + CityId;

            hlSenfGroup.Text = "بانک اطلاعات صنف " + SubGroup;
            hlSenfGroup.NavigateUrl = "~/SenfBuy.aspx?SId=" + ChildId;

            hlDownload.Text = "دانلود بانک شماره موبایل " + SubGroup + " در " + Ostan;
            hlDownload.NavigateUrl = "~/SenfBuy.aspx?SId=" + ChildId + "&PId=" + ProvId;
        }
    }
    public string getText(string html)
    {
        Regex r = new Regex(@"[\?\!\:\؟\;\,\،\-\.\\\/\)\(\@\~\|\^\*\&\%\#]", RegexOptions.IgnoreCase); return r.Replace(html, " ");
    }
    protected void rpKeyword_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if ((e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem) && e.Item.DataItem != null)
        {
            HyperLink hf = (HyperLink)e.Item.FindControl("Url");
            hf.ToolTip = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Name"].ToString();
            hf.NavigateUrl = HttpUtility.UrlDecode(GetRouteUrl("Keyword", new { TitleKeyword = getText(((System.Data.DataRowView)(e.Item.DataItem)).Row["Name"].ToString()).TrimEnd(' ').TrimStart(' ').Replace(' ', '-'), IdKeyword = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"] }));
        }
    }
    protected void RpKeywordGroup_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if ((e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem) && e.Item.DataItem != null)
        {
            HyperLink hf = (HyperLink)e.Item.FindControl("UrlCategory");
            hf.NavigateUrl = "~/SenfGroupInfo.aspx?SId=" + ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"];
        }
    }
    protected void rpParent_ItemCreated(object sender, RepeaterItemEventArgs e)
    {
    }   
    protected void btnLogin_Click(object sender, EventArgs e)
    {
        SateManagment stateManagement = new SateManagment();
        stateManagement.SetIndividualCookies("Url", Request.Url.ToString());
        Response.Redirect("~/Login.aspx", false);
    }
    [WebMethod(EnableSession = true)]
    public static List<string> SetCityList(string CatId)
    {
        List<string> lst = new List<string>();
        DataTable dt = SenfProcedures.SelectAllParent(Convert.ToInt32(CatId), null);
        foreach (DataRow dtrow in dt.Rows)
        {
            string cat = dtrow["Id"].ToString() + "-" + dtrow["Title"].ToString();
            lst.Add(cat);
        }
        return lst;
    }
    [WebMethod(EnableSession = true)]
    public static List<string> SetSubGroupList(string GroupId)
    {
        List<string> lst = new List<string>();
        DataTable dt = SenfProcedures.SelectAllParent(Convert.ToInt32(GroupId), null);
        foreach (DataRow dtrow in dt.Rows)
        {
            string cat = dtrow["Id"].ToString() + "-" + dtrow["Title"].ToString();
            lst.Add(cat);
        }
        return lst;
    }
    protected void rptRelated_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            if (hfPTitle.Value != string.Empty)
            {
                Label lblWhere = e.Item.FindControl("lblWhere") as Label;
                lblWhere.Text = " " + hfPTitle.Value;
            }
        }
    }
    protected void rpParent_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if ((e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem) && e.Item.DataItem != null)
        {
            HyperLink hlUrl = (HyperLink)e.Item.FindControl("Url");
            HiddenField hfType = (HiddenField)e.Item.FindControl("hfType");
            string Url = "~/SenfGroupInfo.aspx?SId=" + ChildId;
            if (hfType.Value == "1")
                hlUrl.NavigateUrl = Url + "&PId=" + ProvId;
            if (hfType.Value == "2")
                hlUrl.NavigateUrl = Url + "&PId=" + ProvId + "&CId=" + CityId;
            if (hfType.Value == "6")
                hlUrl.NavigateUrl = Url;
        }
    }
}