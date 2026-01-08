using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_SenfProductAdd : System.Web.UI.Page
{
    private int? ProducerId
    {
        get
        {
            if (ViewState["ProducerId"] != null && ViewState["ProducerId"].ToString() != string.Empty)
                return Convert.ToInt32(ViewState["ProducerId"].ToString());
            else
                return null;
        }
        set { ViewState["ProducerId"] = value; }
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if(!IsPostBack)
        {
            PopulateNode(null, null);
            //DataTable dtCategory = Portal.Product.SelectAllWithCategories();
            //if (dtCategory.Rows.Count > 0)
            //{
            //    BindTree(0, dtCategory, null);
            //    tvCatPro.CollapseAll();
            //    tvCatPro.ExpandAll();
            //}
            if (Request["Id"] != null && Request["Id"].ToString() != string.Empty && Request["Id"].ToString() != "0")
            {
                DataTable dtRet = SenfProducerProduct.SelectAll(null, null, new object[] { "Id", Request["Id"] });
                if (dtRet != null && dtRet.Rows.Count > 0)
                {
                    ProducerId = Convert.ToInt32(dtRet.Rows[0]["ProducerId"].ToString());
                    lblProducerTitle.Text = dtRet.Rows[0]["ProducerTitle"].ToString();
                    lblManager.Text = dtRet.Rows[0]["Manager"].ToString();
                    txtMainDesc.Text = dtRet.Rows[0]["MainDesc"].ToString();
                    txtSecondDesc.Text = dtRet.Rows[0]["SecondDesc"].ToString();
                    txtLink.Text = dtRet.Rows[0]["ProductLink"].ToString();
                    for (int i = 0; i < tvCatPro.Nodes.Count; i++)
                        SelectNodeByValue(tvCatPro.Nodes[i], dtRet.Rows[0]["ProductId"].ToString() + "-1");
                    tvCatPro_SelectedNodeChanged(null, null);
                    rdbStatus.SelectedValue = dtRet.Rows[0]["Status"].ToString();
                    rdbPrice.SelectedValue = (Convert.ToInt32(dtRet.Rows[0]["PriceType"])).ToString();
                    rdbPrice_SelectedIndexChanged(null, null);
                    if (rdbPrice.SelectedItem.Value == "0")
                        txtPriceNum.Text = dtRet.Rows[0]["Price"].ToString().Replace("ریال", "").Replace("تومان", "");
                    else
                        txtPriceText.Text = dtRet.Rows[0]["Price"].ToString();
                }
            }
        }
    }
    protected void SelectNodeByValue(TreeNode Node, string ValueToSelect)
    {
        foreach (TreeNode n in Node.ChildNodes)
        {
            if (n.Value == ValueToSelect)
            {
                n.Select();
            }
            else
            {
                SelectNodeByValue(n, ValueToSelect);
            }
        }
    }
    private void BindTree(int? catId, DataTable subCategory, TreeNode parentNode)
    {
        var subCategoryResult = subCategory.Select("IdParent=" + catId);
        foreach (DataRow category in subCategoryResult)
        {
            TreeNode newNode = new TreeNode(category["Title"].ToString(), category["Id"].ToString() + "-" + category["IsProduct"].ToString());
            if (parentNode == null)
            {
                tvCatPro.Nodes.Add(newNode);
            }
            else
            {
                parentNode.ChildNodes.Add(newNode);
            }
            newNode.Collapse();
            if (catId.ToString() != category["Id"].ToString() && category["IsProduct"].ToString() == "0")
                BindTree(Convert.ToInt32(category["Id"].ToString()), subCategory, newNode);
        }
    }
    protected void PopulateNode(Object sender, TreeNodeEventArgs e)
    {
        tvCatPro.Nodes.Clear();
        System.Data.DataTable dtCategory = Portal.Product.SelectAllWithCategories(new object[] { "Title", txtSelecedProduct.Text });
        if (dtCategory.Rows.Count > 0)
        {
            BindTree(0, dtCategory, null);
            tvCatPro.CollapseAll();
            tvCatPro.ExpandAll();
        }
    }
    protected void btnHidden_Click(object sender, EventArgs e)
    {
        PopulateNode(null, null);
        ScriptManager.RegisterStartupScript(this, this.GetType(), "showPop", "function pageLoad(){$find('ProdPopBehave').showPopup();}", true);
        ScriptManager.RegisterStartupScript(Page, typeof(Page), "bbb", "showProductPopup()", true);
    }
    protected void rdbPrice_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtPriceText.Text = txtPriceNum.Text = string.Empty;
        if (rdbPrice.SelectedItem.Value == "0")
        {
            txtPriceNum.Enabled = true;
            txtPriceText.Enabled = false;
        }
        else if (rdbPrice.SelectedItem.Value == "1")
        {
            txtPriceNum.Enabled = false;
            txtPriceText.Enabled = true;
        }
    }
    protected void tvCatPro_SelectedNodeChanged(object sender, EventArgs e)
    {
        if (tvCatPro.SelectedNode.Value.Split('-')[1].ToString() == "1")
        {
            lblError.Visible = false;
            txtSelecedProduct.Text = tvCatPro.SelectedNode.Text;
            hfPId.Value = tvCatPro.SelectedNode.Value.Split('-')[0];
        }
        else
        {
            txtSelecedProduct.Text = string.Empty;
            hfPId.Value = null;
            lblError.Visible = true;
        }
    }
    protected void btnOk_Click(object sender, EventArgs e)
    {
        if ((rdbPrice.SelectedItem.Value == "0" && txtPriceNum.Text.Replace(",", "") == string.Empty) || (rdbPrice.SelectedItem.Value == "1" && txtPriceText.Text == string.Empty))
        {
            lblError.Text = "قیمت محصول را وارد نمایید ";
            lblError.Visible = true;
        }
        else
        {
            DataRow drRet = SenfProducerProduct.Save(Convert.ToInt32(ProducerId), Convert.ToInt32(hfPId.Value), txtMainDesc.Text, txtSecondDesc.Text, txtLink.Text,
               Convert.ToBoolean(Convert.ToInt32(rdbPrice.SelectedItem.Value)), rdbPrice.SelectedItem.Value == "0" ? txtPriceNum.Text.Replace(",", "") : txtPriceText.Text,
               new object[] { "Id", Request["Id"], "Status", rdbStatus.SelectedItem.Value });
            if (drRet != null)
            {
                if (Convert.ToBoolean(drRet["Valid"]))
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
                else
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
        }
    }
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
    }
}