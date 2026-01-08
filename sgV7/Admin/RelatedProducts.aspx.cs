using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Xml.Linq;

public partial class Admin_RelatedProducts : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["Admin"] == null)
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            return;
        }
        BindTree();
        if (!IsPostBack)
        {
            if (Request.QueryString["Id"] != "")
            {
                try
                {
                    hfCat.Value = Request["IdParent"].ToString() + "-" + Request["CIndex"].ToString() + "-" + Request["dIndex"].ToString();
                }
                catch(Exception ex) { }
                DataTable dr = Product.SelectRow(Convert.ToInt32(Request.QueryString["Id"].ToString()));
                if (dr.Rows.Count > 0 && dr.Rows[0]["TypeRelated"].ToString() != "")
                {
                    if (Convert.ToInt16(dr.Rows[0]["TypeRelated"].ToString()) == 1)
                    {
                        rdbList.SelectedValue = "1";
                        plcCustom.Visible = true;
                        plcSearch.Visible = false;
                        BindCheacked(treeList.Nodes);
                        SelectCheck(treeList.Nodes);
                    }
                    else
                    {
                        DataTable dt = RelatedProduct.SelectRelatedProduct(Convert.ToInt32(Request.QueryString["Id"].ToString()));

                        if (dt.Rows.Count > 0)
                        {
                            txtSearch.Text = dt.Rows[0]["SearchAdress"].ToString();
                            rdbList.SelectedValue = "2";
                            plcCustom.Visible = false;
                            plcSearch.Visible = true;

                        }
                    }
                }
            }
        }
    }

    public void BindTree()
    {

        int? Id = null;
        if (Request.QueryString["Id"] != "")
            Id = Convert.ToInt32(Request.QueryString["Id"]);

      
        treeList.DataSource = BoxSettings.SelectAllTable(null, 10);
        treeList.DataBind();
        PnlRelated.Style.Add("display", "Inline");
        if (Id != null)
            SelectCheck(treeList.Nodes);


    }
    //----------------------
    public void BindCheacked(DevExpress.Web.ASPxTreeList.TreeListNodeCollection nodes)
    {
        DataTable dt = RelatedProduct.SelectOnProduct(Convert.ToInt32(Request.QueryString["Id"]));

        foreach (DevExpress.Web.ASPxTreeList.TreeListNode item in nodes)
        {
            for (int i = 0; i < dt.Rows.Count; i++)
            {

                //  CheckBox chk1 = treeList.FindDataCellTemplateControl(item.Key, null, "ChbCheck") as CheckBox;
                if (item["ProductId"].ToString() == dt.Rows[i]["RelatedProductId"].ToString())
                // if (Convert.ToBoolean(item.GetValue("Check").ToString()) == true)
                {
                    item.Selected = true;
                }
            }
            if (item.HasChildren)
            {

                BindCheacked(item.ChildNodes);

            }



        }
    }
    //----------------------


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
                    // if (rdTypeBox.SelectedValue == "10")
                    category.Append("<Item><Id>" + item["ProductId"] + "</Id></Item>");
                    //else
                    //    category.Append("<Item><Id>" + item["Id"] + "</Id></Item>");
                }
        }
        return category;
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        StringBuilder product = new StringBuilder();
        int? cn = null;
        if (rdbList.SelectedValue == "1")
        {

            product.Append("<root>");
            SelectNode(treeList.Nodes, product);
            product.Append("</root>");
        }
        else if (rdbList.SelectedValue == "2")
        {
            Uri ur = new Uri(txtSearch.Text);

            XDocument doc = new XDocument();
            string param1 = HttpUtility.ParseQueryString(ur.Query).Get("Search");

            doc.Add(new XElement("root", new object[] { (param1 != null && param1 != "" ? param1.ToString().Split('/').Select(x => new XElement("it", new XElement("Id", x.Split('_')[1].ToString()))) : null), (HttpUtility.ParseQueryString(ur.Query).Get("SearchProduct") != null ? HttpUtility.ParseQueryString(ur.Query).Get("SearchProduct").ToString().Split('/').Select(x => new XElement("it", new XElement("Pd", x.Split('_')[1].ToString()))) : null) }));
            product.Append(doc.ToString().Replace("\n", "").Replace("\r", ""));
            cn = Convert.ToInt32(HttpUtility.ParseQueryString(ur.Query).Get("cn"));
        }

        //  BoxSettings.InsertTable(Convert.ToInt32(Dr_Save[2]), product.ToString(), Request.QueryString["Id"] == "" ? false : true);
        DataRow Dr_Save = RelatedProduct.InsertRow(Function.GetNotNullIntegerValue(Request.QueryString["Id"]), Function.GetNotNullIntegerValue(Session["Admin"]), 
            product.ToString(), cn, txtSearch.Text, Convert.ToInt16(rdbList.SelectedValue), new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });
        if (Dr_Save != null)
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
        }
    }
    protected void rdbList_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rdbList.SelectedValue == "1")
        {
            plcCustom.Visible = true;
            plcSearch.Visible = false;
        }
        else
            if (rdbList.SelectedValue == "2")
            {
                plcCustom.Visible = false;
                plcSearch.Visible = true;

            }
    }
}