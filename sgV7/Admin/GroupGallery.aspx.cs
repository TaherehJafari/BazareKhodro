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

public partial class Admin_GroupGallery : System.Web.UI.Page
{
    public void ChecKUser()
    {

        if (Session["Admin"] == null)
            Response.Redirect("Login.aspx", false);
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 18))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 18);
                    ViewState.Add("Permission", dtpermisson);
                    btnAdd.Visible = Check(3);
                    btnDown.Visible = Check(11);
                    btnUp.Visible = Check(10);
                    imgBtnDelete.Visible = Check(1);

                }
            }
     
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

    protected void btnChangeNumber_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            if (hfId.Value != "")
            {
                int Id = Convert.ToInt32(hfId.Value);
                Portal.GalleryImage.UpdateRow(Id, Convert.ToInt16(((System.Web.UI.WebControls.ImageButton)(sender)).CommandName));
                Bindgrid();
            }
        }
        catch
        {

        }
    }
    protected void treeList_HtmlRowPrepared(object sender, DevExpress.Web.ASPxTreeList.TreeListHtmlRowEventArgs e)
    {
        Button ButtonAdress = (Button)treeList.FindDataCellTemplateControl(e.NodeKey, treeList.Columns["Adress"] as TreeListDataColumn, "copylink");

        HyperLink lblAdress = (HyperLink)treeList.FindDataCellTemplateControl(e.NodeKey, treeList.Columns["Adress"] as TreeListDataColumn, "hfUrl");
        if (treeList.FindNodeByKeyValue(e.NodeKey).ChildNodes.Count != 0 )
        {    
            if (Convert.ToBoolean(treeList.FindNodeByKeyValue(e.NodeKey).ChildNodes[0].GetValue("IsImage")) == true)
            {
                ImageButton btnAddimage = (ImageButton)treeList.FindDataCellTemplateControl(e.NodeKey, treeList.Columns["AddImage"] as TreeListDataColumn, "btnAddimage");
                btnAddimage.Visible = true;
                ImageButton btnAdd = (ImageButton)treeList.FindDataCellTemplateControl(e.NodeKey, treeList.Columns["Add"] as TreeListDataColumn, "btnAdd");
                btnAdd.Visible = false;
            }
            else
            {
                ImageButton btnAddimage = (ImageButton)treeList.FindDataCellTemplateControl(e.NodeKey, treeList.Columns["AddImage"] as TreeListDataColumn, "btnAddimage");
                btnAddimage.Visible = false;
                ImageButton btnAdd = (ImageButton)treeList.FindDataCellTemplateControl(e.NodeKey, treeList.Columns["Add"] as TreeListDataColumn, "btnAdd");
                btnAdd.Visible = true;
            }

        //    ImageButton btnAdd = (ImageButton)treeList.FindDataCellTemplateControl(e.NodeKey, treeList.Columns["Add"] as TreeListDataColumn, "btnAdd");
        //    btnAdd.Visible = false;
      }

        if (Convert.ToBoolean(e.GetValue("IsImage")) == true)
        {
            lblAdress.Visible = false;
            ButtonAdress.Visible = false;
            ImageButton btnAdd = (ImageButton)treeList.FindDataCellTemplateControl(e.NodeKey, treeList.Columns["Add"] as TreeListDataColumn, "btnAdd");
            btnAdd.Visible = false;
            ImageButton btnAddimage = (ImageButton)treeList.FindDataCellTemplateControl(e.NodeKey, treeList.Columns["AddImage"] as TreeListDataColumn, "btnAddimage");
            btnAddimage.Visible = false;
        }
        else

        {
            lblAdress.NavigateUrl = (Request.Url.GetLeftPart(UriPartial.Authority).StartsWith("http://") ? (Request.Url.GetLeftPart(UriPartial.Authority) + "/ListGallery/" + e.NodeKey) : ("http://" + Request.Url.GetLeftPart(UriPartial.Authority) + "/ListGallery/" + e.NodeKey));
            lblAdress.Text = lblAdress.NavigateUrl;

            ButtonAdress.OnClientClick = string.Format("copylink('{0}')", lblAdress.NavigateUrl);
            ButtonAdress.Visible = true;
            lblAdress.Visible = true ;

        }
  
    }



    public void Bindgrid()
    {

        treeList.DataSource = GalleryImage.SelectAll(null, null, new object[] { "Title", Function.GetNullString(txtTitle.Text)});
        treeList.DataBind();
        UpdatePanel.Update();

    }
    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {


        Bindgrid();
    }
    protected void grdCustomer_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {

        //      grdCustomer.PageIndex = e.NewPageIndex;
        Bindgrid();
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }

    public void Delete(int Id)
    {

        TreeListNode tr = (TreeListNode)treeList.FindNodeByKeyValue(Id.ToString());
        DataRow dr =Portal.GalleryImage.DeleteRow(Id);

        if (dr != null)
        {
            if (dr["Msg"].ToString() == "" || dr["Msg"].ToString() == null)
            {


                if (System.IO.File.Exists(Server.MapPath(@"~\Upload\Image\Small\\" + tr["Image"])))
                {
                    System.IO.File.Delete(Server.MapPath(@"~\Upload\Image\Small\\" + tr["Image"]));
                }

                if (System.IO.File.Exists(Server.MapPath(@"~\Upload\Image\Large\\" + tr["Image"])))
                {
                    System.IO.File.Delete(Server.MapPath(@"~\Upload\Image\Large\\" + tr["Image"]));
                }
            }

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

        catch
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "لطفا دوباره تلاش کنید"), true);

        }
    }




}
