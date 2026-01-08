using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;
using System.Web.Services;
using System.Collections.Generic;
using System.Web;
using System.Linq;
 
public partial class Admin_SendAdd : System.Web.UI.Page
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 34))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 34);
                    ViewState.Add("Permission", dtpermisson);
                    btnAdd.Visible = Check(3); ;
                }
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
        grdSend.PageSize = e.CurrentPageSize;
        grdSend.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }


    public void Bindgrid(bool Paging=true)
    {
        int totalPages = Send.GetCount(new object[] {"IsEmail", false });

        int Start = ((grdSend.PageIndex == 0 ? 1 : grdSend.PageIndex) * grdSend.PageSize) - grdSend.PageSize;
        int End = ((grdSend.PageIndex == 0 ? 1 : grdSend.PageIndex) * grdSend.PageSize);
        int Pages = totalPages % grdSend.PageSize == 0 ? totalPages / grdSend.PageSize : totalPages / grdSend.PageSize + 1;
        custPager.TotalPages = Pages; 
        grdSend.DataSource = Send.SelectAll(Start + 1, End, new object[] {"IsEmail",false });
        grdSend.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager");   
            p.BindPaging(Pages);
        }

        UpdatePanel.Update();
    }

    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        Bindgrid();
    }
    protected void grdSend_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdSend.PageIndex = e.NewPageIndex;
        Bindgrid();
    }


    #region Opretion
    protected void grdSend_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdSend.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdSend.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    Send.DeleteRow(Convert.ToInt32(grdSend.DataKeys[i].Values[0]));
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }

        if (e.CommandName == "EditRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}')", e.CommandArgument, "SendEmailEdit.aspx"), true);
        }
        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            DataRow Dr_Delete = Send.DeleteRow(Convert.ToInt32(grdSend.DataKeys[row.RowIndex].Values[0]));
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



    public class UserDetails
    {
        public string User { get; set; }


    }

    [WebMethod]
    public static UserDetails[] BindDatatable(int Id)
    {

        DataTable dt = new DataTable();
        List<UserDetails> details = new List<UserDetails>();
        if (HttpContext.Current.Session["Admin"] != null)
        {
            // Thread.Sleep(30000);
            dt = Send.SelectUserSend(Convert.ToInt32(Id),1);
            foreach (DataRow dtrow in dt.Rows)
            {
                UserDetails user = new UserDetails();
                user.User = dtrow["Name"].ToString();
       
                details.Add(user);

            }
        }
        else
          HttpContext.Current.Response.Redirect("Login.aspx", false);


        return details.ToArray();



    }
}