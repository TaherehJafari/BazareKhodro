using Portal;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;

public partial class Admin_ProductOffCustomAdd : System.Web.UI.Page
{
    /// <summary>
    /// این صفحه برای محصولات خاصی است ک تخفیف برای کل گروه درنظر گرفته نشده و قرار است محصولات خاص از گروه شامل تخفیف شوند
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>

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

    StringBuilder st = new StringBuilder();
    XmlDocument xmldoc = new XmlDocument();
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

        if (!IsPostBack)
        {
            CreateViewState();
            Bindgrid(false);
        }
        int s = grdProduct.PageIndex;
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
        Bindgrid(false);
    }

    public void Bindgrid(bool Paging = true)
    {
        UpdateViewState();
        int totalPages = Product.GetCount(new object[] { "Title", Function.GetNullString(txtTitle.Text), "CategoryId", Convert.ToInt32(Request["IdCategories"]) });

        if (!string.IsNullOrEmpty(hfPageIndex.Value))
            grdProduct.PageIndex = Convert.ToInt32(hfPageIndex.Value);

        int Start = ((grdProduct.PageIndex == 0 ? 1 : grdProduct.PageIndex) * grdProduct.PageSize) - grdProduct.PageSize;
        int End = ((grdProduct.PageIndex == 0 ? 1 : grdProduct.PageIndex) * grdProduct.PageSize);
        int Pages = totalPages % grdProduct.PageSize == 0 ? totalPages / grdProduct.PageSize : totalPages / grdProduct.PageSize + 1;

         custPager.TotalPages = Pages;
        DataTable dtProduct = Product.SelectAll(Convert.ToInt32(Session["Admin"]), Start + 1, End, new object[] { "Title", Function.GetNullString(txtTitle.Text), "CategoryId", Convert.ToInt32(Request["IdCategories"]) });
        dtProduct.Columns.Add("IsCheck");
               
        //مقدارگیری چک باکس 

        if (ViewState["Products"] != null && ViewState["Products"] != "" )
        {
            xmldoc.LoadXml(ViewState["Products"].ToString());
                                   
            for(int i = 0; i < dtProduct.Rows.Count; i++)
            {
                 XmlNode node = xmldoc.SelectSingleNode("root/Item/Id[text()='" + dtProduct.Rows[i]["Id"] + "']");

                 if (node != null)//اگر در لیست هست چک باکسش باید تیک داشته باشد
                   dtProduct.Rows[i]["IsCheck"] = "1";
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
        Bindgrid(false);
    }
    protected void grdProduct_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        UpdateViewState();
        grdProduct.PageIndex = e.NewPageIndex;
        Bindgrid();
    }        
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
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
                if ( ViewState["Products"] != null && ViewState["Products"] !="" )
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
        if (rblType.SelectedValue == "2")
            UpdateViewState();

        if ((ViewState["Products"] != null && ViewState["Products"] != "") || rblType.SelectedValue == "1")
        {
            DataRow Dr_Save = ProductOff.ProductOffDetailInsertRow(Function.GetInteger16Value(rblType.SelectedValue), Convert.ToInt32(Request.QueryString["offId"]), Function.GetIntegerValue(Session["Admin"]), Convert.ToInt32(Request.QueryString["IdCategories"]), ViewState["Products"]!=null?ViewState["Products"].ToString():null, new object[] { });
            if (Convert.ToBoolean(Dr_Save[0]))
            {
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit('{0}')", "ثبت رکورد با موفقیت انجام شد"), true);
            }
        }
        else
            lblMsg.Text = " موردی انتخاب نشده است";        
    }
    protected void rblType_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rblType.SelectedValue == "2")
            PnlProduct.Visible = true;
        else
            PnlProduct.Visible = false;
    }

}