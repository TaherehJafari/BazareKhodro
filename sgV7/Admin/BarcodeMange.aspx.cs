using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;
using DevExpress.Web;
using System.IO;
using System.Collections.Specialized;
using System.Text.RegularExpressions;
using System.Net;
using System.Web.Services;

public partial class Admin_BarcodeMange : System.Web.UI.Page
{
    private static int pageindex = 0;
  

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
       //ScriptManager.GetCurrent(this).RegisterPostBackControl(imgAddAssign);
       
        if (!ChecKUser())
            return;
        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 105))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 105);
                    ViewState.Add("Permission", dtpermisson);
                    btnAdd.Visible = Check(3);
                    btnAssign.Visible = Check(76);


                }
            }
            
            Bindgrid();
            BindCategory();
            BindDrpAdminSelect();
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
    protected string FindCssClass(object ShowInList)
    {
        string css = "";
        bool showInList = (bool)ShowInList;
        if (showInList)
        {
            css = "NoshowInList";
        }
        else
        {
            css = "showInList";
        }
        return css;
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }
    public void Bindgrid(bool Paging = true)
    {

        int totalPages = Barcode.GetCount(new object[] { "Barcode", Function.GetNullString(txtBarcode.Text), "ExpireDate", Function.ConvertToMiladi(ExpireDate.Text), "CreateDate", Function.ConvertToMiladi(CreateDate.Text), "UsedAdminDate", Function.ConvertToMiladi(UseAdminDate.Text), "UserdUserDate", Function.ConvertToMiladi(ActiveUserDate.Text), "ProductId", Function.GetIntegerValue(ddNodes.KeyValue), "AdminId", Function.GetIntegerValue(drpAdmin.Value), "IsActive", Int32.Parse(drpActive.SelectedValue) == -1 ? null : drpActive.SelectedValue, "Usedby", Int32.Parse(drpUseBy.SelectedValue) == -1 ? null : drpUseBy.SelectedValue, "PrintStatus", Int32.Parse(drpPrintStatus.SelectedValue) == -1 ? null : drpPrintStatus.SelectedValue, "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });

        int Start = ((grdBarcodeInfo.PageIndex == 0 ? 1 : grdBarcodeInfo.PageIndex) * grdBarcodeInfo.PageSize) - grdBarcodeInfo.PageSize;
        int End = ((grdBarcodeInfo.PageIndex == 0 ? 1 : grdBarcodeInfo.PageIndex) * grdBarcodeInfo.PageSize);
        int Pages = totalPages % grdBarcodeInfo.PageSize == 0 ? totalPages / grdBarcodeInfo.PageSize : totalPages / grdBarcodeInfo.PageSize + 1;
        custPager.TotalPages = Pages;
        DataTable dt = Barcode.SelectAll(Start + 1, End, new object[] { "Barcode", Function.GetNullString(txtBarcode.Text), "ExpireDate", Function.ConvertToMiladi(ExpireDate.Text), "CreateDate", Function.ConvertToMiladi(CreateDate.Text), "UsedAdminDate", Function.ConvertToMiladi(UseAdminDate.Text), "UserdUserDate", Function.ConvertToMiladi(ActiveUserDate.Text), "ProductId", Function.GetIntegerValue(ddNodes.KeyValue), "AdminId", Function.GetIntegerValue(drpAdmin.Value), "IsActive", Int32.Parse(drpActive.SelectedValue) == -1 ? null : drpActive.SelectedValue, "Usedby", Int32.Parse(drpUseBy.SelectedValue) == -1 ? null : drpUseBy.SelectedValue, "PrintStatus", Int32.Parse(drpPrintStatus.SelectedValue) == -1 ? null : drpPrintStatus.SelectedValue, "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });
        grdBarcodeInfo.DataSource = dt;
        grdBarcodeInfo.DataBind();
       
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging2(Pages, pageindex);
        }
        UpdatePanel.Update();

    }
    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        txtBarcode.Text = CreateDate.Text = ExpireDate.Text = UseAdminDate.Text = ActiveUserDate.Text = "";
        drpAdminSelect.Value = "";
        drpAdminSelect.DataBind();
        ddNodes.KeyValue = "";
        drpAdmin.Value = "";
        drpAdmin.DataBind();
        drpPrintStatus.SelectedIndex = 0;
        drpUseBy.SelectedIndex = 0;
        drpActive.SelectedIndex = 0;
        Bindgrid();
        UpdatePanel.Update();
    }
    protected void imgAddAssign_Click(object sender, ImageClickEventArgs e)
    {
        if (hfstatus.Value == "0")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  هیچ کدی برای انتصاب به نماینده ،انتخاب نشده است .  "), true);
        }
        else
        {

            int AdminId = Portal.Barcode.GetLastAdmin();
            foreach (ListEditItem item in drpAdminSelect.Items)
            {
                if (item.Value.ToString() == AdminId.ToString())
                {
                    item.Selected = true;
                    break;
                }
                else
                    item.Selected = false;
            }
            mpecopy.Show();
        }
    }
    protected void btnCancel_Click(object sender, EventArgs e)
    {
       
        mpecopy.Hide();
        Bindgrid();
        
    }
    

    protected void grdBarcodeInfo_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdBarcodeInfo.PageIndex = e.NewPageIndex;
        Bindgrid();
    }
    #region Opretion
    protected void grdBarcodeInfo_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            string msg = "";
            bool status = true;
            for (int i = 0; i < grdBarcodeInfo.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdBarcodeInfo.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    DataRow Dr_Delete = Barcode.DeleteRow(Convert.ToInt32(grdBarcodeInfo.DataKeys[i].Values[0]));
                    if (!Convert.ToBoolean(Dr_Delete[0]))
                    {
                        status = false;
                        msg = Dr_Delete[1].ToString();
                    }
                }
            }
            if (status)
            {
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
                
            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", msg), true);
            Bindgrid();
        }

        else if (e.CommandName == "EditRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}')", e.CommandArgument, "AddBarcode.aspx"), true);
        }
        else if (e.CommandName == "1" || e.CommandName == "0")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
            Barcode.UpdateRow(Convert.ToInt32(e.CommandArgument), Convert.ToInt16(e.CommandName));
            Bindgrid();
        }
        else if (e.CommandName == "ShowInfo")
        {
            
            DataTable dt = Barcode.SelectAll(null, null, new object[] { "Id", e.CommandArgument.ToString() });
            if (dt.Rows.Count > 0)
            {
              
                LblName.Text = dt.Rows[0]["FullName"].ToString();
                lblNationalCode.Text = dt.Rows[0]["NationalCode"].ToString();
                lblMobile.Text = dt.Rows[0]["Mobile"].ToString();
                lblWeight.Text = dt.Rows[0]["Weight"].ToString();
                lblBrithDayDate.Text = dt.Rows[0]["BrithDayDate"].ToString().Length == 0 ? "" :dt.Rows[0]["BrithDayDate"].ToString();
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", "ShowInfo()", true);
               
            }
        
        }
        else if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            DataRow Dr_Delete = Barcode.DeleteRow(Convert.ToInt32(grdBarcodeInfo.DataKeys[row.RowIndex].Values[0]));
            string Message = "عملیات با موفقیت انجام شد";
            if (Dr_Delete != null)
            {
                if (Convert.ToBoolean(Dr_Delete[0]))
                {
                    Message = Dr_Delete[1].ToString();
                    Bindgrid();
                }
                else
                {
                    Message = Dr_Delete[1].ToString();
                }
                   
            }
            else
                Message = "خطا : حذف انجام نشد";

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
        }
        else if (e.CommandName == "ShowInList")
        {
            string[] info = e.CommandArgument.ToString().Split('~');
            int Id = Int32.Parse(info[0]);
            bool show = false, showInList = false;
            show = (bool.Parse(info[1]) ? true : false);
            showInList = !show;
            Barcode.updateStatus(Id, showInList);
            Bindgrid();


        }
    }
    #endregion
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdBarcodeInfo.PageSize = e.CurrentPageSize;
        grdBarcodeInfo.PageIndex = e.CurrentPageNumber;
        pageindex = e.CurrentPageNumber;
        Bindgrid(true);
    }

    public void BindCategory()
    {
        if (Request.QueryString["IdParent"] == "null" || Request.QueryString["IdParent"] == null)
        {
            DataTable dtCategory = Portal.Product.SelectAllProductWithCat();
            if ((dtCategory!=null) && (dtCategory.Rows.Count > 0))
            {
                ASPxTreeView tvNodes = ddNodes.FindControl("tvNodes") as ASPxTreeView;
                CreateTreeViewNodesRecursive(dtCategory, tvNodes.Nodes, "0");
               // tvNodes.ExpandAll();

            }
        }

    }
   
    private void CreateTreeViewNodesRecursive(DataTable table, TreeViewNodeCollection nodesCollection, string parentID)
    {
        for (int i = 0; i < table.Rows.Count; i++)
        {

            if (table.Rows[i]["IdParent"].ToString() == parentID)
            {
                TreeViewNode node = new TreeViewNode(table.Rows[i]["Title"].ToString(), table.Rows[i]["ID"].ToString());
                nodesCollection.Add(node);
               // node.Expanded = true;
                //if (table.Rows[i]["type"].ToString() == "1")
                //    node.Enabled = false;
                //else
                //    node.Enabled = true;
                CreateTreeViewNodesRecursive(table, node.Nodes, node.Name);
            }
        }
    }

    protected void BindDrpAdminSelect()
    {
               
        DataTable Dt_admin = Portal.User.SelectAll(null, null, new object[] { "IdParent", Session["Admin"] });
        if (Dt_admin != null)
        {
            drpAdminSelect.DataSource = Dt_admin;
            drpAdminSelect.TextField = "FullName";
            drpAdminSelect.ValueField = "Id";
            drpAdminSelect.DataBind();
            

            drpAdmin.DataSource = Dt_admin;
            drpAdmin.TextField = "FullName";
            drpAdmin.ValueField = "Id";
            drpAdmin.DataBind();
            drpAdmin.Items.Insert(0, new ListEditItem("انتخاب کنید", null));
           
        
        }
    }
    public override void VerifyRenderingInServerForm(Control control)
    {
        //base.VerifyRenderingInServerForm(control);
    }



    
    protected void btnAssign_Click(object sender, EventArgs e)
    {
        for (int i = 0; i < grdBarcodeInfo.Rows.Count; i++)
        {
            CheckBox ch = (CheckBox)grdBarcodeInfo.Rows[i].FindControl("chbDelete");
            if (ch.Checked)
            {
                Barcode.AssignBarcode(Int32.Parse(drpAdminSelect.Value.ToString()), Convert.ToInt32(grdBarcodeInfo.DataKeys[i].Values[0]));
            }
        }
        Bindgrid();
        Response.Redirect(Request.RawUrl);
        //ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", "CloseAssign()", true);
    }
    protected void btnExit_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", "CloseShowInfo()", true);
    }
    
    protected void btnExport_Click(object sender, EventArgs e)
    {
        DataTable dt = Barcode.SelectAll(Int32.Parse(txtFrom.Text), Int32.Parse(drpEnd.SelectedValue), new object[] { "Barcode", Function.GetNullString(txtBarcode.Text), "ExpireDate", Function.ConvertToMiladi(ExpireDate.Text), "CreateDate", Function.ConvertToMiladi(CreateDate.Text), "UsedAdminDate", Function.ConvertToMiladi(UseAdminDate.Text), "UserdUserDate", Function.ConvertToMiladi(ActiveUserDate.Text), "ProductId", Function.GetIntegerValue(ddNodes.KeyValue), "AdminId", Function.GetIntegerValue(drpAdmin.Value), "IsActive", Int32.Parse(drpActive.SelectedValue) == -1 ? null : drpActive.SelectedValue, "Usedby", Int32.Parse(drpUseBy.SelectedValue) == -1 ? null : drpUseBy.SelectedValue, "PrintStatus", Int32.Parse(drpPrintStatus.SelectedValue) == -1 ? null : drpPrintStatus.SelectedValue, "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });

        if (dt.Rows.Count > 0)
        {
          
            dt.Columns["Code"].ColumnName = "کد گارانتی";
            dt.Columns["CreateDate"].ColumnName = "تاریخ ایجاد";
            dt.Columns["pExpireDate"].ColumnName = "تاریخ انقضاء";
            dt.Columns["UseAdminDate"].ColumnName = "تاریخ استفاده نماینده";
            dt.Columns["UseUserDate"].ColumnName = "تاریخ استفاده کاربر";
            dt.Columns["ProductName"].ColumnName = "عنوان کالا";
            dt.Columns["AdminName"].ColumnName = "نماینده ";
            dt.Columns["FullName"].ColumnName = "خریدار ";
            dt.Columns["Mobile"].ColumnName = "موبایل خریدار ";
            dt.Columns["Weight"].ColumnName = "وزن";
            dt.Columns["NationalCode"].ColumnName = "کد ملی خریدار ";
            dt.Columns["BrithDayDate"].ColumnName = "تاریخ تولد خریدار ";

            dt.Columns.Remove(dt.Columns["RowNumber"]);
            dt.Columns.Remove(dt.Columns["Id"]);
            dt.Columns.Remove(dt.Columns["ProductId"]);
            dt.Columns.Remove(dt.Columns["PrintCode"]);
            dt.Columns.Remove(dt.Columns["AdminId"]);
            dt.Columns.Remove(dt.Columns["CustomerId"]);
            dt.Columns.Remove(dt.Columns["IsActive"]);
            dt.Columns.Remove(dt.Columns["ActiveStatus"]);
            dt.Columns.Remove(dt.Columns["ExpireDate"]);
            dt.Columns.Remove(dt.Columns["Number"]);

            string filename = "SensBarcodeList.xls";
            System.IO.StringWriter tw = new System.IO.StringWriter();
            System.Web.UI.HtmlTextWriter hw = new System.Web.UI.HtmlTextWriter(tw);
            DataGrid dgGrid = new DataGrid();
            dgGrid.DataSource = dt;
            dgGrid.DataBind();
            dgGrid.HeaderStyle.BackColor = System.Drawing.Color.FromName("#003399");
            dgGrid.HeaderStyle.ForeColor = System.Drawing.Color.FromName("#CCCCFF");
           // dgGrid.Width = Unit.Pixel(900);
            dgGrid.RenderControl(hw);
            Response.ContentType = "application/vnd.ms-excel";
            Response.ContentEncoding = System.Text.Encoding.Unicode;
            Response.BinaryWrite(System.Text.Encoding.Unicode.GetPreamble());
            Response.AppendHeader("Content-Disposition", "attachment; filename=" + filename + "");
            this.EnableViewState = false;
            Response.Write(tw.ToString());
            Response.End();

        }
    }
    [WebMethod]
    public static bool CheckType(int Id)
    {
        DataTable dt = Category.SelectRow(Id);

        if (dt == null || dt.Rows.Count == 0)

            return true;

        else
            return false;
        
    }
    //protected void tvNodes_NodeClick(object source, TreeViewNodeEventArgs e)
    //{
    //    DataTable dt = Category.SelectRow(Int32.Parse(e.Node.Name.ToString()));
    //    if (dt == null || dt.Rows.Count == 0)
    //    {
    //        ddNodes.Text = e.Node.Text;
    //        ddNodes.KeyValue = e.Node.Name;
    //    }
       
    //}

}