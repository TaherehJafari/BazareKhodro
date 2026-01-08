using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using System.Configuration;

public partial class Admin_PaymentAdd : System.Web.UI.Page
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
    protected void Page_PreInit(object sender, EventArgs e)
    {
        if (!ChecKUser())
            return;
        this.MasterPageFile = Session["Theme"].ToString();
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        ScriptManager sm = ScriptManager.GetCurrent(this.Page);
        //  sm.RegisterAsyncPostBackControl(btnRefresh);
        if (!ChecKUser())
            return;
        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 38))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 38);
                    ViewState.Add("Permission", dtpermisson);
                    btnSave.Visible = Check(3);
                }
            }
            BindRadio();
            BindData();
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
    public void BindRadio()
    {
        DataTable Dt = null;
        string Type = ConfigurationManager.AppSettings["Type"].ToString();
        if (Type == "4") //کنسرت
            Dt = TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "ConcertPayment", "Value1", "Online" , "Active", true, "ActiveForAdmin", true});
        else
            Dt = TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "Payment", "Value1", "Online", "Active", true });

        rdPayment.DataSource = Dt;
        rdPayment.DataTextField = "Name";
        rdPayment.DataValueField = "Value";
        rdPayment.DataBind();
        rdPayment.SelectedIndex = 0;
    }


    //protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    //{
    //    grdPayment.PageSize = e.CurrentPageSize;
    //    grdPayment.PageIndex = e.CurrentPageNumber;
    //    Bindgrid(false);
    //}

    //public void Bindgrid(bool Paging=true)
    //{

    //    if (rdPayment.SelectedValue == "2")
    //    {
    //        grdPayment.Columns[2].Visible = false;
    //        grdPayment.Columns[3].Visible = false;
    //        grdPayment.Columns[4].Visible = false;
    //        grdPayment.Columns[5].HeaderText = "شماره حساب";
    //    }

    //    if (rdPayment.SelectedValue == "1")
    //    {
    //        grdPayment.Columns[2].Visible = true;
    //        grdPayment.Columns[3].Visible = true;
    //        grdPayment.Columns[4].Visible = true;
    //        grdPayment.Columns[5].HeaderText = "پین/ترمینال";
    //    }
    //    int totalPages = Payment.GetCount(new object[] { "TypePayment", Function.GetNullString(rdPayment.SelectedValue) });

    //    int Start = ((grdPayment.PageIndex == 0 ? 1 : grdPayment.PageIndex) * grdPayment.PageSize) - grdPayment.PageSize;
    //    int End = ((grdPayment.PageIndex == 0 ? 1 : grdPayment.PageIndex) * grdPayment.PageSize);
    //    int Pages = totalPages % grdPayment.PageSize == 0 ? totalPages / grdPayment.PageSize : totalPages / grdPayment.PageSize + 1;
    //    custPager.TotalPages = Pages;
    //    grdPayment.DataSource = Payment.SelectAll(Start + 1, End, new object[] { "TypePayment", Function.GetNullString(rdPayment.SelectedValue), });
    //    grdPayment.DataBind();
    //    if (Paging)
    //    {
    //        Pager p = (Pager)Pg.FindControl("custPager");            p.BindPaging(Pages);
    //    }

    //    UpdatePanel.Update();
    //}

    //protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    //{

    //    Bindgrid();
    //}
    //protected void grdPayment_PageIndexChanging(object sender, GridViewPageEventArgs e)
    //{
    //    grdPayment.PageIndex = e.NewPageIndex;
    //    Bindgrid();
    //}


    //#region Opretion
    //protected void grdPayment_RowCommand(object sender, GridViewCommandEventArgs e)
    //{
    //    if (e.CommandName == "DeleteAllRow")
    //    {
    //        for (int i = 0; i < grdPayment.Rows.Count; i++)
    //        {
    //            CheckBox ch = (CheckBox)grdPayment.Rows[i].FindControl("chbDelete");
    //            if (ch.Checked)
    //            {
    //                Payment.DeleteRow(Convert.ToInt32(grdPayment.DataKeys[i].Values[0]));
    //            }
    //        }

    //        ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
    //        Bindgrid();
    //    }

    //    if (e.CommandName == "EditRow")
    //    {
    //        ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenPayment('{0}')", e.CommandArgument), true);
    //    }
    //    if (e.CommandName == "DeleteRow")
    //    {

    //        GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
    //        DataRow Dr_Delete = Payment.DeleteRow(Convert.ToInt32(grdPayment.DataKeys[row.RowIndex].Values[0]));
    //        string Message = "عملیات با موفقیت انجام شد";
    //        if (Dr_Delete != null)
    //        {
    //            if (!Convert.ToBoolean(Dr_Delete[0]))
    //                Message = "خطا : حذف انجام نشد";
    //            else
    //                Bindgrid();
    //        }
    //        else
    //            Message = "خطا : حذف انجام نشد";

    //        ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
    //    }
    //}
    //#endregion

    //protected void btnSubmit_Click(object sender, EventArgs e)
    //{
    //    Bindgrid();
    //}
    //protected void rdPayment_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    Bindgrid(false); 
    //}

    public void BindData()
    {
        string Type = ConfigurationManager.AppSettings["Type"].ToString();
        DataTable dt = null;
        if (rdPayment.DataSource != null || rdPayment.SelectedValue != null || rdPayment.SelectedValue != string.Empty)
        {
            if (Type == "4") //کنسرت
            {
                dt = Portal.TbPublic.SelectAll(Convert.ToInt32(rdPayment.SelectedValue), "ConcertPayment");
            }
            else
                dt = Portal.TbPublic.SelectAll(Convert.ToInt32(rdPayment.SelectedValue), "Payment");

            chbActive.Checked = Function.GetNotNullBooleanValue(dt.Rows[0]["Active"]);
            txtdes.Text = dt.Rows[0]["Description"].ToString();


            DataTable dtbank = Portal.BankInfo.SelectAll(Convert.ToInt16(rdPayment.SelectedValue));
            grdBankInfo.DataSource = dtbank;
            grdBankInfo.DataBind();
        }
    }


    protected void rdPayment_SelectedIndexChanged(object sender, EventArgs e)
    {

        BindData();

         string Type = ConfigurationManager.AppSettings["Type"].ToString();
        if (Type == "4") //کنسرت
        {
            if (rdPayment.SelectedValue == "3")
            {
                grdBankInfo.Visible = false;

            }
            else
                grdBankInfo.Visible = true;
        }
        else
        {

            if (rdPayment.SelectedValue == "4")
            {
                grdBankInfo.Visible = false;

            }
            else
                grdBankInfo.Visible = true;

        }

    }
    protected void btnSave_Click(object sender, EventArgs e)
    {

        StringBuilder st = new StringBuilder();

        st.Append("<root>");
        for (int i = 0; i < grdBankInfo.Rows.Count; i++)
        {
            CheckBox ch = (CheckBox)grdBankInfo.Rows[i].FindControl("ChbActiveBank");

            if (ch.Checked)
            {



                st.Append("<Item><Id>" + grdBankInfo.DataKeys[i].Values[0].ToString() + "</Id></Item>");

            }
        }
        st.Append("</root>");


        DataRow Dr_Save = Portal.BankInfo.Update(st.ToString(), chbActive.Checked, txtdes.Text, Convert.ToInt32(rdPayment.SelectedValue));
        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save[0]))
            {

           
             string   myScript = "\n<script type=\"text/javascript\" language=\"Javascript\" id=\"EventScriptBlock\">\n";
                myScript += "alert('ثبت با موفقیت انجام شد');";
                myScript += "\n\n </script>";
                Page.ClientScript.RegisterStartupScript(this.GetType(), "myKey", myScript, false);
            }
        }
    }
}