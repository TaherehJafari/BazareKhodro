using DevExpress.Web;
using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Concert_EventManage : System.Web.UI.Page
{
    private static int pageindex = 0;

    protected void Page_PreInit(object sender, EventArgs e)
    {
        ChecKUser();
        this.MasterPageFile = "../"+Session["Theme"].ToString();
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
       // ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "hide", "$(function () { $('#" + Panel1.ClientID + "').modal('hide'); });", true);

        if (!IsPostBack)
        {
            Panel1.GroupingText = "مدیریت غرفه ها";
            BindDropDownHall();
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))

            {
                divBuyBelit.Visible = false;
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 91))
                    Response.Redirect("~/Admin/NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 91);
                    ViewState.Add("Permission", dtpermisson);
                    btnAdd.Visible = Check(3);


                }
            }
            else
                divBuyBelit.Visible = true;
            if (Request.QueryString["Id"] == null)
                btnBack.Visible = false;
            Bindgrid(false);

            DataTable dtpublic = TbPublic.SelectAll(null, null, null, null, "MaxCountTicket", null);
            tbvalue.Text= dtpublic.Rows[0][1].ToString();
            btnCountTicket.Text = dtpublic.Rows[0][1].ToString();
            //if (dtpublic.Rows[0][1].ToString() == "0")
            //    btnCountTicket.Text = "بی نهایت";
            //else
            //    btnCountTicket.Text = dtpublic.Rows[0][1].ToString();
        }

    }

    public void BindDropDownHall()
    {
        if (Request.QueryString["IdParent"] == "null" || Request.QueryString["IdParent"] == null)
        {
            DataTable dtCategory = Hall.SelectAllHallWithParent(0);
            if (dtCategory!=null && dtCategory.Rows.Count > 0)
            {
                ASPxTreeView tvNodes = ddNodes.FindControl("tvNodes") as ASPxTreeView;
                CreateTreeViewNodesRecursive(dtCategory, tvNodes.Nodes, "0");
                //tvNodes.ExpandAll();

            }
        }


    }
    protected void rdPeymentType_SelectedIndexChanged(object sender, EventArgs e)
    {
       // ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "openModal();", true);
        ClientScript.RegisterStartupScript(this.GetType(), "Popup", "$('#myModal').modal('show')", true);
    }
    private void CreateTreeViewNodesRecursive(DataTable table, TreeViewNodeCollection nodesCollection, string parentID)
    {

        for (int i = 0; i < table.Rows.Count; i++)
        {

            if (table.Rows[i]["IdParent"].ToString() == parentID)
            {
                TreeViewNode node = new TreeViewNode(table.Rows[i]["Name"].ToString(), table.Rows[i]["HallId"].ToString());
                nodesCollection.Add(node);
                CreateTreeViewNodesRecursive(table, node.Nodes, node.Name);
            }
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
        grdEvent.PageSize = e.CurrentPageSize;
        grdEvent.PageIndex = e.CurrentPageNumber;
        pageindex = e.CurrentPageNumber;
        Bindgrid(true);
    }

    public void Bindgrid(bool Paging = true)
    {
        int totalPages = 0;
          //  Event.GetCount(new object[] { "EventName", Function.GetNullString(txtTitle.Text), "HallId", Function.GetNullString(drpHall.SelectedValue) });
        if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            totalPages = Event.GetCount(new object[] { "EventName", Function.GetNullString(txtTitle.Text), "UserId", Int32.Parse(Session["Admin"].ToString()), "HallId", Function.GetNullString(ddNodes.KeyValue) });
        else
            totalPages = Event.GetCount(new object[] { "EventName", Function.GetNullString(txtTitle.Text), "HallId", Function.GetNullString(ddNodes.KeyValue) });

        int Start = ((grdEvent.PageIndex == 0 ? 1 : grdEvent.PageIndex) * grdEvent.PageSize) - grdEvent.PageSize;
        int End =  grdEvent.PageSize;
        int Pages = totalPages % grdEvent.PageSize == 0 ? totalPages / grdEvent.PageSize : totalPages / grdEvent.PageSize + 1;
        custPager.TotalPages = Pages;
        if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            grdEvent.DataSource = Event.SelectAll(Start, End, new object[] { "EventName", Function.GetNullString(txtTitle.Text), "UserId", Int32.Parse(Session["Admin"].ToString()), "HallId", Function.GetNullString(ddNodes.KeyValue) });
        else
            grdEvent.DataSource = Event.SelectAll(Start, End, new object[] { "EventName", Function.GetNullString(txtTitle.Text), "HallId", Function.GetNullString(ddNodes.KeyValue) });
     

        grdEvent.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging2(Pages, pageindex);
        }

       
       // UpdatePanel.Update();
    }


    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        txtTitle.Text = "";
        ddNodes.KeyValue = null;
        ddNodes.Value = null;
        Bindgrid();
    }

    public string IngorText(string html)
    {
        Regex r = new Regex(@"[\?\!\:\؟\;\,\،\-\.\\\/\)\(\@\~\|\^\*\&\%\#]", RegexOptions.IgnoreCase); return r.Replace(html, " ");
    }

    #region Opretion
    protected void grdEvent_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string Message = "";
        if (e.CommandName == "EditRow")
        {
            //int allow = Event.CheckForEditOrDel(new object[] { "EventId ", Function.GetIntegerValue(e.CommandArgument) });
            //if (allow > 0)
            //{
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenEventAdd('{0}')", e.CommandArgument), true);
            //}
            //else
            //{

            //    ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", " امکان ویرایش برای برنامه فوق وجود ندارد "), true);
            //}
        }
        else if (e.CommandName == "1" || e.CommandName == "0")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
            Event.UpdateRow(Convert.ToInt32(e.CommandArgument), Convert.ToInt16(e.CommandName));
            Bindgrid();
        }
        //else if (e.CommandName == "download")
        //{
        //    string EventId = e.CommandArgument.ToString();
        //    ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdddownloadTicket('{0}','{1}');", EventId, "DownloadTicket.aspx"), true);


        //}
        else if (e.CommandName == "BlockManage")
        {
            string[] info = e.CommandArgument.ToString().Split('~');
            Response.Redirect("BlockManage.aspx?HallId=" + info[0] + "&Name=" + info[1]);
        }
        else if (e.CommandName == "ShowInList")
        {
            string[] info = e.CommandArgument.ToString().Split('~');
            int eId = Int32.Parse(info[0]);
            bool show = false, showInList = false;
            show = (bool.Parse(info[1]) ? true : false);
            showInList = !show;
            Event.updateStatus(eId, showInList);
            Bindgrid();


        }
        else if (e.CommandName == "ShowInMainPage")
        {
            string[] info = e.CommandArgument.ToString().Split('~');
            int eId = Int32.Parse(info[0]);
            bool show = false, showInList = false;
            show = (bool.Parse(info[1]) ? true : false);
            showInList = !show;
            Event.updateStatusShowInMainPage(eId, showInList);
            Bindgrid();


        }
        else if (e.CommandName == "ShowFinishSans")
        {
            string[] info = e.CommandArgument.ToString().Split('~');
            int eId = Int32.Parse(info[0]);
            bool show = false, showInList = false;
            show = (bool.Parse(info[1]) ? true : false);
            showInList = !show;
            Event.updateStatusShowFinishSans(eId, showInList);
            Bindgrid();


        }

        else if (e.CommandName == "DeleteRow")
        {
            int allow = Event.CheckForDelEvent(new object[] { "EventId ", Function.GetIntegerValue(e.CommandArgument) });
            if (allow > 0)
            {
                DataRow Dr_Delete = Event.DeleteRow(Convert.ToInt32(e.CommandArgument.ToString()));

                if (Dr_Delete != null)
                {
                    Message = Dr_Delete[1].ToString();
                    //if (bool.Parse(Dr_Delete[0].ToString()))// تصاویر حذف فیزیکی
                    //{
                    //    DataTable dt = Portal.Image.SelectAll(null, null, new object[] { "MasterPage", ConfigurationManager.AppSettings["Master"].ToString(), "hallImage", grdHall.DataKeys[row.RowIndex].Values[0] });
                    //    foreach (DataRow item in dt.Rows)
                    //    {
                    //        if (System.IO.File.Exists(Server.MapPath(@"~\Upload\Image\Small\\" + item.ItemArray[2].ToString())))
                    //        {
                    //            System.IO.File.Delete(Server.MapPath(@"~\Upload\Image\Small\\" + item.ItemArray[2].ToString()));
                    //        }
                    //        if (System.IO.File.Exists(Server.MapPath(@"~\Upload\Image\Large\\" + item.ItemArray[2].ToString())))
                    //        {
                    //            System.IO.File.Delete(Server.MapPath(@"~\Upload\Image\Large\\" + item.ItemArray[2].ToString()));
                    //        }
                    //        Portal.Image.DeleteRow(Convert.ToInt32(item.ItemArray[1].ToString()));
                    //    }
                    //}
                    Bindgrid();
                }
                else
                    Message = "خطا : حذف انجام نشد";



                ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
            }
            else
            {
                Message = "امکان حذف ،برنامه فوق به دلیل فروش بلیت از آن وجود ندارد";
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);

            }


        }

        else if (e.CommandName == "Soldout")
        {
            string[] info = e.CommandArgument.ToString().Split('~');
            int eId = Int32.Parse(info[0]);
            bool show = false, showInList = false;
            show = (bool.Parse(info[1]) ? true : false);
            showInList = !show;
            Event.updateSoldout(eId, showInList);
            Bindgrid();
        }
        else if (e.CommandName == "SetMessage")
        {
          
            string [] info= e.CommandArgument.ToString().Split('~');
            //HttpCookie myCookie = new HttpCookie("EventMessage");
            //myCookie.Expires = DateTime.Now.AddDays(-1);
            //Response.Cookies.Add(myCookie);
            //myCookie.Values.Add("Message", info[1]);
            //Response.Cookies.Add(myCookie);
            Response.Redirect("EventMessage.aspx?EventId="+info[0]+"&PaymentId="+info[1]);

        }
      
    }
    #endregion

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }
    protected void grdEvent_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdEvent.PageIndex = e.NewPageIndex;
        Bindgrid();
    }
    protected string GetConcertTime(string date, string time)
    {
        string context = "";
        DataTable DateFormat = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "DateFormat" });
        DataRow[] dtDateFormat = DateFormat.Select("Value1=True");
        string sDate = "";
        string t = (time.Substring(0, 2) == "00") ? "24:" + time.Substring(3, 2) : time;
        if (dtDateFormat[0]["Value"].ToString() == "1") //شمسی
        {

            context = Function.ConvertToShamsi(DateTime.Parse(date)) + "-"+Resources.Resource.Time+" : " + t;
        }
        else
        {
            DateTime d1 = DateTime.Parse(date);
            int dayOfWeek, iMonth, year;
            dayOfWeek = iMonth = year = 0;
            string Month = "";
            dayOfWeek = d1.Day;
            Month = d1.ToString("MMM", CultureInfo.InvariantCulture);
            iMonth = d1.Month;
            year = d1.Year;
            context = string.Format("{0}/{1}/{2}", year, ((iMonth>=10)?iMonth.ToString():"0"+iMonth), ((dayOfWeek >= 10) ? dayOfWeek.ToString() : "0" + dayOfWeek)) + "  - "+ Resources.Resource.Time + " : " + t; ;
            

        }
           // context = DateTime.Parse(date).ToShortDateString() + "   ساعت: " + t;
        return context;

    }
    
    [WebMethod]
    public static bool CheckHasChairType(int EventId,int type)
    {
        bool haschairType = false;
        haschairType = Event.checkForExistChairType(new object[] { "EventId", EventId, "Type", type });
        if (haschairType)
            return true;
        else
            return false;
           


    }
    [WebMethod]
    public static bool CheckHasEventDay(int EventId)
    {
        bool hasEventDay = false;
        hasEventDay = Event.checkForExistChairType(new object[] { "EventId", EventId });
        if (hasEventDay)
            return true;
        else
            return false;



    }
    protected void btnsubmitMaxValue_Click(object sender, EventArgs e)
    {
        if (tbvalue.Text == "0")
        {
            lblMessage.Visible = true;
            return;
        }
        else
        {
            lblMessage.Visible = false;
            TbPublic.Update_Value(tbvalue.Text);
            btnCountTicket.Text = tbvalue.Text;
            tbvalue.Text = "";
           // mpeMaxTicket.Hide();
            Response.Redirect(HttpContext.Current.Request.Url.ToString(), true);
        }
    }
    protected void btnCountTicket_Click(object sender, EventArgs e)
    {
        try
        {
          //  mpeMaxTicket.Show();

        }
        catch
        {
        }
    }
    protected void btnCancel_Click(object sender, EventArgs e)
    {
       // mpeMaxTicket.Hide();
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
    protected void grdEvent_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            LinkButton btnShowInList = (e.Row.FindControl("btnShowInList") as LinkButton);
            if (Check(75))
                grdEvent.Columns[5].Visible = true;
            else
                grdEvent.Columns[5].Visible = false;
            if (Check(10))
                grdEvent.Columns[1].Visible = true;
            else
                grdEvent.Columns[1].Visible = false;


            grdEvent.Columns[7].Visible = Check(86);
            // e.Row.Cells[7].Visible = Check(86);
            grdEvent.Columns[8].Visible = Check(87);
            grdEvent.Columns[9].Visible = Check(88);
            grdEvent.Columns[10].Visible = Check(132); ;
            HyperLink imgbtndownload = (e.Row.FindControl("imgbtndownload") as HyperLink);

            DataTable dt = Portal.TbPublic.GetPrintWay("TicketPrintSetting", null, null, "", true);
            imgbtndownload.NavigateUrl = "~/" + dt.Rows[0]["Value1"].ToString() + "?EventId=" + grdEvent.DataKeys[e.Row.RowIndex].Values[0].ToString();

            HyperLink HyperLink1 = (e.Row.FindControl("HyperLink1") as HyperLink);
            HyperLink1.Text = "رزرو غرفه";
        }
        else if (e.Row.RowType == DataControlRowType.Header)
        {
            e.Row.Cells[0].Text = Resources.Resource.Row;
            e.Row.Cells[1].Text = Resources.Resource.ShowOrder;
            e.Row.Cells[2].Text = Resources.Resource.Title;
            e.Row.Cells[3].Text = Resources.Resource.Place;
            e.Row.Cells[4].Text = Resources.Resource.TicketSalesStartTime;
            e.Row.Cells[5].Text = Resources.Resource.TicketSalesStartTime;
            e.Row.Cells[6].Text = Resources.Resource.EventType;

        }
    }
    protected void txtEventDes_HtmlCorrecting(object sender, DevExpress.Web.ASPxHtmlEditor.HtmlCorrectingEventArgs e)
    {
        e.Handled = false;
    }
    protected void BtnAddParent_Click(object sender, ImageClickEventArgs e)
    {
        Response.Redirect("EventDayParent.aspx");

    }


    protected void btnInsertMessage_Click(object sender, EventArgs e)
    {
        //int dd = Int32.Parse(hfEventId.Value);
        //Event.UpdateMessageAfterBuyTicket(Int32.Parse(hfEventId.Value), txtEventDes.Html );
        //ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "hideModal();", true);
    }
    protected void btnInsertMessage2_Click(object sender, EventArgs e)
    {
       // DataRow Dr_Save = null;
       // Dr_Save = Event.InsertEventMessage(Int32.Parse(hfEventId.Value), Int16.Parse(rdPeymentType.SelectedValue), txtEventDes.Html);
       //// Event.UpdateMessageAfterBuyTicket(Int32.Parse(hfEventId.Value), txtEventDes.Html);
       // txtEventDes.Html = "";
    }
    }