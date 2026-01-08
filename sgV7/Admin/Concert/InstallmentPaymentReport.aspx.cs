using DevExpress.Web;
using DevExpress.Web.ASPxTreeList;
using Portal;
using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections.Specialized;
using System.Net;
using System.Text;
using System.Web;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.IO;

public partial class Admin_Concert_InstallmentPaymentReport : System.Web.UI.Page
{
    private static int pageindex = 0;
    private static DataSet dsReport = null;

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
    public override void VerifyRenderingInServerForm(Control control)
    {
        //base.VerifyRenderingInServerForm(control);
    }
    protected void Page_Load(object sender, EventArgs e)
    {


        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 153))
                    Response.Redirect("~/Admin/NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 153);
                    ViewState.Add("Permission", dtpermisson);



                }
            }

            BindDrpHall();



        }



    }
    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {

        Bindgrid();
        BindTicketGrid(hfInstallmentId.Value);
        DataView view = new DataView(dsReport.Tables[0]);
        DataTable dtQueryTable = view.ToTable(false, new string[] { "TicketId", "ChairCount", "fullname" });
        BindInstallmentPaymentGrid(hfTicketId.Value.ToString(), dtQueryTable);
    }

    public bool CheckDate(string Date)
    {
        bool result = true;
        DateTime EndDate = DateTime.Parse(Date);
        if (EndDate.Date < DateTime.Now.Date)
            result = false;

        return result;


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
    private void BindDrpHall()
    {
        DataTable Dt_Category = Hall.SelectAll_Hall(Int32.Parse(Session["Admin"].ToString()),1);
        drpCategoryHall.DataSource = Dt_Category;
        drpCategoryHall.TextField = "Name";
        drpCategoryHall.ValueField = "HallId";
        drpCategoryHall.DataBind();
        drpCategoryHall.Items.Insert(0, new ListEditItem("انتخاب کنید", null));

    }


    public void Bindgrid(bool Paging = true)
    {
        int totalPages = 0;
        int? hallId = Function.GetIntegerValue(drpCategoryHall.Value);
        dsReport = Hall.GetReportInstallmentPayment(new object[] { "HallId ", Function.GetIntegerValue(drpCategoryHall.Value), "StartDate", Function.ConvertToMiladi(StartDate.Text), "EndDate", Function.ConvertToMiladi(EndDate.Text) });
        DataTable dtHall = dsReport.Tables[0];
        totalPages = dtHall.Rows.Count;



        int Start = ((grdInstallmentPayment.PageIndex == 0 ? 1 : grdInstallmentPayment.PageIndex) * grdInstallmentPayment.PageSize) - grdInstallmentPayment.PageSize;
        int End = grdInstallmentPayment.PageSize;
        int Pages = totalPages % grdInstallmentPayment.PageSize == 0 ? totalPages / grdInstallmentPayment.PageSize : totalPages / grdInstallmentPayment.PageSize + 1;
        custPager.TotalPages = Pages;
        if (dtHall.Rows.Count > 0)
            // grdInstallmentPayment.DataSource = dtHall.Select("RowNumber > " + Start.ToString()).AsEnumerable().Take(End).CopyToDataTable();
            grdInstallmentPayment.DataSource = dtHall.Select("RowNumber > " + Start.ToString()).AsEnumerable().Take(End).CopyToDataTable();
        else
            // grdInstallmentPayment.DataSource = dtHall;
            grdInstallmentPayment.DataSource = dtHall;
        grdInstallmentPayment.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging2(Pages, pageindex);
        }

        UpdatePanel.Update();

    }
    protected void custPager_Ticket_PageChanged(object sender, CustomPageChangeArgs e)
    {
        //gvTicket.PageSize = e.CurrentPageSize;
        //gvTicket.PageIndex = e.CurrentPageNumber;
        //pageindex = e.CurrentPageNumber;
        //BindTicketGrid(hfInstallmentId.Value);
    }
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdInstallmentPayment.PageSize = e.CurrentPageSize;
        grdInstallmentPayment.PageIndex = e.CurrentPageNumber;
        pageindex = e.CurrentPageNumber;
        Bindgrid(true);
    }
    protected void custPager_InstallmentPaymentInfo_PageChanged(object sender, CustomPageChangeArgs e)
    {

    }

    protected void grdInstallmentPayment_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdInstallmentPayment.PageIndex = e.NewPageIndex;
        Bindgrid();

    }
    protected void gvTicket_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gvTicket.PageIndex = e.NewPageIndex;
        BindTicketGrid(hfInstallmentId.Value);

    }
    protected void gvInstallmentPaymentInfo_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {


    }



    protected void grdInstallmentPayment_RowCommand(object sender, GridViewCommandEventArgs e)
    {

        if (e.CommandName == "ShowTicket")
        {
            hfInstallmentId.Value = e.CommandArgument.ToString();
            BindTicketGrid(e.CommandArgument.ToString());

            pnlTicket.Visible = true;

        }

    }
    protected void gvTicket_RowCommand(object sender, GridViewCommandEventArgs e)
    {

        if (e.CommandName == "Show")
        {

            DataView view = new DataView(dsReport.Tables[0]);
            DataTable dtQueryTable = view.ToTable(false, new string[] { "TicketId", "ChairCount", "fullname" });

            hfTicketId.Value = e.CommandArgument.ToString();
            BindInstallmentPaymentGrid(e.CommandArgument.ToString(), dtQueryTable);
            pnlInstallmentPaymentInfo.Visible = true;

        }

    }
    protected void gvInstallmentPaymentInfo_RowCommand(object sender, GridViewCommandEventArgs e)
    {

        if (e.CommandName == "EditRow")
        {
            //HiddenField hfFactorId = (HiddenField)e.CommandSource;
            HiddenField hfFactorId = (((e.CommandSource as ImageButton).Parent.FindControl("hfFactorId")) as HiddenField);

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenEditInstallmentPaymentInfo('{0}','{1}')", e.CommandArgument, hfFactorId.Value), true);
            Bindgrid();
        }
        //else if (e.CommandName == "Confirm")
        //{
        //    //ImageButton lnkBtn = (ImageButton)e.CommandSource;
        //    //GridViewRow myRow = (GridViewRow)lnkBtn.Parent.Parent;  // the row
        //    //GridView myGrid = (GridView)sender; // the gridview
        //    //string ID = myGrid.DataKeys[myRow.RowIndex].Value.ToString();
        //    DataRow Dr_Save = InstallmentPayment.Ticket_UpdateConfirmInstallPaymentStatus(Convert.ToInt32(e.CommandArgument.ToString()),1);

        //    if (Dr_Save != null)
        //    {
        //        if (Convert.ToBoolean(Dr_Save[0]))
        //              ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("SendMessage('{0}')", "  عملیات تائید با موفقیت انجام شد."), true);
        //        //else
        //        //{
        //        //    if (Convert.ToInt16(Dr_Save[2]) == 1)
        //        //        ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("SendMessage('{0}')", "شما قبلا عملیات تائید را انجام داده اید."), true);
        //        //    else if (Convert.ToInt16(Dr_Save[2]) == -1)
        //        //        ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("SendMessage('{0}')", "شما قبلا عملیات لغو را انجام داده اید."), true);
        //        //    else
        //        //        ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  عملیات لغو با مشکل مواجه شده است"), true);
        //        //}
        //    }
        //    else
        //        ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  عملیات تائید با مشکل مواجه شده است"), true);
        //}
        //else if (e.CommandName == "DenyInstallmentPayment") 
        //{
        //    //ImageButton lnkBtn = (ImageButton)e.CommandSource;
        //    //GridViewRow myRow = (GridViewRow)lnkBtn.Parent.Parent;  // the row
        //    //GridView myGrid = (GridView)sender; // the gridview
        //    //string ID = myGrid.DataKeys[myRow.RowIndex].Value.ToString();
        //    DataRow Dr_Save = InstallmentPayment.Ticket_UpdateConfirmInstallPaymentStatus(Convert.ToInt32(e.CommandArgument.ToString()), -1);

        //    if (Dr_Save != null)
        //    {
        //        if (Convert.ToBoolean(Dr_Save[0]))
        //            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("SendMessage('{0}')", "  عملیات لغو با موفقیت انجام شد."), true);

        //        //else
        //        //{
        //        //   if (Convert.ToInt16(Dr_Save[2]) == 1)
        //        //        ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("SendMessage('{0}')", "شما قبلا عملیات تائید را انجام داده اید."), true);
        //        //    else if (Convert.ToInt16(Dr_Save[2]) == -1)
        //        //        ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("SendMessage('{0}')", "شما قبلا عملیات لغو را انجام داده اید."), true);
        //        //   else
        //        //        ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  عملیات لغو با مشکل مواجه شده است"), true);
        //        //}

        //    }
        //     else
        //     ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  عملیات لغو با مشکل مواجه شده است"), true);
        //}


    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
        pnlTicket.Visible = pnlInstallmentPaymentInfo.Visible = false;
    }

    private void BindTicketGrid(string ticketId, bool Paging = true)
    {
        if (ticketId.Length > 0)
        {
            DataTable dtticket = (dsReport.Tables[2].Select("TicketId=" + ticketId.ToString())).CopyToDataTable();
            if (dtticket.Rows.Count > 0)
            {


                gvTicket.DataSource = dtticket;//.Select("RowNumber > " + Start.ToString()).AsEnumerable().Take(End).CopyToDataTable();
                gvTicket.DataBind();


            }
            else
            {
                gvTicket.DataSource = null;
                gvTicket.DataBind();
            }
        }

    }


    private void BindInstallmentPaymentGrid(string TicketId, DataTable dtinfo, bool Paging = true)
    {
        if (dsReport != null)
        {
            DataTable dtInstallmentPayment = dsReport.Tables[3];
            var InstallmentPayment = from customer in dtInstallmentPayment.AsEnumerable()
                                     where (customer.Field<int?>("TicketId") == Function.GetIntegerValue(TicketId))
                                     select new
                                     {
                                         Id = customer.Field<int>("Id"),
                                         RowNumber = customer.Field<Int64>("RowNumber"),
                                         TicketId = customer.Field<int>("TicketId"),
                                         CheckNumber = customer.Field<string>("CheckNumber"),
                                         CheckDate = customer.Field<DateTime?>("CheckDate") != null && customer.Field<DateTime?>("CheckDate").ToString().Length > 0 ? Function.ConvertToShamsi(customer.Field<DateTime>("CheckDate")) : "",
                                         CheckPrice = customer.Field<Int64>("CheckPrice"),
                                         CheckBank = customer.Field<string>("CheckBank"),
                                         ConfirmInstallPaymentStatus = customer.Field<Int16>("ConfirmInstallPaymentStatus"),
                                     };


            var JoinResult = (from p in dtinfo.AsEnumerable()
                              join t in dtInstallmentPayment.AsEnumerable().ToList()
                              on p.Field<int>("TicketId") equals t.Field<int>("TicketId")
                              where (p.Field<int?>("TicketId") == Function.GetIntegerValue(TicketId))
                              select new
                              {

                                  Id = t.Field<int>("Id"),
                                  RowNumber = t.Field<Int64>("RowNumber"),
                                  TicketId = t.Field<int>("TicketId"),
                                  CheckNumber = t.Field<string>("CheckNumber"),
                                  CheckDate = t.Field<DateTime?>("CheckDate") != null && t.Field<DateTime?>("CheckDate").ToString().Length > 0 ? Function.ConvertToShamsi(t.Field<DateTime>("CheckDate")) : "",
                                  CheckPrice = t.Field<Int64>("CheckPrice"),
                                  CheckBank = t.Field<string>("CheckBank"),
                                  Fullname = p.Field<string>("fullname"),
                                  ChairCount = p.Field<int>("ChairCount"),
                                  //HallSansName = p.Field<string>("HallSansName"),
                                  // DayName = p.Field<string>("DayName"),
                                  //DateRange = p.Field<string>("DateRange"),
                                  //HallName = p.Field<string>("HallName"),
                                  ConfirmInstallPaymentStatus = t.Field<Int16>("ConfirmInstallPaymentStatus"),
                                  TrackingCode = t.Field<Guid>("TrackingCode"),

                              }).ToList();


            gvInstallmentPaymentInfo.DataSource = JoinResult.ToList();
            gvInstallmentPaymentInfo.DataBind();



        }
        else
            Response.Redirect(Request.Url.AbsoluteUri);
    }


    protected void imgbtnExport_Click(object sender, ImageClickEventArgs e)
    {

        ExportGridToExcel(gvInstallmentPaymentInfo);

    }
    protected void imgchangePrice_Click(object sender, ImageClickEventArgs e)
    {
        Int64 price = 0;
        StringBuilder Xml = new StringBuilder("<root>");
        for (int i = 0; i <= gvInstallmentPaymentInfo.Rows.Count - 1; i++)
        {
            GridViewRow row = gvInstallmentPaymentInfo.Rows[i];
            TextBox txtPrice = (TextBox)row.FindControl("txtPrice");
            price += Int64.Parse(txtPrice.Text);
        }
        for (int i = 0; i <= gvInstallmentPaymentInfo.Rows.Count - 1; i++)
        {
            GridViewRow row = gvInstallmentPaymentInfo.Rows[i];
            TextBox txtPrice = (TextBox)row.FindControl("txtPrice");
            HiddenField hfFactorId = (HiddenField)row.FindControl("hfFactorId");
            Xml.Append("<item><TicketId>" + hfFactorId.Value.ToString() + "</TicketId><TotalPrice>" + price.ToString()+ "</TotalPrice><Id>" + gvInstallmentPaymentInfo.DataKeys[i].Values[0] + "</Id>");
            Xml.Append("<Price>" + txtPrice.Text + "</Price></item>");

        }
        Xml.Append("</root>");
        DataRow Dr_Save = InstallmentPayment.InstallmentPaymentInfoSave(new object[] { "XmlInfo", Xml.ToString()});
        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save[0]))
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("SendMessage('{0}')", "  عملیات  با موفقیت انجام شد."), true);
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", Dr_Save[1].ToString()), true);
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  دوباره تلاش کنید"), true);

    }

    protected void imgok_Click(object sender, ImageClickEventArgs e)
    {
        DataSet ds = InstallmentPayment.Ticket_UpdateConfirmInstallPaymentStatus(Convert.ToInt32(hfTicketId.Value), 1);
        DataRow[] Dr_Save = ds.Tables[1].Select();
        DataTable dtresult = ds.Tables[0];
        if (Dr_Save[0] != null)
        {
            if (Convert.ToBoolean(Dr_Save[0][0]))
            {
                if (dtresult.Rows[0]["Mobile"].ToString().Length > 0)
                    SendSms(dtresult.Rows[0]["TicketId"].ToString(), dtresult.Rows[0]["OrderPaymentId"].ToString(), dtresult.Rows[0]["Mobile"].ToString(), dtresult.Rows[0]["PriceAll"].ToString(), dtresult.Rows[0]["HallName"].ToString(), dtresult.Rows[0]["ChairCount"].ToString(), dtresult.Rows[0]["Name"].ToString() + " " + dtresult.Rows[0]["LastName"].ToString(), dtresult.Rows[0]["IdentificationCode"].ToString(), dtresult.Rows[0]["HallType"].ToString(), Function.ConvertToShamsi(DateTime.Parse(dtresult.Rows[0]["StartReserveDate"].ToString())), Function.ConvertToShamsi(DateTime.Parse(dtresult.Rows[0]["EndReserveDate"].ToString())), dtresult.Rows[0]["SansTime"].ToString(), dtresult.Rows[0]["SansDay"].ToString(), dtresult.Rows[0]["ManagerMobile"].ToString(), false);

                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("SendMessage('{0}')", "  عملیات تائید با موفقیت انجام شد."), true);
            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  عملیات تائید با مشکل مواجه شده است"), true);

        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  عملیات تائید با مشکل مواجه شده است"), true);


    }
    private void SendSms(string Factor, string TrackingCode, string Mobile, string Price, string HallName, string Count, string Name, string IdentificationCode, string HallType, string StartReserve, string EndReserve, string SansTime, string SansDay, string ManagerMobile, bool HasInstallmentPayment = false)
    {
        try
        {

            DataTable dtDescription = null;
            if (HallType == "4") //مشاوره
                dtDescription = SmsInfo.SelectRowClient(50, false);
            else if (HallType == "1")
                dtDescription = SmsInfo.SelectRowClient(54, false);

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
                desc = dtDescription.Rows[0]["MainContent"].ToString().Replace("{1}", SiteName).Replace("{2}", Name).Replace("{3}", HallName).Replace("{4}", SansDay).Replace("{5}", SansTime).Replace("{6}", StartReserve + " تا " + EndReserve).Replace("{7}", Factor);
                if (HasInstallmentPayment == true)
                    desc += "رزرو به صورت موقت می باشد ، برای نهایی شدن تا 5 روز آینده با در دست داشتن مدارک ،به واحد درآمد شهرداری مراجعه نمایید. ";

                if (!string.IsNullOrEmpty(dtSmsSeting.Rows[0]["Description"].ToString()))
                {
                    string[] Array = dtSmsSeting.Rows[0]["Description"].ToString().Split(',');

                    NameValueCollection _NameValueCollection = new NameValueCollection();

                    _NameValueCollection.Add(Array[0], dt.Rows[0]["UserName"].ToString());
                    _NameValueCollection.Add(Array[1], dt.Rows[0]["Password"].ToString());
                    _NameValueCollection.Add(Array[2], dt.Rows[0]["Number"].ToString());
                    _NameValueCollection.Add(Array[3], Mobile);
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
                if (HallType == "1") //رزرو سالن های ورزشی باید یک پیامک هم برای مدیر سالن برود
                {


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

        }
        catch (Exception ex)
        {
        }
    }

    protected void imgCancel_Click(object sender, ImageClickEventArgs e)
    {

        //DataRow Dr_Save = InstallmentPayment.Ticket_UpdateConfirmInstallPaymentStatus(Convert.ToInt32(hfTicketId.Value), -1);
        DataSet ds = InstallmentPayment.Ticket_UpdateConfirmInstallPaymentStatus(Convert.ToInt32(hfTicketId.Value), 1);
        DataRow[] Dr_Save = ds.Tables[1].Select();

        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save[0]))
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("SendMessage('{0}')", "  عملیات لغو با موفقیت انجام شد."), true);
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  عملیات لغو با مشکل مواجه شده است"), true);

        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  عملیات لغو با مشکل مواجه شده است"), true);

    }
    public string getText(string html)
    {
        return Regex.Replace(html, "<(.|\\n)*?>", string.Empty);
    }
    private void ExportGridToExcel(GridView grvReport)
    {


        string FileName = "Sheet" + DateTime.Now.Ticks + ".xls";
        StringWriter strwritter = new StringWriter();
        HtmlTextWriter htmltextwrtter = new HtmlTextWriter(strwritter);
        Response.ContentType = "application/vnd.ms-excel";
        Response.ContentEncoding = System.Text.Encoding.Unicode;
        Response.BinaryWrite(System.Text.Encoding.Unicode.GetPreamble());
        Response.AppendHeader("Content-Disposition", "attachment; filename=" + FileName);
        grvReport.RenderControl(htmltextwrtter);


        Response.Write(strwritter.ToString());
        Response.End();

    }

    public string GetStatus(string ConfrimInstallmentpaymentStatus)
    {
        string result = "";
        switch (Int16.Parse(ConfrimInstallmentpaymentStatus))
        {
            case 0:
                result = "در انتظار بررسی";
                break;
            case 1:
                result = "تائید شده";
                break;
            case -1:
                result = "لغو شده";
                break;
        }
        return result;

    }
    protected void grdInstallmentPayment_DataBound(object sender, EventArgs e)
    {
        for (int i = 0; i < grdInstallmentPayment.Rows.Count; i++)
        {
            Label lbltId = (Label)(grdInstallmentPayment.Rows[i].FindControl("lbltId"));
            var result = from r in dsReport.Tables[1].AsEnumerable()
                         where r.Field<int>("TicketId") == Int32.Parse(lbltId.Text)
                         select r;
            GridView grvHallSport = (GridView)(grdInstallmentPayment.Rows[i].FindControl("grdHallSport"));
            if (result.Count() > 0)
            {
                DataTable dtResult = result.CopyToDataTable();
                grvHallSport.DataSource = dtResult;
            }
            else
                grvHallSport.DataSource = null;
            grvHallSport.DataBind();


        }
    }
    protected void gvInstallmentPaymentInfo_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (e.Row.RowIndex == 0)
            {
                HiddenField hfFactorId = (e.Row.FindControl("hfFactorId") as HiddenField);
                HiddenField hfStatus = (e.Row.FindControl("hfStatus") as HiddenField);
                HiddenField hfTrackingCode = (e.Row.FindControl("hfTrackingCode") as HiddenField);

                if (Int32.Parse(hfStatus.Value) > 0)
                {

                    DataTable dt = Portal.TbPublic.GetPrintWay("TicketPrintHallReserve", Int32.Parse(Session["Admin"].ToString()), Int32.Parse(hfFactorId.Value), hfTrackingCode.Value.ToString(), true);
                    Repeater RpPrint = (e.Row.FindControl("RpPrint") as Repeater);
                    RpPrint.DataSource = dt;
                    RpPrint.DataBind();
                }
            }
        }
    }
}