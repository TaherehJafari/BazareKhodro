using DevExpress.Web;
using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Concert_DiscountManage : System.Web.UI.Page
{
    private static int pageindex = 0;
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ChecKUser();
        this.MasterPageFile = "../" + Session["Theme"].ToString();
    }
    public void ChecKUser()
    {
        if (Session["Admin"] == null)
            Response.Redirect("~/Admin/Login.aspx");

    }
    protected void Page_Load(object sender, EventArgs e)
    {
        ScriptManager sm = ScriptManager.GetCurrent(this.Page);
        sm.RegisterAsyncPostBackControl(btnRefresh);



        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 104))
                    Response.Redirect("~/Admin/NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 104);
                    ViewState.Add("Permission", dtpermisson);
                    btnAdd.Visible = Check(3);


                }
            }
            
          


            bool EnableForAdmin = (bool)Portal.Pages.SelectEnableStatus(104, 109, true).Rows[0][0];

            rbSelectType.Items[0].Enabled = Check(109, EnableForAdmin);
            if (rbSelectType.Items[0].Enabled)
            {

                rbSelectType.ClearSelection();
                rbSelectType.Items[0].Selected = true;
                Bindgrid(true);
                BindDrpEvent(Session["Admin"].ToString());
                drpEvent.Visible = drpSans.Visible = drpBlock.Visible = true;
                lblTitledrpEventHall.Text = "برنامه :";
                lblTitleSansHallSport.Text = "سانس : ";
                lblTitleBlockHallSans.Text = "جایگاه : ";
               // Bindgrid();
               

            }
            else
            {
                rbSelectType.Items[0].Selected = false;
                rbSelectType.Items[0].Attributes.Add("title", "این امکان برای شما فعال نمی باشد");
            }

            EnableForAdmin = (bool)Portal.Pages.SelectEnableStatus(104, 112, true).Rows[0][0];
            rbSelectType.Items[1].Enabled = Check(112, EnableForAdmin);
            if (rbSelectType.Items[1].Enabled)
            {

                if (!rbSelectType.Items[0].Enabled)
                {
                    rbSelectType.ClearSelection();
                    rbSelectType.Items[1].Selected = true;
                    BindgridHall();


                }


            }
            else
                rbSelectType.Items[1].Attributes.Add("title", "این امکان برای شما فعال نمی باشد");

            EnableForAdmin = (bool)Portal.Pages.SelectEnableStatus(104, 122, true).Rows[0][0];
            rbSelectType.Items[2].Enabled = Check(122, EnableForAdmin);
            if (rbSelectType.Items[2].Enabled)
            {

                if (!rbSelectType.Items[0].Enabled)
                {
                    rbSelectType.ClearSelection();
                    rbSelectType.Items[2].Selected = true;
                    BindgridHall();


                }


            }
            else
                rbSelectType.Items[2].Attributes.Add("title", "این امکان برای شما فعال نمی باشد");

            EnableForAdmin = (bool)Portal.Pages.SelectEnableStatus(104, 139, true).Rows[0][0];
            rbSelectType.Items[3].Enabled = Check(139, EnableForAdmin);
            if (rbSelectType.Items[3].Enabled)
            {

                if (!rbSelectType.Items[0].Enabled)
                {
                    rbSelectType.ClearSelection();
                    rbSelectType.Items[3].Selected = true;
                    BindgridHall();


                }


            }
            else
                rbSelectType.Items[3].Attributes.Add("title", "این امکان برای شما فعال نمی باشد");

            EnableForAdmin = (bool)Portal.Pages.SelectEnableStatus(104, 141, true).Rows[0][0];
            rbSelectType.Items[4].Enabled = Check(141, EnableForAdmin);
            if (rbSelectType.Items[4].Enabled)
            {

                if (!rbSelectType.Items[0].Enabled)
                {
                    rbSelectType.ClearSelection();
                    rbSelectType.Items[4].Selected = true;
                    BindgridHall();


                }


            }
            else
                rbSelectType.Items[4].Attributes.Add("title", "این امکان برای شما فعال نمی باشد");

            EnableForAdmin = (bool)Portal.Pages.SelectEnableStatus(104, 151, true).Rows[0][0];
            rbSelectType.Items[5].Enabled = Check(151, EnableForAdmin);
            if (rbSelectType.Items[5].Enabled)
            {

                if (!rbSelectType.Items[0].Enabled)
                {
                    rbSelectType.ClearSelection();
                    rbSelectType.Items[5].Selected = true;
                    BindgridHall();


                }


            }
            else
                rbSelectType.Items[5].Attributes.Add("title", "این امکان برای شما فعال نمی باشد");

            EnableForAdmin = (bool)Portal.Pages.SelectEnableStatus(104, 154, true).Rows[0][0];
            rbSelectType.Items[6].Enabled = Check(154, EnableForAdmin);
            if (rbSelectType.Items[6].Enabled)
            {

                if (!rbSelectType.Items[6].Enabled)
                {
                    rbSelectType.ClearSelection();
                    rbSelectType.Items[6].Selected = true;
                    BindgridHall();


                }


            }
            else
                rbSelectType.Items[6].Attributes.Add("title", "این امکان برای شما فعال نمی باشد");

        }
    }

    protected void OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            //Label lblDiscountForHall = (e.Row.FindControl("lblDiscountForHall") as Label);

            //if (bool.Parse(lblDiscountForHall.Text))
            //    ((GridView)sender).Columns[5].Visible = false;




        }
    }

    protected bool Check(int ButtonId, bool CheckForSysAdmin = true)
    {
        if (bool.Parse(Session["IsSysAdmin"].ToString()))
        {
            if (CheckForSysAdmin)
                return true;
            else
                return false;
        }
        bool ret = false;
        DataTable dtpermisson = (DataTable)ViewState["Permission"];
        IEnumerable<DataRow> query = from t in dtpermisson.AsEnumerable().Where(x => ((Int64)x["ButtonId"]).ToString() == ButtonId.ToString()) select t;
        if (query.Any())
        {
            ret = true;
        }
        return ret;
       
    }
    protected string FindCssClass(object ShowInList)
    {
        string css = "";
        bool showInList = (bool)ShowInList;
        if (showInList)
        {
            css = "NoshowInList";
        }
        else
        {
            css = "showInList";
        }
        return css;
    }
    public void Bindgrid(bool Paging = true)
    {
        DateTime? startdate = null;
        DateTime? enddate = null;
        if (StartDate.Text.Length > 0)
        {
            startdate = DateTime.Parse(Function.ConvertToMiladi(StartDate.Text).ToString()).Date;

        }
        if (EndDate.Text.Length > 0)
        {
            enddate = DateTime.Parse(Function.ConvertToMiladi(EndDate.Text).ToString()).Date;
        }

        int totalPages = Portal.Discount.GetCount(new object[] { "Code", Function.GetNullString(txtCode.Text), "EventId", Function.GetNullString(drpEvent.Value == null ? null : Int32.Parse(drpEvent.Value.ToString()) == -1 ? null : drpEvent.Value), "EventDayId", Function.GetNullString(drpSans.Value == null ? null : Int32.Parse(drpSans.Value.ToString()) == -1 ? null : drpSans.Value), "BlockId", Function.GetNullString(drpBlock.Value == null ? null : Int32.Parse(drpBlock.Value.ToString()) == -1 ? null : drpBlock.Value), "IsActive", Function.GetBooleanValue(rblActiveStatus.SelectedValue), "StartDate", startdate, "EndDate", enddate });
        int Start = ((grdDiscount.PageIndex == 0 ? 1 : grdDiscount.PageIndex) * grdDiscount.PageSize) - grdDiscount.PageSize;
        int End = ((grdDiscount.PageIndex == 0 ? 1 : grdDiscount.PageIndex) * grdDiscount.PageSize);
        int Pages = totalPages % grdDiscount.PageSize == 0 ? totalPages / grdDiscount.PageSize : totalPages / grdDiscount.PageSize + 1;
        custPager.TotalPages = Pages;
        DataTable dt= Portal.Discount.SelectAll(Start, End, new object[] { "Code", Function.GetNullString(txtCode.Text), "EventId", Function.GetNullString(drpEvent.Value == null ? null : Int32.Parse(drpEvent.Value.ToString()) == -1 ? null : drpEvent.Value), "EventDayId", Function.GetNullString(drpSans.Value == null ? null : Int32.Parse(drpSans.Value.ToString()) == -1 ? null : drpSans.Value), "BlockId", Function.GetNullString(drpBlock.Value == null ? null : Int32.Parse(drpBlock.Value.ToString()) == -1 ? null : drpBlock.Value), "IsActive", Function.GetBooleanValue(rblActiveStatus.SelectedValue), "StartDate", startdate, "EndDate", enddate });
        grdDiscount.DataSource = dt;
            
        grdDiscount.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging2(Pages, pageindex);
        }
        if (rbSelectType.Items[0].Selected)
        {
            lblTitledrpEventHall.Text = "برنامه :";
            lblTitleSansHallSport.Text = "سانس : ";
            lblTitleBlockHallSans.Text = "جایگاه : ";

            BindDrpEvent(Session["Admin"].ToString());
            drpEvent.Visible = drpSans.Visible = drpBlock.Visible = true;

        }
        else
        {

            BindgridHall();
            drpEvent.Visible = drpSans.Visible = drpBlock.Visible = false;
            lblTitledrpEventHall.Text = "سالن :";
            lblTitleSansHallSport.Text = "بازه ی زمانی : ";
            lblTitleBlockHallSans.Text = "سانس : ";



        }
        UpdatePanel.Update();
    }
    public void BindgridHall(bool Paging = true)
    {
        
        int totalPages = Portal.Discount.GetCountHall(new object[] { "Code", Function.GetNullString(txtCode.Text),"HallType", rbSelectType.SelectedValue, "StartDate", StartDate.Text, "EndDate", EndDate.Text });
        int Start = ((grdDiscount.PageIndex == 0 ? 1 : grdDiscount.PageIndex) * grdDiscount.PageSize) - grdDiscount.PageSize;
        int End = ((grdDiscount.PageIndex == 0 ? 1 : grdDiscount.PageIndex) * grdDiscount.PageSize);
        int Pages = totalPages % grdDiscount.PageSize == 0 ? totalPages / grdDiscount.PageSize : totalPages / grdDiscount.PageSize + 1;
        custPager.TotalPages = Pages;
        grdDiscount.DataSource = Portal.Discount.SelectAllHall(Start, End, new object[] { "Code", Function.GetNullString(txtCode.Text),"HallType", rbSelectType.SelectedValue, "StartDate", StartDate.Text, "EndDate", EndDate.Text });
        grdDiscount.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging2(Pages, pageindex);
        }

        UpdatePanel.Update();
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        pnlSearch.Style.Add("display", "visible");
        if (rbSelectType.Items[0].Selected)
            Bindgrid();
        else
            BindgridHall();
    }
    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        txtCode.Text = "";
        StartDate.Text = "";
        EndDate.Text = "";
        rblActiveStatus.Items[0].Selected = rblActiveStatus.Items[1].Selected = false;
        pnlSearch.Style.Add("display", "none");
        if (rbSelectType.Items[0].Selected)
        {
            drpEvent.Value = "";
            drpSans.Value = "";
            drpBlock.Value = "";
            Bindgrid();
        }

        else
        {

            BindgridHall();
        }
    }


    protected void grdDiscount_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdDiscount.PageIndex = e.NewPageIndex;
        if (rbSelectType.Items[0].Selected)
            Bindgrid(true);
        else
            BindgridHall(true);
    }
    protected void grUsedDiscoutCode_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grUsedDiscoutCode.PageIndex = e.NewPageIndex;
        BindgridUsedDiscount(Int32.Parse(ViewState["DiscountId"].ToString()));
    }
    protected void grdDiscount_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "EditRow")
        {

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}')", e.CommandArgument, "AddDiscount.aspx"), true);
        }
        else if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
            DataRow Dr_Delete = Portal.Discount.DeleteRow(Convert.ToInt32(grdDiscount.DataKeys[row.RowIndex].Values[0]));
            string Message = "";
            if (Dr_Delete != null)
            {
                Message = Dr_Delete[1].ToString();
                Bindgrid();
            }
            else
                Message = "خطا : حذف انجام نشد";

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);


        }
        else if (e.CommandName == "Select")
        {
            string[] info = e.CommandArgument.ToString().Split('~');

            if(info[2]=="0")//event
                Response.Redirect("DiscountAccessForUserGroupForEvent.aspx?DiscountId=" + info[0] + "&HallType=" + info[2] + "&DiscountName=" + info[1]);
            else          
            Response.Redirect("DiscountAccessForUserGroup.aspx?DiscountId=" + info[0] + "&HallType=" + info[2] + "&DiscountName=" + info[1]);



        }
        else if (e.CommandName == "SelectAccess")
        {
            string[] info = e.CommandArgument.ToString().Split('~');

            Response.Redirect("DiscountHallAccess.aspx?DiscountId=" + info[0]+"&HallType="+info[2] + "&DiscountName=" + info[1]);

        }
        else if (e.CommandName == "showUsedDiscount")
        {
            ViewState["DiscountId"]= e.CommandArgument.ToString();
            BindgridUsedDiscount(Int32.Parse(ViewState["DiscountId"].ToString()));
            pnlUsedDiscoutCode.Visible = true;
        }

    }


    public void BindgridUsedDiscount(int DiscountId)
    {

        int totalPages = Portal.Discount.GetCountUsedDiscount(new object[] { "DiscountId", DiscountId });
        int Start = ((grUsedDiscoutCode.PageIndex == 0 ? 1 : grUsedDiscoutCode.PageIndex) * grUsedDiscoutCode.PageSize) - grUsedDiscoutCode.PageSize+1;
        int End = ((grUsedDiscoutCode.PageIndex == 0 ? 1 : grUsedDiscoutCode.PageIndex) * grUsedDiscoutCode.PageSize);
        int Pages = totalPages % grUsedDiscoutCode.PageSize == 0 ? totalPages / grUsedDiscoutCode.PageSize : totalPages / grUsedDiscoutCode.PageSize + 1;
        pgUsedDiscoutCode.TotalPages = Pages;
        grUsedDiscoutCode.DataSource = Portal.Discount.SelectAll_GetDiscountUsed(Start, End, new object[] { "DiscountId", DiscountId });
        grUsedDiscoutCode.DataBind();
        Pager p = (Pager)plcUsedDiscoutCode.FindControl("pgUsedDiscoutCode"); p.BindPaging2(Pages, pageindex);
        
        UpdatePanel.Update();
    }


    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdDiscount.PageSize = e.CurrentPageSize;
        grdDiscount.PageIndex = e.CurrentPageNumber;
        pageindex = e.CurrentPageNumber;
        if (rbSelectType.Items[0].Selected)
            Bindgrid(true);
        else
            BindgridHall(true);
    }
    protected void pgUsedDiscoutCode_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grUsedDiscoutCode.PageSize = e.CurrentPageSize;
        grUsedDiscoutCode.PageIndex = e.CurrentPageNumber;
        pageindex = e.CurrentPageNumber;
        BindgridUsedDiscount(Int32.Parse(ViewState["DiscountId"].ToString()));
    }
    protected void drpEvent_SelectedIndexChanged(object sender, EventArgs e)
    {

        if (drpEvent.Value != null)
        {
            pnlSearch.Style.Add("display", "visible");
            BindDrpSans(Function.GetIntegerValue(Int32.Parse(drpEvent.Value.ToString()) == -1 ? null : drpEvent.Value));

        }

    }

    protected void drpSans_SelectedIndexChanged(object sender, EventArgs e)
    {

        if (drpSans.Value != null)
        {

            BindDrpBlock(Function.GetIntegerValue(Int32.Parse(drpEvent.Value.ToString()) == -1 ? null : drpEvent.Value), Function.GetIntegerValue(Int32.Parse(drpSans.Value.ToString()) == -1 ? null : drpSans.Value));

        }

    }
    private void BindDrpEvent(object AdminId)
    {
        DataTable Dt_Event = null;
        Dt_Event = Event.SelectInfoForEvent(new object[] { "AdminId ", Function.GetIntegerValue(Session["Admin"].ToString()), "GetEvent", "1" });
        drpEvent.DataSource = Dt_Event;
        drpEvent.TextField = "EventName";
        drpEvent.ValueField = "EventId";
        drpEvent.DataBind();
        drpEvent.Items.Insert(0, new ListEditItem("انتخاب کنید", null));
        drpEvent.Items.Insert(1, new ListEditItem("همه برنامه ها", -1));

    }
    private void BindDrpSans(Int32? EventId = null)
    {
        DataTable Dt_sans = Event.SelectInfoForEvent(new object[] { "AdminId ", Function.GetIntegerValue(Session["Admin"].ToString()), "EventId", Function.GetIntegerValue(EventId), "GetSans", "1" });
        drpSans.DataSource = Dt_sans;
        drpSans.TextField = "EventDayName";
        drpSans.ValueField = "EventDayId";
        drpSans.DataBind();
        drpSans.Items.Insert(0, new ListEditItem("انتخاب کنید", null));
        if (Dt_sans.Rows.Count > 0)
        {
            drpSans.Items.Insert(1, new ListEditItem("همه سانس ها", -1));
        }
    }
    private void BindDrpBlock(Int32? EventId = null, Int32? SansId = null)
    {
        DataTable Dt_block = Event.SelectInfoForEvent(new object[] { "AdminId ", Function.GetIntegerValue(Session["Admin"].ToString()), "EventId", Function.GetIntegerValue(EventId), "EventDayId", Function.GetIntegerValue(SansId), "GetBlock", "1" });
        drpBlock.DataSource = Dt_block;
        drpBlock.TextField = "BlockName";
        drpBlock.ValueField = "BlockID";
        drpBlock.DataBind();
        drpBlock.Items.Insert(0, new ListEditItem("انتخاب کنید", null));
        if (Dt_block.Rows.Count > 0)
        {
            drpBlock.Items.Insert(1, new ListEditItem("همه جایگاه ها", -1));
        }

    }

    protected void rbSelectType_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rbSelectType.Items[0].Selected)
        {

            Bindgrid(true);
            BindDrpEvent(Session["Admin"].ToString());
            drpEvent.Visible = drpSans.Visible = drpBlock.Visible = true;
            lblTitledrpEventHall.Text = "برنامه :";
            lblTitleSansHallSport.Text = "سانس : ";
            lblTitleBlockHallSans.Text = "جایگاه : ";
        }

        else 
        {
            BindgridHall();
            drpEvent.Visible = drpSans.Visible = drpBlock.Visible = false;
            lblTitledrpEventHall.Visible = false;
            lblTitleSansHallSport.Visible = false;
            lblTitleBlockHallSans.Visible = false;

        }
       


    }





    protected void GriRowDataBound(object sender, GridViewCommandEventArgs e)
    {
        //if (e.CommandName == "Select")
        //{
        //    mpModalDemo.Show();
        //}
    }





}