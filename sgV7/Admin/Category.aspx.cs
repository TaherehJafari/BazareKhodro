 using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Diagnostics;
using System.Threading;
using System.Data;
using DevExpress.Web.ASPxTreeList;
using System.Web.UI.HtmlControls;
using System.Configuration;
using Portal;

public partial class Admin_CategoryAdd : System.Web.UI.Page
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 43))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 43);
                    ViewState.Add("Permission", dtpermisson);
                    btnAdd.Visible = Check(3);
                    imgBtnDelete.Visible = Check(1);
                }
            }
            DataTable dtSenfSetting = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "SenfSetting" });
            ViewState.Add("dtSenfSetting", dtSenfSetting);
        }
        Bindgrid();
    }
    protected bool ShowSenfSetting()
    {
        DataTable dtSenfSetting = (DataTable)ViewState["dtSenfSetting"];
        if (dtSenfSetting != null && dtSenfSetting.Rows.Count > 0)
        {
            DataRow[] drSetting = dtSenfSetting.Select("Value1=True");
            if (drSetting[0]["Value"].ToString() == "1")
                return true;
            else
                return false;
        }
            else
                return false;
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
    public  void Bindgrid()
    {
        treeList.DataSource = Category.SelectAll(null, null, new object[] { "UserId", Session["Admin"].ToString(), "Title", Function.GetNullString(txtTitle.Text),"Client",false });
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
        //if (!tr.HasChildren)
        //{    
        DataRow dr = Portal.Category.DeleteRow(Id);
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
                    //  TreeListNode tr = (TreeListNode)treeList.FindNodeByKeyValue(Id.ToString());
                }
            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
        }
        //}
        //else
        //     ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "این دسته دارای زیر دسته می باشد  ابتدا باید زیر دسته ها حذف  شود"), true);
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
            ImageButton img = (ImageButton)treeList.FindDataCellTemplateControl(e.NodeKey, treeList.Columns["ListProduct"] as TreeListDataColumn, "btnAddProduct");
            img.Visible = false;
        }

        //if (treeList.FindNodeByKeyValue(e.NodeKey).ChildNodes.Count == 0)
        //{
        //    ImageButton img = (ImageButton)treeList.FindDataCellTemplateControl(e.NodeKey, treeList.Columns["btnAddImage"] as TreeListDataColumn, "btnAddImage");
        //    img.Visible = false;
        //}
    }
}
