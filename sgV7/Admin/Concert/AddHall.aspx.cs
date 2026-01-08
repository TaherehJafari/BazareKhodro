using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;

public partial class Admin_Concert_AddHall : System.Web.UI.Page
{
    private static int LevelAccess = -1;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            txtDescription.SettingsHtmlEditing.AllowFormElements = true;

            if (Request.QueryString.Count == 0)
                Response.Redirect("HallManage.aspx");

            BindCity();
            BindSubCity();
            if (Request.QueryString["ConsultingName"] != null)
            {
                txtName.Text = "زمانبندی حضور " + Request.QueryString["ConsultingName"];
                rblselectTypeHall.ClearSelection();
                rblselectTypeHall.Items[4].Selected = true;


            }
            //برای قابیلت های جدید اگر صفحه باشد باید در جدول 
            //pagedetail Enable
            // آن قابلیت را فعال و یا غیرفعال کرد و اگر دکمه ای بر روی فرم باشد باید در جدول
            //pageButton  Enable
            //آن قابلیت را فعال یا غیر فعال کرد
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))

            {

                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 84))
                    Response.Redirect("~/Admin/NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 84);
                    LevelAccess = Int32.Parse(dtpermisson.Rows[0]["LevelAccess"].ToString());
                    ViewState.Add("Permission", dtpermisson);
                    // btnAdd.Visible = Check(3);


                }
            }



            bool EnableForAdmin = (bool)Portal.Pages.SelectEnableStatus(84, 98, true).Rows[0][0];
            rblselectTypeHall.Items[1].Enabled = Check(98, EnableForAdmin);
            if (!rblselectTypeHall.Items[1].Enabled)
                rblselectTypeHall.Items[1].Attributes.Add("title", "این امکان برای شما فعال نمی باشد");

            EnableForAdmin = (bool)Portal.Pages.SelectEnableStatus(84, 107, true).Rows[0][0];
            rblselectTypeHall.Items[2].Enabled = Check(107, EnableForAdmin);
            if (!rblselectTypeHall.Items[2].Enabled)
                rblselectTypeHall.Items[2].Attributes.Add("title", "این امکان برای شما فعال نمی باشد");

            EnableForAdmin = (bool)Portal.Pages.SelectEnableStatus(84, 108, true).Rows[0][0];
            rblselectTypeHall.Items[3].Enabled = Check(108, EnableForAdmin);
            if (!rblselectTypeHall.Items[3].Enabled)
                rblselectTypeHall.Items[3].Attributes.Add("title", "این امکان برای شما فعال نمی باشد");

            EnableForAdmin = (bool)Portal.Pages.SelectEnableStatus(84, 115, true).Rows[0][0];
            rblselectTypeHall.Items[4].Enabled = Check(115, EnableForAdmin);
            if (!rblselectTypeHall.Items[4].Enabled)
                rblselectTypeHall.Items[4].Attributes.Add("title", "این امکان برای شما فعال نمی باشد");

            EnableForAdmin = (bool)Portal.Pages.SelectEnableStatus(84, 128, true).Rows[0][0];
            rblselectTypeHall.Items[5].Enabled = Check(128, EnableForAdmin);
            if (!rblselectTypeHall.Items[5].Enabled)
                rblselectTypeHall.Items[5].Attributes.Add("title", "این امکان برای شما فعال نمی باشد");

            EnableForAdmin = (bool)Portal.Pages.SelectEnableStatus(84, 140, true).Rows[0][0];
            rblselectTypeHall.Items[6].Enabled = Check(140, EnableForAdmin);
            if (!rblselectTypeHall.Items[6].Enabled)
                rblselectTypeHall.Items[6].Attributes.Add("title", "این امکان برای شما فعال نمی باشد");

            EnableForAdmin = (bool)Portal.Pages.SelectEnableStatus(84, 129, true).Rows[0][0];
            rblselectTypeHall.Items[0].Enabled = Check(129, EnableForAdmin);
            if (!rblselectTypeHall.Items[0].Enabled)
                rblselectTypeHall.Items[0].Attributes.Add("title", "این امکان برای شما فعال نمی باشد");

            EnableForAdmin = (bool)Portal.Pages.SelectEnableStatus(84, 149, true).Rows[0][0];
            rblselectTypeHall.Items[7].Enabled = Check(149, EnableForAdmin);
            if (!rblselectTypeHall.Items[7].Enabled)
                rblselectTypeHall.Items[7].Attributes.Add("title", "این امکان برای شما فعال نمی باشد");

            EnableForAdmin = (bool)Portal.Pages.SelectEnableStatus(84, 153, true).Rows[0][0];
            rblselectTypeHall.Items[8].Enabled = Check(153, EnableForAdmin);
            if (!rblselectTypeHall.Items[8].Enabled)
                rblselectTypeHall.Items[8].Attributes.Add("title", "این امکان برای شما فعال نمی باشد");


            if (!rblselectTypeHall.Items[0].Enabled)
            {
                rblselectTypeHall.Items[0].Selected = false;
                rblselectTypeHall.Items[1].Selected = true;
            }


            if (rblselectTypeHall.Items[0].Selected)//concert
            {
                divDecor.Visible = true;
                divSport.Visible = false;
                divIsInstallmentPayment.Visible = false;
                divReserveByLogin.Visible = false;
                divPosIp.Visible = false;
                divPosTerminal.Visible = false;


            }
            else if (rblselectTypeHall.Items[1].Selected || rblselectTypeHall.Items[7].Selected) //ورزشی و میعاد شبانه
            {
                divDecor.Visible = false;
                divSport.Visible = true;
                divIsInstallmentPayment.Visible = true;
                divReserveByLogin.Visible = true;
                divPosIp.Visible = false;
                divPosTerminal.Visible = false;
                if (rblselectTypeHall.Items[7].Selected)
                {
                    divPosIp.Visible = true;
                    divPosTerminal.Visible = true;

                }

            }
            else if (rblselectTypeHall.Items[2].Selected) //استخر
            {
                divDecor.Visible = false;
                divSport.Visible = true;
                divIsInstallmentPayment.Visible = false;
                divReserveByLogin.Visible = true;
                divPosIp.Visible = false;
                divPosTerminal.Visible = false;

            }
            else if (rblselectTypeHall.Items[3].Selected) //اجتماعات
            {
                divDecor.Visible = false;
                divSport.Visible = true;
                divIsInstallmentPayment.Visible = true;
                divReserveByLogin.Visible = true;
                divPaymentByOrder.Visible = true;
                divPosIp.Visible = false;
                divPosTerminal.Visible = false;
            }
            else if (rblselectTypeHall.Items[4].Selected) //جدول زمانبندی مشاوره
            {
                divDecor.Visible = false;
                divSport.Visible = true;
                divIsInstallmentPayment.Visible = false;
                divReserveByLogin.Visible = true;
                divPosIp.Visible = true;
                divPosTerminal.Visible = true;

            }
            else if (rblselectTypeHall.Items[5].Selected || rblselectTypeHall.Items[6].Selected || rblselectTypeHall.Items[8].Selected) //جدول زمانبندی اماکن تفریحی و باغ های بانوان  وخانه خلاقیت
            {
                divDecor.Visible = false;
                divSport.Visible = false;
                divIsInstallmentPayment.Visible = false;
                divReserveByLogin.Visible = true;
                divGetInfo.Visible = true;
                divForEncouragingMembership.Visible = true;
                divPosIp.Visible = true;
                divPosTerminal.Visible = true;
            }
            

            if ((Request.QueryString["Id"] != null && Request.QueryString["Id"].Length != 0) && (Int32.Parse(Request.QueryString["Type"].ToString()) != -1) && (Request.QueryString["PageIndex"] != null && Int32.Parse(Request.QueryString["PageIndex"].ToString()) == -1))
                BindData();

            //if (Request.QueryString["ConsultingId"] != null)
            //{
            //    BindDataConsultant();
            //}
            else //روی دکمه ثبت زیر شاخه  کلیک کرده
            {
                if (Request.QueryString["Type"].ToString() == "1")//مکان
                {
                    divName.Visible = divDes.Visible = true;
                    divAddress.Visible = divActive.Visible = divCity.Visible = divSubCity.Visible = divkoroki.Visible = divTel.Visible = divDecor.Visible = pnlTypeHall.Visible = false;
                    rblType.SelectedValue = Request.QueryString["Type"].ToString();

                }
                else if (Request.QueryString["Type"].ToString() == "2")//سالن
                {

                    divName.Visible = divActive.Visible = divDes.Visible = pnlTypeHall.Visible = true;
                    divAddress.Visible = divCity.Visible = divSubCity.Visible = divkoroki.Visible = divTel.Visible = false;
                    rblType.SelectedValue = Request.QueryString["Type"].ToString();
                    if (Request.QueryString["ConsultingId"] != null)
                    {
                        rblType.Items[0].Enabled = false;
                        rblselectTypeHall.Items[0].Enabled = rblselectTypeHall.Items[1].Enabled = rblselectTypeHall.Items[2].Enabled = rblselectTypeHall.Items[3].Enabled = false;
                        rblselectTypeHall.Items[4].Selected = true;
                        divDecor.Visible = false;
                        divSport.Visible = true;
                        divIsInstallmentPayment.Visible = false;
                        divReserveByLogin.Visible = true;
                        if (Request.QueryString["HallSansId"] != "0")
                            BindDataConsultant();
                    }


                }
                else
                {
                    divName.Visible = divActive.Visible = divDes.Visible = true;
                    divAddress.Visible = divCity.Visible = divSubCity.Visible = divkoroki.Visible = divTel.Visible = true;



                }

            }
            if ((LevelAccess == 1) || (LevelAccess == 3) || (LevelAccess == 7))//سالن های ورزشی
            {
                rblselectTypeHall.Items[0].Enabled = rblselectTypeHall.Items[2].Enabled = false;
                divDecor.Visible = false;
                divSport.Visible = true;
                divIsInstallmentPayment.Visible = true;
                divReserveByLogin.Visible = true;
                if (LevelAccess == 1 || LevelAccess==7)
                {
                    rblselectTypeHall.Items[1].Selected = true;
                    rblselectTypeHall.Items[3].Enabled = false;
                    divPaymentByOrder.Visible = false;
                }

                else if (LevelAccess == 3)
                {
                    rblselectTypeHall.Items[3].Selected = true;
                    rblselectTypeHall.Items[1].Enabled = false;
                    divPaymentByOrder.Visible = true;
                }
            }


        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {

        DataRow Dr_Save = null;

        if (chIsInstallmentPayment.Checked)
            rblselectTypeHall.Items[3].Selected = true;
        //if (chISCounselingCenters.Checked)
        //    rblselectTypeHall.Items[4].Selected = true;

        if (((Request.QueryString["HallId"] != null) || (Request.QueryString["Id"] != null && Request.QueryString["Id"].Length != 0)) && (Int32.Parse(Request.QueryString["Type"].ToString()) != -1))
        {
            if (Int32.Parse(Request.QueryString["PageIndex"].ToString()) != -1)//insert
            {
                if (Int32.Parse(rblType.SelectedValue.ToString()) == 1)//ساخت مکان زیر مجموعه مکان
                    Dr_Save = Hall.InsertRow2(txtName.Text, txtDescription.Html, Int16.Parse(rblType.SelectedValue), Int32.Parse(Request.QueryString["Id"].ToString()), (chISCounselingCenters.Checked) ? Int16.Parse(rblselectTypeHall.SelectedValue) : (Int16?)null, null, true, Int32.Parse(Session["Admin"].ToString()), null, null, new object[] { "IsActive", true, "HallIsLessChair", true });
                else //ساخت سالن زیر مجموعه مکان
                    Dr_Save = Hall.InsertRow2(txtName.Text, txtDescription.Html, Int16.Parse(rblType.SelectedValue), Request.QueryString["ConsultingId"] == null ? Int32.Parse(Request.QueryString["Id"].ToString()) : Int32.Parse(Request.QueryString["HallId"]), Int16.Parse(rblselectTypeHall.SelectedValue), Function.GetInteger16Value(rbGender.SelectedValue), Function.GetBooleanValue(chBuyByLogin.Checked), Int32.Parse(Session["Admin"].ToString()), Function.GetBooleanValue(chIsInstallmentPayment.Checked), Function.GetIntegerValue(Request.QueryString["ConsultingId"]), new object[] { "HallSpecialtyId", Function.GetIntegerValue(Request.QueryString["HallSpecialtyId"]) ,   "IsActive", Function.GetBooleanValue(chActive.Checked ? 1 : 0), "HallIsLessChair", ((rblselectTypeHall.SelectedValue == "1" || rblselectTypeHall.SelectedValue == "2" || rblselectTypeHall.SelectedValue == "3" || rblselectTypeHall.SelectedValue == "4" || rblselectTypeHall.SelectedValue == "5" || rblselectTypeHall.SelectedValue == "6" || rblselectTypeHall.SelectedValue == "7") ? true : Function.GetBooleanValue(chHallType.Checked ? 1 : 0)), "ReceiveCustomerInfoSeparately", chReceiveCustomerInfoSeparately.Checked, "IsActiveEncouragingMembership", chForEncouragingMembership.Checked,"IpForPos", txtIP.Text,"PosTerminal",txtTerminal.Text });
            }
            else
            {
                if (Int32.Parse(rblType.SelectedValue.ToString()) == 1)//ویرایش مکان
                                                                       //  Dr_Save = Hall.InsertRow(txtName.Text, txtDescription.Html, Int16.Parse(rblType.SelectedValue), Int32.Parse(Request.QueryString["Id"].ToString()), new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });  // 4 برای مشاوره
                    Dr_Save = Hall.InsertRow(txtName.Text, txtAddress.Text, txtTel.Text, txtkoroki.Text, chActive.Checked, chHallType.Checked,  txtDescription.Html, Int16.Parse(rblType.SelectedValue), (chISCounselingCenters.Checked == true) ? 4 : (Int16?)null, Int16.Parse(rbGender.SelectedValue), Function.GetBooleanValue(chBuyByLogin.Checked), Int32.Parse(Session["Admin"].ToString()), null, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]), "cityId", ddlCity.SelectedValue, "subcityId", ddlSubCity.SelectedValue, "IsBuyWithOrder",chPaymentByOrder.Checked });

                else

                {
                    if(Request.QueryString["HallSansId"]!=null && Request.QueryString["HallSansId"]!="0") //ویرایش سانس مشاور
                        Dr_Save = Hall.InsertRow(txtName.Text, txtAddress.Text, txtTel.Text, txtkoroki.Text, chActive.Checked, chHallType.Checked,  txtDescription.Html, Int16.Parse(rblType.SelectedValue), Int16.Parse(rblselectTypeHall.SelectedValue), Int16.Parse(rbGender.SelectedValue), chBuyByLogin.Checked, Int32.Parse(Session["Admin"].ToString()), Function.GetBooleanValue(chIsInstallmentPayment.Checked), new object[] { "cityId", ddlCity.SelectedValue, "subcityId", ddlSubCity.SelectedValue, "Id", Function.GetIntegerValue(Request.QueryString["HallSansId"]), "IsBuyWithOrder", chPaymentByOrder.Checked });
                    else
                    Dr_Save = Hall.InsertRow(txtName.Text, txtAddress.Text, txtTel.Text, txtkoroki.Text, chActive.Checked, chHallType.Checked,  txtDescription.Html, Int16.Parse(rblType.SelectedValue), Int16.Parse(rblselectTypeHall.SelectedValue), Int16.Parse(rbGender.SelectedValue), chBuyByLogin.Checked, Int32.Parse(Session["Admin"].ToString()), Function.GetBooleanValue(chIsInstallmentPayment.Checked), new object[] {"cityId", ddlCity.SelectedValue, "subcityId", ddlSubCity.SelectedValue, "Id", Function.GetIntegerValue(Request.QueryString["Id"]), "IsBuyWithOrder", chPaymentByOrder.Checked , "ReceiveCustomerInfoSeparately",chReceiveCustomerInfoSeparately.Checked , "IsActiveEncouragingMembership", chForEncouragingMembership.Checked, "IpForPos", txtIP.Text, "PosTerminal", txtTerminal.Text });
                }
                // Dr_Save = Hall.InsertRow(txtName.Text, txtDescription.Html, Int16.Parse(rblType.SelectedValue), Int32.Parse(Request.QueryString["Id"].ToString()), new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]), "IsActive", Function.GetBooleanValue(chActive.Checked?1:0), "HallIsLessChair", Function.GetBooleanValue(chHallType.Checked?1:0) });

            }
        }
        else //ثبت سالن بدون تعلق به مکان و ثبت مکان
            Dr_Save = Hall.InsertRow(txtName.Text, txtAddress.Text, txtTel.Text, txtkoroki.Text, chActive.Checked, (rblType.SelectedValue == "1" ? true : (rblselectTypeHall.SelectedValue == "1" || rblselectTypeHall.SelectedValue == "2" || rblselectTypeHall.SelectedValue == "3" || rblselectTypeHall.SelectedValue == "4" || rblselectTypeHall.SelectedValue=="5" || rblselectTypeHall.SelectedValue == "6" || rblselectTypeHall.SelectedValue == "7") ? true : chHallType.Checked),  txtDescription.Html, Int16.Parse(rblType.SelectedValue), ((rblType.SelectedValue == "1") && chISCounselingCenters.Checked == false ? null : (chISCounselingCenters.Checked == true) ? 4 : Function.GetInteger16Value(rblselectTypeHall.SelectedValue)), (rbGender.SelectedValue == "") ? null : Function.GetInteger16Value(rbGender.SelectedValue), Function.GetBooleanValue(chBuyByLogin.Checked), Int32.Parse(Session["Admin"].ToString()), Function.GetBooleanValue(chIsInstallmentPayment.Checked), new object[] { "cityId", ddlCity.SelectedValue, "subcityId", ddlSubCity.SelectedValue, "Id", Function.GetIntegerValue(Request.QueryString["Id"]), "IsBuyWithOrder", chPaymentByOrder.Checked, "ReceiveCustomerInfoSeparately", chReceiveCustomerInfoSeparately.Checked,"IsActiveEncouragingMembership", chForEncouragingMembership.Checked, "IpForPos", txtIP.Text, "PosTerminal", txtTerminal.Text });
        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save[0]))
            {
                if (Request.QueryString["ConsultingId"] != null)
                {
                    if (Request.QueryString["HallSansId"] != null && Request.QueryString["HallSansId"] != "0") //ویرایش سانس مشاور
                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", "SuccessSubmit()", true);
                    else
                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessRedirect('{0}','{1}')", Request.QueryString["ConsultingId"], Request.QueryString["HallId"]), true);
                }



                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit('{0}')", "ثبت رکورد با موفقیت انجام شد"), true);
            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);


    }
    #region BindCity
    public void BindCity()
    {
        try
        {

            var ProvinceVar = Portal.Province.SelectParent(0); //Isfahan=4
            ddlCity.DataSource = ProvinceVar;
            ddlCity.DataTextField = "Name";
            ddlCity.DataValueField = "Id";
            ddlCity.DataBind();
            // ddlCity.Items.Insert(0, new ListItem("انتخاب کنید", ""));


        }
        catch { }
    }
    #endregion BindCity
    #region BindSubCity
    public void BindSubCity()
    {
        try
        {

            var ProvinceVar = Portal.Province.SelectParent(Int32.Parse(ddlCity.SelectedValue));
            ddlSubCity.DataSource = ProvinceVar;
            ddlSubCity.DataTextField = "Name";
            ddlSubCity.DataValueField = "Id";
            ddlSubCity.DataBind();
            ddlSubCity.Items.Insert(0, new ListItem("انتخاب کنید", ""));


        }
        catch { }
    }
    #endregion BindSubCity
    protected void ddlCity_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindSubCity();
    }
    public void BindData()
    {
        //---------------------باز شدن صفحه ویرایش سالن---------------------

        DataTable dt = Hall.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        txtName.Text = dt.Rows[0]["Name"].ToString();
        txtAddress.Text = dt.Rows[0]["Address"].ToString();
        txtTel.Text = dt.Rows[0]["Tell"].ToString();
        txtDescription.Html = dt.Rows[0]["Description"].ToString();
        txtkoroki.Text = dt.Rows[0]["HallMap"].ToString();
        if (dt.Rows[0]["IsActive"].ToString().Length > 0)
            if (Convert.ToBoolean(dt.Rows[0]["IsActive"].ToString()) == true)
            {
                chActive.Checked = true;
            }
        rblType.SelectedValue = dt.Rows[0]["Type"].ToString();
        rblType.Enabled = false;
        rblselectTypeHall.SelectedValue = dt.Rows[0]["HallType"].ToString();
        rblselectTypeHall.Enabled = false;
        rbGender.SelectedValue = dt.Rows[0]["Gender"].ToString();
        chBuyByLogin.Checked = Convert.ToBoolean(dt.Rows[0]["ReserveByLogin"].ToString());
        chIsInstallmentPayment.Checked = Convert.ToBoolean(dt.Rows[0]["IsInstallmentPayment"].ToString());
        chPaymentByOrder.Checked= Convert.ToBoolean(dt.Rows[0]["IsBuyWithOrder"].ToString());
        chISCounselingCenters.Checked = dt.Rows[0]["HallType"].ToString() == "4" ? true : false;
        chActive.Checked = Convert.ToBoolean(dt.Rows[0]["IsActive"].ToString());
        chReceiveCustomerInfoSeparately.Checked = Function.GetNotNullBooleanValue(dt.Rows[0]["ReceiveCustomerInfoSeparately"].ToString());
        chForEncouragingMembership.Checked= Function.GetNotNullBooleanValue(dt.Rows[0]["IsActiveEncouragingMembership"].ToString());
        txtIP.Text = dt.Rows[0]["IpForPos"].ToString();
        txtTerminal.Text= dt.Rows[0]["TerminalId"].ToString();
        if ((dt.Rows[0]["Type"].ToString() == "1") && (dt.Rows[0]["IdParent"].ToString() == "0"))//مکان
        {
            divDecor.Visible = pnlTypeHall.Visible = false;
            divIsCounselingCenters.Visible = divActive.Visible = true;
            divGetInfo.Visible = false;
            divForEncouragingMembership.Visible = false;
            divPosIp.Visible = false;
            divPosTerminal.Visible = false;

        }
        else if ((dt.Rows[0]["Type"].ToString() == "1") && (dt.Rows[0]["IdParent"].ToString() != "0"))//مکان
        {
            pnlTypeHall.Visible = false;
            divName.Visible = divDes.Visible = true;
            divAddress.Visible = divCity.Visible = divSubCity.Visible = divkoroki.Visible = divTel.Visible = divDecor.Visible = divReserveByLogin.Visible =divGetInfo.Visible=divForEncouragingMembership.Visible= divPaymentByOrder.Visible = false;
            divActive.Visible = divIsCounselingCenters.Visible = true;
            divPosIp.Visible = false;
            divPosTerminal.Visible = false;
        }
        else if ((dt.Rows[0]["Type"].ToString() == "2") && (dt.Rows[0]["IdParent"].ToString() != "0"))//مکان
        {
            divName.Visible = divDes.Visible = divActive.Visible = pnlTypeHall.Visible = true;
            divAddress.Visible = divCity.Visible = divSubCity.Visible = divkoroki.Visible = divTel.Visible=divGetInfo.Visible=divForEncouragingMembership.Visible= divPaymentByOrder.Visible = false;
            if (dt.Rows[0]["HallType"].ToString() == "1")//ورزشی

                divDecor.Visible=divGetInfo.Visible=divForEncouragingMembership.Visible= divPaymentByOrder.Visible = false;
            else
                divDecor.Visible = divReserveByLogin.Visible = true;
            divPosIp.Visible = false;
            divPosTerminal.Visible = false;
        }
        else
            divActive.Visible = divDecor.Visible = true;

        if (dt.Rows[0]["HallType"].ToString() == "1" || dt.Rows[0]["HallType"].ToString() == "7")//ورزشی و میعاد شبانه
        {
            divSport.Visible = true;
            divIsInstallmentPayment.Visible = true;
            divDecor.Visible = false;
            divReserveByLogin.Visible = true;
            divGetInfo.Visible = false;
            divForEncouragingMembership.Visible = false;
            divPaymentByOrder.Visible = false;
            divPosIp.Visible = false;
            divPosTerminal.Visible = false;
            if (dt.Rows[0]["HallType"].ToString() == "7")
            {
                divPosIp.Visible = true;
                divPosTerminal.Visible = true;
            }


        }
        else if (dt.Rows[0]["HallType"].ToString() == "4")// مشاوره
        {
            divSport.Visible = true;
            divDecor.Visible = false;
            divGetInfo.Visible = false;
            divForEncouragingMembership.Visible = false;
            divPaymentByOrder.Visible = false;
            divPosIp.Visible = true;
            divPosTerminal.Visible = true;
        }
        else if (dt.Rows[0]["HallType"].ToString() == "3")//سالن اجتماعات
        {
            divSport.Visible = false;
            divDecor.Visible = false;
            divReserveByLogin.Visible = true;
            divIsInstallmentPayment.Visible = true;
            divPaymentByOrder.Visible = true;
            divGetInfo.Visible = false;
            divForEncouragingMembership.Visible = false;
            divPosIp.Visible = false;
            divPosTerminal.Visible = false;
        }
        else if (dt.Rows[0]["HallType"].ToString() == "5" || dt.Rows[0]["HallType"].ToString() == "6" || dt.Rows[0]["HallType"].ToString() == "8")//اماکن تفریحی و باغ بانوان و خانه خلاقیت
        {
            divGetInfo.Visible = true;
            divForEncouragingMembership.Visible = true;
            divReserveByLogin.Visible = true;
            divDecor.Visible = false;
            divSport.Visible = false;
            divIsInstallmentPayment.Visible = false;
            divPaymentByOrder.Visible = false;
            divPosIp.Visible = true;
            divPosTerminal.Visible = true;

        }
       
        ddlCity.SelectedValue = dt.Rows[0]["CityId"].ToString();
        chHallType.Checked = Convert.ToBoolean(dt.Rows[0]["HallIsLessChair"].ToString());


        BindSubCity();
        string selectCity = dt.Rows[0]["SubCityId"].ToString();
        ddlSubCity.SelectedValue = selectCity;

    }

    public void BindDataConsultant()
    {
        //---------------------باز شدن صفحه ویرایش سالن---------------------

        DataTable dt = Hall.SelectRow(Convert.ToInt32(Request.QueryString["HallSansId"]));
        txtName.Text = dt.Rows[0]["Name"].ToString();
        txtDescription.Html = dt.Rows[0]["Description"].ToString();
        rbGender.SelectedValue = dt.Rows[0]["Gender"].ToString();
        chBuyByLogin.Checked = Convert.ToBoolean(dt.Rows[0]["ReserveByLogin"].ToString());
        chActive.Checked = Convert.ToBoolean(dt.Rows[0]["IsActive"].ToString());


    }

    protected void rblType_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rblType.SelectedValue == "1") //1 is place
        {
            divDecor.Visible = pnlTypeHall.Visible = false;
            divIsCounselingCenters.Visible = true;

        }
        else
        {
            divDecor.Visible = pnlTypeHall.Visible = true;
            divIsCounselingCenters.Visible = false;

        }
    }



    protected void rblselectTypeHall_SelectedIndexChanged(object sender, EventArgs e)
    {
        System.Threading.Thread.Sleep(500);
        if (rblselectTypeHall.Items[0].Selected)//concert
        {
            divDecor.Visible = true;
            divSport.Visible = false;
            divIsInstallmentPayment.Visible = false;
            divReserveByLogin.Visible = false;
            divGetInfo.Visible = false;
            divForEncouragingMembership.Visible = false;
            divPaymentByOrder.Visible = false;
            divPosIp.Visible = false;
            divPosTerminal.Visible = false;

        }
        else if (rblselectTypeHall.Items[1].Selected || rblselectTypeHall.Items[7].Selected) //ورزشی و میعاد شبانه
        {
            divDecor.Visible = false;
            divSport.Visible = true;
            divIsInstallmentPayment.Visible = true;
            divReserveByLogin.Visible = true;
            divGetInfo.Visible = false;
            divForEncouragingMembership.Visible = false;
            divPaymentByOrder.Visible = false;
            divPosIp.Visible = false;
            divPosTerminal.Visible = false;
            if (rblselectTypeHall.Items[7].Selected)
            {
                divPosIp.Visible = true;
                divPosTerminal.Visible = true;
            }

        }
        else if (rblselectTypeHall.Items[2].Selected) //استخر
        {
            divDecor.Visible = false;
            divSport.Visible = true;
            divIsInstallmentPayment.Visible = false;
            divReserveByLogin.Visible = true;
            divGetInfo.Visible = false;
            divForEncouragingMembership.Visible = false;
            divPaymentByOrder.Visible = false;
            divPosIp.Visible = false;
            divPosTerminal.Visible = false;

        }
        else if (rblselectTypeHall.Items[3].Selected) //اجتماعات
        {
            divDecor.Visible = false;
            divSport.Visible = true;
            divIsInstallmentPayment.Visible = true;
            divReserveByLogin.Visible = true;
            divPaymentByOrder.Visible = true;
            divGetInfo.Visible = false;
            divForEncouragingMembership.Visible = false;
            divPosIp.Visible = false;
            divPosTerminal.Visible = false;
        }
        else if (rblselectTypeHall.Items[4].Selected) //جدول زمانبندی مشاوره
        {
            divDecor.Visible = false;
            divSport.Visible = true;
            divIsInstallmentPayment.Visible = false;
            divReserveByLogin.Visible = true;
            divGetInfo.Visible = false;
            divForEncouragingMembership.Visible = false;
            divPaymentByOrder.Visible = false;
            divPosIp.Visible = true;
            divPosTerminal.Visible = true;

        }
        else if (rblselectTypeHall.Items[5].Selected || rblselectTypeHall.Items[6].Selected || rblselectTypeHall.Items[8].Selected) //جدول زمانبندی اماکن و باغ بانوان و خانه خلاقیت
        {
            divDecor.Visible = false;
            divSport.Visible = false;
            divIsInstallmentPayment.Visible = false;
            divReserveByLogin.Visible = true;
            divGetInfo.Visible = true;
            divForEncouragingMembership.Visible = true;
            divPaymentByOrder.Visible = false;
            divPosIp.Visible = true;
            divPosTerminal.Visible = true;

        }
    }

    protected bool Check(int ButtonId, bool CheckForSysAdmin)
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




    
}