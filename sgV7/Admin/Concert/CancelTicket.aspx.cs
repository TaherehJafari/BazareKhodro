using DevExpress.Web;
using Portal;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Concert_CancelTicket : System.Web.UI.Page
{
    public static DataSet dtTabels = null;
    public static DataTable dtSelectInfo = null;
    public static DataTable dtSelectEnd = null;
    private static int pageindex = 0;
    private static int pageindex2 = 0;
    private static string chairlist = "";
    public void ChecKUser()
    {
        if (Session["Admin"] == null)

            Response.Redirect("~/Admin/Login.aspx", true);

    }
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ChecKUser();

    }

    protected void Page_Load(object sender, EventArgs e)

    {

        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 101))
                    Response.Redirect("../NoAccess.aspx");

            }
            //else به خاطر اضافه شدن امکانات جدید و بسته بودن دسترسی آن برای مدیر سایت باید این قسمت چک شود
            //{
            DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 101);
            ViewState.Add("Permission", dtpermisson);

            // }
            Panel3.GroupingText = Resources.Resource.CancelTicket;
            if (Request.QueryString["Id"] != null && Request.QueryString["Id"].ToString() == "0")
            {
                pnlAllCancelEvent.Visible = true;
                pnlCancelHallSport.Visible = false;
                pnlCancelHallCounselling.Visible = false;
                pnlCancelCreativeHouse.Visible = false;
                BindDrp();
            }

            else if (Request.QueryString["Id"] != null && ((Request.QueryString["Id"].ToString() == "1") || (Request.QueryString["Id"].ToString() == "3")))
            {
                pnlCancelHallSport.Visible = true;
                pnlAllCancelEvent.Visible = false;
                pnlCancelHallCounselling.Visible = false;
                pnlCancelPlace.Visible = false;
                pnlCancelCreativeHouse.Visible = false;
                BindDrpHall();
            }
            else if (Request.QueryString["Id"] != null && (Request.QueryString["Id"].ToString() == "2"))
            {
                Panel3.GroupingText = "کنسل کردن جلسات مشاوره";
                pnlCancelHallCounselling.Visible = true;
                pnlCancelHallSport.Visible = false;
                pnlAllCancelEvent.Visible = false;
                pnlCancelPlace.Visible = false;
                pnlCancelCreativeHouse.Visible = false;
                BindDrpHallCounselling();
            }
            else if (Request.QueryString["Id"] != null && (Request.QueryString["Id"].ToString() == "4"))
            {
                Panel3.GroupingText = "کنسل کردن بلیت های مراکز تفریحی";
                pnlCancelHallCounselling.Visible = false;
                pnlCancelHallSport.Visible = false;
                pnlAllCancelEvent.Visible = false;
                pnlCancelCreativeHouse.Visible = false;
                pnlCancelPlace.Visible = true;
                BindDrpPlace();
            }
            else if (Request.QueryString["Id"] != null && (Request.QueryString["Id"].ToString() == "5"))
            {
                Panel3.GroupingText = "کنسل کردن بلیت های باغ های بانوان";
                pnlCancelHallCounselling.Visible = false;
                pnlCancelHallSport.Visible = false;
                pnlAllCancelEvent.Visible = false;
                pnlCancelPlace.Visible = false;
                pnlCancelCreativeHouse.Visible = false;
                pnlCancelGarden.Visible = true;
                BindDrpGarden();
            }
            else if (Request.QueryString["Id"] != null && (Request.QueryString["Id"].ToString() == "6"))
            {
                Panel3.GroupingText = "کنسل کردن بلیت های میعاد شبانه";
                pnlCancelHallCounselling.Visible = false;
                pnlCancelHallSport.Visible = false;
                pnlAllCancelEvent.Visible = false;
                pnlCancelPlace.Visible = false;
                pnlCancelGarden.Visible = false;
                pnlCancelCreativeHouse.Visible = false;
                pnlCancelMead.Visible = true;
                BindDrpMead();
            }
            else if (Request.QueryString["Id"] != null && (Request.QueryString["Id"].ToString() == "7"))
            {
                Panel3.GroupingText = "کنسل کردن بلیت های خانه خلاقیت";
                pnlCancelHallCounselling.Visible = false;
                pnlCancelHallSport.Visible = false;
                pnlAllCancelEvent.Visible = false;
                pnlCancelPlace.Visible = false;
                pnlCancelGarden.Visible = false;
                pnlCancelMead.Visible = false;
                pnlCancelCreativeHouse.Visible = true;
                BindDrpCreativeHouse();
            }



        }
    }
    protected bool Check(int ButtonId, bool CheckForSysAdmin = false)
    {
        if (bool.Parse(Session["IsSysAdmin"].ToString()) && !CheckForSysAdmin)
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
    private void BindDrp()
    {
        DataTable Dt_Category = Event.SelectAll_custom(null, null,new object[] {"UserId", Session["Admin"].ToString() });
        drpCategory.DataSource = Dt_Category;
        drpCategory.TextField = "EventName";
        drpCategory.ValueField = "EventId";
        drpCategory.DataBind();
        drpCategory.Items.Insert(0, new ListEditItem(Resources.Resource.Select, null));


    }
    private void BindDrpHall()
    {
        DataTable Dt_Category = Hall.SelectAll_Hall(Int32.Parse(Session["Admin"].ToString()), Int32.Parse(Request.QueryString["Id"].ToString()));
        drpHallSport.DataSource = Dt_Category;
        drpHallSport.TextField = "Name";
        drpHallSport.ValueField = "HallId";
        drpHallSport.DataBind();
        drpHallSport.Items.Insert(0, new ListEditItem(Resources.Resource.Select, null));


    }
    private void BindDrpPlace()
    {
        DataTable Dt_Category = Hall.SelectAll_Hall(Int32.Parse(Session["Admin"].ToString()), 5); //5 for tafrihi place
        drpPlace.DataSource = Dt_Category;
        drpPlace.TextField = "Name";
        drpPlace.ValueField = "HallId";
        drpPlace.DataBind();
        drpPlace.Items.Insert(0, new ListEditItem(Resources.Resource.Select, null));


    }
    private void BindDrpGarden()
    {
        DataTable Dt_Category = Hall.SelectAll_Hall(Int32.Parse(Session["Admin"].ToString()), 6); //5 for tafrihi place
        drpGarden.DataSource = Dt_Category;
        drpGarden.TextField = "Name";
        drpGarden.ValueField = "HallId";
        drpGarden.DataBind();
        drpGarden.Items.Insert(0, new ListEditItem(Resources.Resource.Select, null));
    }
    private void BindDrpMead()
    {
        DataTable Dt_Category = Hall.SelectAll_Hall(Int32.Parse(Session["Admin"].ToString()), 7); //7 for Mead
        drpMead.DataSource = Dt_Category;
        drpMead.TextField = "Name";
        drpMead.ValueField = "HallId";
        drpMead.DataBind();
        drpMead.Items.Insert(0, new ListEditItem(Resources.Resource.Select, null));


    }
    private void BindDrpCreativeHouse()
    {
        DataTable Dt_Category = Hall.SelectAll_Hall(Int32.Parse(Session["Admin"].ToString()), 8); //خانه خلاقیت
        drpCreativeHouse.DataSource = Dt_Category;
        drpCreativeHouse.TextField = "Name";
        drpCreativeHouse.ValueField = "HallId";
        drpCreativeHouse.DataBind();
        drpCreativeHouse.Items.Insert(0, new ListEditItem(Resources.Resource.Select, null));


    }
    private void BindDrpHallCounselling()
    {
        DataTable Dt_Category = Hall.SelectAll_HallCounselingCenter(Int32.Parse(Session["Admin"].ToString()), 0);
        drpHallCounselling.DataSource = Dt_Category;
        drpHallCounselling.TextField = "Name";
        drpHallCounselling.ValueField = "HallId";
        drpHallCounselling.DataBind();
        drpHallCounselling.Items.Insert(0, new ListEditItem(Resources.Resource.Select, null));


    }
    protected void drpCategory_SelectedIndexChanged(object sender, EventArgs e)
    {

        if (drpCategory.Value != null)
        {
            trSans.Visible = true;
            BindDrpSans(Int32.Parse(drpCategory.Value.ToString()));
        }

    }
    protected void drpHallSport_SelectedIndexChanged(object sender, EventArgs e)
    {

        if (drpHallSport.Value != null)
        {
            trHallSans.Visible = true;
            BindDrpHallSans(Int32.Parse(drpHallSport.Value.ToString()));
        }

    }
    protected void drpHallSans_SelectedIndexChanged(object sender, EventArgs e)
    {

        if (drpHallSans.Value != null)
        {
            trSansDateStart.Visible = trSansDateEnd.Visible = true;

        }

    }
    protected void drpHallCounselling_SelectedIndexChanged(object sender, EventArgs e)
    {

        if (drpHallCounselling.Value != null)
        {
            trHallSansCounselling.Visible = true;
            BindDrpHallSansCounselling(Int32.Parse(drpHallCounselling.Value.ToString()));
        }


    }
    protected void drpHallCounsellingSans_SelectedIndexChanged(object sender, EventArgs e)
    {

        if (drpHallCounsellingSans.Value != null)
        {
            trHallCounsellingTime.Visible = true;
            BindDrpHallCounsellingTime(Int32.Parse(drpHallCounsellingSans.Value.ToString()));


        }


    }
    protected void drpHallCounsellingTime_SelectedIndexChanged(object sender, EventArgs e)
    {

        if (drpHallCounsellingTime.Value != null)
        {
            BindDrpHallCounsellingSession(Int32.Parse(drpHallCounsellingTime.Value.ToString()));
            trSansDateStartCounselling.Visible = trSansDateEndCounselling.Visible = true;
            trHallCounsellingSession.Visible = true;
        }


    }

    protected void drpPlace_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpPlace.Value != null)
        {
            trPlaceSans.Visible = true;
            BindDrpPlaceSans(Int32.Parse(drpPlace.Value.ToString()));
        }
    }
    protected void drpGarden_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpGarden.Value != null)
        {
            trGardenSans.Visible = true;
            BindDrpGardenSans(Int32.Parse(drpGarden.Value.ToString()));
        }
    }
    protected void drpMead_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpMead.Value != null)
        {
            trMeadSans.Visible = true;
            BindDrpMeadSans(Int32.Parse(drpMead.Value.ToString()));
        }
    }
    protected void drpPlaceSans_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    protected void drpGardenSans_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    protected void drpMeadSans_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {

        for (int index = 0; index <= grvAllCancel.Rows.Count - 1; index++)
        {
            GridViewRow row = grvAllCancel.Rows[index];
            CheckBoxList chlist = (grvAllCancel.Rows[index].FindControl("chlist") as CheckBoxList);
            CheckBox chSelect = (CheckBox)grvAllCancel.Rows[index].FindControl("chbDelete");
            if (chSelect.Checked)
            {

                for (int i = 0; i < chlist.Items.Count; i++)
                {
                    if (chlist.Items[i].Selected)
                    {
                        chairlist += chlist.Items[i].Value + "|";

                    }
                }

            }

        }
        //ViewState["dt"] = dt;
        string[] str = chairlist.Split('|');
        grvAllCancel.PageSize = e.CurrentPageSize;
        grvAllCancel.PageIndex = e.CurrentPageNumber;
        pageindex = e.CurrentPageNumber;
        BindgridAllCancel(true);
        for (int index = 0; index <= grvAllCancel.Rows.Count - 1; index++)
        {
            GridViewRow row = grvAllCancel.Rows[index];
            CheckBoxList chlist = (grvAllCancel.Rows[index].FindControl("chlist") as CheckBoxList);
            CheckBox chSelect = (CheckBox)grvAllCancel.Rows[index].FindControl("chbDelete");
            //if (chSelect.Checked)
            //{

            for (int i = 0; i < chlist.Items.Count; i++)
            {
                if (chairlist.Contains(chlist.Items[i].Value))

                {
                    chlist.Items[i].Selected = true;

                }
                else
                    chlist.Items[i].Selected = false;
            }

            //}

        }
    }
    private void BindDrpSans(Int32 EventId)
    {
        DataTable Dt_sans = EventDay.SelectAllCustom(new object[] { "EventId", Function.GetIntegerValue(EventId) });
        drpSans.DataSource = Dt_sans;
        drpSans.TextField = "EventDayName";
        drpSans.ValueField = "EventDayId";
        drpSans.DataBind();
        drpSans.Items.Insert(0, new ListEditItem(Resources.Resource.Select, null));
        drpSans.Items.Insert(1, new ListEditItem(Resources.Resource.All, -1));

    }
    private void BindDrpHallSans(int HallId)
    {
        DataTable Dt_sans = Hall.HallSans_SelectByHallId(new object[] { "HallId", HallId });
        drpHallSans.DataSource = Dt_sans;
        drpHallSans.TextField = "SansName";
        drpHallSans.ValueField = "HallSansId";
        drpHallSans.DataBind();
        drpHallSans.Items.Insert(0, new ListEditItem(Resources.Resource.Select, null));
        drpHallSans.Items.Insert(1, new ListEditItem(Resources.Resource.All, -1));

    }
    private void BindDrpPlaceSans(int HallId)
    {
        DataTable Dt_sans = Hall.HallSans_SelectByHallId(new object[] { "HallId", HallId });
        drpPlaceSans.DataSource = Dt_sans;
        drpPlaceSans.TextField = "SansName";
        drpPlaceSans.ValueField = "HallSansId";
        drpPlaceSans.DataBind();
        drpPlaceSans.Items.Insert(0, new ListEditItem(Resources.Resource.Select, null));
        drpPlaceSans.Items.Insert(1, new ListEditItem(Resources.Resource.All, -1));

    }
    private void BindDrpGardenSans(int HallId)
    {
        DataTable Dt_sans = Hall.HallSans_SelectByHallId(new object[] { "HallId", HallId });
        drpGardenSans.DataSource = Dt_sans;
        drpGardenSans.TextField = "SansName";
        drpGardenSans.ValueField = "HallSansId";
        drpGardenSans.DataBind();
        drpGardenSans.Items.Insert(0, new ListEditItem(Resources.Resource.Select, null));
        drpGardenSans.Items.Insert(1, new ListEditItem(Resources.Resource.All, -1));

    }
    private void BindDrpMeadSans(int HallId)
    {
        DataTable Dt_sans = Hall.HallSans_SelectByHallId(new object[] { "HallId", HallId });
        drpMeadSans.DataSource = Dt_sans;
        drpMeadSans.TextField = "SansName";
        drpMeadSans.ValueField = "HallSansId";
        drpMeadSans.DataBind();
        drpMeadSans.Items.Insert(0, new ListEditItem(Resources.Resource.Select, null));
        drpMeadSans.Items.Insert(1, new ListEditItem(Resources.Resource.All, -1));

    }

    private void BindDrpHallSansCounselling(int HallId)
    {
        DataTable Dt_sans = Hall.SelectAll_HallCounselingCenter(Int32.Parse(Session["Admin"].ToString()), HallId);
        drpHallCounsellingSans.DataSource = Dt_sans;
        drpHallCounsellingSans.TextField = "Name";
        drpHallCounsellingSans.ValueField = "HallId";
        drpHallCounsellingSans.DataBind();
        drpHallCounsellingSans.Items.Insert(0, new ListEditItem(Resources.Resource.Select, null));
        // drpHallCounsellingSans.Items.Insert(1, new ListEditItem("همه جلسات", -1));

    }
    private void BindDrpHallCounsellingTime(int HallId)
    {
        DataTable Dt_sans = Hall.GetHallSports(HallId);
        drpHallCounsellingTime.DataSource = Dt_sans;
        drpHallCounsellingTime.TextField = "HallSportTitle";
        drpHallCounsellingTime.ValueField = "HallSportId";
        drpHallCounsellingTime.DataBind();
        drpHallCounsellingTime.Items.Insert(0, new ListEditItem(Resources.Resource.Select, null));
        //drpHallCounsellingTime.Items.Insert(1, new ListEditItem("همه بازه ها", -1));

    }
    private void BindDrpHallCounsellingSession(int HallSportId)
    {
        DataTable Dt_sans = Hall.HallSans_SelectByHallId(new object[] { "HallId", null, "HallSportId", HallSportId });
        drpHallCounsellingSession.DataSource = Dt_sans;
        drpHallCounsellingSession.TextField = "SansName";
        drpHallCounsellingSession.ValueField = "HallSansId";
        drpHallCounsellingSession.DataBind();
        drpHallCounsellingSession.Items.Insert(0, new ListEditItem(Resources.Resource.Select, null));
        //drpHallCounsellingSession.Items.Insert(1, new ListEditItem("همه سانس ها", -1));

    }
    private void BindDrpBlock(Int32 EventDayId)
    {
        DataTable Dt_block = EventDayBlock.GetListBlockForEventDay(EventDayId);
        Dt_block.DefaultView.Sort = "BlockName";
        Dt_block = Dt_block.DefaultView.ToTable();
        drpBlock.DataSource = Dt_block;
        drpBlock.TextField = "BlockName";
        drpBlock.ValueField = "BlockID";
        drpBlock.DataBind();
        drpBlock.Items.Insert(0, new ListEditItem(Resources.Resource.Select, null));
        drpBlock.Items.Insert(1, new ListEditItem(Resources.Resource.All, -1));

    }
    protected void drpSans_SelectedIndexChanged(object sender, EventArgs e)
    {

        if (drpSans.Value != null && Int32.Parse(drpSans.Value.ToString()) != -1)
        {
            trblock.Visible = true;

            BindDrpBlock(Int32.Parse(drpSans.Value.ToString()));
        }

    }

    void ShowingGroupingDataInGridView(GridViewRowCollection gridViewRows, int startIndex, int totalColumns)
    {
        if (gridViewRows.Count > 0)
        {
            if (totalColumns == 0) return;
            int i, count = 1;
            ArrayList lst = new ArrayList();
            lst.Add(gridViewRows[0]);
            var ctrl = gridViewRows[0].Cells[startIndex];
            for (i = 1; i < gridViewRows.Count; i++)
            {
                TableCell nextTbCell = gridViewRows[i].Cells[startIndex];
                if (ctrl.Text == nextTbCell.Text)
                {
                    count++;
                    nextTbCell.Visible = false;
                    lst.Add(gridViewRows[i]);
                }
                else
                {
                    if (count > 1)
                    {
                        ctrl.RowSpan = count;
                        ShowingGroupingDataInGridView(new GridViewRowCollection(lst), startIndex + 1, totalColumns - 1);
                    }
                    count = 1;
                    lst.Clear();
                    ctrl = gridViewRows[i].Cells[startIndex];
                    lst.Add(gridViewRows[i]);
                }
            }
            if (count > 1)
            {
                ctrl.RowSpan = count;
                ShowingGroupingDataInGridView(new GridViewRowCollection(lst), startIndex + 1, totalColumns - 1);
            }
            count = 1;
            lst.Clear();
        }
    }

    public void BindgridAllCancel(bool Paging = true)
    {
        int totalPages = 0;

        totalPages = ConcertTicket.SelectAllTicket_GetCount(new object[] { "EventId", (drpCategory.Value == null ?null: drpCategory.Value.ToString()),
            "EventDayId", ((drpSans.Value == null || drpSans.Value.ToString() == "-1") ? null : drpSans.Value.ToString()),
            "BlockId", ((drpBlock.Value == null || drpBlock.Value.ToString() == "-1") ? null : drpBlock.Value.ToString()) ,
            "FactorId",Function.GetNullString(txtFactor.Text),
            "Mobile",Function.GetNullString(txtMobile.Text),
            "CustomerName", Function.GetNullString(txtName.Text) });


        int Start = ((grvAllCancel.PageIndex == 0 ? 1 : grvAllCancel.PageIndex) * grvAllCancel.PageSize) - grvAllCancel.PageSize;
        int End = grvAllCancel.PageSize;
        int Pages = totalPages % grvAllCancel.PageSize == 0 ? totalPages / grvAllCancel.PageSize : totalPages / grvAllCancel.PageSize + 1;
        custPager.TotalPages = Pages;
        dtSelectInfo = ConcertTicket.SelectAllTicket(null, null, new object[] { "EventId", drpCategory.Value == null ? null : drpCategory.Value.ToString(), "EventDayId", drpSans.Value == null || drpSans.Value.ToString() == "-1" ? null : drpSans.Value.ToString(), "BlockId", drpBlock.Value == null || drpBlock.Value.ToString() == "-1" ? null : drpBlock.Value, "FactorId", Function.GetNullString(txtFactor.Text), "Mobile", Function.GetNullString(txtMobile.Text), "CustomerName", Function.GetNullString(txtName.Text) });
        DataTable dt = null;
        if (dtSelectInfo.Rows.Count > 0)
            dt = dtSelectInfo.Select("RowNumber > " + Start.ToString()).AsEnumerable().Take(End).CopyToDataTable();

        grvAllCancel.DataSource = dt;
        grvAllCancel.DataBind();


        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging2(Pages, pageindex);
        }
        //RePopulateCheckBoxes();




    }
    public void BindgridAllCancelHall(bool Paging = true)
    {
        int totalPages = 0;

        totalPages = ConcertTicket.SelectAllTicket_GetCount(new object[] { "HallId", (drpHallSport.Value == null ?null: drpHallSport.Value.ToString()),
            "HallSansId", ((drpHallSans.Value == null || drpHallSans.Value.ToString() == "-1") ? null : drpHallSans.Value.ToString()),
            "FactorId",Function.GetNullString(txtHallFactor.Text),
            "Mobile",Function.GetNullString(txtHallMobile.Text),
            "CustomerName", Function.GetNullString(txtHallName.Text)
             });


        int Start = ((grdAllCancelHall.PageIndex == 0 ? 1 : grdAllCancelHall.PageIndex) * grdAllCancelHall.PageSize) - grdAllCancelHall.PageSize;
        int End = grdAllCancelHall.PageSize;
        int Pages = totalPages % grdAllCancelHall.PageSize == 0 ? totalPages / grdAllCancelHall.PageSize : totalPages / grdAllCancelHall.PageSize + 1;
        custPager.TotalPages = Pages;
        dtSelectInfo = ConcertTicket.SelectAllTicketHall(null, null, new object[] { "HallId", drpHallSport.Value == null ? null : drpHallSport.Value.ToString(), "HallSansId", drpHallSans.Value == null || drpHallSans.Value.ToString() == "-1" ? null : drpHallSans.Value.ToString(), "FactorId", Function.GetNullString(txtHallFactor.Text), "Mobile", Function.GetNullString(txtHallMobile.Text), "CustomerName", Function.GetNullString(txtHallName.Text), "HallType", Int32.Parse(Request.QueryString["Id"].ToString()) });
        DataTable dt = null;
        if (dtSelectInfo.Rows.Count > 0)
            dt = dtSelectInfo.Select("RowNumber > " + Start.ToString()).AsEnumerable().Take(End).CopyToDataTable();

        grdAllCancelHall.DataSource = dt;
        grdAllCancelHall.DataBind();


        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("PagergrdAllCancelHall"); p.BindPaging2(Pages, pageindex);
        }


    }

    public void BindgridAllCancelHallCounselling(bool Paging = true)
    {
        int totalPages = 0;

        totalPages = ConcertTicket.SelectAllTicketHall_GetCount(new object[] { "HallId", (drpHallCounsellingSans.Value == null ?null: drpHallCounsellingSans.Value.ToString()),
            "HallSansId", ((drpHallCounsellingSession.Value == null || drpHallCounsellingSession.Value.ToString() == "-1") ? null : drpHallCounsellingSession.Value.ToString()),
            "FactorId",Function.GetNullString(txtHallCounsellingFactor.Text),
            "Mobile",Function.GetNullString(txtHallCounsellingMobile.Text),
            "CustomerName", Function.GetNullString(txtHallCounsellingName.Text) ,
            "HallType","4",
            "StartDate",Function.ConvertToMiladi(StartDateCounselling.Text),
            "EndDate",Function.ConvertToMiladi(StartEndCounselling.Text),
               });


        int Start = ((grdAllCancelHallCounselling.PageIndex == 0 ? 1 : grdAllCancelHallCounselling.PageIndex) * grdAllCancelHallCounselling.PageSize) - grdAllCancelHallCounselling.PageSize;
        int End = grdAllCancelHallCounselling.PageSize;
        int Pages = totalPages % grdAllCancelHallCounselling.PageSize == 0 ? totalPages / grdAllCancelHallCounselling.PageSize : totalPages / grdAllCancelHallCounselling.PageSize + 1;
        custPagerCounselling.TotalPages = Pages;
        dtSelectInfo = ConcertTicket.SelectAllTicketHall(null, null, new object[] { "HallId", drpHallCounsellingSans.Value == null ? null : drpHallCounsellingSans.Value.ToString(),
            "HallSansId", drpHallCounsellingSession.Value == null || drpHallCounsellingSession.Value.ToString() == "-1" ? null : drpHallCounsellingSession.Value.ToString(),
            "FactorId", Function.GetNullString(txtHallCounsellingFactor.Text), "Mobile", Function.GetNullString(txtHallCounsellingMobile.Text),
            "CustomerName", Function.GetNullString(txtHallCounsellingName.Text),
            "HallType","4",
            "StartDate",Function.ConvertToMiladi(StartDateCounselling.Text),
            "EndDate",Function.ConvertToMiladi(StartEndCounselling.Text),
        });
        DataTable dt = null;
        if (dtSelectInfo.Rows.Count > 0)
            dt = dtSelectInfo.Select("RowNumber > " + Start.ToString()).AsEnumerable().Take(End).CopyToDataTable();

        grdAllCancelHallCounselling.DataSource = dt;
        grdAllCancelHallCounselling.DataBind();


        if (Paging)
        {
            Pager p = (Pager)pgHallCounselling.FindControl("custPagerCounselling"); p.BindPaging2(Pages, pageindex);
        }


    }

    public void BindgridAllCancelPlace(bool Paging = true)
    {
        int totalPages = 0;

        totalPages = ConcertTicket.SelectAllTicket_GetCount(new object[] { "HallId", (drpPlace.Value == null ?null: drpPlace.Value.ToString()),
            "HallSansId", ((drpPlaceSans.Value == null || drpPlaceSans.Value.ToString() == "-1") ? null : drpPlaceSans.Value.ToString()),
            "FactorId",Function.GetNullString(txtPlaceFactor.Text),
            "Mobile",Function.GetNullString(txtPlaceMobile.Text),
            "CustomerName", Function.GetNullString(txtPlaceCustomer.Text)
             });


        int Start = ((grdPlace.PageIndex == 0 ? 1 : grdPlace.PageIndex) * grdPlace.PageSize) - grdPlace.PageSize;
        int End = grdPlace.PageSize;
        int Pages = totalPages % grdPlace.PageSize == 0 ? totalPages / grdPlace.PageSize : totalPages / grdPlace.PageSize + 1;
        PagerPlace.TotalPages = Pages;
        dtSelectInfo = ConcertTicket.SelectAllTicketHall(null, null, new object[] { "HallId", drpPlace.Value == null ? null : drpPlace.Value.ToString(), "HallSansId", drpPlaceSans.Value == null || drpPlaceSans.Value.ToString() == "-1" ? null : drpPlaceSans.Value.ToString(), "FactorId", Function.GetNullString(txtPlaceFactor.Text), "Mobile", Function.GetNullString(txtPlaceMobile.Text), "CustomerName", Function.GetNullString(txtPlaceCustomer.Text), "HallType", "5" });
        DataTable dt = null;
        if (dtSelectInfo.Rows.Count > 0)
            dt = dtSelectInfo.Select("RowNumber > " + Start.ToString()).AsEnumerable().Take(End).CopyToDataTable();

        grdPlace.DataSource = dt;
        grdPlace.DataBind();


        if (Paging)
        {
            Pager p = (Pager)pgPlace.FindControl("PagerPlace"); p.BindPaging2(Pages, pageindex);
        }


    }

    public void BindgridAllCancelGarden(bool Paging = true)
    {
        int totalPages = 0;

        totalPages = ConcertTicket.SelectAllTicket_GetCount(new object[] { "HallId", (drpGarden.Value == null ?null: drpGarden.Value.ToString()),
            "HallSansId", ((drpGardenSans.Value == null || drpGardenSans.Value.ToString() == "-1") ? null : drpGardenSans.Value.ToString()),
            "FactorId",Function.GetNullString(txtGardenFactor.Text),
            "Mobile",Function.GetNullString(txtGardenMobile.Text),
            "CustomerName", Function.GetNullString(txtGardenCustomer.Text)
             });


        int Start = ((grdGarden.PageIndex == 0 ? 1 : grdGarden.PageIndex) * grdGarden.PageSize) - grdGarden.PageSize;
        int End = grdGarden.PageSize;
        int Pages = totalPages % grdGarden.PageSize == 0 ? totalPages / grdGarden.PageSize : totalPages / grdGarden.PageSize + 1;
        PagerGarden.TotalPages = Pages;
        dtSelectInfo = ConcertTicket.SelectAllTicketHall(null, null, new object[] { "HallId", drpGarden.Value == null ? null : drpGarden.Value.ToString(), "HallSansId", drpGardenSans.Value == null || drpGardenSans.Value.ToString() == "-1" ? null : drpGardenSans.Value.ToString(), "FactorId", Function.GetNullString(txtGardenFactor.Text), "Mobile", Function.GetNullString(txtGardenMobile.Text), "CustomerName", Function.GetNullString(txtGardenCustomer.Text), "HallType", "6" });
        DataTable dt = null;
        if (dtSelectInfo.Rows.Count > 0)
            dt = dtSelectInfo.Select("RowNumber > " + Start.ToString()).AsEnumerable().Take(End).CopyToDataTable();

        grdGarden.DataSource = dt;
        grdGarden.DataBind();


        if (Paging)
        {
            Pager p = (Pager)pgGarden.FindControl("PagerPlace"); p.BindPaging2(Pages, pageindex);
        }


    }

    public void BindgridAllCancelMead(bool Paging = true)
    {
        int totalPages = 0;

        totalPages = ConcertTicket.SelectAllTicket_GetCount(new object[] { "HallId", (drpMead.Value == null ?null: drpMead.Value.ToString()),
            "HallSansId", ((drpMeadSans.Value == null || drpMeadSans.Value.ToString() == "-1") ? null : drpMeadSans.Value.ToString()),
            "FactorId",Function.GetNullString(txtMeadFactor.Text),
            "Mobile",Function.GetNullString(txtMeadMobile.Text),
            "CustomerName", Function.GetNullString(txtMeadName.Text)
             });


        int Start = ((grdMead.PageIndex == 0 ? 1 : grdMead.PageIndex) * grdMead.PageSize) - grdMead.PageSize;
        int End = grdMead.PageSize;
        int Pages = totalPages % grdMead.PageSize == 0 ? totalPages / grdMead.PageSize : totalPages / grdMead.PageSize + 1;
        PagerMead.TotalPages = Pages;
        dtSelectInfo = ConcertTicket.SelectAllTicketHall(null, null, new object[] { "HallId", drpMead.Value == null ? null : drpMead.Value.ToString(), "HallSansId", drpMeadSans.Value == null || drpMeadSans.Value.ToString() == "-1" ? null : drpMeadSans.Value.ToString(), "FactorId", Function.GetNullString(txtMeadFactor.Text), "Mobile", Function.GetNullString(txtMeadMobile.Text), "CustomerName", Function.GetNullString(txtMeadName.Text), "HallType", "7" });
        DataTable dt = null;
        if (dtSelectInfo.Rows.Count > 0)
            dt = dtSelectInfo.Select("RowNumber > " + Start.ToString()).AsEnumerable().Take(End).CopyToDataTable();

        grdMead.DataSource = dt;
        grdMead.DataBind();


        if (Paging)
        {
            Pager p = (Pager)pgMead.FindControl("PagerPlace"); p.BindPaging2(Pages, pageindex);
        }


    }

    public void BindgridAllCancelCreativeHouse(bool Paging = true)
    {
        int totalPages = 0;

        totalPages = ConcertTicket.SelectAllTicket_GetCount(new object[] { "HallId", (drpCreativeHouse.Value == null ?null: drpCreativeHouse.Value.ToString()),
            "HallSansId", ((drpCreativeHouseSans.Value == null || drpCreativeHouseSans.Value.ToString() == "-1") ? null : drpCreativeHouseSans.Value.ToString()),
            "FactorId",Function.GetNullString(txtCreativeHouseFactor.Text),
            "Mobile",Function.GetNullString(txtCreativeHouseMobile.Text),
            "CustomerName", Function.GetNullString(txtCreativeHouseCustomer.Text)
             });


        int Start = ((grdCreativeHouse.PageIndex == 0 ? 1 : grdCreativeHouse.PageIndex) * grdCreativeHouse.PageSize) - grdCreativeHouse.PageSize;
        int End = grdCreativeHouse.PageSize;
        int Pages = totalPages % grdCreativeHouse.PageSize == 0 ? totalPages / grdCreativeHouse.PageSize : totalPages / grdCreativeHouse.PageSize + 1;
        PagerCreativeHouse.TotalPages = Pages;
        dtSelectInfo = ConcertTicket.SelectAllTicketHall(null, null, new object[] { "HallId", drpCreativeHouse.Value == null ? null : drpCreativeHouse.Value.ToString(), "HallSansId", drpCreativeHouseSans.Value == null || drpCreativeHouseSans.Value.ToString() == "-1" ? null : drpCreativeHouseSans.Value.ToString(), "FactorId", Function.GetNullString(txtCreativeHouseFactor.Text), "Mobile", Function.GetNullString(txtCreativeHouseMobile.Text), "CustomerName", Function.GetNullString(txtCreativeHouseCustomer.Text), "HallType", "8" });
        DataTable dt = null;
        if (dtSelectInfo.Rows.Count > 0)
            dt = dtSelectInfo.Select("RowNumber > " + Start.ToString()).AsEnumerable().Take(End).CopyToDataTable();

        grdCreativeHouse.DataSource = dt;
        grdCreativeHouse.DataBind();


        if (Paging)
        {
            Pager p = (Pager)pgCreativeHouse.FindControl("PagerCreativeHouse"); p.BindPaging2(Pages, pageindex);
        }


    }
    
    protected void btnshow_Click(object sender, EventArgs e)
    {
        pageindex = pageindex2 = 0;
        chairlist = "";
        BindgridAllCancel();
        divshlowinfo.Visible = true;
    }
    protected void btnshowHall_Click(object sender, EventArgs e)
    {
        pageindex = pageindex2 = 0;
        chairlist = "";
        BindgridAllCancelHall();
        divshlowinfoHall.Visible = true;
    }
    protected void btnShowPlace_Click(object sender, EventArgs e)
    {
        pageindex = pageindex2 = 0;
        chairlist = "";
        BindgridAllCancelPlace();
        divPlaceInfo.Visible = true;
    }
    protected void btnShowGarden_Click(object sender, EventArgs e)
    {
        pageindex = pageindex2 = 0;
        chairlist = "";
        BindgridAllCancelGarden();
        divGardenInfo.Visible = true;
    }
    protected void btnShowMead_Click(object sender, EventArgs e)
    {
        pageindex = pageindex2 = 0;
        chairlist = "";
        BindgridAllCancelMead();
        divMeadInfo.Visible = true;
    }
    protected void btnCreativeHouse_Click(object sender, EventArgs e)
    {
        pageindex = pageindex2 = 0;
        chairlist = "";
        BindgridAllCancelCreativeHouse();
        divCreativeHouseInfo.Visible = true;
    }

    protected void btnshowHallCounselling_Click(object sender, EventArgs e)
    {

        if ((drpHallCounselling.Value == null || Int32.Parse(drpHallCounselling.Value.ToString()) == -1) && (txtHallCounsellingFactor.Text == "" && txtHallCounsellingMobile.Text == "" && (txtHallCounsellingName.Text == "")))
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  هیچ مرکزی برای کنسل شدن جلسه انتخاب نشده است ."), true);
            return;
        }
        if ((trHallSansCounselling.Visible == true) && (drpHallCounsellingSans.Value == null))
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  هیچ مشاوری  برای کنسل شدن جلسه انتخاب نشده است ."), true);
            return;

        }
        if ((trHallCounsellingTime.Visible == true) && (drpHallCounsellingTime.Value == null))
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  هیچ دوره ی فعالی  برای کنسل شدن جلسه انتخاب نشده است ."), true);
            return;

        }

        if ((trHallCounsellingSession.Visible == true) && (drpHallCounsellingSession.Value == null))
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  هیچ جلسه ای  برای کنسل شدن انتخاب نشده است ."), true);
            return;

        }


        pageindex = pageindex2 = 0;
        chairlist = "";
        BindgridAllCancelHallCounselling();
        divshlowinfoHallCounselling.Visible = true;
    }

    protected void grvAllCancel_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        string[] str = chairlist.Split('|');
        grvAllCancel.PageIndex = e.NewPageIndex;
        BindgridAllCancel();
    }
    protected void grdAllCancelHall_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        string[] str = chairlist.Split('|');
        grdAllCancelHall.PageIndex = e.NewPageIndex;
        BindgridAllCancelHall();
    }

    protected void grvAllCancel_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState == DataControlRowState.Normal || e.Row.RowState == DataControlRowState.Alternate))
        {
            CheckBox chkBxSelect = (CheckBox)e.Row.Cells[0].FindControl("chbDelete");
            CheckBox chkBxHeader = (CheckBox)this.grvAllCancel.HeaderRow.FindControl("chbSelectAll");
            HiddenField hdnFldId = (HiddenField)e.Row.Cells[0].FindControl("hdnFldId");

            HiddenField hfIsForLessChair = (e.Row.FindControl("hfIsForLessChair") as HiddenField);

            if (bool.Parse(hfIsForLessChair.Value))
            {
                grvAllCancel.Columns[7].Visible = false;

            }

            else
            {
                grvAllCancel.Columns[7].Visible = true;

            }

            chkBxSelect.Attributes["onclick"] = string.Format("javascript:ChildClick(this,document.getElementById('{0}'),'{1}');", chkBxHeader.ClientID, hdnFldId.Value.Trim());
            //chlist.Attributes["onclick"] = string.Format("javascript:ChildClick(this,document.getElementById('{0}'),'{1}');", chkBxHeader.ClientID, hdnFldId.Value.Trim());
            if (!bool.Parse(hfIsForLessChair.Value))
            {
                HiddenField hfChairId = (e.Row.FindControl("hfChairId") as HiddenField);
                CheckBoxList chlist = (e.Row.FindControl("chlist") as CheckBoxList);
                string[] list = hfChairId.Value.ToString().Split(',');
                if (list.Length >= 1)
                {
                    List<Chair> listchair = new List<Chair>();
                    for (int i = 0; i < list.Length; i++)
                    {
                        ListItem Item = new ListItem();
                        string[] result = list[i].Split('~');
                        if (result.Length >= 2)
                        {
                            Item.Text = result[0];
                            Item.Value = result[1];

                            //chairlist+= result[1] + "|";
                            chlist.Items.Add(Item);
                        }
                        //chlist.Items[i].Selected = true;
                    }
                }
            }
        }
        else if (e.Row.RowType == DataControlRowType.Header)
        {
            e.Row.Cells[0].Text = Resources.Resource.Factor;
            e.Row.Cells[1].Text = Resources.Resource.EventTilte;
            e.Row.Cells[2].Text = Resources.Resource.SansTitle;
            e.Row.Cells[3].Text = Resources.Resource.BlockTitle;
            e.Row.Cells[4].Text = Resources.Resource.CustomerName;
            e.Row.Cells[5].Text = Resources.Resource.Mobile;
            e.Row.Cells[6].Text = Resources.Resource.CountTicket;
            //e.Row.Cells[7].Text = Resources.Resource.Chair;
           
        }
    }
    protected void grdPlace_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState == DataControlRowState.Normal || e.Row.RowState == DataControlRowState.Alternate))
        {
            CheckBox chkBxSelect = (CheckBox)e.Row.Cells[0].FindControl("chbDelete");
            CheckBox chkBxHeader = (CheckBox)this.grdPlace.HeaderRow.FindControl("chbSelectAll");
            HiddenField hdnFldId = (HiddenField)e.Row.Cells[0].FindControl("hdnFldId");
            chkBxSelect.Attributes["onclick"] = string.Format("javascript:ChildClickPlace(this,document.getElementById('{0}'),'{1}');", chkBxHeader.ClientID, hdnFldId.Value.Trim());


            HiddenField hfChairId = (e.Row.FindControl("hfChairId") as HiddenField);
            CheckBoxList chlist = (e.Row.FindControl("Daylist") as CheckBoxList);
            string[] list = hfChairId.Value.ToString().Split(',');
            if (list.Length >= 1)
            {
                List<Chair> listchair = new List<Chair>();
                for (int i = 0; i < list.Length; i++)
                {
                    ListItem Item = new ListItem();
                    string[] result = list[i].Split('~');
                    if (result.Length >= 2)
                    {
                        Item.Text = result[2] + "   " + result[0];
                        Item.Value = result[1];
                        chlist.Items.Add(Item);
                    }
                }
            }

        }

    }
    protected void grdGarden_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState == DataControlRowState.Normal || e.Row.RowState == DataControlRowState.Alternate))
        {
            CheckBox chkBxSelect = (CheckBox)e.Row.Cells[0].FindControl("chbDelete");
            CheckBox chkBxHeader = (CheckBox)this.grdGarden.HeaderRow.FindControl("chbSelectAll");
            HiddenField hdnFldId = (HiddenField)e.Row.Cells[0].FindControl("hdnFldId");
            chkBxSelect.Attributes["onclick"] = string.Format("javascript:ChildClickGarden(this,document.getElementById('{0}'),'{1}');", chkBxHeader.ClientID, hdnFldId.Value.Trim());


            HiddenField hfChairId = (e.Row.FindControl("hfChairId") as HiddenField);
            CheckBoxList chlist = (e.Row.FindControl("Daylist") as CheckBoxList);
            string[] list = hfChairId.Value.ToString().Split(',');
            if (list.Length >= 1)
            {
                List<Chair> listchair = new List<Chair>();
                for (int i = 0; i < list.Length; i++)
                {
                    ListItem Item = new ListItem();
                    string[] result = list[i].Split('~');
                    if (result.Length >= 2)
                    {
                        Item.Text = result[2] + "   " + result[0];
                        Item.Value = result[1];
                        chlist.Items.Add(Item);
                    }

                }
            }

        }

    }
    protected void grdMead_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState == DataControlRowState.Normal || e.Row.RowState == DataControlRowState.Alternate))
        {
            CheckBox chkBxSelect = (CheckBox)e.Row.Cells[0].FindControl("chbDelete");
            CheckBox chkBxHeader = (CheckBox)this.grdMead.HeaderRow.FindControl("chbSelectAll");
            HiddenField hdnFldId = (HiddenField)e.Row.Cells[0].FindControl("hdnFldId");
            chkBxSelect.Attributes["onclick"] = string.Format("javascript:ChildClickMead(this,document.getElementById('{0}'),'{1}');", chkBxHeader.ClientID, hdnFldId.Value.Trim());


            HiddenField hfChairId = (e.Row.FindControl("hfChairId") as HiddenField);
            CheckBoxList chlist = (e.Row.FindControl("Daylist") as CheckBoxList);
            string[] list = hfChairId.Value.ToString().Split(',');
            if (list.Length >= 1)
            {
                List<Chair> listchair = new List<Chair>();
                for (int i = 0; i < list.Length; i++)
                {
                    ListItem Item = new ListItem();
                    string[] result = list[i].Split('~');
                    if (result.Length >= 2)
                    {
                        Item.Text = result[2] + "   " + result[0];
                        Item.Value = result[1];
                        chlist.Items.Add(Item);
                    }
                }
            }

        }

    }
    protected void grdCreativeHouse_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState == DataControlRowState.Normal || e.Row.RowState == DataControlRowState.Alternate))
        {
            CheckBox chkBxSelect = (CheckBox)e.Row.Cells[0].FindControl("chbDelete");
            CheckBox chkBxHeader = (CheckBox)this.grdCreativeHouse.HeaderRow.FindControl("chbSelectAll");
            HiddenField hdnFldId = (HiddenField)e.Row.Cells[0].FindControl("hdnFldId");
            chkBxSelect.Attributes["onclick"] = string.Format("javascript:ChildClickCreativeHouse(this,document.getElementById('{0}'),'{1}');", chkBxHeader.ClientID, hdnFldId.Value.Trim());

          
            HiddenField hfChairId = (e.Row.FindControl("hfChairId") as HiddenField);
            CheckBoxList chlist = (e.Row.FindControl("Daylist") as CheckBoxList);
            string[] list = hfChairId.Value.ToString().Split(',');
            if (list.Length >= 1)
            {
                List<Chair> listchair = new List<Chair>();
                for (int i = 0; i < list.Length; i++)
                {
                    ListItem Item = new ListItem();
                    string[] result = list[i].Split('~');
                    if (result.Length >= 2)
                    {
                        Item.Text = result[2] + "   " + result[0];
                        Item.Value = result[1];
                        chlist.Items.Add(Item);
                    }
                }
            }

        }

    }
    protected void grdEnd_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdEnd.PageIndex = e.NewPageIndex;
        BindgridEnd(dtSelectEnd);
    }
    protected void grdEndHall_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdEndHall.PageIndex = e.NewPageIndex;
        BindgridEndHall(dtSelectEnd);
    }
    protected void grdEndHallCounselling_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdEndHallCounselling.PageIndex = e.NewPageIndex;
        BindgridEndHallCounselling(dtSelectEnd);
    }
    protected void grdEndPlace_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdEndPlace.PageIndex = e.NewPageIndex;
        BindgridEndPlace(dtSelectEnd);
    }
    protected void grdEndGarden_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdEndGarden.PageIndex = e.NewPageIndex;
        BindgridEndGarden(dtSelectEnd);
    }
    protected void grdEndMead_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdEndMead.PageIndex = e.NewPageIndex;
        BindgridEndMead(dtSelectEnd);
    }
    protected void grdEndCreativeHouse_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdEndCreativeHouse.PageIndex = e.NewPageIndex;
        BindgridEndCreativeHouse(dtSelectEnd);
    }
    
    protected void grdEnd_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState == DataControlRowState.Normal || e.Row.RowState == DataControlRowState.Alternate))
        {
            CheckBox chkBxSelect = (CheckBox)e.Row.Cells[0].FindControl("chbDelete2");
            CheckBox chkBxHeader = (CheckBox)this.grdEnd.HeaderRow.FindControl("chbSelectAll2");
            HiddenField hdnFldId = (HiddenField)e.Row.Cells[0].FindControl("hdnFldId2");


            chkBxSelect.Attributes["onclick"] = string.Format("javascript:ChildClick2(this,document.getElementById('{0}'),'{1}');", chkBxHeader.ClientID, hdnFldId.Value.Trim());

            CheckBox chbRetrun = (CheckBox)e.Row.Cells[0].FindControl("chbRetrun");
            CheckBox chbReturnPrice = (CheckBox)this.grdEnd.HeaderRow.FindControl("chbReturnPrice");
            HiddenField hdnFldId3 = (HiddenField)e.Row.Cells[0].FindControl("hdnFldId3");

            chbRetrun.Attributes["onclick"] = string.Format("javascript:ChildClick3(this,document.getElementById('{0}'),'{1}');", chbReturnPrice.ClientID, hdnFldId3.Value.Trim());


            HiddenField hfIsForLessChair = (e.Row.FindControl("hfIsForLessChair") as HiddenField);

            if (bool.Parse(hfIsForLessChair.Value))
            {
                grdEnd.Columns[7].Visible = false;
                grdEnd.Columns[8].Visible = true;
               // e.Row.Cells[7].Text = Resources.Resource.Chair;
                //e.Row.Cells[8].Text = Resources.Resource.CountTicket;
            }

            else
            {
                grdEnd.Columns[7].Visible = true;
                grdEnd.Columns[8].Visible = false;
                //e.Row.Cells[7].Text = Resources.Resource.Chair;
                //e.Row.Cells[8].Text = Resources.Resource.CountTicket;
            }


            CheckBoxList chlist = (e.Row.FindControl("chlist") as CheckBoxList);

            HiddenField hfChairId = (HiddenField)e.Row.Cells[0].FindControl("hfChairId");
            if (hfChairId!=null && hfChairId.Value.Length > 1)
            {
                string[] list = hfChairId.Value.ToString().Split(',');
          
                for (int index = 0; index <= list.Length - 1; index++)
                {
                    string[] item = list[index].Split('~');
                    if (chairlist.Length > 0 && chairlist.Contains(item[1]))
                    {
                        ListItem Item = new ListItem();
                        string[] result = list[index].Split('~');
                        if (result.Length >= 2)
                        {
                            Item.Text = result[0];
                            Item.Value = result[1];
                            Item.Enabled = false;
                            chlist.Items.Add(Item);
                        }
                    }
                }
            }





        }
        else if (e.Row.RowType == DataControlRowType.Header)
        {
            e.Row.Cells[0].Text = Resources.Resource.Factor;
            e.Row.Cells[1].Text = Resources.Resource.EventTilte;
            e.Row.Cells[2].Text = Resources.Resource.SansTitle;
            e.Row.Cells[3].Text = Resources.Resource.BlockTitle;
            e.Row.Cells[4].Text = Resources.Resource.CustomerName;
            e.Row.Cells[5].Text = Resources.Resource.Mobile;
            e.Row.Cells[6].Text = Resources.Resource.CountTicket;
            HiddenField hfIsForLessChair = (e.Row.FindControl("hfIsForLessChair") as HiddenField);

            if (e.Row.Cells[8]!=null)
            {
                e.Row.Cells[8].Text = Resources.Resource.CanceCount;
              
            }

            if(e.Row.Cells[7] != null)
            {
                e.Row.Cells[7].Text = Resources.Resource.Chair;
            }

        }
    }
    protected void grdEndHall_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState == DataControlRowState.Normal || e.Row.RowState == DataControlRowState.Alternate))
        {
            CheckBox chkBxSelect = (CheckBox)e.Row.Cells[0].FindControl("chbDeleteHall2");
            CheckBox chkBxHeader = (CheckBox)this.grdEndHall.HeaderRow.FindControl("chbSelectAllHall2");
            HiddenField hdnFldId = (HiddenField)e.Row.Cells[0].FindControl("hdnFldIdHall2");


            chkBxSelect.Attributes["onclick"] = string.Format("javascript:ChildClickHall2(this,document.getElementById('{0}'),'{1}');", chkBxHeader.ClientID, hdnFldId.Value.Trim());

            CheckBox chbRetrun = (CheckBox)e.Row.Cells[0].FindControl("chbRetrunHall");
            CheckBox chbReturnPrice = (CheckBox)this.grdEndHall.HeaderRow.FindControl("chbReturnPriceHall");
            HiddenField hdnFldId3 = (HiddenField)e.Row.Cells[0].FindControl("hdnFldId3Hall");

            chbRetrun.Attributes["onclick"] = string.Format("javascript:ChildClickHall3(this,document.getElementById('{0}'),'{1}');", chbReturnPrice.ClientID, hdnFldId3.Value.Trim());
            grdEndHall.Columns[6].Visible = true;//7
            grdEndHall.Columns[7].Visible = true;//8


            CheckBoxList chlist = (e.Row.FindControl("chlistHall") as CheckBoxList);

            HiddenField hfChairId = (HiddenField)e.Row.Cells[0].FindControl("hfChairId");
            string[] list = hfChairId.Value.ToString().Split(',');
            if (hfChairId.Value.Length > 1)
            {
                for (int index = 0; index <= list.Length - 1; index++)
                {
                    string[] item = list[index].Split('~');
                    if (chairlist.Length > 0 && chairlist.Contains(item[1]))
                    {
                        ListItem Item = new ListItem();
                        string[] result = list[index].Split('~');
                        Item.Text = result[2] + "   " + result[0];
                        Item.Value = result[1];
                        Item.Enabled = false;
                        chlist.Items.Add(Item);
                    }
                }
            }





        }

    }
    protected void grdEndHallCounselling_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState == DataControlRowState.Normal || e.Row.RowState == DataControlRowState.Alternate))
        {
            CheckBox chkBxSelect = (CheckBox)e.Row.Cells[0].FindControl("chbDeleteHall2");
            CheckBox chkBxHeader = (CheckBox)this.grdEndHallCounselling.HeaderRow.FindControl("chbSelectAllHall2");
            HiddenField hdnFldId = (HiddenField)e.Row.Cells[0].FindControl("hdnFldIdHall2");


            chkBxSelect.Attributes["onclick"] = string.Format("javascript:ChildClickHallCounselling2(this,document.getElementById('{0}'),'{1}');", chkBxHeader.ClientID, hdnFldId.Value.Trim());

            CheckBox chbRetrun = (CheckBox)e.Row.Cells[0].FindControl("chbRetrunHall");
            CheckBox chbReturnPrice = (CheckBox)this.grdEndHallCounselling.HeaderRow.FindControl("chbReturnPriceHall");
            HiddenField hdnFldId3 = (HiddenField)e.Row.Cells[0].FindControl("hdnFldId3Hall");

            chbRetrun.Attributes["onclick"] = string.Format("javascript:ChildClickHallCounselling3(this,document.getElementById('{0}'),'{1}');", chbReturnPrice.ClientID, hdnFldId3.Value.Trim());
            grdEndHall.Columns[7].Visible = true;
            // grdEndHall.Columns[8].Visible = true;


            CheckBoxList chlist = (e.Row.FindControl("chlistHall") as CheckBoxList);

            HiddenField hfChairId = (HiddenField)e.Row.Cells[0].FindControl("hfChairId");
            string[] list = hfChairId.Value.ToString().Split(',');
            if (hfChairId.Value.Length > 1)
            {
                for (int index = 0; index <= list.Length - 1; index++)
                {
                    string[] item = list[index].Split('~');
                    if (chairlist.Length > 0 && chairlist.Contains(item[1]))
                    {
                        ListItem Item = new ListItem();
                        string[] result = list[index].Split('~');
                        Item.Text = result[0];
                        Item.Value = result[1];
                        Item.Enabled = false;
                        chlist.Items.Add(Item);
                    }
                }
            }





        }

    }
    protected void grdEndPlace_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState == DataControlRowState.Normal || e.Row.RowState == DataControlRowState.Alternate))
        {
            CheckBox chkBxSelect = (CheckBox)e.Row.Cells[0].FindControl("chbDeletePlace2");
            CheckBox chkBxHeader = (CheckBox)this.grdEndPlace.HeaderRow.FindControl("chbSelectAllPlace2");
            HiddenField hdnFldId = (HiddenField)e.Row.Cells[0].FindControl("hdnFldIdPlace2");


            chkBxSelect.Attributes["onclick"] = string.Format("javascript:ChildClickPlace2(this,document.getElementById('{0}'),'{1}');", chkBxHeader.ClientID, hdnFldId.Value.Trim());

            CheckBox chbRetrun = (CheckBox)e.Row.Cells[0].FindControl("chbRetrunPlace");
            CheckBox chbReturnPrice = (CheckBox)this.grdEndPlace.HeaderRow.FindControl("chbReturnPricePlace");
            HiddenField hdnFldId3 = (HiddenField)e.Row.Cells[0].FindControl("hdnFldId3Place");

            chbRetrun.Attributes["onclick"] = string.Format("javascript:ChildClickPlace3(this,document.getElementById('{0}'),'{1}');", chbReturnPrice.ClientID, hdnFldId3.Value.Trim());
            grdEndPlace.Columns[6].Visible = true;//7
            grdEndPlace.Columns[7].Visible = true;//8


            CheckBoxList chlist = (e.Row.FindControl("chlistPlace") as CheckBoxList);

            HiddenField hfChairId = (HiddenField)e.Row.Cells[0].FindControl("hfChairId");
            string[] list = hfChairId.Value.ToString().Split(',');
            if (hfChairId.Value.Length > 1)
            {
                for (int index = 0; index <= list.Length - 1; index++)
                {
                    string[] item = list[index].Split('~');
                    if (chairlist.Length > 0 && chairlist.Contains(item[1]))
                    {
                        ListItem Item = new ListItem();
                        string[] result = list[index].Split('~');
                        Item.Text = result[2] + "   " + result[0];
                        Item.Value = result[1];
                        Item.Enabled = false;
                        chlist.Items.Add(Item);
                    }
                }
            }





        }

    }
    protected void grdEndGarden_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState == DataControlRowState.Normal || e.Row.RowState == DataControlRowState.Alternate))
        {
            CheckBox chkBxSelect = (CheckBox)e.Row.Cells[0].FindControl("chbDeleteGarden2");
            CheckBox chkBxHeader = (CheckBox)this.grdEndGarden.HeaderRow.FindControl("chbSelectAllGarden2");
            HiddenField hdnFldId = (HiddenField)e.Row.Cells[0].FindControl("hdnFldIdGarden2");


            chkBxSelect.Attributes["onclick"] = string.Format("javascript:ChildClickGarden2(this,document.getElementById('{0}'),'{1}');", chkBxHeader.ClientID, hdnFldId.Value.Trim());

            CheckBox chbRetrun = (CheckBox)e.Row.Cells[0].FindControl("chbRetrunGarden");
            CheckBox chbReturnPrice = (CheckBox)this.grdEndGarden.HeaderRow.FindControl("chbReturnPriceGarden");
            HiddenField hdnFldId3 = (HiddenField)e.Row.Cells[0].FindControl("hdnFldId3Garden");

            chbRetrun.Attributes["onclick"] = string.Format("javascript:ChildClickGarden3(this,document.getElementById('{0}'),'{1}');", chbReturnPrice.ClientID, hdnFldId3.Value.Trim());
            grdEndGarden.Columns[6].Visible = true;//7
            grdEndGarden.Columns[7].Visible = true;//8


            CheckBoxList chlist = (e.Row.FindControl("chlistGarden") as CheckBoxList);

            HiddenField hfChairId = (HiddenField)e.Row.Cells[0].FindControl("hfChairId");
            string[] list = hfChairId.Value.ToString().Split(',');
            if (hfChairId.Value.Length > 1)
            {
                for (int index = 0; index <= list.Length - 1; index++)
                {
                    string[] item = list[index].Split('~');
                    if (chairlist.Length > 0 && chairlist.Contains(item[1]))
                    {
                        ListItem Item = new ListItem();
                        string[] result = list[index].Split('~');
                        Item.Text = result[2] + "   " + result[0];
                        Item.Value = result[1];
                        Item.Enabled = false;
                        chlist.Items.Add(Item);
                    }
                }
            }





        }

    }
    protected void grdEndMead_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState == DataControlRowState.Normal || e.Row.RowState == DataControlRowState.Alternate))
        {
            CheckBox chkBxSelect = (CheckBox)e.Row.Cells[0].FindControl("chbDeleteMead2");
            CheckBox chkBxHeader = (CheckBox)this.grdEndMead.HeaderRow.FindControl("chbSelectAllMead2");
            HiddenField hdnFldId = (HiddenField)e.Row.Cells[0].FindControl("hdnFldIdMead2");


            chkBxSelect.Attributes["onclick"] = string.Format("javascript:ChildClickMead2(this,document.getElementById('{0}'),'{1}');", chkBxHeader.ClientID, hdnFldId.Value.Trim());

            CheckBox chbRetrun = (CheckBox)e.Row.Cells[0].FindControl("chbRetrunMead");
            CheckBox chbReturnPrice = (CheckBox)this.grdEndMead.HeaderRow.FindControl("chbReturnPriceMead");
            HiddenField hdnFldId3 = (HiddenField)e.Row.Cells[0].FindControl("hdnFldId3Mead");

            chbRetrun.Attributes["onclick"] = string.Format("javascript:ChildClickMead3(this,document.getElementById('{0}'),'{1}');", chbReturnPrice.ClientID, hdnFldId3.Value.Trim());
            grdEndMead.Columns[6].Visible = true;//7
            grdEndMead.Columns[7].Visible = true;//8


            CheckBoxList chlist = (e.Row.FindControl("chlistMead") as CheckBoxList);

            HiddenField hfChairId = (HiddenField)e.Row.Cells[0].FindControl("hfChairId");
            string[] list = hfChairId.Value.ToString().Split(',');
            if (hfChairId.Value.Length > 1)
            {
                for (int index = 0; index <= list.Length - 1; index++)
                {
                    string[] item = list[index].Split('~');
                    if (chairlist.Length > 0 && chairlist.Contains(item[1]))
                    {
                        ListItem Item = new ListItem();
                        string[] result = list[index].Split('~');
                        Item.Text = result[2] + "   " + result[0];
                        Item.Value = result[1];
                        Item.Enabled = false;
                        chlist.Items.Add(Item);
                    }
                }
            }





        }

    }
    protected void grdEndCreativeHouse_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState == DataControlRowState.Normal || e.Row.RowState == DataControlRowState.Alternate))
        {
            CheckBox chkBxSelect = (CheckBox)e.Row.Cells[0].FindControl("chbDeleteCreativeHouse2");
            CheckBox chkBxHeader = (CheckBox)this.grdEndCreativeHouse.HeaderRow.FindControl("chbSelectAllCreativeHouse2");
            HiddenField hdnFldId = (HiddenField)e.Row.Cells[0].FindControl("hdnFldIdCreativeHouse2");


            chkBxSelect.Attributes["onclick"] = string.Format("javascript:ChildClickCreativeHouse2(this,document.getElementById('{0}'),'{1}');", chkBxHeader.ClientID, hdnFldId.Value.Trim());

            CheckBox chbRetrun = (CheckBox)e.Row.Cells[0].FindControl("chbRetrunCreativeHouse");
            CheckBox chbReturnPrice = (CheckBox)this.grdEndCreativeHouse.HeaderRow.FindControl("chbReturnPriceCreativeHouse");
            HiddenField hdnFldId3 = (HiddenField)e.Row.Cells[0].FindControl("hdnFldId3CreativeHouse");

            chbRetrun.Attributes["onclick"] = string.Format("javascript:ChildClickCreativeHouse3(this,document.getElementById('{0}'),'{1}');", chbReturnPrice.ClientID, hdnFldId3.Value.Trim());
            grdEndCreativeHouse.Columns[6].Visible = true;//7
            grdEndCreativeHouse.Columns[7].Visible = true;//8


            CheckBoxList chlist = (e.Row.FindControl("chlistCreativeHouse") as CheckBoxList);

            HiddenField hfChairId = (HiddenField)e.Row.Cells[0].FindControl("hfChairId");
            string[] list = hfChairId.Value.ToString().Split(',');
            if (hfChairId.Value.Length > 1)
            {
                for (int index = 0; index <= list.Length - 1; index++)
                {
                    string[] item = list[index].Split('~');
                    if (chairlist.Length > 0 && chairlist.Contains(item[1]))
                    {
                        ListItem Item = new ListItem();
                        string[] result = list[index].Split('~');
                        Item.Text = result[2] + "   " + result[0];
                        Item.Value = result[1];
                        Item.Enabled = false;
                        chlist.Items.Add(Item);
                    }
                }
            }





        }

    }
    protected void btnSelect_Click(object sender, EventArgs e)
    {
        string ddd = hfnChairList.Value;
        //string df=

        if (hdnFldSelectedValues.Value.Length > 0)
        {
            string[] IDs = hdnFldSelectedValues.Value.Trim().Split('|');
            IDs = IDs.Distinct().ToArray();
            if (dtSelectInfo != null)

            {
                dtSelectEnd = dtSelectInfo.Clone();
                int i = 1;
                foreach (string Item in IDs)
                {
                    if (Item.Length > 0)
                    {
                        DataRow[] orderRows = dtSelectInfo.Select("TicketId = " + Item);

                        foreach (DataRow dr in orderRows)
                        {
                            dr.BeginEdit();
                            dr["RowNumber"] = i;
                            //.....
                            dr.EndEdit();

                            dtSelectEnd.ImportRow(dr);
                        }
                        i++;
                    }

                }
                // if (dtSelectEnd.Rows.Count > 0)
                //{
                HiddenField hfIsForLessChair = new HiddenField();
                chairlist = "";
                for (int index = 0; index <= grvAllCancel.Rows.Count - 1; index++)
                {
                    GridViewRow row = grvAllCancel.Rows[index];
                    CheckBoxList chlist = (grvAllCancel.Rows[index].FindControl("chlist") as CheckBoxList);
                    CheckBox chSelect = (CheckBox)grvAllCancel.Rows[index].FindControl("chbDelete");
                    Label ChairCount = (Label)grvAllCancel.Rows[index].FindControl("ChairCount");
                    hfIsForLessChair = (HiddenField)grvAllCancel.Rows[index].FindControl("hfIsForLessChair");
                    Label lblTicketId = (Label)grvAllCancel.Rows[index].FindControl("lblTicketId");

                    if (chSelect.Checked)
                    {
                        if (!bool.Parse(hfIsForLessChair.Value))
                            for (int k = 0; k < chlist.Items.Count; k++)
                            {
                                //    string[] c = dtSelectEnd.Rows[k]["AllTimesanse"].ToString().Split(',');
                                //string[] select = c[1].Split('~');
                                if (chlist.Items[k].Selected && (!chairlist.Contains(chlist.Items[k].Value)))
                                {
                                    chairlist += lblTicketId.Text + "," + chlist.Items[k].Value + "|";

                                }
                            }
                        else
                            chairlist += lblTicketId.Text + "," + ChairCount.Text + "|";

                    }

                }
                if (chairlist.Length > 0 || (bool.Parse(hfIsForLessChair.Value)))
                {
                    if (chairlist.Length > 0)
                    {
                        string[] chList = chairlist.Split('|');
                        int countchair = chList.Length - 1;
                        int Countch = 0;
                        foreach (DataRow row in dtSelectEnd.Rows)
                        {
                            for (int index = 0; index < chList.Length; index++)
                            {
                                if (chList[index].Split(',')[0] == row["TicketId"].ToString())
                                {
                                    if (bool.Parse(hfIsForLessChair.Value))//بدون انتخاب صندلی
                                        Countch = Int32.Parse(chList[index].Split(',')[1]);
                                    else
                                        Countch++;
                                }

                            }
                            row["ChairCount"] = Countch;
                            Countch = 0;
                            // var results = Array.FindAll(chList, s => s.Equals(row["TicketId"].ToString()));
                            //TextBox1.Text = row["ImagePath"].ToString();
                        }
                    }
                    //else
                    //    row["ChairCount"] = ChairCount.te;
                    BindgridEnd(dtSelectEnd);
                    divlist.Visible = true;
                    hdnFldSelectedValues3.Value = hdnFldSelectedValues2.Value = null;
                }
                else

                    ScriptManager.RegisterStartupScript(this, GetType(), "fail", string.Format("fail('{0}')", Resources.Resource.Noseatselectedforcancellation), true);
            }
        }
        else
        {
            grdEnd.DataSource = null;
            grdEnd.DataBind();
            ScriptManager.RegisterStartupScript(this, GetType(), "fail2", string.Format("fail('{0}')", Resources.Resource.Noseatselectedforcancellation), true);
        }
    }
    protected void btnSelectHall_Click(object sender, EventArgs e)
    {

        if (hdnFldSelectedValuesHall.Value.Length > 0)
        {
            string[] IDs = hdnFldSelectedValuesHall.Value.Trim().Split('|');
            var sList = new ArrayList();

            for (int index = 0; index < IDs.Length; index++)
            {
                if (sList.Contains(IDs[index]) == false)
                {
                    sList.Add(IDs[index]);
                }
            }

            var sNew = sList.ToArray();
            dtSelectEnd = dtSelectInfo.Clone();
            int i = 1;
            foreach (string Item in sNew)
            {
                if (Item.Length > 0)
                {
                    DataRow[] orderRows = dtSelectInfo.Select("TicketId = " + Item);

                    foreach (DataRow dr in orderRows)
                    {
                        dr.BeginEdit();
                        dr["RowNumber"] = i;
                        //.....
                        dr.EndEdit();
                        //bool contains = dtSelectEnd.AsEnumerable().Any(row => Int32.Parse(dr["SansId"].ToString()) == row.Field<int>("SansId"));
                        //if (!contains)
                        dtSelectEnd.ImportRow(dr);
                    }
                    i++;
                }

            }

            for (int index = 0; index <= grdAllCancelHall.Rows.Count - 1; index++)
            {
                GridViewRow row = grdAllCancelHall.Rows[index];
                CheckBoxList chlist = (grdAllCancelHall.Rows[index].FindControl("Daylist") as CheckBoxList);
                CheckBox chSelect = (CheckBox)grdAllCancelHall.Rows[index].FindControl("chbDelete");
                Label ChairCount = (Label)grdAllCancelHall.Rows[index].FindControl("ChairCount");
                Label lblTicketId = (Label)grdAllCancelHall.Rows[index].FindControl("lblTicketId");

                if (chSelect.Checked)
                {

                    for (int k = 0; k < chlist.Items.Count; k++)
                    {

                        if (chlist.Items[k].Selected && (!chairlist.Contains(chlist.Items[k].Value)))
                        {
                            chairlist += lblTicketId.Text + "," + chlist.Items[k].Value + "|";

                        }
                    }


                }

            }
            if (chairlist.Length > 0)
            {
                if (chairlist.Length > 0)
                {
                    string[] chList = chairlist.Split('|');
                    int countchair = chList.Length - 1;
                    int Countch = 0;
                    foreach (DataRow row in dtSelectEnd.Rows)
                    {
                        for (int index = 0; index < chList.Length; index++)
                        {
                            if (chList[index].Split(',')[0] == row["TicketId"].ToString())
                            {
                                Countch++;
                            }

                        }
                        row["ChairCount"] = Countch;
                        Countch = 0;

                    }
                }

                BindgridEndHall(dtSelectEnd);
                divlistHall.Visible = true;
                hdnFldSelectedValuesHall3.Value = hdnFldSelectedValuesHall2.Value = null;
            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", Resources.Resource.Noseatselectedforcancellation), true);
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", Resources.Resource.Noseatselectedforcancellation), true);
    }
    protected void btnSelectHallCounselling_Click(object sender, EventArgs e)
    {

        if (hdnFldSelectedValuesHallCounselling.Value.Length > 0)
        {
            string[] IDs = hdnFldSelectedValuesHallCounselling.Value.Trim().Split('|');
            var sList = new ArrayList();

            for (int index = 0; index < IDs.Length; index++)
            {
                if (sList.Contains(IDs[index]) == false)
                {
                    sList.Add(IDs[index]);
                }
            }

            var sNew = sList.ToArray();
            dtSelectEnd = dtSelectInfo.Clone();
            int i = 1;
            foreach (string Item in sNew)
            {
                if (Item.Length > 0)
                {
                    DataRow[] orderRows = dtSelectInfo.Select("TicketId = " + Item);

                    foreach (DataRow dr in orderRows)
                    {
                        dr.BeginEdit();
                        dr["RowNumber"] = i;
                        //.....
                        dr.EndEdit();

                        dtSelectEnd.ImportRow(dr);
                    }
                    i++;
                }

            }

            for (int index = 0; index <= grdAllCancelHallCounselling.Rows.Count - 1; index++)
            {
                GridViewRow row = grdAllCancelHallCounselling.Rows[index];
                CheckBoxList chlist = (grdAllCancelHallCounselling.Rows[index].FindControl("Daylist") as CheckBoxList);
                CheckBox chSelect = (CheckBox)grdAllCancelHallCounselling.Rows[index].FindControl("chbDelete");
                Label ChairCount = (Label)grdAllCancelHallCounselling.Rows[index].FindControl("ChairCount");
                Label lblTicketId = (Label)grdAllCancelHallCounselling.Rows[index].FindControl("lblTicketId");

                if (chSelect.Checked)
                {

                    for (int k = 0; k < chlist.Items.Count; k++)
                    {

                        if (chlist.Items[k].Selected && (!chairlist.Contains(chlist.Items[k].Value)))
                        {
                            chairlist += lblTicketId.Text + "," + chlist.Items[k].Value + "|";

                        }
                    }


                }

            }
            if (chairlist.Length > 0)
            {
                if (chairlist.Length > 0)
                {
                    string[] chList = chairlist.Split('|');
                    int countchair = chList.Length - 1;
                    int Countch = 0;
                    foreach (DataRow row in dtSelectEnd.Rows)
                    {
                        for (int index = 0; index < chList.Length; index++)
                        {
                            if (chList[index].Split(',')[0] == row["TicketId"].ToString())
                            {
                                Countch++;
                            }

                        }
                        row["ChairCount"] = Countch;
                        Countch = 0;

                    }
                }

                BindgridEndHallCounselling(dtSelectEnd);
                divlistHallCounselling.Visible = true;
                hdnFldSelectedValuesHallCounselling3.Value = hdnFldSelectedValuesHallCounselling2.Value = null;
            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  هیچ جلسه ای برای کنسل شدن انتخاب نشده است ."), true);
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  هیچ جلسه ای برای کنسل شدن انتخاب نشده است ."), true);
    }


    protected void btnSelectPlace_Click(object sender, EventArgs e)
    {

        if (hdnFldSelectedValuesPlace.Value.Length > 0)
        {
            string[] IDs = hdnFldSelectedValuesPlace.Value.Trim().Split('|');
            var sList = new ArrayList();

            for (int index = 0; index < IDs.Length; index++)
            {
                if (sList.Contains(IDs[index]) == false)
                {
                    sList.Add(IDs[index]);
                }
            }

            var sNew = sList.ToArray();
            dtSelectEnd = dtSelectInfo.Clone();
            int i = 1;
            foreach (string Item in sNew)
            {
                if (Item.Length > 0)
                {
                    DataRow[] orderRows = dtSelectInfo.Select("TicketId = " + Item);

                    foreach (DataRow dr in orderRows)
                    {
                        dr.BeginEdit();
                        dr["RowNumber"] = i;
                        dr.EndEdit();
                        dtSelectEnd.ImportRow(dr);
                    }
                    i++;
                }

            }

            for (int index = 0; index <= grdPlace.Rows.Count - 1; index++)
            {
                GridViewRow row = grdPlace.Rows[index];
                CheckBoxList chlist = (grdPlace.Rows[index].FindControl("Daylist") as CheckBoxList);
                CheckBox chSelect = (CheckBox)grdPlace.Rows[index].FindControl("chbDelete");
                Label ChairCount = (Label)grdPlace.Rows[index].FindControl("ChairCount");
                Label lblTicketId = (Label)grdPlace.Rows[index].FindControl("lblTicketId");

                if (chSelect.Checked)
                {

                    for (int k = 0; k < chlist.Items.Count; k++)
                    {

                        if (chlist.Items[k].Selected && (!chairlist.Contains(chlist.Items[k].Value)))
                        {
                            chairlist += lblTicketId.Text + "," + chlist.Items[k].Value + "|";

                        }
                    }


                }

            }
            if (chairlist.Length > 0)
            {
                if (chairlist.Length > 0)
                {
                    string[] chList = chairlist.Split('|');
                    int countchair = chList.Length - 1;
                    int Countch = 0;
                    foreach (DataRow row in dtSelectEnd.Rows)
                    {
                        for (int index = 0; index < chList.Length; index++)
                        {
                            if (chList[index].Split(',')[0] == row["TicketId"].ToString())
                            {
                                Countch++;
                            }

                        }
                        row["ChairCount"] = Countch;
                        Countch = 0;

                    }
                }

                BindgridEndPlace(dtSelectEnd);
                divlistPlace.Visible = true;
                hdnFldSelectedValuesPlace3.Value = hdnFldSelectedValuesPlace2.Value = null;
            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", Resources.Resource.Noseatselectedforcancellation), true);
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", Resources.Resource.Noseatselectedforcancellation), true);
    }

    protected void btnSelectGarden_Click(object sender, EventArgs e)
    {

        if (hdnFldSelectedValuesGarden.Value.Length > 0)
        {
            string[] IDs = hdnFldSelectedValuesGarden.Value.Trim().Split('|');
            var sList = new ArrayList();

            for (int index = 0; index < IDs.Length; index++)
            {
                if (sList.Contains(IDs[index]) == false)
                {
                    sList.Add(IDs[index]);
                }
            }

            var sNew = sList.ToArray();
            dtSelectEnd = dtSelectInfo.Clone();
            int i = 1;
            foreach (string Item in sNew)
            {
                if (Item.Length > 0)
                {
                    DataRow[] orderRows = dtSelectInfo.Select("TicketId = " + Item);

                    foreach (DataRow dr in orderRows)
                    {
                        dr.BeginEdit();
                        dr["RowNumber"] = i;
                        dr.EndEdit();
                        dtSelectEnd.ImportRow(dr);
                    }
                    i++;
                }

            }

            for (int index = 0; index <= grdGarden.Rows.Count - 1; index++)
            {
                GridViewRow row = grdGarden.Rows[index];
                CheckBoxList chlist = (grdGarden.Rows[index].FindControl("Daylist") as CheckBoxList);
                CheckBox chSelect = (CheckBox)grdGarden.Rows[index].FindControl("chbDelete");
                Label ChairCount = (Label)grdGarden.Rows[index].FindControl("ChairCount");
                Label lblTicketId = (Label)grdGarden.Rows[index].FindControl("lblTicketId");

                if (chSelect.Checked)
                {

                    for (int k = 0; k < chlist.Items.Count; k++)
                    {

                        if (chlist.Items[k].Selected && (!chairlist.Contains(chlist.Items[k].Value)))
                        {
                            chairlist += lblTicketId.Text + "," + chlist.Items[k].Value + "|";

                        }
                    }


                }

            }
            if (chairlist.Length > 0)
            {
                if (chairlist.Length > 0)
                {
                    string[] chList = chairlist.Split('|');
                    int countchair = chList.Length - 1;
                    int Countch = 0;
                    foreach (DataRow row in dtSelectEnd.Rows)
                    {
                        for (int index = 0; index < chList.Length; index++)
                        {
                            if (chList[index].Split(',')[0] == row["TicketId"].ToString())
                            {
                                Countch++;
                            }

                        }
                        row["ChairCount"] = Countch;
                        Countch = 0;

                    }
                }

                BindgridEndGarden(dtSelectEnd);
                divlistGarden.Visible = true;
                hdnFldSelectedValuesGarden3.Value = hdnFldSelectedValuesGarden2.Value = null;
            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  هیچ بلیتی برای کنسل شدن انتخاب نشده است ."), true);
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  هیچ بلیتی برای کنسل شدن انتخاب نشده است ."), true);
    }
    protected void btnSelectMead_Click(object sender, EventArgs e)
    {

        if (hdnFldSelectedValuesMead.Value.Length > 0)
        {
            string[] IDs = hdnFldSelectedValuesMead.Value.Trim().Split('|');
            var sList = new ArrayList();

            for (int index = 0; index < IDs.Length; index++)
            {
                if (sList.Contains(IDs[index]) == false)
                {
                    sList.Add(IDs[index]);
                }
            }

            var sNew = sList.ToArray();
            dtSelectEnd = dtSelectInfo.Clone();
            int i = 1;
            foreach (string Item in sNew)
            {
                if (Item.Length > 0)
                {
                    DataRow[] orderRows = dtSelectInfo.Select("TicketId = " + Item);

                    foreach (DataRow dr in orderRows)
                    {
                        dr.BeginEdit();
                        dr["RowNumber"] = i;
                        dr.EndEdit();
                        dtSelectEnd.ImportRow(dr);
                    }
                    i++;
                }

            }

            for (int index = 0; index <= grdMead.Rows.Count - 1; index++)
            {
                GridViewRow row = grdMead.Rows[index];
                CheckBoxList chlist = (grdMead.Rows[index].FindControl("Daylist") as CheckBoxList);
                CheckBox chSelect = (CheckBox)grdMead.Rows[index].FindControl("chbDelete");
                Label ChairCount = (Label)grdMead.Rows[index].FindControl("ChairCount");
                Label lblTicketId = (Label)grdMead.Rows[index].FindControl("lblTicketId");

                if (chSelect.Checked)
                {

                    for (int k = 0; k < chlist.Items.Count; k++)
                    {

                        if (chlist.Items[k].Selected && (!chairlist.Contains(chlist.Items[k].Value)))
                        {
                            chairlist += lblTicketId.Text + "," + chlist.Items[k].Value + "|";

                        }
                    }


                }

            }
            if (chairlist.Length > 0)
            {
                if (chairlist.Length > 0)
                {
                    string[] chList = chairlist.Split('|');
                    int countchair = chList.Length - 1;
                    int Countch = 0;
                    foreach (DataRow row in dtSelectEnd.Rows)
                    {
                        for (int index = 0; index < chList.Length; index++)
                        {
                            if (chList[index].Split(',')[0] == row["TicketId"].ToString())
                            {
                                Countch++;
                            }

                        }
                        row["ChairCount"] = Countch;
                        Countch = 0;

                    }
                }

                BindgridEndMead(dtSelectEnd);
                divlistMead.Visible = true;
                hdnFldSelectedValuesMead3.Value = hdnFldSelectedValuesMead2.Value = null;
            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  هیچ بلیتی برای کنسل شدن انتخاب نشده است ."), true);
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  هیچ بلیتی برای کنسل شدن انتخاب نشده است ."), true);
    }
    protected void btnSelectCreativeHouse_Click(object sender, EventArgs e)
    {

        if (hdnFldSelectedValuesCreativeHouse.Value.Length > 0)
        {
            string[] IDs = hdnFldSelectedValuesCreativeHouse.Value.Trim().Split('|');
            var sList = new ArrayList();

            for (int index = 0; index < IDs.Length; index++)
            {
                if (sList.Contains(IDs[index]) == false)
                {
                    sList.Add(IDs[index]);
                }
            }

            var sNew = sList.ToArray();
            dtSelectEnd = dtSelectInfo.Clone();
            int i = 1;
            foreach (string Item in sNew)
            {
                if (Item.Length > 0)
                {
                    DataRow[] orderRows = dtSelectInfo.Select("TicketId = " + Item);

                    foreach (DataRow dr in orderRows)
                    {
                        dr.BeginEdit();
                        dr["RowNumber"] = i;
                        dr.EndEdit();
                        dtSelectEnd.ImportRow(dr);
                    }
                    i++;
                }

            }

            for (int index = 0; index <= grdCreativeHouse.Rows.Count - 1; index++)
            {
                GridViewRow row = grdCreativeHouse.Rows[index];
                CheckBoxList chlist = (grdCreativeHouse.Rows[index].FindControl("Daylist") as CheckBoxList);
                CheckBox chSelect = (CheckBox)grdCreativeHouse.Rows[index].FindControl("chbDelete");
                Label ChairCount = (Label)grdCreativeHouse.Rows[index].FindControl("ChairCount");
                Label lblTicketId = (Label)grdCreativeHouse.Rows[index].FindControl("lblTicketId");

                if (chSelect.Checked)
                {

                    for (int k = 0; k < chlist.Items.Count; k++)
                    {

                        if (chlist.Items[k].Selected && (!chairlist.Contains(chlist.Items[k].Value)))
                        {
                            chairlist += lblTicketId.Text + "," + chlist.Items[k].Value + "|";

                        }
                    }


                }

            }
            if (chairlist.Length > 0)
            {
                if (chairlist.Length > 0)
                {
                    string[] chList = chairlist.Split('|');
                    int countchair = chList.Length - 1;
                    int Countch = 0;
                    foreach (DataRow row in dtSelectEnd.Rows)
                    {
                        for (int index = 0; index < chList.Length; index++)
                        {
                            if (chList[index].Split(',')[0] == row["TicketId"].ToString())
                            {
                                Countch++;
                            }

                        }
                        row["ChairCount"] = Countch;
                        Countch = 0;

                    }
                }

                BindgridEndCreativeHouse(dtSelectEnd);
                divlistCreativeHouse.Visible = true;
                hdnFldSelectedValuesCreativeHouse3.Value = hdnFldSelectedValuesCreativeHouse2.Value = null;
            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  هیچ بلیتی برای کنسل شدن انتخاب نشده است ."), true);
        }
        else
        {
            grdEndCreativeHouse.DataSource = null;
            grdEndCreativeHouse.DataBind();
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  هیچ بلیتی برای کنسل شدن انتخاب نشده است ."), true);
        }
    }
    public void BindgridEnd(DataTable dtinfo, bool Paging = true)
    {
        int totalPages = 0;

        totalPages = dtinfo.Rows.Count;

        int Pages = totalPages % grdEnd.PageSize == 0 ? totalPages / grdEnd.PageSize : totalPages / grdEnd.PageSize + 1;
        if (Pages == 1)
            pageindex2 = 0;
        int Start = ((grdEnd.PageIndex == 0 ? 1 : grdEnd.PageIndex) * grdEnd.PageSize) - grdEnd.PageSize;
        int End = grdEnd.PageSize;

        custPager2.TotalPages = Pages;
        DataTable dt = null;
        if (totalPages > Start)
            dt = dtinfo.Select("RowNumber > " + Start.ToString()).AsEnumerable().Take(End).CopyToDataTable();
        else
            dt = dtinfo;
        grdEnd.DataSource = dt;
        grdEnd.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager2"); p.BindPaging2(Pages, pageindex2);
        }


    }
    public void BindgridEndHall(DataTable dtinfo, bool Paging = true)
    {
        int totalPages = 0;

        totalPages = dtinfo.Rows.Count;

        int Pages = totalPages % grdEndHall.PageSize == 0 ? totalPages / grdEndHall.PageSize : totalPages / grdEndHall.PageSize + 1;
        if (Pages == 1)
            pageindex2 = 0;
        int Start = ((grdEndHall.PageIndex == 0 ? 1 : grdEndHall.PageIndex) * grdEndHall.PageSize) - grdEndHall.PageSize;
        int End = grdEndHall.PageSize;

        custPager2.TotalPages = Pages;
        DataTable dt = null;
        if (totalPages > Start)
            dt = dtinfo.Select("RowNumber > " + Start.ToString()).AsEnumerable().Take(End).CopyToDataTable();
        else
            dt = dtinfo;
        grdEndHall.DataSource = dt;
        grdEndHall.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager2"); p.BindPaging2(Pages, pageindex2);
        }


    }
    public void BindgridEndHallCounselling(DataTable dtinfo, bool Paging = true)
    {
        int totalPages = 0;

        totalPages = dtinfo.Rows.Count;

        int Pages = totalPages % grdEndHallCounselling.PageSize == 0 ? totalPages / grdEndHallCounselling.PageSize : totalPages / grdEndHallCounselling.PageSize + 1;
        if (Pages == 1)
            pageindex2 = 0;
        int Start = ((grdEndHallCounselling.PageIndex == 0 ? 1 : grdEndHallCounselling.PageIndex) * grdEndHallCounselling.PageSize) - grdEndHallCounselling.PageSize;
        int End = grdEndHallCounselling.PageSize;

        custPagerHallCounsellingEnd.TotalPages = Pages;
        DataTable dt = null;
        if (totalPages > Start)
            dt = dtinfo.Select("RowNumber > " + Start.ToString()).AsEnumerable().Take(End).CopyToDataTable();
        else
            dt = dtinfo;
        grdEndHallCounselling.DataSource = dt;
        grdEndHallCounselling.DataBind();
        if (Paging)
        {
            Pager p = (Pager)pgHallCounsellingEnd.FindControl("custPagerHallCounsellingEnd"); p.BindPaging2(Pages, pageindex2);
        }


    }
    public void BindgridEndPlace(DataTable dtinfo, bool Paging = true)
    {
        int totalPages = 0;

        totalPages = dtinfo.Rows.Count;

        int Pages = totalPages % grdEndPlace.PageSize == 0 ? totalPages / grdEndPlace.PageSize : totalPages / grdEndPlace.PageSize + 1;
        if (Pages == 1)
            pageindex2 = 0;
        int Start = ((grdEndPlace.PageIndex == 0 ? 1 : grdEndPlace.PageIndex) * grdEndPlace.PageSize) - grdEndPlace.PageSize;
        int End = grdEndPlace.PageSize;

        custPagerPlaceEnd.TotalPages = Pages;
        DataTable dt = null;
        if (totalPages > Start)
            dt = dtinfo.Select("RowNumber > " + Start.ToString()).AsEnumerable().Take(End).CopyToDataTable();
        else
            dt = dtinfo;
        grdEndPlace.DataSource = dt;
        grdEndPlace.DataBind();
        if (Paging)
        {
            Pager p = (Pager)phPlaceEnd.FindControl("custPagerPlaceEnd"); p.BindPaging2(Pages, pageindex2);
        }


    }
    public void BindgridEndGarden(DataTable dtinfo, bool Paging = true)
    {
        int totalPages = 0;

        totalPages = dtinfo.Rows.Count;

        int Pages = totalPages % grdEndGarden.PageSize == 0 ? totalPages / grdEndGarden.PageSize : totalPages / grdEndGarden.PageSize + 1;
        if (Pages == 1)
            pageindex2 = 0;
        int Start = ((grdEndGarden.PageIndex == 0 ? 1 : grdEndGarden.PageIndex) * grdEndGarden.PageSize) - grdEndGarden.PageSize;
        int End = grdEndGarden.PageSize;

        custPagerGardenEnd.TotalPages = Pages;
        DataTable dt = null;
        if (totalPages > Start)
            dt = dtinfo.Select("RowNumber > " + Start.ToString()).AsEnumerable().Take(End).CopyToDataTable();
        else
            dt = dtinfo;
        grdEndGarden.DataSource = dt;
        grdEndGarden.DataBind();
        if (Paging)
        {
            Pager p = (Pager)phGardenEnd.FindControl("custPagerGardenEnd"); p.BindPaging2(Pages, pageindex2);
        }


    }
    public void BindgridEndMead(DataTable dtinfo, bool Paging = true)
    {
        int totalPages = 0;

        totalPages = dtinfo.Rows.Count;

        int Pages = totalPages % grdEndMead.PageSize == 0 ? totalPages / grdEndMead.PageSize : totalPages / grdEndMead.PageSize + 1;
        if (Pages == 1)
            pageindex2 = 0;
        int Start = ((grdEndMead.PageIndex == 0 ? 1 : grdEndMead.PageIndex) * grdEndMead.PageSize) - grdEndMead.PageSize;
        int End = grdEndMead.PageSize;

        custPagerMeadEnd.TotalPages = Pages;
        DataTable dt = null;
        if (totalPages > Start)
            dt = dtinfo.Select("RowNumber > " + Start.ToString()).AsEnumerable().Take(End).CopyToDataTable();
        else
            dt = dtinfo;
        grdEndMead.DataSource = dt;
        grdEndMead.DataBind();
        if (Paging)
        {
            Pager p = (Pager)phMeadEnd.FindControl("custPagerMeadEnd"); p.BindPaging2(Pages, pageindex2);
        }


    }
    public void BindgridEndCreativeHouse(DataTable dtinfo, bool Paging = true)
    {
        int totalPages = 0;

        totalPages = dtinfo.Rows.Count;

        int Pages = totalPages % grdEndCreativeHouse.PageSize == 0 ? totalPages / grdEndCreativeHouse.PageSize : totalPages / grdEndCreativeHouse.PageSize + 1;
        if (Pages == 1)
            pageindex2 = 0;
        int Start = ((grdEndCreativeHouse.PageIndex == 0 ? 1 : grdEndCreativeHouse.PageIndex) * grdEndCreativeHouse.PageSize) - grdEndCreativeHouse.PageSize;
        int End = grdEndCreativeHouse.PageSize;

        custPagerCreativeHouseEnd.TotalPages = Pages;
        DataTable dt = null;
        if (totalPages > Start)
            dt = dtinfo.Select("RowNumber > " + Start.ToString()).AsEnumerable().Take(End).CopyToDataTable();
        else
            dt = dtinfo;
        grdEndCreativeHouse.DataSource = dt;
        grdEndCreativeHouse.DataBind();
        if (Paging)
        {
            Pager p = (Pager)phCreativeHouseEnd.FindControl("custPagerCreativeHouseEnd"); p.BindPaging2(Pages, pageindex2);
        }


    }
    protected void PagerPlace_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdPlace.PageSize = e.CurrentPageSize;
        grdPlace.PageIndex = e.CurrentPageNumber;
        pageindex2 = e.CurrentPageNumber;
        BindgridEndPlace(dtSelectEnd, true);
    }
    protected void PagerGarden_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdGarden.PageSize = e.CurrentPageSize;
        grdGarden.PageIndex = e.CurrentPageNumber;
        pageindex2 = e.CurrentPageNumber;
        BindgridEndGarden(dtSelectEnd, true);
    }
    protected void PagerMead_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdMead.PageSize = e.CurrentPageSize;
        grdMead.PageIndex = e.CurrentPageNumber;
        pageindex2 = e.CurrentPageNumber;
        BindgridEndMead(dtSelectEnd, true);
    }
    protected void PagerCreativeHouse_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdCreativeHouse.PageSize = e.CurrentPageSize;
        grdCreativeHouse.PageIndex = e.CurrentPageNumber;
        pageindex2 = e.CurrentPageNumber;
        BindgridEndCreativeHouse(dtSelectEnd, true);
    }
    protected void custPager2_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdEnd.PageSize = e.CurrentPageSize;
        grdEnd.PageIndex = e.CurrentPageNumber;
        pageindex2 = e.CurrentPageNumber;
        BindgridEnd(dtSelectEnd, true);
    }
    protected void PagergrdAllCancelHall_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdAllCancelHall.PageSize = e.CurrentPageSize;
        grdAllCancelHall.PageIndex = e.CurrentPageNumber;
        pageindex2 = e.CurrentPageNumber;
        BindgridAllCancelHall();
    }
    protected void custPagerHallEnd_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdEndHall.PageSize = e.CurrentPageSize;
        grdEndHall.PageIndex = e.CurrentPageNumber;
        pageindex2 = e.CurrentPageNumber;
        BindgridEndHall(dtSelectEnd, true);
    }

    protected void custPagerHallCounsellingEnd_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdEndHallCounselling.PageSize = e.CurrentPageSize;
        grdEndHallCounselling.PageIndex = e.CurrentPageNumber;
        pageindex2 = e.CurrentPageNumber;
        BindgridEndHallCounselling(dtSelectEnd, true);
    }
    protected void custPagerCounselling_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdAllCancelHallCounselling.PageSize = e.CurrentPageSize;
        grdAllCancelHallCounselling.PageIndex = e.CurrentPageNumber;
        pageindex2 = e.CurrentPageNumber;
        BindgridAllCancelHallCounselling();
    }

    protected void custPagerPlaceEnd_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdEndPlace.PageSize = e.CurrentPageSize;
        grdEndPlace.PageIndex = e.CurrentPageNumber;
        pageindex2 = e.CurrentPageNumber;
        BindgridEndPlace(dtSelectEnd, true);
    }
    protected void custPagerGardenEnd_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdEndGarden.PageSize = e.CurrentPageSize;
        grdEndGarden.PageIndex = e.CurrentPageNumber;
        pageindex2 = e.CurrentPageNumber;
        BindgridEndGarden(dtSelectEnd, true);
    }
    protected void custPagerMeadEnd_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdEndMead.PageSize = e.CurrentPageSize;
        grdEndMead.PageIndex = e.CurrentPageNumber;
        pageindex2 = e.CurrentPageNumber;
        BindgridEndMead(dtSelectEnd, true);
    }
    protected void custPagerCreativeHouseEnd_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdEndCreativeHouse.PageSize = e.CurrentPageSize;
        grdEndCreativeHouse.PageIndex = e.CurrentPageNumber;
        pageindex2 = e.CurrentPageNumber;
        BindgridEndCreativeHouse(dtSelectEnd, true);
    }
    protected void btnDeleteSelectItem_Click(object sender, EventArgs e)
    {
        string[] IDs = hdnFldSelectedValues2.Value.Trim().Split('|');


        int i = 1;
        foreach (string Item in IDs)
        {
            if (Item.Length > 0)
            {
                DataRow orderRows = dtSelectEnd.Select("TicketId = " + Item).FirstOrDefault();
                orderRows.Delete();
                dtSelectEnd.AcceptChanges();
            }

        }
        hdnFldSelectedValues2.Value = "";
        BindgridEnd(dtSelectEnd);
        divshlowinfo.Visible = false;
        hdnFldSelectedValues.Value = "";
        divlist.Visible = false;
       //grvAllCancel.DataSource = null;
       // grvAllCancel.DataBind();

    }
    protected void btnDeleteSelectItemHall_Click(object sender, EventArgs e)
    {
        string[] IDs = hdnFldSelectedValuesHall2.Value.Trim().Split('|');


        int i = 1;
        foreach (string Item in IDs)
        {
            if (Item.Length > 0)
            {
                DataRow orderRows = dtSelectEnd.Select("TicketId = " + Item).FirstOrDefault();
                orderRows.Delete();
                dtSelectEnd.AcceptChanges();
            }

        }
        hdnFldSelectedValuesHall2.Value = "";
        BindgridEndHall(dtSelectEnd);

    }
    protected void btnDeleteSelectItemHallCounselling_Click(object sender, EventArgs e)
    {
        string[] IDs = hdnFldSelectedValuesHallCounselling2.Value.Trim().Split('|');


        int i = 1;
        foreach (string Item in IDs)
        {
            if (Item.Length > 0)
            {
                DataRow orderRows = dtSelectEnd.Select("TicketId = " + Item).FirstOrDefault();
                orderRows.Delete();
                dtSelectEnd.AcceptChanges();
            }

        }
        hdnFldSelectedValuesHallCounselling2.Value = "";
        BindgridEndHallCounselling(dtSelectEnd);

    }

    protected void btnDeleteSelectItemPlace_Click(object sender, EventArgs e)
    {
        string[] IDs = hdnFldSelectedValuesPlace2.Value.Trim().Split('|');


        int i = 1;
        foreach (string Item in IDs)
        {
            if (Item.Length > 0)
            {
                DataRow orderRows = dtSelectEnd.Select("TicketId = " + Item).FirstOrDefault();
                orderRows.Delete();
                dtSelectEnd.AcceptChanges();
            }

        }
        hdnFldSelectedValuesPlace2.Value = "";
        BindgridEndPlace(dtSelectEnd);

    }

    protected void btnDeleteSelectItemGarden_Click(object sender, EventArgs e)
    {
        string[] IDs = hdnFldSelectedValuesGarden2.Value.Trim().Split('|');


        int i = 1;
        foreach (string Item in IDs)
        {
            if (Item.Length > 0)
            {
                DataRow orderRows = dtSelectEnd.Select("TicketId = " + Item).FirstOrDefault();
                orderRows.Delete();
                dtSelectEnd.AcceptChanges();
            }

        }
        hdnFldSelectedValuesGarden2.Value = "";
        BindgridEndGarden(dtSelectEnd);

    }

    protected void btnDeleteSelectItemMead_Click(object sender, EventArgs e)
    {
        string[] IDs = hdnFldSelectedValuesMead2.Value.Trim().Split('|');


        int i = 1;
        foreach (string Item in IDs)
        {
            if (Item.Length > 0)
            {
                DataRow orderRows = dtSelectEnd.Select("TicketId = " + Item).FirstOrDefault();
                orderRows.Delete();
                dtSelectEnd.AcceptChanges();
            }

        }
        hdnFldSelectedValuesMead2.Value = "";
        BindgridEndMead(dtSelectEnd);

    }
    protected void btnDeleteSelectItemCreativeHouse_Click(object sender, EventArgs e)
    {
        string[] IDs = hdnFldSelectedValuesCreativeHouse2.Value.Trim().Split('|');


        int i = 1;
        foreach (string Item in IDs)
        {
            if (Item.Length > 0)
            {
                DataRow orderRows = dtSelectEnd.Select("TicketId = " + Item).FirstOrDefault();
                orderRows.Delete();
                dtSelectEnd.AcceptChanges();
            }

        }
        hdnFldSelectedValuesCreativeHouse2.Value = "";
        BindgridEndCreativeHouse(dtSelectEnd);

    }
    protected void btnCancelItem_Click(object sender, EventArgs e)
    {

        string Xml = "<root>";
        HiddenField hfIsForLessChair = null;
        foreach (GridViewRow item in grdEnd.Rows)
        {
            HiddenField hfTicketId = item.FindControl("hdnFldId2") as HiddenField;
            HiddenField hfCountTicket = item.FindControl("hfCountTicket") as HiddenField;

            CheckBoxList chlist = (item.FindControl("chlist") as CheckBoxList);
            CheckBox chbRetrun = item.FindControl("chbRetrun") as CheckBox;
            TextBox txtcount = item.FindControl("txtcount") as TextBox;//تعداد کنسلی ها در حالت بدون انتخاب صندلی
            hfIsForLessChair = item.FindControl("hfIsForLessChair") as HiddenField;


            Xml += "<item><TicketId>" + hfTicketId.Value + "</TicketId><Return>" + (chbRetrun.Checked ? "1" : "0") + "</Return>";
            //if (bool.Parse(hfIsForLessChair.Value))//بدون انتخاب صندلی
            //{
            Xml += "<ChairCount>" + (bool.Parse(hfIsForLessChair.Value) ? txtcount.Text : hfCountTicket.Value) + "</ChairCount>";

            // }
            if (!bool.Parse(hfIsForLessChair.Value))// انتخاب صندلی
            {
                Xml += "<listChair>";
                for (int i = 0; i < chlist.Items.Count; i++)
                {

                    Xml += "<it><ChairId>" + chlist.Items[i].Value + "</ChairId></it>";



                }

                Xml += "</listChair>";
            }
            Xml += "</item>";

        }
        Xml += "</root>";
        DataRow Dr_Save = Event.InsertRowCancelTicket(new object[] { "Data", Xml, "IsForLessChair", hfIsForLessChair.Value, "CancelDes", txtDescription.Text });

        if (Dr_Save != null)
        {
            divlist.Visible = false;
            drpCategory.Value = null;
            drpSans.Value = null;
            drpBlock.Value = null;
            grvAllCancel.DataSource = null;
            grvAllCancel.DataBind();
            hdnFldSelectedValues.Value = null;
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit('{0}')", Dr_Save.ItemArray[1].ToString()), true);

        }

    }

    protected void btnCancelItemHall_Click(object sender, EventArgs e)
    {

        string Xml = "<root>";
        string XmlForSms = "<root>";
        foreach (GridViewRow item in grdEndHall.Rows)
        {
            HiddenField hfTicketId = item.FindControl("hdnFldIdHall2") as HiddenField;
            HiddenField hfCountTicket = item.FindControl("hfCountTicket") as HiddenField;

            CheckBoxList chlist = (item.FindControl("chlistHall") as CheckBoxList);
            CheckBox chbRetrun = item.FindControl("chbRetrunHall") as CheckBox;



            Xml += "<item><TicketId>" + hfTicketId.Value + "</TicketId><Return>" + (chbRetrun.Checked ? "1" : "0") + "</Return>";
            XmlForSms += "<item><TicketId>" + hfTicketId.Value + "</TicketId>";
            
            Xml += "<listHallSansDate>";
            for (int i = 0; i < chlist.Items.Count; i++)
            {

                Xml += "<it><HallSansDateId>" + chlist.Items[i].Value + "</HallSansDateId></it>";



            }

            Xml += "</listHallSansDate>";

            Xml += "</item>";
            XmlForSms += "</item>";

        }
        Xml += "</root>";
        XmlForSms += "</root>";
        DataRow Dr_Save = Hall.InsertRowCancelTicket(new object[] { "Data", Xml, "CancelDes", txtDescritionHallSport.Text });

        if (Dr_Save != null)
        {
            divlistHall.Visible = false;
            drpHallSans.Value = null;
            grdAllCancelHall.DataSource = null;
            grdAllCancelHall.DataBind();
            hdnFldSelectedValuesHall.Value = null;
            DataTable dt = Hall.CancelTicketHall_GetInfoToSendSmsForAdmin(new object[] { "Data", XmlForSms});
            foreach (DataRow row in dt.Rows)
            {
                if (row["ManagerMobile"].ToString().Length > 0)
                    SendSms(row["TicketId"].ToString(), row["HallName"].ToString(),  Function.ConvertToShamsi(DateTime.Parse(row["StartReserveDate"].ToString())), Function.ConvertToShamsi(DateTime.Parse(row["EndReserveDate"].ToString())), row["SansTime"].ToString(), row["SansDay"].ToString(),row["ManagerMobile"].ToString());

            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit('{0}')", Dr_Save.ItemArray[1].ToString()), true);

        }

    }
    public string getText(string html)
    {
        return Regex.Replace(html, "<(.|\\n)*?>", string.Empty);
    }
    private void SendSms(string Factor,  string HallName,  string StartReserve, string EndReserve, string SansTime, string SansDay, string ManagerMobile)
    {
        try
        {

            DataTable dtDescription = null;
            //if (HallType == "4") //مشاوره
            //    dtDescription = SmsInfo.SelectRowClient(50, false);
           // if (HallType == "1")
                dtDescription = SmsInfo.SelectRowClient(66, false);
            //else if (HallType == "3")
            //{
            //    if (PaymentType == 5)
            //        dtDescription = SmsInfo.SelectRowClient(61, false);
            //    else
            //        dtDescription = SmsInfo.SelectRowClient(62, false);
            //}
            //else if (HallType == "5")//مکان های تفریحی
            //{
            //    dtDescription = SmsInfo.SelectRowClient(63, false);
            //}
            //else if (HallType == "6")//باغ های بانوان
            //{
            //    dtDescription = SmsInfo.SelectRowClient(64, false);
            //}
            //else if (HallType == "7")//میعاد شبانه
            //{
            //    dtDescription = SmsInfo.SelectRowClient(65, false);
            //}

            if (dtDescription.Rows.Count > 0)
            {

                Uri url = new Uri(HttpContext.Current.Request.Url.ToString());
                string MySite = "http://" + url.Authority;
                string SiteName = "";

                if (dtDescription.Rows[0]["MainContent"].ToString().Contains("{1}"))
                {
                    DataTable dtsetting = SiteSetting.SelectRow();
                    SiteName = dtsetting.Rows[0]["SiteName"].ToString();
                }


                DataTable dt = SettingsPost.SelectRow(1);
                DataTable dtSmsSeting = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "SmsSeting" });
                string desc = "";
                //if (HallType != "5" && HallType != "6")
                    desc = dtDescription.Rows[0]["MainContent"].ToString().Replace("{1}", SiteName).Replace("{3}", HallName).Replace("{4}", SansDay).Replace("{5}", SansTime).Replace("{6}", StartReserve + " تا " + EndReserve).Replace("{7}", Factor);
                //else
                  //  desc = dtDescription.Rows[0]["MainContent"].ToString().Replace("{1}", SiteName).Replace("{2}", Name).Replace("{3}", HallName).Replace("{4}", Factor);
                

                if (!string.IsNullOrEmpty(dtSmsSeting.Rows[0]["Description"].ToString()))
                {
                    string[] Array = dtSmsSeting.Rows[0]["Description"].ToString().Split(',');

                    NameValueCollection _NameValueCollection = new NameValueCollection();

                    _NameValueCollection.Add(Array[0], dt.Rows[0]["UserName"].ToString());
                    _NameValueCollection.Add(Array[1], dt.Rows[0]["Password"].ToString());
                    _NameValueCollection.Add(Array[2], dt.Rows[0]["Number"].ToString());
                    _NameValueCollection.Add(Array[3], ManagerMobile);
                    _NameValueCollection.Add(Array[4], getText(desc));

                    WebClient _CLIENT = new WebClient();
                    byte[] response = _CLIENT.UploadValues(dt.Rows[0]["Adress"].ToString(), _NameValueCollection);
                    string result = System.Text.Encoding.UTF8.GetString(response);

                    //------ثبت ارسال در دیتابیس
                    DataRow Dr_Save = Send.InsertRow(null, getText(desc), false, false, dt.Rows[0]["Number"].ToString(), DateTime.Now, -1, new object[] { });
                    if (Dr_Save != null)
                    {
                        if (Convert.ToBoolean(Dr_Save[0]))
                        {
                            int sendId = Convert.ToInt32(Dr_Save[2]);
                            StringBuilder _Sb = new StringBuilder();
                            string UserId = null;
                            if (Session["UserId"] != null)
                                UserId = Session["UserId"].ToString().Split('~')[0];
                            _Sb.Append("<root><item><IdUser>" + UserId + "</IdUser><SmsId>" + result.ToString().Split('\r')[0] + "</SmsId><S>0</S></item></root>");

                            Send.InsertUser(_Sb.ToString(), sendId, 5);
                        }
                    }
                }
                
            }

        }
        catch (Exception ex)
        {
        }
    }


    protected void btnCancelItemHallCounselling_Click(object sender, EventArgs e)
    {

        string Xml = "<root>";
        foreach (GridViewRow item in grdEndHallCounselling.Rows)
        {
            HiddenField hfTicketId = item.FindControl("hdnFldIdHall2") as HiddenField;
            HiddenField hfCountTicket = item.FindControl("hfCountTicket") as HiddenField;

            CheckBoxList chlist = (item.FindControl("chlistHall") as CheckBoxList);
            CheckBox chbRetrun = item.FindControl("chbRetrunHall") as CheckBox;



            Xml += "<item><TicketId>" + hfTicketId.Value + "</TicketId><Return>" + (chbRetrun.Checked ? "1" : "0") + "</Return>";

            Xml += "<listHallSansDate>";
            for (int i = 0; i < chlist.Items.Count; i++)
            {

                Xml += "<it><HallSansDateId>" + chlist.Items[i].Value + "</HallSansDateId></it>";



            }

            Xml += "</listHallSansDate>";

            Xml += "</item>";

        }
        Xml += "</root>";
        DataRow Dr_Save = Hall.InsertRowCancelTicket(new object[] { "Data", Xml, "CancelDes", txtCancelDescriptionCounselling.Text });

        if (Dr_Save != null)
        {
            divlistHallCounselling.Visible = false;
            drpHallCounsellingSans.Value = null;
            grdAllCancelHallCounselling.DataSource = null;
            grdAllCancelHallCounselling.DataBind();
            hdnFldSelectedValuesHallCounselling.Value = null;
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit('{0}')", Dr_Save.ItemArray[1].ToString()), true);

        }

    }

    protected void btnCancelItemPlace_Click(object sender, EventArgs e)
    {

        string Xml = "<root>";
        foreach (GridViewRow item in grdEndPlace.Rows)
        {
            HiddenField hfTicketId = item.FindControl("hdnFldIdPlace2") as HiddenField;
            HiddenField hfCountTicket = item.FindControl("hfCountTicket") as HiddenField;

            CheckBoxList chlist = (item.FindControl("chlistPlace") as CheckBoxList);
            CheckBox chbRetrun = item.FindControl("chbRetrunPlace") as CheckBox;



            Xml += "<item><TicketId>" + hfTicketId.Value + "</TicketId><Return>" + (chbRetrun.Checked ? "1" : "0") + "</Return>";

            Xml += "<listHallSansDate>";
            for (int i = 0; i < chlist.Items.Count; i++)
            {

                Xml += "<it><HallSansDateId>" + chlist.Items[i].Value + "</HallSansDateId></it>";



            }

            Xml += "</listHallSansDate>";

            Xml += "</item>";

        }
        Xml += "</root>";
        DataRow Dr_Save = Hall.InsertRowCancelTicket(new object[] { "Data", Xml, "CancelDes", txtDescriptionPlace.Text });

        if (Dr_Save != null)
        {
            divlistPlace.Visible = false;
            drpPlaceSans.Value = null;
            grdPlace.DataSource = null;
            grdPlace.DataBind();
            hdnFldSelectedValuesPlace.Value = null;
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit('{0}')", Dr_Save.ItemArray[1].ToString()), true);

        }

    }

    protected void btnCancelItemGarden_Click(object sender, EventArgs e)
    {

        string Xml = "<root>";
        foreach (GridViewRow item in grdEndGarden.Rows)
        {
            HiddenField hfTicketId = item.FindControl("hdnFldIdGarden2") as HiddenField;
            HiddenField hfCountTicket = item.FindControl("hfCountTicket") as HiddenField;

            CheckBoxList chlist = (item.FindControl("chlistGarden") as CheckBoxList);
            CheckBox chbRetrun = item.FindControl("chbRetrunGarden") as CheckBox;



            Xml += "<item><TicketId>" + hfTicketId.Value + "</TicketId><Return>" + (chbRetrun.Checked ? "1" : "0") + "</Return>";

            Xml += "<listHallSansDate>";
            for (int i = 0; i < chlist.Items.Count; i++)
            {

                Xml += "<it><HallSansDateId>" + chlist.Items[i].Value + "</HallSansDateId></it>";



            }

            Xml += "</listHallSansDate>";

            Xml += "</item>";

        }
        Xml += "</root>";
        DataRow Dr_Save = Hall.InsertRowCancelTicket(new object[] { "Data", Xml, "CancelDes", txtDescriptionGarden.Text });

        if (Dr_Save != null)
        {
            divlistGarden.Visible = false;
            drpGardenSans.Value = null;
            grdGarden.DataSource = null;
            grdGarden.DataBind();
            hdnFldSelectedValuesGarden.Value = null;
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit('{0}')", Dr_Save.ItemArray[1].ToString()), true);

        }

    }
    protected void btnCancelItemMead_Click(object sender, EventArgs e)
    {

        string Xml = "<root>";
        foreach (GridViewRow item in grdEndMead.Rows)
        {
            HiddenField hfTicketId = item.FindControl("hdnFldIdMead2") as HiddenField;
            HiddenField hfCountTicket = item.FindControl("hfCountTicket") as HiddenField;

            CheckBoxList chlist = (item.FindControl("chlistMead") as CheckBoxList);
            CheckBox chbRetrun = item.FindControl("chbRetrunMead") as CheckBox;



            Xml += "<item><TicketId>" + hfTicketId.Value + "</TicketId><Return>" + (chbRetrun.Checked ? "1" : "0") + "</Return>";

            Xml += "<listHallSansDate>";
            for (int i = 0; i < chlist.Items.Count; i++)
            {

                Xml += "<it><HallSansDateId>" + chlist.Items[i].Value + "</HallSansDateId></it>";



            }

            Xml += "</listHallSansDate>";

            Xml += "</item>";

        }
        Xml += "</root>";
        DataRow Dr_Save = Hall.InsertRowCancelTicket(new object[] { "Data", Xml, "CancelDes", txtDescriptionMead.Text });

        if (Dr_Save != null)
        {
            divlistMead.Visible = false;
            drpMeadSans.Value = null;
            grdMead.DataSource = null;
            grdMead.DataBind();
            hdnFldSelectedValuesMead.Value = null;
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit('{0}')", Dr_Save.ItemArray[1].ToString()), true);

        }

    }
    protected void btnCancelItemCreativeHouse_Click(object sender, EventArgs e)
    {

        string Xml = "<root>";
        foreach (GridViewRow item in grdEndCreativeHouse.Rows)
        {
            HiddenField hfTicketId = item.FindControl("hdnFldIdCreativeHouse2") as HiddenField;
            HiddenField hfCountTicket = item.FindControl("hfCountTicket") as HiddenField;

            CheckBoxList chlist = (item.FindControl("chlistCreativeHouse") as CheckBoxList);
            CheckBox chbRetrun = item.FindControl("chbRetrunCreativeHouse") as CheckBox;



            Xml += "<item><TicketId>" + hfTicketId.Value + "</TicketId><Return>" + (chbRetrun.Checked ? "1" : "0") + "</Return>";

            Xml += "<listHallSansDate>";
            for (int i = 0; i < chlist.Items.Count; i++)
            {

                Xml += "<it><HallSansDateId>" + chlist.Items[i].Value + "</HallSansDateId></it>";



            }

            Xml += "</listHallSansDate>";

            Xml += "</item>";

        }
        Xml += "</root>";
        DataRow Dr_Save = Hall.InsertRowCancelTicket(new object[] { "Data", Xml, "CancelDes", txtDescriptionCreativeHouse.Text });

        if (Dr_Save != null)
        {
            divlistCreativeHouse.Visible = false;
            drpCreativeHouseSans.Value = null;
            grdCreativeHouse.DataSource = null;
            grdCreativeHouse.DataBind();
            hdnFldSelectedValuesCreativeHouse.Value = null;
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit('{0}')", Dr_Save.ItemArray[1].ToString()), true);

        }

    }

    protected void chlist_SelectedIndexChanged(object sender, EventArgs e)
    {
        //GridViewRow row = ((GridViewRow)((CheckBoxList)sender).NamingContainer);
        //int index = row.RowIndex;
        //CheckBoxList cb1 = (CheckBoxList)grvAllCancel.Rows[index].FindControl("chlist");
        //CheckBox chSelect= (CheckBox)grvAllCancel.Rows[index].FindControl("chbDelete");
        //if (chSelect.Checked)
        //{
        //    string[] str = chairlist.Split('|');
        //    for (int i = 0; i < cb1.Items.Count; i++)
        //    {
        //        if (!cb1.Items[i].Selected)
        //        {
        //            str = str.Where(w => w != cb1.Items[i].Value).ToArray();

        //        }
        //    }
        //    chairlist = String.Join("|", str, 0, str.Length);
        //}
        //else
        //{
        //    string[] str = chairlist.Split('|');
        //    for (int i = 0; i < cb1.Items.Count; i++)
        //    {

        //            str = str.Where(w => w != cb1.Items[i].Value).ToArray();


        //    }
        //    chairlist = String.Join("|", str, 0, str.Length);


        //}
        //string checkboxstatus;
        //if (cb1.se == true)
        //    checkboxstatus = "YES";
        //else if (cb1.Checked == false)
        //    checkboxstatus = "NO";
    }



    protected void chbSelectAllCheckbox_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox ChkBoxHeader = (CheckBox)grvAllCancel.HeaderRow.FindControl("chbSelectAllCheckbox");

        foreach (GridViewRow row in grvAllCancel.Rows)
        {
            CheckBoxList ChkBoxRows = (CheckBoxList)row.FindControl("chlist");

            for (int i = 0; i < ChkBoxRows.Items.Count; i++)
            {

                if (ChkBoxHeader.Checked)
                    ChkBoxRows.Items[i].Selected = true;
                else
                    ChkBoxRows.Items[i].Selected = false;

            }

        }
    }
    //protected void rbSelectType_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    if (rbSelectType.Items[0].Selected)
    //    {
    //        pnlAllCancelEvent.Visible = true;
    //        pnlCancelHallSport.Visible = false;

    //    }

    //    else
    //    {
    //        pnlCancelHallSport.Visible = true;
    //        pnlAllCancelEvent.Visible = false;

    //    }

    //}


    protected void grdAllCancelHall_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState == DataControlRowState.Normal || e.Row.RowState == DataControlRowState.Alternate))
        {
            CheckBox chkBxSelect = (CheckBox)e.Row.Cells[0].FindControl("chbDelete");
            CheckBox chkBxHeader = (CheckBox)this.grdAllCancelHall.HeaderRow.FindControl("chbSelectAll");
            HiddenField hdnFldId = (HiddenField)e.Row.Cells[0].FindControl("hdnFldId");
            chkBxSelect.Attributes["onclick"] = string.Format("javascript:ChildClickHall(this,document.getElementById('{0}'),'{1}');", chkBxHeader.ClientID, hdnFldId.Value.Trim());


            HiddenField hfChairId = (e.Row.FindControl("hfChairId") as HiddenField);
            CheckBoxList chlist = (e.Row.FindControl("Daylist") as CheckBoxList);
            string[] list = hfChairId.Value.ToString().Split(',');
            if (list.Length >= 1)
            {
                List<Chair> listchair = new List<Chair>();
                for (int i = 0; i < list.Length; i++)
                {
                    ListItem Item = new ListItem();
                    string[] result = list[i].Split('~');
                    Item.Text = result[2] + "   " + result[0];
                    Item.Value = result[1];

                    //chairlist+= result[1] + "|";
                    chlist.Items.Add(Item);
                    //chlist.Items[i].Selected = true;
                }
            }

        }

    }
    protected void grdAllCancelHallCounselling_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState == DataControlRowState.Normal || e.Row.RowState == DataControlRowState.Alternate))
        {
            CheckBox chkBxSelect = (CheckBox)e.Row.Cells[0].FindControl("chbDelete");
            CheckBox chkBxHeader = (CheckBox)this.grdAllCancelHallCounselling.HeaderRow.FindControl("chbSelectAll");
            HiddenField hdnFldId = (HiddenField)e.Row.Cells[0].FindControl("hdnFldId");
            chkBxSelect.Attributes["onclick"] = string.Format("javascript:ChildClickHallCounselling(this,document.getElementById('{0}'),'{1}');", chkBxHeader.ClientID, hdnFldId.Value.Trim());


            HiddenField hfChairId = (e.Row.FindControl("hfChairId") as HiddenField);
            CheckBoxList chlist = (e.Row.FindControl("Daylist") as CheckBoxList);
            string[] list = hfChairId.Value.ToString().Split(',');
            if (list.Length >= 1)
            {
                List<Chair> listchair = new List<Chair>();
                for (int i = 0; i < list.Length; i++)
                {
                    ListItem Item = new ListItem();
                    string[] result = list[i].Split('~');
                    Item.Text = result[0];
                    Item.Value = result[1];

                    //chairlist+= result[1] + "|";
                    chlist.Items.Add(Item);
                    //chlist.Items[i].Selected = true;
                }
            }

        }

    }




    protected void btnSelectChair_Click(object sender, EventArgs e)
    {
        if (hdnFldSelectedValues.Value.Length > 0)
        {
            string[] IDs = hdnFldSelectedValues.Value.Trim().Split('|');
            //dtSelectEnd = dtSelectInfo.Clone();
            //int i = 1;
            //foreach (string Item in IDs)
            //{
            //    if (Item.Length > 0)
            //    {
            //        DataRow[] orderRows = dtSelectInfo.Select("TicketId = " + Item);

            //        foreach (DataRow dr in orderRows)
            //        {
            //            dr.BeginEdit();
            //            dr["RowNumber"] = i;
            //            //.....
            //            dr.EndEdit();

            //            dtSelectEnd.ImportRow(dr);
            //        }
            //        i++;
            //    }

            //}
            //// if (dtSelectEnd.Rows.Count > 0)
            ////{
            //HiddenField hfIsForLessChair = new HiddenField();
            //for (int index = 0; index <= grvAllCancel.Rows.Count - 1; index++)
            //{
            //    GridViewRow row = grvAllCancel.Rows[index];
            //    CheckBoxList chlist = (grvAllCancel.Rows[index].FindControl("chlist") as CheckBoxList);
            //    CheckBox chSelect = (CheckBox)grvAllCancel.Rows[index].FindControl("chbDelete");
            //    Label ChairCount = (Label)grvAllCancel.Rows[index].FindControl("ChairCount");
            //    hfIsForLessChair = (HiddenField)grvAllCancel.Rows[index].FindControl("hfIsForLessChair");
            //    Label lblTicketId = (Label)grvAllCancel.Rows[index].FindControl("lblTicketId");

            //    if (chSelect.Checked)
            //    {
            //        if (!bool.Parse(hfIsForLessChair.Value))
            //            for (int k = 0; k < chlist.Items.Count; k++)
            //            {
            //                //    string[] c = dtSelectEnd.Rows[k]["AllTimesanse"].ToString().Split(',');
            //                //string[] select = c[1].Split('~');
            //                if (chlist.Items[k].Selected && (!chairlist.Contains(chlist.Items[k].Value)))
            //                {
            //                    chairlist += lblTicketId.Text + "," + chlist.Items[k].Value + "|";

            //                }
            //            }
            //        else
            //            chairlist += lblTicketId.Text + "," + ChairCount.Text + "|";

            //    }

            //}
            //if (chairlist.Length > 0 || (bool.Parse(hfIsForLessChair.Value)))
            //{
            //    if (chairlist.Length > 0)
            //    {
            //        string[] chList = chairlist.Split('|');
            //        int countchair = chList.Length - 1;
            //        int Countch = 0;
            //        foreach (DataRow row in dtSelectEnd.Rows)
            //        {
            //            for (int index = 0; index < chList.Length; index++)
            //            {
            //                if (chList[index].Split(',')[0] == row["TicketId"].ToString())
            //                {
            //                    if (bool.Parse(hfIsForLessChair.Value))//بدون انتخاب صندلی
            //                        Countch = Int32.Parse(chList[index].Split(',')[1]);
            //                    else
            //                        Countch++;
            //                }

            //            }
            //            row["ChairCount"] = Countch;
            //            Countch = 0;
            //            // var results = Array.FindAll(chList, s => s.Equals(row["TicketId"].ToString()));
            //            //TextBox1.Text = row["ImagePath"].ToString();
            //        }
            //    }
            //    //else
            //    //    row["ChairCount"] = ChairCount.te;
            //    BindgridEnd(dtSelectEnd);
            //    divlist.Visible = true;
            //    hdnFldSelectedValues3.Value = hdnFldSelectedValues2.Value = null;
            //}
            //else
            //    // ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  هیچ صندلی برای کنسل شدن انتخاب نشده است ."), true);
            //    ScriptManager.RegisterStartupScript(this, GetType(), "YourUniqueScriptKey", "alert('This pops up');", true);
        }
        else
            // ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  هیچ صندلی برای کنسل شدن انتخاب نشده است ."), true);
            ScriptManager.RegisterStartupScript(this, GetType(), "YourUniqueScriptKey", "alert('This pops up');", true);
    }
}