using ConnLibrary;
using DevExpress.Web;
using Portal;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing.Imaging;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Concert_AddHallSportAccess : System.Web.UI.Page
{
    private static int pageindex = 0;
    private static int UGroupId = 0;
    private static DataTable dtHallInfo = null;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["Admin"] == null)
        {
            Response.Redirect("~/Admin/Concert/HallManage.aspx");

        }

        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 135))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 135);
                    ViewState.Add("Permission", dtpermisson);
                    if (!Check(3))
                        Response.Redirect("NoAccess.aspx");

                }
            }
            hfHasSans.Value = "0";
            lblPageTitle.Text = " تعریف دسترسی برای " + Request.QueryString["HallName"];
            BindDrpHallSportInfo();



            //if (Request.QueryString["Id"] != "0" && Request.QueryString["Id"] != null)  //ویرایش نداریم برای ویرایش کردن دسترسی  موجود حذف شده و دسترسی جدید ایجاد میشود ایجاد صفحه ویرایش کوئری سنگینی دارد
            //{
            //    BindData();
            //    ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", "clickon();", true);

            //}

        }
    }


    [WebMethod]
    public static DetailsClass[] GetData(int UserGroupId) //GetData function
    {
        List<DetailsClass> Detail = new List<DetailsClass>();

        DataTable dtUserAccess = UserGroups.SelectAllUsers(null, null, new object[] { "UserGroupId", UserGroupId });
        foreach (DataRow dtRow in dtUserAccess.Rows)
        {
            DetailsClass DataObj = new DetailsClass();
            DataObj.NationCode = dtRow["NationCode"].ToString();
            DataObj.UserInGroupId = Int32.Parse(dtRow["UserInGroupId"].ToString());

            Detail.Add(DataObj);
        }

        return Detail.ToArray();
    }

    [WebMethod]
    public static List<ListItem> GetUserGroup(int UserGroupId) //GetData function
    {
        List<DetailsClass> Detail = new List<DetailsClass>();
        List<ListItem> UserGroup = new List<ListItem>();
        DataTable dtUserAccess = UserGroups.SelectAllUsers(null, null, new object[] { "UserGroupId", UserGroupId });
        foreach (DataRow dtRow in dtUserAccess.Rows)
        {
            UserGroup.Add(new ListItem
            {
                Text = dtRow["NationCode"].ToString(),
                Value = dtRow["UserInGroupId"].ToString()
            });
        }

        return UserGroup;
    }


    public class DetailsClass //Class for binding data
    {
        public string NationCode { get; set; }
        public int UserInGroupId { get; set; }


    }

    private void BindDrpHallSportInfo()
    {
        if (Request.QueryString["HallId"] != null) ///////////////////////////////////////////////////////
        {
            dtHallInfo = HallSansDate.GetHallSportsInfo();
            DataRow[] dr = dtHallInfo.Select("HallId=" + Request.QueryString["HallId"]);
            if (dr.Count() > 0)
            {
                DataTable Dt_HallSport = dr.CopyToDataTable();
                DataView view = new DataView(Dt_HallSport);
                DataTable distinctValues = view.ToTable(true, "HallSportInfoId", "RangeTime");
                drpHallSportInfo.TextField = "RangeTime";
                drpHallSportInfo.ValueField = "HallSportInfoId";
                drpHallSportInfo.DataSource = distinctValues;
            }
            else
                drpHallSportInfo.DataSource = null;

            drpHallSportInfo.DataBind();
            drpHallSportInfo.Items.Insert(0, new ListEditItem("انتخاب کنید", null));
            //if (distinctValues.Rows.Count >= 1)
            //  drpHallSportInfo.Items.Insert(1, new ListEditItem("همه بازه زمانی ها", -1));
            drpHallSportInfo.Items[0].Selected = true;


        }

    }
    private void BindDrpHallSans()
    {

        DataTable Dt_HallSans = null;
        if (drpHallSportInfo.SelectedItem.Value == null || drpHallSportInfo.SelectedItem.Value.ToString() == "-1")
            divHallSans.Visible = false;

        else
        {
            Dt_HallSans = dtHallInfo.Select("HallId=" + Request.QueryString["HallId"] + "and HallSportInfoId=" + drpHallSportInfo.SelectedItem.Value).CopyToDataTable();
            DataView view = new DataView(Dt_HallSans);
            DataTable distinctValues = view.ToTable(true, "HallSansId", "SansTime");


            chHallSans.DataSource = distinctValues;
            chHallSans.TextField = "SansTime";
            chHallSans.ValueField = "HallSansId";
            chHallSans.DataBind();

            BindDropDays();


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
    //public void BindDropDownHall()
    //{
    //    if (Request.QueryString["IdParent"] == "null" || Request.QueryString["IdParent"] == null)
    //    {
    //        DataTable dtCategory = UserGroups.SelectAllUserGroupParent();
    //        if (dtCategory.Rows.Count > 0)
    //        {
    //            ASPxTreeView tvNodes = ddNodes.FindControl("tvNodes") as ASPxTreeView;
    //            CreateTreeViewNodesRecursive(dtCategory, tvNodes.Nodes, "0");
    //            //tvNodes.ExpandAll();

    //        }
    //    }
    //}
    //private void CreateTreeViewNodesRecursive(DataTable table, TreeViewNodeCollection nodesCollection, string parentID)
    //{

    //    for (int i = 0; i < table.Rows.Count; i++)
    //    {

    //        if (table.Rows[i]["IdParent"].ToString() == parentID)
    //        {
    //            TreeViewNode node = new TreeViewNode(table.Rows[i]["Title"].ToString(), table.Rows[i]["UserGroupId"].ToString());
    //            nodesCollection.Add(node);
    //            CreateTreeViewNodesRecursive(table, node.Nodes, node.Name);
    //        }
    //    }
    //}



    public void BindData()
    {

        DataRow dt = UserGroups.UserGroupAccessSelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        string HallSportInfoId = dt["HallSportInfoId"].ToString();
        string HallsansId = dt["HallsansId"].ToString();
        DateExpire.Text = Function.ConvertToShamsi((DateTime)dt["ExpireDate"]).ToString();
        StartDate.Text = Function.ConvertToShamsi((DateTime)dt["StartDate"]).ToString();
        drpHallSportInfo.Value = dt["HallSportInfoId"].ToString();
        if ((HallSportInfoId != "") && (HallSportInfoId != "-1"))
        {
            divHallSans.Visible = true;
            BindDrpHallSans();

        }
        if ((HallsansId != "") && (HallsansId != "-1"))
        {
            divDays.Visible = true;
            //  DrpDays.SelectedValue = dt["DayId"].ToString();
        }
        // drpHallSans.Value = dt["HallsansId"].ToString();
        //if (DrpDays.SelectedValue != null && Int32.Parse(DrpDays.SelectedValue) != -1)
        //{
        //    divDate.Visible = true;
        //    if (dt["Date"].ToString() != "")
        //        SelectedDate.Text = Function.ConvertToShamsi((DateTime)dt["Date"]).ToString();
        //    else
        //        SelectedDate.Text = "";

        //}


    }
    protected void drpHallSportInfo_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpHallSportInfo.Value != null && (Int32.Parse(drpHallSportInfo.Value.ToString()) != 0))//|| (Int32.Parse(drpHallSportInfo.Value.ToString()) != -1)
        {

            divHallSans.Visible = true;

            divDays.Visible = true;
            divMsg.Visible = true;
            BindDrpHallSans();

        }
        else
        {
            divHallSans.Visible = false;
            divDays.Visible = false;

        }
    }

    protected void drpHallSans_SelectedIndexChanged(object sender, EventArgs e)
    {
        divDays.Visible = true;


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

        string message = "";
        int result = 0;
        result = DateTime.Compare(DateTime.Now.Date, ((DateTime)Function.ConvertToMiladi(StartDate.Text)).Date);
        if (result > 0)
            message += "تاریخ شروع نباید از تاریخ جاری کوچکتر باشد";

        result = DateTime.Compare(DateTime.Now.Date, ((DateTime)Function.ConvertToMiladi(DateExpire.Text)).Date);
        if (result > 0)
            message += "تاریخ پایان نباید از تاریخ جاری کوچکتر باشد";
        if (message.Length > 0)
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", message), true);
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

        DataRow Dr_Save = UserGroups.InsertRow_UserGroupAccess(Int32.Parse(Request.QueryString["HallId"]), Function.GetIntegerValue(drpHallSportInfo.Value == null ? null : Int32.Parse(drpHallSportInfo.Value.ToString()) == -1 ? null : drpHallSportInfo.Value), HallSans, DayId, SelectedDate, (DateTime)PublicMethod.ConvertToMiladi(DateExpire.Text), (DateTime)PublicMethod.ConvertToMiladi(StartDate.Text), new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]), "ReserveCount",txtCountReserve.Text.Length>0?Int32.Parse(txtCountReserve.Text):0 });



        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save[0]))
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit('{0}')", " ثبت اطلاعات با موفقیت انجام شد"), true);
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", Dr_Save[1].ToString()), true);
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت اطلاعات با مشکل مواجه شده است"), true);


    }


    protected void chHallSans_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (chkSel.Checked && chHallSans.SelectedItems.Count != chHallSans.Items.Count)
            chkSel.Checked = false;
    }
    protected void ChlistDay_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (chDays.Checked && ChlistDay.SelectedItems.Count != ChlistDay.Items.Count)
            chDays.Checked = false;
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

