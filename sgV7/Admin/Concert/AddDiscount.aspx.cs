using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;
using DevExpress.Web;

public partial class Admin_Concert_AddDiscount : System.Web.UI.Page
{
    private static DataTable dtAdmin = null;
    private static DataTable dtinfo = null;
    private static DataTable dtChairType = null;
    private static DataTable dttypeDiscount = null;
    private static DataTable dtHallInfo = null;

    public void ChecKUser()
    {

        if (Session["Admin"] == null)
            Response.Redirect("../Login.aspx", true);

    }
    protected void Page_Load(object sender, EventArgs e)
    {
        ChecKUser();
        MessageBox.Visible = false;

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


                }
            }
            dttypeDiscount = TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "TypeDiscount" });
            if ((Request.QueryString["Id"] != null) && (Request.QueryString["Id"].Length > 0))
            {

                BindData();

            }
            else
                dtinfo = null;
            BindDropType();
            if (rblDiscountFor.Items[0].Selected)
            {
                divForUserGroup.Visible = true;
            }
           

            bool EnableForAdmin = (bool)Portal.Pages.SelectEnableStatus(104, 112, true).Rows[0][0];
            rblHallType.Items[0].Enabled = Check(112, EnableForAdmin);
            if (rblHallType.Items[0].Enabled)
            {

                rblHallType.Items[0].Selected = true;

            }
            else
                rblHallType.Items[0].Attributes.Add("title", "این امکان برای شما فعال نمی باشد");
           
            EnableForAdmin = (bool)Portal.Pages.SelectEnableStatus(104,122, true).Rows[0][0];
            rblHallType.Items[1].Enabled = Check(122, EnableForAdmin);
            if (rblHallType.Items[1].Enabled)
            {
               if(!rblHallType.Items[0].Enabled)
                rblHallType.Items[1].Selected = true;
                
            }
            else
                rblHallType.Items[0].Attributes.Add("title", "این امکان برای شما فعال نمی باشد");

            EnableForAdmin = (bool)Portal.Pages.SelectEnableStatus(104, 139, true).Rows[0][0];
            rblHallType.Items[2].Enabled = Check(139, EnableForAdmin);
            if (rblHallType.Items[2].Enabled)
            {
                if (!rblHallType.Items[0].Enabled) 
                rblHallType.Items[2].Selected = true;

            }
            else
                rblHallType.Items[2].Attributes.Add("title", "این امکان برای شما فعال نمی باشد");


            EnableForAdmin = (bool)Portal.Pages.SelectEnableStatus(104, 141, true).Rows[0][0];
            rblHallType.Items[3].Enabled = Check(141, EnableForAdmin);
            if (rblHallType.Items[3].Enabled)
            {

                if (!rblHallType.Items[0].Enabled)
                {
                    rblHallType.Items[3].Selected = true;
                    


                }


            }
            else
                rblHallType.Items[3].Attributes.Add("title", "این امکان برای شما فعال نمی باشد");

            EnableForAdmin = (bool)Portal.Pages.SelectEnableStatus(104, 151, true).Rows[0][0];
            rblHallType.Items[4].Enabled = Check(150, EnableForAdmin);
            if (rblHallType.Items[4].Enabled)
            {

                if (!rblHallType.Items[0].Enabled)
                {
                    rblHallType.Items[4].Selected = true;



                }


            }
            else
                rblHallType.Items[4].Attributes.Add("title", "این امکان برای شما فعال نمی باشد");


            EnableForAdmin = (bool)Portal.Pages.SelectEnableStatus(104, 154, true).Rows[0][0];
            rblHallType.Items[5].Enabled = Check(154, EnableForAdmin);
            if (rblHallType.Items[5].Enabled)
            {

                if (!rblHallType.Items[0].Enabled)
                {
                    rblHallType.Items[5].Selected = true;



                }


            }
            else
                rblHallType.Items[5].Attributes.Add("title", "این امکان برای شما فعال نمی باشد");


        }
        if (rbTypeDiscount.SelectedValue == "1")//کد تخفیف
        {
            divChairType.Visible = false;
            divUsedCase.Visible = true;
            divUsedFor.Visible = true;
            divCountPerson.Visible = true;
            divForUserGroup.Visible = false;
            divUserForCount.Visible = false;
            if (drpType.SelectedValue == "1")//درصدی
            {
                rblTypeUse.Items[2].Attributes.Add("style", "display:none");

            }
        }
        else if ((rbTypeDiscount.SelectedValue == "2") && drpEvent.Value != null)
        {
            divChairType.Visible = true;
            divUsedCase.Visible = false;
            divUsedFor.Visible = false;
            divCountPerson.Visible = false;
            divForUserGroup.Visible = true;
            divUserForCount.Visible = true;
        }
        if (rblDiscountFor.Items[0].Selected)
        {
            BindDrpEvent();
            divHallType.Visible = false;
        }
        if (chUserForCount.Checked)
        {
            divUserForCountItem.Visible = true;
            divUserForCount.Visible = true;
        }
        // else
        //BindDrpHall();


    }
    public void BindDropType()
    {
        // DataTable dt= TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "TypeDiscount" });
        if (rbTypeDiscount.SelectedValue == "2")
        {




            var query = from p in dttypeDiscount.AsEnumerable()
                        where p.Field<int>("Value") == 1
                        select new
                        {
                            Name = p.Field<string>("Name"),
                            Value = p.Field<int>("Value")
                        };




            //DataRow[] result = dt.Select("Value= 1");
            drpType.DataSource = query;
        }
        else
            drpType.DataSource = dttypeDiscount;
        drpType.DataTextField = "Name";
        drpType.DataValueField = "Value";

        drpType.DataBind();
        // drpType.Items.Insert(0, new ListItem("انتخاب کنید"));
    }
    public void BindChairType()
    {
        if (drpEvent.Value != null)
        {
            DataTable dt = new DataTable();
            dt = ChairType.SelectChairTypeForDiscount(Int32.Parse(drpEvent.Value.ToString()));
            chChairType.DataSource = dt;
            chChairType.DataTextField = "ChairTypeName";
            chChairType.DataValueField = "ChairTypeId";
            chChairType.DataBind();
        }

    }
    private void BindDrpEvent()
    {
        DataTable Dt_Event = null;
        Dt_Event = Event.SelectInfoForEvent(new object[] { "AdminId ", Function.GetIntegerValue(Session["Admin"].ToString()), "GetEvent", "1" });
        drpEvent.DataSource = Dt_Event;
        drpEvent.TextField = "EventName";
        drpEvent.ValueField = "EventId";
        drpEvent.DataBind();
        drpEvent.Items.Insert(0, new ListEditItem("انتخاب کنید", null));

    }
    //private void BindDrpHall()
    //{

    //    dtHallInfo = HallSansDate.GetHallSportsInfo();
    //    DataView view = new DataView(dtHallInfo);
    //    DataTable distinctValues = view.ToTable(true, "Name", "HallId");

    //    drpHall.DataSource = distinctValues;
    //    drpHall.TextField = "Name";
    //    drpHall.ValueField = "HallId";
    //    drpHall.DataBind();
    //    drpHall.Items.Insert(0, new ListEditItem("انتخاب کنید", null));

    //}
    private void BindDrpSans(Int32? EventId = null)
    {
        DataTable Dt_sans = Event.SelectInfoForEvent(new object[] { "AdminId ", Function.GetIntegerValue(Session["Admin"].ToString()), "EventId", Function.GetIntegerValue(EventId), "GetSans", "1" });
        drpSans.DataSource = Dt_sans;
        drpSans.TextField = "EventDayName";
        drpSans.ValueField = "EventDayId";
        drpSans.DataBind();
        drpSans.Items.Insert(0, new ListEditItem("انتخاب کنید", null));
        drpSans.Items.Insert(1, new ListEditItem("همه سانس ها", -1));

    }
   
    private void BindDrpBlock(Int32? EventId = null, Int32? SansId = null)
    {
        DataTable Dt_block = Event.SelectInfoForEvent(new object[] { "AdminId ", Function.GetIntegerValue(Session["Admin"].ToString()), "EventId", Function.GetIntegerValue(EventId), "EventDayId", Function.GetIntegerValue(SansId), "GetBlock", "1" });
        drpBlock.DataSource = Dt_block;
        drpBlock.TextField = "BlockName";
        drpBlock.ValueField = "BlockID";
        drpBlock.DataBind();
        drpBlock.Items.Insert(0, new ListEditItem("انتخاب کنید", null));
        drpBlock.Items.Insert(1, new ListEditItem("همه جایگاه ها", -1));

    }
    private void BindManager(Int32? EventId = null)
    {
        DataTable Dt_Admin = Manager.GetAdmines(Function.GetIntegerValue(EventId));
        if (Dt_Admin.Rows.Count > 0)
        {
            chAdmines.DataSource = Dt_Admin;
            chAdmines.DataTextField = "AdminName";
            chAdmines.DataValueField = "Id";
            chAdmines.DataBind();

        }


    }
    protected void drpEvent_SelectedIndexChanged(object sender, EventArgs e)
    {

        if (drpEvent.Value != null)
        {
            if (Int32.Parse(drpEvent.Value.ToString()) != -1)
            {
                divsans.Visible = true;
                if (rbTypeDiscount.SelectedValue == "1")
                    divChairType.Visible = false;
                else
                {
                    divChairType.Visible = true;
                    BindChairType();
                }
                BindDrpSans(Function.GetIntegerValue(Int32.Parse(drpEvent.Value.ToString()) == -1 ? null : drpEvent.Value));





            }
            else
            {
                divsans.Visible = false;


            }
            divCountPerson.Visible = false;
            chUser.Checked = false;
            chAdmin.Checked = false;
            for (int i = 0; i < rblTypeUse.Items.Count; i++)
            {
                rblTypeUse.Items[i].Selected = false;


            }
            if (drpType.SelectedValue == "1")
                rblTypeUse.Items[2].Attributes.Add("style", "display:none");
            else
                rblTypeUse.Items[2].Attributes.Add("style", "display:block");
            divListAdmin.Visible = false;
            if ((Request.QueryString["Id"] != null) && (Request.QueryString["Id"].Length > 0))
            {
                if (bool.Parse(dtinfo.Rows[0]["UsedForAdmin"].ToString()))
                    chAdmin.Checked = true;
                if (bool.Parse(dtinfo.Rows[0]["UsedForPublicUser"].ToString()))
                    chUser.Checked = true;
                if (chAdmin.Checked)
                {
                    divListAdmin.Visible = true;
                    foreach (DataRow row in dtAdmin.Rows)
                    {
                        foreach (ListItem item in chAdmines.Items)
                        {
                            if (item.Value == row["AdminId"].ToString())
                                item.Selected = true;
                        }

                    }

                }
                if (drpType.SelectedValue == "1")//نوع تخفیف =درصدی 
                    rblTypeUse.Items[2].Attributes.Add("style", "display:none");
                else
                    rblTypeUse.Items[2].Attributes.Add("style", "display:block");
                rblTypeUse.SelectedValue = Function.GetNullString(dtinfo.Rows[0]["TypeUse"]);
                if (rblTypeUse.SelectedValue == "2")
                    divCountPerson.Visible = true;
                else
                    divCountPerson.Visible = false;
            }
        }

    }
    protected void drpBlock_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpType.SelectedValue == "1")
            rblTypeUse.Items[2].Attributes.Add("style", "display:none");
        else
        {
            rblTypeUse.Items[2].Attributes.Add("style", "display:block");

            BindChairType();
        }

    }
    protected void drpSans_SelectedIndexChanged(object sender, EventArgs e)
    {

        if (drpSans.Value != null)
        {
            if ((Int32.Parse(drpSans.Value.ToString()) != -1) && (rbTypeDiscount.SelectedValue == "1"))
            {
                divBlock.Visible = true;
                BindDrpBlock(Function.GetIntegerValue(Int32.Parse(drpEvent.Value.ToString()) == -1 ? null : drpEvent.Value), Function.GetIntegerValue(Int32.Parse(drpSans.Value.ToString()) == -1 ? null : drpSans.Value));


            }
            else
            {
                divBlock.Visible = false;

            }
            if (drpType.SelectedValue == "1")
                rblTypeUse.Items[2].Attributes.Add("style", "display:none");
            else
            {
                BindChairType();
                rblTypeUse.Items[2].Attributes.Add("style", "display:block");
            }


        }

    }


    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        string message = "";

        if ((rbTypeDiscount.SelectedValue == "1") && (txtDiscountCode.Text.Length == 0))
            message += "<br/>کاربر گرامی ، کد تخفیف را وارد کنید .";

        if (drpType.SelectedValue == "1") //درصدی
            if (!(Int32.Parse(txtAmountDiscount.Text) > 0 && (Int32.Parse(txtAmountDiscount.Text) <= 100)))
            {
                message = "کاربر گرامی ، مقدار مجاز برای درصد تخفیف 1 تا 100 می باشد";


            }
        if ((!chAdmin.Checked) && (!chUser.Checked) && (rbTypeDiscount.SelectedValue == "1"))
            message += "<br/>" + "لطفا کاربران استفاده کننده از این تخفیف را مشخص کنید";


        string AdminList = "";
        bool AdminListselected = false;
        if ((chAdmines.Items.Count > 0) && (chAdmin.Checked))
        {
            AdminList = "<root>";

            foreach (ListItem item in chAdmines.Items)
            {
                if (item.Selected)
                {
                    AdminListselected = true;
                    AdminList += "<item><AdminId>" + item.Value + "</AdminId></item>";
                }


            }
            AdminList += "</root>";
        }
        string ChairTypeList = "";
        bool ChairTypeselected = true;
        if (rbTypeDiscount.SelectedValue == "2")//تخفیف روی نوع بلیت ها
        {
            ChairTypeselected = false;
            ChairTypeList = "<root>";
            foreach (ListItem item in chChairType.Items)
            {
                if (item.Selected)
                {
                    ChairTypeselected = true;
                    ChairTypeList += "<item><ChairTypeId>" + item.Value + "</ChairTypeId></item>";
                }


            }
            ChairTypeList += "</root>";


        }
        if ((rblDiscountFor.SelectedValue == "0") && !ChairTypeselected)
            message += "<br/>" + "کاربر گرامی ،نوع بلیت های مشمول تخفیف را مشخص کنید.";

     
        if (message.Length > 0)
        {
            MessageBox.Message = message;
            MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
            MessageBox.Visible = true;
            return;

        }
        if (!AdminListselected)
            chAdmin.Checked = false;
        if ((rblTypeUse.Items[0].Selected) || (rblTypeUse.Items[2].Selected))
            txtCount.Text = "0";



      


        DataRow Dr_Save = null;
        int CountForActiveDiscount = 0;
        if (chUserForCount.Checked)
            CountForActiveDiscount = Int32.Parse(txtUserForCount.Text);
        if (rblDiscountFor.SelectedValue == "0")//تخفیف روی برنامه
            Dr_Save = Portal.Discount.InsertRow(txtDiscountCode.Text, byte.Parse(drpType.SelectedValue), int.Parse(txtAmountDiscount.Text), Function.ConvertToMiladi(StartDate.Text), Function.ConvertToMiladi(EndDate.Text), (rblTypeUse.SelectedValue.ToString() == "") ? null : (byte?)byte.Parse(rblTypeUse.SelectedValue.ToString()), Int16.Parse(txtCount.Text), chActive.Checked, Int32.Parse(Session["Admin"].ToString()), Function.GetIntegerValue(drpEvent.Value == null ? null : Int32.Parse(drpEvent.Value.ToString()) == -1 ? null : drpEvent.Value), Function.GetIntegerValue(drpSans.Value == null ? null : Int32.Parse(drpSans.Value.ToString()) == -1 ? null : drpSans.Value), Function.GetIntegerValue(drpBlock.Value == null ? null : Int32.Parse(drpBlock.Value.ToString()) == -1 ? null : drpBlock.Value), chAdmin.Checked, chUser.Checked, txtTitle.Text, false, new object[] { "AdminList ", Function.GetNullString(AdminList), "Id", Function.GetIntegerValue(Request.QueryString["Id"]), "TypeDiscount", Function.GetIntegerValue(rbTypeDiscount.SelectedValue), "ChairTypeList", Function.GetNullString(ChairTypeList), "IsForUserGroup",chForUserGroup.Checked, "CountForUser", CountForActiveDiscount });
        else // تخفیف روی سالن

            Dr_Save = Portal.Discount.InsertRowForHall(txtDiscountCode.Text, byte.Parse(drpType.SelectedValue), int.Parse(txtAmountDiscount.Text), Function.ConvertToMiladi(StartDate.Text), Function.ConvertToMiladi(EndDate.Text), (rblTypeUse.SelectedValue.ToString() == "") ? null : (byte?)byte.Parse(rblTypeUse.SelectedValue.ToString()), Int16.Parse(txtCount.Text), chActive.Checked, Int32.Parse(Session["Admin"].ToString()), chAdmin.Checked, chUser.Checked, txtTitle.Text, rblHallType.Items[0].Selected ? true : false, rblHallType.Items[1].Selected ? true : false, chForUserGroup.Checked, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]), "TypeDiscount", Function.GetIntegerValue(rbTypeDiscount.SelectedValue), "IsForEncouragingMembership", chForEncouragingMembership.Checked, "DiscountForPlace", rblHallType.Items[2].Selected ? true : false, "DiscountForGarden", rblHallType.Items[3].Selected ? true : false, "DiscountForMead", rblHallType.Items[4].Selected ? true : false, "DiscountForCreativeHouse", rblHallType.Items[5].Selected ? true : false });

        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save[0]))
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit('{0}')", Dr_Save[1].ToString()), true);
            else

                ScriptManager.RegisterStartupScript(Page, typeof(Page), "alert", string.Format("fail('{0}')", Dr_Save[1].ToString()), true);
        }
    }
    protected void btnGenerateDiscount_Click(object sender, EventArgs e)
    {
        RandomString DiscountCode = new RandomString();
        txtDiscountCode.Text = DiscountCode.CharacterNumber(10);
    }
    protected void drpType_SelectedIndexChanged(object sender, EventArgs e)
    {
        divAmount.Visible = true;
        if (drpType.SelectedValue == "1")//نوع تخفیف =درصدی 
            rblTypeUse.Items[2].Attributes.Add("style", "display:none");
        else
            rblTypeUse.Items[2].Attributes.Add("style", "display:block");
        rblTypeUse.Items[0].Selected = rblTypeUse.Items[1].Selected = rblTypeUse.Items[2].Selected = false;
        divCountPerson.Visible = false;

    }
    protected void rblTypeUse_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rblTypeUse.SelectedValue == "2")
            divCountPerson.Visible = true;
        else
            divCountPerson.Visible = false;
        if (drpType.SelectedValue == "1")//نوع تخفیف =درصدی 
            rblTypeUse.Items[2].Attributes.Add("style", "display:none");
        else
            rblTypeUse.Items[2].Attributes.Add("style", "display:block");
        txtCount.Text = "0";
        if ((Request.QueryString["Id"] != null) && (Request.QueryString["Id"].Length > 0))
        {
            txtCount.Text = Function.GetNullString(dtinfo.Rows[0]["ValueTypeUse"]);
        }
    }

    public void BindData()
    {
        rbTypeDiscount.Enabled = false;
        rblDiscountFor.Enabled = false;
        rblHallType.Enabled = false;
        btnGenerateDiscount.Visible = false;
        divdiscountvalue.Visible = true;
        DataSet Dt_Discount = Portal.Discount.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        dtinfo = Dt_Discount.Tables[0];
        txtUserForCount.Text = dtinfo.Rows[0]["CountForUser"].ToString();
        if (Int32.Parse(dtinfo.Rows[0]["CountForUser"].ToString()) > 1)
            chUserForCount.Checked = true;
        dtAdmin = Dt_Discount.Tables[1];
        dtChairType = Dt_Discount.Tables[2];
        rbTypeDiscount.SelectedValue = dtinfo.Rows[0]["TypeDiscount"].ToString();
        if (dtinfo.Rows.Count > 0)
        {

            if (bool.Parse(dtinfo.Rows[0]["DiscountForHall"].ToString()) || bool.Parse(dtinfo.Rows[0]["DiscountForConferenceHall"].ToString()) || bool.Parse(dtinfo.Rows[0]["DiscountForPlace"].ToString()) || bool.Parse(dtinfo.Rows[0]["DiscountForMead"].ToString()) || bool.Parse(dtinfo.Rows[0]["DiscountForGarden"].ToString()) || bool.Parse(dtinfo.Rows[0]["DiscountForCreativeHouse"].ToString()))
            {
                if (bool.Parse(dtinfo.Rows[0]["DiscountForHall"].ToString()))
                {
                    rblHallType.Items[0].Selected = true;
                    rblHallType.Items[1].Selected = false;
                    rblHallType.Items[2].Selected = false;
                    rblHallType.Items[3].Selected = false;
                    rblHallType.Items[4].Selected = false;
                    rblHallType.Items[5].Selected = false;
                }
                else if (bool.Parse(dtinfo.Rows[0]["DiscountForConferenceHall"].ToString()))
                {
                    rblHallType.Items[0].Selected = false;
                    rblHallType.Items[1].Selected = true;
                    rblHallType.Items[2].Selected = false;
                    rblHallType.Items[3].Selected = false;
                    rblHallType.Items[4].Selected = false;
                    rblHallType.Items[5].Selected = false;
                }
                else if (bool.Parse(dtinfo.Rows[0]["DiscountForPlace"].ToString()))
                {
                    rblHallType.Items[0].Selected = false;
                    rblHallType.Items[1].Selected = false;
                    rblHallType.Items[2].Selected = true;
                    rblHallType.Items[3].Selected = false;
                    rblHallType.Items[4].Selected = false;
                    rblHallType.Items[5].Selected = false;
                }
                else if (bool.Parse(dtinfo.Rows[0]["DiscountForGarden"].ToString()))
                {
                    rblHallType.Items[0].Selected = false;
                    rblHallType.Items[1].Selected = false;
                    rblHallType.Items[2].Selected = false;
                    rblHallType.Items[3].Selected = true;
                    rblHallType.Items[4].Selected = false;
                    rblHallType.Items[5].Selected = false;
                }
                else if (bool.Parse(dtinfo.Rows[0]["DiscountForMead"].ToString()))
                {
                    rblHallType.Items[0].Selected = false;
                    rblHallType.Items[1].Selected = false;
                    rblHallType.Items[2].Selected = false;
                    rblHallType.Items[3].Selected = false;
                    rblHallType.Items[4].Selected = true;
                    rblHallType.Items[5].Selected = false;
                }
                else 
                {
                    rblHallType.Items[0].Selected = false;
                    rblHallType.Items[1].Selected = false;
                    rblHallType.Items[2].Selected = false;
                    rblHallType.Items[3].Selected = false;
                    rblHallType.Items[4].Selected = false;
                    rblHallType.Items[5].Selected = true;

                }

                rblDiscountFor.Items[1].Selected = true;
                rblDiscountFor.Items[0].Selected = false;
                divEvent.Visible = false;
                if (dtinfo.Rows[0]["TypeDiscount"].ToString() == "1")
                {
                    if (bool.Parse(dtinfo.Rows[0]["DiscountForPlace"].ToString()) || bool.Parse(dtinfo.Rows[0]["DiscountForGarden"].ToString()) || bool.Parse(dtinfo.Rows[0]["DiscountForCreativeHouse"].ToString()))
                        divForUserGroup.Visible = false;
                    else
                        divForUserGroup.Visible = true;
                    divForRegister.Visible = true;
                }

            }
            else
            {

                divEvent.Visible = true;
                rblDiscountFor.Items[0].Selected = true;
                rblDiscountFor.Items[1].Selected = false;
                BindDrpEvent();
                if (Function.GetNullString(dtinfo.Rows[0]["EventId"]).Length == 0)
                {
                    if (drpEvent.Items.Count > 1)
                        drpEvent.Items[1].Selected = true;
                }
                else
                    drpEvent.Value = Function.GetNullString(dtinfo.Rows[0]["EventId"]);
                BindDrpSans(drpEvent.Value == null ? null : Function.GetIntegerValue(Int32.Parse(drpEvent.Value.ToString()) == -1 ? null : drpEvent.Value));
                if (Function.GetNullString(dtinfo.Rows[0]["EventDayId"]).Length == 0)
                    drpSans.Items[1].Selected = true;
                else
                    drpSans.Value = Function.GetNullString(dtinfo.Rows[0]["EventDayId"]);

                BindDrpBlock(drpEvent.Value == null ? null : Function.GetIntegerValue(Int32.Parse(drpEvent.Value.ToString()) == -1 ? null : drpEvent.Value), drpSans.Value == null ? null : Function.GetIntegerValue(Int32.Parse(drpSans.Value.ToString()) == -1 ? null : drpSans.Value));

                if (dtinfo.Rows[0]["BlockId"].ToString().Length == 0)
                    drpBlock.Items[1].Selected = true;
                else
                    drpBlock.Value = Function.GetNullString(dtinfo.Rows[0]["BlockId"]);
                divsans.Visible = true;

                divBlock.Visible = true;
                drpEvent.Enabled = false;
                drpSans.Enabled = false;
                drpBlock.Enabled = false;
                chChairType.Enabled = false;
            }

            txtDiscountCode.Text = Function.GetNullString(dtinfo.Rows[0]["Code"]);
            drpType.SelectedValue = dtinfo.Rows[0]["Type"].ToString();
            //  if (drpType.SelectedValue == "1")//نوع تخفیف =درصدی 
            if (dtinfo.Rows[0]["TypeUse"].ToString() == "1") //تخفیف برای یک نفر
                rblTypeUse.Items[2].Attributes.Add("style", "display:none");
            else if (dtinfo.Rows[0]["TypeUse"].ToString() == "2")
                rblTypeUse.Items[2].Attributes.Add("style", "display:block");
            txtAmountDiscount.Text = Function.GetNullString(dtinfo.Rows[0]["AmountType"]);
            divForUserGroup.Visible = true;
            txtTitle.Text = dtinfo.Rows[0]["Title"].ToString();
            StartDate.Text = Function.GetNullString(dtinfo.Rows[0]["StartDate"]).Length > 0 ? Function.ConvertToShamsi(DateTime.Parse(Function.GetNullString(dtinfo.Rows[0]["StartDate"]))) : "";
            EndDate.Text = Function.GetNullString(dtinfo.Rows[0]["EndDate"]).Length > 0 ? Function.ConvertToShamsi(DateTime.Parse(Function.GetNullString(dtinfo.Rows[0]["EndDate"]))) : "";
            rblTypeUse.SelectedValue = Function.GetNullString(dtinfo.Rows[0]["TypeUse"]);
            txtCount.Text = Function.GetNullString(dtinfo.Rows[0]["ValueTypeUse"]);
            chAdmin.Checked = bool.Parse(dtinfo.Rows[0]["UsedForAdmin"].ToString());
            chUser.Checked = bool.Parse(dtinfo.Rows[0]["UsedForPublicUser"].ToString());
            chActive.Checked = bool.Parse(dtinfo.Rows[0]["IsActive"].ToString());
            chForUserGroup.Checked = bool.Parse(dtinfo.Rows[0]["IsForUserGroup"].ToString());
            chForEncouragingMembership.Checked = bool.Parse(dtinfo.Rows[0]["IsForEncouragingMembership"].ToString());
            if (chAdmin.Checked)
            {
                BindManager(Function.GetIntegerValue(drpEvent.Value == null ? null : Int32.Parse(drpEvent.Value.ToString()) == -1 ? null : drpEvent.Value));
                foreach (DataRow row in dtAdmin.Rows)
                {
                    foreach (ListItem item in chAdmines.Items)
                    {
                        if (item.Value == row["AdminId"].ToString())
                            item.Selected = true;
                    }

                }
                divListAdmin.Visible = true;
                foreach (DataRow row in dtAdmin.Rows)
                {
                    foreach (ListItem item in chAdmines.Items)
                    {
                        if (item.Value == row["AdminId"].ToString())
                            item.Selected = true;
                    }

                }
            }
            if (rblTypeUse.SelectedValue == "2")
                divCountPerson.Visible = true;
            else
                divCountPerson.Visible = false;
            if (dtinfo.Rows[0]["TypeDiscount"].ToString() == "1")//کد تخفیف
            {
                rbTypeDiscount.SelectedValue = "1";
                divCodeDiscount.Visible = true;
                divChairType.Visible = false;
                divUsedFor.Visible = true;
                divUsedCase.Visible = true;
                divCountPerson.Visible = true;
            }
            else
            {
                rbTypeDiscount.SelectedValue = "2";
                divCodeDiscount.Visible = false;
                divUsedFor.Visible = false;
                divUsedCase.Visible = false;
                divCountPerson.Visible = false;
                divBlock.Visible = false;
                if (rblDiscountFor.SelectedValue == "0")
                {
                    BindChairType();
                    foreach (DataRow row in dtChairType.Rows)
                    {
                        foreach (ListItem item in chChairType.Items)
                        {
                            if (item.Value == row["ChairTypeId"].ToString())
                                item.Selected = true;
                        }

                    }
                }
            }
        }
    }
    protected void chAdmin_CheckedChanged(object sender, EventArgs e)
    {
        if (chAdmin.Checked)
        {
            divListAdmin.Visible = true;
            BindManager(Function.GetIntegerValue(Int32.Parse(drpEvent.Value.ToString()) == -1 ? null : drpEvent.Value));
        }
        else
            divListAdmin.Visible = false;
    }



    protected void rbTypeDiscount_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rbTypeDiscount.SelectedValue == "1") //کد تخفیف
        {
            divCodeDiscount.Visible = true;
            divChairType.Visible = false;
            divUsedFor.Visible = true;
            divUsedCase.Visible = true;
            divCountPerson.Visible = true;
            divBlock.Visible = true;
            divForUserGroup.Visible = false;
            divUserForCount.Visible = false;
            drpType.DataSource = dttypeDiscount;
            drpType.DataBind();
            rblTypeUse.Items[2].Attributes.Add("style", "display:none");
            if (rblDiscountFor.SelectedValue == "1")//سالن های ورزشی
            {
                divEvent.Visible = divsans.Visible = divBlock.Visible = false;
                divForUserGroup.Visible = true;
                divForRegister.Visible = true;
            }

        }
        else
        {
            if (rblDiscountFor.SelectedValue == "1")//سالن های ورزشی
            {
                divEvent.Visible = divsans.Visible = divBlock.Visible = false;
                divForUserGroup.Visible = false;
                divForRegister.Visible = false;
            }
            if (dttypeDiscount != null)
            {
                var query = from p in dttypeDiscount.AsEnumerable()
                            where p.Field<int>("Value") == 1
                            select new
                            {
                                Name = p.Field<string>("Name"),
                                Value = p.Field<int>("Value")
                            };





                drpType.DataSource = query;
                drpType.DataBind();
            }
            divCodeDiscount.Visible = false;
            divUsedFor.Visible = false;
            divUsedCase.Visible = false;
            divCountPerson.Visible = false;
            divBlock.Visible = false;
            divChairType.Visible = false;
            divForUserGroup.Visible = true;
            divUserForCount.Visible = true;
        }
    }

    protected void rblDiscountFor_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rblDiscountFor.Items[0].Selected)//برنامه
        {
            divEvent.Visible = true;
            divForUserGroup.Visible = true;
            divForRegister.Visible = false;
            divHallType.Visible = false;
            if (rbTypeDiscount.Items[1].Selected)
                divUserForCount.Visible = true;
            else
                divUserForCount.Visible = false;
        }
        else
        {

            if (rblHallType.Items[2].Selected || rblHallType.Items[3].Selected || rblHallType.Items[5].Selected)
                divForUserGroup.Visible = false;
            else
                divForUserGroup.Visible = true;
            divEvent.Visible = false;
            divForRegister.Visible = true;
            divHallType.Visible = true;
            divUserForCount.Visible = false;
        }
        if (rblTypeUse.SelectedValue == "2")
            divCountPerson.Visible = true;
        else
            divCountPerson.Visible = false;

    }

    protected void DrpDays_SelectedIndexChanged(object sender, EventArgs e)
    {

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

    protected void chUserForCount_CheckedChanged(object sender, EventArgs e)
    {
        if (chUserForCount.Checked)
            divUserForCountItem.Visible = true;
        else
            divUserForCountItem.Visible = false;
    }
}
