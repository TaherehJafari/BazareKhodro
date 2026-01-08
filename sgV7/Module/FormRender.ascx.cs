using Portal;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Linq;
using System.Net;
using System.Text;
using Portal;
using System.Text.RegularExpressions;
using System.Configuration;
using System.Web.UI.HtmlControls;
using System.Collections.Generic;
using System.Xml.Linq;
using System.Web.UI.WebControls;
using System.Xml;
using System.IO;
using System.Collections.Specialized;
using System.Web.UI;
using System.Net.Mail;
using System.Web;
using System.Collections;

public partial class Module_FormRender : System.Web.UI.UserControl
{
    private bool _IsShowIndex = false;
    public bool IsShowIndex
    {
        get
        {
            return _IsShowIndex;
        }
        set { _IsShowIndex = value; }
    }

   // Page_Init
    protected void Page_Init(object sender, EventArgs e)
    {
        //if(!IsPostBack)
        BindForm(IsShowIndex);
       // updatePanelList.Update();
               
    }
    //protected void Page_Load(object sender, EventArgs e)
    //{
    //    Page.Form.Attributes.Add("enctype", "multipart/form-data");
    //}
    
    private void BindForm(bool IsShowIndex)
    {
        if (Request.QueryString["IdParent"] != null)
            hfFormId.Value = Request.QueryString["IdParent"].ToString();

        DataTable dt = ProductDetail.SelectProductDetailFormResualt(Function.GetIntegerValue(hfFormId.Value), IsShowIndex);

        if (dt.Rows.Count > 0)
        {
            hfFormId.Value = dt.Rows[0]["FormId"].ToString();
            DataTable dtForm = OrderForm.SelectRow(Convert.ToInt32(hfFormId.Value));
            dvForm.Visible = false;

            if (Convert.ToBoolean(dtForm.Rows[0]["IsShow"])) 
            {
                if (Session["UserId"] != null || !Convert.ToBoolean(dtForm.Rows[0]["IsAccess"]))
                {
                    dvDescription.Text = dtForm.Rows[0]["FormDescription"].ToString();
                    lbltitle.Text = dtForm.Rows[0]["Title"].ToString();
                    dvForm.Visible = true;
                    rpParent.DataSource = dt;
                    rpParent.DataBind();
                }
                else
                {
                    lblmsg.Text = "کاربر گرامی شما به این قسمت دسترسی ندارید.لطفا وارد سیستم شوید یا ثبت نام نمائید.";
                }
            }            
        }        
    }

    protected void rpParent_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            DataTable dt = ProductDetail.SelectProductDetailResultForm(Convert.ToInt32(hfFormId.Value), Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "Id")), Function.GetIntegerValue(Request.QueryString["Id"]));

            Repeater rp = (Repeater)e.Item.FindControl("rpPChield");
            rp.DataSource = dt;
            rp.DataBind();
        }
    }

    protected void rpPChield_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
           // PlaceHolder plc = (PlaceHolder)e.Item.FindControl("plcType");
            HtmlGenericControl dvMain = (HtmlGenericControl)e.Item.FindControl("dvMain");

            if (Convert.ToBoolean(DataBinder.Eval(e.Item.DataItem, "IsShow")))
            {
                dvMain.Visible = true;
                switch (Convert.ToInt16(DataBinder.Eval(e.Item.DataItem, "Type")))
                {
                    case 1:
                        TextBox txtValue = (TextBox)e.Item.FindControl("txtValue");

                        if (DataBinder.Eval(e.Item.DataItem, "TextType").ToString() == "5")
                        {
                            txtValue.TextMode = TextBoxMode.MultiLine;
                            txtValue.Rows = 3;
                        }

                       // txtValue.ID = "txtValue_" + DataBinder.Eval(e.Item.DataItem, "Id");
                        RequiredFieldValidator rqtxtValue = (RequiredFieldValidator)e.Item.FindControl("rqtxtValue");
                        //rqtxtValue.ID = "rqtxtValue_" + DataBinder.Eval(e.Item.DataItem, "Id");
                        rqtxtValue.ControlToValidate = txtValue.ID;
                        rqtxtValue.Visible = Convert.ToBoolean(DataBinder.Eval(e.Item.DataItem, "RequiredField"));

                        RegularExpressionValidator rqmob = (RegularExpressionValidator)e.Item.FindControl("rqmob");
                        //rqmob.ID = "rqmob_" + DataBinder.Eval(e.Item.DataItem, "Id");
                        rqmob.ControlToValidate = txtValue.ID;
                        rqmob.Visible = Convert.ToBoolean((DataBinder.Eval(e.Item.DataItem, "TextType")).ToString() == "3");


                        RegularExpressionValidator rqEmail = (RegularExpressionValidator)e.Item.FindControl("rqEmail");
                       // rqEmail.ID = "rqEmail_" + DataBinder.Eval(e.Item.DataItem, "Id");
                        rqEmail.ControlToValidate = txtValue.ID;
                        rqEmail.Visible = Convert.ToBoolean((DataBinder.Eval(e.Item.DataItem, "TextType")).ToString() == "4");

                        RegularExpressionValidator rqNumber = (RegularExpressionValidator)e.Item.FindControl("rqNumber");
                       // rqNumber.ID = "rqNumber_" + DataBinder.Eval(e.Item.DataItem, "Id");
                        rqNumber.ControlToValidate = txtValue.ID;
                        rqNumber.Visible = Convert.ToBoolean((DataBinder.Eval(e.Item.DataItem, "TextType")).ToString() == "1");

                        txtValue.Visible = true;
                        break;

                    //case 2:
                    //    CheckBox chbValue = (CheckBox)e.Item.FindControl("chbValue");
                    //    chbValue.Visible = true;
                    //    break;

                    case 3:

                        DropDownList drpValue = (DropDownList)e.Item.FindControl("drpValue");
                        HiddenField hfDrpDependence = (HiddenField)e.Item.FindControl("hfDrpDependence");
                        RequiredFieldValidator rqDropDown = (RequiredFieldValidator)e.Item.FindControl("rqDropDown");

                        //updatePanelList.Update();  

                        // drpValue.Style.Add("dispaly", "none");

                        dvMain.ID = "dvMain_" + DataBinder.Eval(e.Item.DataItem, "Id");
                        drpValue.ID = "drpValue_" + DataBinder.Eval(e.Item.DataItem, "Id");
                        hfDrpDependence.ID = "hfDrpDependence_" + DataBinder.Eval(e.Item.DataItem, "Id");
                        rqDropDown.ID = "rqDropDown_" + DataBinder.Eval(e.Item.DataItem, "Id");
                        rqDropDown.ControlToValidate = drpValue.ID;
                        rqDropDown.Visible = Convert.ToBoolean(DataBinder.Eval(e.Item.DataItem, "RequiredField"));

                        //drpValue.Style.Add("dispaly","block");
                        //rqDropDown.Visible = false;  
                        DataTable dt = ProductDetail.DetailValuesForm_SelectAll(Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "Id")), Function.GetIntegerValue(hfFormId.Value), null);

                        if (string.IsNullOrEmpty(dt.Rows[0]["DependenceId"].ToString()))
                        {
                            drpValue.Visible = true;
                            dvMain.Visible = true;
                            drpValue.DataSource = dt;
                            drpValue.DataTextField = "ValueName";
                            drpValue.DataValueField = "Id";
                            drpValue.DataBind();
                            drpValue.Items.Insert(0, new ListItem("انتخاب کنید", ""));
                        }
                        else
                        {
                            dvMain.Visible = false;
                            drpValue.Visible = false;
                        }
                        
                        if (hfDrpDependence.Value != "")
                        {
                            // int DependenceId = 0;
                            //if (!string.IsNullOrEmpty(dt.Rows[0]["DependenceId"].ToString()))
                            //{
                            //DependenceId = Convert.ToInt32(dt.Rows[0]["DependenceId"]);
                            //if(DependenceId!=0)//ایجاد دراپ دانهای وابسته
                            //{
                            drpValue.AutoPostBack = true;
                            
                            drpValue.SelectedIndexChanged += new EventHandler(drpValue_SelectedIndexChanged);

                        }
                        //else
                        //{
                        //    //drpValue.Style.Add("dispaly", "none");
                        //    rqDropDown.Enabled = false;
                        //    drpValue.Visible = false;
                        //}
                        // drpValue.EnableViewState = true;
                        // }
                        // }
                             AsyncPostBackTrigger trigger = new AsyncPostBackTrigger();
                            trigger.ControlID = drpValue.UniqueID;
                            updatePanelList.Triggers.Add(trigger);

                        break;

                    case 4:
                        System.Web.UI.WebControls.FileUpload flpForm = (System.Web.UI.WebControls.FileUpload)e.Item.FindControl("flpForm");
                        //flpForm.ID = "flpForm_" + DataBinder.Eval(e.Item.DataItem, "Id");
                        
                    //updatePanelList.Update();
                        //PostBackTrigger trigger1 = new PostBackTrigger();
                        //trigger1.ControlID = flpForm.ID;
                        // updatePanelList.Triggers.Add(trigger1);
        
                    //    System.Web.UI.WebControls.FileUpload flpForm = (System.Web.UI.WebControls.FileUpload)e.Item.FindControl("flpForm");
                    //    flpForm.Visible = true;
                        break;

                }
            }
            //  case(Convert.ToInt16(DataBinder.Eval(e.Item.DataItem, "Type")))
        }
    }

    public  void drpValue_SelectedIndexChanged(object sender, EventArgs e)
    {
        DropDownList drp = (DropDownList)sender;
       // HtmlGenericControl dvValue = (HtmlGenericControl)drp.Parent.FindControl("Value");
        HiddenField hfDrpDependence = (HiddenField)drp.Parent.FindControl("hfDrpDependence_" + drp.ID.Split('_')[1]);
        
        string[] arrayDependence = hfDrpDependence.Value.Split(',');

        for (int i = 0; i < arrayDependence.Length; i++)
        {
            if (arrayDependence[i] != "")
            {
                // HtmlGenericControl dvValue2 = (HtmlGenericControl)this.FindControl("Value");
                
                Repeater rep = (Repeater)drp.Parent.Parent.Parent;
                foreach (RepeaterItem itemValue in rep.Items)
                {
                    DropDownList drpValueDependence = (DropDownList)itemValue.FindControl("drpValue_" + arrayDependence[i]);
                     if (drpValueDependence != null)
                    {
                        HtmlGenericControl dvMain = (HtmlGenericControl)itemValue.FindControl("dvMain_" + arrayDependence[i]);
                        HiddenField hfDrpDependence2 = (HiddenField)itemValue.FindControl("hfDrpDependence_" + arrayDependence[i]);
                        RequiredFieldValidator rqDropDown = (RequiredFieldValidator)itemValue.FindControl("rqDropDown_" + arrayDependence[i]);
                   
                        if (drp.SelectedValue != "")
                        {
                            rqDropDown.ControlToValidate = "drpValue_" + arrayDependence[i];
                            
                            //drpValueDependence.Style.Add("dispaly", "block");

                            DataTable dt = ProductDetail.DetailValuesForm_SelectAll(Convert.ToInt32(arrayDependence[i]), Function.GetIntegerValue(hfFormId.Value), Convert.ToInt32(drp.SelectedValue));
                            if (dt.Rows.Count > 0)
                            {
                                drpValueDependence.Visible = true;
                                dvMain.Visible = true;
                                drpValueDependence.DataSource = dt;
                                drpValueDependence.DataTextField = "ValueName";
                                drpValueDependence.DataValueField = "Id";
                                drpValueDependence.DataBind();
                            }
                            else
                            {
                                drpValueDependence.Visible = false;
                                dvMain.Visible = false;
                            }
                        }
                        else
                        {
                            dvMain.Visible = false;
                            drpValueDependence.Visible = false;
                        }
                    }
                }                
            }
        }
        //    int DependenceId =Convert.ToInt32(drp.SelectedValue);//Convert.ToInt32(ViewState["DependenceId"]);
        //DropDownList drpValueDependence = new DropDownList();
        //DataTable dt = ProductDetail.DetailValuesForm_SelectAll(null, Function.GetIntegerValue(Request.QueryString["IdParent"]),DependenceId);

        //if (dt.Rows.Count > 0)
        //{
        //    drpValueDependence.DataSource = dt;
        //    drpValueDependence.DataTextField = "ValueName";
        //    drpValueDependence.DataValueField = "Id";
        //    drpValueDependence.DataBind();

        //    //if (!string.IsNullOrEmpty(dt.Rows[0]["DependenceId"].ToString()))
        //    //{
        //    //    ViewState["DependenceId"] = Convert.ToInt32(dt.Rows[0]["DependenceId"]);
        //    drpValueDependence.SelectedIndexChanged += new EventHandler(drpValue_SelectedIndexChanged);
        //    drpValueDependence.AutoPostBack = true;
        //    //  }
        //    dvValue.Controls.Add(drpValueDependence);
        //}
    }
       
   protected void Confirm_Click(object sender, EventArgs e)
    {
        StringBuilder DetailResualt = new StringBuilder("<root>");

        //MyCol.value('DId[1]','int'),MyCol.value('PId[1]','int'),MyCol.value('Chb[1]','bit'),MyCol.value('T[1]','nvarchar(150)')
        // ,MyCol.value('IP[1]','bit'),MyCol.value('IC[1]','bit')

        /// <it><DId>1</DId><PId></PId><Chb></Chb> <Chb><Chb/> <T></T> <IP></IP> <IC></IC></it>

        foreach (RepeaterItem item in rpParent.Items)
        {
            Repeater rp = (Repeater)item.FindControl("rpPChield");

            foreach (RepeaterItem itch in rp.Items)
            {
                HiddenField hfid = (HiddenField)itch.FindControl("hfId");
                HiddenField hfType = (HiddenField)itch.FindControl("hfType");
                
                switch (Convert.ToInt16(hfType.Value))
                {
                    case 1:
                        TextBox txtValue = (TextBox)itch.FindControl("txtValue" );
                        if (txtValue.Text != "")
                        {
                            DetailResualt.Append("<it><PId>" + hfid.Value + "</PId>");
                            DetailResualt.Append("<T>" + txtValue.Text + "</T></it>");
                        }
                        break;

                    case 2:
                        CheckBox chbValue = (CheckBox)itch.FindControl("chbValue");
                        DetailResualt.Append("<it><PId>" + hfid.Value + "</PId>");
                        DetailResualt.Append("<Chb>" + chbValue.Checked + "</Chb></it>");
                        break;

                    case 3:
                        DropDownList drp = (DropDownList)itch.FindControl("drpValue_"+hfid.Value);
                        if (drp != null)
                        {
                            DetailResualt.Append("<it><PId>" + hfid.Value + "</PId>");
                            DetailResualt.Append("<DId>" + drp.SelectedValue + "</DId></it>");
                        }
                        break;

                    case 4:
                        System.Web.UI.WebControls.FileUpload flpForm = (System.Web.UI.WebControls.FileUpload)itch.FindControl("flpForm");

                        string name ="";

                        if (flpForm.HasFile)
                        {
                            string extension = null;
                            //extension = System.IO.Path.GetExtension(flpForm.FileName).ToLower();
                            string DATE = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Second.ToString() ;
                            name =  DATE+ "_" + flpForm.FileName ;

                            string directory = Server.MapPath(@"~\Upload\OrderFiles\\");
                            flpForm.SaveAs(directory + name);
                            DetailResualt.Append("<it><PId>" + hfid.Value + "</PId>");
                            DetailResualt.Append("<T>" + name + "</T></it>");   
                        }
                        break;
                }

            }

        }
        DetailResualt.Append("</root>");

        int? userId = null;
        if (Session["UserId"] != null)
        {
            userId = Convert.ToInt32(Session["UserId"].ToString().Split('~')[0]);
        }

        DataRow Dr_Save = OrderFormResualt.InsertOrderRow(DetailResualt.ToString(), userId, Convert.ToInt32(hfFormId.Value));
        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save[0]))
            {
                SendEmail(Dr_Save[2].ToString());
                SendSms(Dr_Save[2].ToString());
                SendSmsToAdmin(hfFormId.Value,Dr_Save[2].ToString());
               // ScriptManager.RegisterStartupScript(Page, typeof(Page), "Confirmmsg", string.Format("Confirmmsg('{0}')", "کاربر گرامی اطلاعات شما در سیستم ثبت شد.شماره فاکتور: " + Dr_Save[4].ToString() + "  و شناسه پرداخت : " + Dr_Save[3].ToString()), true);
                lblmsg.Text = "کاربر گرامی اطلاعات شما در سیستم ثبت شد.شماره فاکتور: " + Dr_Save[4].ToString() + "  و شناسه پرداخت : " + Dr_Save[3].ToString();
               // ScriptManager.RegisterStartupScript(Page, typeof(Page), "scrollToForm", "scrollToForm()", true);
                Page_Init(null, null);
            }
            else
                lblmsg.Text = "ثبت رکورد با مشکل مواجه شده است";

               // ScriptManager.RegisterStartupScript(Page, typeof(Page), "Confirmmsg", string.Format("Confirmmsg('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
        }
        else
            lblmsg.Text = "ثبت رکورد با مشکل مواجه شده است";

           // ScriptManager.RegisterStartupScript(Page, typeof(Page), "Confirmmsg", string.Format("Confirmmsg('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
   
    }

   private void SendSmsToAdmin(string formId,string id)
   {
       try
       {
           DataTable dtDescription = SmsInfo.SelectRowClient(26,false);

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

               DataTable dtSend = OrderFormResualt.SelectSendInfo(new object[] { "type", 3, "id", id });
              
               string desc = dtDescription.Rows[0]["MainContent"].ToString().Replace("{0}", MySite).Replace("{1}", SiteName).Replace("{3}", dtSend.Rows[0]["PaymntNumber"].ToString()).Replace("{2}", dtSend.Rows[0]["FactorNumber"].ToString()).Replace("{4}", dtSend.Rows[0]["TrackingBank"].ToString()).Replace("{5}", dtSend.Rows[0]["Price"].ToString()).Replace("{5}", dtSend.Rows[0]["prepareTime"].ToString());

               DataTable dtAdminmob = Portal.User.SelectOneFormAdmin(new object[] { "formid", formId});//store user_list dar db taqyeer karde

               for (int i = 0; i < dtAdminmob.Rows.Count; i++)
               {

                   if (!string.IsNullOrEmpty(dtSmsSeting.Rows[0]["Description"].ToString()))
                   {
                       string[] Array = dtSmsSeting.Rows[0]["Description"].ToString().Split(',');

                       NameValueCollection _NameValueCollection = new NameValueCollection();
                       
                       _NameValueCollection.Add(Array[0], dt.Rows[0]["UserName"].ToString());
                       _NameValueCollection.Add(Array[1], dt.Rows[0]["Password"].ToString());
                       _NameValueCollection.Add(Array[2], dt.Rows[0]["Number"].ToString());
                       _NameValueCollection.Add(Array[3], dtAdminmob.Rows[i]["Mobile"].ToString());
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
                               //int sendId = Convert.ToInt32(Dr_Save[2]);
                               //StringBuilder _Sb = new StringBuilder();
                               //_Sb.Append("<root><item><IdUser>" + Session["UserId"].ToString() + "</IdUser><SmsId>" + result.ToString().Split('\r')[0] + "</SmsId><S>0</S></item></root>");

                               //Send.InsertUser(_Sb.ToString(), sendId, 7);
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

   public string getText(string html)
   {
       return Regex.Replace(html, "<(.|\\n)*?>", string.Empty);
   }

   private void SendSms(string id)
   {
       try
       {
           DataTable dtDescription = SmsInfo.SelectRowClient(25, false);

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
               DataTable dtSend = OrderFormResualt.SelectSendInfo(new object[] { "type", 3 , "id" , id });
               string mobile = dtSend.Rows[0]["TextValue"].ToString();

               DataTable dt = SettingsPost.SelectRow(1);
               DataTable dtSmsSeting = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "SmsSeting" });
               string desc = dtDescription.Rows[0]["MainContent"].ToString().Replace("{0}", MySite).Replace("{1}", SiteName).Replace("{3}", dtSend.Rows[0]["PaymntNumber"].ToString()).Replace("{2}", dtSend.Rows[0]["FactorNumber"].ToString()).Replace("{4}", dtSend.Rows[0]["TrackingBank"].ToString()).Replace("{5}", dtSend.Rows[0]["Price"].ToString()).Replace("{5}", dtSend.Rows[0]["prepareTime"].ToString());
               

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
                       //Session["UserId"] خالی است و ثبت معنا ندارد
                       //if (Convert.ToBoolean(Dr_Save[0]))
                       //{
                       //    int sendId = Convert.ToInt32(Dr_Save[2]);
                       //    StringBuilder _Sb = new StringBuilder();
                       //    _Sb.Append("<root><item><IdUser>" + Session["UserId"].ToString() + "</IdUser><SmsId>" + result.ToString().Split('\r')[0] + "</SmsId><S>0</S></item></root>");

                       //    Send.InsertUser(_Sb.ToString(), sendId, 7);
                       //}
                   }
               }
           }

       }
       catch (Exception ex)
       {
       }
   }

   private void SendEmail(string id)
   {
       try
       {
              DataTable dtDescription = SmsInfo.SelectRowClient(3,true);
           
              DataTable dt = SettingsPost.SelectRow(2);
               
           
                Uri url = new Uri(HttpContext.Current.Request.Url.ToString());
                string MySite = "http://" + url.Authority;
                string SiteName = "";

                if (dtDescription.Rows[0]["MainContent"].ToString().Contains("{1}"))
                {
                    DataTable dtsetting = SiteSetting.SelectRow();
                    SiteName = dtsetting.Rows[0]["SiteName"].ToString();
                }
                DataTable dtSend = OrderFormResualt.SelectSendInfo(new object[] { "type", 4, "id", id });
                string Email = dtSend.Rows[0]["TextValue"].ToString();

                DataTable dtSmsSeting = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "SmsSeting" });
                string desc = dtDescription.Rows[0]["MainContent"].ToString().Replace("{0}", MySite).Replace("{1}", SiteName).Replace("{3}", dtSend.Rows[0]["PaymntNumber"].ToString()).Replace("{2}", dtSend.Rows[0]["FactorNumber"].ToString()).Replace("{4}", dtSend.Rows[0]["TrackingBank"].ToString()).Replace("{5}", dtSend.Rows[0]["Price"].ToString()).Replace("{5}", dtSend.Rows[0]["prepareTime"].ToString());
               
           
                bool statues = SendMail(dtDescription.Rows[0]["Title"].ToString(), Email, desc, dt.Rows[0]["UserName"].ToString(), dt.Rows[0]["Password"].ToString(), dt.Rows[0]["Adress"].ToString());
                             
                }
                   
       catch (Exception ex)
       {

       }
   }

   private bool SendMail(string MailSubject, string ToMailAddress, string Body, string MailAddressName, string MailPassword, string SMTP)
   {
       string Subj = MailSubject;
       SmtpClient smtp = new SmtpClient();
       MailMessage mal = new MailMessage();

       mal.To.Add(ToMailAddress);
       mal.Subject = MailSubject;
       mal.SubjectEncoding = Encoding.UTF8;
       mal.IsBodyHtml = true;
       mal.From = new MailAddress(MailAddressName, MailSubject);
       mal.BodyEncoding = Encoding.UTF8;
       mal.IsBodyHtml = true;

       mal.Body = Body;
       mal.Headers.Add("X-Subscribe-Email", MailAddressName);
       mal.Headers.Add("X-Abuse-Reports-To", MailAddressName);
       mal.Headers.Add("Errors-To", MailAddressName);
       mal.Headers.Add("List-Owner", MailAddressName);
       // mailMessage.Headers.Add("signed-by", "abbaskash@gmail.com");
       //mal.Headers.Add("List-Unsubscribe", "<mailto:" + MailAddressName + "?subject=unsubscribe>");
       mal.Headers.Add("List-Help", "<mailto:" + MailAddressName + "(only enquiries only)");

       mal.DeliveryNotificationOptions = DeliveryNotificationOptions.None;
       mal.Priority = MailPriority.High;

       smtp.UseDefaultCredentials = false;
       smtp.DeliveryMethod = SmtpDeliveryMethod.Network;

       NetworkCredential net = new NetworkCredential(MailAddressName, MailPassword);
       smtp.Credentials = net;
       smtp.Host = SMTP.ToString();//"Smtp.gmail.com";

       if (SMTP.ToLower().Contains("gmail.com") || SMTP.ToLower().Contains("yahoo.com"))
       {
           smtp.Port = 587;
           smtp.EnableSsl = true;
       }
       else
       {
           if (MailAddressName.ToString().ToLower().Contains("gmail.com"))
           {
               try
               {
                   smtp.EnableSsl = true;
                   smtp.Port = 587;
               }
               catch { }
           }
           else
           {
               try
               {
                   smtp.EnableSsl = false;
                   smtp.Port = 25;

               }
               catch { }
           }
       }

       try
       {
           smtp.Send(mal);
           return true;
       }
       catch (SmtpException ex)
       {
           return false;
       }
   }

}