using DevExpress.Web.ASPxTreeList;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Xml;

public partial class Admin_ProductOffDetailAdd : System.Web.UI.Page
{

    /// <summary>
    /// در این صفحه گروهها ب تخفیف نسبت داده میشود و لیست محصولات مربوط ب تخفیف 
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    /// 

    StringBuilder st = new StringBuilder();
    XmlDocument xmldoc = new XmlDocument();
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
        if (Session["Admin"] == null)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<script language='javascript'>window.parent.location='Login.aspx'</script>");
            if (!Page.ClientScript.IsClientScriptBlockRegistered(Page.GetType(), "redirect"))
                ClientScript.RegisterClientScriptBlock(Page.GetType(), "redirect", sb.ToString());
            return;
        }
        Bindgrid();
        if (!IsPostBack)
        {
            if (Request.QueryString["Id"] != "")
            {
                SelectCheck(treeList.Nodes);
            }
        }
    }

    public void Bindgrid()
    {
        Int32? publicId = null;
        if (Request.QueryString["Id"] != "")
            publicId = Convert.ToInt32(Request.QueryString["Id"]);
        treeList.DataSource = ProductOff.ProductOffDetailList(new object[] { "Type", 1, "ProductOff", Convert.ToInt32(Request["Id"]) });
               
        treeList.DataBind();
    }

    public void SelectCheck(DevExpress.Web.ASPxTreeList.TreeListNodeCollection nodes)
    {
        foreach (DevExpress.Web.ASPxTreeList.TreeListNode item in nodes)
        {            
            //  CheckBox chk1 = treeList.FindDataCellTemplateControl(item.Key, null, "ChbCheck") as CheckBox;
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

    //protected void btnSubmit_Click(object sender, EventArgs e)
    //{
    //    StringBuilder productIds = new StringBuilder("<root>");
    //    SelectNode(treeList.Nodes, productIds);
    //    productIds.Append("</root>");

    //    DataRow Dr_Save = ProductOff.ProductOffDetailInsertRow(1, Convert.ToInt32(Request.QueryString["Id"]), Function.GetIntegerValue(Session["Admin"]), null , productIds.ToString() , new object[] { });

    //    if (Dr_Save != null)
    //    {
    //        if (Convert.ToBoolean(Dr_Save[0]))
    //        {
    //            Bindgrid();
    //            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit('{0}')", "ثبت رکورد با موفقیت انجام شد"), true);
    //        }
    //        else
    //        {
    //            if (!string.IsNullOrEmpty(Dr_Save[1].ToString()))
    //                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", Dr_Save[1].ToString()), true);

    //            else
    //                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "ثبت رکورد با مشکل مواجه شده است"), true);
    //        }
    //    }
    //    else
    //        ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "ثبت رکورد با مشکل مواجه شده است"), true);
    //}

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        BindgridProduct();
    }
    public StringBuilder SelectNode(DevExpress.Web.ASPxTreeList.TreeListNodeCollection nodes, StringBuilder category)
    {

        foreach (DevExpress.Web.ASPxTreeList.TreeListNode item in nodes)
        {
            if (item.HasChildren)
            {
                if (item.Selected)
                {
                    category.Append("<Item><Id>" + item.Key + "</Id></Item>");
                }
                category = SelectNode(item.ChildNodes, category);

            }
            else
                if (item.Selected)
                {
                    category.Append("<Item><Id>" + item.Key + "</Id></Item>");
                }
        }
        return category;
    }

    protected void treeList_HtmlRowPrepared(object sender, TreeListHtmlRowEventArgs e)
    {
        if (treeList.FindNodeByKeyValue(e.NodeKey).ChildNodes.Count != 0)
        {
            ImageButton img = (ImageButton)treeList.FindDataCellTemplateControl(e.NodeKey, treeList.Columns["ListProduct"] as TreeListDataColumn, "btnSelectProduct");
            img.Visible = false;
        }
    }
    
    protected void rblType_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rblType.SelectedValue == "2")
        {
            PnlProduct.Visible = true;
            pnlGroup.Visible = false;
            ViewState.Remove("Products");
            CreateViewState();
            BindgridProduct();
        }
        else
        {
            pnlGroup.Visible = true;
            PnlProduct.Visible = false;
            Bindgrid();
           
            if (Request.QueryString["Id"] != "")
            {
                SelectCheck(treeList.Nodes);
            }

            ViewState.Remove("Products");
        }
    }

    private void CreateViewState()
    {
        DataTable dt = ProductOff.ProductOffDetailList(new object[] { "Type", 2, "ProductOff", Convert.ToInt32(Request["offId"]), "CategoriId", Convert.ToInt32(Request["IdCategories"]) });

        if (dt.Rows.Count > 0)
        {
            rblType.SelectedValue = "2";
            PnlProduct.Visible = true;

            st.Append("<root>");
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                st.Append("<Item>");
                string strTemp = "";

                strTemp += "<Id>" + dt.Rows[i]["ProductId"] + "</Id>";

                st.Append(strTemp);
                st.Append("</Item>");
            }
            st.Append("</root>");
            ViewState["Products"] = st;

        }
    }

    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        UpdateViewState();
        grdProduct.PageSize = e.CurrentPageSize;
        grdProduct.PageIndex = e.CurrentPageNumber;
        hfPageIndex.Value = grdProduct.PageIndex.ToString();
        BindgridProduct(false);
    }

    public void BindgridProduct(bool Paging = true)
    {
        DataTable dt = ProductOff.SelectRow(Convert.ToInt32(Request["Id"]));

        if (dt.Rows.Count > 0)
        {
            if (!Convert.ToBoolean(dt.Rows[0]["ShowIndex"]))
            {
                grdProduct.Columns[0].Visible = false;
                trShowIndex.Visible=false;
                BtnConfirm.Visible = false;
            }
        }

        UpdateViewState();
        int totalPages = ProductOff.ProductOffTimerCount(new object[] { "Title", Function.GetNullString(txtTitle.Text), "IsChecked", chShowIndex.Checked , "ProductOff", Convert.ToInt32(Request["Id"]) });

        if (!string.IsNullOrEmpty(hfPageIndex.Value))
            grdProduct.PageIndex = Convert.ToInt32(hfPageIndex.Value);

        int Start = ((grdProduct.PageIndex == 0 ? 1 : grdProduct.PageIndex) * grdProduct.PageSize) - grdProduct.PageSize;
        int End = ((grdProduct.PageIndex == 0 ? 1 : grdProduct.PageIndex) * grdProduct.PageSize);
        int Pages = totalPages % grdProduct.PageSize == 0 ? totalPages / grdProduct.PageSize : totalPages / grdProduct.PageSize + 1;

        custPager.TotalPages = Pages;
        DataTable dtProduct = ProductOff.ProductOffTimerList(Start + 1, End, new object[] { "Title", Function.GetNullString(txtTitle.Text), "IsChecked", chShowIndex.Checked ,"ProductOff", Convert.ToInt32(Request["Id"]) });
       
       
        //مقدارگیری چک باکس 

        if (ViewState["Products"] != null && ViewState["Products"] != "")
        {
            xmldoc.LoadXml(ViewState["Products"].ToString());

            for (int i = 0; i < dtProduct.Rows.Count; i++)
            {
                XmlNode node = xmldoc.SelectSingleNode("root/Item/Id[text()='" + dtProduct.Rows[i]["Id"] + "']");

                if (node != null)//اگر در لیست هست چک باکسش باید تیک داشته باشد
                    dtProduct.Rows[i]["IsChecked"] = "1";
            }
        }

        grdProduct.DataSource = dtProduct;
        grdProduct.DataBind();

        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager");
            p.BindPaging(Pages);
        }

        UpdatePanel.Update();
    }
    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        ViewState.Remove("Products");//با دکمه رفرش 
        CreateViewState();
        txtTitle.Text = "";
        BindgridProduct(false);
    }
    protected void grdProduct_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        UpdateViewState();
        grdProduct.PageIndex = e.NewPageIndex;
        BindgridProduct();
    }
    
    private void UpdateViewState()
    {
        for (int i = 0; i < grdProduct.Rows.Count; i++)
        {
            CheckBox ch = (CheckBox)grdProduct.Rows[i].FindControl("chbDelete");

            if (ch.Checked)
            {
                if (ViewState["Products"] == null)
                {
                    st.Append("<root>");
                    string strTemp = "";
                    strTemp += "<Item><Id>" + grdProduct.DataKeys[i].Values[0].ToString() + "</Id></Item>";
                    st.Append(strTemp);
                    st.Append("</root>");
                    ViewState["Products"] = st;
                }
                else
                {
                    xmldoc.LoadXml(ViewState["Products"].ToString());
                    XmlNode node = xmldoc.SelectSingleNode("root/Item/Id[text()='" + grdProduct.DataKeys[i].Values[0].ToString() + "']");

                    if (node == null)//اگر قبلا در لیست نبوده و باید اضافه شود
                    {
                        XmlNode newItemnode = xmldoc.CreateElement("Item");
                        XmlNode newnode = xmldoc.CreateElement("Id");
                        newnode.InnerText = grdProduct.DataKeys[i].Values[0].ToString();
                        newItemnode.AppendChild(newnode);
                        xmldoc.DocumentElement.AppendChild(newItemnode);

                        ViewState["Products"] = xmldoc.InnerXml;
                    }
                }
            }
            else if (!ch.Checked)
            {
                if (ViewState["Products"] != null && ViewState["Products"] != "")
                {
                    xmldoc.LoadXml(ViewState["Products"].ToString());

                    XmlNode node = xmldoc.SelectSingleNode("root/Item/Id[text()='" + grdProduct.DataKeys[i].Values[0].ToString() + "']");

                    if (node != null)
                    {
                        xmldoc.DocumentElement.RemoveChild(node.ParentNode);//اگر قبلا در لیست بوده و باید حذف شود
                        ViewState["Products"] = xmldoc.InnerXml;
                    }
                }
            }
        }
    }

    protected void BtnConfirm_Click(object sender, EventArgs e)
    {
        UpdateViewState();

        if ((ViewState["Products"] != null && ViewState["Products"] != "" && Request.QueryString["Id"] != null))
        {
            DataRow Dr_Save = ProductOff.ProductOffTimerInsertRow(Convert.ToInt32(Request.QueryString["Id"]), Function.GetIntegerValue(Session["Admin"]), Convert.ToInt32(Request.QueryString["IdCategories"]), ViewState["Products"].ToString(), new object[] { });
            if (Convert.ToBoolean(Dr_Save[0]))
            {
                BindgridProduct();
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit('{0}')", "ثبت رکورد با موفقیت انجام شد"), true);
            }
        }
        else
            lblMsg.Text = " موردی انتخاب نشده است";
    }

       
}