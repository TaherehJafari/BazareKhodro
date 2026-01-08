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
using Portal;
using System.Web.Configuration;

public partial class Admin_User : System.Web.UI.Page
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
            //if (Session["IdParent"] != "0")
            //{
            //    btnAdd.Visible = false;
            //}
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 55))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 55);
                    ViewState.Add("Permission", dtpermisson);
                    //btnAdd.Visible = Check(3);
                    imgBtnDelete.Visible = Check(1);
                }
            }

            string prjType = WebConfigurationManager.AppSettings["Type"];
            if (prjType != "1")
                treeList.Columns["CatAccess"].Visible = false;
        }
        Bindgrid();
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
        DataTable dt= Portal.User.SelectAll(null, null, new object[] { "IdParent", Session["Admin"], "UserName", Function.GetNullString(txtTitle.Text) });
        treeList.DataSource = dt;
        treeList.DataBind();
        UpdatePanel.Update();

    }
    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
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
    public void Delete(int Id)
    {
        string Message = "";
        TreeListNode tr = (TreeListNode)treeList.FindNodeByKeyValue(Id.ToString());
        if (tr.Level == 1)
            throw (new Exception("اجازه حذف این رکورد را ندارید"));
        string prjType = WebConfigurationManager.AppSettings["Type"];

        int? Typep = null;
        if (prjType == "4") //برای پروژه کنسرت باید نوع پروژه را ارسال کنیم
            Typep = 4;

            DataRow dr = Portal.User.DeleteRow(Id, new object[] { "TypeProject", Typep });
        if (dr != null)
        {
            
                Message = dr[1].ToString();
               ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("fail('{0}')", Message), true);
        }

        if (tr.HasChildren)
        {
            for (int i = 0; i < tr.ChildNodes.Count; i++)
            {
                Delete(Convert.ToInt32(tr.ChildNodes[i].Key));
            }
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
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "لطفا دوباره تلاش کنید"), true);
        }
        catch(Exception ex)
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", ex.Message), true);
        }
    }
}