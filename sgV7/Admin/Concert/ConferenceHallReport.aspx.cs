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

public partial class Admin_Concert_ConferenceHallReport : System.Web.UI.Page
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 164))
                    Response.Redirect("~/Admin/NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 164);
                    ViewState.Add("Permission", dtpermisson);



                }
            }

            BindDrpHall();

            Bindgrid();

        }



    }

    private void Download_File(string fileName)
    {
        Response.ContentType = "application/octet-stream";
        byte[] Content = File.ReadAllBytes(Server.MapPath(@"~\Upload\\" + fileName));
        Response.AddHeader("content-disposition", "attachment; filename=" + HttpUtility.UrlEncode(fileName, System.Text.Encoding.UTF8));
        Response.BufferOutput = true; ;
        Response.OutputStream.Write(Content, 0, Content.Length);
        Response.End();
               
    }


    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        txtTicket.Text = StartDate.Text = EndDate.Text = "";
        drpCategoryHall.Value = null;
        drpPaymentWay.SelectedValue = "-1";
        Bindgrid();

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
        DataTable Dt_Category = Hall.SelectAll_Hall(Int32.Parse(Session["Admin"].ToString()), 3);///3 Conference Hall
        drpCategoryHall.DataSource = Dt_Category;
        drpCategoryHall.TextField = "Name";
        drpCategoryHall.ValueField = "HallId";
        drpCategoryHall.DataBind();
        drpCategoryHall.Items.Insert(0, new ListEditItem("انتخاب کنید", null));

    }

    protected void grdConferenceHall_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdConferenceHall.PageIndex = e.NewPageIndex;
        Bindgrid();
    }
    protected void grdConferenceHall_RowCommand(object sender, GridViewCommandEventArgs e)
    {

        if (e.CommandName == "Confirm")
        {
            string[] info = e.CommandArgument.ToString().Split('~');
            string FactorId = info[2];
            string OrderPaymentId = info[0];
            string Price = info[1];
            lblModalTitle.Text = "تائید پرداخت فاکتور با شماره " + FactorId;
            txtFactorPrice.Text = Int64.Parse(Price).ToString("N0");
            txtNewFactorPrice.Text = Int64.Parse(Price).ToString("N0");
            hfOrderPaymentId.Value = OrderPaymentId;
            // ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAddSansReserveMethod('{0}','{1}','{2}','{3}','{4}','{5}','{6}' )", "AddHallSansReserveMethod.aspx", Request.QueryString["HallId"].ToString(), info[0], info[1], Request.QueryString["Name"].ToString(), date[0], date[1]), true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "alert", "ShowPopup();", true);

        }
        if (e.CommandName == "Download")
        {
            Download_File(e.CommandArgument.ToString());
        }
    }

    public void Bindgrid(bool Paging = true)
    {
        int totalPages = 0;
        totalPages = Hall.ConferenceHallReport_Count(new object[] { "TicketId ", Function.GetIntegerValue(txtTicket.Text), "HallId", Function.GetIntegerValue(drpCategoryHall.Value), "StartDate", Function.ConvertToMiladi(StartDate.Text), "EndDate", Function.ConvertToMiladi(EndDate.Text), "PaymentWayId", Function.GetIntegerValue(Int32.Parse(drpPaymentWay.SelectedValue) == -1 ? null : drpPaymentWay.SelectedValue),"UserId", Int32.Parse(Session["Admin"].ToString()) });
        int Start = ((grdConferenceHall.PageIndex == 0 ? 1 : grdConferenceHall.PageIndex) * grdConferenceHall.PageSize) - grdConferenceHall.PageSize;
        int End = grdConferenceHall.PageSize;

        int Pages = totalPages % grdConferenceHall.PageSize == 0 ? totalPages / grdConferenceHall.PageSize : totalPages / grdConferenceHall.PageSize + 1;
        custPager.TotalPages = Pages;
        DataTable dt = Hall.ConferenceHallReport(new object[] { "Start", Start, "End", End, "TicketId ", Function.GetIntegerValue(txtTicket.Text), "HallId", Function.GetIntegerValue(drpCategoryHall.Value), "StartDate", Function.ConvertToMiladi(StartDate.Text), "EndDate", Function.ConvertToMiladi(EndDate.Text), "PaymentWayId", Function.GetIntegerValue(Int32.Parse(drpPaymentWay.SelectedValue) == -1 ? null : drpPaymentWay.SelectedValue), "UserId", Int32.Parse(Session["Admin"].ToString()) });
        grdConferenceHall.DataSource = dt;
        grdConferenceHall.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging2(Pages, pageindex);
        }


       // UpdatePanel.Update();

    }
    protected void grdConferenceHall_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HiddenField hfFactorId = (e.Row.FindControl("hfFactorId") as HiddenField);
            HiddenField hfTrackingCode = (e.Row.FindControl("hfTrackingCode") as HiddenField);
            HiddenField hfPaymentWay = (e.Row.FindControl("hfPaymentWay") as HiddenField);
            HiddenField hfConfirm = (e.Row.FindControl("hfConfirm") as HiddenField);
            LinkButton lnkbtnConfirm = (e.Row.FindControl("lnkbtnConfirm") as LinkButton);

            if (hfPaymentWay.Value.ToString() == "2" && bool.Parse(hfConfirm.Value)) //پرداخت نقدی و تایید شده است
                lnkbtnConfirm.Visible = false;
            //else
            //    lnkbtnConfirm.Visible = true;
            Repeater RpPrint = (e.Row.FindControl("RpPrint") as Repeater);
            DataTable dt = null;
            if (hfPaymentWay.Value.ToString() == "3" || (hfPaymentWay.Value.ToString() == "2" && bool.Parse(hfConfirm.Value)))
                dt = Portal.TbPublic.GetPrintWay("TicketPrintConferenceHall", Int32.Parse(Session["Admin"].ToString()), Int32.Parse(hfFactorId.Value), hfTrackingCode.Value, null);

            RpPrint.DataSource = dt;
            RpPrint.DataBind();

        }
    }
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdConferenceHall.PageSize = e.CurrentPageSize;
        grdConferenceHall.PageIndex = e.CurrentPageNumber;
        pageindex = e.CurrentPageNumber;
        Bindgrid(true);
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {

        Bindgrid();

    }



    protected void imgbtnExport_Click(object sender, ImageClickEventArgs e)
    {

        ExportGridToExcel(grdConferenceHall);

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
    protected void btnsave_Click(object sender, EventArgs e)
    {
        DataTable dtresult = Portal.ConcertTicket.UpdateForHallByPaymentwithOrder(Int32.Parse(hfOrderPaymentId.Value), Int64.Parse(txtNewFactorPrice.Text.Replace(",", "")));
        if (dtresult.Rows.Count > 0)
        {


            int? AdminId = null;
            if (Session["Admin"] != null)
                AdminId = Int32.Parse(Session["Admin"].ToString());

            farhaniPersianDate.cDate perDate = new farhaniPersianDate.cDate();
            perDate.separatorChar = '/';
            perDate.displyFormat = "dn;dd;MM;YY";
            SendSms(dtresult.Rows[0]["TicketId"].ToString(), "", dtresult.Rows[0]["Mobile"].ToString(), dtresult.Rows[0]["PriceAll"].ToString(), dtresult.Rows[0]["HallName"].ToString(), dtresult.Rows[0]["ChairCount"].ToString(), dtresult.Rows[0]["Name"].ToString() + " " + dtresult.Rows[0]["LastName"].ToString(), dtresult.Rows[0]["IdentificationCode"].ToString(), dtresult.Rows[0]["HallType"].ToString(), Function.ConvertToShamsi(DateTime.Parse(dtresult.Rows[0]["StartReserveDate"].ToString())), Function.ConvertToShamsi(DateTime.Parse(dtresult.Rows[0]["EndReserveDate"].ToString())), dtresult.Rows[0]["SansTime"].ToString(), dtresult.Rows[0]["SansDay"].ToString(), dtresult.Rows[0]["ManagerMobile"].ToString(), false, 5);
            Bindgrid();
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("ShowMessage('{0}')", " تایید پرداخت رکورد با موفقیت انجام شد"), true);
        }

    }
    public string getText(string html)
    {
        return Regex.Replace(html, "<(.|\\n)*?>", string.Empty);
    }
    private void SendSms(string Factor, string TrackingCode, string Mobile, string Price, string HallName, string Count, string Name, string IdentificationCode, string HallType, string StartReserve, string EndReserve, string SansTime, string SansDay, string ManagerMobile, bool HasInstallmentPayment = false, int PaymentType = 1)
    {
        try
        {

            DataTable dtDescription = null;
            dtDescription = SmsInfo.SelectRowClient(62, false);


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
                //رزرو سالن های ورزشی باید یک پیامک هم برای مدیر سالن برود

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

}