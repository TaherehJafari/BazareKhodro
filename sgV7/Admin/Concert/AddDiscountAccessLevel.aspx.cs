using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;
using DevExpress.Web;
using System.Text;

public partial class Admin_Concert_AddDiscountAccessLevel : System.Web.UI.Page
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
            if (Request.QueryString["DiscountId"] == null)
                Response.Redirect("DiscountHallAccess.aspx");
            dttypeDiscount = TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "TypeDiscount" });
            if ((Request.QueryString["Id"] != null) && (Request.QueryString["Id"].Length > 0))
            {

                BindData();

            }
            else
                dtinfo = null;

            BindDrpHall();

        }



    }
    private void BindDrpHall()
    {

        dtHallInfo = HallSansDate.GetHallSportsInfo(new object[] { "HallType", Request.QueryString["HallType"] }) ;
        DataView view = new DataView(dtHallInfo);
        DataTable distinctValues = view.ToTable(true, "Name", "HallId");

        drpHall.DataSource = distinctValues;
        drpHall.TextField = "Name";
        drpHall.ValueField = "HallId";
        drpHall.DataBind();
        drpHall.Items.Insert(0, new ListEditItem("انتخاب کنید", null));

    }

    private void BindDrpHallSportInfo()
    {
        DataTable Dt_HallSport = dtHallInfo.Select("HallId=" + drpHall.SelectedItem.Value).CopyToDataTable();
        DataView view = new DataView(Dt_HallSport);
        DataTable distinctValues = view.ToTable(true, "HallSportInfoId", "RangeTime");
        drpHallSportInfo.DataSource = distinctValues;
        drpHallSportInfo.TextField = "RangeTime";
        drpHallSportInfo.ValueField = "HallSportInfoId";
        drpHallSportInfo.DataBind();
        drpHallSportInfo.Items.Insert(0, new ListEditItem("انتخاب کنید", null));
        if (distinctValues.Rows.Count > 1)
            drpHallSportInfo.Items.Insert(1, new ListEditItem("همه بازه زمانی ها", -1));
        if (dtinfo != null && dtinfo.Rows[0]["HallSportInfoId"].ToString().Length > 0)
        {
            drpHallSportInfo.Value = Function.GetNullString(dtinfo.Rows[0]["HallSportInfoId"]);

        }


        else
            drpHallSportInfo.Items[0].Selected = true;


    }
    private void BindDrpHallSans()
    {

        DataTable Dt_HallSans = null;
        if (drpHallSportInfo.SelectedItem.Value == null || drpHallSportInfo.SelectedItem.Value.ToString() == "-1")
            divHallSans.Visible = false;

        else
        {
            Dt_HallSans = dtHallInfo.Select("HallId=" + drpHall.SelectedItem.Value + "and HallSportInfoId=" + drpHallSportInfo.SelectedItem.Value).CopyToDataTable();
            DataView view = new DataView(Dt_HallSans);
            DataTable distinctValues = view.ToTable(true, "HallSansId", "SansTime");


            chHallSans.DataSource = distinctValues;
            chHallSans.TextField = "SansTime";
            chHallSans.ValueField = "HallSansId";
            chHallSans.DataBind();

            BindDropDays();


            //lbModels.DataSource = distinctValues;
            //lbModels.DataBind();

            //drpHallSans.Items.Insert(0, new ListEditItem("انتخاب کنید", null));
            //if (distinctValues.Rows.Count > 1)
            //    drpHallSans.Items.Insert(1, new ListEditItem("همه سانس ها", -1));
            //if (dtinfo != null && dtinfo.Rows[0]["HallSansId"].ToString().Length > 0)
            //    drpHallSans.Value = Function.GetNullString(dtinfo.Rows[0]["HallSansId"]);
            //else
            //    drpHallSans.Items[0].Selected = true;
        }


    }

    private void BindDropDays()
    {
        DataTable dt = Portal.EnumHelper.EnumToDataTableByResource(typeof(Portal.EnumHelper.EnumDayOfWeek));
        ChlistDay.DataSource = dt;
        ChlistDay.TextField = "Desc";
        ChlistDay.ValueField = "Id";
        ChlistDay.DataBind();


    }
    protected void drpHall_SelectedIndexChanged(object sender, EventArgs e)
    {

        if (drpHall.Value != null)
        {
            if (Int32.Parse(drpHall.Value.ToString()) != -1)
            {
                divHallSportInfo.Visible = true;
                drpHallSportInfo.DataSource = null;
                drpHallSportInfo.DataBind();
                BindDrpHallSportInfo();
            }
            else
            {
                divHallSportInfo.Visible = false;
            }

        }
        else
        {
            drpHallSportInfo.SelectedItem.Value = null;
            divHallSportInfo.Visible = false;
            //  drpHallSans.SelectedItem.Value = null;
            divHallSans.Visible = false;
            divDays.Visible = false;
            //SelectedDate.Text = "";
            // divDate.Visible = false;

        }

    }

    protected void drpHallSportInfo_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpHallSportInfo.Value != null)
        {

            divHallSans.Visible = true;
            divDays.Visible = true;
            // divDate.Visible = true;
            chHallSans.DataSource = null;
            chHallSans.DataBind();
            BindDrpHallSans();

        }
        else
        {
            divHallSans.Visible = false;
            divDays.Visible = false;
            // divDate.Visible = false;
            //SelectedDate.Text = "";
            //DrpDays.Items[0].Selected = true;

        }
    }


    protected void drpHallSans_SelectedIndexChanged(object sender, EventArgs e)
    {
        divDays.Visible = true;
        //divDate.Visible = true;

    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        string message = "";



        if (drpHall.Value == null)
            message += "<br/>" + "کاربر گرامی :سالن مورد نظر برای اعمال کد تخفیف را مشخص کنید";

        if (drpHallSportInfo.Value == null)
            message += "<br/>" + "کاربر گرامی : دوره مورد نظر برای اعمال کد تخفیف را مشخص کنید";



        if (message.Length > 0)
        {
            MessageBox.Message = message;
            MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
            MessageBox.Visible = true;
            return;

        }

        string SelectedDate = null;
        string HallSans = null;
        string DayId = null;
        StringBuilder listDate = new StringBuilder();
        StringBuilder listdays = new StringBuilder();
        int CountSetDate = 0;
       
        StringBuilder listSans = new StringBuilder();
        listSans.Append("<root>");
        for (int i = 0; i < chHallSans.Items.Count; i++)
        {
            if (chHallSans.Items[i].Selected)
                listSans.Append("<Item><HallSansId>" + chHallSans.Items[i].Value.ToString() + "</HallSansId></Item>");

        }
        listSans.Append("</root>");
        HallSans = listSans.ToString();

       
        listDate.Append("<root>");
        listdays.Append("<root>");
        for (int sansId = 0; sansId < chHallSans.Items.Count; sansId++)
        {
            if (chHallSans.Items[sansId].Selected)

                for (int i = 0; i < ChlistDay.Items.Count; i++)
                {
                    if (ChlistDay.Items[i].Selected)
                    {
                        listdays.Append("<Item><HallSansId>" + chHallSans.Items[sansId].Value.ToString() + "</HallSansId><DayId>" + ChlistDay.Items[i].Value.ToString() + "</DayId></Item>");
                        switch (i)
                        {
                            case 0:
                                if (txtdpSat.Text.Length > 0)
                                {

                                    string[] strDate = txtdpSat.Text.Split(',');

                                    for (int j = 0; j < strDate.Length; j++)
                                    {
                                        if (strDate[j].Length > 0)
                                        {
                                            string str = strDate[j].Substring(0, 4) + "/" + strDate[j].Substring(5, 2) + "/" + strDate[j].Substring(8, 2);
                                            listDate.Append("<Item><HallSansId>" + chHallSans.Items[sansId].Value.ToString() + "</HallSansId><DayId>" + i.ToString() + "</DayId><SansDate>" + str + "</SansDate></Item>");
                                        }

                                    }


                                }
                                else
                                    listDate.Append("<Item><HallSansId>" + chHallSans.Items[sansId].Value.ToString() + "</HallSansId><DayId>" + i.ToString() + "</DayId><SansDate>0</SansDate></Item>");

                                break;
                            case 1:
                                if (txtdpSun.Text.Length > 0)
                                {

                                    string[] strDate = txtdpSun.Text.Split(',');

                                    for (int j = 0; j < strDate.Length; j++)
                                    {
                                        if (strDate[j].Length > 0)
                                        {
                                            string str = strDate[j].Substring(0, 4) + "/" + strDate[j].Substring(5, 2) + "/" + strDate[j].Substring(8, 2);
                                            listDate.Append("<Item><HallSansId>" + chHallSans.Items[sansId].Value.ToString() + "</HallSansId><DayId>" + i.ToString() + "</DayId><SansDate>" + str + "</SansDate></Item>");
                                        }

                                    }

                                }
                                else
                                    listDate.Append("<Item><HallSansId>" + chHallSans.Items[sansId].Value.ToString() + "</HallSansId><DayId>" + i.ToString() + "</DayId><SansDate>0</SansDate></Item>");

                                break;
                            case 2:
                                if (txtdpMon.Text.Length > 0)
                                {

                                    string[] strDate = txtdpMon.Text.Split(',');

                                    for (int j = 0; j < strDate.Length; j++)
                                    {
                                        if (strDate[j].Length > 0)
                                        {
                                            string str = strDate[j].Substring(0, 4) + "/" + strDate[j].Substring(5, 2) + "/" + strDate[j].Substring(8, 2);
                                            listDate.Append("<Item><HallSansId>" + chHallSans.Items[sansId].Value.ToString() + "</HallSansId><DayId>" + i.ToString() + "</DayId><SansDate>" + str + "</SansDate></Item>");
                                        }

                                    }

                                }
                                else
                                    listDate.Append("<Item><HallSansId>" + chHallSans.Items[sansId].Value.ToString() + "</HallSansId><DayId>" + i.ToString() + "</DayId><SansDate>0</SansDate></Item>");

                                break;
                            case 3:
                                if (txtdpTue.Text.Length > 0)
                                {

                                    string[] strDate = txtdpTue.Text.Split(',');

                                    for (int j = 0; j < strDate.Length; j++)
                                    {
                                        if (strDate[j].Length > 0)
                                        {
                                            string str = strDate[j].Substring(0, 4) + "/" + strDate[j].Substring(5, 2) + "/" + strDate[j].Substring(8, 2);
                                            listDate.Append("<Item><HallSansId>" + chHallSans.Items[sansId].Value.ToString() + "</HallSansId><DayId>" + i.ToString() + "</DayId><SansDate>" + str + "</SansDate></Item>");
                                        }

                                    }

                                }
                                else
                                    listDate.Append("<Item><HallSansId>" + chHallSans.Items[sansId].Value.ToString() + "</HallSansId><DayId>" + i.ToString() + "</DayId><SansDate>0</SansDate></Item>");

                                break;
                            case 4:
                                if (txtdpWed.Text.Length > 0)
                                {

                                    string[] strDate = txtdpWed.Text.Split(',');

                                    for (int j = 0; j < strDate.Length; j++)
                                    {
                                        if (strDate[j].Length > 0)
                                        {
                                            string str = strDate[j].Substring(0, 4) + "/" + strDate[j].Substring(5, 2) + "/" + strDate[j].Substring(8, 2);
                                            listDate.Append("<Item><HallSansId>" + chHallSans.Items[sansId].Value.ToString() + "</HallSansId><DayId>" + i.ToString() + "</DayId><SansDate>" + str + "</SansDate></Item>");
                                        }

                                    }

                                }
                                else
                                    listDate.Append("<Item><HallSansId>" + chHallSans.Items[sansId].Value.ToString() + "</HallSansId><DayId>" + i.ToString() + "</DayId><SansDate>0</SansDate></Item>");


                                break;
                            case 5:
                                if (txtdpThu.Text.Length > 0)
                                {

                                    string[] strDate = txtdpThu.Text.Split(',');

                                    for (int j = 0; j < strDate.Length; j++)
                                    {
                                        if (strDate[j].Length > 0)
                                        {
                                            string str = strDate[j].Substring(0, 4) + "/" + strDate[j].Substring(5, 2) + "/" + strDate[j].Substring(8, 2);
                                            listDate.Append("<Item><HallSansId>" + chHallSans.Items[sansId].Value.ToString() + "</HallSansId><DayId>" + i.ToString() + "</DayId><SansDate>" + str + "</SansDate></Item>");
                                        }

                                    }

                                }
                                else
                                    listDate.Append("<Item><HallSansId>" + chHallSans.Items[sansId].Value.ToString() + "</HallSansId><DayId>" + i.ToString() + "</DayId><SansDate>0</SansDate></Item>");

                                break;

                            default:
                                if (txtdpFri.Text.Length > 0)
                                {

                                    string[] strDate = txtdpFri.Text.Split(',');

                                    for (int j = 0; j < strDate.Length; j++)
                                    {
                                        if (strDate[j].Length > 0)
                                        {
                                            string str = strDate[j].Substring(0, 4) + "/" + strDate[j].Substring(5, 2) + "/" + strDate[j].Substring(8, 2);
                                            listDate.Append("<Item><HallSansId>" + chHallSans.Items[sansId].Value.ToString() + "</HallSansId><DayId>" + i.ToString() + "</DayId><SansDate>" + str + "</SansDate></Item>");
                                        }

                                    }

                                }
                                else
                                    listDate.Append("<Item><HallSansId>" + chHallSans.Items[sansId].Value.ToString() + "</HallSansId><DayId>" + i.ToString() + "</DayId><SansDate>0</SansDate></Item>");
                                break;
                        }
                    }

                }
        }
        listDate.Append("</root>");
        listdays.Append("</root>");
        if (listDate.ToString() == "<root></root>")
            SelectedDate = null;
        else
            SelectedDate = listDate.ToString();
        DayId = listdays.ToString();






        #region old
        //string SelectedDate = null;
        //string HallSans = null;
        //string DayId = null;
        //StringBuilder listDate = new StringBuilder();
        //StringBuilder listdays = new StringBuilder();
        //int CountSetDate = 0;
        //if ((chkSel.Checked) || (drpHallSportInfo.Value == null || Int32.Parse(drpHallSportInfo.Value.ToString()) == -1))//همه سانس ها
        //{
        //    HallSans = null;
        //    if (chDays.Checked)//همه روزهای هفته
        //    {


        //        listDate.Append("<root>");
        //        listdays.Append("<root>");
        //        for (int i = 0; i < ChlistDay.Items.Count; i++)
        //        {
        //            if (ChlistDay.Items[i].Selected)
        //            {

        //                switch (i)
        //                {
        //                    case 0:
        //                        if (dpSat.Text.Length > 0)
        //                        {
        //                            listDate.Append("<Item><DayId>" + i.ToString() + "</DayId><SansDate>" + Function.ConvertToMiladi(dpSat.Text).ToString() + "</SansDate></Item>");
        //                            CountSetDate++;
        //                        }
        //                        listdays.Append("<Item><DayId>" + i.ToString() + "</DayId></Item>");

        //                        break;
        //                    case 1:
        //                        if (dpSun.Text.Length > 0)
        //                        {
        //                            listDate.Append("<Item><DayId>" + i.ToString() + "</DayId><SansDate>" + Function.ConvertToMiladi(dpSun.Text).ToString() + "</SansDate></Item>");
        //                            CountSetDate++;
        //                        }
        //                        listdays.Append("<Item><DayId>" + i.ToString() + "</DayId></Item>");


        //                        break;
        //                    case 2:
        //                        if (dpMon.Text.Length > 0)
        //                        {
        //                            listDate.Append("<Item><DayId>" + i.ToString() + "</DayId><SansDate>" + Function.ConvertToMiladi(dpMon.Text).ToString() + "</SansDate></Item>");
        //                            CountSetDate++;
        //                        }
        //                        listdays.Append("<Item><DayId>" + i.ToString() + "</DayId></Item>");

        //                        break;
        //                    case 3:
        //                        if (dpTue.Text.Length > 0)
        //                        {
        //                            listDate.Append("<Item><DayId>" + i.ToString() + "</DayId><SansDate>" + Function.ConvertToMiladi(dpTue.Text).ToString() + "</SansDate></Item>");
        //                            CountSetDate++;
        //                        }
        //                        listdays.Append("<Item><DayId>" + i.ToString() + "</DayId></Item>");

        //                        break;
        //                    case 4:
        //                        if (dpWed.Text.Length > 0)
        //                        {
        //                            listDate.Append("<Item><DayId>" + i.ToString() + "</DayId><SansDate>" + Function.ConvertToMiladi(dpWed.Text).ToString() + "</SansDate></Item>");
        //                            CountSetDate++;
        //                        }
        //                        listdays.Append("<Item><DayId>" + i.ToString() + "</DayId></Item>");


        //                        break;
        //                    case 5:
        //                        if (dpThu.Text.Length > 0)
        //                        {
        //                            listDate.Append("<Item><DayId>" + i.ToString() + "</DayId><SansDate>" + Function.ConvertToMiladi(dpThu.Text).ToString() + "</SansDate></Item>");
        //                            CountSetDate++;
        //                        }
        //                        listdays.Append("<Item><DayId>" + i.ToString() + "</DayId></Item>");

        //                        break;

        //                    default:
        //                        if (dpFri.Text.Length > 0)
        //                        {
        //                            listDate.Append("<Item><DayId>" + i.ToString() + "</DayId><SansDate>" + Function.ConvertToMiladi(dpFri.Text).ToString() + "</SansDate></Item>");
        //                            CountSetDate++;
        //                        }
        //                        listdays.Append("<Item><DayId>" + i.ToString() + "</DayId></Item>");

        //                        break;
        //                }
        //            }

        //        }
        //        listDate.Append("</root>");
        //        listdays.Append("</root>");
        //        if (CountSetDate == 0) //همه تاریخ ها
        //        {
        //            DayId = null;
        //            SelectedDate = null;
        //        }
        //        else
        //        {
        //            SelectedDate = listDate.ToString();
        //            DayId = listdays.ToString();
        //        }

        //    }
        //    else //روزهای خاصی از هفته
        //    {
        //        listDate.Append("<root>");
        //        listdays.Append("<root>");
        //        for (int i = 0; i < ChlistDay.Items.Count; i++)
        //        {
        //            if (ChlistDay.Items[i].Selected)
        //            {
        //                listdays.Append("<Item><DayId>" + ChlistDay.Items[i].Value.ToString() + "</DayId></Item>");
        //                switch (i)
        //                {
        //                    case 0:
        //                        if (dpSat.Text.Length > 0)

        //                            listDate.Append("<Item><DayId>" + i.ToString() + "</DayId><SansDate>" + Function.ConvertToMiladi(dpSat.Text).ToString() + "</SansDate></Item>");

        //                        break;
        //                    case 1:
        //                        if (dpSun.Text.Length > 0)
        //                            listDate.Append("<Item><DayId>" + i.ToString() + "</DayId><SansDate>" + Function.ConvertToMiladi(dpSun.Text).ToString() + "</SansDate></Item>");

        //                        break;
        //                    case 2:
        //                        if (dpMon.Text.Length > 0)

        //                            listDate.Append("<Item><DayId>" + i.ToString() + "</DayId><SansDate>" + Function.ConvertToMiladi(dpMon.Text).ToString() + "</SansDate></Item>");

        //                        break;
        //                    case 3:
        //                        if (dpTue.Text.Length > 0)

        //                            listDate.Append("<Item><DayId>" + i.ToString() + "</DayId><SansDate>" + Function.ConvertToMiladi(dpTue.Text).ToString() + "</SansDate></Item>");

        //                        break;
        //                    case 4:
        //                        if (dpWed.Text.Length > 0)

        //                            listDate.Append("<Item><DayId>" + i.ToString() + "</DayId><SansDate>" + Function.ConvertToMiladi(dpWed.Text).ToString() + "</SansDate></Item>");

        //                        break;
        //                    case 5:
        //                        if (dpThu.Text.Length > 0)

        //                            listDate.Append("<Item><DayId>" + i.ToString() + "</DayId><SansDate>" + Function.ConvertToMiladi(dpThu.Text).ToString() + "</SansDate></Item>");

        //                        break;

        //                    default:
        //                        if (dpFri.Text.Length > 0)

        //                            listDate.Append("<Item><DayId>" + i.ToString() + "</DayId><SansDate>" + Function.ConvertToMiladi(dpFri.Text).ToString() + "</SansDate></Item>");

        //                        break;
        //                }
        //            }

        //        }
        //        listDate.Append("</root>");
        //        listdays.Append("</root>");
        //        if (listDate.ToString() == "<root></root>")
        //            SelectedDate = null;
        //        else
        //            SelectedDate = listDate.ToString();

        //        if (listdays.ToString() == "<root></root>")
        //            DayId = null;
        //        else
        //            DayId = listdays.ToString();



        //    }
        //}
        //else //سانس های خاص
        //{
        //    StringBuilder listSans = new StringBuilder();
        //    listSans.Append("<root>");
        //    for (int i = 0; i < chHallSans.Items.Count; i++)
        //    {
        //        if (chHallSans.Items[i].Selected)
        //            listSans.Append("<Item><HallSansId>" + chHallSans.Items[i].Value.ToString() + "</HallSansId></Item>");

        //    }
        //    listSans.Append("</root>");
        //    HallSans = listSans.ToString();

        //    if (chDays.Checked)//همه روزهای هفته
        //    {
        //        DayId = null;

        //        listDate.Append("<root>");

        //        listdays.Append("<root>");
        //        for (int sansId = 0; sansId < chHallSans.Items.Count; sansId++)
        //        {
        //            if (chHallSans.Items[sansId].Selected)
        //                for (int i = 0; i < ChlistDay.Items.Count; i++)
        //                {
        //                    if (ChlistDay.Items[i].Selected)
        //                    {
        //                        // listdays.Append("<Item><DayId>" + ChlistDay.Items[i].Value.ToString() + "</DayId></Item>");
        //                        switch (i)
        //                        {

        //                            case 0:
        //                                if (dpSat.Text.Length > 0)
        //                                    CountSetDate++;
        //                                //{
        //                                listDate.Append("<Item><HallSansId>" + chHallSans.Items[sansId].Value.ToString() + "</HallSansId><DayId>" + i.ToString() + "</DayId><SansDate>" + Function.ConvertToMiladi(dpSat.Text).ToString() + "</SansDate></Item>");
        //                                // 
        //                                //}
        //                                break;
        //                            case 1:
        //                                if (dpSun.Text.Length > 0)
        //                                    CountSetDate++;
        //                                //{
        //                                listDate.Append("<Item><HallSansId>" + chHallSans.Items[sansId].Value.ToString() + "</HallSansId><DayId>" + i.ToString() + "</DayId><SansDate>" + Function.ConvertToMiladi(dpSun.Text).ToString() + "</SansDate></Item>");
        //                                //    
        //                                //}
        //                                break;
        //                            case 2:
        //                                if (dpMon.Text.Length > 0)
        //                                    CountSetDate++;
        //                                //{
        //                                listDate.Append("<Item><HallSansId>" + chHallSans.Items[sansId].Value.ToString() + "</HallSansId><DayId>" + i.ToString() + "</DayId><SansDate>" + Function.ConvertToMiladi(dpMon.Text).ToString() + "</SansDate></Item>");
        //                                //   
        //                                //}
        //                                break;
        //                            case 3:
        //                                if (dpTue.Text.Length > 0)
        //                                    CountSetDate++;
        //                                //{
        //                                listDate.Append("<Item><HallSansId>" + chHallSans.Items[sansId].Value.ToString() + "</HallSansId><DayId>" + i.ToString() + "</DayId><SansDate>" + Function.ConvertToMiladi(dpTue.Text).ToString() + "</SansDate></Item>");
        //                                //   
        //                                //}
        //                                break;
        //                            case 4:
        //                                if (dpWed.Text.Length > 0)
        //                                    CountSetDate++;
        //                                //{
        //                                listDate.Append("<Item><HallSansId>" + chHallSans.Items[sansId].Value.ToString() + "</HallSansId><DayId>" + i.ToString() + "</DayId><SansDate>" + Function.ConvertToMiladi(dpWed.Text).ToString() + "</SansDate></Item>");
        //                                //  
        //                                //}
        //                                break;
        //                            case 5:
        //                                if (dpThu.Text.Length > 0)
        //                                    CountSetDate++;
        //                                //{
        //                                listDate.Append("<Item><HallSansId>" + chHallSans.Items[sansId].Value.ToString() + "</HallSansId><DayId>" + i.ToString() + "</DayId><SansDate>" + Function.ConvertToMiladi(dpThu.Text).ToString() + "</SansDate></Item>");
        //                                //   
        //                                //}
        //                                break;

        //                            default:
        //                                if (dpFri.Text.Length > 0)
        //                                    CountSetDate++;
        //                                //{
        //                                listDate.Append("<Item><HallSansId>" + chHallSans.Items[sansId].Value.ToString() + "</HallSansId><DayId>" + i.ToString() + "</DayId><SansDate>" + Function.ConvertToMiladi(dpFri.Text).ToString() + "</SansDate></Item>");
        //                                //    
        //                                //}
        //                                break;
        //                        }
        //                    }

        //                }
        //        }
        //        listDate.Append("</root>");
        //        // listdays.Append("</root>");
        //        if (CountSetDate == 0) //همه تاریخ ها
        //            SelectedDate = null;
        //        else
        //            SelectedDate = listDate.ToString();
        //        // DayId = listdays.ToString();//

        //    }
        //    else //روزهای خاصی از هفته
        //    {
        //        listDate.Append("<root>");
        //        listdays.Append("<root>");
        //        for (int sansId = 0; sansId < chHallSans.Items.Count; sansId++)
        //        {
        //            if (chHallSans.Items[sansId].Selected)

        //                for (int i = 0; i < ChlistDay.Items.Count; i++)
        //                {
        //                    if (ChlistDay.Items[i].Selected)
        //                    {
        //                        listdays.Append("<Item><HallSansId>" + chHallSans.Items[sansId].Value.ToString() + "</HallSansId><DayId>" + ChlistDay.Items[i].Value.ToString() + "</DayId></Item>");
        //                        switch (i)
        //                        {
        //                            case 0:
        //                                if (dpSat.Text.Length > 0)

        //                                    listDate.Append("<Item><HallSansId>" + chHallSans.Items[sansId].Value.ToString() + "</HallSansId><DayId>" + i.ToString() + "</DayId><SansDate>" + Function.ConvertToMiladi(dpSat.Text).ToString() + "</SansDate></Item>");

        //                                break;
        //                            case 1:
        //                                if (dpSun.Text.Length > 0)
        //                                    listDate.Append("<Item><HallSansId>" + chHallSans.Items[sansId].Value.ToString() + "</HallSansId><DayId>" + i.ToString() + "</DayId><SansDate>" + Function.ConvertToMiladi(dpSun.Text).ToString() + "</SansDate></Item>");

        //                                break;
        //                            case 2:
        //                                if (dpMon.Text.Length > 0)

        //                                    listDate.Append("<Item><HallSansId>" + chHallSans.Items[sansId].Value.ToString() + "</HallSansId><DayId>" + i.ToString() + "</DayId><SansDate>" + Function.ConvertToMiladi(dpMon.Text).ToString() + "</SansDate></Item>");

        //                                break;
        //                            case 3:
        //                                if (dpTue.Text.Length > 0)

        //                                    listDate.Append("<Item><HallSansId>" + chHallSans.Items[sansId].Value.ToString() + "</HallSansId><DayId>" + i.ToString() + "</DayId><SansDate>" + Function.ConvertToMiladi(dpTue.Text).ToString() + "</SansDate></Item>");

        //                                break;
        //                            case 4:
        //                                if (dpWed.Text.Length > 0)

        //                                    listDate.Append("<Item><HallSansId>" + chHallSans.Items[sansId].Value.ToString() + "</HallSansId><DayId>" + i.ToString() + "</DayId><SansDate>" + Function.ConvertToMiladi(dpWed.Text).ToString() + "</SansDate></Item>");

        //                                break;
        //                            case 5:
        //                                if (dpThu.Text.Length > 0)

        //                                    listDate.Append("<Item><HallSansId>" + chHallSans.Items[sansId].Value.ToString() + "</HallSansId><DayId>" + i.ToString() + "</DayId><SansDate>" + Function.ConvertToMiladi(dpThu.Text).ToString() + "</SansDate></Item>");

        //                                break;

        //                            default:
        //                                if (dpFri.Text.Length > 0)

        //                                    listDate.Append("<Item><HallSansId>" + chHallSans.Items[sansId].Value.ToString() + "</HallSansId><DayId>" + i.ToString() + "</DayId><SansDate>" + Function.ConvertToMiladi(dpFri.Text).ToString() + "</SansDate></Item>");

        //                                break;
        //                        }
        //                    }

        //                }
        //        }
        //        listDate.Append("</root>");
        //        listdays.Append("</root>");
        //        if (listDate.ToString() == "<root></root>")
        //            SelectedDate = null;
        //        else
        //            SelectedDate = listDate.ToString();
        //        DayId = listdays.ToString();


        //    }

        //}
        #endregion old

        DataRow Dr_Save = Portal.Discount.InsertRowForHallAccess(Int32.Parse(drpHall.Value.ToString()), Function.GetIntegerValue(drpHallSportInfo.Value == null ? null : Int32.Parse(drpHallSportInfo.Value.ToString()) == -1 ? null : drpHallSportInfo.Value), HallSans, DayId, SelectedDate, Int32.Parse(Request.QueryString["DiscountId"]), new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });
        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save[0]))
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit('{0}')", Dr_Save[1].ToString()), true);
            else

                ScriptManager.RegisterStartupScript(Page, typeof(Page), "alert", string.Format("fail('{0}')", Dr_Save[1].ToString()), true);
            //}
        }

    }


    public void BindData()
    {


        DataSet Dt_Discount = Portal.Discount.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        dtinfo = Dt_Discount.Tables[0];

        dtAdmin = Dt_Discount.Tables[1];
        dtChairType = Dt_Discount.Tables[2];

        if (dtinfo.Rows.Count > 0)
        {


            divHall.Visible = true;
            divHallSportInfo.Visible = true;
            divHallSans.Visible = true;
            // divDate.Visible = true;
            divDays.Visible = true;
            BindDrpHall();
            if (Function.GetNullString(dtinfo.Rows[0]["HallId"]).Length == 0)
                drpHall.Items[0].Selected = true;
            else
                drpHall.Value = Function.GetNullString(dtinfo.Rows[0]["HallId"]);

            BindDrpHallSportInfo();
            BindDrpHallSans();
            // DrpDays.SelectedValue = dtinfo.Rows[0]["DayId"].ToString();
            // SelectedDate.Text = Function.GetNullString(dtinfo.Rows[0]["Date"]).Length > 0 ? Function.ConvertToShamsi(DateTime.Parse(Function.GetNullString(dtinfo.Rows[0]["Date"]))) : "";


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

    protected void chDays_CheckedChanged(object sender, EventArgs e)
    {
        //if (chDays.Checked)
        //    divDate.Visible = false;
        //else
        //    divDate.Visible = true;
    }

    protected void ChlistDay_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (chDays.Checked && ChlistDay.SelectedItems.Count != ChlistDay.Items.Count)
            chDays.Checked = false;
    }

    protected void chHallSans_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (chkSel.Checked && chHallSans.SelectedItems.Count != chHallSans.Items.Count)
            chkSel.Checked = false;
    }


    protected void btnSat_Click(object sender, EventArgs e)
    {
        if (dpSat.Text != "")
            txtdpSat.Text += dpSat.Text + ",";
    }

    protected void btnSun_Click(object sender, EventArgs e)
    {
        if (dpSun.Text != "")
            txtdpSun.Text += dpSun.Text + ",";
    }

    protected void btnMon_Click(object sender, EventArgs e)
    {
        if (dpMon.Text != "")
            txtdpMon.Text += dpMon.Text + ",";
    }

    protected void btnTue_Click(object sender, EventArgs e)
    {
        if (dpTue.Text != "")
            txtdpTue.Text += dpTue.Text + ",";
    }

    protected void btnWed_Click(object sender, EventArgs e)
    {
        if (dpWed.Text != "")
            txtdpWed.Text += dpWed.Text + ",";
    }

    protected void btnThu_Click(object sender, EventArgs e)
    {
        if (dpThu.Text != "")
            txtdpThu.Text += dpThu.Text + ",";
    }

    protected void btnFri_Click(object sender, EventArgs e)
    {
        if (dpFri.Text != "")
            txtdpFri.Text += dpFri.Text + ",";
    }

}