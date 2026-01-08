using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;

public partial class Admin_ListTicket : System.Web.UI.Page
{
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
    protected void Page_PreInit(object sender, EventArgs e)
    {
        if (!ChecKUser())
            return;
        this.MasterPageFile = Session["Theme"].ToString();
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 5))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 5);
                    ViewState.Add("Permission", dtpermisson);
                }
            }
            BindDrp();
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
    public void BindDrp()
    {
        DataTable ds = Portal.PublicTable.SelectTickList();
        //----------------
        DataTable dtTitle = Section.SelectActive();
        drpCategory.DataSource = dtTitle;
        drpCategory.DataTextField = "Title";
        drpCategory.DataValueField = "Id";
        drpCategory.DataBind();
        drpCategory.Items.Insert(0, new ListItem("انتخاب کنید", ""));
    }
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdTicket .PageSize = e.CurrentPageSize;
        grdTicket.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }
    public void Bindgrid(bool Paging = true)
    {
        int totalPages = Ticket.GetCount(new object[] { "Subject", Function.GetNullString(txtTitle.Text), "SenderUserId", 0, "ReceiverUserId", 0,
            "ParentId", 0, "TitleId", Function.GetIntegerValue(drpCategory.SelectedValue), "HasAnyAns", rdlstAns.SelectedItem.Value,
            "TickStatus", drpStatus.SelectedItem.Value });
        int Start = ((grdTicket.PageIndex == 0 ? 1 : grdTicket.PageIndex) * grdTicket.PageSize) - grdTicket.PageSize;
        int End = ((grdTicket.PageIndex == 0 ? 1 : grdTicket.PageIndex) * grdTicket.PageSize);
        int Pages = totalPages % grdTicket.PageSize == 0 ? totalPages / grdTicket.PageSize : totalPages / grdTicket.PageSize + 1;
        custPager.TotalPages = Pages;
        grdTicket.DataSource = Ticket.SelectAll(Start + 1, End, new object[] { "Subject", Function.GetNullString(txtTitle.Text),
            "SenderUserId", 0, "ReceiverUserId",0, "ParentId", 0,"TitleId",Function.GetIntegerValue(drpCategory.SelectedValue),
            "HasAnyAns", rdlstAns.SelectedItem.Value, "TickStatus", drpStatus.SelectedItem.Value});
        grdTicket.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager");
            p.BindPaging(Pages);
        }

        UpdatePanel1.Update();
    }
    protected void grdTicket_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdTicket.PageIndex = e.NewPageIndex;
        Bindgrid();
    }
    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        txtTitle.Text = "";
        Bindgrid();
    }

    public string IngorText(string html)
    {
        Regex r = new Regex(@"[\?\!\:\؟\;\,\،\-\.\\\/\)\(\@\~\|\^\*\&\%\#]", RegexOptions.IgnoreCase); return r.Replace(html, " ");
    }

    #region Opretion
    protected void grdTicket_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdTicket.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdTicket.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                   
                    Ticket.DeleteRow(Convert.ToInt32(grdTicket.DataKeys[i].Values[0]));

                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }

       if (e.CommandName == "EditRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}')", e.CommandArgument, "TicketDetail.aspx"), true);
        }

       if (e.CommandName == "EditBase")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}')", e.CommandArgument, "TicketSetting.aspx"), true);
        }
        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            DataRow Dr_Delete = Ticket.DeleteRow(Convert.ToInt32(grdTicket.DataKeys[row.RowIndex].Values[0]));
            string Message = "عملیات با موفقیت انجام شد";
            if (Dr_Delete != null)
            {
                if (!Convert.ToBoolean(Dr_Delete[0]))
                    Message = "خطا : حذف انجام نشد";
                else
                {
                    Bindgrid();
                }
            }
            else
                Message = "خطا : حذف انجام نشد";

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
        }
    }
    #endregion

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }

    protected void grdTicket_RowDataBound1(object sender, GridViewRowEventArgs e)
    {
        {
            //if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                try
                {
                    if (e.Row.FindControl("hdvisible") != null)
                    {
                        HiddenField hdvisible = (HiddenField)e.Row.FindControl("hdvisible");
                        Label lbl = (Label)e.Row.FindControl("Label2");
                        if (hdvisible.Value == "0")
                        {
                            Label lbl1 = (Label)e.Row.FindControl("lblUser");
                            Label lblsubject = (Label)e.Row.FindControl("lblSubject");

                            e.Row.Attributes["style"] = "background-color:#cccccc;";
                           
                        }
                        //----------------------child
                        HiddenField hdid = (HiddenField)e.Row.FindControl("hdId");
                        //DataTable dtchild = Ticket.SelectAll(null, null, new object[] { "ParentId", Convert.ToInt32(hdid.Value) });
                        DataTable dtchild = Ticket.SelectParentChild(Convert.ToInt32(hdid.Value), null, null, null, null, new object[] { "OnlyChild", false });
                        if (dtchild != null)
                        {
                            // if (dtchild.Rows.Count > 0)
                            {
                                for (int i = 0; i < dtchild.Rows.Count; i++)
                                {
                                    if (dtchild.Rows[i]["SenderUserId"].ToString() != "0")
                                    {
                                        if (dtchild.Rows[i]["TickStatus"].ToString() == "0")
                                        {
                                            e.Row.Attributes["style"] = "background-color:#cccccc;";
                                        }
                                    }
                                }
                            }

                        }
                    }
                }
                catch (Exception ex)
                {
                }
            }
        }
    }
}