using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using DevExpress.Web;
using System.IO;
using System.Web;
using System.Configuration;
using System.Data.OleDb;
using System.Data.SqlClient;

public partial class Admin_ProductModification : System.Web.UI.Page
{
    
    public bool ChecKUser()
    {
        if (Session["Admin"] == null)
        {
            Response.Redirect("~/Login.aspx", true);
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
        
        if (!ChecKUser())
            return;
        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 125))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 125);
                    ViewState.Add("Permission", dtpermisson);
                }
            }
        
            BindDropCategory();
            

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


    public void BindDropCategory()
    {
        if (Request.QueryString["IdParent"] == "null" || Request.QueryString["IdParent"] == null)
        {
            DataTable dtCategory = Category.SelectAll(null, null);
            if (dtCategory.Rows.Count > 0)
            {
                ASPxTreeView tvNodes = ddNodes.FindControl("tvNodes") as ASPxTreeView;
                CreateTreeViewNodesRecursive(dtCategory, tvNodes.Nodes, "0");
            }
        }
    }
    private void CreateTreeViewNodesRecursive(DataTable table, TreeViewNodeCollection nodesCollection, string parentID)
    {
        TreeViewNode node0 = new TreeViewNode("همه دسته بندی ها", "0");
        nodesCollection.Add(node0);

        for (int i = 0; i < table.Rows.Count; i++)
        {

            if (table.Rows[i]["IdParent"].ToString() == parentID)
            {
                TreeViewNode node = new TreeViewNode(table.Rows[i]["Title"].ToString(), table.Rows[i]["Id"].ToString());
                nodesCollection.Add(node);
                CreateTreeViewNodesRecursive(table, node.Nodes, node.Name);
            }
        }
    }
    protected void btnSubmitSearch_Click(object sender, EventArgs e)
    {
        if (ddNodes.KeyValue.ToString().Length > 0)
        {
            DataTable dt = Product.GetProductForModification(Int32.Parse(ddNodes.KeyValue.ToString()));
            BindDropCategory();
            ExportToExcel(dt);
           
        }
    }

    public void ExportToExcel(DataTable dt)
    {
        if (dt.Rows.Count > 0)
        {
            DataView view = new DataView(dt);
            DataTable dtQueryTable = view.ToTable(false, new string[] { "Id", "Title", "CategoryTitle", "ProductCount", "Price" });
            //dtQueryTable.Columns["Id"].ColumnName = "کد محصول ";
            //dtQueryTable.Columns["Title"].ColumnName = "عنوان محصول";
            //dtQueryTable.Columns["CategoryTitle"].ColumnName = "دسته بندی ";
            //dtQueryTable.Columns["ProductCount"].ColumnName = "تعداد";
            //dtQueryTable.Columns["Price"].ColumnName = "قیمت";

            DataGrid dgGrid = new DataGrid();
            dgGrid.DataSource = dtQueryTable;
            dgGrid.DataBind();

            Response.Clear();
            Response.Buffer = true;
            Response.ClearContent();
            Response.ClearHeaders();
            Response.Charset = "";
            string FileName = "Sheet" + DateTime.Now.Ticks + ".xls";
            StringWriter strwritter = new StringWriter();
            HtmlTextWriter htmltextwrtter = new HtmlTextWriter(strwritter);
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.ContentType = "application/vnd.ms-excel";
            Response.AddHeader("Content-Disposition", "attachment;filename=" + FileName);
            dgGrid.GridLines = GridLines.Both;
            dgGrid.HeaderStyle.Font.Bold = true;
            dgGrid.RenderControl(htmltextwrtter);
            Response.Write("<style> TABLE { Direction:rtl;border:dotted 1px #999; } " +
                   "TD { border:dotted 1px #D5D5D5; text-align:center } </style>");

            Response.Write(strwritter.ToString());
            Response.End();

        }
    }


    protected void Upload(object sender, EventArgs e)
    {
        DataRow Dr_Delete = Product.ProductModification_Delete();

        if (Dr_Delete != null)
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
                using (OleDbConnection excel_con = new OleDbConnection(conString))
                {
                    excel_con.Open();
                    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                    DataTable dtExcelData = new DataTable();


                    dtExcelData.Columns.AddRange(new DataColumn[5] { new DataColumn("Id", typeof(int)),
                new DataColumn("Title", typeof(string)),
                new DataColumn("CategoryTitle", typeof(string)),
                 new DataColumn("ProductCount", typeof(int)),
                  new DataColumn("Price", typeof(double))
            });

                    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                    {
                        oda.Fill(dtExcelData);
                    }
                    excel_con.Close();

                    string consString = ConfigurationManager.ConnectionStrings["Connection"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(consString))
                    {
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con))
                        {

                            sqlBulkCopy.DestinationTableName = "shop.ProductModification";


                            sqlBulkCopy.ColumnMappings.Add("Id", "Id");
                            sqlBulkCopy.ColumnMappings.Add("Title", "Title");
                            sqlBulkCopy.ColumnMappings.Add("CategoryTitle", "CategoryTitle");
                            sqlBulkCopy.ColumnMappings.Add("ProductCount", "ProductCount");
                            sqlBulkCopy.ColumnMappings.Add("Price", "Price");
                            con.Open();
                            sqlBulkCopy.WriteToServer(dtExcelData);
                            con.Close();
                        }
                    }
                }
                DataRow Dr_Save = Product.ChangeApplyForProduct();

                if (Dr_Save != null)
                {
                    if (Convert.ToBoolean(Dr_Save[0]))
                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("fail('{0}')", " اصلاح محصولات با موفقیت انجام شد"), true);
                    else
                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')')", "  عملیات با مشکل مواجه شده است"), true);
                }
                else
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  عملیات با مشکل مواجه شده است"), true);

            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("fail('{0}')", " فرمت فایل انتخابی اکسل (xls , xlsx ) نمی باشد"), true);
        }
    }

}