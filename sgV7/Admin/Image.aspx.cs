using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;

public partial class Admin_Image : System.Web.UI.Page
{

    protected void Page_PreInit(object sender, EventArgs e)
    {
        if (!ChecKUser())
            return;
        this.MasterPageFile = Session["Theme"].ToString();
    }
    public bool ChecKUser()
    {
        if (Session["Admin"] == null)
        {
            Response.Redirect("Login.aspx", false);
            return false;
        }
        else
            return true;
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        ScriptManager sm = ScriptManager.GetCurrent(this.Page);
        sm.RegisterAsyncPostBackControl(btnRefresh);
        if (!ChecKUser())
            return;

        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 17))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 17);
                    ViewState.Add("Permission", dtpermisson);
                    btnAdd.Visible = Check(3);
                }
            }
            if (Request["Product"] != null)
                btnback.PostBackUrl = "~/Admin/Products.aspx?cId="+ Request["Categories"] + "&cIndex=" + Request["cIndex"] + "&PIndex=" + Request["pIndex"] +
                    "&dIndex=" + Request["dIndex"];
            else if (Request["ShopProduct"] != null)
                btnback.PostBackUrl = "~/Admin/Concert/ShopProducts.aspx?cId=" + Request["Categories"] + "&cIndex=" + Request["cIndex"] + "&PIndex=" + Request["pIndex"] +
                    "&dIndex=" + Request["dIndex"];
            else if (Request["Categories"] != null)
                btnback.PostBackUrl = "~/Admin/category.aspx";
            else if (Request["HallImage"] != null)
                btnback.PostBackUrl = "~/Admin/Concert/HallManage.aspx?PageIndex=" + Request["PageIndex"];
            else if (Request["EventId"] != null)
                btnback.PostBackUrl = "~/Admin/Concert/EventManage.aspx";
            else if (Request["menu"] != null)
                btnback.PostBackUrl = "~/Admin/menu.aspx";
            else if (Request["Advertisment"] != null)
                btnback.PostBackUrl = "~/Admin/Advertisment.aspx";

            if (Request["Name"] != null)
            {
                btnback.Visible = true;
                Panel3.GroupingText = "تصاویر  " + Request["Name"];
            }
            PageLoad();
            Bindgrid(false);
        }
    }

    protected bool Check(int ButtonId)
    {
        if (bool.Parse(Session["IsSysAdmin"].ToString()))
            return true;
        bool ret = false;
        DataTable dtpermisson = (DataTable)ViewState["Permission"];
        IEnumerable<DataRow> query = from t in dtpermisson.AsEnumerable().Where(x => ((Int64)x["ButtonId"]).ToString() == ButtonId.ToString()) select t;
        if (query.Any())
        {
            ret = true;
        }
        return ret;
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }

    public void PageLoad()
    {
        DataTable dt = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "Image" });
        drpPosition.DataSource = dt;
        drpPosition.DataTextField = "Name";
        drpPosition.DataValueField = "Value";
        drpPosition.DataBind();
        drpPosition.Items.Insert(0, new ListItem("انتخاب کنید", ""));
    }

    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdImage.PageSize = e.CurrentPageSize;
        grdImage.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    public void Bindgrid(bool Paging = true)
    {
        string Id = null;
        string Parameter = "";
        if (Request.QueryString["Product"] != null)
        {
            Id = Function.GetNullString(Request.QueryString["Product"]);
            Parameter = "Product";
        }
        else if (Request.QueryString["ShopProduct"] != null)
        {
            Id = Function.GetNullString(Request.QueryString["ShopProduct"]);
            Parameter = "ShopProduct";
        }
        else if (Request.QueryString["Categories"] != null)
        {
            Id = Function.GetNullString(Request.QueryString["Categories"]);
            Parameter = "category";
        }
        else if (Request.QueryString["HallImage"] != null)
        {
            Id = Function.GetNullString(Request.QueryString["HallImage"]);
            Parameter = "hallImage";
        }
        else if (Request.QueryString["EventId"] != null)
        {
            Id = Function.GetNullString(Request.QueryString["EventId"]);
            Parameter = "EventId";
        }
        else if (Request.QueryString["menu"] != null)
        {
            Id = Function.GetNullString(Request.QueryString["menu"]);
            Parameter = "menu";
        }
        else if (Request.QueryString["Advertisment"] != null)
        {
            Id = Function.GetNullString(Request.QueryString["Advertisment"]);
            Parameter = "AvdertiseId";
        }

        int totalPages = Portal.Image.GetCount(new object[] { "PositionId", Function.GetNullString(drpPosition.SelectedValue), "MasterPage", ConfigurationManager.AppSettings["Master"].ToString(), Parameter, Id });

        int Start = ((grdImage.PageIndex == 0 ? 1 : grdImage.PageIndex) * grdImage.PageSize) - grdImage.PageSize;
        int End = ((grdImage.PageIndex == 0 ? 1 : grdImage.PageIndex) * grdImage.PageSize);
        int Pages = totalPages % grdImage.PageSize == 0 ? totalPages / grdImage.PageSize : totalPages / grdImage.PageSize + 1;
        custPager.TotalPages = Pages;
        grdImage.DataSource = Portal.Image.SelectAll(Start + 1, End, new object[] { "PositionId", Function.GetNullString(drpPosition.SelectedValue), "MasterPage", ConfigurationManager.AppSettings["Master"].ToString(), Parameter, Id });
        grdImage.DataBind();

        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging(Pages);
        }

        UpdatePanel.Update();
    }

    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        Bindgrid();
    }
    protected void grdImage_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdImage.PageIndex = e.NewPageIndex;
        Bindgrid();
    }

    #region Opretion
    protected void grdImage_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdImage.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdImage.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    if (System.IO.File.Exists(Server.MapPath(@"~\Upload\Image\Small\\" + grdImage.DataKeys[i].Values[1])))
                    {
                        System.IO.File.Delete(Server.MapPath(@"~\Upload\Image\Small\\" + grdImage.DataKeys[i].Values[1]));
                    }
                    if (System.IO.File.Exists(Server.MapPath(@"~\Upload\Image\Large\\" + grdImage.DataKeys[i].Values[1])))
                    {
                        System.IO.File.Delete(Server.MapPath(@"~\Upload\Image\Large\\" + grdImage.DataKeys[i].Values[1]));
                    }
                    Portal.Image.DeleteRow(Convert.ToInt32(grdImage.DataKeys[i].Values[0]));
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }
        if (e.CommandName == "1" || e.CommandName == "0")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
            Portal.Image.UpdateRow(Convert.ToInt32(e.CommandArgument), Convert.ToInt16(e.CommandName), Convert.ToInt16(grdImage.DataKeys[row.RowIndex].Values[2]));
            Bindgrid();
        }
        if (e.CommandName == "EditRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenImage('{0}','{1}')", e.CommandArgument, "ImageAdd.aspx"), true);
        }
        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
            DataRow Dr_Delete = Portal.Image.DeleteRow(Convert.ToInt32(grdImage.DataKeys[row.RowIndex].Values[0]));
            string Message = "عملیات با موفقیت انجام شد";
            if (Dr_Delete != null)
            {
                if (!Convert.ToBoolean(Dr_Delete[0]))
                    Message = "خطا : حذف انجام نشد";
                else
                {
                    if (System.IO.File.Exists(Server.MapPath(@"~\Upload\Image\Small\\" + grdImage.DataKeys[row.RowIndex].Values[1])))
                    {
                        System.IO.File.Delete(Server.MapPath(@"~\Upload\Image\Small\\" + grdImage.DataKeys[row.RowIndex].Values[1]));
                    }
                    if (System.IO.File.Exists(Server.MapPath(@"~\Upload\Image\Large\\" + grdImage.DataKeys[row.RowIndex].Values[1])))
                    {
                        System.IO.File.Delete(Server.MapPath(@"~\Upload\Image\Large\\" + grdImage.DataKeys[row.RowIndex].Values[1]));
                    }
                    Bindgrid();
                }
            }
            else
                Message = "خطا : حذف انجام نشد";

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
        }
    }
    #endregion
}