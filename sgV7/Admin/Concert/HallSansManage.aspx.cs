using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Concert_HallSansManage : System.Web.UI.Page
{
    public static DataTable dt;
    public static int HallSansId;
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 136))
                    Response.Redirect("~/Admin/NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 136);
                    ViewState.Add("Permission", dtpermisson);
                    btnAdd.Visible = Check(3);


                }
            }
            if (Request.QueryString["Id"] == null)
                Response.Redirect("HallSansManage.aspx");
         
            Panel1.GroupingText = "مدیریت    " + Request.QueryString["Name"]+"  از تاریخ "+Request.QueryString["StartDate"] +" لغایت "+Request.QueryString["EndDate"];
            btnBack.PostBackUrl = "~/Admin/Concert/HallSportInfoManage.aspx?HallId="+ Request.QueryString["HallId"]+ "&PageIndex="+ Request.QueryString["PageIndex"] + "&HallType=" + Request.QueryString["HallType"] + "&Name="+Request.QueryString["Name"];
         
            Bindgrid();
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
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdHallSans.PageSize = e.CurrentPageSize;
        grdHallSans.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    public void Bindgrid(bool Paging = true)
    {
       int totalPages = Hall.HallSansGetCount(new object[] { "HallSportInfoId", Function.GetIntegerValue(Request.QueryString["Id"]) });

        int Start = ((grdHallSans.PageIndex == 0 ? 1 : grdHallSans.PageIndex) * grdHallSans.PageSize) - grdHallSans.PageSize;
        int End = ((grdHallSans.PageIndex == 0 ? 1 : grdHallSans.PageIndex) * grdHallSans.PageSize);
        int Pages = totalPages % grdHallSans.PageSize == 0 ? totalPages / grdHallSans.PageSize : totalPages / grdHallSans.PageSize + 1;
        custPager.TotalPages = Pages;
        dt= Hall.HallSans_Select(Start + 1, End, new object[] { "HallSportInfoId", Function.GetIntegerValue(Request.QueryString["Id"]) });
        grdHallSans.DataSource = dt;
        grdHallSans.DataBind();
        if (dt.Rows.Count > 0)
        {
            btnAdd.Visible = false;
            if (Check(96))
                btnEditHallSans.Visible = true;
            else
                btnEditHallSans.Visible = false;
        }
        else
        {
            if (Check(96))
                btnAdd.Visible = true;
            else
                btnAdd.Visible = false;
            btnEditHallSans.Visible = false;
        }
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging(Pages);
        }

        UpdatePanel.Update();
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
    protected void grdHallSans_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "DeleteAllRow")
            {
                string Message = "عملیات حذف با موفقیت انجام شد .";
                for (int i = 0; i < grdHallSans.Rows.Count; i++)
                {
                    CheckBox ch = (CheckBox)grdHallSans.Rows[i].FindControl("chbDelete");
                    if (ch.Checked)
                    {
                        DataRow Dr_Delete = HallSansDate.DeleteRow(Int32.Parse(grdHallSans.DataKeys[i].Values[0].ToString()), Int32.Parse(Request.QueryString["HallId"]), ref Message);

                        if (!string.IsNullOrEmpty(Message))
                            throw (new Exception(Message));
                        

                        



                    }
                }
                Bindgrid();
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("fail('{0}')", Message), true);

            }
            if (e.CommandName == "EditRow")
            {

                string[] info = e.CommandArgument.ToString().Split('~');
                lblModalTitle.Text = "ویرایش اطلاعات  " + info[1];
                HallSansId = Int32.Parse(info[0]);
                string[] SansTime = info[1].Split('-');

                int allow = HallSansDate.CheckForDelEvent(new object[] { "HallSansId ", Function.GetIntegerValue(HallSansId), "HallId", Function.GetIntegerValue(Request.QueryString["HallId"]) });

                if (allow > 0)
                {
                    DateTime sdtime = DateTime.Parse(SansTime[0]);
                    MKB.TimePicker.TimeSelector.AmPmSpec am_pm;
                    if ((sdtime.ToString("tt") == "AM") || (sdtime.ToString("tt") == "ق.ظ"))
                    {
                        am_pm = MKB.TimePicker.TimeSelector.AmPmSpec.AM;
                    }
                    else
                    {
                        am_pm = MKB.TimePicker.TimeSelector.AmPmSpec.PM;
                    }
                    TimeSelectorStart.SetTime(sdtime.Hour, sdtime.Minute, am_pm);

                    DateTime edtime = DateTime.Parse(SansTime[1]);
                    if ((edtime.ToString("tt") == "AM") || (edtime.ToString("tt") == "ق.ظ"))
                    {
                        am_pm = MKB.TimePicker.TimeSelector.AmPmSpec.AM;
                    }
                    else
                    {
                        am_pm = MKB.TimePicker.TimeSelector.AmPmSpec.PM;
                    }
                    TimeSelectorEnd.SetTime(edtime.Hour, edtime.Minute, am_pm);

                    string[] dateRange = info[2].ToString().Split('-');
                    hfStartDate.Value = dateRange[0];
                    hfEndDate.Value = dateRange[1];
                    txtCaption.Text = info[3];
                    chShowCaption.Checked = bool.Parse(info[4]);
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "alert", "ShowPopup();", true);
                }
                else
                {
                    string msg = "امکان ویرایش رکورد فوق، به دلیل رزرو شدن وجود ندارد";
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("fail('{0}')", msg), true);
                    return;
                }



            }

            else if (e.CommandName == "DeleteRow")
            {
                
                string Message = "";
                DataRow Dr_Delete = HallSansDate.DeleteRow(Convert.ToInt32(e.CommandArgument.ToString()), Int32.Parse(Request.QueryString["HallId"]), ref Message);

                if (!string.IsNullOrEmpty(Message))
                    throw (new Exception(Message));
                else
                {
                    Message = "عملیات حذف با موفقیت انجام شد .";
                    Bindgrid();
                }
                
                  ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("fail('{0}')", Message), true);
                
            }
            else if (e.CommandName == "ShowCaption")
            {
                string[] info = e.CommandArgument.ToString().Split('~');
                int SansId = Int32.Parse(info[0]);
                bool show = false, showInList = false;
                show = (bool.Parse(info[1]) ? true : false);
                showInList = !show;
                HallSansDate.updateStatusShowCaption(SansId, showInList);
                Bindgrid();


            }

        }
        catch (Exception ex)
        {

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("fail('{0}')", ex.Message), true);


        }
    }
        #endregion

        protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }
    protected void grdHallSans_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdHallSans.PageIndex = e.NewPageIndex;
        Bindgrid();
    }
    protected void grdHallSans_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
           
            if (Check(95))
                grdHallSans.Columns[5].Visible = true;
            else
                grdHallSans.Columns[5].Visible = false;



        }
    }

    protected void btnAdd_Click(object sender, ImageClickEventArgs e)
    {
        DataTable dtinfo = Hall.HallSport_SelectInfo(Int32.Parse(Request.QueryString["Id"]));
       Response.Redirect("AddSansHall.aspx?HallId="+Request.QueryString["HallId"]+"&SansTime=" + dtinfo.Rows[0]["Time"].ToString()+"&Id="+ dtinfo.Rows[0]["Id"].ToString() + "&Price="+dtinfo.Rows[0]["Price"].ToString() + "&StartDate=" + dtinfo.Rows[0]["StartDate"].ToString() + "&EndDate=" + dtinfo.Rows[0]["EndDate"].ToString() +"&PriceType="+ dtinfo.Rows[0]["PriceType"].ToString() + "&Name=" + Request.QueryString["Name"].ToString());
    }
    protected void btnEditHallSans_Click(object sender, ImageClickEventArgs e)
    {
        DataTable dtinfo = Hall.HallSport_SelectInfo(Int32.Parse(Request.QueryString["Id"]));
        Response.Redirect("EditSansHall.aspx?HallId=" + Request.QueryString["HallId"] +"&PageIndex="+Request.QueryString["PageIndex"] + "&Id=" + dtinfo.Rows[0]["Id"].ToString() + "&Name=" + Request.QueryString["Name"].ToString());
    }




    protected void btnEditSans_Click(object sender, EventArgs e)
    {
        string timestart = TimeSelectorStart.Date.ToString("hh:mm tt", CultureInfo.InvariantCulture);
        DateTime timestart24 = DateTime.Parse(timestart);
        timestart = timestart24.ToString("HH:mm", CultureInfo.CurrentCulture);

        string timeEnd = TimeSelectorEnd.Date.ToString("hh:mm tt", CultureInfo.InvariantCulture);
        DateTime timeEnd24 = DateTime.Parse(timeEnd);
        timeEnd = timeEnd24.ToString("HH:mm", CultureInfo.CurrentCulture);
        string[] EnterStartTime = timestart.ToString().Split(':');
        string[] EnterEndTime = timeEnd.ToString().Split(':');
        string msg = "";

        if (Int32.Parse(EnterStartTime[0]) > Int32.Parse(EnterEndTime[0]))
        {
            msg = "بازه زمانی تعریف شده برای جلسه فوق صحیح نمی باشد.";
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("CheckSansTime('{0}')", msg), true);
            return;
        }
        int result = Int32.Parse(HallSansDate.HallSansCheckTime(timestart, timeEnd, HallSansId,Int32.Parse(Request.QueryString["Id"])).ToString());
        if (result == -1)
        {
            msg += "جلسه تعریف شده تداخل زمانی با سایر جلسات دارد .";
        }
        if (msg.Length > 0)
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("CheckSansTime('{0}')", msg), true);
            return;
        }

        DataRow Dr_Save = HallSansDate.HallSansEdit(HallSansId, timestart, timeEnd,txtCaption.Text,chShowCaption.Checked);

        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save[0]))
            {
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("Successop('{0}')", " ویرایش رکورد با موفقیت انجام شد"), true);
                Bindgrid();
            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')')", "  ویرایش رکورد با مشکل مواجه شده است"), true);
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ویرایش رکورد با مشکل مواجه شده است"), true);


    }
}