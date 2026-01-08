using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;
using System.Collections.Generic;
using System.Linq;


public partial class Admin_FileUploadAdd : System.Web.UI.Page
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
        sm.RegisterAsyncPostBackControl(btnRefresh);
        if (!ChecKUser())
            return;
        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 13))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 13);
                    ViewState.Add("Permission", dtpermisson);
                    btnAdd.Visible = Check(3);
                }
            }

            if (Request.QueryString["Name"] != null)
            {
                btnback.Visible = true;
                Panel3.GroupingText = " فایل ضمیمه  " + Request.QueryString["Name"];

                if (Request.QueryString["Type"] == "1" || Request.QueryString["Type"] == "2")
                    btnback.PostBackUrl = "~/Admin/Products.aspx?cId=" + Request["Categories"] + "&cIndex=" + Request["cIndex"] + "&PIndex=" + Request["pIndex"] +
                    "&dIndex=" + Request["dIndex"];
                if (Request.QueryString["Type"] == "3")
                    btnback.PostBackUrl = "~/Admin/FormBuilderInfo.aspx?" + Request.QueryString["Query"].Replace(";", "&");

            }
            Bindgrid(false);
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
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdFileUpload.PageSize = e.CurrentPageSize;
        grdFileUpload.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }
   protected void grdFileUpload_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdFileUpload.PageIndex = e.NewPageIndex;
        Bindgrid();
    }

    public void Bindgrid(bool Paging=true)
    {
        int totalPages = Portal.FileUpload.GetCount(new object[] { "Title", Function.GetNullString(txtTitle.Text), "Product", Request.QueryString["Product"],"Type",Function.GetNullString(Request.QueryString["Type"]) });

        int Start = ((grdFileUpload.PageIndex == 0 ? 1 : grdFileUpload.PageIndex) * grdFileUpload.PageSize) - grdFileUpload.PageSize;
        int End = ((grdFileUpload.PageIndex == 0 ? 1 : grdFileUpload.PageIndex) * grdFileUpload.PageSize);
        int Pages = totalPages % grdFileUpload.PageSize == 0 ? totalPages / grdFileUpload.PageSize : totalPages / grdFileUpload.PageSize + 1;
        custPager.TotalPages = Pages;
        grdFileUpload.DataSource = Portal.FileUpload.SelectAll(Start + 1, End, new object[] { "Title", Function.GetNullString(txtTitle.Text), "Product", Request.QueryString["Product"], "Type",Function.GetNullString(Request.QueryString["Type"]) });
        grdFileUpload.DataBind();



        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager");            p.BindPaging(Pages);
        }

        UpdatePanel.Update();
    }

    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
   txtTitle.Text = "";
        Bindgrid();
    }
 

    #region Opretion
    protected void grdFileUpload_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdFileUpload.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdFileUpload.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    try
                    {
                        if (Request.QueryString["Type"] != null)
                        {
                            if (Request.QueryString["Type"].ToString() != "2")
                            {
                                if (System.IO.File.Exists(Server.MapPath(@"~\Upload\FileUpload\Product\\" + grdFileUpload.DataKeys[i].Values[1])))
                                {
                                    System.IO.File.Delete(Server.MapPath(@"~\Upload\FileUpload\Product\\" + grdFileUpload.DataKeys[i].Values[1]));
                                }
                            }
                        }
                        else
                        {
                            if (System.IO.File.Exists(Server.MapPath(@"~\Upload\FileUpload\\" + grdFileUpload.DataKeys[i].Values[1])))
                            {
                                System.IO.File.Delete(Server.MapPath(@"~\Upload\FileUpload\\" + grdFileUpload.DataKeys[i].Values[1]));
                            }

                        }
                    }
                    catch(Exception ex)
                    { }

                 
                   Portal.FileUpload.DeleteRow(Convert.ToInt32(grdFileUpload.DataKeys[i].Values[0]));
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }

        if (e.CommandName == "EditRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenFileUpload('{0}','{1}')", e.CommandArgument, "FileUploadAdd.aspx"), true);
        }
        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            try
            {
                if (Request.QueryString["Type"] != null)
                {
                    if (Request.QueryString["Type"].ToString() != "2")
                    {
                        if (System.IO.File.Exists(Server.MapPath(@"~\Upload\FileUpload\Product\\" + grdFileUpload.DataKeys[row.RowIndex].Values[1])))
                        {
                            System.IO.File.Delete(Server.MapPath(@"~\Upload\FileUpload\Product\\" + grdFileUpload.DataKeys[row.RowIndex].Values[1]));
                        }
                    }
                }
                else
                {
                    if (System.IO.File.Exists(Server.MapPath(@"~\Upload\FileUpload\\" + grdFileUpload.DataKeys[row.RowIndex].Values[1])))
                    {
                        System.IO.File.Delete(Server.MapPath(@"~\Upload\FileUpload\\" + grdFileUpload.DataKeys[row.RowIndex].Values[1]));
                    }
                }
            }
            catch (Exception ex) { }
           
            DataRow Dr_Delete = Portal.FileUpload.DeleteRow(Convert.ToInt32(grdFileUpload.DataKeys[row.RowIndex].Values[0]));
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
    protected void grdFileUpload_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HyperLink hf = (HyperLink)e.Row.FindControl("hfUrl");
            HiddenField hfAddressType = (HiddenField)e.Row.FindControl("hfAddressType");
            if (hfAddressType.Value == "1")
            {
                if (grdFileUpload.DataKeys[e.Row.RowIndex].Values[2].ToString() == "2")
                    hf.Text = ((Request.Url.GetLeftPart(UriPartial.Authority).StartsWith("http://") || Request.Url.GetLeftPart(UriPartial.Authority).StartsWith("https://")) ? (Request.Url.GetLeftPart(UriPartial.Authority) + "/Upload/FileUpload/Product/" + grdFileUpload.DataKeys[e.Row.RowIndex].Values[1]) : ("http://" + Request.Url.GetLeftPart(UriPartial.Authority) + "/Upload/FileUpload/" + grdFileUpload.DataKeys[e.Row.RowIndex].Values[1])).ToString().TrimEnd().TrimStart();
                else
                    hf.Text = ((Request.Url.GetLeftPart(UriPartial.Authority).StartsWith("http://") || Request.Url.GetLeftPart(UriPartial.Authority).StartsWith("https://")) ? (Request.Url.GetLeftPart(UriPartial.Authority) + "/Upload/FileUpload/" + grdFileUpload.DataKeys[e.Row.RowIndex].Values[1]) : ("http://" + Request.Url.GetLeftPart(UriPartial.Authority) + "/Upload/FileUpload/" + grdFileUpload.DataKeys[e.Row.RowIndex].Values[1])).ToString().TrimEnd().TrimStart();
            }

            hf.NavigateUrl = hf.Text;
        }
    }
}