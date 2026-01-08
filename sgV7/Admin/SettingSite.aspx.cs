using Portal;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_SettingSite : System.Web.UI.Page
{
    protected void Page_PreInit(object sender, EventArgs e)
    {
        if (!ChecKUser())
            return;
        this.MasterPageFile = Session["Theme"].ToString();

    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            ChecKUser();
            if ((Session["IsSysAdmin"] != null) && (!bool.Parse(Session["IsSysAdmin"].ToString())))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 36))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 36);
                    ViewState.Add("Permission", dtpermisson);
                    btnSubmit.Visible = Check(3); 
                }
            }
            BindDrop();
            lblDashbord.Text = "Dashbord";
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
    public void BindDrop()
    {
        string Type = ConfigurationManager.AppSettings["Type"].ToString();

        DataTable dt = Portal.TbPublic.SelectAll(null, null, null, null, "PageSetting", true);
        RpPage.DataSource = dt;

        DataTable Price = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "Price","Active","True" });
        if (Price.Rows.Count > 0)
        {
            rdPrice.DataSource = Price;
            rdPrice.DataTextField = "Name";
            rdPrice.DataValueField = "Value";
            rdPrice.DataBind();
            DataRow[] dtPrice = Price.Select("Value1=True");
            rdPrice.SelectedValue = dtPrice[0]["Value"].ToString();
        }
        DataTable DateFormat = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "DateFormat" });
        if (DateFormat.Rows.Count > 0)
        {
            rbDateFormat.DataSource = DateFormat;
            rbDateFormat.DataTextField = "Name";
            rbDateFormat.DataValueField = "Value";
            rbDateFormat.DataBind();
            DataRow[] dtDateFormat = DateFormat.Select("Value1=True");
            rbDateFormat.SelectedValue = dtDateFormat[0]["Value"].ToString();
        }
        DataTable SenfSetting = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "SenfSetting" });
        if (SenfSetting.Rows.Count > 0)
        {
            rbSenfSetting.DataSource = SenfSetting;
            rbSenfSetting.DataTextField = "Name";
            rbSenfSetting.DataValueField = "Value";
            rbSenfSetting.DataBind();
            DataRow[] drMobileSetting = SenfSetting.Select("Value1=True");
            rbSenfSetting.SelectedValue = drMobileSetting[0]["Value"].ToString();
        }
        DataTable AddLogo = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "AddLogo" });
        if (AddLogo.Rows.Count > 0)
        {
            rdbAddLogo.DataSource = AddLogo;
            rdbAddLogo.DataTextField = "Name";
            rdbAddLogo.DataValueField = "Value";
            rdbAddLogo.DataBind();
            DataRow[] drLogo = AddLogo.Select("Value1=True");
            rdbAddLogo.SelectedValue = drLogo[0]["Value"].ToString();
        }
        DataTable MobileFormat = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "MobileFormat" });
        if (MobileFormat.Rows.Count > 0)
        {
            rbMobileFormat.DataSource = MobileFormat;
            rbMobileFormat.DataTextField = "Name";
            rbMobileFormat.DataValueField = "Value";
            rbMobileFormat.DataBind();
            DataRow[] drMobileFormat = MobileFormat.Select("Value1=True");
            rbMobileFormat.SelectedValue = drMobileFormat[0]["Value"].ToString();
        }
        RpPage.DataBind();
        if (Type == "6" || Type == "1")//فروشگاه
        {
            PlcShop.Visible = true;
            divSenf.Visible = true;
            //--------------------

            //---------------------         

            DataTable dtsmsorder = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "ActiveUser" });
            if (dtsmsorder.Rows.Count > 0)
                ChbActiveUser.Checked = Convert.ToBoolean(dtsmsorder.Rows[0]["Value1"].ToString());

            DataTable PrivateUser = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "PrivateUser" });
            if (PrivateUser.Rows.Count > 0)
                ChbPrivateShop.Checked = Convert.ToBoolean(PrivateUser.Rows[0]["Value1"].ToString());

            DataTable CategorySetting = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "CategorySettingTree" });
            if (CategorySetting.Rows.Count > 0)
                chbCategorySetting.Checked = Convert.ToBoolean(CategorySetting.Rows[0]["Value1"].ToString());

            DataTable CategorySettingSearch = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "CategorySettingSearch" });
            if (CategorySettingSearch.Rows.Count > 0)
                ChebCategorySetiingSearch.Checked = Convert.ToBoolean(CategorySettingSearch.Rows[0]["Value1"].ToString());

            DataTable OrderPercent = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "OrderPercent" });
            if (OrderPercent.Rows.Count > 0)
                txtOrderPercent.Text = OrderPercent.Rows[0]["Value1"].ToString();
        }

        DataTable InstallmentPaymentPercent = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "InstallmentPaymentPercent" });
        if (InstallmentPaymentPercent.Rows.Count > 0)
            txtInstallmentPaymentPercent.Text = InstallmentPaymentPercent.Rows[0]["Value1"].ToString();
        //--------------------
        DataTable dtSiteSetting = Portal.SiteSetting.SelectRow();
        if (dtSiteSetting.Rows.Count > 0)
        {
            hfId.Value = dtSiteSetting.Rows[0]["Id"].ToString();
            txtSiteName.Text = dtSiteSetting.Rows[0]["SiteName"].ToString();
            txtName.Text = dtSiteSetting.Rows[0]["Name"].ToString();
            txtLastName.Text = dtSiteSetting.Rows[0]["LastName"].ToString();
            txtTell.Text = dtSiteSetting.Rows[0]["Tell"].ToString();
            txtpostcode.Text = dtSiteSetting.Rows[0]["PostCode"].ToString();
            txtAddress.Text = dtSiteSetting.Rows[0]["Address"].ToString();
            txtKeyword.Text = dtSiteSetting.Rows[0]["KeyWord"].ToString();
            txtMetaDescription.Text = dtSiteSetting.Rows[0]["MetaDescription"].ToString();
            txtEconomicCode.Text= dtSiteSetting.Rows[0]["EconomicCode"].ToString();
            txtRegistrationNumber.Text= dtSiteSetting.Rows[0]["EconomicCode"].ToString();
            txtNationalIDcard.Text= dtSiteSetting.Rows[0]["NationalIDcard"].ToString();
            txtPagerRedirectUser.Text= dtSiteSetting.Rows[0]["PagerRedirectUser"].ToString();
            if (txtPagerRedirectUser.Text == "")
                txtPagerRedirectUser.Text = "Dashbord";

            txtGild.Text = dtSiteSetting.Rows[0]["Gild"].ToString();
            txtInstallPaymentCount.Text= dtSiteSetting.Rows[0]["InstallPaymentCount"].ToString();
            txtInstallmentPaymentPercent.Text = dtSiteSetting.Rows[0]["InstallmentPaymentPercent"].ToString();
            txtReserveCredieByFish.Text = dtSiteSetting.Rows[0]["ReservationCredit"].ToString();
            chIsReagent.Checked = Convert.ToBoolean(dtSiteSetting.Rows[0]["IsReagent"]);
            chReagentIsRequired.Checked = Convert.ToBoolean(dtSiteSetting.Rows[0]["ReagentIsRequired"]);
            //chReagentEditable.Checked = Convert.ToBoolean(dtSiteSetting.Rows[0]["ReagentEditable"]);
            //txtReagentPercent.Text = dtSiteSetting.Rows[0]["ReagentPercent"].ToString();
            chbProductDesigner.Checked = Function.GetNotNullBooleanValue(dtSiteSetting.Rows[0]["ProductDesigner"].ToString());
            txtCountCancel.Text= dtSiteSetting.Rows[0]["CancelTicketCount"].ToString();
            //if (chIsReagent.Checked)
            //    dvReagent.Visible = true;

        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            string data = "";
            string payment = string.Empty;
            foreach (RepeaterItem item in RpPage.Items)
            {
                HiddenField hfid = (HiddenField)item.FindControl("hfKey");
                RadioButtonList rp = (RadioButtonList)item.FindControl("rdSetting");
                PlaceHolder Pc = (PlaceHolder)item.FindControl("plcDetail");
                PlaceHolder plcTicket = (PlaceHolder)item.FindControl("plcTicket");

                if (rp.Visible)
                {
                    string St = null;
                    string STicket = null;
                    string Stype = null;

                    if (Pc.Visible == true)
                    {
                        TextBox txtDetail = (TextBox)Pc.FindControl("txtDetail");
                        St = txtDetail.Text;

                        if (plcTicket.Visible)
                        {
                            DropDownList drpSortBy = (DropDownList)plcTicket.FindControl("drpSortBy");
                            DropDownList drpSortType = (DropDownList)plcTicket.FindControl("drpSortType");
                            STicket = drpSortBy.SelectedValue + "-" + drpSortType.SelectedValue;
                        }
                    }
                    data += "<it><Id>" + rp.SelectedValue + "</Id><key>" + hfid.Value + "</key><v1>" + St + "</v1><desc>" + STicket + "</desc></it>";
                }
                //else
                //{
                //    CheckBoxList lstChk = (CheckBoxList)Pc.FindControl("chkSetting");
                //    foreach(ListItem chk in lstChk.Items)
                //    {
                //        if (chk.Selected)
                //            payment += chk.Value + ",";
                //    }
                //}
            }

            if (data != null)
                Portal.TbPublic.UpdateActive("<root>" + data + "</root>");//, payment);

            Portal.TbPublic.InsertRow("", rdPrice.SelectedValue, "", "", "Price", "", null, new object[] { });
            Portal.TbPublic.InsertRow("", rbDateFormat.SelectedValue, "", "", "DateFormat", "", null, new object[] { });
            Portal.TbPublic.InsertRow("", rbMobileFormat.SelectedValue, "", "", "MobileFormat", "", null, new object[] { });
            Portal.TbPublic.InsertRow("", rbSenfSetting.SelectedValue, "", "", "SenfSetting", "", null, new object[] { });
            Portal.TbPublic.InsertRow("", rdbAddLogo.SelectedValue, "", "", "AddLogo", "", null, new object[] { });

            Portal.TbPublic.InsertAttribute(ChbActiveUser.Checked.ToString(), "", "ActiveUser", new object[] { });
            Portal.TbPublic.InsertAttribute(ChbPrivateShop.Checked.ToString(), "", "PrivateUser", new object[] { });
            Portal.TbPublic.InsertAttribute(chbCategorySetting.Checked.ToString(), "", "CategorySettingTree", new object[] { });
            Portal.TbPublic.InsertAttribute(ChebCategorySetiingSearch.Checked.ToString(), "", "CategorySettingSearch", new object[] { });
            Portal.TbPublic.InsertAttribute(txtOrderPercent.Text, "", "OrderPercent", new object[] { });
           // Portal.TbPublic.InsertAttribute(txtInstallmentPaymentPercent.Text, "", "InstallmentPaymentPercent", new object[] { });

            int? Id = null;
            if (hfId.Value != "")
            {
                Id = Convert.ToInt32(hfId.Value);
            }

            DataRow Dr_Save = Portal.SiteSetting.InsertRow(txtSiteName.Text, new object[] { "name", txtName.Text, "lastname", txtLastName.Text, "tell", txtTell.Text,
                "postCode", txtpostcode.Text, "address", txtAddress.Text,"EconomicCode",txtEconomicCode.Text,"RegistrationNumber",txtRegistrationNumber.Text,"NationalIDcard",
                txtNationalIDcard.Text, "KeyWord", txtKeyword.Text, "MetaDescription", txtMetaDescription.Text, "Gild",
                Function.GetNullString(txtGild.Text.Replace("/",".")), "IsReagent", chIsReagent.Checked, "ReagentIsRequired", chReagentIsRequired.Checked,
                "ProductDesigner", chbProductDesigner.Checked, "Id", Id, "PagerRedirectUser",txtPagerRedirectUser.Text ,"ReservationCredit",txtReserveCredieByFish.Text,
                "InstallPaymentCount",Int16.Parse(txtInstallPaymentCount.Text),"InstallmentPaymentPercent", Function.GetNullString(txtInstallmentPaymentPercent.Text.Replace("/",".")),
                "CancelTicketCount",txtCountCancel.Text==string.Empty?0:Int32.Parse(txtCountCancel.Text)});

            if (Dr_Save != null)
            {
                if (Convert.ToBoolean(Dr_Save[0]))
                {
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("Showalert('{0}')", "  ثبت رکورد با موفقیت انجام شده است"), true);
                }
                else
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("Showalert('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("Showalert('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);

        }
        catch(Exception ex)
        { }

    }
    protected void RpPage_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            DataTable dt = null;
            dt = Portal.TbPublic.SelectAll(null, null, new object[] { "Keyword", DataBinder.Eval(e.Item.DataItem, "value1"), "Active", true });
            string Type = ConfigurationManager.AppSettings["Type"].ToString();
            if(Type=="4" && DataBinder.Eval(e.Item.DataItem, "value1").ToString().ToLower()=="payment")//concert
                dt = Portal.TbPublic.SelectAll(null, null, new object[] { "Keyword", "ConcertPayment", "Active", true });
            RadioButtonList rd = (RadioButtonList)e.Item.FindControl("rdSetting");
            //if (DataBinder.Eval(e.Item.DataItem, "value1").ToString() == "Payment")
            //{
            //    CheckBoxList lstChk = (CheckBoxList)e.Item.FindControl("chkSetting");
            //    lstChk.DataSource = dt;
            //    lstChk.DataTextField = "Name";
            //    lstChk.DataValueField = "Value";
            //    lstChk.DataBind();
            //    rd.Visible = false;
            //    foreach (ListItem chk in lstChk.Items)
            //    {
            //        if (dt.Select("Active=true AND value=" + chk.Value).FirstOrDefault() != null)
            //        {
            //            chk.Selected = true;
            //        }
            //    }
            //}
            //else
            {
                rd.Visible = true;
                rd.DataSource = dt;
                rd.DataTextField = "Name";
                rd.DataValueField = "Value";
                rd.DataBind();

                foreach (ListItem value in rd.Items)
                {
                    if (value.Value == dt.Select("Active=true")[0]["value"].ToString())
                    {
                        value.Selected = true;
                        if ((DataBinder.Eval(e.Item.DataItem, "value1")).ToString() == "Category")
                        {
                            PlaceHolder pc = (PlaceHolder)e.Item.FindControl("plcDetail");

                            if (dt.Select("Active=true")[0]["value"].ToString() == "2" || dt.Select("Active=true")[0]["value"].ToString() == "3")
                            {
                                pc.Visible = true;
                                Label lblDetail = (Label)pc.FindControl("lblDetail");
                                lblDetail.Text = "تعداد کالا";
                                TextBox txtDetail = (TextBox)pc.FindControl("txtDetail");
                                txtDetail.Text = dt.Select("Active=true")[0]["value1"].ToString();
                            }
                        }

                        if ((DataBinder.Eval(e.Item.DataItem, "value1")).ToString() == "TicketLst")
                        {
                            PlaceHolder pc = (PlaceHolder)e.Item.FindControl("plcDetail");
                            pc.Visible = true;

                            PlaceHolder plcTicket = (PlaceHolder)e.Item.FindControl("plcTicket");
                            plcTicket.Visible = true;

                            Label lblDetail = (Label)pc.FindControl("lblDetail");
                            lblDetail.Text = "تعداد تیکت";
                            TextBox txtDetail = (TextBox)pc.FindControl("txtDetail");
                            txtDetail.Text = dt.Select("Active=true")[0]["value1"].ToString();

                            DropDownList drpSortBy = (DropDownList)plcTicket.FindControl("drpSortBy");
                            DataTable Dt_Section = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "SectionView" });
                            if (Dt_Section.Rows.Count > 0)
                            {
                                drpSortBy.DataSource = Dt_Section;
                                drpSortBy.DataTextField = "Name";
                                drpSortBy.DataValueField = "Value";
                                drpSortBy.DataBind();
                                drpSortBy.SelectedIndex = 0;
                            }

                            DropDownList drpSortType = (DropDownList)plcTicket.FindControl("drpSortType");

                            if (!string.IsNullOrEmpty(dt.Select("Active=true")[0]["Description"].ToString()))
                            {
                                drpSortBy.SelectedValue = dt.Select("Active=true")[0]["Description"].ToString().Split('-')[0];
                                drpSortType.SelectedValue = dt.Select("Active=true")[0]["Description"].ToString().Split('-')[1];
                            }
                        }
                    }
                }
            }
        }
    }
    protected void rdSetting_SelectedIndexChanged(object sender, EventArgs e)
    {
        HiddenField hfKey = (HiddenField)((System.Web.UI.WebControls.ListControl)(sender)).Parent.FindControl("hfKey");

        if (hfKey.Value == "Category")
        {
            PlaceHolder plc = (PlaceHolder)((System.Web.UI.WebControls.ListControl)(sender)).Parent.FindControl("plcDetail");

            if (((System.Web.UI.WebControls.ListControl)(sender)).SelectedValue == "1")
            {
                plc.Visible = false;
            }
            else
            {
                plc.Visible = true;
                Label lblDetail = (Label)plc.FindControl("lblDetail");
                lblDetail.Text = "تعداد کالا";
            }
        }
    }
    protected void chIsReagent_CheckedChanged(object sender, EventArgs e)
    {
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
    }
}

