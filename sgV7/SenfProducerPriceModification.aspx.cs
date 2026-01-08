using Portal;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ClosedXML.Excel;

public partial class SenfProducerPriceModification : System.Web.UI.Page
{
    public bool ChecKUser()
    {
        if (Session["UserId"] == null)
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
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            PopulateNode(null, null);
        }
        if (hfCatId.Value != string.Empty)
        {
            int Id = Convert.ToInt32(hfCatId.Value);
            DataTable dtSreachProperty = Portal.ProductDetail.SelectProductDetailShowSearch(Id, 1);
            if (dtSreachProperty.Rows.Count > 0)
            {
                repProductDetail.DataSource = dtSreachProperty;
                repProductDetail.DataBind();
            }
        }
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
            TreeNode newNode = new TreeNode(category["Title"].ToString(), category["Id"].ToString());
            if (parentNode == null)
            {
                tvCatPro.Nodes.Add(newNode);
            }
            else
            {
                parentNode.ChildNodes.Add(newNode);
            }
            newNode.Collapse();
            if (catId.ToString() != category["Id"].ToString())
                BindTree(Convert.ToInt32(category["Id"].ToString()), subCategory, newNode);
        }
    }
    protected void btnSubmitSearch_Click(object sender, EventArgs e)
    {
        if (hfCatId.Value.Length > 0)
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
            if (xmlValue != string.Empty)
                xmlValue = "<root>" + xmlValue + "</root>";

            DataTable dt = SenfProducerProduct.ForModification(Convert.ToInt32(hfCatId.Value), Convert.ToInt32(Session["UserId"]), new object[] { "SearchProperty", xmlValue });
            ExportToExcel(dt);
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "گروه محصول را نتخاب نمایید"), true);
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
    protected void drpValueList_SelectedIndexChanged(object sender, EventArgs e)
    {
        DropDownList control = (DropDownList)sender;

        if (control.SelectedValue != "")
        {
            string st = "<root><it><Id>" + control.SelectedValue + "</Id></it></root>";
            bindDependence(Convert.ToInt32(control.ID), st);
        }
    }
    public void ExportToExcel(DataTable dt)
    {
        if (dt.Rows.Count > 0)
        {
            DataView view = new DataView(dt);
            DataTable dtQueryTable = view.ToTable(false, new string[] { "شناسه", "عنوان محصول", "دسته بندی محصول", "قیمت پیشنهادی", "لینک محصول در سایت تامین کننده", "قیمت شما به تومان", "درج قیمت بصورت توضیحی", "توضیحات اصلی کالا", "توضیحات فرعی کالا" });

            DataGrid dgGrid = new DataGrid();
            dgGrid.DataSource = dtQueryTable;
            dgGrid.DataBind();


            using (XLWorkbook wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt, "محصولات");

                Response.Clear();
                Response.Buffer = true;
                Response.Charset = "";
                string FileName = "Sheet" + DateTime.Now.Ticks + ".xlsx";
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                Response.AddHeader("content-disposition", "attachment;filename=" + FileName);
                using (MemoryStream MyMemoryStream = new MemoryStream())
                {
                    wb.SaveAs(MyMemoryStream);
                    MyMemoryStream.WriteTo(Response.OutputStream);
                    Response.Flush();
                    Response.End();
                }
            }

            //Response.Clear();
            //Response.Buffer = true;
            //Response.ClearContent();
            //Response.ClearHeaders();
            //Response.Charset = "";
            //string FileName = "Sheet" + DateTime.Now.Ticks + ".xlsx";
            //Response.AppendHeader("content-disposition", "attachment; filename=" + FileName);
            //Response.Cache.SetCacheability(HttpCacheability.NoCache);
            //Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

            //StringWriter strwritter = new StringWriter();
            //HtmlTextWriter htmltextwrtter = new HtmlTextWriter(strwritter);
            //dgGrid.GridLines = GridLines.Both;
            //dgGrid.HeaderStyle.Font.Bold = true;
            //dgGrid.RenderControl(htmltextwrtter);
            //Response.Write("<style> TABLE { Direction:rtl;border:dotted 1px #999; } " +
            //       "TD { border:dotted 1px #D5D5D5; text-align:center } </style>");
            //Response.Write(strwritter.ToString());
            //Response.OutputStream.Flush();
            //Response.OutputStream.Close();
            //Response.Flush();
            //Response.Close();
            //Response.End();
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "NoData", string.Format("fail('{0}')", "موردی یافت نشد. در صورتیکه اطلاعات شما بعنوان تامین کننده در سیستم ثبت شده است با مدیریت تماس بگیرید"), true);
    }
    protected void btnHidden_Click(object sender, EventArgs e)
    {
        PopulateNode(null, null);
        ScriptManager.RegisterStartupScript(this, this.GetType(), "showPop", "function pageLoad(){$find('ProdPopBehave').showPopup();}", true);
        ScriptManager.RegisterStartupScript(Page, typeof(Page), "bbb", "showProductPopup()", true);
    }
    protected void tvCatPro_SelectedNodeChanged(object sender, EventArgs e)
    {
        txtSelecedProduct.Text = tvCatPro.SelectedNode.Text;
        hfCatId.Value = tvCatPro.SelectedNode.Value.Split('-')[0];
        #region بایند مشخصات یک دسته بندی محصول
        int Id = Convert.ToInt32(hfCatId.Value);
        DataTable dtSreachProperty = Portal.ProductDetail.SelectProductDetailShowSearch(Id, 1);
        if (dtSreachProperty.Rows.Count > 0)
        {
            repProductDetail.DataSource = dtSreachProperty;
            repProductDetail.DataBind();
        }
        #endregion
    }
    protected void btnUpload_Click(object sender, EventArgs e)
    {
        try
        {
            string excelPath = Server.MapPath("~/Upload/FileUpload/Product/") + Path.GetFileName(FileUpload1.PostedFile.FileName);
            FileUpload1.SaveAs(excelPath);

            string conString = string.Empty;
            string extension = Path.GetExtension(FileUpload1.PostedFile.FileName);
            if ((extension == ".xls") || (extension == ".xlsx"))
            {
                switch (extension)
                {
                    case ".xls": //Excel 97-03
                        conString = ConfigurationManager.ConnectionStrings["Excel03ConString"].ConnectionString;
                        break;
                    case ".xlsx": //Excel 07 or higher
                        conString = ConfigurationManager.ConnectionStrings["Excel07+ConString"].ConnectionString;
                        break;
                }
                conString = string.Format(conString, excelPath);
                DataTable dtExcelData = new DataTable();
                try
                {
                    using (OleDbConnection excel_con = new OleDbConnection(conString))
                    {
                        excel_con.Open();
                        string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                        dtExcelData.Columns.AddRange(new DataColumn[8] { new DataColumn("شناسه", typeof(int)),
                        new DataColumn("عنوان محصول", typeof(string)),
                        new DataColumn("دسته بندی محصول", typeof(string)),
                        new DataColumn("لینک محصول در سایت تامین کننده", typeof(string)),
                        new DataColumn("قیمت شما به تومان", typeof(string)),
                        new DataColumn("درج قیمت بصورت توضیحی", typeof(string)),
                        new DataColumn("توضیحات اصلی کالا", typeof(string)),
                        new DataColumn("توضیحات فرعی کالا", typeof(string)) });

                        //using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT N''شناسه'' AS Id, N''عنوان محصول'' AS Title, N''دسته بندی محصول'' as CategoryTitle, N''لینک محصول در سایت تامین کننده'' as ProductLink, N''قیمت شما به تومان'' as PriceNum, N''درج قیمت بصورت توضیحی'' as PriceText, N''توضیحات اصلی کالا'' as MainDesc, N''توضیحات فرعی کالا'' as SecondDesc FROM[" + sheet1 + "]", excel_con))
                        using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM[" + sheet1 + "]", excel_con))
                        {
                            oda.Fill(dtExcelData);
                        }
                        excel_con.Close();
                    }
                    dtExcelData.Columns["شناسه"].ColumnName = "Id";
                    dtExcelData.Columns["عنوان محصول"].ColumnName = "Title";
                    dtExcelData.Columns["دسته بندی محصول"].ColumnName = "CategoryTitle";
                    dtExcelData.Columns["لینک محصول در سایت تامین کننده"].ColumnName = "ProductLink";
                    dtExcelData.Columns["قیمت شما به تومان"].ColumnName = "PriceNum";
                    dtExcelData.Columns["درج قیمت بصورت توضیحی"].ColumnName = "PriceTxt";
                    dtExcelData.Columns["توضیحات اصلی کالا"].ColumnName = "MainDesc";
                    dtExcelData.Columns["توضیحات فرعی کالا"].ColumnName = "SecondDesc";
                    dtExcelData.Columns.Remove("قیمت پیشنهادی");
                    DataRow Dr_Save = SenfProducerProduct.ChangeApplyForProduct(dtExcelData, Convert.ToInt32(Session["UserId"]));

                    if (Dr_Save != null)
                    {
                        if (Convert.ToBoolean(Dr_Save[0]))
                            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("fail('{0}')", "درخواست ثبت و اصلاح قیمت توسط شما ثبت شده است و پس از تایید مدیر در سایت قرار میگیرد"), true);
                        else
                            ScriptManager.RegisterStartupScript(Page, typeof(Page), "DBError", string.Format("fail('{0}')", Dr_Save["Msg"].ToString()), true);
                    }
                    else
                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  عملیات با مشکل مواجه شده است"), true);
                }
                catch (Exception ex)
                {
                    if (ex.Message.Contains("External table is not in the expected format"))
                    {
                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "OpenExelError", string.Format("fail('{0}')", "فایل اکسل باید با فرمت workbook ذخیر شود"), true);
                    }
                    else
                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "ExpTError", string.Format("fail('{0}')", "  عملیات با مشکل مواجه شده است"), true);
                }
            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "FormatError", string.Format("fail('{0}')", " فرمت فایل انتخابی اکسل (xls , xlsx ) نمی باشد"), true);
        }
        catch(Exception ex)
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "TotalError", string.Format("fail('{0}')", ex.Message), true);
        }
    }
}