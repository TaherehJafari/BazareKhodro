using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;
using DevExpress.Web.ASPxTreeList;

public partial class Admin_NewsCategory : System.Web.UI.Page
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
    
        Bindgrid();



    }


    public string GetUrl (string Id)
{
 
    return (Request.Url.GetLeftPart(UriPartial.Authority).StartsWith("http://") ? (Request.Url.GetLeftPart(UriPartial.Authority) + "/ListNews?Category=" + Id) : ("http://" + Request.Url.GetLeftPart(UriPartial.Authority) + "/ListNews?Category=" + Id));

    }
    public string GetUrlRss(string Id)
    {
        return (Request.Url.GetLeftPart(UriPartial.Authority).StartsWith("http://") ? (Request.Url.GetLeftPart(UriPartial.Authority) + "/Rss/" + Id) : ("http://" + Request.Url.GetLeftPart(UriPartial.Authority) + "/Rss/" + Id));
    }

    public void Bindgrid()
    {

        treeList.DataSource = Portal.NewsCategory.SelectAll(txtTitle.Text, Convert.ToInt32(Session["Admin"]));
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
    protected void btnChangeNumber_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            if (hfId.Value != "")
            {
                int Id = Convert.ToInt32(hfId.Value);
                Portal.NewsCategory.UpdateRow(Id, Convert.ToInt16(((System.Web.UI.WebControls.ImageButton)(sender)).CommandName));
                Bindgrid();
            }
        }
        catch
        {

        }
    }

    public void Delete(int Id)
    {

        TreeListNode tr = (TreeListNode)treeList.FindNodeByKeyValue(Id.ToString());
        DataRow dr = Portal.NewsCategory.DeleteRow(Id);

        if (dr != null)
        {
            if (dr["Msg"].ToString() == "" || dr["Msg"].ToString() == null)
            {


                if (System.IO.File.Exists(Server.MapPath(@"~\Upload\NewsCategory\" + tr["Image"])))
                {
                    System.IO.File.Delete(Server.MapPath(@"~\Upload\NewsCategory\" + tr["Image"]));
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


     

    protected void rdPosition_SelectedIndexChanged(object sender, EventArgs e)
    {
        Bindgrid();

    }
}