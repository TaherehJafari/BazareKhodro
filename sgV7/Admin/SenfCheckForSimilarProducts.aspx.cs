using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;

public partial class Admin_SenfCheckForSimilarProducts : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            PopulateNode(null, null);
        }
        if(divSearch.Visible && hfCatId.Value != string.Empty)
        {
            int Id = Convert.ToInt32(hfCatId.Value);
            DataTable dtSreachProperty = Portal.ProductDetail.SelectProductDetailShowSearch(Id, 1);
            if (dtSreachProperty.Rows.Count > 0)
            {
                repProductDetail.DataSource = dtSreachProperty;
                repProductDetail.DataBind();
                plcSearch.Visible = true;
            }
            else
            {
                plcSearch.Visible = false;
            }
        }
    }
    protected void rptSimillar_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            DataTable dtSimilar = ViewState["dtSimilar"] as DataTable;
            HiddenField hfFId = e.Item.FindControl("hfFetchId") as HiddenField;
            DataTable dtProducts = dtSimilar.Clone();
            foreach(DataRow dr in dtSimilar.Rows)
            {
                if (dr["FetchedId"].ToString() == hfFId.Value)
                    dtProducts.Rows.Add(dr.ItemArray);
            }
            GridView grdSiProducts = e.Item.FindControl("grdSiProducts") as GridView;
            grdSiProducts.DataSource = dtProducts;
            grdSiProducts.DataBind();
        }
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        string strQuery = string.Empty;
        strQuery = @"INSERT INTO [snf].[ProducerProduct] ([ProducerId],[ProductId],[MainDesc],[SecondDesc],[ProductLink],[Status],[CreateDate],[UpdateDate],[PriceType],[Price])
SELECT R.ProducerId,@XProductId, ";
        if (txtMainDesc.Text.Trim() != string.Empty)
        {
            string mainDesc = "(";
            string[] strSplit = txtMainDesc.Text.Split('+');
            foreach (string str in strSplit)
            {
                if (str.Trim().ToLower().StartsWith("e"))
                {
                    mainDesc += "(SELECT TOP 1 [ExtValue] FROM [snf].[FetchExteraInfo] WHERE [FetchId] = F.Id AND [ExtFieldId] = " + str.Trim().ToLower().Replace("e", "") + ")+";
                }
                else if (str.Trim().ToLower().StartsWith("d"))
                {
                    mainDesc += "(SELECT TOP 1 [DyValue] FROM [snf].[FetchDynamicInfo] WHERE [FetchId] = F.Id AND [DyFieldId] = " + str.Trim().ToLower().Replace("d", "") + ")+";
                }
                else if (str.Trim().ToLower().StartsWith("\"") || str.Trim().ToLower().StartsWith("'"))
                {
                    mainDesc += "N$ " + str.Trim().Replace("\"", "").Replace("'", "") + " $+";
                }
                else
                {
                    mainDesc += "F." + str + "+";
                }
            }
            mainDesc = mainDesc.Remove(mainDesc.Length - 1, 1) + "),";
            strQuery += mainDesc;
        }
        else
            strQuery += "F.Title,";

        if (txtSecondDesc.Text.Trim() != string.Empty)
        {
            string secondDesc = "(";
            string[] strSplit = txtSecondDesc.Text.Split('+');
            foreach (string str in strSplit)
            {
                if (str.Trim().ToLower().StartsWith("e"))
                {
                    secondDesc += "(SELECT TOP 1 [ExtValue] FROM [snf].[FetchExteraInfo] WHERE [FetchId] = F.Id AND [ExtFieldId] = " + str.Trim().ToLower().Replace("e", "") + ")+";
                }
                else if (str.Trim().ToLower().StartsWith("d"))
                {
                    secondDesc += "(SELECT TOP 1 [DyValue] FROM [snf].[FetchDynamicInfo] WHERE [FetchId] = F.Id AND [DyFieldId] = " + str.Trim().ToLower().Replace("d", "") + ")+";
                }
                else if (str.Trim().ToLower().StartsWith("\"") || str.Trim().ToLower().StartsWith("'"))
                {
                    secondDesc += "N$ " + str.Trim().Replace("\"", "").Replace("'", "") + " $+";
                }
                else
                {
                    secondDesc += "F." + str + "+";
                }
            }
            secondDesc = secondDesc.Remove(secondDesc.Length - 1, 1) + "),";
            strQuery += secondDesc;
        }
        else
            strQuery += "NULL,";

        if (txtLink.Text.Trim() != string.Empty)
            strQuery += "(SELECT TOP 1 [ExtValue] FROM [snf].[FetchExteraInfo] WHERE [FetchId] = F.Id AND [ExtFieldId] = " + txtLink.Text.Trim().ToLower().Replace("e", "") + "),";
        else
            strQuery += "F.Url,";

        strQuery += "1,GETDATE(),GETDATE()," + rdbPrice.SelectedItem.Value + ",";
        if (rdbPrice.SelectedItem.Value == "0")
            strQuery += "(CASE WHEN ISNULL(F.Price,$$) = $$ THEN N$ " + txtPrice.Text + " $ ELSE CAST([dbo].[GetNormalNumber](REPLACE(REPLACE(REPLACE(F.[Price],$,$,$$),N$تومان$,$$),$&nbsp;$,$$)) AS BIGINT) END)";
        else
            strQuery += txtPrice.Text;

        strQuery += @"
FROM [snf].[FetchInfo] F
INNER JOIN [snf].[ResourceInfo] R ON F.ResourceId = R.Id
WHERE F.Id = @XFetchId";
        Session["FetchedIdsForInsert"] = "," + Session["FetchedIdsForInsert"] + ",";
        try
        {
            foreach (RepeaterItem rptItem in rptSimillar.Items)
            {
                CheckBox chkFetch = rptItem.FindControl("chkFTitle") as CheckBox;
                if (chkFetch.Checked)
                {
                    HiddenField hfId = rptItem.FindControl("hfFetchId") as HiddenField;
                    GridView grdSiProducts = rptItem.FindControl("grdSiProducts") as GridView;
                    for (int i = 0; i < grdSiProducts.Rows.Count; i++)
                    {
                        CheckBox ch = (CheckBox)grdSiProducts.Rows[i].FindControl("chbSelect");
                        if (ch.Checked)
                        {
                            SenfFetchInfo.InsertToProducerProduct(Convert.ToInt32(grdSiProducts.DataKeys[i].Values[0]), Convert.ToInt32(hfId.Value), strQuery);
                            Session["FetchedIdsForInsert"] = Session["FetchedIdsForInsert"].ToString().Replace("," + hfId.Value + ",", ",");
                        }
                    }
                }
            }
            Session["FetchedIdsForInsert"] = Session["FetchedIdsForInsert"].ToString().Remove(0, 1);
            if (Session["FetchedIdsForInsert"].ToString().Remove(0, (Session["FetchedIdsForInsert"].ToString().Length - 1)) == ",")
                Session["FetchedIdsForInsert"] = Session["FetchedIdsForInsert"].ToString().Remove((Session["FetchedIdsForInsert"].ToString().Length - 1), 1);


            ScriptManager.RegisterStartupScript(Page, typeof(Page), "OMByAlert", string.Format("OpenMenuByAlert('{0}','{1}')", Request["Id"].ToString(), "SenfInsertFetchedRows.aspx"), true);
        }
        catch(Exception ex)
        { }
    }
    protected void tvCatPro_SelectedNodeChanged(object sender, EventArgs e)
    {
        //if (tvCatPro.SelectedNode.Value.Split('-')[1].ToString() == "1")
        //{
       
        txtSelecedProduct.Text = tvCatPro.SelectedNode.Text;
        hfCatId.Value = tvCatPro.SelectedNode.Value.Split('-')[0];
        int Id = Convert.ToInt32(hfCatId.Value);

        #region بایند مشخصات یک دسته بندی محصول
        DataTable dtSreachProperty = Portal.ProductDetail.SelectProductDetailShowSearch(Id, 1);
        if (dtSreachProperty.Rows.Count > 0)
        {
            repProductDetail.DataSource = dtSreachProperty;
            repProductDetail.DataBind();
            plcSearch.Visible = true;
        }
        else
        {
            plcSearch.Visible = false;
        }
        #endregion
        //}
        //else
        //{
        //    txtSelecedProduct.Text = string.Empty;
        //    hfCatId.Value = null;
        //}
    }
    protected void PopulateNode(Object sender, TreeNodeEventArgs e)
    {
        tvCatPro.Nodes.Clear();
        System.Data.DataTable dtCategory = Portal.Category.SelectAll(null, null, new object[] { "Title", txtSelecedProduct.Text });
        if (dtCategory.Rows.Count > 0)
        {
            BindTree(0, dtCategory, null);
            tvCatPro.CollapseAll();
            tvCatPro.ExpandAll();
        }
    }
    private void BindTree(int? catId, DataTable subCategory, TreeNode parentNode)
    {
        var subCategoryResult = subCategory.Select("IdParent=" + catId);
        foreach (DataRow category in subCategoryResult)
        {
            TreeNode newNode = new TreeNode(category["Title"].ToString(), category["Id"].ToString());// + "-" + category["IsProduct"].ToString());
            if (parentNode == null)
            {
                tvCatPro.Nodes.Add(newNode);
            }
            else
            {
                parentNode.ChildNodes.Add(newNode);
            }
            newNode.Collapse();
            if (catId.ToString() != category["Id"].ToString())// && category["IsProduct"].ToString() == "0")
                BindTree(Convert.ToInt32(category["Id"].ToString()), subCategory, newNode);
        }
    }
    protected void btnHidden_Click(object sender, EventArgs e)
    {
        PopulateNode(null, null);
        ScriptManager.RegisterStartupScript(this, this.GetType(), "showPop", "function pageLoad(){$find('ProdPopBehave').showPopup();}", true);
        ScriptManager.RegisterStartupScript(Page, typeof(Page), "bbb", "showProductPopup()", true);
    }
    protected void btnCheckSimillar_Click(object sender, EventArgs e)
    {
        string xmlValue = "";
        int count = 0;
        foreach (RepeaterItem ri in repProductDetail.Items)
        {
            HiddenField hfAttribute = (HiddenField)ri.FindControl("hfAttribute");
            HiddenField hfType = (HiddenField)ri.FindControl("hfType");

            Label lblTitle = (Label)ri.FindControl("lblTitle");

            if (hfType.Value == "5")
            {
                DropDownList drpValueList = (DropDownList)ri.FindControl(hfAttribute.Value);
                if (drpValueList.SelectedValue != "")
                {
                    xmlValue += "<it><Id>" + drpValueList.SelectedValue + "</Id></it>";
                    count++;
                }
            }

            if (hfType.Value == "3")
            {
                CheckBoxList chValueList = (CheckBoxList)ri.FindControl(hfAttribute.Value);

                bool flag = false;
                for (int j = 0; j < chValueList.Items.Count; j++)
                {
                    if (chValueList.Items[j].Selected == true)
                    {
                        xmlValue += "<it><Id>" + chValueList.Items[j].Value + "</Id></it>";
                        if (!flag)
                        {
                            count++;
                            flag = true;
                        }
                    }
                }
            }
            if (hfType.Value == "2")
            {
                CheckBox chValueList = (CheckBox)ri.FindControl(hfAttribute.Value);
                if (chValueList.Checked)
                {
                    xmlValue += "<it><Pd>" + hfAttribute.Value + "</Pd></it>";
                    count++;
                }
            }
        }
        if(xmlValue != string.Empty)
            xmlValue = "<root>" + xmlValue + "</root>";

        divSearch.Visible = false;
        divResualt.Visible = true;
        DataTable dtSimilar = SenfFetchInfo.GetSimilarProducts(Session["FetchedIdsForInsert"].ToString(), Function.GetIntegerValue(txtPercentage.Text), new object[] { "CategoryId", hfCatId.Value, "SearchProperty", xmlValue, "OmittedList", txtOmit.Text });
        if (dtSimilar != null && dtSimilar.Rows.Count > 0)
        {
            ViewState["dtSimilar"] = dtSimilar;
            var dtFetches = dtSimilar.AsEnumerable().Select(row => new
            {
                FetchedId = row.Field<int>("FetchedId"),
                FetchedTitle = row.Field<string>("FetchedTitle"),
                SelectedURL = row.Field<string>("SelectedURL")
            }).Distinct();
            rptSimillar.DataSource = dtFetches;
            rptSimillar.DataBind();
        }
    }

    protected void btnInsertAll_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenMenu('{0}','{1}')", Request["Id"].ToString(), "SenfInsertFetchedRows.aspx"), true);
    }

    protected void repProductDetail_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            if (Convert.ToInt32(((System.Data.DataRowView)(e.Item.DataItem)).Row["Type"].ToString()) == 3)
            {
                CheckBoxList chValueList = (CheckBoxList)e.Item.FindControl("chbl");
                DataTable dt = Portal.ProductDetail.DetailValues_SelectedList(Convert.ToInt32(((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"].ToString()));
                chValueList.DataSource = dt;
                chValueList.DataTextField = "ValueName";
                chValueList.DataValueField = "Id";
                chValueList.DataBind();
                chValueList.ID = (((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"].ToString());
                if (Convert.ToBoolean(((System.Data.DataRowView)(e.Item.DataItem)).Row["Dependece"].ToString()) == true)
                {
                    chValueList.AutoPostBack = true;
                    chValueList.SelectedIndexChanged += chboxValueList_SelectedIndexChanged;
                }
                chValueList.Visible = true;

                if (Request["Search"] != null)
                {
                    if (Request["Search"] != "")
                    {
                        foreach (ListItem item in chValueList.Items)
                        {
                            var node = (from i in Request["Search"].Split('/') where i.Split('_')[1].ToString() == item.Value select new { i });
                            //  Request["Search"].Split('/').Select(i => i).Where(i => i.Split('_')[0].ToString() == item.Value);
                            if (node.Count() > 0)//اگر در لیست هست چک باکسش باید تیک داشته باشد
                                item.Selected = true;
                        }
                    }
                }
            }
            if (Convert.ToInt32(((System.Data.DataRowView)(e.Item.DataItem)).Row["Type"].ToString()) == 5)
            {
                DropDownList drpValueList = (DropDownList)e.Item.FindControl("drp");
                DataTable dt = null;

                if (ViewState["Search"] != null)
                {
                    if (Convert.ToBoolean(((System.Data.DataRowView)(e.Item.DataItem)).Row["IsDependence"].ToString()) == true)
                    {
                        dt = Portal.ProductDetail.DetailValues_Dependence(ViewState["Search"].ToString(), Convert.ToInt32((((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"].ToString())));
                        drpValueList.Items.Clear();
                        drpValueList.DataSource = dt;
                        drpValueList.DataTextField = "ValueName";
                        drpValueList.DataValueField = "Id";
                        drpValueList.DataBind();
                    }
                }

                if (dt == null || dt.Rows.Count == 0)
                {
                    dt = Portal.ProductDetail.DetailValues_SelectedList(Convert.ToInt32(((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"].ToString()));
                    drpValueList.DataSource = dt;
                    drpValueList.DataTextField = "ValueName";
                    drpValueList.DataValueField = "Id";
                    drpValueList.DataBind();
                }

                drpValueList.ID = (((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"].ToString());
                if (Convert.ToBoolean(((System.Data.DataRowView)(e.Item.DataItem)).Row["Dependece"].ToString()) == true)
                {
                    drpValueList.SelectedIndexChanged += drpValueList_SelectedIndexChanged;
                    drpValueList.AutoPostBack = true;
                }
                drpValueList.Visible = true;
                drpValueList.ID = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"].ToString();
                drpValueList.Items.Insert(0, new ListItem(Resources.Resource.Select, ""));
                if (Request["Search"] != null)
                {
                    if (Request["Search"] != "")
                    {
                        foreach (ListItem item in drpValueList.Items)
                        {
                            var node = (from i in Request["Search"].Split('/') where i.Split('_')[1].ToString() == item.Value select new { i });

                            //  Request["Search"].Split('/').Select(i => i).Where(i => i.Split('_')[0].ToString() == item.Value);
                            if (node.Count() > 0)//اگر در لیست هست چک باکسش باید تیک داشته باشد
                            {
                                item.Selected = true;
                                break;
                            }
                        }
                    }
                }
            }
            if (Convert.ToInt32(((System.Data.DataRowView)(e.Item.DataItem)).Row["Type"].ToString()) == 2)
            {
                CheckBox chbOneValue = (CheckBox)e.Item.FindControl("chb");

                chbOneValue.ID = (((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"].ToString());
                chbOneValue.Visible = true;

                if (Request["SearchProduct"] != null)
                {
                    if (Request["Search"] != "")
                    {
                        var node = (from i in Request["SearchProduct"].Split('/') where i.Split('_')[1].ToString() == ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"].ToString() select new { i });

                        if (node.Count() > 0 != null)//اگر در لیست هست چک باکسش باید تیک داشته باشد
                            chbOneValue.Checked = true;
                    }
                }
            }
        }
    }
    protected void bindDependence(int hfAttribute, string SelectedValue)
    {
        DataTable dtDependence = Portal.ProductDetail.ProductDetail_SelectDependence(hfAttribute);
        foreach (RepeaterItem item in repProductDetail.Items)
        {
            if (item.ItemType == ListItemType.AlternatingItem || item.ItemType == ListItemType.Item)
            {
                foreach (DataRow dr in dtDependence.Rows)
                {
                    Control cl = (Control)item.FindControl(dr["Id"].ToString());
                    if (cl != null)
                    {
                        if (cl.GetType() == typeof(DropDownList))
                        {
                            DropDownList drpValueList = (DropDownList)cl;
                            string select = drpValueList.SelectedValue;

                            DataTable dt = Portal.ProductDetail.DetailValues_Dependence(SelectedValue, Convert.ToInt32(dr["Id"].ToString()));
                            drpValueList.Items.Clear();
                            drpValueList.DataSource = dt;
                            drpValueList.DataTextField = "ValueName";
                            drpValueList.DataValueField = "Id";
                            drpValueList.DataBind();
                            drpValueList.Visible = true;

                            drpValueList.Items.Insert(0, new ListItem(Resources.Resource.Select, ""));

                            if (select != "")
                            {
                                DataRow[] drs = dt.Select("Id=" + select);
                                if (drs.Length > 0)
                                    drpValueList.SelectedValue = select;
                            }
                        }

                        if (cl.GetType() == typeof(CheckBoxList))
                        {
                            CheckBoxList chValueList = (CheckBoxList)cl;
                            DataTable dt = Portal.ProductDetail.DetailValues_Dependence(SelectedValue, Convert.ToInt32(dr["Id"].ToString()));
                            chValueList.DataSource = dt;
                            chValueList.DataTextField = "ValueName";
                            chValueList.DataValueField = "Id";
                            chValueList.DataBind();
                            chValueList.Visible = true;
                        }
                    }
                }
            }
        }
    }
    protected void drpValueList_SelectedIndexChanged(object sender, EventArgs e)
    {
        DropDownList control = (DropDownList)sender;

        if (control.SelectedValue != "")
        {
            string st = "<root><it><Id>" + control.SelectedValue + "</Id></it></root>";
            bindDependence(Convert.ToInt32(control.ID), st);
        }
    }
    protected void chboxValueList_SelectedIndexChanged(object sender, EventArgs e)
    {
        CheckBoxList control = (CheckBoxList)sender;

        string st = "<root>";
        foreach (ListItem i in control.Items)
            if (i.Selected)
                st += "<it><Id>" + i.Value + "</Id></it>";

        st += "</root>";
        bindDependence(Convert.ToInt32(control.ID), st);
    }
}