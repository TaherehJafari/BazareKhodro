using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Text;
using System.Collections.Specialized;
using System.Text.RegularExpressions;
using System.Diagnostics;

public partial class Admin_TicketDetail : System.Web.UI.Page
{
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
    protected void Page_Load(object sender, EventArgs e)
    {
        Page.MaintainScrollPositionOnPostBack = false;
        ScriptManager sm = ScriptManager.GetCurrent(this.Page);
        if (!ChecKUser())
            return;

        if (!IsPostBack)
        {
            if (Request.QueryString["Id"] != "")
            {
                DataTable dtTitle = Section.SelectActive();
                drpType.DataSource = dtTitle;
                drpType.DataTextField = "Title";
                drpType.DataValueField = "Id";
                drpType.DataBind();

                DataTable dt = Ticket.SelectAll(null, null, new object[] {"Id", Convert.ToInt32(Request["Id"])});
                lblSection.Text = dt.Rows[0]["TitleName"].ToString();
                drpType.SelectedValue = dt.Rows[0]["TitleId"].ToString();
                ViewState["Section"] = dt.Rows[0]["TitleId"].ToString();
                lblTName.Text = dt.Rows[0]["TName"].ToString();
                lblCreateDate.Text = dt.Rows[0]["CreateDate"].ToString();
                lblTrackingCod.Text = dt.Rows[0]["TrackingCod"].ToString();
                lblTickContent.Text = dt.Rows[0]["TickContent"].ToString();
                chbShowMain.Checked = Convert.ToBoolean(dt.Rows[0]["IsShow"].ToString());
                chIsPrivateMain.Checked = Convert.ToBoolean(dt.Rows[0]["IsPrivate"].ToString());
                chIsFrequentlyMain.Checked = Convert.ToBoolean(dt.Rows[0]["IsFrequently"].ToString());
                divAudio.Visible = Convert.ToBoolean(Convert.ToInt32(dt.Rows[0]["HasFile"].ToString()));
                auVoice.Src = "../Upload/FileUpload/Ticket/" + dt.Rows[0]["AudioName"].ToString();
                divFileName.Visible = dt.Rows[0]["FileName"].ToString() == string.Empty ? false : true;
                btnDownload.CommandArgument = dt.Rows[0]["FileName"].ToString();
                btnDownload.CommandName = dt.Rows[0]["FileName"].ToString();
                BindData();
            }
        }
    }
    private void BindData()
    {
        DataTable dt = Ticket.SelectParentChild(Convert.ToInt32(Request.QueryString["Id"]), null, null, null, null, new object[] { "OnlyChild", true });
        DataTable dtMain = Ticket.SelectAllDetail(null, null, new object[] { "Id", Request["Id"] });
        //-----------------------
        ViewState["Priority"] = dtMain.Rows[0]["PriorityId"].ToString();
        lblDate.Text = dtMain.Rows[0]["CreateDate"].ToString();
        lblSubject.Text = dtMain.Rows[0]["Subject"].ToString();
        lblPriority.Text = dtMain.Rows[0]["PriorityName"].ToString();
        txtsubject.Text = dtMain.Rows[0]["Subject"].ToString();
        lblTitle.Text = dtMain.Rows[0]["Title"].ToString() == string.Empty ? "----" : dtMain.Rows[0]["Title"].ToString();
        lblMetaTag.Text = dtMain.Rows[0]["MetaTag"].ToString() == string.Empty ? "----" : dtMain.Rows[0]["MetaTag"].ToString();
        txtTitle.Text = dtMain.Rows[0]["Title"].ToString();
        txtMetaTag.Text = dtMain.Rows[0]["MetaTag"].ToString();
        ViewState["ReqSMS"] = dtMain.Rows[0]["ReqSMS"].ToString();
        ViewState["SenderUserId"] = dtMain.Rows[0]["SenderUserId"].ToString();

        if (dtMain.Rows[0]["TickStatus"].ToString() == "0")
        {
            lblstatus.Text = "خوانده نشده";
        }
        else if (dtMain.Rows[0]["TickStatus"].ToString() == "1")
        {
            lblstatus.Text = "خوانده شده";
        }

        for (int i = 0; i < dt.Rows.Count; i++)
        {
            if (dt.Rows[i]["SenderUserId"].ToString() != "0")
            {
                if (dt.Rows[i]["SenderUserId"].ToString() != "")
                    ViewState["SenderUserId"] = dt.Rows[i]["SenderUserId"];

                //if (dt.Rows[i]["TickStatus"].ToString() != "1")
                //    Ticket.UpdateStatus(Convert.ToInt32(Request.QueryString["Id"]), 1);
            }
        }
        repTicketDetail.DataSource = dt;
        repTicketDetail.DataBind();
    }
    protected void repTicketDetail_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            DropDownList drpType = e.Item.FindControl("drpType") as DropDownList;

            DataTable dtTitle = Section.SelectActive();
            drpType.DataSource = dtTitle;
            drpType.DataTextField = "Title";
            drpType.DataValueField = "Id";
            drpType.DataBind();
            HiddenField hfTitleId = (HiddenField)e.Item.FindControl("hfTitleId");
            drpType.SelectedValue = hfTitleId.Value;

            HiddenField hfId = (HiddenField)e.Item.FindControl("hfId");
            if (hfId.Value != Request["Id"])
            {
                Repeater RepeaterSlave = (Repeater)e.Item.FindControl("RepeaterSlave");
                RepeaterSlave.DataSource = Ticket.SelectParentChild(Convert.ToInt32(hfId.Value), null, null, null, null, new object[] { "OnlyChild", true });
                RepeaterSlave.DataBind();
            }
        }
    }
    public void BindDrp()
    {
        DataTable  ds = Portal.PublicTable.SelectTickList();
        //----------------
        DataTable dtTitle = Section.SelectActive();
        if (dtTitle.Rows.Count > 0)
        {
            drpTitle.DataSource = dtTitle;
            drpTitle.DataTextField = "Title";
            drpTitle.DataValueField = "Id";
            drpTitle.DataBind();
            drpTitle.SelectedValue = ViewState["Section"].ToString();
            drpTitle.Enabled = false;
            Subject.Visible = true;
        }
        else
        {
            Subject.Visible = false;
        }
        // drpTitle.Items.Insert(0, new ListItem("انتخاب کنید", "0"));
        //-----------------
        drpPriority.DataSource = ds;
        drpPriority.DataTextField = "Name";
        drpPriority.DataValueField = "Value";
        drpPriority.DataBind();
        //drpPriority.SelectedValue = ViewState["Priority"].ToString();
        //drpPriority.Items.Insert(0, new ListItem("انتخاب کنید", "0"));
    }
    protected void btnReply_Click(object sender, EventArgs e)
    {
        Button btnRep = (Button)sender;
        int index = ((RepeaterItem)btnRep.NamingContainer).ItemIndex;
        Repeater RepeaterMaseter = (Repeater)((RepeaterItem)btnRep.NamingContainer).NamingContainer;
        HiddenField hfId = RepeaterMaseter.Items[index].FindControl("hfId") as HiddenField;
        hfSPId.Value = hfId.Value;

        divTicketAdd.Visible = true;
        txtName.Text = "مدیریت";
        btnsubmit2.Focus();
        BindDrp();
    }
    protected void btnMainReply_Click(object sender, EventArgs e)
    {
        hfSPId.Value = Request["Id"].ToString();

        divTicketAdd.Visible = true;
        txtName.Text = "مدیریت";
        btnsubmit2.Focus();
        BindDrp();
    }
    protected void btnSaveParent_Click(object sender, EventArgs e)
    {
        Ticket.Update(Convert.ToInt32(Request["Id"]), null, 4, true, new object[] { "TitleId", drpType.SelectedItem.Value });
        ViewState["Section"] = drpType.SelectedItem.Value;
        lblSection.Text = drpType.SelectedItem.Text;
        ScriptManager.RegisterStartupScript(Page, typeof(Page), "Refresh", string.Format("RefreshParent()"), true);
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        Button btn = sender as Button;
        RepeaterItem row = (RepeaterItem)btn.Parent;
        DropDownList ddl = row.FindControl("drpType") as DropDownList;
        HiddenField hf = row.FindControl("hfId") as HiddenField;
        Ticket.Update(Convert.ToInt32(hf.Value), null, 4, true, new object[] { "TitleId", ddl.SelectedItem.Value});
        BindData();
        ScriptManager.RegisterStartupScript(Page, typeof(Page), "Refresh", string.Format("RefreshParent()"), true);
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        int? userId = 0;
        if (Session["Admin"] != null)
        {
            string fileUploadname = null;
            string uploadId = null;

            if (ddd.Value.Trim() != string.Empty)
            {
                byte[] byteAry = Convert.FromBase64String(ddd.Value.Replace("data:audio/ogg;base64,", ""));
                MemoryStream stream = new MemoryStream(byteAry);

                FileStream file = new FileStream((HttpContext.Current.Server.MapPath(@"~\Upload\FileUpload\Ticket\" + hfFileName.Value)), FileMode.Create, FileAccess.Write);
                stream.WriteTo(file);
                file.Close();
                stream.Close();
            }

            if (FileUpload.HasFile)
            {
                string extension = null;
                extension = System.IO.Path.GetExtension(FileUpload.FileName).ToLower();

                if (FileUpload.FileName != "")
                    fileUploadname = FileUpload.FileName.Split('.')[0] + DateTime.Now.Year.ToString() + DateTime.Now.Month + DateTime.Now.Day + DateTime.Now.Hour + DateTime.Now.Millisecond + extension;
                //if (FileUpload.FileName != "" && hfImagename.Value != "")
                //    name = hfImagename.Value.Split('.')[0] + extension;

                string directory = Server.MapPath(@"~\Upload\FileUpload\Ticket\\");
                // hfImagename.Value = name;

                FileUpload.SaveAs(directory + fileUploadname);
            }
            if (Request.QueryString["Id"] != null)
            {
                DataTable Dt = Ticket.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
                if (Function.GetIntegerValue(Dt.Rows[0]["ReceiverUserId"].ToString()) != 0)
                {
                    userId = Function.GetIntegerValue(Dt.Rows[0]["ReceiverUserId"].ToString());
                }
                if (Function.GetIntegerValue(Dt.Rows[0]["SenderUserId"].ToString()) != 0)
                {
                    userId = Function.GetIntegerValue(Dt.Rows[0]["SenderUserId"].ToString());
                }
                DataRow Dr_Save = Ticket.InsertRow(0, userId, Convert.ToInt32(hfSPId.Value), txtName.Text, null,
                    Function.GetIntegerValue(drpTitle.SelectedValue), Convert.ToInt32(null), txtContent.Text, DateTime.Now, 0,
                    new object[] { "FileUpload", fileUploadname, "FileTitle", txtTitleFileUpload.Text, "IsPrivate", chIsPrivate.Checked,
                        "IsShow", chIsShow.Checked, "IsFrequently", chIsFrequently.Checked, "Price", txtPrice.Text.Replace(",", ""), "AudioName", hfFileName.Value });
                
                if (Dr_Save != null)
                {
                    if (Convert.ToBoolean(Dr_Save[0]))
                    {
                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
                        if (ViewState["SenderUserId"] != null && ViewState["SenderUserId"].ToString() != string.Empty)
                            SendSms();
                    }
                    else
                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
                }
                else
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
            } 
        }
    }
    protected void btnDownload_Click(object sender, EventArgs e)
    {
        try
        {
            Button btn = (Button)sender;
            string strURL = btn.CommandArgument;
            string _exeption = Path.GetExtension(strURL);
            string fileName = btn.CommandName;
           
            Response.ContentType = "application/octet-stream";

            byte[] Content = File.ReadAllBytes(Server.MapPath(@"~\Upload\FileUpload\Ticket\\" + strURL));
            Response.AddHeader("content-disposition", "attachment; filename=" + HttpUtility.UrlEncode(strURL, System.Text.Encoding.UTF8));
            //Response.AddHeader("content-disposition", "attachment; filename=" + fileName + _exeption );
            Response.BufferOutput = true; ;
            Response.OutputStream.Write(Content, 0, Content.Length);
            Response.End();
        }
        catch (Exception ex)
        {
        }
    }
    protected void chbShowMain_CheckedChanged(object sender, EventArgs e)
    {
        int Id = Convert.ToInt32(Request["Id"]);
        Ticket.Update(Id, chbShowMain.Checked, 2, true);
    }
    protected void chIsPrivateMain_CheckedChanged(object sender, EventArgs e)
    {
        int Id = Convert.ToInt32(Request["Id"]);
        Ticket.Update(Id, chIsPrivateMain.Checked, 1, true);
    }
    protected void chIsFrequentlyMain_CheckedChanged(object sender, EventArgs e)
    {
        int Id = Convert.ToInt32(Request["Id"]);
        Ticket.Update(Id, chIsFrequentlyMain.Checked, 3, true);
    }
    protected void chbShow_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox chb=(CheckBox)sender;
        RepeaterItem row = (RepeaterItem)chb.NamingContainer;
        HiddenField hfId = (HiddenField)row.FindControl("hfId");
        int Id = Convert.ToInt32(hfId.Value);
        Ticket.Update(Id, chb.Checked, 2, true);
    }
    protected void chIsPrivate_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox chb = (CheckBox)sender;
        RepeaterItem row = (RepeaterItem)chb.NamingContainer;
        HiddenField hfId = (HiddenField)row.FindControl("hfId");
        int Id = Convert.ToInt32(hfId.Value);
        Ticket.Update(Id, chb.Checked, 1, true);
    }
    protected void chIsFrequently_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox chb = (CheckBox)sender;
        RepeaterItem row = (RepeaterItem)chb.NamingContainer;
        HiddenField hfId = (HiddenField)row.FindControl("hfId");
        int Id = Convert.ToInt32(hfId.Value);
        Ticket.Update(Id, chb.Checked, 3, true);
    }
    private void SendSms()
    {
        try
        {
            DataTable dtDescription = SmsInfo.SelectRowClient(28, false);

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
                DataTable dtShopUser = ShopUser.SelectRow(Convert.ToInt32(ViewState["SenderUserId"]));
                string mobile = dtShopUser.Rows[0]["Mobile"].ToString();

                DataTable dt = SettingsPost.SelectRow(1);
                DataTable dtSmsSeting = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "SmsSeting" });
                string desc = dtDescription.Rows[0]["MainContent"].ToString().Replace("{0}", MySite).Replace("{1}", SiteName);


                if (!string.IsNullOrEmpty(dtSmsSeting.Rows[0]["Description"].ToString()))
                {
                    string[] Array = dtSmsSeting.Rows[0]["Description"].ToString().Split(',');

                    NameValueCollection _NameValueCollection = new NameValueCollection();

                    _NameValueCollection.Add(Array[0], dt.Rows[0]["UserName"].ToString());
                    _NameValueCollection.Add(Array[1], dt.Rows[0]["Password"].ToString());
                    _NameValueCollection.Add(Array[2], dt.Rows[0]["Number"].ToString());
                    _NameValueCollection.Add(Array[3], mobile);
                    _NameValueCollection.Add(Array[4], getText(desc));

                    WebClient _CLIENT = new WebClient();
                    byte[] response = _CLIENT.UploadValues(dt.Rows[0]["Adress"].ToString(), _NameValueCollection);
                    string result = System.Text.Encoding.UTF8.GetString(response);

                    //------ثبت ارسال در دیتابیس
                    DataRow Dr_Save = Send.InsertRow(null, getText(desc), false, false, dt.Rows[0]["Number"].ToString(), DateTime.Now, -1, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });
                    if (Dr_Save != null)
                    {
                        if (Convert.ToBoolean(Dr_Save[0]))
                        {
                            int sendId = Convert.ToInt32(Dr_Save[2]);
                            StringBuilder _Sb = new StringBuilder();
                            _Sb.Append("<root><item><IdUser>" + Session["UserId"].ToString() + "</IdUser><SmsId>" + result.ToString().Split('\r')[0] + "</SmsId><S>0</S></item></root>");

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
    public string getText(string html)
    {
        return Regex.Replace(html, "<(.|\\n)*?>", string.Empty);
    }
    protected void btnSaveMeta_Click(object sender, EventArgs e)
    {
        DataRow drRet = Ticket.Update(Convert.ToInt32(Request["Id"]), null, 5, true, new object[] { "Title", txtTitle.Text.Replace("----", ""),
            "MetaTag", txtMetaTag.Text.Replace("----", "") });
        if (drRet != null && Convert.ToBoolean(drRet["Valid"]))
        {
            lblTitle.Text = txtTitle.Text;
            lblMetaTag.Text = txtMetaTag.Text;
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "HideDiv", "HideMetaTag();", true);
        }
        else
            lblError.Text = "عملیات با خطا موجه شد.";
    }
    protected void RepeaterSlave_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
    }
    protected void imgBtnDelete_Click(object sender, ImageClickEventArgs e)
    {
        ImageButton img = sender as ImageButton;
        Ticket.DeleteRow(Convert.ToInt32(img.CommandArgument));
        BindData();
    }
}