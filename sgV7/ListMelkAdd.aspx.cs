using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;

public partial class ListMelkAdd : System.Web.UI.Page
{
    //-----------------------------لیست ملک هایی که هر شخص برای فروش،رهن و... می گذارد------------------
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["UserId"] != null)
            {
                try
                {

                    drpBind();
                    DataTable Dt_Province = Function.AddFirstRow(Province.SelectAll(null, null), "Id", "انتخاب نشده");
                    drpProvince.DataSource = Dt_Province;
                    drpProvince.DataTextField = "Name";
                    drpProvince.DataValueField = "Id";
                    drpProvince.DataBind();
                    drpProvince.Items.Insert(0, new ListItem("انتخاب کنید", "0"));
                    drpcity.Items.Insert(0, new ListItem("شهر", "0"));
                    drpregion.Items.Insert(0, new ListItem("همه مناطق", "0"));
                }
                catch { } Bindgrid(false);
            }
            else
            {
                lblMessage.Visible = true;
                lblMessage.Text = "کاربر گرامی لطفا وارد شوید.";
            }
        }
    }
    public void drpBind()
    {
        DataSet ds = Portal.TbPublic.SelectList();
        //----------------
        drpMelkType.DataSource = ds.Tables[0];
        drpMelkType.DataTextField = "Name";
        drpMelkType.DataValueField = "Value";
        drpMelkType.DataBind();
        drpMelkType.Items.Insert(0, new ListItem("انتخاب کنید", ""));
        //-----------------
        drpMelkUse.DataSource = ds.Tables[4];
        drpMelkUse.DataTextField = "Name";
        drpMelkUse.DataValueField = "Value";
        drpMelkUse.DataBind();
        drpMelkUse.Items.Insert(0, new ListItem("انتخاب کنید", ""));
    }
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdMelk.PageSize = e.CurrentPageSize;
        grdMelk.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    public void Bindgrid(bool Paging = true)
    {
        int? city = null;
        int? status = null;
        if (drpProvince.SelectedValue == "" || drpProvince.SelectedValue != "0")
        {
            if (drpcity.SelectedValue != "" || drpcity.SelectedValue != "0")
            {
                city = Convert.ToInt32(drpcity.SelectedValue);
            }
            else
                city = Convert.ToInt32(drpProvince.SelectedValue);
        }
        if (drpStatus.SelectedValue != "-1")
        {
            status = Convert.ToInt32(drpStatus.SelectedValue);
        }
        int totalPages = Melk.GetCount(new object[] { "ProvinceId_fk", city, "Region", (drpregion.SelectedValue == "" || drpregion.SelectedValue != "0") ? Function.GetIntegerValue(drpregion.SelectedValue) : null, "MelkTypeId_fk", drpMelkType.SelectedValue != "" ? Function.GetIntegerValue(drpMelkType.SelectedValue) : null, "MelkUseId_fk", drpMelkUse.SelectedValue != "" ? Function.GetIntegerValue(drpMelkUse.SelectedValue) : null, "UserType", "1", "Userid",Convert.ToInt32(Session["UserId"]),"Show", status  });

        int Start = ((grdMelk.PageIndex == 0 ? 1 : grdMelk.PageIndex) * grdMelk.PageSize) - grdMelk.PageSize;
        int End = ((grdMelk.PageIndex == 0 ? 1 : grdMelk.PageIndex) * grdMelk.PageSize);
        int Pages = totalPages % grdMelk.PageSize == 0 ? totalPages / grdMelk.PageSize : totalPages / grdMelk.PageSize + 1;
        custPager.TotalPages = Pages;
        grdMelk.DataSource = Melk.SelectAll(Start + 1, End, new object[] { "ProvinceId_fk", city, "Region", (drpregion.SelectedValue == "" || drpregion.SelectedValue != "0") ? Function.GetIntegerValue(drpregion.SelectedValue) : null, "MelkTypeId_fk", drpMelkType.SelectedValue != "" ? Function.GetIntegerValue(drpMelkType.SelectedValue) : null, "MelkUseId_fk", drpMelkUse.SelectedValue != "" ? Function.GetIntegerValue(drpMelkUse.SelectedValue) : null, "UserType", "1", "Userid", Convert.ToInt32(Session["UserId"]), "Show", status  });
        grdMelk.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging(Pages);
        }

       // UpdatePanel1.Update();
    }
    protected void grdMelk_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdMelk.PageIndex = e.NewPageIndex;
        Bindgrid();
    }


    #region Opretion
    protected void grdMelk_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdMelk.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdMelk.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    Melk.DeleteRow(Convert.ToInt32(grdMelk.DataKeys[i].Values[0]));
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }

        if (e.CommandName == "EditRow")
        {
            Response.Redirect("~/MelkAdd.aspx?Id=" + e.CommandArgument);
           // ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}')", e.CommandArgument, "~/MelkAdd.aspx"), true);
        }
        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            DataRow Dr_Delete = Melk.DeleteRow(Convert.ToInt32(grdMelk.DataKeys[row.RowIndex].Values[0]));
            string Message = "عملیات با موفقیت انجام شد";
            if (Dr_Delete != null)
            {
                if (!Convert.ToBoolean(Dr_Delete[0]))
                    Message = "خطا : حذف انجام نشد";
                else
                    Bindgrid();
            }
            else
                Message = "خطا : حذف انجام نشد";

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
        }
    }
    #endregion

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }

    protected void drpProvince_SelectedIndexChanged(object sender, EventArgs e)
    {
        drpcity.Enabled = true;
       
        DataTable dtRegion = Portal.Province.SelectParent(Convert.ToInt32(drpProvince.SelectedValue));
        if (drpProvince.SelectedValue == "0")
        {
            drpcity.Enabled = false;
            drpregion.Enabled = false;
        }
        drpcity.DataSource = dtRegion;
        drpcity.DataTextField = "Name";
        drpcity.DataValueField = "Id";
        drpcity.DataBind();
        drpcity.Items.Insert(0, new ListItem("شهر", "0"));
        UpdatePanel2.Update();
    }

    protected void drpcity_SelectedIndexChanged(object sender, EventArgs e)
    {
       // if (drpcity.SelectedValue != "")
        {
            drpregion.Enabled = true;
            DataTable dtRegion = Portal.Province.Region_SelectRow(Convert.ToInt32(drpcity.SelectedValue));
            if (dtRegion.Rows.Count == 0)
            {
                drpregion.Enabled = false;
            }
            drpregion.DataSource = dtRegion;
            drpregion.DataTextField = "RegionName";
            drpregion.DataValueField = "Id";
            drpregion.DataBind();
            drpregion.Items.Insert(0, new ListItem("همه مناطق", "0"));
        }
        UpdatePanel2.Update();
    }
}