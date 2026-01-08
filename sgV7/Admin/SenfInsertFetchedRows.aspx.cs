using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.IO;
using System.Web.Services;

public partial class Admin_SenfInsertFetchedRows : System.Web.UI.Page
{
    public void ChecKUser()
    {
        if (Session["Admin"] == null)
            Response.Redirect("Login.aspx", true);
    }
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ChecKUser();
    }
    private int index
    {
        get
        {
            if (ViewState["index"] != null && ViewState["index"].ToString() != string.Empty)
                return Convert.ToInt32(ViewState["index"].ToString());
            else
                return 0;
        }
        set { ViewState["index"] = value; }
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string[] strId = Session["FetchedIdsForInsert"].ToString().Split(',');
            lblCntDesc.Text = "تعداد " + strId.Length + " ردیف جهت ثبت در لیست محصولات انتخاب شده است";

            #region Position
            DataTable dtPosition = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "ProductDetail" });
            for (int i = dtPosition.Rows.Count - 1; i >= 0; i--)
            {
                DataRow dr = dtPosition.Rows[i];
                if (Convert.ToInt32(dr["value"]) > 3)
                    dr.Delete();
            }
            dtPosition.AcceptChanges();
            ViewState["dtPosition"] = dtPosition;
            #endregion Position

            PopulateCategoryNode(null, null);
            DataSet dsFetch = SenfFetchInfo.SelectById(Convert.ToInt32(strId[0].ToString()));
            if (dsFetch != null && dsFetch.Tables.Count > 0)
            {
                lblTitle.Text = dsFetch.Tables[0].Rows[0]["Title"].ToString();
                lblPrice.Text = dsFetch.Tables[0].Rows[0]["Price"].ToString();
                lblHasProduct.Text = dsFetch.Tables[0].Rows[0]["HasProduct"].ToString();

                if (dsFetch.Tables[0].Rows[0]["PictureName"].ToString() != string.Empty && dsFetch.Tables[0].Rows[0]["PathImage"].ToString() != string.Empty)
                {
                    try
                    {
                        string filePath = dsFetch.Tables[0].Rows[0]["PathImage"].ToString();
                        string filename = dsFetch.Tables[0].Rows[0]["PictureName"].ToString();
                        string contenttype = "image/" + Path.GetExtension(dsFetch.Tables[0].Rows[0]["PictureName"].ToString()).Replace(".", "");

                        WebClient wc = new WebClient();
                        wc.DownloadFile(filePath + "\\" + filename, Server.MapPath("~/Upload/") + filename);
                        wc.Dispose();

                        Image1.ImageUrl = "../Upload/" + dsFetch.Tables[0].Rows[0]["PictureName"].ToString();
                    }
                    catch (Exception ex) { }
                }
                DataTable dtExteraByList = SenfResourceExteraFields.SelectByListId(Session["FetchedIdsForInsert"].ToString());
                if (dtExteraByList != null && dtExteraByList.Rows.Count > 0)
                {
                    rptSetExtera.DataSource = dtExteraByList;
                    rptSetExtera.DataBind();

                    rptExt.DataSource = dtExteraByList;
                    rptExt.DataBind();
                }

                DataTable dtDynamicByList = SenfResDynamicFields.SelectByListId(Session["FetchedIdsForInsert"].ToString());
                if (dtDynamicByList != null && dtDynamicByList.Rows.Count > 0)
                {
                    rptSetDynamic.DataSource = dtDynamicByList;
                    rptSetDynamic.DataBind();

                    rptDyFields.DataSource = dtDynamicByList;
                    rptDyFields.DataBind();
                }
            }
        }
        else
        {
            DataTable dtParents = (DataTable)ViewState["dtParents"];
            tvCategory_SelectedNodeChanged(null, null);
            lblCatError.Visible = false;
            foreach (RepeaterItem rptItem in rptSetDynamic.Items)
            {
                if (ViewState["dtParents"] != null)
                {
                    RadioButtonList rdbDetailParentsD = rptItem.FindControl("rdbDetailParentsD") as RadioButtonList;
                    rdbDetailParentsD.DataSource = dtParents;
                    rdbDetailParentsD.DataBind();
                    HiddenField hfrdbD = rptItem.FindControl("hfrdbD") as HiddenField;
                    try
                    {
                        rdbDetailParentsD.SelectedValue = hfrdbD.Value;
                    }
                    catch (Exception ex) { }
                }
                DropDownList drp = rptItem.FindControl("drpDataType") as DropDownList;
                Panel pnlValuesDyMulti = rptItem.FindControl("pnlValuesDyMulti") as Panel;
                Panel pnlValuesDyOne = rptItem.FindControl("pnlValuesDyOne") as Panel;
                if (drp.SelectedItem.Value != "1")
                {
                    HiddenField hfConcated = rptItem.FindControl("hfConcated") as HiddenField;
                    for (int i = 0; i < pnlValuesDyMulti.Controls.Count; i++)
                    {
                        if (pnlValuesDyMulti.Controls[i].ID != hfConcated.ID)
                        {
                            pnlValuesDyMulti.Controls.RemoveAt(i);
                        }
                    }
                    for (int i = 0; i < pnlValuesDyOne.Controls.Count; i++)
                        pnlValuesDyOne.Controls.RemoveAt(i);

                    string[] stringSeparators = new string[] { "\n" };
                    string[] strCSplited = hfConcated.Value.ToString().Split(stringSeparators, StringSplitOptions.None);
                    Array.Sort(strCSplited, StringComparer.InvariantCulture);
                    int j = 0;
                    if (drp.SelectedItem.Value == "3")
                    {
                        HtmlGenericControl dvCheks = new HtmlGenericControl("dvCheks");
                        CheckBox chkAll = new CheckBox();
                        chkAll.ID = "chkCheckAll";
                        chkAll.EnableViewState = true;
                        chkAll.Text = "انتخاب همه";
                        chkAll.Attributes.Add("onchange", "CheckAllEx(this)");
                        dvCheks.Controls.Add(chkAll);
                        dvCheks.Controls.Add(new Literal() { Text = "<br />" });
                        foreach (string str in strCSplited)
                        {
                            CheckBox chk = new CheckBox();
                            chk.Attributes.Add("indxVal", j.ToString());
                            chk.ID = "C_" + drp.SelectedItem.Value + "_" + j;
                            chk.Text = str.Split(':')[0];
                            dvCheks.Controls.Add(chk);
                            TextBox txtValue = new TextBox();
                            txtValue.ID = "txtDVal" + j;
                            txtValue.Attributes.Add("placeholder", "کد زیرگروه را وارد کنید");
                            txtValue.Attributes.Add("onblur", "ShowDependence(this);");
                            txtValue.Attributes.Add("txtIndx", rptItem.ItemIndex.ToString());
                            dvCheks.Controls.Add(txtValue);
                            HiddenField hfDependenceValues = new HiddenField();
                            hfDependenceValues.ID = "hf_depInfo" + j;
                            dvCheks.Controls.Add(hfDependenceValues);
                            dvCheks.Controls.Add(new Literal() { Text = "<br />" });
                            if (!string.IsNullOrEmpty(str) && !string.IsNullOrEmpty(str.Split(':')[1]) && str.Split(':')[1] != "0")
                            {
                                txtValue.Text = str.Split(':')[1];
                                chk.Checked = true;
                            }

                            j++;
                        }
                        pnlValuesDyMulti.Controls.Add(dvCheks);
                        pnlValuesDyMulti.Visible = true;
                        pnlValuesDyOne.Visible = false;
                    }
                    else
                    {
                        HtmlGenericControl dvChek2 = new HtmlGenericControl("dvCheks");
                        foreach (string str in strCSplited)
                        {
                            CheckBox chk = new CheckBox();
                            chk.Attributes.Add("indxVal", j.ToString());
                            chk.ID = "C" + drp.SelectedItem.Value + "_" + j;
                            chk.Text = str.Split(':')[0];
                            dvChek2.Controls.Add(chk);
                            dvChek2.Controls.Add(new Literal() { Text = " معادل => " });
                            RadioButtonList rdbL = new RadioButtonList();
                            rdbL.Attributes.Add("indVal", j.ToString());
                            rdbL.ID = "rdYesNo_" + j;
                            rdbL.RepeatDirection = RepeatDirection.Horizontal;
                            rdbL.Items.Add(new ListItem("بله", "1"));
                            rdbL.Items.Add(new ListItem("خیر", "0"));
                            dvChek2.Controls.Add(rdbL);

                            j++;
                        }
                        pnlValuesDyOne.Controls.Add(dvChek2);
                        pnlValuesDyOne.Visible = true;
                        pnlValuesDyMulti.Visible = false;
                    }
                }
                else
                {
                    pnlValuesDyMulti.Visible = false;
                    pnlValuesDyOne.Visible = false;
                }
            }
            foreach (RepeaterItem rptEItem in rptSetExtera.Items)
            {
                if (ViewState["dtParents"] != null)
                {
                    try
                    {
                        RadioButtonList rdbDetailParents = rptEItem.FindControl("rdbDetailParents") as RadioButtonList;
                        rdbDetailParents.DataSource = dtParents;
                        rdbDetailParents.DataBind();
                        HiddenField hfrdb = rptEItem.FindControl("hfrdb") as HiddenField;
                        rdbDetailParents.SelectedValue = hfrdb.Value;
                    }
                    catch (Exception ex) { }
                }
                HiddenField hfFieldType = rptEItem.FindControl("hfFieldType") as HiddenField;
                if (hfFieldType.Value != "1")
                {
                    Panel pnlValuesEx = rptEItem.FindControl("pnlValuesEx") as Panel;
                    HiddenField hfExConcated = rptEItem.FindControl("hfExConcated") as HiddenField;
                    for (int i = 0; i < pnlValuesEx.Controls.Count; i++)
                    {
                        if (pnlValuesEx.Controls[i].ID != hfExConcated.ID)
                        {
                            pnlValuesEx.Controls.RemoveAt(i);
                        }
                    }
                    string[] stringSeparators = new string[] { "\n" };

                    string[] strCSplited = hfExConcated.Value.ToString().Split(stringSeparators, StringSplitOptions.None);
                    HtmlGenericControl dvCheks = new HtmlGenericControl("dvCheks");
                    int j = 0;
                    CheckBox chkAll = new CheckBox();
                    chkAll.ID = "chkAllExtera";
                    chkAll.EnableViewState = true;
                    chkAll.Text = "انتخاب همه";
                    chkAll.Attributes.Add("onchange", "CheckAllEx(this)");
                    dvCheks.Controls.Add(chkAll);
                    dvCheks.Controls.Add(new Literal() { Text = "<br />" });
                    foreach (string str in strCSplited)
                    {
                        CheckBox chk = new CheckBox();
                        chk.ID = "chkE_" + j;
                        chk.Text = str.Split(':')[0];
                        chk.Attributes.Add("indxVal", j.ToString());
                        dvCheks.Controls.Add(chk);
                        if (hfFieldType.Value == "2")
                        {
                            RadioButtonList rdbL = new RadioButtonList();
                            rdbL.Attributes.Add("indVal", j.ToString());
                            rdbL.ID = "rdExYesNo_" + j;
                            rdbL.RepeatDirection = RepeatDirection.Horizontal;
                            rdbL.Items.Add(new ListItem("بله", "1"));
                            rdbL.Items.Add(new ListItem("خیر", "0"));
                            dvCheks.Controls.Add(rdbL);
                        }
                        if (hfFieldType.Value == "3")
                        {
                            TextBox txtValue = new TextBox();
                            txtValue.ID = "txtEVal" + j;
                            txtValue.Attributes.Add("placeholder", "کد زیرگروه را وارد کنید");
                            txtValue.Attributes.Add("onblur", "ShowDependence(this);");
                            txtValue.Attributes.Add("txtIndx", rptEItem.ItemIndex.ToString());
                            dvCheks.Controls.Add(txtValue);
                            HiddenField hfDependenceValues = new HiddenField();
                            hfDependenceValues.ID = "hf_depInfo" + j;
                            dvCheks.Controls.Add(hfDependenceValues);
                            dvCheks.Controls.Add(new Literal() { Text = "<br />" });
                            if (!string.IsNullOrEmpty(str) && !string.IsNullOrEmpty(str.Split(':')[1]) && str.Split(':')[1] != "0")
                            {
                                txtValue.Text = str.Split(':')[1];
                                chk.Checked = true;
                            }
                        }
                        j++;
                    }
                    pnlValuesEx.Controls.Add(dvCheks);
                    pnlValuesEx.Visible = true;
                }
            }
        }
    }
    protected void tvCategory_SelectedNodeChanged(object sender, EventArgs e)
    {
        index = 0;
        if (tvCategory.SelectedNode != null && tvCategory.SelectedNode.Value.Split('-')[1].ToString() == "0")
        {
            lblCatError.Visible = false;
            txtSelecedCategory.Text = tvCategory.SelectedNode.Text;
            hfCatId.Text = tvCategory.SelectedNode.Value.Split('-')[0];
            DataTable dt = ProductDetail.SelectProductDetailParentResult(Convert.ToInt32(hfCatId.Text));
            rpParent.DataSource = dt;
            rpParent.DataBind();
            ViewState["dtParents"] = dt;

            if (sender != null && e != null)
            {
                foreach (RepeaterItem rpItem in rptSetExtera.Items)
                {
                    RadioButtonList rdbDetailParents = rpItem.FindControl("rdbDetailParents") as RadioButtonList;
                    rdbDetailParents.SelectedValue = null;
                    rdbDetailParents.DataSource = dt;
                    rdbDetailParents.DataBind();
                    HiddenField hfrdb = rpItem.FindControl("hfrdb") as HiddenField;
                    hfrdb.Value = null;
                }

                foreach (RepeaterItem rpItem in rptSetDynamic.Items)
                {
                    RadioButtonList rdbDetailParentsD = rpItem.FindControl("rdbDetailParentsD") as RadioButtonList;
                    rdbDetailParentsD.SelectedValue = null;
                    rdbDetailParentsD.DataSource = dt;
                    rdbDetailParentsD.DataBind();
                    HiddenField hfrdbD = rpItem.FindControl("hfrdbD") as HiddenField;
                    hfrdbD.Value = null;
                }
            }
        }
        else
        {
            txtSelecedCategory.Text = string.Empty;
            hfCatId.Text = null;
            lblCatError.Visible = true;
        }
    }
    protected void btnLoadCatHidden_Click(object sender, EventArgs e)
    {
        PopulateCategoryNode(null, null);
        ScriptManager.RegisterStartupScript(this, this.GetType(), "showPopup", "function pageLoad(){$find('catPopBehave').showPopup();}", true);
        ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", "showThePopup()", true);
    }
    protected void PopulateCategoryNode(Object sender, TreeNodeEventArgs e)
    {
        tvCategory.Nodes.Clear();
        System.Data.DataTable dtCategory = Portal.Product.SelectAllWithCategories(new object[] { "Title", txtSelecedCategory.Text, "OnlyCategory", true });
        if (dtCategory.Rows.Count > 0)
        {
            BindCategoryTree(0, dtCategory, null);
            tvCategory.CollapseAll();
            tvCategory.ExpandAll();
        }
    }
    private void BindCategoryTree(int? catId, DataTable subCategory, TreeNode parentNode)
    {
        var subCategoryResult = subCategory.Select("IdParent=" + catId);
        foreach (DataRow category in subCategoryResult)
        {
            TreeNode newNode = new TreeNode(category["Title"].ToString(), category["Id"].ToString() + "-" + category["HasChild"].ToString());
            if (parentNode == null)
            {
                tvCategory.Nodes.Add(newNode);
            }
            else
            {
                parentNode.ChildNodes.Add(newNode);
            }
            newNode.Collapse();
            BindCategoryTree(Convert.ToInt32(category["Id"].ToString()), subCategory, newNode);
        }
    }
    protected void rpChild_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            HtmlGenericControl dvMain = (HtmlGenericControl)e.Item.FindControl("dvMain");
            PlaceHolder plc = (PlaceHolder)e.Item.FindControl("plcType");
            if (Convert.ToBoolean(DataBinder.Eval(e.Item.DataItem, "IsShow")))
            {
                switch (Convert.ToInt16(DataBinder.Eval(e.Item.DataItem, "Type")))
                {
                    case 1:
                        //textbox
                        break;
                    case 2:
                        //checkbox
                        break;
                    case 3:
                    case 5:
                        DataTable dt = ProductDetail.DetailValues_SelectAllDependence(Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "Id")), null, null);
                        dt.Columns.Add("Dependece", typeof(System.String));
                        HtmlGenericControl divDetail = new HtmlGenericControl("div");
                        Panel pnlInfo = (Panel)e.Item.FindControl("pnlInfo");
                        foreach (DataRow dr in dt.Rows)
                        {
                            dr["Dependece"] = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Dependece"].ToString();
                            divDetail.InnerHtml += dr["ValueName"] + " (" + dr["Id"] + ") " + " <br /> ";
                        }

                        pnlInfo.Controls.Add(divDetail);
                        pnlInfo.Visible = true;

                        HiddenField hidVal = (HiddenField)e.Item.FindControl("hidVal");
                        index++;
                        break;
                }
                dvMain.Visible = true;
            }
        }
    }
    protected void rpValue_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            HiddenField ProductDetailId = (HiddenField)e.Item.NamingContainer.NamingContainer.FindControl("hfId");
            HiddenField Dependence = (HiddenField)e.Item.FindControl("Dependence");
            CheckBox chbSelect = (CheckBox)e.Item.FindControl("chbSelect");
            HiddenField hfId = (HiddenField)e.Item.NamingContainer.NamingContainer.FindControl("hfId");
            bool Id = false;

            if (chbSelectValue.Value != string.Empty)
                Id = (from i in chbSelectValue.Value.ToString().Split(';') where (i.Split('/')[1].ToString() == ProductDetailId.Value) && (i.Split('/')[2].ToString() == ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"].ToString()) select new { i }).Any();

            if (Id == false)
            {
                chbSelectValue.Value += chbSelectValue.Value != "" ? ";" : "";
                chbSelectValue.Value += chbSelect.UniqueID.ToString() + "/" + ProductDetailId.Value + "/" + ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"].ToString() + "/";// + chbSelect.SelectedItem.Value;
            }
            if (Dependence.Value == "True")
            {
                chbSelect.AutoPostBack = true;
            }
        }
    }
    protected void rpParent_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            DataTable dt = ProductDetail.SelectProductDetailResult(Convert.ToInt32(hfCatId.Text), Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "Id")), null);
            Repeater rp = (Repeater)e.Item.FindControl("rpChild");
            rp.DataSource = dt;
            rp.DataBind();
        }
    }
    protected void rptExt_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            HiddenField hfFieldType = e.Item.FindControl("hfFieldType") as HiddenField;
            Label lblValue = e.Item.FindControl("lblValue") as Label;
            Panel pnlValues = e.Item.FindControl("pnlValues") as Panel;
            switch (hfFieldType.Value)
            {
                case "1":
                    lblValue.Visible = true;
                    pnlValues.Visible = false;
                    string[] stringSeparators = new string[] { "\n" };
                    string[] lines = lblValue.Text.Split(stringSeparators, StringSplitOptions.None);
                    lblValue.Text = lines[0];
                    break;
                case "2":
                case "3":
                    lblValue.Visible = false;
                    pnlValues.Visible = true;
                    break;
            }
        }
    }
    protected void rptSetDynamic_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            DropDownList drpDataType = e.Item.FindControl("drpDataType") as DropDownList;
            drpDataType.DataSource = (DataTable)ViewState["dtPosition"];
            drpDataType.DataBind();
        }
    }
    protected void drpDataType_SelectedIndexChanged(object sender, EventArgs e)
    {
        DropDownList drp = (DropDownList)sender;
        BindMultiSelectPanel(drp, false);
    }
    private void BindMultiSelectPanel(DropDownList drp, bool SetValues)
    {
        int indx = ((RepeaterItem)drp.NamingContainer).ItemIndex;
        if (drp.SelectedItem.Value != "1")
        {
            HiddenField hfConcated = rptSetDynamic.Items[indx].FindControl("hfConcated") as HiddenField;

            string[] stringSeparators = new string[] { "\n" };
            string[] strCSplited = hfConcated.Value.ToString().Split(stringSeparators, StringSplitOptions.None);
            Array.Sort(strCSplited, StringComparer.InvariantCulture);
            int j = 0;
            if (drp.SelectedItem.Value == "3")
            {
                Panel pnlValuesDyMulti = rptSetDynamic.Items[indx].FindControl("pnlValuesDyMulti") as Panel;
                for (int i = 0; i < pnlValuesDyMulti.Controls.Count; i++)
                {
                    if (pnlValuesDyMulti.Controls[i].ID != hfConcated.ID)
                    {
                        pnlValuesDyMulti.Controls.RemoveAt(i);
                    }
                }
                HtmlGenericControl dvCheks = new HtmlGenericControl("dvCheks");
                CheckBox chkAll = new CheckBox();
                chkAll.ID = "chkCheckAll";
                chkAll.EnableViewState = true;
                chkAll.Text = "انتخاب همه";
                chkAll.Attributes.Add("onchange", "CheckAllEx(this)");
                dvCheks.Controls.Add(chkAll);
                dvCheks.Controls.Add(new Literal() { Text = "<br />" });
                foreach (string str in strCSplited)
                {
                    CheckBox chk = new CheckBox();
                    chk.Attributes.Add("indxVal", j.ToString());
                    chk.ID = "C_" + drp.SelectedItem.Value + "_" + j;
                    chk.Text = str.Split(':')[0];
                    dvCheks.Controls.Add(chk);
                    TextBox txtValue = new TextBox();
                    txtValue.ID = "txtDVal" + j;
                    txtValue.Attributes.Add("placeholder", "کد زیرگروه را وارد کنید");
                    txtValue.Attributes.Add("onblur", "ShowDependence(this);");
                    txtValue.Attributes.Add("txtIndx", indx.ToString());
                    dvCheks.Controls.Add(txtValue);
                    HiddenField hfDependenceValues = new HiddenField();
                    hfDependenceValues.ID = "hf_depInfo" + j;
                    dvCheks.Controls.Add(hfDependenceValues);
                    dvCheks.Controls.Add(new Literal() { Text = "<br />" });
                    if (!string.IsNullOrEmpty(str) && !string.IsNullOrEmpty(str.Split(':')[1]) && str.Split(':')[1] != "0")
                    {
                        txtValue.Text = str.Split(':')[1];
                        chk.Checked = true;
                    }

                    j++;
                }
                pnlValuesDyMulti.Controls.Add(dvCheks);
                pnlValuesDyMulti.Visible = true;

                Panel pnlValuesDyOne1 = rptSetDynamic.Items[indx].FindControl("pnlValuesDyOne") as Panel;
                pnlValuesDyOne1.Visible = false;
            }
            else
            {
                Panel pnlValuesDyOne = rptSetDynamic.Items[indx].FindControl("pnlValuesDyOne") as Panel;

                for (int i = 0; i < pnlValuesDyOne.Controls.Count; i++)
                    pnlValuesDyOne.Controls.RemoveAt(i);
                HtmlGenericControl dvChek2 = new HtmlGenericControl("dvCheks");
                foreach (string str in strCSplited)
                {
                    CheckBox chk = new CheckBox();
                    chk.Attributes.Add("indxVal", j.ToString());
                    chk.ID = "C" + drp.SelectedItem.Value + "_" + j;
                    chk.Text = str.Split(':')[0];
                    dvChek2.Controls.Add(chk);
                    dvChek2.Controls.Add(new Literal() { Text = " معادل => " });
                    RadioButtonList rdbL = new RadioButtonList();
                    rdbL.RepeatDirection = RepeatDirection.Horizontal;
                    rdbL.Attributes.Add("indVal", j.ToString());
                    rdbL.ID = "rdYesNo_" + j;
                    rdbL.Items.Add(new ListItem("بله", "1"));
                    rdbL.Items.Add(new ListItem("خیر", "0"));
                    dvChek2.Controls.Add(rdbL);

                    j++;
                }
                pnlValuesDyOne.Controls.Add(dvChek2);
                pnlValuesDyOne.Visible = true;

                Panel pnlValuesDyMulti1 = rptSetDynamic.Items[indx].FindControl("pnlValuesDyMulti") as Panel;
                pnlValuesDyMulti1.Visible = false;
            }
        }
        else
        {
            Panel pnlValuesDyMulti1 = rptSetDynamic.Items[indx].FindControl("pnlValuesDyMulti") as Panel;
            pnlValuesDyMulti1.Visible = false;
            Panel pnlValuesDyOne1 = rptSetDynamic.Items[indx].FindControl("pnlValuesDyOne") as Panel;
            pnlValuesDyOne1.Visible = false;
        }
    }
    protected void rptSetDynamic_ItemCreated(object sender, RepeaterItemEventArgs e)
    {
        ScriptManager scriptMan = ScriptManager.GetCurrent(this);
        DropDownList drp = e.Item.FindControl("drpDataType") as DropDownList;
        if (drp != null)
        {
            drp.SelectedIndexChanged += drpDataType_SelectedIndexChanged;
            scriptMan.RegisterAsyncPostBackControl(drp);
        }
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            string strExtera = string.Empty;
            foreach (RepeaterItem rpEx in rptSetExtera.Items)
            {
                CheckBox chkHasExt = rpEx.FindControl("chkHasExt") as CheckBox;
                if (chkHasExt.Checked)
                {
                    HiddenField hfExtFieldId = rpEx.FindControl("hfExtFieldId") as HiddenField;
                    HiddenField hfFieldType = rpEx.FindControl("hfFieldType") as HiddenField;
                    TextBox txtEGroupId = rpEx.FindControl("txtEGroupId") as TextBox;
                    HiddenField hfrdb = rpEx.FindControl("hfrdb") as HiddenField;
                    strExtera += hfExtFieldId.Value + "," + hfrdb.Value + ":" + txtEGroupId.Text + "&";
                    if (hfFieldType.Value != "1")
                    {
                        Panel pnlValuesEx = rpEx.FindControl("pnlValuesEx") as Panel;
                        foreach (Control CNT in pnlValuesEx.Controls)
                        {
                            if (CNT.GetType() == typeof(HtmlGenericControl))
                            {
                                foreach (Control cntChild in CNT.Controls)
                                {
                                    if (cntChild.GetType() == typeof(CheckBox))
                                    {
                                        CheckBox chk = cntChild as CheckBox;
                                        if (chk.Text != "انتخاب همه")
                                        {
                                            if (chk.Checked)
                                            {
                                                if (hfFieldType.Value == "2")
                                                {
                                                    string indx = chk.Attributes["indxVal"].ToString();
                                                    RadioButtonList rdbYesNo = CNT.FindControl("rdExYesNo_" + indx) as RadioButtonList;
                                                    strExtera += chk.Text + "$" + (rdbYesNo.SelectedItem != null ? rdbYesNo.SelectedItem.Value : "") + "&";
                                                }
                                                if (hfFieldType.Value == "3")
                                                {
                                                    string indx = chk.Attributes["indxVal"].ToString();
                                                    TextBox txtEVal = CNT.FindControl("txtEVal" + indx) as TextBox;
                                                    strExtera += chk.Text + "$" + txtEVal.Text + "&";
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        if (strExtera != string.Empty)
                            strExtera = strExtera.Remove(strExtera.Length - 1, 1);
                    }
                    strExtera += ";";
                }
            }
            if (strExtera != string.Empty)
                strExtera = strExtera.Remove(strExtera.Length - 1, 1);
            string DescCode = txtDescription.Text.Length > 1 ? txtDescription.Text.ToLower().Replace("e", "") : "0";
            string SummeryCode = txtSummeryCode.Text.Length > 1 ? txtSummeryCode.Text.ToLower().Replace("e", "") : "0";

            DataTable dtDynamic = new DataTable();
            dtDynamic.Columns.Add("OldTitle");
            dtDynamic.Columns.Add("NewTitle");
            dtDynamic.Columns.Add("DataType");
            dtDynamic.Columns.Add("GroupId", typeof(int), null);
            dtDynamic.Columns.Add("DetailParentId");
            dtDynamic.Columns.Add("strDetailValues");
            dtDynamic.Columns.Add("DependenceId", typeof(int), null);
            dtDynamic.Columns.Add("DependenceValues");
            foreach (RepeaterItem rpDy in rptSetDynamic.Items)
            {
                CheckBox chkTitle = rpDy.FindControl("chkTitle") as CheckBox;

                if (chkTitle.Checked)
                {
                    DropDownList drpDataType = rpDy.FindControl("drpDataType") as DropDownList;
                    TextBox txtDGroupId = rpDy.FindControl("txtDGroupId") as TextBox;
                    TextBox txtNewTitle = rpDy.FindControl("txtNewTitle") as TextBox;
                    HiddenField hfrdbD = rpDy.FindControl("hfrdbD") as HiddenField;
                    HiddenField hfDependenceId = rpDy.FindControl("hfDependenceId") as HiddenField;

                    DataRow row = dtDynamic.NewRow();
                    row["OldTitle"] = chkTitle.Text.Replace("ویزگی های بدون عنوان", "");
                    row["NewTitle"] = txtNewTitle.Text;
                    row["DataType"] = drpDataType.SelectedItem.Value;
                    row["GroupId"] = Function.GetNotNullIntegerValue(txtDGroupId.Text);
                    row["DetailParentId"] = hfrdbD.Value;
                    row["DependenceId"] = Function.GetNotNullIntegerValue(hfDependenceId.Value);

                    string strValues = string.Empty;
                    if (drpDataType.SelectedItem.Value != "1")
                    {
                        if (drpDataType.SelectedItem.Value == "3")
                        {
                            Panel pnlValuesDy = rpDy.FindControl("pnlValuesDyMulti") as Panel;
                            foreach (Control CNT in pnlValuesDy.Controls)
                            {
                                if (CNT.GetType() == typeof(HtmlGenericControl))
                                {
                                    foreach (Control cntChild in CNT.Controls)
                                    {
                                        if (cntChild.GetType() == typeof(CheckBox))
                                        {
                                            CheckBox chk = cntChild as CheckBox;
                                            if (chk.Checked)
                                            {
                                                if (chk.Text != "انتخاب همه")
                                                {
                                                    string indx = chk.Attributes["indxVal"].ToString();
                                                    TextBox txtEVal = CNT.FindControl("txtDVal" + indx) as TextBox;
                                                    strValues += chk.Text + "$" + txtEVal.Text + "&";
                                                    if (hfDependenceId.Value != string.Empty)
                                                    {
                                                        HiddenField depInfo = CNT.FindControl("hf_depInfo" + indx) as HiddenField;
                                                        if (depInfo.Value != string.Empty && depInfo.Value.Length > 2)
                                                        {
                                                            string strDepValue = depInfo.Value.Remove(depInfo.Value.Length - 1, 1).Remove(0, 1);
                                                            row["DependenceValues"] += chk.Text + "$" + strDepValue + "&";
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                            if (row["DependenceValues"].ToString() != string.Empty)
                                row["DependenceValues"] = row["DependenceValues"].ToString().Remove(row["DependenceValues"].ToString().Length - 1, 1);
                        }
                        if (drpDataType.SelectedItem.Value == "2")
                        {
                            Panel pnlValuesDyOne = rpDy.FindControl("pnlValuesDyOne") as Panel;
                            foreach (Control CNT in pnlValuesDyOne.Controls)
                            {
                                foreach (Control cntChild in CNT.Controls)
                                {
                                    if (cntChild.GetType() == typeof(CheckBox))
                                    {
                                        CheckBox chk = cntChild as CheckBox;
                                        if (chk.Checked)
                                        {
                                            string indx = chk.Attributes["indxVal"].ToString();
                                            RadioButtonList rdbYesNo = CNT.FindControl("rdYesNo_" + indx) as RadioButtonList;
                                            strValues += chk.Text + "$" + (rdbYesNo.SelectedItem != null ? rdbYesNo.SelectedItem.Value : "") + "&";
                                        }
                                    }
                                }
                            }
                        }
                        if (strValues != string.Empty)
                            strValues = strValues.Remove(strValues.Length - 1, 1);
                    }

                    row["strDetailValues"] = strValues;
                    dtDynamic.Rows.Add(row);
                }
            }
            string strQuery = string.Empty;
            string strJoins = string.Empty;

            string strWithPart = string.Empty;
            List<string> dicEList = new List<string>();
            List<string> dicDList = new List<string>();
            if (chkSetPrice.Checked)
            {
                strQuery = @"INSERT INTO [snf].[ProducerProduct] ([ProducerId],[ProductId],[MainDesc],[SecondDesc],[ProductLink],[Status],[CreateDate],[UpdateDate],[PriceType],[Price])
SELECT R.ProducerId,[Product].Id,";
                if (txtMainDesc.Text.Trim() != string.Empty)
                {
                    string mainDesc = "(";
                    string[] strSplit = txtMainDesc.Text.Split('+');
                    foreach (string str in strSplit)
                    {
                        if (str.Trim().ToLower().StartsWith("e"))
                        {
                            string strInd = str.Trim().ToLower().Replace("e", "");
                            if (dicEList != null && dicEList.Count > 0 && dicEList.Contains(strInd))
                            {
                                int i = dicEList.FindIndex(a => a.Contains(strInd));
                                mainDesc += "ISNULL(E" + (i + 1) + ".[ExtValue],$$) + $ $ +";
                            }
                            else
                            {
                                dicEList.Add(strInd);
                                mainDesc += "ISNULL(E" + (dicEList.Count) + ".[ExtValue],$$) + $ $ +";
                                strJoins += @"
LEFT JOIN [snf].[FetchExteraInfo] E" + (dicEList.Count) + " ON E" + (dicEList.Count) + ".[FetchId] = F.Id AND E" + (dicEList.Count) + ".[ExtFieldId] = " + strInd;
                            }
                        }
                        else if (str.Trim().ToLower().StartsWith("\"") || str.Trim().ToLower().StartsWith("'"))
                        {
                            string st = str.Trim().Replace("\"", "").Replace("'", "");
                            if (st.Trim().ToLower().StartsWith("d"))
                            {
                                string strInd = st.Trim().ToLower().Replace("d", "");
                                if (dicDList != null && dicDList.Count > 0 && dicDList.Contains(strInd))
                                {
                                    int i = dicDList.FindIndex(a => a.Contains(strInd));
                                    mainDesc += "ISNULL(D" + (i + 1) + ".[FValues],$$) + $ $+";
                                }
                                else
                                {
                                    dicDList.Add(strInd);

                                    if (strWithPart != string.Empty)
                                        strWithPart += ", FDInfo" + (dicDList.Count);
                                    else
                                        strWithPart = ";WITH FDInfo" + (dicDList.Count);
                                    strWithPart += @" AS (SELECT F1.FetchId, STUFF((SELECT $, $ + ISNULL(F2.DyValue,$$) FROM [snf].[FetchDynamicInfo] F2
WHERE REPLACE(REPLACE(LTRIM(RTRIM(F2.[DyTitle])),CHAR(10),$ $),CHAR(13),$$) = N$" + strInd + @"$ AND F1.FetchId = F2.FetchId
FOR XML PATH($$)),1,1,$$) AS FValues
FROM[snf].[FetchDynamicInfo] F1
GROUP BY F1.[FetchId])";
                                    mainDesc += "ISNULL(D" + (dicDList.Count) + ".[FValues],$$) + $ $+";
                                    strJoins += @"
LEFT JOIN FDInfo" + (dicDList.Count) + " D" + (dicDList.Count) + " ON D" + (dicDList.Count) + ".[FetchId] = F.Id ";
                                }
                            }
                            else
                                mainDesc += "N$ " + st + " $+";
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
                            string strInd = str.Trim().ToLower().Replace("e", "");
                            if (dicEList != null && dicEList.Count > 0 && dicEList.Contains(strInd))
                            {
                                int i = dicEList.FindIndex(a => a.Contains(strInd));
                                secondDesc += "ISNULL(E" + (i + 1) + ".[ExtValue],$$) + $ $+";
                            }
                            else
                            {
                                dicEList.Add(strInd);
                                secondDesc += "ISNULL(E" + (dicEList.Count) + ".[ExtValue],$$) + $ $+";
                                strJoins += @"
LEFT JOIN [snf].[FetchExteraInfo] E" + (dicEList.Count) + " ON E" + (dicEList.Count) + ".[FetchId] = F.Id AND E" + (dicEList.Count) + ".[ExtFieldId] = " + strInd;
                            }
                        }
                        else if (str.Trim().ToLower().StartsWith("\"") || str.Trim().ToLower().StartsWith("'"))
                        {
                            string st = str.Trim().Replace("\"", "").Replace("'", "");
                            if (st.Trim().ToLower().StartsWith("d"))
                            {
                                string strInd = st.Trim().ToLower().Replace("d", "");
                                if (dicDList != null && dicDList.Count > 0 && dicDList.Contains(strInd))
                                {
                                    int i = dicDList.FindIndex(a => a.Contains(strInd));
                                    secondDesc += "ISNULL(D" + (i + 1) + ".[FValues],$$) + $ $+";
                                }
                                else
                                {
                                    dicDList.Add(strInd);
                                    if (strWithPart != string.Empty)
                                        strWithPart += ", FDInfo" + (dicDList.Count);
                                    else
                                        strWithPart = ";WITH FDInfo" + (dicDList.Count);
                                    strWithPart += @" AS (SELECT F1.FetchId, STUFF((SELECT $, $ + ISNULL(F2.DyValue,$$) FROM [snf].[FetchDynamicInfo] F2
WHERE REPLACE(REPLACE(LTRIM(RTRIM(F2.[DyTitle])),CHAR(10),$ $),CHAR(13),$$) = N$" + strInd + @"$ AND F1.FetchId = F2.FetchId
FOR XML PATH($$)),1,1,$$) AS FValues
FROM[snf].[FetchDynamicInfo] F1
GROUP BY F1.[FetchId])";
                                    secondDesc += "ISNULL(D" + (dicDList.Count) + ".[FValues],$$) + $ $+";
                                    strJoins += @"
LEFT JOIN FDInfo" + (dicDList.Count) + " D" + (dicDList.Count) + " ON D" + (dicDList.Count) + ".[FetchId] = F.Id ";
                                }
                            }
                            else
                                secondDesc += "N$ " + st + " $+";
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
                {
                    string strInd = txtLink.Text.Trim().ToLower().Replace("e", "");
                    if (dicEList != null && dicEList.Count > 0 && dicEList.Contains(strInd))
                    {
                        int i = dicEList.FindIndex(a => a.Contains(strInd));
                        strQuery += "ISNULL(E" + (i + 1) + ".[ExtValue],$$) + $ $+";
                    }
                    else
                    {
                        dicEList.Add(strInd);
                        strQuery += "ISNULL(E" + (dicEList.Count) + ".[ExtValue],$$) + $ $+";
                        strJoins += @"
LEFT JOIN [snf].[FetchExteraInfo] E" + (dicEList.Count) + " ON E" + (dicEList.Count) + ".[FetchId] = F.Id AND E" + (dicEList.Count) + ".[ExtFieldId] = " + strInd;
                    }
                    //strQuery += "ISNULL((SELECT TOP 1 [ExtValue] FROM [snf].[FetchExteraInfo] WHERE [FetchId] = F.Id AND [ExtFieldId] = " + txtLink.Text.Trim().ToLower().Replace("e", "") + "),$$),";
                }
                else
                    strQuery += "F.Url,";

                strQuery += "1,GETDATE(),GETDATE()," + rdbPrice.SelectedItem.Value + ",";
                if (rdbPrice.SelectedItem.Value == "0")
                    strQuery += "(CASE WHEN ISNULL(F.Price,$$) = $$ THEN N$ " + txtPrice.Text + " $ ELSE [dbo].[GetNormalNumber](REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(F.[Price],$,$,$$),N$تومان$,$$),$&nbsp;$,$$),$ $,$$),$	$,$$), CHAR(13),$$), CHAR(10),$$)) END)";
                else
                    strQuery += txtPrice.Text;

                strQuery += @"
FROM [snf].[FetchInfo] F
INNER JOIN [snf].[ResourceInfo] R ON F.ResourceId = R.Id
INNER JOIN [Shop].[Product] ON [snfFetchId] = F.Id " + strJoins + @"
WHERE F.Id IN (" + Session["FetchedIdsForInsert"].ToString() + ")";
                strQuery = strWithPart + strQuery;
            }

            strJoins = string.Empty;
            strWithPart = string.Empty;
            dicEList = new List<string>();
            dicDList = new List<string>();
            string strFetch = @"INSERT INTO [Shop].[Product] ([Title], [Tag], [CategoryId], [Price], [IsActive], [CreatDate], [InsertByUser], [CreatBy], [Summery], [Descriptin], [snfFetchId], [ComentId], 
[OnlyLoginUser], [IsSpecial], [IsServices], [Isgild], [VisitProduct], [ComingSoon], [IsActiveBuy], [OrderIsActive],[MinOrder])
SELECT ";
            #region Title
            if (txtTitle.Text.Trim() != string.Empty)
            {
                string strTitle = "(";
                string[] strSplit = txtTitle.Text.Split('+');
                foreach (string str in strSplit)
                {
                    if (str.Trim().ToLower().StartsWith("e"))
                    {
                        string strInd = str.Trim().ToLower().Replace("e", "");
                        if (dicEList != null && dicEList.Count > 0 && dicEList.Contains(strInd))
                        {
                            int i = dicEList.FindIndex(a => a.Contains(strInd));
                            strTitle += "ISNULL(E" + (i + 1) + ".[ExtValue],$$) + $ $+";
                        }
                        else
                        {
                            dicEList.Add(strInd);
                            strTitle += "ISNULL(E" + (dicEList.Count) + ".[ExtValue],$$) + $ $+";
                            strJoins += @"
LEFT JOIN [snf].[FetchExteraInfo] E" + (dicEList.Count) + " ON E" + (dicEList.Count) + ".[FetchId] = [FetchInfo].Id AND E" + (dicEList.Count) + ".[ExtFieldId] = " + strInd;
                        }
                    }
                    else if (str.Trim().ToLower().StartsWith("\"") || str.Trim().ToLower().StartsWith("'"))
                    {
                        string st = str.Trim().Replace("\"", "").Replace("'", "");
                        if (st.Trim().ToLower().StartsWith("d"))
                        {
                            string strInd = st.Trim().ToLower().Replace("d", "");
                            if (dicDList != null && dicDList.Count > 0 && dicDList.Contains(strInd))
                            {
                                int i = dicDList.FindIndex(a => a.Contains(strInd));
                                strTitle += "ISNULL(D" + (i + 1) + ".[FValues],$$) + $ $+";
                            }
                            else
                            {
                                dicDList.Add(strInd);
                                if (strWithPart != string.Empty)
                                    strWithPart += ", FDInfo" + (dicDList.Count);
                                else
                                    strWithPart = ";WITH FDInfo" + (dicDList.Count);
                                strWithPart += @" AS (SELECT F1.FetchId, STUFF((SELECT $, $ + ISNULL(F2.DyValue,$$) FROM [snf].[FetchDynamicInfo] F2
WHERE REPLACE(REPLACE(LTRIM(RTRIM(F2.[DyTitle])),CHAR(10),$ $),CHAR(13),$$) = N$" + strInd + @"$ AND F1.FetchId = F2.FetchId
FOR XML PATH($$)),1,1,$$) AS FValues
FROM[snf].[FetchDynamicInfo] F1
GROUP BY F1.[FetchId])";
                                strTitle += "ISNULL(D" + (dicDList.Count) + ".[FValues],$$) + $ $+";
                                strJoins += @"
LEFT JOIN FDInfo" + (dicDList.Count) + " D" + (dicDList.Count) + " ON D" + (dicDList.Count) + ".[FetchId] = [FetchInfo].Id ";
                            }
                        }
                        else
                            strTitle += "N$ " + st + " $+";
                    }
                    else
                    {
                        strTitle += "[FetchInfo]." + str + "+";
                    }
                }
                strTitle = strTitle.Remove(strTitle.Length - 1, 1) + "),";
                strFetch += strTitle;
            }
            else
                strFetch += "[FetchInfo].Title,";
            #endregion Title
            #region Tag
            if (txtTag.Text.Trim() != string.Empty)
            {
                string strTag = "(";
                string[] strSplit = txtTag.Text.Split('+');
                foreach (string str in strSplit)
                {
                    if (str.Trim().ToLower().StartsWith("e"))
                    {
                        string strInd = str.Trim().ToLower().Replace("e", "");
                        if (dicEList != null && dicEList.Count > 0 && dicEList.Contains(strInd))
                        {
                            int i = dicEList.FindIndex(a => a.Contains(strInd));
                            strTag += "ISNULL(E" + (i + 1) + ".[ExtValue],$$) + $ $+";
                        }
                        else
                        {
                            dicEList.Add(strInd);
                            strTag += "ISNULL(E" + (dicEList.Count) + ".[ExtValue],$$) + $ $+";
                            strJoins += @"
LEFT JOIN [snf].[FetchExteraInfo] E" + (dicEList.Count) + " ON E" + (dicEList.Count) + ".[FetchId] = [FetchInfo].Id AND E" + (dicEList.Count) + ".[ExtFieldId] = " + strInd;
                        }
                    }
                    else if (str.Trim().ToLower().StartsWith("\"") || str.Trim().ToLower().StartsWith("'"))
                    {
                        string st = str.Trim().Replace("\"", "").Replace("'", "");
                        if (st.Trim().ToLower().StartsWith("d"))
                        {
                            string strInd = st.Trim().ToLower().Replace("d", "");
                            if (dicDList != null && dicDList.Count > 0 && dicDList.Contains(strInd))
                            {
                                int i = dicDList.FindIndex(a => a.Contains(strInd));
                                strTag += "ISNULL(D" + (i + 1) + ".[FValues],$$) + $ $+";
                            }
                            else
                            {
                                dicDList.Add(strInd);
                                if (strWithPart != string.Empty)
                                    strWithPart += ", FDInfo" + (dicDList.Count);
                                else
                                    strWithPart = ";WITH FDInfo" + (dicDList.Count);
                                strWithPart += @" AS (SELECT F1.FetchId, STUFF((SELECT $, $ + ISNULL(F2.DyValue,$$) FROM [snf].[FetchDynamicInfo] F2
WHERE REPLACE(REPLACE(LTRIM(RTRIM(F2.[DyTitle])),CHAR(10),$ $),CHAR(13),$$) = N$" + strInd + @"$ AND F1.FetchId = F2.FetchId
FOR XML PATH($$)),1,1,$$) AS FValues
FROM[snf].[FetchDynamicInfo] F1
GROUP BY F1.[FetchId])";
                                strTag += "ISNULL(D" + (dicDList.Count) + ".[FValues],$$) + $ $+";
                                strJoins += @"
LEFT JOIN FDInfo" + (dicDList.Count) + " D" + (dicDList.Count) + " ON D" + (dicDList.Count) + ".[FetchId] = [FetchInfo].Id ";
                            }
                        }
                        else
                            strTag += "N$ " + st + " $+";
                    }
                    else
                    {
                        strTag += "[FetchInfo]." + str + "+";
                    }
                }
                strTag = strTag.Remove(strTag.Length - 1, 1) + "),";
                strFetch += strTag;
            }
            else
                strFetch += "[FetchInfo].Title,";
            #endregion Tag

            strFetch += hfCatId.Text + @", 0, 1, GETDATE(), 0, " + Session["Admin"].ToString() + @", ";

            #region SummeryCode
            if (txtSummeryCode.Text.Trim() != string.Empty)
            {
                string strSummeryCode = "(";
                string[] strSplit = txtSummeryCode.Text.Split('+');
                foreach (string str in strSplit)
                {
                    if (str.Trim().ToLower().StartsWith("e"))
                    {
                        string strInd = str.Trim().ToLower().Replace("e", "");
                        if (dicEList != null && dicEList.Count > 0 && dicEList.Contains(strInd))
                        {
                            int i = dicEList.FindIndex(a => a.Contains(strInd));
                            strSummeryCode += "ISNULL(E" + (i + 1) + ".[ExtValue],$$) + $ $+";
                        }
                        else
                        {
                            dicEList.Add(strInd);
                            strSummeryCode += "ISNULL(E" + (dicEList.Count) + ".[ExtValue],$$) + $ $+";
                            strJoins += @"
LEFT JOIN [snf].[FetchExteraInfo] E" + (dicEList.Count) + " ON E" + (dicEList.Count) + ".[FetchId] = [FetchInfo].Id AND E" + (dicEList.Count) + ".[ExtFieldId] = " + strInd;
                        }
                    }
                    else if (str.Trim().ToLower().StartsWith("\"") || str.Trim().ToLower().StartsWith("'"))
                    {
                        string st = str.Trim().Replace("\"", "").Replace("'", "");
                        if (st.Trim().ToLower().StartsWith("d"))
                        {
                            string strInd = st.Trim().ToLower().Replace("d", "");
                            if (dicDList != null && dicDList.Count > 0 && dicDList.Contains(strInd))
                            {
                                int i = dicDList.FindIndex(a => a.Contains(strInd));
                                strSummeryCode += "ISNULL(D" + (i + 1) + ".[FValues],$$) + $ $+";
                            }
                            else
                            {
                                dicDList.Add(strInd);
                                if (strWithPart != string.Empty)
                                    strWithPart += ", FDInfo" + (dicDList.Count);
                                else
                                    strWithPart = ";WITH FDInfo" + (dicDList.Count);
                                strWithPart += @" AS (SELECT F1.FetchId, STUFF((SELECT $, $ + ISNULL(F2.DyValue,$$) FROM [snf].[FetchDynamicInfo] F2
WHERE REPLACE(REPLACE(LTRIM(RTRIM(F2.[DyTitle])),CHAR(10),$ $),CHAR(13),$$) = N$" + strInd + @"$ AND F1.FetchId = F2.FetchId
FOR XML PATH($$)),1,1,$$) AS FValues
FROM[snf].[FetchDynamicInfo] F1
GROUP BY F1.[FetchId])";
                                strSummeryCode += "ISNULL(D" + (dicDList.Count) + ".[FValues],$$) + $ $+";
                                strJoins += @"
LEFT JOIN FDInfo" + (dicDList.Count) + " D" + (dicDList.Count) + " ON D" + (dicDList.Count) + ".[FetchId] = [FetchInfo].Id ";
                            }
                        }
                        //    strSummeryCode += "ISNULL((SELECT TOP 1 [DyValue] FROM [snf].[FetchDynamicInfo] WHERE [FetchId] = [FetchInfo].Id AND REPLACE(REPLACE(LTRIM(RTRIM([DyTitle])),CHAR(10),$ $),CHAR(13),$$) = N$" + st.Trim().ToLower().Replace("d", "") + "$),$$) + $ $+";
                        else
                            strSummeryCode += "N$ " + st + " $+";
                    }
                    else
                    {
                        strSummeryCode += "[FetchInfo]." + str + "+";
                    }
                }
                strSummeryCode = strSummeryCode.Remove(strSummeryCode.Length - 1, 1) + "),";
                strFetch += strSummeryCode;
            }
            else
                strFetch += "NULL,";
            #endregion SummeryCode
            #region Description
            if (txtDescription.Text.Trim() != string.Empty)
            {
                string strDescription = "(";
                string[] strSplit = txtDescription.Text.Split('+');
                foreach (string str in strSplit)
                {
                    if (str.Trim().ToLower().StartsWith("e"))
                    {
                        string strInd = str.Trim().ToLower().Replace("e", "");
                        if (dicEList != null && dicEList.Count > 0 && dicEList.Contains(strInd))
                        {
                            int i = dicEList.FindIndex(a => a.Contains(strInd));
                            strDescription += "ISNULL(E" + (i + 1) + ".[ExtValue],$$) + $ $+";
                        }
                        else
                        {
                            dicEList.Add(strInd);
                            strDescription += "ISNULL(E" + (dicEList.Count) + ".[ExtValue],$$) + $ $+";
                            strJoins += @"
LEFT JOIN [snf].[FetchExteraInfo] E" + (dicEList.Count) + " ON E" + (dicEList.Count) + ".[FetchId] = [FetchInfo].Id AND E" + (dicEList.Count) + ".[ExtFieldId] = " + strInd;
                        }
                    }
                    else if (str.Trim().ToLower().StartsWith("\"") || str.Trim().ToLower().StartsWith("'"))
                    {
                        string st = str.Trim().Replace("\"", "").Replace("'", "");
                        if (st.Trim().ToLower().StartsWith("d"))
                        {
                            string strInd = st.Trim().ToLower().Replace("d", "");
                            if (dicDList != null && dicDList.Count > 0 && dicDList.Contains(strInd))
                            {
                                int i = dicDList.FindIndex(a => a.Contains(strInd));
                                strDescription += "ISNULL(D" + (i + 1) + ".[FValues],$$) + $ $+";
                            }
                            else
                            {
                                dicDList.Add(strInd);
                                if (strWithPart != string.Empty)
                                    strWithPart += ", FDInfo" + (dicDList.Count);
                                else
                                    strWithPart = ";WITH FDInfo" + (dicDList.Count);
                                strWithPart += @" AS (SELECT F1.FetchId, STUFF((SELECT $, $ + ISNULL(F2.DyValue,$$) FROM [snf].[FetchDynamicInfo] F2
WHERE REPLACE(REPLACE(LTRIM(RTRIM(F2.[DyTitle])),CHAR(10),$ $),CHAR(13),$$) = N$" + strInd + @"$ AND F1.FetchId = F2.FetchId
FOR XML PATH($$)),1,1,$$) AS FValues
FROM[snf].[FetchDynamicInfo] F1
GROUP BY F1.[FetchId])";
                                strDescription += "ISNULL(D" + (dicDList.Count) + ".[FValues],$$) + $ $+";
                                strJoins += @"
LEFT JOIN FDInfo" + (dicDList.Count) + " D" + (dicDList.Count) + " ON D" + (dicDList.Count) + ".[FetchId] = [FetchInfo].Id ";
                            }
                        }
                        //    strDescription += "ISNULL((SELECT TOP 1 [DyValue] FROM [snf].[FetchDynamicInfo] WHERE [FetchId] = [FetchInfo].Id AND REPLACE(REPLACE(LTRIM(RTRIM([DyTitle])),CHAR(10),$ $),CHAR(13),$$) = N$" + st.Trim().ToLower().Replace("d", "") + "$),$$) + $ $+";
                        else
                            strDescription += "N$ " + st + " $+";
                    }
                    else
                    {
                        strDescription += "[FetchInfo]." + str + "+";
                    }
                }
                strDescription = strDescription.Remove(strDescription.Length - 1, 1) + "),";
                strFetch += strDescription;
            }
            else
                strFetch += "NULL,";
            #endregion Description

            strFetch += @" [FetchInfo].[Id], 1, 0, 0, 0, 0, 0, 0, 0, 0, 0
FROM [snf].[FetchInfo] " + strJoins + @"
WHERE[FetchInfo].[Id] IN (" + Session["FetchedIdsForInsert"].ToString() + ")";
            strFetch = strWithPart + strFetch;
            DataRow drRet = SenfFetchInfo.InsertToProduct(Session["FetchedIdsForInsert"].ToString(), Convert.ToInt32(hfCatId.Text), Convert.ToInt32(Session["Admin"]), strExtera,
            new object[] { "strFetch", strFetch, "tblDyField", dtDynamic, "strPrice", strQuery });
            if (drRet != null)
            {
                if (Convert.ToBoolean(drRet["Valid"]))
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
                else
                {
                    if (drRet["Msg"].ToString().Contains("Cannot insert the value NULL into column 'ProducerId'") && drRet["Msg"].ToString().Contains("snf.ProducerProduct'; column does not allow nulls. INSERT fails."))
                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "برای اطلاعات واکشی شده تامین کننده تعیین نشده و امکان قیمت گذاری کالا وجود ندارد"), true);
                    else
                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", drRet["Msg"].ToString()), true);
                }
            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", ex.Message), true);
        }
    }
    protected void rptSetExtera_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            HiddenField hfFieldType = e.Item.FindControl("hfFieldType") as HiddenField;
            if (hfFieldType.Value != "1")
            {
                Panel pnlValuesEx = e.Item.FindControl("pnlValuesEx") as Panel;
                HiddenField hfExConcated = e.Item.FindControl("hfExConcated") as HiddenField;
                for (int i = 0; i < pnlValuesEx.Controls.Count; i++)
                {
                    if (pnlValuesEx.Controls[i].ID != hfExConcated.ID)
                    {
                        pnlValuesEx.Controls.RemoveAt(i);
                    }
                }
                string[] stringSeparators = new string[] { "\n" };

                string[] strCSplited = hfExConcated.Value.ToString().Split(stringSeparators, StringSplitOptions.None);
                HtmlGenericControl dvCheks = new HtmlGenericControl("dvCheks");
                int j = 0;
                CheckBox chkAll = new CheckBox();
                chkAll.ID = "chkAllExtera";
                chkAll.EnableViewState = true;
                chkAll.Text = "انتخاب همه";
                chkAll.Attributes.Add("onchange", "CheckAllEx(this)");
                dvCheks.Controls.Add(chkAll);
                dvCheks.Controls.Add(new Literal() { Text = "<br />" });
                foreach (string str in strCSplited)
                {
                    CheckBox chk = new CheckBox();
                    chk.ID = "chkE_" + j;
                    chk.EnableViewState = true;
                    chk.Text = str.Split(':')[0];
                    chk.Attributes.Add("indxVal", j.ToString());
                    dvCheks.Controls.Add(chk);
                    if (hfFieldType.Value == "2")
                    {
                        RadioButtonList rdbL = new RadioButtonList();
                        rdbL.Attributes.Add("indVal", j.ToString());
                        rdbL.ID = "rdExYesNo_" + j;
                        rdbL.RepeatDirection = RepeatDirection.Horizontal;
                        rdbL.Items.Add(new ListItem("بله", "1"));
                        rdbL.Items.Add(new ListItem("خیر", "0"));
                        dvCheks.Controls.Add(rdbL);
                    }
                    if (hfFieldType.Value == "3")
                    {
                        TextBox txtValue = new TextBox();
                        txtValue.ID = "txtEVal" + j;
                        txtValue.Attributes.Add("placeholder", "کد زیرگروه را وارد کنید");
                        txtValue.Attributes.Add("onblur", "ShowDependence(this);");
                        txtValue.Attributes.Add("txtIndx", e.Item.ItemIndex.ToString());
                        dvCheks.Controls.Add(txtValue);
                        HiddenField hfDependenceValues = new HiddenField();
                        hfDependenceValues.ID = "hf_depInfo" + j;
                        dvCheks.Controls.Add(hfDependenceValues);
                        dvCheks.Controls.Add(new Literal() { Text = "<br />" });
                        if (!string.IsNullOrEmpty(str) && !string.IsNullOrEmpty(str.Split(':')[1]) && str.Split(':')[1] != "0")
                        {
                            txtValue.Text = str.Split(':')[1];
                            chk.Checked = true;
                        }
                    }
                    j++;
                }
                pnlValuesEx.Controls.Add(dvCheks);
                pnlValuesEx.Visible = true;
            }
        }
    }
    [WebMethod]
    public static string GetDependenceId(int productDetailId)
    {
        DataTable dtDependence = Portal.ProductDetail.ProductDetail_SelectDependence(productDetailId);
        if (dtDependence != null && dtDependence.Rows.Count > 0)
            return dtDependence.Rows[0]["Id"].ToString();
        else
            return string.Empty;
    }
    [WebMethod]
    public static DependenceValues[] GetDependenceList(int productDetailId, int DependeceId, string DynamicTitle, string DynamicValue)
    {
        List<DependenceValues> lstDVaues = new List<DependenceValues>();
        DataTable dt = ProductDetail.DetailValues_Dependence_Admin(DependeceId, productDetailId, null, new object[] { "DynamicTitle", DynamicTitle, "DynamicValue" , DynamicValue });
        foreach (DataRow dr in dt.Rows)
        {
            DependenceValues DVauesInfo = new DependenceValues();
            DVauesInfo.Id = Convert.ToInt32(dr["Id"].ToString());
            DVauesInfo.ValueName = dr["ValueName"].ToString();
            DVauesInfo.PDId = Function.GetIntegerValue(dr["PDId"].ToString());
            DVauesInfo.Price = Function.GetIntegerValue(dr["Price"].ToString());
            DVauesInfo.ChangeType = Convert.ToInt32(dr["ChangeType"].ToString());
            DVauesInfo.Count = Function.GetIntegerValue(dr["Count"].ToString());
            DVauesInfo.Checked = Function.GetNotNullBooleanValue(dr["Checked"]);

            lstDVaues.Add(DVauesInfo);
        }
        return lstDVaues.ToArray();
    }
    public class DependenceValues
    {
        public int Id { get; set; }
        public string ValueName { get; set; }
        public int? PDId { get; set; }
        public int? Price { get; set; }
        public int ChangeType { get; set; }
        public int? Count { get; set; }
        public bool Checked { get; set; }
    }
    protected void rdbDetailParents_SelectedIndexChanged(object sender, EventArgs e)
    {
        RadioButtonList rdbL = sender as RadioButtonList;
        RepeaterItem lstItem = rdbL.Parent as RepeaterItem;
        HiddenField hfExtFieldId = lstItem.FindControl("hfExtFieldId") as HiddenField;
        TextBox txtEGroupId = lstItem.FindControl("txtEGroupId") as TextBox;
        DataTable dt = SenfFetchParentsValueAssignment.SelectByProuductDetail(Convert.ToInt32(hfExtFieldId.Value), Convert.ToInt32(rdbL.SelectedItem.Value));
        if (dt != null && dt.Rows.Count > 0)
        {
            txtEGroupId.Text = dt.Rows[0]["ProductDetailId"].ToString();
            HiddenField hfFieldType = lstItem.FindControl("hfFieldType") as HiddenField;
            if (hfFieldType.Value == "3")
            {
                DataTable dtExteraByList = SenfResourceExteraFields.SelectByListId(Session["FetchedIdsForInsert"].ToString(), new object[] { "GroupId", Convert.ToInt32(dt.Rows[0]["ProductDetailId"].ToString()), "ExteraId", hfExtFieldId.Value });
                if (dtExteraByList != null && dtExteraByList.Rows.Count > 0)
                {
                    HiddenField hfExConcated = lstItem.FindControl("hfExConcated") as HiddenField;
                    hfExConcated.Value = dtExteraByList.Rows[0]["ConcatedEValues"].ToString();
                    Panel pnlValuesEx = lstItem.FindControl("pnlValuesEx") as Panel;
                    for (int i = 0; i < pnlValuesEx.Controls.Count; i++)
                    {
                        if (pnlValuesEx.Controls[i].ID != hfExConcated.ID)
                        {
                            pnlValuesEx.Controls.RemoveAt(i);
                        }
                    }
                    string[] stringSeparators = new string[] { "\n" };

                    string[] strCSplited = hfExConcated.Value.ToString().Split(stringSeparators, StringSplitOptions.None);
                    HtmlGenericControl dvCheks = new HtmlGenericControl("dvCheks");
                    int j = 0;
                    CheckBox chkAll = new CheckBox();
                    chkAll.ID = "chkAllExtera";
                    chkAll.EnableViewState = true;
                    chkAll.Text = "انتخاب همه";
                    chkAll.Attributes.Add("onchange", "CheckAllEx(this)");
                    dvCheks.Controls.Add(chkAll);
                    dvCheks.Controls.Add(new Literal() { Text = "<br />" });
                    foreach (string str in strCSplited)
                    {
                        CheckBox chk = new CheckBox();
                        chk.ID = "chkE_" + j;
                        chk.Text = str.Split(':')[0];
                        chk.Attributes.Add("indxVal", j.ToString());
                        dvCheks.Controls.Add(chk);

                        TextBox txtValue = new TextBox();
                        txtValue.ID = "txtEVal" + j;
                        txtValue.Attributes.Add("placeholder", "کد زیرگروه را وارد کنید");
                        txtValue.Attributes.Add("onblur", "ShowDependence(this);");
                        txtValue.Attributes.Add("txtIndx", lstItem.ItemIndex.ToString());
                        dvCheks.Controls.Add(txtValue);
                        HiddenField hfDependenceValues = new HiddenField();
                        hfDependenceValues.ID = "hf_depInfo" + j;
                        dvCheks.Controls.Add(hfDependenceValues);
                        dvCheks.Controls.Add(new Literal() { Text = "<br />" });
                        if (!string.IsNullOrEmpty(str) && !string.IsNullOrEmpty(str.Split(':')[1]) && str.Split(':')[1] != "0")
                        {
                            txtValue.Text = str.Split(':')[1];
                            chk.Checked = true;
                        }

                        j++;
                    }
                    pnlValuesEx.Controls.Add(dvCheks);
                    pnlValuesEx.Visible = true;
                }
            }
        }
    }
    protected void rdbDetailParentsD_SelectedIndexChanged(object sender, EventArgs e)
    {
        RadioButtonList rdbL = sender as RadioButtonList;
        RepeaterItem lstItem = rdbL.Parent as RepeaterItem;
        CheckBox chkTitle = lstItem.FindControl("chkTitle") as CheckBox;
        TextBox txtDGroupId = lstItem.FindControl("txtDGroupId") as TextBox;
        DropDownList drpDataType = lstItem.FindControl("drpDataType") as DropDownList;
        DataTable dt = SenfFetchParentsValueAssignment.SelectByProuductDetail(null, Convert.ToInt32(rdbL.SelectedItem.Value), new object[] { "DynamicTitle", chkTitle.Text.Trim().Replace("ویزگی های بدون عنوان", "") });
        if (dt != null && dt.Rows.Count > 0)
        {
            txtDGroupId.Text = dt.Rows[0]["ProductDetailId"].ToString();
            drpDataType.SelectedValue = dt.Rows[0]["FieldDataType"].ToString();
            DataTable dtDependence = Portal.ProductDetail.ProductDetail_SelectDependence(Convert.ToInt32(txtDGroupId.Text));
            if (dtDependence != null && dtDependence.Rows.Count > 0)
            {
                HiddenField hfDependenceId = lstItem.FindControl("hfDependenceId") as HiddenField;
                hfDependenceId.Value = dtDependence.Rows[0]["Id"].ToString();
            }
            BindMultiSelectPanel(drpDataType, true);
            if (drpDataType.SelectedItem.Value == "3")
            {
                DataTable dtDynamicByList = SenfResDynamicFields.SelectByListId(Session["FetchedIdsForInsert"].ToString(), new object[] { "GroupId", Convert.ToInt32(dt.Rows[0]["ProductDetailId"].ToString()), "DyTitle", chkTitle.Text });
                
                Panel pnlValuesDyMulti = lstItem.FindControl("pnlValuesDyMulti") as Panel;
                Panel pnlValuesDyOne = lstItem.FindControl("pnlValuesDyOne") as Panel;
                if (drpDataType.SelectedItem.Value == "3")
                {
                    HiddenField hfConcated = lstItem.FindControl("hfConcated") as HiddenField;
                    hfConcated.Value = dtDynamicByList.Rows[0]["ConcatedDValues"].ToString();
                    for (int i = 0; i < pnlValuesDyMulti.Controls.Count; i++)
                    {
                        if (pnlValuesDyMulti.Controls[i].ID != hfConcated.ID)
                        {
                            pnlValuesDyMulti.Controls.RemoveAt(i);
                        }
                    }
                    for (int i = 0; i < pnlValuesDyOne.Controls.Count; i++)
                        pnlValuesDyOne.Controls.RemoveAt(i);

                    string[] stringSeparators = new string[] { "\n" };
                    string[] strCSplited = hfConcated.Value.ToString().Split(stringSeparators, StringSplitOptions.None);
                    Array.Sort(strCSplited, StringComparer.InvariantCulture);
                    int j = 0;
                    if (drpDataType.SelectedItem.Value == "3")
                    {
                        HtmlGenericControl dvCheks = new HtmlGenericControl("dvCheks");
                        CheckBox chkAll = new CheckBox();
                        chkAll.ID = "chkCheckAll";
                        chkAll.EnableViewState = true;
                        chkAll.Text = "انتخاب همه";
                        chkAll.Attributes.Add("onchange", "CheckAllEx(this)");
                        dvCheks.Controls.Add(chkAll);
                        dvCheks.Controls.Add(new Literal() { Text = "<br />" });
                        foreach (string str in strCSplited)
                        {
                            CheckBox chk = new CheckBox();
                            chk.Attributes.Add("indxVal", j.ToString());
                            chk.ID = "C_" + drpDataType.SelectedItem.Value + "_" + j;
                            chk.Text = str.Split(':')[0];
                            dvCheks.Controls.Add(chk);
                            TextBox txtValue = new TextBox();
                            txtValue.ID = "txtDVal" + j;
                            txtValue.Attributes.Add("placeholder", "کد زیرگروه را وارد کنید");
                            txtValue.Attributes.Add("onblur", "ShowDependence(this);");
                            txtValue.Attributes.Add("txtIndx", lstItem.ItemIndex.ToString());
                            dvCheks.Controls.Add(txtValue);
                            HiddenField hfDependenceValues = new HiddenField();
                            hfDependenceValues.ID = "hf_depInfo" + j;
                            dvCheks.Controls.Add(hfDependenceValues);
                            dvCheks.Controls.Add(new Literal() { Text = "<br />" });
                            if (!string.IsNullOrEmpty(str) && !string.IsNullOrEmpty(str.Split(':')[1]) && str.Split(':')[1] != "0")
                            {
                                txtValue.Text = str.Split(':')[1];
                                chk.Checked = true;
                            }

                            j++;
                        }
                        pnlValuesDyMulti.Controls.Add(dvCheks);
                        pnlValuesDyMulti.Visible = true;
                        pnlValuesDyOne.Visible = false;
                    }
                }
            }
        }
    }
}