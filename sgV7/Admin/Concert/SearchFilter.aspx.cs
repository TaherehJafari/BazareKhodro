using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Data;
using Portal;
using System.Configuration;
using System.Web.UI.HtmlControls;
using System.Text;
using DevExpress.Web.ASPxHtmlEditor;
using System.Linq;
using System.Collections.Generic;

public partial class Admin_Concert_SearchFilter : System.Web.UI.Page
{
    static DataTable sdt = new DataTable();
    //public bool ChecKUser()
    //{
    //    if (Session["Admin"] == null)
    //    {
    //        Response.Redirect("../Login.aspx", false);
    //        return false;
    //    }
    //    else
    //        return true;
    //}
    //protected void Page_PreInit(object sender, EventArgs e)
    //{
    //    if (!ChecKUser())
    //        return;
    //    this.MasterPageFile = "../" + Session["Theme"].ToString();
    //}
    protected void Page_Load(object sender, EventArgs e)
    {
       
        if (Session["Admin"] == null)
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            return;
        }
      

        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 52))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectProviderPermission(Int32.Parse(Session["Admin"].ToString()), 52);
                    
                }
            }
            Panel3.GroupingText = "اعمال فیلتر جستجو برای "+Request.QueryString["Name"];
            DataTable dt = null;
            if(Request.QueryString["Type"]=="1")
                dt = SearchParams.SelectSearchParentResult(false);
            else
                dt = SearchParams.SelectSearchParentResult(true);
            rpParent.DataSource = dt;
            rpParent.DataBind();
            //if (Request.QueryString["Id"] == "")
            //    hfCat.Value = Request["IdParent"].ToString() + "-" + Request["CIndex"].ToString() + "-" + Request["dIndex"].ToString();

          
        }
        //DataTable dtCategory = Hall.SelectAllHallWithParent(Int32.Parse(rbType.SelectedValue));
        //treeviewList.DataSource = dtCategory;
        //treeviewList.DataBind();

    }
    protected bool Check(DataTable dtpermisson, int ButtonId)
    {
        if (bool.Parse(Session["IsSysAdmin"].ToString()))
            return true;
        bool ret = false;
        string CategoryID = Request["IdParent"].ToString();
        IEnumerable<DataRow> query = from t in dtpermisson.AsEnumerable().Where(x => ((Int64)x["ButtonId"]).ToString() == ButtonId.ToString() && ((Int32)x["CategoryId"]).ToString() == CategoryID) select t;
        if (query.Any())
        {
            ret = true;
        }
        return ret;
    }
   

   

    public DataTable Split(string Value)
    {
        DataTable table = new DataTable();
        table.Columns.Add("Value", typeof(string));
        char[] charecter = new char[] { ',', '،' };

        string[] items = Value.Split(charecter);
        for (int i = 0; i < items.Length; i++)
        {
            table.Rows.Add(items[i]);
        }
        return table;
    }

   

  
  
   
    protected void rpParent_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            DataTable dt = SearchParams.SelectSearchParamValue(Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "SearchParamId")));
            Repeater rp = (Repeater)e.Item.FindControl("rpPChield");
            rp.DataSource = dt;
            rp.DataBind();
        }
    }
    protected void rpPChield_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            
            HtmlGenericControl dvMain = (HtmlGenericControl)e.Item.FindControl("dvMain");
           
            switch (Convert.ToInt16(DataBinder.Eval(e.Item.DataItem, "Type")))
            {
                case 3:
                case 5:
                    int? EventId = null;
                    int? HallId = null;
                    if (Request.QueryString["Type"] == "0") //0 for Event
                        EventId = Int32.Parse(Request.QueryString["Id"].ToString());
                    else
                        HallId = Int32.Parse(Request.QueryString["Id"].ToString());
                    Repeater rep = (Repeater)e.Item.FindControl("rpValue");
                    DataTable dt = SearchParams.SearchParamValues_SelectAll(Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "SearchParamId")),new object[] {"EventId",EventId,"HallId",HallId });
                    rep.DataSource = dt;
                    rep.DataBind();
                    break;

            }
            dvMain.Visible = true;
            }
     
    }
   
 
    protected void btnConfirm_Click(object sender, EventArgs e)
    {
        //int? ProductCount;
        //ProductCount = (txtProductCount.Text == "0" && lblOrderCountMsg.Text != "") ? Function.GetIntegerValue(HfOrderCountMsg.Value) : Function.GetIntegerValue(txtProductCount.Text);
        //string LevelIds = string.Empty;
        //if (!chkAll.Checked)
        //    for (int i = 0; i < lstLevels.Items.Count; i++)
        //    {
        //        if (lstLevels.Items[i].Selected)
        //            LevelIds += lstLevels.Items[i].Value + ",";
        //    }
        //string Id = Function.GetNullString(Request.QueryString["Id"].ToString());
        //int? CopyId = -1;
        //if (Request["opr"] != null && Request["opr"] != string.Empty && Request["opr"].ToString() == "Copy")
        //{
        //    CopyId = Convert.ToInt32(Request["Id"].ToString());
        //    Id = null;
        //}
        //DataRow Dr_Save = Product.InsertRow(chkLogIn.Checked, ChbActivebuy.Checked, txtTitle.Text, Convert.ToInt32(Request.QueryString["IdParent"]), txtSummery.Text, 
        //    txtKeyword.Text, txtPrice.Text != "" ? Convert.ToInt64(txtPrice.Text.Replace(",", "")) : 0, ChbIsActive.Checked, Convert.ToInt16(drpComment.SelectedValue), 
        //    Convert.ToInt32(Session["Admin"]), DateTime.Now, ProductCount, ChbSpecial.Checked, ChbIsgild.Checked, ChbIsServices.Checked, txtDescriptin.Html, "", 
        //    chbOrderIsActive.Checked, Function.GetInteger16Value(txtprepareTime.Text), ChbComingSoon.Checked, LevelIds, 
        //    Function.GetIntegerValue(drpUnitOfProduct.SelectedValue), new object[] { "Id", Id, "CopyId", CopyId, "MinOrder", 
        //    Function.GetNotNullIntegerValue(txtMinOrder.Text), "SaveFirstPage", true, "KeywordType", (int)Portal.EnumHelper.EnumTableType.Product });
        //if (Dr_Save != null)
        //{
        //    if (Convert.ToBoolean(Dr_Save[0]))
        //    {
        //        ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
        //    }
        //    else
        //        ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
        //}
        //else
        //    ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);

    }
   
   
   
    protected void drpValueList_DataBound(object sender, EventArgs e)
    {
    }

    //protected void rbType_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    DataTable dtCategory = Hall.SelectAllHallWithParent(Int32.Parse(rbType.SelectedValue));
    //    treeviewList.DataSource = dtCategory;
    //    treeviewList.DataBind();
    //    pdatePanel.Update();
    //}

    protected void btnSave_Click(object sender, EventArgs e)
    {
        SaveInfo();
    }
    public void SaveInfo()
    {
        StringBuilder DetailResualt = new StringBuilder("<root>");
        foreach (RepeaterItem item in rpParent.Items)
        {
            Repeater rp = (Repeater)item.FindControl("rpPChield");

            foreach (RepeaterItem itch in rp.Items)
            {
                HiddenField hfid = (HiddenField)itch.FindControl("hfId");
                HiddenField hfType = (HiddenField)itch.FindControl("hfType");
               

                switch (Convert.ToInt16(hfType.Value))
                {
                    case 5:
                    case 3:
                        DetailResualt.Append("<it><SearchParamId>" + hfid.Value + "</SearchParamId></it>");
                        Repeater rep = (Repeater)itch.FindControl("rpValue");
                        foreach (RepeaterItem itemValue in rep.Items)
                        {
                            HiddenField SearchParamValueId = (HiddenField)itemValue.FindControl("hfIdDetail");
                            CheckBox chbSelect = (CheckBox)itemValue.FindControl("chbSelect");
                            if (chbSelect.Checked)
                            {
                                DetailResualt.Append("<it><SearchParamId>" + hfid.Value + "</SearchParamId><SearchParamValueId>" + SearchParamValueId.Value + "</SearchParamValueId>");
                                DetailResualt.Append("</it>");
                            }
                        }
                        break;
                }
            }
        }
        DetailResualt.Append("</root>");
        int? EventId = null;
        int? HallId = null;
        if (Request.QueryString["Type"] == "0") //0 for Event
            EventId = Int32.Parse(Request.QueryString["Id"].ToString());
        else
            HallId= Int32.Parse(Request.QueryString["Id"].ToString());
        DataRow Dr_Save = SearchParams.SearchParamValueResultInsertRow(EventId, HallId, DetailResualt.ToString());
       if (Dr_Save != null)
        {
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