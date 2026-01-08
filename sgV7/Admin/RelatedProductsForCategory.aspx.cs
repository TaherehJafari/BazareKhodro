using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_RelatedProductsForCategory : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["Admin"] == null)
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            return;
        }
        if (!IsPostBack)
        {
            DataTable Dt_Category = Portal.Category.SelectFieldWithParent(new object[] { "CategoryId", Request["Id"] });
            if (Dt_Category != null && Dt_Category.Rows.Count > 0)
            {
                lblCatTree.Text = Dt_Category.Rows[0]["Title"].ToString();
                DataTable dtTypeModule = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "ProductSort", "AllValue1", 10 });
                if (dtTypeModule.Rows.Count > 0)
                {
                    rdTypeModule.DataSource = dtTypeModule;
                    rdTypeModule.DataTextField = "Name";
                    rdTypeModule.DataValueField = "Value";
                    rdTypeModule.DataBind();
                }
                else
                    TypeModule.Visible = false;

                DataTable dtDisplayId = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "DisplayModule", "AllValue1", 10 });
                if (dtDisplayId.Rows.Count > 0)
                {
                    rdDisplayId.DataSource = dtDisplayId;
                    rdDisplayId.DataTextField = "Name";
                    rdDisplayId.DataValueField = "Value";
                    rdDisplayId.DataBind();
                }
                else
                {
                    Display.Visible = false;
                }

                DataTable dtSreachProperty = Portal.ProductDetail.SelectProductDetailShow(Convert.ToInt32(Request["Id"]));
                if (dtSreachProperty.Rows.Count > 0)
                {
                    plcSearch.Visible = true;

                    repProductDetail.DataSource = dtSreachProperty;
                    repProductDetail.DataBind();
                }

                DataTable dtPr = new DataTable();
                dtPr.Columns.Add("RowNum", typeof(int));
                dtPr.Columns.Add("URL", typeof(string));
                dtPr.Columns.Add("DetailId", typeof(string));
                dtPr.Columns.Add("ProductDetailId", typeof(string));
                ViewState["dtPeriority"] = dtPr;

                DataTable dtSetting = ShopRelatedProductSetting.SelectAll(null, null, new object[] { "CategoryId", Request["Id"] });
                if (dtSetting != null && dtSetting.Rows.Count > 0)
                {
                    txtCount.Text = dtSetting.Rows[0]["TotalCount"].ToString();
                    rdTypeModule.SelectedValue = dtSetting.Rows[0]["TypeModule"].ToString();
                    rdTypeModule_SelectedIndexChanged(null, null);
                    ChbPage.Checked = Convert.ToBoolean(dtSetting.Rows[0]["ShowPaging"]);
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "CkeckBoxPage", "CkeckBoxPage()", true);
                    txtFromCountModule.Text = dtSetting.Rows[0]["FromCountModule"].ToString();
                    drpCount.SelectedValue = dtSetting.Rows[0]["ColumCount"].ToString();
                    txtPageCount.Text = dtSetting.Rows[0]["PageCount"].ToString();
                    txtCountModule.Text = dtSetting.Rows[0]["CountModule"].ToString();
                    rdDisplayId.SelectedValue = dtSetting.Rows[0]["DisplayId"].ToString();
                    DataTable dtRPDetail = RelatedProductByCategory.RelatedPeriorityDetailList(new object[] { "SettingId", dtSetting.Rows[0]["Id"] });
                    if (dtRPDetail != null && dtRPDetail.Rows.Count > 0)
                    {
                        for (int i = 0; i < dtRPDetail.Rows.Count; i++)
                        {
                            dtPr.Rows.Add();
                            dtPr.Rows[dtPr.Rows.Count - 1]["RowNum"] = dtRPDetail.Rows[i]["Periority"].ToString();
                            dtPr.Rows[dtPr.Rows.Count - 1]["DetailId"] = dtRPDetail.Rows[i]["DetailId"].ToString();
                            dtPr.Rows[dtPr.Rows.Count - 1]["URL"] = dtRPDetail.Rows[i]["SearchAddress"].ToString();
                            dtPr.Rows[dtPr.Rows.Count - 1]["ProductDetailId"] = dtRPDetail.Rows[i]["ProductDetailId"].ToString();
                        }
                        BindGrid();
                    }
                }
            }
        }
        BindTree();
    }
    public void BindTree()
    {
        if (rdTypeModule.SelectedValue == "1" || rdTypeModule.SelectedValue == "6" || rdTypeModule.SelectedValue == "8")
        {
            treeList.DataSource = RelatedDetail.SelectAllTable(Convert.ToInt32(Request["Id"]), new object[] { "MasterPage", ConfigurationManager.AppSettings["Master"].ToString(), "rdTypeModule", rdTypeModule.SelectedValue });
            treeList.DataBind();

            PlcCustom.Style.Add("display", "Inline");
            if (!IsPostBack)
            {
                SelectCheck(treeList.Nodes);
            }
        }
    }
    public void SelectCheck(DevExpress.Web.ASPxTreeList.TreeListNodeCollection nodes)
    {
        foreach (DevExpress.Web.ASPxTreeList.TreeListNode item in nodes)
        {
            if (Convert.ToBoolean(item.GetValue("Check").ToString()) == true)
            {
                item.Selected = true;
            }

            if (item.HasChildren)
            {
                SelectCheck(item.ChildNodes);
            }
        }
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        int? Id = null;
        if (Request.QueryString["Id"] != "")
            Id = Convert.ToInt32(Request.QueryString["Id"]);

        treeList.DataSource = Portal.BoxSettings.SelectAllTable(Id, 11, new object[] { "MasterPage", ConfigurationManager.AppSettings["Master"].ToString(), "CategoryId", ((ddNodes.KeyValue != null && ddNodes.KeyValue != "") ? ddNodes.KeyValue.ToString() : null) });
        treeList.DataBind();
        PlcCustom.Style.Add("display", "Inline");
        if (Id != null)
            if (!IsPostBack)
            {
                SelectCheck(treeList.Nodes);
            }
    }
    protected void rdTypeModule_SelectedIndexChanged(object sender, EventArgs e)
    {
        ShowComponet();
    }
    public void ShowComponet(int? CategoryId = null)
    {
        if (rdTypeModule.SelectedValue != "1")
        {
            PlcCustom.Style.Add("display", "none");
            CountModule.Visible = true;
        }
        else
        {
            CountModule.Visible = false;
        }
        if (rdTypeModule.SelectedValue == "6" || rdTypeModule.SelectedValue == "8")
        {
            treeList.Visible = true;
            PlcCustom.Style.Add("display", "inline");
        }
    }
    protected void repProductDetail_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            HiddenField hfAttribute = (HiddenField)e.Item.FindControl("hfAttribute");
            HiddenField hfType = (HiddenField)e.Item.FindControl("hfType");
            CheckBoxList chValueList = (CheckBoxList)e.Item.FindControl("chboxValueList");
            CheckBox chbOneValue = (CheckBox)e.Item.FindControl("chbOneValue");

            if (hfType.Value == "3")
            {
                chValueList.Visible = true;
                DataTable dt = Portal.ProductDetail.DetailValues_SelectedList(Convert.ToInt32(hfAttribute.Value));
                chValueList.DataSource = dt;
                chValueList.DataTextField = "ValueName";
                chValueList.DataValueField = "Id";
                chValueList.DataBind();
                chValueList.Items.Insert(0, new ListItem("پارامتر کالا", "-1"));
            }
            if (hfType.Value == "5")
            {
                DropDownList drpValueList = (DropDownList)e.Item.FindControl("drpValueList");
                drpValueList.Visible = true;
                DataTable dt = Portal.ProductDetail.DetailValues_SelectedList(Convert.ToInt32(hfAttribute.Value));
                drpValueList.DataSource = dt;
                drpValueList.DataTextField = "ValueName";
                drpValueList.DataValueField = "Id";
                drpValueList.DataBind();
                drpValueList.Items.Insert(0, new ListItem(Resources.Resource.Select, null));
                drpValueList.Items.Insert(1, new ListItem("پارامتر کالا", "-1"));
            }
            else if (hfType.Value == "2")
            {
                chbOneValue.Visible = true;
            }
        }
    }
    protected void btnAddConditions_Click(object sender, EventArgs e)
    {
        string xmlValue = "";
        string xmlValueDetail = "";
        int count = 0;
        string strDetailIds = string.Empty;
        string strProductDetailIds = string.Empty;
        foreach (RepeaterItem ri in repProductDetail.Items)
        {
            HiddenField hfAttribute = (HiddenField)ri.FindControl("hfAttribute");
            HiddenField hfType = (HiddenField)ri.FindControl("hfType");
            CheckBoxList chValueList = (CheckBoxList)ri.FindControl("chboxValueList");
            CheckBox chbOneValue = (CheckBox)ri.FindControl("chbOneValue");
            Label lblTitle = (Label)ri.FindControl("lblTitle");

            if (chbOneValue.Visible && chbOneValue.Checked)
            {
                xmlValueDetail += lblTitle.Text.Trim().Replace(" ", "-") + "_" + hfAttribute.Value + "/";
                strProductDetailIds += "<Pd>" + hfAttribute.Value + "</Pd>";
                count++;
            }
            if (hfType.Value == "3")
            {
                bool flag = false;
                for (int j = 0; j < chValueList.Items.Count; j++)
                {
                    if (chValueList.Items[j].Selected == true)
                    {
                        xmlValue += lblTitle.Text.Trim().Replace(" ", "-") + "-" + chValueList.Items[j].Text.Trim().Replace(" ", "-") + "_" + chValueList.Items[j].Value + "/";
                        strDetailIds += (chValueList.Items[j].Value == "-1" ? ("-" + hfAttribute.Value) : chValueList.Items[j].Value) + ",";
                        if (!flag)
                        {
                            count++;
                            flag = true;
                        }
                    }
                }
            }
            if (hfType.Value == "5")
            {
                DropDownList drpValueList = (DropDownList)ri.FindControl("drpValueList");
                if (drpValueList.SelectedIndex != 0)
                {
                    xmlValue += lblTitle.Text.Trim().Replace(" ", "-") + "-" + drpValueList.SelectedItem.Text.Trim().Replace(" ", "-") + "_" + drpValueList.SelectedValue + "/";
                    strDetailIds += (drpValueList.SelectedValue == "-1" ? ("-" + hfAttribute.Value) : drpValueList.SelectedValue) + ",";
                    count++;
                }
            }
        }

        DataTable dtPr = ViewState["dtPeriority"] as DataTable;
        dtPr.Rows.Add();
        dtPr.Rows[dtPr.Rows.Count - 1]["RowNum"] = dtPr.Rows.Count;
        dtPr.Rows[dtPr.Rows.Count - 1]["DetailId"] = strDetailIds;
        dtPr.Rows[dtPr.Rows.Count - 1]["ProductDetailId"] = strProductDetailIds.Length > 9 ? strProductDetailIds.Remove(strProductDetailIds.Length - 5, 5).Remove(0, 4) : strProductDetailIds;
        dtPr.Rows[dtPr.Rows.Count - 1]["URL"] = Request.Url.Scheme + "://" + Request.Url.Authority + Request.ApplicationPath.TrimEnd('/') + "/ListProduct/" + Request["Id"].ToString() +
            "?search=" + (xmlValue != "" ? (xmlValue.Substring(0, xmlValue.Length - 1)) : "") + (xmlValueDetail != "" ? ("&SearchProduct=" + xmlValueDetail.Substring(0, xmlValueDetail.Length - 1)) : "") +
            "&cn=" + count.ToString();
        BindGrid();
    }
    private void BindGrid()
    {
        grdPeriorityList.DataSource = ViewState["dtPeriority"] as DataTable;
        grdPeriorityList.DataBind();
    }
    protected void grdPeriorityList_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        DataTable dtPr = ViewState["dtPeriority"] as DataTable;
        
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdPeriorityList.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdPeriorityList.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    HiddenField hfRowNum = (HiddenField)grdPeriorityList.Rows[i].FindControl("hfRowNum");
                    dtPr.Rows.Remove(dtPr.AsEnumerable().Where(r => r.Field<int>("RowNum") == Convert.ToInt32(hfRowNum.Value)).FirstOrDefault());
                    dtPr.AcceptChanges();
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            SetRowNumber();
            BindGrid();
        }
        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
            string Message = "عملیات با موفقیت انجام شد";
            dtPr.Rows.Remove(dtPr.AsEnumerable().Where(r => r.Field<int>("RowNum") == Convert.ToInt32(e.CommandArgument)).FirstOrDefault());
            dtPr.AcceptChanges();
            SetRowNumber();
            BindGrid();

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
        }
    }
    protected void SetRowNumber()
    {
        DataTable dtPr = ViewState["dtPeriority"] as DataTable;
        for (int i = 0; i < dtPr.Rows.Count; i++)
        {
            dtPr.Rows[i]["RowNum"] = i + 1;
        }
    }
    protected void btnInsert_Click(object sender, EventArgs e)
    {
        StringBuilder product = new StringBuilder();
        if (rdTypeModule.SelectedValue == "1" || rdTypeModule.SelectedValue == "6" || rdTypeModule.SelectedValue == "8")
        {
            product.Append("<root>");
            SelectNode(treeList.Nodes, product);
            product.Append("</root>");
        }
        DataRow Dr_Save = RelatedProductByCategory.InsertRow(Convert.ToInt32(txtCount.Text), Convert.ToInt32(Request["Id"]), Function.GetInteger16Value(rdTypeModule.SelectedValue),
            Function.GetInteger16Value(rdDisplayId.SelectedValue), Function.GetInteger16Value(txtCountModule.Text), new object[] { "FromCountModule", 
            txtFromCountModule.Text, "ColumCount", Function.GetIntegerValue(drpCount.SelectedValue),
            "ShowPaging", ChbPage.Checked, "PageCount", (ChbPage.Checked == true ? txtPageCount.Text : null), 
            "PageNumber", (ChbPage.Checked == true ? txtNumberPage.Text : null), "DetailData", product.ToString(), "dtPeriority", ViewState["dtPeriority"] });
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
    public StringBuilder SelectNode(DevExpress.Web.ASPxTreeList.TreeListNodeCollection nodes, StringBuilder category)
    {
        foreach (DevExpress.Web.ASPxTreeList.TreeListNode item in nodes)
        {
            if (item.HasChildren)
            {
                category = SelectNode(item.ChildNodes, category);
            }
            else
                if (item.Selected)
            {
                if (rdTypeModule.SelectedValue == "1")
                    category.Append("<Item><Id>" + item["ProductId"] + "</Id></Item>");
                else
                    category.Append("<Item><Id>" + item["Id"] + "</Id></Item>");
            }
        }
        return category;
    }
}