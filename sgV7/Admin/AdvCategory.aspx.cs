using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DevExpress.Web.ASPxTreeList;
using Portal;
using System.IO;

public partial class Admin_AdvCategory : System.Web.UI.Page
{
    public void ChecKUser()
    {
        if (Session["Admin"] == null) 
            Response.Redirect("Login.aspx", true);
    }
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ChecKUser();
        this.MasterPageFile = Session["Theme"].ToString();
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        ScriptManager sm = ScriptManager.GetCurrent(this.Page);
        sm.RegisterAsyncPostBackControl(btnRefresh);
        ChecKUser();
        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 129))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 129);
                    ViewState.Add("Permission", dtpermisson);
                    btnAdd.Visible = Check(3);
                    imgBtnDelete.Visible = Check(1);
                }
            }


            drpCategory.DataSource = AdvCategory.ChildsTree();
            drpCategory.DataTextField = "Childs";
            drpCategory.DataValueField = "EndId";
            drpCategory.DataBind();
        }
        Bindgrid();
    }
    protected void imgbtnExport_Click(object sender, ImageClickEventArgs e)
    {
        DataTable dtAdv = Advertisment.AdvertiseReport(Convert.ToInt32(drpCategory.SelectedItem.Value));

        string FileName = "Sheet" + DateTime.Now.Ticks + ".xls";
        StringWriter strwritter = new StringWriter();
        HtmlTextWriter htmltextwrtter = new HtmlTextWriter(strwritter);
        Response.ContentType = "application/vnd.ms-excel";
        Response.ContentEncoding = System.Text.Encoding.Unicode;
        Response.Charset = "UTF-8";
        Response.BinaryWrite(System.Text.Encoding.Unicode.GetPreamble());
        Response.AppendHeader("Content-Disposition", "attachment; filename=" + FileName);

        string tab = "";

        Response.Write("گروه آگهی");
        tab = "\t";
        Response.Write("\n");
        Response.Write(drpCategory.SelectedItem.Text);
        tab = "\t";
        Response.Write("\n");

        tab = "";
        foreach (DataColumn dc in dtAdv.Columns)
        {
            Response.Write(tab + dc.ColumnName);
            tab = "\t";
        }
        Response.Write("\n");
        int i;
        foreach (DataRow dr in dtAdv.Rows)
        {
            tab = "";
            for (i = 0; i < dtAdv.Columns.Count; i++)
            {
                Response.Write(tab + dr[i].ToString());
                tab = "\t";
            }
            Response.Write("\n");
        }
        
        Response.End();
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
    public void Bindgrid()
    {
        treeList.DataSource = AdvCategory.SelectAll(null, null, new object[] { "UserId", Session["Admin"].ToString(), "Title", Function.GetNullString(txtTitle.Text), "Client", false });
        treeList.DataBind();
        UpdatePanel.Update();
    }
    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        txtTitle.Text = "";
        Bindgrid();
    }
    protected void grdCustomer_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        Bindgrid();
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }
    public string Message = "";
    public void Delete(int Id)
    {
        TreeListNode tr = (TreeListNode)treeList.FindNodeByKeyValue(Id.ToString());
        DataRow dr = AdvCategory.DeleteRow(Id);
        Message = dr[1].ToString();
        if (dr != null)
        {
            if (dr["Msg"].ToString() == "" || dr["Msg"].ToString() == null)
            {
                Portal.Keyword.DeleteRow(Id, (Int16)EnumHelper.EnumTableType.Category);

                if (System.IO.File.Exists(Server.MapPath(@"~\Upload\Category\Small\\" + tr["Image"])))
                {
                    System.IO.File.Delete(Server.MapPath(@"~\Upload\Category\Small\\" + tr["Image"]));
                }

                if (System.IO.File.Exists(Server.MapPath(@"~\Upload\Category\Large\\" + tr["Image"])))
                {
                    System.IO.File.Delete(Server.MapPath(@"~\Upload\Category\Large\\" + tr["Image"]));
                }

                if (tr.HasChildren)
                {
                    foreach (TreeListNode item in tr.ChildNodes)
                    {

                        if (System.IO.File.Exists(Server.MapPath(@"~\Upload\Category\Small\\" + item["Image"])))
                        {
                            System.IO.File.Delete(Server.MapPath(@"~\Upload\Category\Small\\" + item["Image"]));
                        }

                        if (System.IO.File.Exists(Server.MapPath(@"~\Upload\Category\Large\\" + item["Image"])))
                        {
                            System.IO.File.Delete(Server.MapPath(@"~\Upload\Category\Large\\" + item["Image"]));
                        }
                    }
                }
            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
        }
    }

    protected void imgBtnDelete_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            if (hfId.Value != "")
            {
                int Id = Convert.ToInt32(hfId.Value);
                Delete(Id);
                Bindgrid();
            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "لطفا دوباره تلاش کنید"), true);
        }
        catch
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "لطفا دوباره تلاش کنید"), true);
        }
    }

    protected void treeList_HtmlRowPrepared(object sender, TreeListHtmlRowEventArgs e)
    {
        if (treeList.FindNodeByKeyValue(e.NodeKey).ChildNodes.Count != 0)
        {
            ImageButton img = (ImageButton)treeList.FindDataCellTemplateControl(e.NodeKey, treeList.Columns["ListAdvertise"] as TreeListDataColumn, "btnAddAdvertise");
            img.Visible = false;
        }
    }
}