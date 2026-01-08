using DevExpress.Web;
using Portal;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Concert_CancelTicketManagment : System.Web.UI.Page
{
    private static int pageindex = 0;
    private static DataTable dt = null;
    public static DataRow[] dtDateFormat = null;
    public static DataTable DateFormat = null;
    public void ChecKUser()
    {
        if (Session["Admin"] == null)
        {
            Response.Redirect("~/Admin/Login.aspx",true);
          
        }
    }
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ChecKUser();
        this.MasterPageFile = "../"+Session["Theme"].ToString();
    }
    protected void Page_Load(object sender, EventArgs e)
    {
       ScriptManager sm = ScriptManager.GetCurrent(this.Page);
        sm.RegisterAsyncPostBackControl(btnRefresh);
       
        if (!IsPostBack)
        {
            Panel1.GroupingText = Resources.Resource.CancelTicketPageTitle;
            pnlSearch.GroupingText = Resources.Resource.Search;
            DateFormat = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "DateFormat" });
            dtDateFormat = DateFormat.Select("Value1=True");
            if (dtDateFormat[0]["Value"].ToString() == "1") //شمسی
            {
                StartDate.CalendarType = Heidarpour.WebControlUI.CalendarType.Persian;
                
            }

            else
            {
                StartDate.CalendarType = Heidarpour.WebControlUI.CalendarType.Gregorian;
                
            }
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 101))
                    Response.Redirect("../NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 101);
                    ViewState.Add("Permission", dtpermisson);
                    btnAdd.Visible = Check(3);
                  
                }
            }

            //DataTable dt = Portal.Pages.SelectEnableStatus(101, 110, true);
          ///  bool EnableForAdmin = (bool)(dt.Rows.Count == 0 ? false : dt.Rows[0][0]);

            bool EnableForAdmin = (bool)Portal.Pages.SelectEnableStatus(101, 110, true).Rows[0][0];
            rbSelectType.Items[0].Enabled = Check(110);
            if (rbSelectType.Items[0].Enabled)
            {
                Bindgrid();
                BindDrp();
                rbSelectType.ClearSelection();
                rbSelectType.Items[0].Selected = true;
                pnlHallSport.Visible = false;
                pnlEvent.Visible = true;
                pnlCreativeHouse.Visible = false;
                rbSelectType.Items[0].Selected = true;
                rbSelectType.SelectedValue = "0";
            }
            else
           rbSelectType.Items[0].Attributes.Add("title", "این امکان برای شما فعال نمی باشد");

            dt = Portal.Pages.SelectEnableStatus(101, 111, true);
            EnableForAdmin = (bool)(dt.Rows.Count == 0 ? false : dt.Rows[0][0]);
            rbSelectType.Items[1].Enabled = Check(111, EnableForAdmin);
            if (rbSelectType.Items[1].Enabled)
            {

                if (!rbSelectType.Items[0].Enabled)
                {
                    rbSelectType.ClearSelection();
                    rbSelectType.Items[1].Selected = true;
                    BindgridHall();
                    BindDrpHall();
                    pnlHallSport.Visible = true;
                    pnlEvent.Visible = false;
                    pnlCreativeHouse.Visible = false;
                    rbSelectType.Items[1].Selected = true;
                    rbSelectType.SelectedValue = "1";
                }


            }
            else
            rbSelectType.Items[1].Attributes.Add("title", "این امکان برای شما فعال نمی باشد");

            dt = Portal.Pages.SelectEnableStatus(101, 121, true);
            EnableForAdmin = (bool)(dt.Rows.Count == 0 ? false : dt.Rows[0][0]);
            rbSelectType.Items[2].Enabled = Check(121, EnableForAdmin);
            if (rbSelectType.Items[2].Enabled)
            {

                if (!rbSelectType.Items[0].Enabled)
                {
                    pnlHallSportCounselling.Visible = true;
                    pnlHallSport.Visible = false;
                    pnlEvent.Visible = false;
                    pnlPlace.Visible = false;
                    pnlGarden.Visible = false;
                    pnlCreativeHouse.Visible = false;
                    BindDrpHallConselling();
                    BindgridHallCounselling();
                    rbSelectType.ClearSelection();
                    rbSelectType.Items[2].Selected = true;
                    rbSelectType.SelectedValue = "2";
                }
                


            }
            else
                rbSelectType.Items[2].Attributes.Add("title", "این امکان برای شما فعال نمی باشد");


            dt = Portal.Pages.SelectEnableStatus(101, 125, true);
            EnableForAdmin = (bool)(dt.Rows.Count == 0 ? false : dt.Rows[0][0]);
            rbSelectType.Items[3].Enabled = Check(125, EnableForAdmin);
            if (rbSelectType.Items[3].Enabled)
            {

                if (!rbSelectType.Items[0].Enabled)
                {
                    rbSelectType.Items[3].Selected = true;
                    BindgridHall();
                    BindDrpHall();
                    pnlHallSport.Visible = true;
                    pnlEvent.Visible = false;
                    pnlGarden.Visible = false;
                    pnlHallSportCounselling.Visible = false;
                    pnlPlace.Visible = false;
                    pnlCreativeHouse.Visible = false;
                    rbSelectType.ClearSelection();
                    rbSelectType.Items[3].Selected = true;
                    rbSelectType.SelectedValue = "3";
                }



            }
            else
                rbSelectType.Items[3].Attributes.Add("title", "این امکان برای شما فعال نمی باشد");

            dt = Portal.Pages.SelectEnableStatus(101, 138, true);
            EnableForAdmin = (bool)(dt.Rows.Count == 0 ? false : dt.Rows[0][0]);
            rbSelectType.Items[4].Enabled = Check(138, EnableForAdmin);
            if (rbSelectType.Items[4].Enabled)
            {

                if (!rbSelectType.Items[0].Enabled)
                {
                    rbSelectType.Items[4].Selected = true;
                    BindgridPlace();
                    BindDrpPlace();
                    pnlHallSport.Visible = false;
                    pnlEvent.Visible = false;
                    pnlHallSportCounselling.Visible = false;
                    pnlPlace.Visible = true;
                    pnlGarden.Visible = false;
                    pnlCreativeHouse.Visible = false;
                    rbSelectType.ClearSelection();
                    rbSelectType.SelectedValue = "4";
                }



            }
            else
                rbSelectType.Items[4].Attributes.Add("title", "این امکان برای شما فعال نمی باشد");

            dt = Portal.Pages.SelectEnableStatus(101, 142, true);
            EnableForAdmin = (bool)(dt.Rows.Count == 0 ? false : dt.Rows[0][0]);
            rbSelectType.Items[5].Enabled = Check(142, EnableForAdmin);
            if (rbSelectType.Items[5].Enabled)
            {

                if (!rbSelectType.Items[0].Enabled)
                {
                    rbSelectType.Items[5].Selected = true;
                    BindgridGarden();
                    BindDrpGarden();
                    pnlHallSport.Visible = false;
                    pnlEvent.Visible = false;
                    pnlHallSportCounselling.Visible = false;
                    pnlPlace.Visible = false;
                    pnlCreativeHouse.Visible = false;
                    pnlGarden.Visible = true;
                    rbSelectType.ClearSelection();
                    rbSelectType.SelectedValue = "5";
                }



            }
            else
                rbSelectType.Items[5].Attributes.Add("title", "این امکان برای شما فعال نمی باشد");

            dt = Portal.Pages.SelectEnableStatus(101, 150, true);
            EnableForAdmin = (bool)(dt.Rows.Count == 0 ? false : dt.Rows[0][0]);
            rbSelectType.Items[6].Enabled = Check(150, EnableForAdmin);
            if (rbSelectType.Items[6].Enabled)
            {

                if (!rbSelectType.Items[0].Enabled)
                {
                    rbSelectType.Items[6].Selected = true;
                    BindgridMead();
                    BindDrpMead();
                    pnlHallSport.Visible = false;
                    pnlEvent.Visible = false;
                    pnlHallSportCounselling.Visible = false;
                    pnlPlace.Visible = false;
                    pnlGarden.Visible = false;
                    pnlCreativeHouse.Visible = false;
                    pnlMead.Visible = true;
                    rbSelectType.ClearSelection();
                    rbSelectType.SelectedValue = "6";
                }



            }
            else
                rbSelectType.Items[6].Attributes.Add("title", "این امکان برای شما فعال نمی باشد");


            dt = Portal.Pages.SelectEnableStatus(101, 155, true);
            EnableForAdmin = (bool)(dt.Rows.Count == 0 ? false : dt.Rows[0][0]);
            rbSelectType.Items[7].Enabled = Check(155, EnableForAdmin);
            if (rbSelectType.Items[7].Enabled)
            {

                if (!rbSelectType.Items[0].Enabled)
                {
                    rbSelectType.Items[7].Selected = true;
                    BindgridCreativeHouse();
                    BindDrpCreativeHouse();
                    pnlHallSport.Visible = false;
                    pnlEvent.Visible = false;
                    pnlHallSportCounselling.Visible = false;
                    pnlPlace.Visible = false;
                    pnlGarden.Visible = false;
                    pnlMead.Visible = false;
                    pnlCreativeHouse.Visible = true;
                    rbSelectType.ClearSelection();
                    rbSelectType.SelectedValue = "7";
                }



            }
            else
                rbSelectType.Items[7].Attributes.Add("title", "این امکان برای شما فعال نمی باشد");

            if (rbSelectType.SelectedValue == "0")
            {
                Bindgrid();
                BindDrp();
            }
            else if (rbSelectType.SelectedValue == "1")
            {
                BindgridHall();
                BindDrpHall();
            }
            else if (rbSelectType.SelectedValue == "2")
            {
                BindgridHallCounselling();
                BindDrpHallConselling();
            }
            else if (rbSelectType.SelectedValue == "4")
            {
                BindgridPlace();
                pnlPlace.GroupingText = "بلیت های کنسل شده برای مکان های تفریحی";
                
            }
            else if (rbSelectType.SelectedValue == "5")
            {
                BindgridGarden();
                BindDrpGarden();
                pnlGarden.GroupingText = "بلیت های کنسل شده برای باغ های بانوان";
                
            }
            else if (rbSelectType.SelectedValue == "6")
            {
                BindgridMead();
                BindDrpMead();
                pnlMead.GroupingText = "بلیت های کنسل شده برای میعادهای شبانه";

            }
            else if (rbSelectType.SelectedValue == "7")
            {
                BindgridCreativeHouse();
                BindDrpCreativeHouse();
                pnlCreativeHouse.GroupingText = "بلیت های کنسل شده برای خانه خلاقیت";

            }

        }



    }

    protected void grvCancelTicket_RowDataBound(object sender, GridViewRowEventArgs e)
    {

         if (e.Row.RowType == DataControlRowType.Header)
        {
            e.Row.Cells[0].Text = Resources.Resource.Factor;
            e.Row.Cells[1].Text = Resources.Resource.EventTilte;
            e.Row.Cells[2].Text = Resources.Resource.SansTitle;
            e.Row.Cells[3].Text = Resources.Resource.BlockTitle;
            e.Row.Cells[4].Text = Resources.Resource.PaymentMethod;
            e.Row.Cells[5].Text = Resources.Resource.Price;
            e.Row.Cells[6].Text = Resources.Resource.TrackingCode;
            e.Row.Cells[7].Text = Resources.Resource.Refund;
            e.Row.Cells[8].Text = Resources.Resource.Name;
            e.Row.Cells[9].Text = Resources.Resource.Mobile;
            e.Row.Cells[10].Text = Resources.Resource.Date;
            e.Row.Cells[11].Text = Resources.Resource.Time;
            e.Row.Cells[12].Text = Resources.Resource.Description;
        }
        else if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label lblSecret = ((Label)e.Row.FindControl("lblCancelDate"));
            string []date = lblSecret.Text.Split('/');
            string d = date[2] + "/" + date[1] + "/" + date[0];
            lblSecret.Text = d;
        }
    }
    protected void drpCategory_SelectedIndexChanged(object sender, EventArgs e)
    {

        if (drpCategory.Value!=null)
        BindDrpSans(Int32.Parse(drpCategory.Value.ToString()));
       pnlSearch.Style.Add("display", "visible");
    }
    protected void drpCategoryHall_SelectedIndexChanged(object sender, EventArgs e)
    {

        if (drpCategoryHall.Value != null)
             BindDrpHallSport(Int32.Parse(drpCategoryHall.Value.ToString()));
        pnlSearchHall.Style.Add("display", "visible");
    }
    protected void drpCategoryHallCounselling_SelectedIndexChanged(object sender, EventArgs e)
    {

        if (drpCategoryHallCounselling.Value != null)
            BindDrpSansHallCounselling(Int32.Parse(drpCategoryHallCounselling.Value.ToString()));
        pnlSearchHallCounselling.Style.Add("display", "visible");
    }


    protected void drpCategoryPlace_SelectedIndexChanged(object sender, EventArgs e)
    {

       // if (drpCategoryPlace.Value != null)
          // bindd(Int32.Parse(drpCategoryHall.Value.ToString()));
        pnlSearchPlace.Style.Add("display", "visible");
    }
    protected void drpCategoryGarden_SelectedIndexChanged(object sender, EventArgs e)
    {

        // if (drpCategoryPlace.Value != null)
        // bindd(Int32.Parse(drpCategoryHall.Value.ToString()));
        pnlSearchGarden.Style.Add("display", "visible");
    }
    protected void drpCategoryMead_SelectedIndexChanged(object sender, EventArgs e)
    {

        // if (drpCategoryPlace.Value != null)
        // bindd(Int32.Parse(drpCategoryHall.Value.ToString()));
        pnlSearchMead.Style.Add("display", "visible");
    }

    protected void drpHallSport_SelectedIndexChanged(object sender, EventArgs e)
    {

        if (drpHallSport.Value != null)
            BindDrpHallSans(Int32.Parse(drpHallSport.Value.ToString()));
            pnlSearchHall.Style.Add("display", "visible");
    }
    protected void drpHallSportCounselling_SelectedIndexChanged(object sender, EventArgs e)
    {

        if (drpHallSportCounselling.Value != null)
            BindDrpHallSansCounselling(Int32.Parse(drpHallSportCounselling.Value.ToString()));
        pnlSearchHallCounselling.Style.Add("display", "visible");
    }
    protected void drpHallSansCounseling_SelectedIndexChanged(object sender, EventArgs e)
    {

        if (drpHallSansCounseling.Value != null)
            BindDrpHallSportCounselling(Int32.Parse(drpHallSansCounseling.Value.ToString()));
        pnlSearchHallCounselling.Style.Add("display", "visible");
    }

    protected void drpCreativeHouse_SelectedIndexChanged(object sender, EventArgs e)
    {

        pnlSearchCreativeHouse.Style.Add("display", "visible");
    }


    protected void drpSans_SelectedIndexChanged(object sender, EventArgs e)
    {

        if (drpSans.Value != null)
        BindDrpBlock(Int32.Parse(drpSans.Value.ToString()));
       pnlSearch.Style.Add("display", "visible");
    }
    
    private void BindDrp()
    {
        DataTable Dt_Category = Event.SelectAll_custom(null,null);
        drpCategory.DataSource = Dt_Category;
        drpCategory.TextField = "EventName";
        drpCategory.ValueField = "EventId";
        drpCategory.DataBind();
        drpCategory.Items.Insert(0, new ListEditItem(Resources.Resource.Select, null));
        drpCategory.Items.Insert(1, new ListEditItem(Resources.Resource.All, -1));

    }
    private void BindDrpHall()
    {
        DataTable Dt_Category = Hall.SelectAll_Hall(Int32.Parse(Session["Admin"].ToString()),Int32.Parse (rbSelectType.SelectedValue));
        drpCategoryHall.DataSource = Dt_Category;
        drpCategoryHall.TextField = "Name";
        drpCategoryHall.ValueField = "HallId";
        drpCategoryHall.DataBind();
        drpCategoryHall.Items.Insert(0, new ListEditItem(Resources.Resource.Select, null));
       
    }
    private void BindDrpPlace()
    {
        DataTable Dt_Category = Hall.SelectAll_Hall(Int32.Parse(Session["Admin"].ToString()),5 );
        drpCategoryPlace.DataSource = Dt_Category;
        drpCategoryPlace.TextField = "Name";
        drpCategoryPlace.ValueField = "HallId";
        drpCategoryPlace.DataBind();
        drpCategoryPlace.Items.Insert(0, new ListEditItem(Resources.Resource.Select, null));

    }
    private void BindDrpGarden()
    {
        DataTable Dt_Category = Hall.SelectAll_Hall(Int32.Parse(Session["Admin"].ToString()), 6);
        drpCategoryGarden.DataSource = Dt_Category;
        drpCategoryGarden.TextField = "Name";
        drpCategoryGarden.ValueField = "HallId";
        drpCategoryGarden.DataBind();
        drpCategoryGarden.Items.Insert(0, new ListEditItem(Resources.Resource.Select, null));

    }
    private void BindDrpMead()
    {
        DataTable Dt_Category = Hall.SelectAll_Hall(Int32.Parse(Session["Admin"].ToString()), 7);
        drpCategoryMead.DataSource = Dt_Category;
        drpCategoryMead.TextField = "Name";
        drpCategoryMead.ValueField = "HallId";
        drpCategoryMead.DataBind();
        drpCategoryMead.Items.Insert(0, new ListEditItem(Resources.Resource.Select, null));

    }
    private void BindDrpCreativeHouse()
    {
        DataTable Dt_Category = Hall.SelectAll_Hall(Int32.Parse(Session["Admin"].ToString()), 8);
        drpCreativeHouse.DataSource = Dt_Category;
        drpCreativeHouse.TextField = "Name";
        drpCreativeHouse.ValueField = "HallId";
        drpCreativeHouse.DataBind();
        drpCreativeHouse.Items.Insert(0, new ListEditItem(Resources.Resource.Select, null));

    }
    private void BindDrpHallConselling()
    {
        DataTable Dt_Category = Hall.SelectAll_HallCounselingCenter(Int32.Parse(Session["Admin"].ToString()),0);
        drpCategoryHallCounselling.DataSource = Dt_Category;
        drpCategoryHallCounselling.TextField = "Name";
        drpCategoryHallCounselling.ValueField = "HallId";
        drpCategoryHallCounselling.DataBind();
        drpCategoryHallCounselling.Items.Insert(0, new ListEditItem(Resources.Resource.Select, null));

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
    private void BindDrpHallSans(Int32 HallSportId)
    {
        DataTable Dt_sans = Hall.HallSans_SelectByHallId(new object[] {"HallSportId", HallSportId });
        drpHallSans.DataSource = Dt_sans;
        drpHallSans.TextField = "SansName";
        drpHallSans.ValueField = "HallSansId";
        drpHallSans.DataBind();
        drpHallSans.Items.Insert(0, new ListEditItem(Resources.Resource.Select, null));
        drpHallSans.Items.Insert(1, new ListEditItem(Resources.Resource.All, -1));

    }
    private void BindDrpHallSansCounselling(Int32 HallSportId)
    {
        DataTable Dt_sans = Hall.HallSans_SelectByHallId(new object[] { "HallSportId", HallSportId });
        drpHallSansTimeCounseling.DataSource = Dt_sans;
        drpHallSansTimeCounseling.TextField = "SansName";
        drpHallSansTimeCounseling.ValueField = "HallSansId";
        drpHallSansTimeCounseling.DataBind();
        drpHallSansTimeCounseling.Items.Insert(0, new ListEditItem(Resources.Resource.Select, null));
        drpHallSansTimeCounseling.Items.Insert(1, new ListEditItem(Resources.Resource.All, -1));

    }
    private void BindDrpHallSport(Int32 HallId)
    {
        DataTable Dt_sansSport = Hall.GetHallSports(HallId);
        drpHallSport.DataSource = Dt_sansSport;
        drpHallSport.TextField = "HallSportTitle";
        drpHallSport.ValueField = "HallSportId";
        drpHallSport.DataBind();
        drpHallSport.Items.Insert(0, new ListEditItem(Resources.Resource.Select, null));
        

    }
    private void BindDrpHallSportCounselling(Int32 HallId)
    {
        DataTable Dt_sansSport = Hall.GetHallSports(HallId);
        drpHallSportCounselling.DataSource = Dt_sansSport;
        drpHallSportCounselling.TextField = "HallSportTitle";
        drpHallSportCounselling.ValueField = "HallSportId";
        drpHallSportCounselling.DataBind();
        drpHallSportCounselling.Items.Insert(0, new ListEditItem(Resources.Resource.Select, null));


    }
    private void BindDrpSansHallCounselling(Int32 HallId)
    {
        DataTable Dt_sansSport = Hall.SelectAll_HallCounselingCenter(Int32.Parse(Session["Admin"].ToString()), HallId);
        drpHallSansCounseling.DataSource = Dt_sansSport;
        drpHallSansCounseling.TextField = "Name";
        drpHallSansCounseling.ValueField = "HallId";
        drpHallSansCounseling.DataBind();
        drpHallSansCounseling.Items.Insert(0, new ListEditItem(Resources.Resource.Select, null));


    }
   

    //private void BindDrpHallSansCounselling()/////////////////////////////////
    //{
    //Hall.SelectAll_HallCounselingCenter(HallId);
    //    DataTable Dt_sansSport = Hall.SelectAll_HallCounselingCenter(Int32.Parse(Session["Admin"].ToString()),Function.GetIntegerValue(drpCategoryHallCounselling.Value));
    //    drpHallSportCounselling.DataSource = Dt_sansSport;
    //    drpHallSportCounselling.TextField = "Name";
    //    drpHallSportCounselling.ValueField = "HallId";
    //    drpHallSportCounselling.DataBind();
    //    drpHallSportCounselling.Items.Insert(0, new ListEditItem("انتخاب کنید", null));


    //}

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
    
    protected bool Check(int ButtonId, bool CheckForSysAdmin=true)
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
    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        if (rbSelectType.Items[0].Selected)
        {
            txtFactor.Text = "";
            StartDate.Text = "";
            drpCategory.Value = null;
            drpSans.Value = null;
            drpBlock.Value = null;
            rbRetrun.Items[0].Selected = rbRetrun.Items[1].Selected = false;
            Bindgrid();
        }
       
        else if (rbSelectType.Items[1].Selected || rbSelectType.Items[3].Selected)
        {
            txtFactorHall.Text = "";
            StartDateHall.Text = "";
            drpCategoryHall.Value = null;
            drpHallSans.Value = null;
            drpHallSport.Value = null;
            rbRetrunHall.Items[0].Selected = rbRetrunHall.Items[1].Selected = false;
            BindgridHall();

        }
        else if(rbSelectType.Items[2].Selected )
        {
            txtFactorHallCounselling.Text = "";
            StartDateHallCounselling.Text = "";
            drpCategoryHallCounselling.Value = null;
            drpHallSansCounseling.Value = null;
            drpHallSportCounselling.Value = null;
            BindgridHallCounselling();

        }

        else if (rbSelectType.Items[4].Selected)
        {
            txtPlaceFactor.Text = "";
            StartDatePlace.Text = "";
            drpCategoryPlace.Value = null;
            BindgridPlace();

        }
        else if (rbSelectType.Items[5].Selected)
        {
            txtGarden.Text = "";
            StartDateGarden.Text = "";
            drpCategoryGarden.Value = null;
            BindgridGarden();

        }
        else if (rbSelectType.Items[6].Selected)
        {
            txtMeadFactor.Text = "";
            StartDateMead.Text = "";
            drpCategoryMead.Value = null;
            BindgridMead();

        }
        else if (rbSelectType.Items[7].Selected)
        {
            txtCreativeHouseFactor.Text = "";
            StartDateCreativeHouse.Text = "";
            drpCreativeHouse.Value = null;
            BindgridCreativeHouse();

        }


    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }
    protected void btnSubmitHall_Click(object sender, EventArgs e)
    {
        BindgridHall();
    }
    protected void btnSubmitHallCounselling_Click(object sender, EventArgs e)
    {
        BindgridHallCounselling();
    }

    protected void btnSubmitPlace_Click(object sender, EventArgs e)
    {
        BindgridPlace();
    }
    protected void btnSubmitGarden_Click(object sender, EventArgs e)
    {
        BindgridGarden();
    }
    protected void btnSubmitMead_Click(object sender, EventArgs e)
    {
        BindgridMead();
    }
    protected void btnCreativeHouse_Click(object sender, EventArgs e)
    {
        BindgridCreativeHouse();
    }
    public void Bindgrid(bool Paging = true)
    {
        int totalPages=0;
        if (StartDate.Text.Length > 0)
            totalPages = Event.SelectCancelTicket_Count(new object[] {  "UserId", Function.GetNullString(Session["Admin"]), "FactorId", Function.GetNullString(txtFactor.Text), "EventId", Function.GetNullString(drpCategory.Value), "EventDayId", Function.GetNullString(drpSans.Value), "BlockId", Function.GetNullString(drpBlock.Value), "CancelDate", ((DateTime)Function.ConvertToMiladi(StartDate.Text)).ToString("MM/dd/yyyy"),"ReturnPrice", Function.GetBooleanValue(rbRetrun.SelectedValue),"Mobile", Function.GetNullString(txtMobile.Text) });
        else
            totalPages = Event.SelectCancelTicket_Count(new object[] {  "UserId", Function.GetNullString(Session["Admin"]), "FactorId", Function.GetNullString(txtFactor.Text), "EventId", Function.GetNullString(drpCategory.Value), "EventDayId", Function.GetNullString(drpSans.Value), "BlockId", Function.GetNullString(drpBlock.Value), "CancelDate", Function.GetNullString(""), "ReturnPrice", Function.GetBooleanValue(rbRetrun.SelectedValue), "Mobile", Function.GetNullString(txtMobile.Text) });
        int Start = ((grvCancelTicket.PageIndex == 0 ? 1 : grvCancelTicket.PageIndex) * grvCancelTicket.PageSize) - grvCancelTicket.PageSize;
        int End = ((grvCancelTicket.PageIndex == 0 ? 1 : grvCancelTicket.PageIndex) * grvCancelTicket.PageSize);
        int Pages = totalPages % grvCancelTicket.PageSize == 0 ? totalPages / grvCancelTicket.PageSize : totalPages / grvCancelTicket.PageSize + 1;
        custPager.TotalPages = Pages;
        if (StartDate.Text.Length > 0)
            dt = Event.SelectAllCancel(Start, End, new object[] {  "UserId", Function.GetNullString(Session["Admin"]), "FactorId", Function.GetNullString(txtFactor.Text), "EventId", Function.GetNullString(drpCategory.Value), "EventDayId", Function.GetNullString(drpSans.Value), "BlockId", Function.GetNullString(drpBlock.Value), "CancelDate", ((DateTime)Function.ConvertToMiladi(StartDate.Text)).ToString("MM/dd/yyyy"), "ReturnPrice", Function.GetBooleanValue(rbRetrun.SelectedValue), "Mobile", Function.GetNullString(txtMobile.Text) });
        else
            dt = Event.SelectAllCancel(Start, End, new object[] {  "UserId", Function.GetNullString(Session["Admin"]), "FactorId", Function.GetNullString(txtFactor.Text), "EventId", Function.GetNullString(drpCategory.Value), "EventDayId", Function.GetNullString(drpSans.Value), "BlockId", Function.GetNullString(drpBlock.Value), "CancelDate", Function.GetNullString(""), "ReturnPrice", Function.GetBooleanValue(rbRetrun.SelectedValue), "Mobile", Function.GetNullString(txtMobile.Text) });
        grvCancelTicket.DataSource = dt;
        grvCancelTicket.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging2(Pages, pageindex);
        }

        UpdatePanel.Update();
    }
    protected void grvCancelTicketHall_RowCommand(object sender, GridViewCommandEventArgs e)
    {
      
         if (e.CommandName == "InstallmentPaymentInfo")
        {

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenInstallmentPaymentInfo('{0}')", e.CommandArgument), true);
           

        }

    }
   
    public void BindgridHall(bool Paging = true)
    {
        int totalPages = 0;
        if (StartDateHall.Text.Length > 0)
            totalPages = Hall.SelectCancelTicket_Count(new object[] { "UserId", Function.GetNullString(Session["Admin"]), "FactorId", Function.GetNullString(txtFactorHall.Text), "HallId", Function.GetNullString(drpCategoryHall.Value), "HallSportId", Function.GetNullString(drpHallSport.Value), "HallSansId", Function.GetNullString(drpHallSans.Value), "CancelDate", StartDateHall.Text, "ReturnPrice", Function.GetBooleanValue(rbRetrunHall.SelectedValue),"Mobile", Function.GetNullString(txtHallMobile.Text),"HallType",rbSelectType.SelectedValue});
        else
            totalPages = Hall.SelectCancelTicket_Count(new object[] { "UserId", Function.GetNullString(Session["Admin"]), "FactorId", Function.GetNullString(txtFactorHall.Text), "HallId", Function.GetNullString(drpCategoryHall.Value), "HallSportId", Function.GetNullString(drpHallSport.Value), "HallSansId", Function.GetNullString(drpHallSans.Value), "CancelDate", Function.GetNullString(""), "ReturnPrice", Function.GetBooleanValue(rbRetrunHall.SelectedValue), "Mobile", Function.GetNullString(txtHallMobile.Text), "HallType", rbSelectType.SelectedValue });
        int Start = ((grvCancelTicketHall.PageIndex == 0 ? 1 : grvCancelTicketHall.PageIndex) * grvCancelTicketHall.PageSize) - grvCancelTicketHall.PageSize;
        int End = ((grvCancelTicketHall.PageIndex == 0 ? 1 : grvCancelTicketHall.PageIndex) * grvCancelTicketHall.PageSize);
        int Pages = totalPages % grvCancelTicketHall.PageSize == 0 ? totalPages / grvCancelTicketHall.PageSize : totalPages / grvCancelTicketHall.PageSize + 1;
        custPagerHall.TotalPages = Pages;
        if (StartDateHall.Text.Length > 0)
            dt = Hall.SelectAllCancel(Start, End, new object[] { "UserId", Function.GetNullString(Session["Admin"]), "FactorId", Function.GetNullString(txtFactorHall.Text), "HallId", Function.GetNullString(drpCategoryHall.Value), "HallSportId", Function.GetNullString(drpHallSport.Value), "HallSansId", Function.GetNullString(drpHallSans.Value), "CancelDate", StartDateHall.Text, "ReturnPrice", Function.GetBooleanValue(rbRetrunHall.SelectedValue), "Mobile", Function.GetNullString(txtHallMobile.Text), "HallType", rbSelectType.SelectedValue });
        else
            dt = Hall.SelectAllCancel(Start, End, new object[] { "UserId", Function.GetNullString(Session["Admin"]), "FactorId", Function.GetNullString(txtFactorHall.Text), "HallId", Function.GetNullString(drpCategoryHall.Value), "HallSportId", Function.GetNullString(drpHallSport.Value), "HallSansId", Function.GetNullString(drpHallSans.Value), "CancelDate", Function.GetNullString(""), "ReturnPrice", Function.GetBooleanValue(rbRetrunHall.SelectedValue), "Mobile", Function.GetNullString(txtHallMobile.Text), "HallType", rbSelectType.SelectedValue });
        grvCancelTicketHall.DataSource = dt;
        grvCancelTicketHall.DataBind();
        if (Paging)
        {
            Pager p = (Pager)PgHall.FindControl("custPagerHall"); p.BindPaging2(Pages, pageindex);
        }

        UpdatePanel2.Update();
    }
    public void BindgridPlace(bool Paging = true)
    {
        int totalPages = 0;
        if (StartDatePlace.Text.Length > 0)
            totalPages = Hall.SelectCancelTicket_Count(new object[] { "UserId", Function.GetNullString(Session["Admin"]), "FactorId", Function.GetNullString(txtPlaceFactor.Text), "HallId", Function.GetNullString(drpCategoryPlace.Value), "CancelDate", StartDatePlace.Text, "Mobile", Function.GetNullString(txtPlaceMobile.Text), "HallType", "5" });
        else
            totalPages = Hall.SelectCancelTicket_Count(new object[] { "UserId", Function.GetNullString(Session["Admin"]), "FactorId", Function.GetNullString(txtPlaceFactor.Text), "HallId", Function.GetNullString(drpCategoryPlace.Value), "CancelDate", Function.GetNullString(""), "Mobile", Function.GetNullString(txtPlaceMobile.Text), "HallType", "5" });
        int Start = ((grdPlace.PageIndex == 0 ? 1 : grdPlace.PageIndex) * grdPlace.PageSize) - grdPlace.PageSize;
        int End = ((grdPlace.PageIndex == 0 ? 1 : grdPlace.PageIndex) * grdPlace.PageSize);
        int Pages = totalPages % grdPlace.PageSize == 0 ? totalPages / grdPlace.PageSize : totalPages / grdPlace.PageSize + 1;
        custPagerPalce.TotalPages = Pages;
        if (StartDatePlace.Text.Length > 0)
            dt = Hall.SelectAllCancel(Start, End, new object[] { "UserId", Function.GetNullString(Session["Admin"]), "FactorId", Function.GetNullString(txtPlaceFactor.Text), "HallId", Function.GetNullString(drpCategoryPlace.Value), "CancelDate", StartDatePlace.Text, "Mobile", Function.GetNullString(txtPlaceMobile.Text), "HallType", "5" });
        else
            dt = Hall.SelectAllCancel(Start, End, new object[] { "UserId", Function.GetNullString(Session["Admin"]), "FactorId", Function.GetNullString(txtPlaceFactor.Text), "HallId", Function.GetNullString(drpCategoryPlace.Value), "CancelDate", Function.GetNullString(""), "Mobile", Function.GetNullString(txtPlaceMobile.Text), "HallType", "5" });
        grdPlace.DataSource = dt;
        grdPlace.DataBind();
        if (Paging)
        {
            Pager p = (Pager)pgPlace.FindControl("custPagerPalce"); p.BindPaging2(Pages, pageindex);
        }
        pnlPlace.GroupingText = "بلیت های کنسل شده برای مراکز تفریحی";
        UpdatePanelPlace.Update();
    }
    public void BindgridGarden(bool Paging = true)
    {
        int totalPages = 0;
        if (StartDateGarden.Text.Length > 0)
            totalPages = Hall.SelectCancelTicket_Count(new object[] { "UserId", Function.GetNullString(Session["Admin"]), "FactorId", Function.GetNullString(txtGarden.Text), "HallId", Function.GetNullString(drpCategoryGarden.Value), "CancelDate", StartDateGarden.Text, "Mobile", Function.GetNullString(txtGardenMobile.Text), "HallType", "6" });
        else
            totalPages = Hall.SelectCancelTicket_Count(new object[] { "UserId", Function.GetNullString(Session["Admin"]), "FactorId", Function.GetNullString(txtGarden.Text), "HallId", Function.GetNullString(drpCategoryGarden.Value), "CancelDate", Function.GetNullString(""), "Mobile", Function.GetNullString(txtGardenMobile.Text), "HallType", "6" });
        int Start = ((grdGarden.PageIndex == 0 ? 1 : grdGarden.PageIndex) * grdGarden.PageSize) - grdGarden.PageSize;
        int End = ((grdGarden.PageIndex == 0 ? 1 : grdGarden.PageIndex) * grdGarden.PageSize);
        int Pages = totalPages % grdGarden.PageSize == 0 ? totalPages / grdGarden.PageSize : totalPages / grdGarden.PageSize + 1;
        custPagerGarden.TotalPages = Pages;
        if (StartDateGarden.Text.Length > 0)
            dt = Hall.SelectAllCancel(Start, End, new object[] { "UserId", Function.GetNullString(Session["Admin"]), "FactorId", Function.GetNullString(txtGarden.Text), "HallId", Function.GetNullString(drpCategoryGarden.Value), "CancelDate", StartDateGarden.Text, "Mobile", Function.GetNullString(txtGardenMobile.Text), "HallType", "6" });
        else
            dt = Hall.SelectAllCancel(Start, End, new object[] { "UserId", Function.GetNullString(Session["Admin"]), "FactorId", Function.GetNullString(txtGarden.Text), "HallId", Function.GetNullString(drpCategoryGarden.Value), "CancelDate", Function.GetNullString(""), "Mobile", Function.GetNullString(txtGardenMobile.Text), "HallType", "6" });
        grdGarden.DataSource = dt;
        grdGarden.DataBind();
        if (Paging)
        {
            Pager p = (Pager)pgGarden.FindControl("custPagerGarden"); p.BindPaging2(Pages, pageindex);
        }
        pnlGarden.GroupingText = "بلیت های کنسل شده برای باغ های بانوان";
        UpdatePanelGarden.Update();
    }

    public void BindgridMead(bool Paging = true)
    {
        int totalPages = 0;
        if (StartDateMead.Text.Length > 0)
            totalPages = Hall.SelectCancelTicket_Count(new object[] { "UserId", Function.GetNullString(Session["Admin"]), "FactorId", Function.GetNullString(txtMeadFactor.Text), "HallId", Function.GetNullString(drpCategoryMead.Value), "CancelDate", StartDateMead.Text, "Mobile", Function.GetNullString(txtMeadMobile.Text), "HallType", "7" });
        else
            totalPages = Hall.SelectCancelTicket_Count(new object[] { "UserId", Function.GetNullString(Session["Admin"]), "FactorId", Function.GetNullString(txtMeadFactor.Text), "HallId", Function.GetNullString(drpCategoryMead.Value), "CancelDate", Function.GetNullString(""), "Mobile", Function.GetNullString(txtMeadMobile.Text), "HallType", "7" });
        int Start = ((grdMead.PageIndex == 0 ? 1 : grdMead.PageIndex) * grdMead.PageSize) - grdMead.PageSize;
        int End = ((grdMead.PageIndex == 0 ? 1 : grdMead.PageIndex) * grdMead.PageSize);
        int Pages = totalPages % grdMead.PageSize == 0 ? totalPages / grdMead.PageSize : totalPages / grdMead.PageSize + 1;
        custPagerMead.TotalPages = Pages;
        if (StartDateMead.Text.Length > 0)
            dt = Hall.SelectAllCancel(Start, End, new object[] { "UserId", Function.GetNullString(Session["Admin"]), "FactorId", Function.GetNullString(txtMeadFactor.Text), "HallId", Function.GetNullString(drpCategoryMead.Value), "CancelDate", StartDateMead.Text, "Mobile", Function.GetNullString(txtMeadMobile.Text), "HallType", "7" });
        else
            dt = Hall.SelectAllCancel(Start, End, new object[] { "UserId", Function.GetNullString(Session["Admin"]), "FactorId", Function.GetNullString(txtMeadFactor.Text), "HallId", Function.GetNullString(drpCategoryMead.Value), "CancelDate", Function.GetNullString(""), "Mobile", Function.GetNullString(txtMeadMobile.Text), "HallType", "7" });
        grdMead.DataSource = dt;
        grdMead.DataBind();
        if (Paging)
        {
            Pager p = (Pager)pgMead.FindControl("custPagerMead"); p.BindPaging2(Pages, pageindex);
        }
        pnlMead.GroupingText = "بلیت های کنسل شده برای میعاد های شبانه";
        UpdatePanelMead.Update();
    }

    public void BindgridHallCounselling(bool Paging = true)
    {
        int totalPages = 0;
        if (StartDateHallCounselling.Text.Length > 0)
            totalPages = Hall.SelectCancelTicket_Count(new object[] { "UserId", Function.GetNullString(Session["Admin"]), "FactorId", Function.GetNullString(txtFactorHallCounselling.Text), "HallId", Function.GetNullString(drpHallSansCounseling.Value), "HallSportId", Function.GetNullString(drpHallSportCounselling.Value), "HallSansId", Function.GetNullString(drpHallSansTimeCounseling.Value), "CancelDate", ((DateTime)Function.ConvertToMiladi(StartDateHallCounselling.Text)).ToString("MM/dd/yyyy"),  "Mobile", Function.GetNullString(txtHallMobileCounselling.Text), "HallType", "4" });
        else
            totalPages = Hall.SelectCancelTicket_Count(new object[] { "UserId", Function.GetNullString(Session["Admin"]), "FactorId", Function.GetNullString(txtFactorHallCounselling.Text), "HallId", Function.GetNullString(drpHallSansCounseling.Value), "HallSportId", Function.GetNullString(drpHallSportCounselling.Value), "HallSansId", Function.GetNullString(drpHallSansTimeCounseling.Value), "CancelDate", Function.GetNullString(""),  "Mobile", Function.GetNullString(txtHallMobileCounselling.Text), "HallType", "4" });
        int Start = ((grvCancelTicketHallCounselling.PageIndex == 0 ? 1 : grvCancelTicketHallCounselling.PageIndex) * grvCancelTicketHallCounselling.PageSize) - grvCancelTicketHallCounselling.PageSize;
        int End = ((grvCancelTicketHallCounselling.PageIndex == 0 ? 1 : grvCancelTicketHallCounselling.PageIndex) * grvCancelTicketHallCounselling.PageSize);
        int Pages = totalPages % grvCancelTicketHallCounselling.PageSize == 0 ? totalPages / grvCancelTicketHallCounselling.PageSize : totalPages / grvCancelTicketHallCounselling.PageSize + 1;
        custPagerHallCounselling.TotalPages = Pages;
        if (StartDateHallCounselling.Text.Length > 0)
            dt = Hall.SelectAllCancel(Start, End, new object[] { "UserId", Function.GetNullString(Session["Admin"]), "FactorId", Function.GetNullString(txtFactorHallCounselling.Text), "HallId", Function.GetNullString(drpHallSansCounseling.Value), "HallSportId", Function.GetNullString(drpHallSportCounselling.Value), "HallSansId", Function.GetNullString(drpHallSansTimeCounseling.Value), "CancelDate", ((DateTime)Function.ConvertToMiladi(StartDateHallCounselling.Text)).ToString("MM/dd/yyyy"),  "Mobile", Function.GetNullString(txtHallMobileCounselling.Text), "HallType", "4" });
        else
            dt = Hall.SelectAllCancel(Start, End, new object[] { "UserId", Function.GetNullString(Session["Admin"]), "FactorId", Function.GetNullString(txtFactorHallCounselling.Text), "HallId", Function.GetNullString(drpHallSansCounseling.Value), "HallSportId", Function.GetNullString(drpHallSportCounselling.Value), "HallSansId", Function.GetNullString(drpHallSansTimeCounseling.Value), "CancelDate", Function.GetNullString(""), "Mobile", Function.GetNullString(txtHallMobileCounselling.Text), "HallType", "4" });
        grvCancelTicketHallCounselling.DataSource = dt;
        grvCancelTicketHallCounselling.DataBind();
        if (Paging)
        {
            Pager p = (Pager)PgHallCounselling.FindControl("custPagerHallCounselling"); p.BindPaging2(Pages, pageindex);
        }

        UpdatePanelHallCounselling.Update();
    }

    public void BindgridCreativeHouse(bool Paging = true)
    {
        int totalPages = 0;
        if (StartDateCreativeHouse.Text.Length > 0)
            totalPages = Hall.SelectCancelTicket_Count(new object[] { "UserId", Function.GetNullString(Session["Admin"]), "FactorId", Function.GetNullString(txtCreativeHouseFactor.Text), "HallId", Function.GetNullString(drpCreativeHouse.Value), "CancelDate", StartDateCreativeHouse.Text, "Mobile", Function.GetNullString(txtCreativeHouseMobile.Text), "HallType", "8" });
        else
            totalPages = Hall.SelectCancelTicket_Count(new object[] { "UserId", Function.GetNullString(Session["Admin"]), "FactorId", Function.GetNullString(txtCreativeHouseFactor.Text), "HallId", Function.GetNullString(drpCreativeHouse.Value), "CancelDate", Function.GetNullString(""), "Mobile", Function.GetNullString(txtCreativeHouseMobile.Text), "HallType", "8" });
        int Start = ((grdCreativeHouse.PageIndex == 0 ? 1 : grdCreativeHouse.PageIndex) * grdCreativeHouse.PageSize) - grdCreativeHouse.PageSize;
        int End = ((grdCreativeHouse.PageIndex == 0 ? 1 : grdCreativeHouse.PageIndex) * grdCreativeHouse.PageSize);
        int Pages = totalPages % grdCreativeHouse.PageSize == 0 ? totalPages / grdCreativeHouse.PageSize : totalPages / grdCreativeHouse.PageSize + 1;
        custPagerCreativeHouse.TotalPages = Pages;
        if (StartDateCreativeHouse.Text.Length > 0)
            dt = Hall.SelectAllCancel(Start, End, new object[] { "UserId", Function.GetNullString(Session["Admin"]), "FactorId", Function.GetNullString(txtCreativeHouseFactor.Text), "HallId", Function.GetNullString(drpCreativeHouse.Value), "CancelDate", StartDateCreativeHouse.Text, "Mobile", Function.GetNullString(txtCreativeHouseMobile.Text), "HallType", "8" });
        else
            dt = Hall.SelectAllCancel(Start, End, new object[] { "UserId", Function.GetNullString(Session["Admin"]), "FactorId", Function.GetNullString(txtCreativeHouseFactor.Text), "HallId", Function.GetNullString(drpCreativeHouse.Value), "CancelDate", Function.GetNullString(""), "Mobile", Function.GetNullString(txtCreativeHouseMobile.Text), "HallType", "8" });
        grdCreativeHouse.DataSource = dt;
        grdCreativeHouse.DataBind();
        if (Paging)
        {
            Pager p = (Pager)pgGarden.FindControl("custPagerCreativeHouse"); p.BindPaging2(Pages, pageindex);
        }
        pnlCreativeHouse.GroupingText = "بلیت های کنسل شده برای خانه خلاقیت";
        UpdatePanelCreativeHouse.Update();
    }

    protected void grvCancelTicket_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grvCancelTicket.PageIndex = e.NewPageIndex;
        Bindgrid();
    }
    protected void grdPlace_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdPlace.PageIndex = e.NewPageIndex;
        BindgridPlace();
    }
    protected void grdGarden_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdGarden.PageIndex = e.NewPageIndex;
        BindgridGarden();
    }
    protected void grdMead_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdMead.PageIndex = e.NewPageIndex;
        BindgridMead();
    }
    protected void grvCancelTicketHall_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grvCancelTicketHall.PageIndex = e.NewPageIndex;
        Bindgrid();
    }
    protected void grvCancelTicketHallCounselling_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grvCancelTicketHallCounselling.PageIndex = e.NewPageIndex;
        Bindgrid();
    }

    protected void grdCreativeHouse_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdCreativeHouse.PageIndex = e.NewPageIndex;
        BindgridCreativeHouse();
    }
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grvCancelTicket.PageSize = e.CurrentPageSize;
        grvCancelTicket.PageIndex = e.CurrentPageNumber;
        pageindex = e.CurrentPageNumber;
        Bindgrid(true);
    }
    protected void custPagerHall_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grvCancelTicketHall.PageSize = e.CurrentPageSize;
        grvCancelTicketHall.PageIndex = e.CurrentPageNumber;
        pageindex = e.CurrentPageNumber;
        BindgridHall(true);
    }

    protected void custPagerPalce_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdPlace.PageSize = e.CurrentPageSize;
        grdPlace.PageIndex = e.CurrentPageNumber;
        pageindex = e.CurrentPageNumber;
        BindgridPlace(true);
    }

    protected void custPagerGarden_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdGarden.PageSize = e.CurrentPageSize;
        grdGarden.PageIndex = e.CurrentPageNumber;
        pageindex = e.CurrentPageNumber;
        BindgridGarden(true);
    }
    protected void custPagerMead_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdMead.PageSize = e.CurrentPageSize;
        grdMead.PageIndex = e.CurrentPageNumber;
        pageindex = e.CurrentPageNumber;
        BindgridMead(true);
    }
    protected void custPagerHallCounselling_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grvCancelTicketHallCounselling.PageSize = e.CurrentPageSize;
        grvCancelTicketHallCounselling.PageIndex = e.CurrentPageNumber;
        pageindex = e.CurrentPageNumber;
        BindgridHallCounselling(true);
    }
    protected void custPagerCreativeHouse_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdCreativeHouse.PageSize = e.CurrentPageSize;
        grdCreativeHouse.PageIndex = e.CurrentPageNumber;
        pageindex = e.CurrentPageNumber;
        BindgridCreativeHouse(true);
    }
    protected void RadioButtonList1_SelectedIndexChanged(object sender, EventArgs e)
    {
        Bindgrid();
    }
    protected void imgbtAllInfoExort_Click(object sender, EventArgs e)
    {
        int totalPages = 0;
        if (StartDate.Text.Length > 0)
            totalPages = Event.SelectCancelTicket_Count(new object[] { "UserId", Function.GetNullString(Session["Admin"]), "FactorId", Function.GetNullString(txtFactor.Text), "EventId", Function.GetNullString(drpCategory.Value), "EventDayId", Function.GetNullString(drpSans.Value), "BlockId", Function.GetNullString(drpBlock.Value), "CancelDate", ((DateTime)Function.ConvertToMiladi(StartDate.Text)).ToString("MM/dd/yyyy"), "ReturnPrice", Function.GetBooleanValue(rbRetrun.SelectedValue), "Mobile", Function.GetNullString(txtMobile.Text) });
        else
            totalPages = Event.SelectCancelTicket_Count(new object[] { "UserId", Function.GetNullString(Session["Admin"]), "FactorId", Function.GetNullString(txtFactor.Text), "EventId", Function.GetNullString(drpCategory.Value), "EventDayId", Function.GetNullString(drpSans.Value), "BlockId", Function.GetNullString(drpBlock.Value), "CancelDate", Function.GetNullString(""), "ReturnPrice", Function.GetBooleanValue(rbRetrun.SelectedValue), "Mobile", Function.GetNullString(txtMobile.Text) });
        int Start = ((grvCancelTicket.PageIndex == 0 ? 1 : grvCancelTicket.PageIndex) * grvCancelTicket.PageSize) - grvCancelTicket.PageSize;
        int End = ((grvCancelTicket.PageIndex == 0 ? 1 : grvCancelTicket.PageIndex) * grvCancelTicket.PageSize);
        int Pages = totalPages % grvCancelTicket.PageSize == 0 ? totalPages / grvCancelTicket.PageSize : totalPages / grvCancelTicket.PageSize + 1;
        custPager.TotalPages = Pages;
        if (StartDate.Text.Length > 0)
            dt = Event.SelectAllCancel(Start, End, new object[] { "UserId", Function.GetNullString(Session["Admin"]), "FactorId", Function.GetNullString(txtFactor.Text), "EventId", Function.GetNullString(drpCategory.Value), "EventDayId", Function.GetNullString(drpSans.Value), "BlockId", Function.GetNullString(drpBlock.Value), "CancelDate", ((DateTime)Function.ConvertToMiladi(StartDate.Text)).ToString("MM/dd/yyyy"), "ReturnPrice", Function.GetBooleanValue(rbRetrun.SelectedValue), "Mobile", Function.GetNullString(txtMobile.Text) , "GetDetail", true});
        else
            dt = Event.SelectAllCancel(Start, End, new object[] { "UserId", Function.GetNullString(Session["Admin"]), "FactorId", Function.GetNullString(txtFactor.Text), "EventId", Function.GetNullString(drpCategory.Value), "EventDayId", Function.GetNullString(drpSans.Value), "BlockId", Function.GetNullString(drpBlock.Value), "CancelDate", Function.GetNullString(""), "ReturnPrice", Function.GetBooleanValue(rbRetrun.SelectedValue), "Mobile", Function.GetNullString(txtMobile.Text), "GetDetail", true});
        ExportToExcel(dt);
    }
    protected void imgbtAllInfoExortHall_Click(object sender, EventArgs e)
    {
        //DataTable dt = null;
        //if (StartDate.Text.Length > 0)
        //    dt = Event.SelectAllCancel(null, null, new object[] {  "UserId", Function.GetNullString(Session["Admin"]), "FactorId", Function.GetNullString(txtFactor.Text), "EventId", Function.GetNullString(drpCategory.Value), "EventDayId", Function.GetNullString(drpSans.Value), "BlockId", Function.GetNullString(drpBlock.Value), "CancelDate", ((DateTime)Function.ConvertToMiladi(StartDate.Text)).ToString("MM/dd/yyyy") });
        //else
        //    dt = Event.SelectAllCancel(null, null, new object[] {  "UserId", Function.GetNullString(Session["Admin"]), "FactorId", Function.GetNullString(txtFactor.Text), "EventId", Function.GetNullString(drpCategory.Value), "EventDayId", Function.GetNullString(drpSans.Value), "BlockId", Function.GetNullString(drpBlock.Value), "CancelDate", Function.GetNullString("") });

        ExportToExcelHall(dt);
    }
    protected void btnExportPlace_Click(object sender, EventArgs e)
    {
        
        ExportToExcelHall(dt);
    }
    protected void btnExportGraden_Click(object sender, EventArgs e)
    {

        ExportToExcelHall(dt);
    }
    protected void btnExportMead_Click(object sender, EventArgs e)
    {

        ExportToExcelHall(dt);
    }
    protected void btnExportCreativeHouse_Click(object sender, EventArgs e)
    {

        ExportToExcelHall(dt);
    }
    protected void imgbtnAllInfoExportHallCounselling_Click(object sender, EventArgs e)
    {
     
        ExportToExcelHall(dt);
    }
    
    public void ExportToExcel(DataTable dt)
    {
        if (dt!=null && dt.Rows.Count > 0)
        {
            
            DataView view = new DataView(dt);
           DataTable dtQueryTable = view.ToTable(false, new string[] { "EventName", "EventDayName", "BlockName",  "TicketId", "time", "CancelDate","Mobile","FullName","CancelTicket","PaymentType" , "ReturnMoneyActive" });
                
            dtQueryTable.Columns["EventName"].ColumnName = "عنوان  ";
            dtQueryTable.Columns["EventDayName"].ColumnName = "عنوان سانس";
            dtQueryTable.Columns["BlockName"].ColumnName = "عنوان جایگاه ";
            dtQueryTable.Columns["TicketId"].ColumnName = "شماره فاکتور";
            dtQueryTable.Columns["time"].ColumnName = "زمان کنسل شدن";
            dtQueryTable.Columns["CancelDate"].ColumnName = "تاریخ کنسل شدن ";
            dtQueryTable.Columns["Mobile"].ColumnName = " موبایل ";
            dtQueryTable.Columns["FullName"].ColumnName = "نام خریدار ";
            dtQueryTable.Columns["CancelTicket"].ColumnName = "کنسلی ها ";
            dtQueryTable.Columns["PaymentType"].ColumnName = "روش پرداخت ";
            dtQueryTable.Columns["ReturnMoneyActive"].ColumnName = "استرداد وجه ";


            DataGrid dgGrid = new DataGrid();
            dgGrid.DataSource = dtQueryTable;
            //dgGrid.DataSource = dt;
            dgGrid.DataBind();

            Response.Clear();
            Response.Buffer = true;
            Response.ClearContent();
            Response.ClearHeaders();
            Response.Charset = "";
            string FileName = "Sheet" + DateTime.Now.Ticks + ".xls";
            StringWriter strwritter = new StringWriter();
            HtmlTextWriter htmltextwrtter = new HtmlTextWriter(strwritter);
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.ContentType = "application/vnd.ms-excel";
            Response.AddHeader("Content-Disposition", "attachment;filename=" + FileName);
            dgGrid.GridLines = GridLines.Both;
            dgGrid.HeaderStyle.Font.Bold = true;
            dgGrid.RenderControl(htmltextwrtter);
            Response.Write("<style> TABLE { Direction:rtl;border:dotted 1px #999; } " +
                   "TD { border:dotted 1px #D5D5D5; text-align:center } </style>");

            Response.Write(strwritter.ToString());
            Response.End();

        }
    }

    public void ExportToExcelHall(DataTable dt)
    {
        if (dt.Rows.Count > 0)
        {

            DataView view = new DataView(dt);
            DataTable dtQueryTable = view.ToTable(false, new string[] { "HallName", "HallSansName", "TicketId", "time", "CancelDate", "Mobile", "FullName", "CancelTicket", "PaymentType", "ReturnMoneyActive" });

           
            dtQueryTable.Columns["HallName"].ColumnName = Resources.Resource.Hall;
            dtQueryTable.Columns["HallSansName"].ColumnName = Resources.Resource.SansTitle;
            dtQueryTable.Columns["TicketId"].ColumnName = Resources.Resource.Factor;
            dtQueryTable.Columns["time"].ColumnName = Resources.Resource.CancellationTime;
            dtQueryTable.Columns["CancelDate"].ColumnName = Resources.Resource.CancellationDate;
            dtQueryTable.Columns["Mobile"].ColumnName = Resources.Resource.Mobile;
            dtQueryTable.Columns["FullName"].ColumnName = Resources.Resource.CustomerName;
            dtQueryTable.Columns["CancelTicket"].ColumnName = Resources.Resource.NumberOfCancellations;
            dtQueryTable.Columns["PaymentType"].ColumnName = Resources.Resource.PaymentMethod;
            dtQueryTable.Columns["ReturnMoneyActive"].ColumnName = Resources.Resource.Refund;
                

            DataGrid dgGrid = new DataGrid();
            dgGrid.DataSource = dtQueryTable;
            //dgGrid.DataSource = dt;
            dgGrid.DataBind();

            Response.Clear();
            Response.Buffer = true;
            Response.ClearContent();
            Response.ClearHeaders();
            Response.Charset = "";
            string FileName = "Sheet" + DateTime.Now.Ticks + ".xls";
            StringWriter strwritter = new StringWriter();
            HtmlTextWriter htmltextwrtter = new HtmlTextWriter(strwritter);
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.ContentType = "application/vnd.ms-excel";
            Response.AddHeader("Content-Disposition", "attachment;filename=" + FileName);
            dgGrid.GridLines = GridLines.Both;
            dgGrid.HeaderStyle.Font.Bold = true;
            dgGrid.RenderControl(htmltextwrtter);
            Response.Write("<style> TABLE { Direction:rtl;border:dotted 1px #999; } " +
                   "TD { border:dotted 1px #D5D5D5; text-align:center } </style>");

            Response.Write(strwritter.ToString());
            Response.End();

        }
    }


    protected void rbSelectType_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rbSelectType.Items[0].Selected)
        {
            pnlEvent.Visible = true;
            pnlHallSport.Visible = false;
            pnlHallSportCounselling.Visible = false;
            pnlPlace.Visible = false;
            pnlGarden.Visible = false;
            pnlMead.Visible = false;
            pnlCreativeHouse.Visible = false;
            BindDrp();
            Bindgrid();
        }

        else if (rbSelectType.Items[1].Selected || rbSelectType.Items[3].Selected)
        {
            pnlHallSport.Visible = true;
            if (rbSelectType.Items[1].Selected)
                pnlHallSport.GroupingText = "جلسات کنسل شده برای سالن های ورزشی";
            else
                pnlHallSport.GroupingText = "جلسات کنسل شده برای سالن های اجتماعات";
            pnlHallSportCounselling.Visible = false;
            pnlEvent.Visible = false;
            pnlPlace.Visible = false;
            pnlGarden.Visible = false;
            pnlMead.Visible = false;
            pnlCreativeHouse.Visible = false;
            BindDrpHall();
            BindgridHall();

        }
        else if (rbSelectType.Items[2].Selected)
        {
            pnlHallSportCounselling.Visible = true;
            pnlHallSport.Visible = false;
            pnlEvent.Visible = false;
            pnlPlace.Visible = false;
            pnlGarden.Visible = false;
            pnlMead.Visible = false;
            pnlCreativeHouse.Visible = false;
            BindDrpHallConselling();
            BindgridHallCounselling();

        }
        else if (rbSelectType.Items[4].Selected)
        {
            pnlHallSportCounselling.Visible = false;
            pnlHallSport.Visible = false;
            pnlEvent.Visible = false;
            pnlPlace.Visible = true;
            pnlGarden.Visible = false;
            pnlMead.Visible = false;
            pnlCreativeHouse.Visible = false;
            BindgridPlace();
            BindDrpPlace();
        }
        else if (rbSelectType.Items[5].Selected)
        {
            pnlHallSportCounselling.Visible = false;
            pnlHallSport.Visible = false;
            pnlEvent.Visible = false;
            pnlPlace.Visible = false;
            pnlMead.Visible = false;
            pnlCreativeHouse.Visible = false;
            pnlGarden.Visible = true;
            BindgridGarden();
            BindDrpGarden();
        }
        else if (rbSelectType.Items[6].Selected)
        {
            pnlHallSportCounselling.Visible = false;
            pnlHallSport.Visible = false;
            pnlEvent.Visible = false;
            pnlPlace.Visible = false;
            pnlGarden.Visible = false;
            pnlCreativeHouse.Visible = false;
            pnlMead.Visible = true;
            BindgridMead();
            BindDrpMead();
        }
        else if (rbSelectType.Items[7].Selected)
        {
            pnlHallSportCounselling.Visible = false;
            pnlHallSport.Visible = false;
            pnlEvent.Visible = false;
            pnlPlace.Visible = false;
            pnlGarden.Visible = false;
            pnlMead.Visible = false;
            pnlCreativeHouse.Visible = true;
            BindgridCreativeHouse();
            BindDrpCreativeHouse();
        }

    }
    
}