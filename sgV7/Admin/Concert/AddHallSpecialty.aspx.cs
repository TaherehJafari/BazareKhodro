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

public partial class Admin_Concert_AddHallSpecialty : System.Web.UI.Page
{
    private static int LevelAccess = -1;
    private static int pageindex = 0;
    protected void Page_Load(object sender, EventArgs e)
    {

        if (!IsPostBack)
        {
            
            txtDes.SettingsHtmlEditing.AllowFormElements = true;
            Bindgrid();
            //if (Request.QueryString.Count == 0)
            //    Response.Redirect("HallManage.aspx");



            //if (Request.QueryString["Id"] != "0")
            //{
            //    lblTitle.Text = "ویرایش تخصص ";
            //    BindData();
            //}
            //else
            //{

            //    lblTitle.Text = "";
            //}




        }
    }
    public void Bindgrid(bool Paging = true)
    {
        int totalPages = 0;

        if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            totalPages = HallSpecialty.GetCount(new object[] { });
        else
            totalPages = HallSpecialty.GetCount(new object[] { });

        int Start = ((grvExistSpecialty.PageIndex == 0 ? 1 : grvExistSpecialty.PageIndex) * grvExistSpecialty.PageSize) - grvExistSpecialty.PageSize;
        int End = grvExistSpecialty.PageSize;
        int Pages = totalPages % grvExistSpecialty.PageSize == 0 ? totalPages / grvExistSpecialty.PageSize : totalPages / grvExistSpecialty.PageSize + 1;
        custPager.TotalPages = Pages;
        if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            grvExistSpecialty.DataSource = HallSpecialty.SelectAll(Start, End, new object[] {});
        else
            grvExistSpecialty.DataSource = HallSpecialty.SelectAll(Start, End, new object[] { });


        grvExistSpecialty.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging2(Pages, pageindex);
        }
        UpdatePanel.Update();

    }
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grvExistSpecialty.PageSize = e.CurrentPageSize;
        grvExistSpecialty.PageIndex = e.CurrentPageNumber;
        pageindex = e.CurrentPageNumber;
        Bindgrid(true);
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {

        try
        {
            DataRow Dr_Save = null;
            Dr_Save = HallSpecialty.InsertHallSpecialty(txtTitleSpecialty.Text, txtDes.Html, new object[] { "Id", Function.GetIntegerValue(hfId.Value) });
            if (Dr_Save != null)
            {
                if (Convert.ToBoolean(Dr_Save[0]))
                {
                    divSuccessMessage.Visible = true;
                    divErrorMessage.Visible = false;
                    divNew.Style.Add("display", "none");
                    Bindgrid();
                    UpdatePanel.Update();
                }
                else
                {
                    divSuccessMessage.Visible = false;
                    divErrorMessage.Visible = true;
                    divNew.Style.Add("display", "block");
                }
                   
            }
            //else
            //    ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
            
        }
        catch (Exception ex)
        {

        }

       


    }


    //public void BindData()
    //{
    //    //---------------------باز شدن صفحه ویرایش اطلاعات تخصص---------------------

    //    DataTable dt = HallSpecialty.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
    //    txtDes.Html = dt.Rows[0]["Description"].ToString();
    //    txtTitleSpecialty.Text = dt.Rows[0]["Title"].ToString();
        

    //}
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




    //protected void rpSelect_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    if (rpSelect.Items[0].Selected)
    //    {
    //        divNew.Visible = true;
    //        divExist.Visible = false;
    //    }
    //    else
    //    {
    //       
    //        divNew.Visible = false;
    //        divExist.Visible = true;
    //    }
    //}

    protected void btnInsertExist_Click(object sender, EventArgs e)
    {
        // divNew.Visible = true;
        divNew.Style.Add("display", "block");
        //StringBuilder DetailResualt = new StringBuilder("<root>");
        //for (int i = 0; i < grvExistSpecialty.Rows.Count; i++)
        //{
        //    CheckBox ch = (CheckBox)grvExistSpecialty.Rows[i].FindControl("chbDelete");
        //    Label lblSpecialtyId = (Label)grvExistSpecialty.Rows[i].FindControl("lblSpecialtyId"); 

        //    if (ch.Checked)
        //    {
        //        DetailResualt.Append("<item><id>" + lblSpecialtyId.Text + "</id></item>");


        //    }
        //}
        //DetailResualt.Append("</root>");
        //try
        //{
        //    DataRow Dr_Save = null;
        //    Dr_Save = HallSpecialty.InsertHallSpecialtyExist(DetailResualt.ToString(), Int32.Parse(Request.QueryString["HallId"]));
        //    if (Dr_Save != null)
        //    {
        //        if (Convert.ToBoolean(Dr_Save[0]))
        //            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit('{0}')", " ثبت رکورد با موفقیت انجام شد"), true);
        //        else
        //            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')')", "  ثبت رکورد با مشکل مواجه شده است"), true);
        //    }
        //    else
        //        ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);

        //}
        //catch (Exception ex)
        //{

        //}
    }
    protected void grvExistSpecialty_RowCommand(object sender, GridViewCommandEventArgs e)
    {

        string Message = "";
        if (e.CommandName == "EditRow")
        {

            divNew.Style.Add("display", "block");
            DataTable dt = HallSpecialty.SelectRow(Convert.ToInt32(e.CommandArgument.ToString()));
            txtDes.Html = dt.Rows[0]["Description"].ToString();
            txtTitleSpecialty.Text = dt.Rows[0]["Title"].ToString();
            hfId.Value = e.CommandArgument.ToString();

        }
        else if (e.CommandName == "DeleteRow")
        {

            DataRow Dr_Delete = HallSpecialty.DeleteRow(Convert.ToInt32(e.CommandArgument.ToString()));

            if (Dr_Delete != null)
            {
                Message = Dr_Delete[1].ToString();
               if (!bool.Parse(Dr_Delete[0].ToString())) //not valid
                {
                    divErrorMessage.Visible = true;
                    divSuccessMessage.Visible = false;
                    divErrorMessage.InnerHtml = Message;
                }
                else
                {
                    Bindgrid();
                    divSuccessMessage.InnerHtml = Message +"fdgdgdfgdfgdfgf";
                    divSuccessMessage.Visible = true;
                    divErrorMessage.Visible = false;
                }
               
               
            }
        }

    }
}