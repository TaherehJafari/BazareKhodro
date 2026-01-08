using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class FormList : System.Web.UI.Page
{
    protected void Page_Init(object sender, EventArgs e)
    {
        //Session["UserControl"] = null;
        if (Session["UserControl"] != null)
        {
            string[] info = Session["UserControl"].ToString().Split('~');
            UserControl_FormBuilderQuestions question = (UserControl_FormBuilderQuestions)Page.LoadControl("~/UserControl/FormBuilderQuestions.ascx");
            question.IdForm = Int32.Parse(info[0]);
            question.FBId = Int32.Parse(info[1]);
            question.DataBind();
            question.ID = "UserControl111";
            placeQuestion.Controls.Add(question);
            Bindgrid();
        }
    }
    //------------------------صفحه لیست فرم هر شخص در سایت و وضعیت خرید شخص---------------------
    protected void Page_Load(object sender, EventArgs e)
    {
        // var ctl = LoadControl("~/UserControl/FormBuilderQuestions.ascx");
        // placeQuestion.Controls.Add(ctl);       
        if (!IsPostBack)
        {
            if (Session["UserId"] != null)
            {
                Bindgrid();
                // drpStatus
                //drpStatus.DataSource=;

                drpStatus.DataSource = TbPublic.SelectAll(null, null, null, null, "TypePaymentorder", true);
                drpStatus.DataTextField = "Name";
                drpStatus.DataValueField = "Value";
                drpStatus.DataBind();
                drpStatus.Items.Insert(0, new ListItem("انتخاب کنید", ""));
                plcLoginUser.Visible = false;
            }
            else
            {
                plcLoginUser.Visible = true;
                PlaceHolderMain.Visible = false;
                if (Request.Cookies["RefererBackCookie"] == null)
                {
                    HttpCookie MyCookie = new HttpCookie("RefererBackCookie", Server.UrlEncode(Request.RawUrl.ToString()));
                    MyCookie.Expires = DateTime.Now.AddHours(1);
                    Response.Cookies.Add(MyCookie);
                }
            }
        }
    }
    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {

        Bindgrid();
    }
    protected void grdForm_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        GridViewRow row = (GridViewRow)((Button)e.CommandSource).NamingContainer;
        //if (e.CommandName == "FormRow")
        //{
        //    //ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenForm('{0}','{1}')", e.CommandArgument, grdForm.DataKeys[row.RowIndex].Values[1].ToString()), true);
        //    Module_FBRender FBRender = (Module_FBRender)Page.LoadControl("~/Module/FBRender.ascx");
        //    FBRender.IdForm = Int32.Parse(grdForm.DataKeys[row.RowIndex].Values[1].ToString());
        //    FBRender.IdInfo = Int32.Parse(e.CommandArgument.ToString());
        //    FBRender.EditableTextbox = true;
        //    FBRender.ForEdit = true;
        //    FBRender.CheckShowInBrief = null;
        //    FBRender.DataBind();
        //    placeQuestion.Controls.Add(FBRender);
        //    ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", "AddAssign()", true);
        //    UpdatePanel.Update();

        //}
         if (e.CommandName == "EditRow")
        {
           
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenOrder2('{0}','{1}','{2}')", e.CommandArgument, grdForm.DataKeys[row.RowIndex].Values[1], grdForm.DataKeys[row.RowIndex].Values[2]), true);
        }
        else if (e.CommandName == "FormQuestion")
        {
            Session["UserControl"] = e.CommandArgument.ToString() + "~" + grdForm.DataKeys[row.RowIndex].Values[1].ToString();
            UserControl_FormBuilderQuestions question = (UserControl_FormBuilderQuestions)Page.LoadControl("~/UserControl/FormBuilderQuestions.ascx");
            question.IdForm = Int32.Parse(e.CommandArgument.ToString());
            question.FBId = Int32.Parse(grdForm.DataKeys[row.RowIndex].Values[1].ToString());
            question.DataBind();
            question.ID = "UserControl111";
            placeQuestion.Controls.Add(question);

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", "AddAssign()", true);
            UpdatePanel.Update();
        }
        // ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenFormQuestion('{0}','{1}')", e.CommandArgument, grdForm.DataKeys[row.RowIndex].Values[1].ToString()), true);
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }
    [WebMethod]
    public static void RemoveSession()
    {
        HttpContext.Current.Session.Remove("UserControl");
    }
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdForm.PageSize = e.CurrentPageSize;
        grdForm.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    protected void grdForm_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdForm.PageIndex = e.NewPageIndex;
        Bindgrid();
    }

    public void Bindgrid(bool Paging = true)
    {
        int totalPages = FormBuilderInfo.GetCountCient(Convert.ToInt32(Session["UserId"].ToString().Split('~')[0]), Function.GetNullString(txtTrackingCode.Text.Trim()), Function.GetInteger16Value(drpStatus.SelectedValue), Function.GetInteger16Value(drpTypeSend.SelectedValue));

        int Start = ((grdForm.PageIndex == 0 ? 1 : grdForm.PageIndex) * grdForm.PageSize) - grdForm.PageSize;
        int End = ((grdForm.PageIndex == 0 ? 1 : grdForm.PageIndex) * grdForm.PageSize);
        int Pages = totalPages % grdForm.PageSize == 0 ? totalPages / grdForm.PageSize : totalPages / grdForm.PageSize + 1;
        custPager.TotalPages = Pages;
        grdForm.DataSource = FormBuilderInfo.SelectAll(Start, End, new object[] { "UserCode", Function.GetIntegerValue(Session["UserId"].ToString().Split('~')[0]),
            "TrackingCode", Function.GetNullString(txtTrackingCode.Text.Trim()), "PayStatus", Function.GetInteger16Value(drpStatus.SelectedValue),
            "FormTypeSend", Function.GetInteger16Value(drpTypeSend.SelectedValue) });
        grdForm.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager");
            p.BindPaging(Pages);
        }
    }

    public void Bind()
    {
        DataTable dt = Form_TypeSend.SelectAll(null);

        if (dt.Rows.Count > 0)
        {
            PlcStatus.Visible = true;
            drpTypeSend.DataSource = dt;
            drpTypeSend.DataTextField = "Title";
            drpTypeSend.DataValueField = "Id";
        }
    }
    public static Boolean IsFilm(string filenam)
    {
        string[] FilmExtention = { "m4v", "ogg", "mp4", "oga", "ogv", "webm" };
        if (Array.IndexOf(FilmExtention, filenam.Split('.')[filenam.Split('.').Length - 1]) > -1)
            return true;
        else
            return false;
    }

    protected void grdForm_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "FormType")) == 2 || Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "FormType")) == 3)
            {
                Repeater rpPayment = (Repeater)e.Row.FindControl("rpfield");
                Button btnPayment = (Button)e.Row.FindControl("btnPayment");
                DataTable dtform = Form_Payment.SelectRow(Convert.ToInt32(grdForm.DataKeys[e.Row.RowIndex].Values[0].ToString()));

                if (dtform.Rows.Count > 0)
                {
                    DataRow[] dr = dtform.Select("PStatus=1");
                    if (dr.Count() > 0)
                    {
                        DataTable dt1 = dr.CopyToDataTable();
                        btnPayment.Visible = false;
                        rpPayment.DataSource = dt1;
                        rpPayment.DataBind();
                    }
                    else
                    {
                        if (Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "FormType")) == 2)
                            btnPayment.OnClientClick = string.Format("OpenPaymentForm('{0}','{1}','{2}')", Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FBId")),
                                Convert.ToString(DataBinder.Eval(e.Row.DataItem, "Id")), dtform.Rows[0]["Id"].ToString());
                        else
                            btnPayment.OnClientClick = string.Format("OpenPaymentForm('{0}','{1}','{2}')", Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FBId")),
                                Convert.ToString(DataBinder.Eval(e.Row.DataItem, "Id")), "");
                        DataRow[] drS2 = dtform.Select("PStatus=2");
                        if (drS2.Count() > 0)
                        {
                            DataTable dt2 = drS2.CopyToDataTable();
                            rpPayment.DataSource = dt2;
                            rpPayment.DataBind();
                        }
                        else
                        {
                            PlaceHolder plcEmpty = (PlaceHolder)e.Row.FindControl("plcEmpty");
                            plcEmpty.Visible = true;
                            Label LblMessage = (Label)e.Row.FindControl("LblMessage");
                            LblMessage.Text = "کاربرگرامی سفارش شما قیمت گذاری شده است. لطفا نسبت به پرداخت آن اقدام کنید.";
                        }

                        btnPayment.Visible = true;
                    }
                }
                else
                {
                    btnPayment.OnClientClick = string.Format("OpenPaymentForm('{0}','{1}','{2}')", Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FBId")),
                        Convert.ToString(DataBinder.Eval(e.Row.DataItem, "Id")), "");
                    btnPayment.Visible = true;
                    PlaceHolder plcEmpty = (PlaceHolder)e.Row.FindControl("plcEmpty");
                    plcEmpty.Visible = true;

                    Label LblMessage = (Label)e.Row.FindControl("LblMessage");
                    DataTable dtPrice = FormPrice.SelectAll(Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "FBId")), null, null, Function.GetIntegerValue(DataBinder.Eval(e.Row.DataItem, "Id")));
                    if (dtPrice.Rows.Count > 0)
                        LblMessage.Text = "کاربرگرامی سفارش شما قیمت گذاری شده است. لطفا نسبت به پرداخت آن اقدام کنید.";
                    else
                        LblMessage.Text = "فاکتوری برای شما ثبت نشده است";
                }
            }
            Repeater repFileUpload = (Repeater)e.Row.FindControl("repFileUpload");
            DataTable Dt_FileUpload = Portal.FileUpload.ProductSelectRow(Convert.ToInt32(grdForm.DataKeys[e.Row.RowIndex].Values[0].ToString()), 3);
            if (Dt_FileUpload != null && Dt_FileUpload.Rows.Count != 0)
            {
                repFileUpload.DataSource = Dt_FileUpload;
                repFileUpload.DataBind();
            }
            //rpPayment.DataSource = Portal.form.SelectAllPaymentClient(Convert.ToInt32(grSenf.DataKeys[e.Row.RowIndex].Values[0].ToString()));
            //rpPayment.DataBind();
        }
    }

    protected void linkfileName_Click(object sender, EventArgs e)
    {
        try
        {
            Button btn = (Button)sender;
            string strURL = btn.CommandArgument;
            string _exeption = Path.GetExtension(strURL);
            string fileName = btn.CommandName;
            // string strURL = hfImagename.Value;

            string FilePath = Server.MapPath(@"~\Upload\FileUpload\\" + strURL);
            Response.ContentType = ContentType;
            Response.AppendHeader("Content-Disposition", "attachment; filename=" + Path.GetFileName(FilePath));
            Response.WriteFile(FilePath);
            Response.End();

            //WebClient req = new WebClient();
            //HttpResponse response = HttpContext.Current.Response;
            //response.Clear();
            //response.ClearContent();
            //response.ClearHeaders();
            //response.Buffer = true;
            ////  response.AddHeader("Content-Disposition", "attachment;filename=\"" + Server.MapPath(strURL) + "\"");
            //response.AddHeader("Content-Disposition", "attachment;filename=" + fileName + _exeption + ";");
            //byte[] data = req.DownloadData(Server.MapPath(@"~\Upload\FileUpload\\" + strURL));
            //response.BinaryWrite(data);
            //response.End();
        }
        catch (Exception ex)
        {
        }
    }
    protected void repFileUpload_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item)
        {
            Button btn = e.Item.FindControl("btndownload") as Button;
            ScriptManager.GetCurrent(this).RegisterPostBackControl(btn);
        }
    }
    public bool GetLanguage()
    {
        CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
        if (currentCulture.Name == "fa-IR")
            return true;
        else
            return false;
    }
    protected void btnback_Click(object sender, EventArgs e)
    {
        Response.Redirect("Dashbord.aspx");
    }
}