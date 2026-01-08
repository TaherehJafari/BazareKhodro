using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Concert_ChairTypeManage : System.Web.UI.Page
{
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ChecKUser();
        this.MasterPageFile = "../" + Session["Theme"].ToString();
    }

    public void ChecKUser()
    {
        if (Session["Admin"] == null)
        
            Response.Redirect("~/Admin/Login.aspx", true);
         
    }

    public string CssName { get; set; }
    protected void Page_PreRender(object sender, EventArgs e)
    {
        DataTable dtcss = Portal.TbPublic.SelectAll(null, null, null, null, "ReserveBlitCss", true);
        if (dtcss.Rows.Count > 0)
            CssName = dtcss.Rows[0]["Name"].ToString();
        else
            CssName = "Chair.css";
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        ScriptManager sm = ScriptManager.GetCurrent(this.Page);
        sm.RegisterAsyncPostBackControl(btnRefresh);
       
       
        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 90))
                    Response.Redirect("~/Admin/NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 90);
                    ViewState.Add("Permission", dtpermisson);
                    btnAdd.Visible = Check(3);
                  

                }
            }
            if (Request.QueryString["EventId"] != null)
                btnBack.PostBackUrl = "~/Admin/Concert/EventManage.aspx";
            else
                btnBack.PostBackUrl = "~/Admin/Concert/HallManage.aspx";
            Bindgrid(true);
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
        grdChairType.PageSize = e.CurrentPageSize;
        grdChairType.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    public void Bindgrid(bool Paging = true)
    {
        int totalPages = ChairType.GetCount(new object[] { "ChairTypeName", Function.GetNullString(txtTitle.Text), "EventId", Function.GetIntegerValue(Request.QueryString["EventId"]), "HallId", Function.GetIntegerValue(Request.QueryString["HallId"]) });

        int Start = ((grdChairType.PageIndex == 0 ? 1 : grdChairType.PageIndex) * grdChairType.PageSize) - grdChairType.PageSize;
        int End = ((grdChairType.PageIndex == 0 ? 1 : grdChairType.PageIndex) * grdChairType.PageSize);
        int Pages = totalPages % grdChairType.PageSize == 0 ? totalPages / grdChairType.PageSize : totalPages / grdChairType.PageSize + 1;
        custPager.TotalPages = Pages;
        DataSet dsInfo = ChairType.SelectAll(Start + 1, End, new object[] { "ChairTypeName", Function.GetNullString(txtTitle.Text), "EventId", Function.GetIntegerValue(Request.QueryString["EventId"]), "HallId", Function.GetIntegerValue(Request.QueryString["HallId"]), "GetEventInfo", "1" });
        grdChairType.DataSource = dsInfo.Tables[1];
        grdChairType.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging(Pages);
        }
        Panel1.GroupingText = " انواع نرخ ها برای " +dsInfo.Tables[0].Rows[0][0].ToString();
        UpdatePanel.Update();
    }


    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        txtTitle.Text = "";
        Bindgrid();
    }

   

    #region Opretion
    protected void grdChairType_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            string Message = "";
            for (int i = 0; i < grdChairType.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdChairType.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                 int allow = ChairType.CheckForEditOrDel(new object[] { "ChairTypeId ", Function.GetIntegerValue(grdChairType.DataKeys[i].Values[0]) });
                 if (allow > 0)  //اگر بلیتی از این نوع فروخته باشد دیگر امکان حذف وجود ندارد
                 {
                     DataRow dr = ChairType.DeleteRow(Convert.ToInt32(grdChairType.DataKeys[i].Values[0]), new object[] { "IsForHall ", true});
                     Message = dr[1].ToString();
                 }
                 else
                     Message = "امکان حذف اطلاعات نوع بلیت ،به دلیل فروخته شدن این نوع وجود ندارد";
                   
                }
            }
            Bindgrid();
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
            
        }
        else if (e.CommandName == "EditRow")
        {
            int allow = ChairType.CheckForEditOrDel(new object[] { "ChairTypeId ", Function.GetIntegerValue(e.CommandArgument) });
          if (allow > 0)  //اگر بلیتی از این نوع فروخته باشد دیگر امکان ویرایش وجود ندارد
          {
              ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAddParam('{0}','{1}',{2})", e.CommandArgument, "AddChairType.aspx", Request.QueryString["EventId"]), true);

          }
          else
          {

              ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", " امکان ویرایش اطلاعات نوع بلیت ،به دلیل فروخته شدن این نوع وجود ندارد "), true);
          }
        }
        
        else if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
            int allow = ChairType.CheckForEditOrDel(new object[] { "ChairTypeId ", Function.GetIntegerValue(e.CommandArgument) });
            if (allow > 0)  //اگر بلیتی از این نوع فروخته باشد دیگر امکان حذف وجود ندارد
            {
                DataRow Dr_Delete = ChairType.DeleteRow(Convert.ToInt32(grdChairType.DataKeys[row.RowIndex].Values[0]));
                string Message = "";
                if (Dr_Delete != null)
                {
                    Message = Dr_Delete[1].ToString();
                    Bindgrid();
                }
                else
                    Message = "خطا : حذف انجام نشد";
                 ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
            }
            else
            {

                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", " امکان حذف اطلاعات نوع بلیت ،به دلیل فروخته شدن این نوع وجود ندارد "), true);
            }
          



           
        }
    }
    #endregion

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }
    protected void grdChairType_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdChairType.PageIndex = e.NewPageIndex;
        Bindgrid();
    }
   
}