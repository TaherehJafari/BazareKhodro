using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DevExpress.Web.ASPxTreeList;
using System.Collections;
using System.Data;
using DevExpress.Web;
using Portal;
using System.Web.Services;


public partial class Admin_AddBarcode : System.Web.UI.Page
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
            txtCount.Focus();
            BindDrpAdmin();
            BindCategory();
            if (rblSelect.Items[0].Selected)
            {
                divdynamic.Visible = true;
                divStatic.Visible = false;
            }
            else
            {
                divdynamic.Visible = false;
                divStatic.Visible = true;
            }
            if (Request.QueryString["Id"].Length > 0)
            {
                    divActive.Visible =  divdynamic.Visible =  divProduct.Visible = divStatic.Visible = divType.Visible = divTypeBarcode.Visible = false;
                    BindData();
                    
            
            }
                
        
        }
    }
   

    public void BindCategory()
    {
        if (Request.QueryString["IdParent"] == "null" || Request.QueryString["IdParent"] == null)
        {
            DataTable dtCategory = Portal.Product.SelectAllProductWithCat();
            if (dtCategory.Rows.Count > 0)
            {
                ASPxTreeView tvNodes = ddNodes.FindControl("tvNodes") as ASPxTreeView;
               
                CreateTreeViewNodesRecursive(dtCategory, tvNodes.Nodes, "0");
                //tvNodes.ExpandAll();
                


            }
        }

    }
    public void BindData()
    {
        DataTable dt = Barcode.SelectRow(Int32.Parse(Request.QueryString["Id"]));

        if (dt.Rows[0]["CustomerId"].ToString().Length==0)// به کاربر انتساب داده نشده
        {
            if (dt.Rows[0]["AdminId"] != null)
                drpAdmin.Value = dt.Rows[0]["AdminId"].ToString();
            divAdmin.Visible = true;
        }
        else
            divAdmin.Visible = false;

       
        ExpireDate.Text =Function.ConvertToShamsi(DateTime.Parse(dt.Rows[0]["ExpireDate"].ToString()));
        //int AdminId = Portal.Barcode.GetLastAdmin();
        //foreach (ListEditItem item in drpAdmin.Items)
        //{
        //    if (item.Value.ToString() == AdminId.ToString())
        //    {
        //        item.Selected = true;
        //        break;
        //    }
        //    else
        //        item.Selected = false;
        //}
    }
    private void CreateTreeViewNodesRecursive(DataTable table, TreeViewNodeCollection nodesCollection, string parentID)
    {
      
        
        for (int i = 0; i < table.Rows.Count; i++)
        {
            //
            if ((table.Rows[i]["IdParent"].ToString() == parentID) && (table.Rows[i]["type"].ToString() == "1"))
            {
                TreeViewNode node = new TreeViewNode(table.Rows[i]["Title"].ToString(), table.Rows[i]["ID"].ToString());
                
                nodesCollection.Add(node);
                //node.Expanded = true;
                //if (table.Rows[i]["type"].ToString() == "1")
                //  node.Enabled = false;
                //else
                //   node.Enabled = true;
            
                    CreateTreeViewNodesRecursive(table, node.Nodes, node.Name);
            }
        }
        
    }

   
    [WebMethod]
    public static bool CheckType(int Id)
    {
        DataTable dt = Category.SelectRow(Id);
        

        if (dt==null||dt.Rows.Count==0)

            return false;

        else
            return true;

        
    }
    protected void BindDrpAdmin()
    {
        DataTable Dt_admin = Portal.User.SelectAll(null, null, new object[] { "IdParent", Session["Admin"] });
        drpAdmin.DataSource = Dt_admin;
        drpAdmin.TextField = "FullName";
        drpAdmin.ValueField = "Id";
        drpAdmin.DataBind();
        drpAdmin.Items.Insert(0, new ListEditItem("انتخاب کنید", null));
        int AdminId = Portal.Barcode.GetLastAdmin();
        foreach (ListEditItem item in drpAdmin.Items)
        {
            if ((item.Value != null) && (item.Value.ToString() == AdminId.ToString()))
            {
                item.Selected = true;
                break;
            }
            else
                item.Selected = false;
        }

      

        ////////////////////////////////////////////////////////////////////////پر کردن با دسته یندی و محصولات

        //for (int i = 0; i < dtCategory.Rows.Count; i++)
        //{
        //    if (dtCategory.Rows[i]["IdParent"].ToString() == "0")
        //    {
        //        ListEditItem item = new ListEditItem();
        //        item.Text = dtCategory.Rows[i]["Title"].ToString();
        //        item.Value= dtCategory.Rows[i]["Id"].ToString();
        //        ASPxComboBox1.Items.Add(item);

        //    }


        //}
    }
    protected void btnGenerateBarcode_Click(object sender, EventArgs e)
    {
        RandomString  Barcode = new RandomString();
        if(rbltype.Items[0].Selected) //digit
        txtBarcode.Text = Barcode.number(16);
        else if(rbltype.Items[1].Selected)
            txtBarcode.Text = Barcode.Character(16);
        else
            txtBarcode.Text = Barcode.CharacterNumber(16);
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
        
    {

        DataRow Dr_Save = Barcode.InsertRow(Function.GetIntegerValue(txtCount.Text), Function.GetNullString(txtBarcode.Text), Function.ConvertToMiladi(ExpireDate.Text), Function.GetIntegerValue(drpProduct.Value), Function.GetIntegerValue(drpAdmin.Value), chActive.Checked, Int16.Parse(rbltype.SelectedValue), new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });
        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save[0]))
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", Dr_Save[1].ToString()), true);
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", Dr_Save[1].ToString()), true);

    }
    protected void rblSelect_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rblSelect.Items[0].Selected)
        {
            divdynamic.Visible = true;
            divStatic.Visible = false;
        }
        else
        {
            divdynamic.Visible = false;
            divStatic.Visible = true;
        }
    }


    protected void tvNodes_NodeClick(object source, TreeViewNodeEventArgs e)
    {
        DataTable dt_Product = Portal.Product.SelectAll(Convert.ToInt32(Session["Admin"]), null, null, new object[] { "CategoryId", e.Node.Name });
        drpProduct.DataSource = dt_Product;
        drpProduct.TextField = "Title";
        drpProduct.ValueField = "Id";
        drpProduct.DataBind();
        drpProduct.Items.Insert(0, new ListEditItem("انتخاب کنید", null));
        drpProduct.Items[0].Selected = true;
        ddNodes.Text = e.Node.Text;
       ddNodes.KeyValue = e.Node.Name;
        divProductshow.Visible = true;
        //    DataTable dt = Category.SelectRow( Int32.Parse(e.Node.Name.ToString()));
        //    if (dt == null || dt.Rows.Count == 0)
        //    {
        //        ddNodes.Text = e.Node.Text;
        //        ddNodes.KeyValue = e.Node.Name;
        //    }
        //    //int type = Int32.Parse(dr[0].ToString());
        //   // ddNodes.Text = e.Node.Text;
        //    //ddNodes.KeyValue = e.Node.Name;
        //    //if (type == 2)
        //    //{
        //    //    if (!bool.Parse(dr[1].ToString()))
        //    //    {
        //    //        BindDropDownPisition();
        //    //        BindGridBlock(e.Node.Text, Int32.Parse(e.Node.Name.ToString()));
        //    //        divBlock.Visible = true;
        //    //    }
        //    //    else
        //    //        divBlock.Visible = false;
        //    //}
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        DataTable dtCategory = Portal.Product.SelectAllProductWithCat();
        //TextBox TextBox1= ddNodes.FindControl("TextBox1") as TextBox;
        //DataTable dtResult = dtCategory.Select("Title LIKE '%" + TextBox1.Text + "%'").CopyToDataTable();
    }



    protected void ddNodes_ButtonClick(object source, ButtonEditClickEventArgs e)
    {
        DataTable dtCategory = Portal.Product.SelectAllProductWithCat();
    }

    //protected void tvNodes_NodeClick(object source, TreeViewNodeEventArgs e)
    //{

    //}

    protected void drpProduct_TextChanged(object sender, EventArgs e)
    {
        btnSubmit.Focus();
    }
}