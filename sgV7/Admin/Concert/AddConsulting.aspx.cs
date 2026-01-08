using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using DevExpress.Web;
using System.Configuration;
using System.Text;

public partial class Admin_Concert_AddConsulting : System.Web.UI.Page
{
    private static int LevelAccess = -1;
    private static int pageindex = 0;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            txtHistory.SettingsHtmlEditing.AllowFormElements = true;

            if (Request.QueryString.Count == 0)
                Response.Redirect("HallManage.aspx");

            DataTable dt = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "Comment" });
            drpComment.DataSource = dt;
            drpComment.DataTextField = "Name";
            drpComment.DataValueField = "Value";
            drpComment.DataBind();

            //if (!bool.Parse(Session["IsSysAdmin"].ToString()))

            //{
            //   if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 159))
            //        Response.Redirect("~/Admin/NoAccess.aspx");
            //    else
            //    {
            //        DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 159);
            //        LevelAccess = Int32.Parse(dtpermisson.Rows[0]["LevelAccess"].ToString());
            //        ViewState.Add("Permission", dtpermisson);




            //    }
            //}
            BindDrp();
            BindDrpDegree();

            if (Request.QueryString["Id"] != "0")
            {
                lblTitlepage.Text = "ویرایش اطلاعات مشاور ";
                rpSelect.Visible = false;
                BindData();
            }
            else
            {
                rpSelect.Visible = true;
                lblTitlepage.Text = "ثبت مشاور جدید";
            }






        }
    }
   
        private void BindDrp()
    {
        DataTable Dt_Category = HallSpecialty.SelectAll(null, null, new object[] { });
       
        chSpecialty.DataSource = Dt_Category;
        chSpecialty.TextField = "Title";
        chSpecialty.ValueField = "Id";
        chSpecialty.DataBind();


    }

    protected void chSpecialty_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (chkSel.Checked && chSpecialty.SelectedItems.Count != chSpecialty.Items.Count)
            chkSel.Checked = false;
    }

    private void BindDrpDegree()
    {
        DataTable Dt_Category = TbPublic.SelectAll(null, null, new object[] { "Keyword", "DegreeOfEducation", "MasterName", ConfigurationManager.AppSettings["Master"].ToString() });
        drpDegree.DataSource = Dt_Category;
        drpDegree.TextField = "Name";
        drpDegree.ValueField = "Value";
        drpDegree.DataBind();
        drpDegree.Items.Insert(0, new ListEditItem("انتخاب کنید", null));

    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        StringBuilder listSpecialty = new StringBuilder();
        listSpecialty.Append("<root>");
        DataRow Dr_Save = null;
        for (int i = 0; i < chSpecialty.Items.Count; i++)
        {

            if (chSpecialty.Items[i].Selected)
            {
                listSpecialty.Append("<item><id>" + chSpecialty.Items[i].Value.ToString() + "</id></item>");
            }
        }
        listSpecialty.Append("</root>");
        if (listSpecialty.ToString() == "<root></root>")
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", " کاربر گرامی ، تخصص مشاور را مشخص کنید"), true);
        else
        {
            Dr_Save = HallSpecialty.InsertHallConsultant(txtName.Text, txtFamily.Text, listSpecialty.ToString(), txtCodeMeli.Text, Int32.Parse(drpDegree.Value.ToString()), txtResume.Text, txtHistory.Html, float.Parse(txtTeacherPercent.Text.Length > 0 ? txtTeacherPercent.Text : "0"), float.Parse(txtPathPercent.Text.Length > 0 ? txtPathPercent.Text : "0"), Int32.Parse(Request.QueryString["HallId"]), chActive.Checked, chSeparateAdvice.Checked,txtMobile.Text,  Int16.Parse(drpComment.SelectedValue), new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]),"AccountNumer",txtAccountNumber.Text, "ConsultantLevel" ,Int32.Parse(drpLevel.SelectedValue)==-1?null:drpLevel.SelectedValue});
            if (Dr_Save != null)
            {
                if (Convert.ToBoolean(Dr_Save[0]))

                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit('{0}')", "ثبت رکورد با موفقیت انجام شد"), true);
                else
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", Dr_Save[1]), true);
            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);

       }
    }


    public void BindData()
    {
        //---------------------باز شدن صفحه ویرایش اطلاعات مشاور---------------------

        DataTable dt = HallSpecialty.SelectRowConsultant(Convert.ToInt32(Request.QueryString["Id"]), Int32.Parse(Request.QueryString["HallId"]));
        txtName.Text = dt.Rows[0]["Name"].ToString();
        txtFamily.Text = dt.Rows[0]["Family"].ToString();
        txtCodeMeli.Text = dt.Rows[0]["CodeMelli"].ToString();
        txtMobile.Text = dt.Rows[0]["Mobile"].ToString();
        txtHistory.Html = dt.Rows[0]["Workhistory"].ToString();
        txtResume.Text = dt.Rows[0]["Resume"].ToString();
        txtTeacherPercent.Text = dt.Rows[0]["TeacherPercent"].ToString();
        txtPathPercent.Text = dt.Rows[0]["PathPercent"].ToString();
        string Specialtylist = dt.Rows[0]["Specialtylist"].ToString();
        drpDegree.Value = dt.Rows[0]["DegreeId"].ToString();
        chActive.Checked = bool.Parse(dt.Rows[0]["IsActive"].ToString());
        chSeparateAdvice.Checked = bool.Parse(dt.Rows[0]["IsSeparateAdvice"].ToString());
        txtAccountNumber.Text = dt.Rows[0]["AccountNumber"].ToString();
        drpComment.SelectedValue = dt.Rows[0]["CommentStatusId"].ToString();
        drpLevel.SelectedValue = dt.Rows[0]["ConsultantLevel"].ToString();
        string[] arrSpecialty = Specialtylist.Split(',');
        for (int i = 0; i < chSpecialty.Items.Count; i++)
        {
            if (arrSpecialty.Contains(chSpecialty.Items[i].Value))
                chSpecialty.Items[i].Selected = true;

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

    public void Bindgrid(bool Paging = true)
    {
        int totalPages = 0;
        totalPages = HallSpecialty.GetCountConsultant(new object[] { });

        int Start = ((grvExistConslting.PageIndex == 0 ? 1 : grvExistConslting.PageIndex) * grvExistConslting.PageSize) - grvExistConslting.PageSize;
        int End = grvExistConslting.PageSize;
        int Pages = totalPages % grvExistConslting.PageSize == 0 ? totalPages / grvExistConslting.PageSize : totalPages / grvExistConslting.PageSize + 1;
        custPager.TotalPages = Pages;
        DataTable dt = HallSpecialty.SelectAllConsultant(Start, End, new object[] { "HallId", Request.QueryString["HallId"],"SelectExist","1" });

        grvExistConslting.DataSource = dt;
        grvExistConslting.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging2(Pages, pageindex);
        }
        UpdatePanel.Update();

    }


    protected void rpSelect_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rpSelect.Items[0].Selected)
        {
            divNew.Visible = true;
            divExist.Visible = false;
        }
        else
        {
            Bindgrid();
            divNew.Visible = false;
            divExist.Visible = true;
        }
    }

    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grvExistConslting.PageSize = e.CurrentPageSize;
        grvExistConslting.PageIndex = e.CurrentPageNumber;
        pageindex = e.CurrentPageNumber;
        Bindgrid(true);
    }

    protected void OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //Find the DropDownList in the Row
            DropDownList drpComment = (e.Row.FindControl("drpComment") as DropDownList);
            DataTable dt = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "Comment" });
            drpComment.DataSource = dt;
            drpComment.DataTextField = "Name";
            drpComment.DataValueField = "Value";
            drpComment.DataBind();
            

        }
    }

    protected void btnInsertExist_Click(object sender, EventArgs e)
    {
        StringBuilder DetailResualt = new StringBuilder("<root>");
        StringBuilder SpecialList = new StringBuilder("<root>");
        for (int i = 0; i < grvExistConslting.Rows.Count; i++)
        {
            CheckBox ch = (CheckBox)grvExistConslting.Rows[i].FindControl("chbDelete");
            CheckBox chIsSeparateAdvice = (CheckBox)grvExistConslting.Rows[i].FindControl("chIsSeparateAdvice");
            DropDownList drpComment = (DropDownList)grvExistConslting.Rows[i].FindControl("drpComment");
            Label lblconcultingId = (Label)grvExistConslting.Rows[i].FindControl("lblconcultingId");

            if (ch.Checked)
            {
                DetailResualt.Append("<item><id>" + lblconcultingId.Text + "</id><IsSeparateAdvice>"+(chIsSeparateAdvice.Checked?"0":"1")+ " </IsSeparateAdvice> <CommentStatus>"+drpComment.SelectedValue+"</CommentStatus></item>");
                CheckBoxList chSpecialty = (CheckBoxList)(grvExistConslting.Rows[i].FindControl("chSpecial"));
                for (int k = 0; k < chSpecialty.Items.Count; k++)
                {
                    if (chSpecialty.Items[k].Selected)
                        SpecialList.Append("<item><concultingId>" + lblconcultingId.Text + "</concultingId><id>" + chSpecialty.Items[k].Value + "</id></item>");

                }

            }
           


        }
        DetailResualt.Append("</root>");
        SpecialList.Append("</root>");
        try
        {
            if (DetailResualt.ToString() == "<root></root>")
            {
                divmessage.InnerHtml = " کاربر گرامی ، از لیست مشاورین ،یکی از مشاورین را انتخاب کنید ";
                divmessage.Visible = true;
            }
           
            else
            {
                DataRow Dr_Save = null;
                Dr_Save = HallSpecialty.InsertHallCounsultingExist(DetailResualt.ToString(), SpecialList.ToString(), Int32.Parse(Request.QueryString["HallId"]));
                if (Dr_Save != null)
                {
                    if (Convert.ToBoolean(Dr_Save[0]))
                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit('{0}')", " ثبت رکورد با موفقیت انجام شد"), true);
                    else
                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')')", "  ثبت رکورد با مشکل مواجه شده است"), true);
                }
                else
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
        }
    }

    protected void grvExistConslting_DataBound(object sender, EventArgs e)
    {
        for (int i = 0; i < grvExistConslting.Rows.Count; i++)
        {
            
            DataTable dtinfo = HallSpecialty.SelectAll(null,null,new object[]{});
            CheckBoxList chSpecialty = (CheckBoxList)(grvExistConslting.Rows[i].FindControl("chSpecial"));
            chSpecialty.DataSource = dtinfo;
            chSpecialty.DataTextField = "Title";
            chSpecialty.DataValueField = "Id";
            chSpecialty.DataBind();

        }
    }

   
}