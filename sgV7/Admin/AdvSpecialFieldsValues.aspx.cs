using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_AdvSpecialFieldsValues : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            PageDrop();
            Bindgrid(false);
            if (Request.QueryString["FieldId"] != null)
                dvFields.Visible = true; 
        }
    }
    public void PageDrop()
    {
        chbField.DataSource = AdvSpecialField.SelectSpecialValues(new object[] { "SpecialIdFk", Convert.ToInt32(Request["FieldId"]) });
        chbField.DataTextField = "ValueName";
        chbField.DataValueField = "Id";
        chbField.DataBind();
    }

    protected void btnAddValue_Click(object sender, EventArgs e)
    {
        string Name = null;

        if (FileUpload.HasFile)
        {
            if (hfImagename.Value != "")
                Name = System.IO.Path.GetFileNameWithoutExtension(hfImagename.Value);
            int Save = 0;
            #region SmallImage
            int? Width = null;
            int? Height = null;
            DataTable dt = Portal.Setting.SelectRow(38, ConfigurationManager.AppSettings["Master"].ToString(), "Image");
            if (dt.Rows.Count > 0)
            {
                Width = Convert.ToInt32(dt.Rows[0]["ImageSmallW"]);
                Height = Convert.ToInt32(dt.Rows[0]["ImageSmallH"]);
                lblSizeImageSmall.Text = dt.Rows[0]["ImageSmallW"].ToString() + "*" + dt.Rows[0]["ImageSmallH"].ToString();

                if (!string.IsNullOrEmpty(dt.Rows[0]["Color"].ToString()))
                    hfColor.Value = dt.Rows[0]["Color"].ToString();
            }
            else
            {
                Width = 30;
                Height = 30;
                lblSizeImageSmall.Text = "30*30";
            }
            string directory = Server.MapPath(@"~\Upload\Image\Small\\");
            Save = ImgeFixSize.SaveImage(ref Name, FileUpload, directory, Width, Height, hfColor.Value, ChekRsize.Checked);
            if (Save != 0)
                throw (new Exception(Save.ToString()));
            #endregion SmallImage
        }
        else if (hfFileUploadImage.Value != "")
        {
            Name = hfFileUploadImage.Value;
        }
        string DetailResualt = string.Empty;
        if (chbField.Visible)
        {
            DetailResualt += "<root>";
            foreach (ListItem item in chbField.Items)
            {
                if (item.Selected)
                {
                    DetailResualt += "<it><DependId>" + item.Value + "</DependId></it>";
                }
            }
            DetailResualt += "</root>";
        }
        DataRow dr = AdvSpecialField.SpecialValueSave(txtValues.Text, Convert.ToInt32((Request.QueryString["Id"])), Function.GetIntegerValue(hfId.Value), 
            (chbField.Visible) ? chbField.SelectedValue : null, Name, DetailResualt, Function.GetNullString(txtLink.Text));
        txtValues.Text = "";
        Bindgrid(false);
        txtLink.Text = "";
        hfId.Value = "";
    }

    protected void imgBtnDelete_Click(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(Request.QueryString["Id"]))
        {
            ImageButton btn = (ImageButton)sender;
            string delId = btn.CommandArgument;
            AdvSpecialField.SpecialValuesDelete(Convert.ToInt32(delId));
            Bindgrid(true);
        }
    }

    public void Bindgrid(bool Paging = true)
    {
        int totalPages = AdvSpecialField.SpecialValueGetCount(Convert.ToInt32((Request["Id"])), new object[] { });

        int Start = ((grdValue.PageIndex == 0 ? 1 : grdValue.PageIndex) * grdValue.PageSize) - grdValue.PageSize;
        int End = ((grdValue.PageIndex == 0 ? 1 : grdValue.PageIndex) * grdValue.PageSize);
        int Pages = totalPages % grdValue.PageSize == 0 ? totalPages / grdValue.PageSize : totalPages / grdValue.PageSize + 1;
        custPager.TotalPages = Pages;
        grdValue.DataSource = AdvSpecialField.SelectSpecialValues(new object[] { "Start", Start + 1, "End", End, "SpecialIdFk",Convert.ToInt32((Request["Id"])) });
        grdValue.DataBind();

        if (Request["FieldId"] == null)
            grdValue.Columns[2].Visible = false;
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager");
            p.BindPaging(Pages);
        }

        UpdatePanel1.Update();
    }

    protected void grdValue_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdValue.PageIndex = e.NewPageIndex;
        Bindgrid();
    }
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdValue.PageSize = e.CurrentPageSize;
        grdValue.PageIndex = e.CurrentPageNumber;
        Bindgrid(true);
    }
    #region Opretion
    protected void grdValue_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            DataRow Dr_Delete = AdvSpecialField.SpecialValuesDelete(Convert.ToInt32(grdValue.DataKeys[row.RowIndex].Values[0]));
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
        if (e.CommandName == "1" || e.CommandName == "0")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
            AdvSpecialField.UpdateNumber(Convert.ToInt32(grdValue.DataKeys[row.RowIndex].Values[0]), Convert.ToInt16(e.CommandName), Convert.ToInt32((Request.QueryString["Id"])));
            Bindgrid();
        }

        if (e.CommandName == "EditRow")
        {
            DataTable dt = AdvSpecialField.SelectSpecialValues(new object[] { "Id", Convert.ToInt32(e.CommandArgument) });
            txtValues.Text = dt.Rows[0]["ValueName"].ToString();
            txtLink.Text = dt.Rows[0]["Link"].ToString();            
            ProductImage.ImageUrl = "~/Upload/Image/Small/" + dt.Rows[0]["Image"].ToString();
            ProductImage.Visible = true;
            hfFileUploadImage.Value = dt.Rows[0]["Image"].ToString();
            if (Request.QueryString["FieldId"] != null)
            {
                DataTable dtDependence = AdvSpecialField.SelectSpecialValueDependence(Convert.ToInt32(e.CommandArgument));
                foreach (ListItem item in chbField.Items)
                {
                    item.Selected = false;
                    foreach (DataRow dr in dtDependence.Rows)
                    {
                        if (item.Value == dr["DependenceId"].ToString())
                            item.Selected = true;
                    }
                }
            }
            hfId.Value = e.CommandArgument.ToString();
        }
    }
    #endregion
}