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

public partial class Admin_Concert_ShopCategory : System.Web.UI.Page
{
    
    public void ChecKUser()
    {
        if (Session["Admin"] == null)
            Response.Redirect("~/Admin/Login.aspx", true);
    }
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ChecKUser();
        this.MasterPageFile = "../" + Session["Theme"].ToString();
    }
    protected void Page_Load(object sender, EventArgs e)
    {

        ScriptManager sm = ScriptManager.GetCurrent(this.Page);
        sm.RegisterAsyncPostBackControl(btnRefresh); sm.RegisterAsyncPostBackControl(Button1);
        ChecKUser();
        if (!IsPostBack)
        {
            hfSelected.Value = "";
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 171))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 171);
                    ViewState.Add("Permission", dtpermisson);
                    btnAdd.Visible = Check(3);
                    imgBtnDelete.Visible = Check(1);
                }
            }
            string[] typereservation = { "کنسرت", "سالن های ورزشی", "استخر", "سالن های اجتماعات", "مراکز مشاوره", "مکان های تفریحی", "باغ های بانوان","میعاد شبانه","خانه خلاقیت" };
            
            for (int i = 0; i < 9; i++)
            {
                ListItem lst = new ListItem();
                lst.Text = typereservation[i];
                lst.Value = i.ToString();
                CheckBoxList1.Items.Add(lst);
                chType.Items.Add(lst);
            }
        }
        Bindgrid();
        //string cat = hfSelected.Value;
        //if (cat.Length > 0)
        //{
        //    pnlassign.Visible = true;
          
        //     DataTable dt = ShopCategory.GetReservationListForShopCategory(new object[] { "CategoryId", cat });
        //    for (int i = 0; i < CheckBoxList1.Items.Count; i++)
        //    {
        //        DataRow[] foundAuthors = dt.Select("HallTypeId = '" + i + "'");
        //        if (foundAuthors.Length != 0 || CheckBoxList1.Items[i].Selected)
        //        {
        //            CheckBoxList1.Items[i].Selected = true;
        //            chType.Items[i].Selected = true;
        //        }
        //        else
        //        {
        //            CheckBoxList1.Items[i].Selected = false;
        //            chType.Items[i].Selected = false;
        //        }
        //    }
        //}

     
    }
    protected void btnAsign_Click(object sender, ImageClickEventArgs e)
    {
        UpdatePanel.Update();
        string cat = hfSelected.Value;
        if (cat.Length > 0)
        {
            pnlassign.Visible = true;

            DataTable dt = ShopCategory.GetReservationListForShopCategory(new object[] { "CategoryId", cat });
            for (int i = 0; i < CheckBoxList1.Items.Count; i++)
            {
                DataRow[] foundAuthors = dt.Select("HallTypeId = '" + i + "'");
                if (foundAuthors.Length != 0 || CheckBoxList1.Items[i].Selected)
                {
                    CheckBoxList1.Items[i].Selected = true;
                    chType.Items[i].Selected = true;
                }
                else
                {
                    CheckBoxList1.Items[i].Selected = false;
                    chType.Items[i].Selected = false;
                }
            }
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
    public void Bindgrid()
    {
        treeList.DataSource = ShopCategory.SelectAll(null, null, new object[] { "UserId", Session["Admin"].ToString(), "Title", Function.GetNullString(txtTitle.Text), "Client", false });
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
        DataRow dr = ShopCategory.DeleteRow(Id);
        Message = dr[1].ToString();
        ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);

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

            ImageButton imgAsign = (ImageButton)treeList.FindDataCellTemplateControl(e.NodeKey, treeList.Columns["ListProduct"] as TreeListDataColumn, "btnAsign");
            imgAsign.Visible = false;
        }


    }
    protected void CheckBoxList1_SelectedIndexChanged(object sender, EventArgs e)
    {
    }
    protected void btnSaveAsign_Click(object sender, EventArgs e)
    {
        UpdatePanel.Update();

        if (hfId.Value != "" && chType.Items.Cast<ListItem>().Any(item => item.Selected))
        {
            int Id = Convert.ToInt32(hfId.Value);
            string ReservationList = "<root>";
            foreach (ListItem i in chType.Items)
                if (i.Selected)
                    ReservationList += "<it><Id>" + i.Value + "</Id></it>";

            ReservationList += "</root>";
            DataRow Dr_Save = ShopCategory.SetShopCategoryToReservation(Id, ReservationList);
            if (Dr_Save != null)
            {
                chType.ClearSelection();
                if (Convert.ToBoolean(Dr_Save[0]))
                {
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);

                }
                else
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
        }
    }
    protected void Button1_Click(object sender, EventArgs e)
    {

        if (hfId.Value != "" && CheckBoxList1.Items.Cast<ListItem>().Any(item => item.Selected))
        {
            int Id = Convert.ToInt32(hfId.Value);
            string ReservationList = "<root>";
            foreach (ListItem i in CheckBoxList1.Items)
                if (i.Selected)
                    ReservationList += "<it><Id>" + i.Value + "</Id></it>";

            ReservationList += "</root>";
            DataRow Dr_Save = ShopCategory.SetShopCategoryToReservation(Id, ReservationList);
            if (Dr_Save != null)
            {
                
               
                if (Convert.ToBoolean(Dr_Save[0]))
                {
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
                    pnlassign.Visible = false;
                    CheckBoxList1.ClearSelection();
                }
                else
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
        }
    }

    protected void btnAddReservation_Click(object sender, ImageClickEventArgs e)
    {
        Response.Redirect("ShopProductAssignToReservationType.aspx");
    }


}
