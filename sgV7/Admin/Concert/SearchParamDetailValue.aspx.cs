using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Portal;
using System.Configuration;
using System.Text;


public partial class Admin_Concert_SearchParamDetailValue : System.Web.UI.Page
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
        chbField.DataSource = SearchParams.SelectAllDetailValues(Convert.ToInt32(Request.QueryString["FieldId"]));
        chbField.DataTextField = "Title";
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
            DataTable dt = Portal.Setting.SelectRow(11895, ConfigurationManager.AppSettings["Master"].ToString(), "Image");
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
            Save = ImgeFixSize.SaveImage(ref Name, FileUpload, directory, Width, Height, hfColor.Value);
            if (Save != 0)
                throw (new Exception(Save.ToString()));
            #endregion SmallImage
        }
        else if (hfFileUploadImage.Value != "")
        {
            Name = hfFileUploadImage.Value;
        }
        //string DetailResualt = string.Empty;
        //if (chbField.Visible)
        //{
        //    DetailResualt += "<root>";
        //    foreach (ListItem item in chbField.Items)
        //    {
        //        if (item.Selected)
        //        {
        //            DetailResualt += "<it><DependId>" + item.Value + "</DependId></it>";
        //        }
        //    }
        //    DetailResualt += "</root>";
        //}
        DataRow dr = SearchParams.SearchParamValue_Save(txtValues.Text, Convert.ToInt32((Request.QueryString["Id"])), Function.GetIntegerValue(hfId.Value),Name,Function.GetNullString(txtLink.Text));









        //DataRow dr = ProductDetail.DetailValue_Save(txtValues.Text, Convert.ToInt32((Request.QueryString["Id"])), Function.GetIntegerValue(hfId.Value), (chbField.Visible) ? chbField.SelectedValue : null, Name, DetailResualt);
        //if (dr != null)
        //{
        //    StringBuilder DetailResualt = new StringBuilder("<root>");
        //    /// <it><DVId>1</DVId><DependId>3</DependId></it>
        //    foreach (ListItem item in chbField.Items)
        //    {
        //        if (item.Selected)
        //        {
        //            DetailResualt.Append("<it><DVId>" + Function.GetIntegerValue(dr["Id"]) + "</DVId><DependId>" + item.Value + "</DependId></it>");
        //        }
        //    }
        //    DetailResualt.Append("</root>");
        //    ProductDetail.DetailValueDependence_Save(null, DetailResualt.ToString() == "<root></root>" ? null : DetailResualt.ToString());
        //}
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
            // RepeaterItem ritem = (RepeaterItem)btn.NamingContainer;
            ProductDetail.DetailValue_delete(Convert.ToInt32(delId));
            // pageload(Convert.ToInt32((Request.QueryString["Id"])));
            Bindgrid(true);
        }
    }

    public void Bindgrid(bool Paging = true)
    {
        int totalPages = SearchParams.SearchParamDetailValue_GetCount(Convert.ToInt32((Request.QueryString["Id"])), new object[] { });

        int Start = ((grdValue.PageIndex == 0 ? 1 : grdValue.PageIndex) * grdValue.PageSize) - grdValue.PageSize;
        int End = ((grdValue.PageIndex == 0 ? 1 : grdValue.PageIndex) * grdValue.PageSize);
        int Pages = totalPages % grdValue.PageSize == 0 ? totalPages / grdValue.PageSize : totalPages / grdValue.PageSize + 1;
        custPager.TotalPages = Pages;
        grdValue.DataSource = SearchParams.SearchParamDetailValues_SelectAll(Start + 1, End, Convert.ToInt32((Request.QueryString["Id"])), new object[] { });
        grdValue.DataBind();

        //if (Request.QueryString["FieldId"] == null)
        //    grdValue.Columns[2].Visible = false;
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

            DataRow Dr_Delete = ProductDetail.DetailValue_delete(Convert.ToInt32(grdValue.DataKeys[row.RowIndex].Values[0]));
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
            Portal.ProductDetail.UpdateNumber(Convert.ToInt32(grdValue.DataKeys[row.RowIndex].Values[0]), Convert.ToInt16(e.CommandName), Convert.ToInt32((Request.QueryString["Id"])));
            Bindgrid();
        }

        if (e.CommandName == "EditRow")
        {
              DataTable dt = ProductDetail.SelectDetailValue(Convert.ToInt32(e.CommandArgument));
            txtValues.Text = dt.Rows[0]["ValueName"].ToString();

            txtLink.Text = dt.Rows[0]["Link"].ToString();
           
            
            ProductImage.ImageUrl = "~/Upload/Image/Small/" + dt.Rows[0]["Image"].ToString();
            ProductImage.Visible = true;
            hfFileUploadImage.Value = dt.Rows[0]["Image"].ToString();
            if (Request.QueryString["FieldId"] != null)
            {  
                DataTable dtDependence = ProductDetail.SelectDetailValueDependence(Convert.ToInt32(e.CommandArgument));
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