using DevExpress.Web.ASPxTreeList;
using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;


public partial class Admin_Concert_ShopProductAssignToReservationType : System.Web.UI.Page
{
    private static bool bind = true;
    private static int check = 0;
    public static int count = 0;
    private static int pageindex = 0;
    private static DataTable dtShopProduct;

    public void ChecKUser()
    {
        if (Session["Admin"] == null)
        {
            Response.Redirect("~/Admin/Login.aspx");

        }
    }
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ChecKUser();
        this.MasterPageFile = "../" + Session["Theme"].ToString();
    }
    protected void Page_Load(object sender, EventArgs e)
    {

        if (Session["Admin"] == null)
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            return;

        }

        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 94))
                    Response.Redirect("../NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 94);
                    ViewState.Add("Permission", dtpermisson);
                    if (!Check(27))
                        Response.Redirect("../NoAccess.aspx");


                }

            }
            
            check = 0;
            DataTable dt = ShopCategory.GetHallParentChild(new object[] { "HallTypeId", rblselectTypeHall.SelectedValue, "UserId", Int32.Parse(Session["Admin"].ToString()), "ManagerId", Int32.Parse(Session["Admin"].ToString()) });
            DataRow[] foundAuthors = dt.Select("ParentId = 0");
            if(foundAuthors.Count()>0)
            grdCategory.DataSource = foundAuthors.CopyToDataTable();
            grdCategory.DataBind();
            gvCustomers.DataSource = dt;
            gvCustomers.DataBind();
        }

       BindTree();
    }


    protected bool Check(int ButtonId)
    {
        if (bool.Parse(Session["IsSysAdmin"].ToString()))
            return true;
        bool ret = false;
        if (ViewState["Permission"] != null)
        {
            DataTable dtpermisson = (DataTable)ViewState["Permission"];

            IEnumerable<DataRow> query = from t in dtpermisson.AsEnumerable().Where(x => ((Int64)x["ButtonId"]).ToString() == ButtonId.ToString()) select t;
            if (query.Any())
            {
                ret = true;
            }
        }
        return ret;
    }

    public StringBuilder SelectNode(DevExpress.Web.ASPxTreeList.TreeListNodeCollection nodes, StringBuilder category, DataTable dt)
    {

        foreach (DevExpress.Web.ASPxTreeList.TreeListNode item in nodes)
        {


            int count = 0;
            int Price = 0;

            TextBox txtCount = treeList.FindDataCellTemplateControl(item.Key, treeList.Columns["Count"] as TreeListDataColumn, "txtCount") as TextBox;
            TextBox txtPrice = treeList.FindDataCellTemplateControl(item.Key, treeList.Columns["Price"] as TreeListDataColumn, "txtPrice") as TextBox;

            if (item.Level == 1 && item.HasChildren)
                category = SelectNode(item.ChildNodes, category, dt);

            if (item.Level == 2 && item.HasChildren)
                category = SelectNode(item.ChildNodes, category, dt);

            if (item.Level == 3)
            {
                if (item.Selected)
                {
                    category.Append("<Item>");
                    category.Append("<ShopProductId>" + item["CategoryId"] + "</ShopProductId>");
                    category.Append("<HallId>" + item["ProductId"] + "</HallId>");
                    category.Append("<HallSportInfoId></HallSportInfoId>");
                    category.Append("<HallSansId></HallSansId>");
                    category.Append("<HallSansDateId></HallSansDateId>");
                    if (txtCount != null && (txtCount.Text == "" || txtCount.Text == "0"))
                    {
                        if (item.ChildNodes[0].Selected)
                        {
                            txtCount = treeList.FindDataCellTemplateControl(item.ChildNodes[0].Key, treeList.Columns["Count"] as TreeListDataColumn, "txtCount") as TextBox;
                            if (txtCount == null || txtCount.Text == "" || txtCount.Text == "0")
                                break;

                        }
                    }
                    if (txtCount != null)
                    {
                        count = Int32.Parse(txtCount.Text);
                        category.Append("<Count>" + count.ToString() + "</Count>");
                    }
                    if (txtPrice != null && (txtPrice.Text == "" || txtPrice.Text == "0"))
                    {
                        if (item.ChildNodes[0].Selected)
                        {
                            txtPrice = treeList.FindDataCellTemplateControl(item.ChildNodes[0].Key, treeList.Columns["Price"] as TreeListDataColumn, "txtPrice") as TextBox;
                            if (txtPrice == null || txtPrice.Text == "" || txtPrice.Text == "0")
                                break;

                        }
                    }
                    if (txtPrice != null)
                    {
                        Price = Int32.Parse(txtPrice.Text);
                        category.Append("<Price>" + Price.ToString() + "</Price>");
                    }
                    category.Append("</Item>");
                }
                else if (item.HasChildren)
                {

                    category = SelectNode(item.ChildNodes, category, dt);

                }
            }
            else if (item.Level == 4)//hallsport
            {
                if (item.Selected)
                {
                    category.Append("<Item>");
                    category.Append("<ShopProductId>" + item["CategoryId"] + "</ShopProductId>");
                    category.Append("<HallId>" + item.ParentNode["ProductId"] + "</HallId>");
                    category.Append("<HallSportInfoId>" + item["ProductId"] + "</HallSportInfoId>");
                    category.Append("<HallSansId></HallSansId>");
                    category.Append("<HallSansDateId></HallSansDateId>");
                    if (txtCount != null && (txtCount.Text == "" || txtCount.Text == "0"))
                        break;
                    if (txtCount != null)
                    {
                        count = Int32.Parse(txtCount.Text);
                        category.Append("<Count>" + count.ToString() + "</Count>");

                    }
                    if (txtPrice != null && (txtPrice.Text == "" || txtPrice.Text == "0"))
                        break;
                    if (txtPrice != null)
                    {
                        Price = Int32.Parse(txtPrice.Text);
                        category.Append("<Price>" + Price.ToString() + "</Price>");

                    }
                    category.Append("</Item>");
                }
                else if (item.HasChildren)
                {

                    category = SelectNode(item.ChildNodes, category, dt);

                }
            }
            else if (item.Level == 5)//Hallsans
            {
                if (item.Selected)
                {
                    category.Append("<Item>");
                    category.Append("<ShopProductId>" + item["CategoryId"] + "</ShopProductId>");
                    category.Append("<HallId>" + item.ParentNode.ParentNode["ProductId"] + "</HallId>");
                    category.Append("<HallSportInfoId>" + item.ParentNode["ProductId"] + "</HallSportInfoId>");
                    category.Append("<HallSansId>" + item["ProductId"] + "</HallSansId>");
                    category.Append("<HallSansDateId></HallSansDateId>");
                    if (txtCount != null && (txtCount.Text == "" || txtCount.Text == "0"))
                        break;
                    if (txtCount != null)
                    {
                        count = Int32.Parse(txtCount.Text);
                        category.Append("<Count>" + count.ToString() + "</Count>");

                    }
                    if (txtPrice != null && (txtPrice.Text == "" || txtPrice.Text == "0"))
                        break;
                    if (txtPrice != null)
                    {
                        Price = Int32.Parse(txtPrice.Text);
                        category.Append("<Price>" + Price.ToString() + "</Price>");

                    }
                    category.Append("</Item>");
                }
                else if (item.HasChildren)
                {

                    category = SelectNode(item.ChildNodes, category, dt);

                }
            }
            else if (item.Level == 6)//HallsansDate
            {
                if (item.Selected)
                {
                    category.Append("<Item>");
                    category.Append("<ShopProductId>" + item["CategoryId"] + "</ShopProductId>");
                    category.Append("<HallId>" + item.ParentNode.ParentNode.ParentNode["ProductId"] + "</HallId>");
                    category.Append("<HallSportInfoId>" + item.ParentNode.ParentNode["ProductId"] + "</HallSportInfoId>");
                    category.Append("<HallSansId>" + item.ParentNode["ProductId"] + "</HallSansId>");
                    category.Append("<HallSansDateId>" + item["ProductId"] + "</HallSansDateId>");
                    if (txtCount != null && (txtCount.Text == "" || txtCount.Text == "0"))
                        break;
                    if (txtCount != null)
                    {
                        count = Int32.Parse(txtCount.Text);
                        category.Append("<Count>" + count.ToString() + "</Count>");

                    }

                    if (txtPrice != null && (txtPrice.Text == "" || txtPrice.Text == "0"))
                        break;
                    if (txtPrice != null)
                    {
                        Price = Int32.Parse(txtPrice.Text);
                        category.Append("<Price>" + Price.ToString() + "</Price>");

                    }

                    category.Append("</Item>");
                }
                else if (item.HasChildren)
                {

                    category = SelectNode(item.ChildNodes, category, dt);

                }
            }



        }
        return category;
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        BindTree();
    }
    protected void btnInsPermission_Click(object sender, EventArgs e)
    {
        //int? EventId = null;
        //if (Request.QueryString["EventId"] != null)
        //    EventId = Int32.Parse(Request.QueryString["EventId"]);
        //DataTable dt = AccsessSellerChairType.SelectAll(Int32.Parse(ViewState["UserId"].ToString()));
        //StringBuilder product = new StringBuilder();

        //product.Append("<root>");
        //SelectNode(treeList.Nodes, product,dt);
        //product.Append("</root>");
        //AccsessSellerChairType.DeleteRow(Int32.Parse(ViewState["UserId"].ToString()), EventId);
        //try
        //{
        //    XmlDocument doc = new XmlDocument();
        //    doc.LoadXml(product.ToString());

        //    XmlNodeList itemNodesimg = doc.SelectNodes("//root/Event/Id");

        //    XmlNodeList itemNodes = doc.SelectNodes("//root/Item");
        //    foreach (XmlNode itemNode in itemNodes)
        //    {
        //        XmlNode EventNode = itemNode.SelectSingleNode("Event");
        //        XmlNode EventDayNode = itemNode.SelectSingleNode("EventDay");
        //        XmlNode BlockNode = itemNode.SelectSingleNode("Block");
        //        XmlNode ChairTypeNode = itemNode.SelectSingleNode("ChairType");
        //        XmlNode OffNode = itemNode.SelectSingleNode("Off");
        //        XmlNode CountNode = itemNode.SelectSingleNode("Count");
        //        XmlNode Allow = itemNode.SelectSingleNode("Allow");
        //        int? CountTicket = null;
        //        if (CountNode.FirstChild != null)
        //            if (CountNode.FirstChild.Value.ToString() != "null")
        //            CountTicket = int.Parse(CountNode.FirstChild.Value);

        //        AccsessSellerChairType.InsertRow(Int32.Parse(EventNode.FirstChild.Value.ToString()), Int32.Parse(EventDayNode.FirstChild.Value.ToString()), Int32.Parse(BlockNode.FirstChild.Value.ToString()),null, Int32.Parse(ChairTypeNode.FirstChild.Value.ToString()),null,null, Int32.Parse(OffNode.FirstChild.Value.ToString()), CountTicket, Int32.Parse(ViewState["UserId"].ToString()), bool.Parse(Allow.FirstChild.Value.ToString()));



        //    }
        //    divshowAccess.Visible = false;
        //    bind = true;
        //}
        //catch (Exception ex)
        //{

        //}
    }

    public void BindTree()
    {
        DataTable dt = ShopCategory.GetHallParentChild(new object[] { "HallTypeId", rblselectTypeHall.SelectedValue, "UserId", Int32.Parse(Session["Admin"].ToString()), "ManagerId", Int32.Parse(Session["Admin"].ToString()) });
        treeList.DataSource = dt;
        treeList.DataBind();
        check++;

        DataTable dtaccess = ShopProductAssignToReservationType.SelectAll(byte.Parse(rblselectTypeHall.SelectedValue));
        //if (check == 2)
            SelectCheck(treeList.Nodes, dtaccess);
        UpdatePanel3.Update();
    }
    protected void btnInsAssign_Click(object sender, EventArgs e)
    {
        int? HallId = null;
        if (Request.QueryString["HallId"] != null)
            HallId = Int32.Parse(Request.QueryString["HallId"]);

        DataTable dt = null;// AccsessSellerChairType.SelectAll(Int32.Parse(ViewState["UserId"].ToString()), new object[] { "HallId", HallId });
        StringBuilder product = new StringBuilder();

        product.Append("<root>");
        SelectNode(treeList.Nodes, product, dt);
        product.Append("</root>");
        int CountHallId = Regex.Matches(product.ToString(), "HallId").Count;
        int Countcnt = Regex.Matches(product.ToString(), "Count").Count;

        ShopProductAssignToReservationType.InsertRow(new object[] { "Data", product.ToString(), "HallType", rblselectTypeHall.SelectedValue });
        ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("fail('{0}')", "انتصاب خدمات با موفقیت انجام شد ."), true);
        treeList.CollapseAll();
        //product.Append("<root>");
        //bool Errore = false;
        //for (int i = 0; i < grdCategory.Rows.Count; i++)
        //{
        //    GridViewRow shopcategory = grdCategory.Rows[i];
        //    CheckBox chShopCategory = shopcategory.FindControl("chShopCategory") as CheckBox;
        //    Label lblShopCategory = shopcategory.FindControl("lblId") as Label;
        //    GridView grdshopProduct = shopcategory.FindControl("grdShopProduct") as GridView;
        //    if (chShopCategory.Checked)
        //    {
        //        for (int j = 0; j < grdshopProduct.Rows.Count; j++)
        //        {
        //            GridViewRow shopProduct = grdshopProduct.Rows[j];
        //            Label lblshopId = shopProduct.FindControl("lblshopId") as Label;
        //            Label lblProductIdShop = shopProduct.FindControl("lblProductIdShop") as Label;
        //            CheckBox chShopProduct = shopProduct.FindControl("chShopProduct") as CheckBox;
        //            GridView grdHall = shopProduct.FindControl("grdHall") as GridView;
        //            if (chShopProduct.Checked)
        //            {

        //                for (int k = 0; k < grdHall.Rows.Count; k++)
        //                {
        //                    GridViewRow Hallrow = grdHall.Rows[k];
        //                    Label lblHallId = Hallrow.FindControl("lblHallId") as Label;
        //                    Label lblProductIdHall = Hallrow.FindControl("lblProductIdHall") as Label;
        //                    GridView grdHallSportInfo = Hallrow.FindControl("grdHallSport") as GridView;
        //                    CheckBox chForAllHallSport = Hallrow.FindControl("chForAllHallSport") as CheckBox;
        //                    CheckBox chHall = Hallrow.FindControl("chHall") as CheckBox;
        //                    TextBox txtHallCount = Hallrow.FindControl("txtHallCount") as TextBox;
        //                    TextBox txtHallPrice = Hallrow.FindControl("txtHallPrice") as TextBox;
        //                    string CountItem = txtHallCount.Text.Replace(",", "");
        //                    string PriceItem = txtHallPrice.Text.Replace(",", "");
        //                    if (chHall.Checked)
        //                    {
        //                        if (chForAllHallSport.Checked)//برای کلیه بازه های زمانی && Int32.Parse(CountItem) >0 && Int32.Parse(PriceItem)>0
        //                        {
        //                            product.Append("<Item>");
        //                            product.Append("<ShopProductId>" + lblProductIdShop.Text + "</ShopProductId>");
        //                            product.Append("<HallId>" + lblProductIdHall.Text + "</HallId>");
        //                            product.Append("<HallSportInfoId></HallSportInfoId>");
        //                            product.Append("<HallSansId></HallSansId>");
        //                            product.Append("<HallSansDateId></HallSansDateId>");
        //                            product.Append("<Count>" + txtHallCount.Text.Replace(",", "") + "</Count>");
        //                            product.Append("<Price>" + txtHallPrice.Text.Replace(",", "") + "</Price>");
        //                            product.Append("</Item>");
        //                            for (int m = 0; m < grdHallSportInfo.Rows.Count; m++)
        //                            {
        //                                GridViewRow HallSportrow = grdHallSportInfo.Rows[m];
        //                                Label lblHallSportId = HallSportrow.FindControl("lblHallSportId") as Label;
        //                                GridView grdHallSans = HallSportrow.FindControl("grdHallSans") as GridView;
        //                                CheckBox chHallSport = HallSportrow.FindControl("chHallSport") as CheckBox;
        //                                TextBox txtHallSportCount = HallSportrow.FindControl("txtHallSportCount") as TextBox;
        //                                TextBox txtHallSportPrice = HallSportrow.FindControl("txtHallSportPrice") as TextBox;
        //                                chHallSport.Checked = true;
        //                                txtHallSportCount.Text = CountItem;
        //                                txtHallSportPrice.Text = PriceItem;
        //                                if (chHallSport.Checked)
        //                                {
        //                                    product.Append("<HallId>" + lblshopId.Text + "</HallId>");
        //                                    for (int n = 0; n < grdHallSans.Rows.Count; n++)
        //                                    {
        //                                        GridViewRow HallSansrow = grdHallSans.Rows[n];
        //                                        Label lblHallSansId = HallSansrow.FindControl("lblHallSansId") as Label;
        //                                        GridView grdHallSansDate = HallSansrow.FindControl("grdHallSansDate") as GridView;
        //                                        CheckBox chHalSans = HallSansrow.FindControl("chHalSans") as CheckBox;
        //                                        TextBox txtHallSansCount = HallSansrow.FindControl("txtHallSansCount") as TextBox;
        //                                        TextBox txtHallSansPrice = HallSansrow.FindControl("txtHallSansPrice") as TextBox;
        //                                        chHallSport.Checked = true;
        //                                        txtHallSansCount.Text = CountItem;
        //                                        txtHallSansPrice.Text = PriceItem;
        //                                        chHalSans.Checked = true;
        //                                        if (chHalSans.Checked)
        //                                        {
        //                                            for (int q = 0; q < grdHallSansDate.Rows.Count; q++)
        //                                            {
        //                                                GridViewRow HallSansDaterow = grdHallSansDate.Rows[q];
        //                                                CheckBox chHallSansDate = HallSansDaterow.FindControl("chHallSansDate") as CheckBox;
        //                                                TextBox txtHallSansDateCount = HallSansDaterow.FindControl("txtHallSansDateCount") as TextBox;
        //                                                TextBox txtHallSansDatePrice = HallSansDaterow.FindControl("txtHallSansDatePrice") as TextBox;
        //                                                chHallSansDate.Checked = true;
        //                                                txtHallSansDateCount.Text = CountItem;
        //                                                txtHallSansDatePrice.Text = PriceItem;
        //                                            }
        //                                        }
        //                                    }
        //                                }
        //                            }
        //                        }
        //                        else //بازه زمانی های انتخاب شده
        //                        {


        //                            for (int m = 0; m < grdHallSportInfo.Rows.Count; m++)
        //                            {
        //                                GridViewRow HallSportrow = grdHallSportInfo.Rows[m];
        //                                Label lblHallSportId = HallSportrow.FindControl("lblHallSportId") as Label;
        //                                Label lblProductIdHallSport = HallSportrow.FindControl("lblProductIdHallSport") as Label;
        //                                GridView grdHallSans = HallSportrow.FindControl("grdHallSans") as GridView;
        //                                CheckBox chHallSport = HallSportrow.FindControl("chHallSport") as CheckBox;
        //                                CheckBox chForAllHallSans = HallSportrow.FindControl("chForAllHallSans") as CheckBox;
        //                                TextBox txtHallSportCount = HallSportrow.FindControl("txtHallSportCount") as TextBox;
        //                                TextBox txtHallSportPrice = HallSportrow.FindControl("txtHallSportPrice") as TextBox;
        //                                if (chHallSport.Checked)
        //                                {

        //                                    if (chForAllHallSans.Checked)//برای کلیه سانس ها && Int32.Parse(CountItem) > 0 && Int32.Parse(PriceItem) > 0
        //                                    {
        //                                        product.Append("<Item>");
        //                                        product.Append("<ShopProductId>" + lblProductIdShop.Text + "</ShopProductId>");
        //                                        product.Append("<HallId>" + lblProductIdHall.Text + "</HallId>");
        //                                        product.Append("<HallSportInfoId>" + lblProductIdHallSport.Text + "</HallSportInfoId>");
        //                                        product.Append("<HallSansId></HallSansId>");
        //                                        product.Append("<HallSansDateId></HallSansDateId>");
        //                                        product.Append("<Count>" + txtHallSportCount.Text.Replace(",", "") + "</Count>");
        //                                        product.Append("<Price>" + txtHallSportPrice.Text.Replace(",", "") + "</Price>");
        //                                        product.Append("</Item>");
        //                                        string CountItemHallSport = txtHallSportCount.Text.Replace(",", "");
        //                                        string PriceItemHallSport = txtHallSportPrice.Text.Replace(",", "");

        //                                    }
        //                                    else
        //                                    {


        //                                        for (int n = 0; n < grdHallSans.Rows.Count; n++)
        //                                        {
        //                                            GridViewRow HallSansrow = grdHallSans.Rows[n];
        //                                            Label lblHallSansId = HallSansrow.FindControl("lblHallSansId") as Label;
        //                                            Label lblProductIdHallSans = HallSansrow.FindControl("lblProductIdHallSans") as Label;
        //                                            CheckBox chHalSans = HallSansrow.FindControl("chHalSans") as CheckBox;
        //                                            CheckBox chForAllHallSansDate = HallSansrow.FindControl("chForAllHallSansDate") as CheckBox;
        //                                            TextBox txtHallSansCount = HallSansrow.FindControl("txtHallSansCount") as TextBox;
        //                                            TextBox txtHallSansPrice = HallSansrow.FindControl("txtHallSansPrice") as TextBox;
        //                                            if (chHalSans.Checked)
        //                                            {
        //                                                if (chForAllHallSansDate.Checked)//برای کلیه تاریخ ها && Int32.Parse(CountItem) > 0 && Int32.Parse(PriceItem) > 0
        //                                                {
        //                                                    product.Append("<Item>");
        //                                                    product.Append("<ShopProductId>" + lblProductIdShop.Text + "</ShopProductId>");
        //                                                    product.Append("<HallId>" + lblProductIdHall.Text + "</HallId>");
        //                                                    product.Append("<HallSportInfoId>" + lblProductIdHallSport.Text + "</HallSportInfoId>");
        //                                                    product.Append("<HallSansId>" + lblProductIdHallSans.Text + "</HallSansId>");
        //                                                    product.Append("<HallSansDateId></HallSansDateId>");
        //                                                    product.Append("<Count>" + txtHallSansCount.Text.Replace(",", "") + "</Count>");
        //                                                    product.Append("<Price>" + txtHallSansPrice.Text.Replace(",", "") + "</Price>");
        //                                                    product.Append("</Item>");
        //                                                    string CountItemHallSansDate = txtHallSansPrice.Text.Replace(",", "");
        //                                                    string PriceItemHallSansDate = txtHallSansPrice.Text.Replace(",", "");

        //                                                }
        //                                                else
        //                                                {


        //                                                    for (int o = 0; o < grdHallSans.Rows.Count; o++)
        //                                                    {
        //                                                        GridViewRow HallSansDaterow = grdHallSans.Rows[o];
        //                                                        Label lblHallSansDateId = HallSansDaterow.FindControl("lblHallSansDateId") as Label;
        //                                                        Label lblProductIdHallSansDate = HallSansDaterow.FindControl("lblProductIdHallSansDate") as Label;
        //                                                        GridView grdHallSansDate = HallSansDaterow.FindControl("grdHallSansDate") as GridView;
        //                                                        CheckBox chHallSansDate = HallSansDaterow.FindControl("chHallSansDate") as CheckBox;
        //                                                        TextBox txtHallSansDateCount = HallSansDaterow.FindControl("txtHallSansDateCount") as TextBox;
        //                                                        TextBox txtHallSansDatePrice = HallSansDaterow.FindControl("txtHallSansDatePrice") as TextBox;
        //                                                        if (chHallSansDate.Checked)
        //                                                        {
        //                                                            product.Append("<Item>");
        //                                                            product.Append("<ShopProductId>" + lblProductIdShop.Text + "</ShopProductId>");
        //                                                            product.Append("<HallId>" + lblProductIdHall.Text + "</HallId>");
        //                                                            product.Append("<HallSportInfoId>" + lblProductIdHallSport.Text + "</HallSportInfoId>");
        //                                                            product.Append("<HallSansId>" + lblProductIdHallSans.Text + "</HallSansId>");
        //                                                            product.Append("<HallSansDateId>" + lblProductIdHallSansDate.Text + "</HallSansDateId>");
        //                                                            product.Append("<Count>" + txtHallSansDateCount.Text.Replace(",", "") + "</Count>");
        //                                                            product.Append("<Price>" + txtHallSansDatePrice.Text.Replace(",", "") + "</Price>");
        //                                                            product.Append("</Item>");
        //                                                        }
        //                                                    }
        //                                                }
        //                                            }
        //                                        }
        //                                    }
        //                                }
        //                            }
        //                        }
        //                    }

        //                }

        //            }

        //        }
        //    }

        //}
        //product.Append("</root>");

        //ShopProductAssignToReservationType.InsertRow(new object[] { "Data", product.ToString(), "HallType", rblselectTypeHall.SelectedValue });
        ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("fail('{0}')", "انتصاب خدمات با موفقیت انجام شد ."), true);

    }

    public void SelectCheck(DevExpress.Web.ASPxTreeList.TreeListNodeCollection nodes, DataTable dt)
    {


        foreach (DevExpress.Web.ASPxTreeList.TreeListNode item in nodes)
        {

            TextBox txtCount = treeList.FindDataCellTemplateControl(item.Key, treeList.Columns["Count"] as TreeListDataColumn, "txtCount") as TextBox;


            if (item["Type"].ToString() == "3")//HallId
            {
                if (dt.Rows.Count > 0)
                {
                    DataRow[] foundAuthors = dt.Select("HallId = '" + item.GetValue("ProductId").ToString() + "' and ShopProductId='" + item.GetValue("CategoryId").ToString() + "'");
                    if (foundAuthors.Length != 0)
                    {
                        item.Selected = true;

                        if (item.HasChildren)
                        {
                            SelectCheck(item.ChildNodes, foundAuthors.CopyToDataTable());

                        }

                    }
                    else

                        item.Selected = false;
                }
                else
                    item.Selected = false;


            }
            else if (item["Type"].ToString() == "4") //HallSportId
            {
                if (dt.Rows.Count > 0)
                {
                    DataRow[] foundAuthors = dt.Select(" (HallSportInfoId = '" + item.GetValue("ProductId").ToString() + "'" + "  and  HallId = '" + item.ParentNode.GetValue("ProductId").ToString() + "'" + " and ShopProductId='" + item.GetValue("CategoryId").ToString() + "' ) or (HallSportInfoId = '0'" + "  and  HallId = '" + item.ParentNode.GetValue("ProductId").ToString() + "'" + " and ShopProductId='" + item.GetValue("CategoryId").ToString() + "' )");
                    if (foundAuthors.Length != 0)
                    {
                        item.Selected = true;
                        if (item.HasChildren)
                        {
                            SelectCheck(item.ChildNodes, foundAuthors.CopyToDataTable());

                        }
                    }
                    else

                        item.Selected = false;

                }
                else

                    item.Selected = false;

            }
            else if (item["Type"].ToString() == "5")//HallSansId
            {
                if (dt.Rows.Count > 0)
                {
                    DataRow[] foundAuthors = dt.Select("( HallSansId = '" + item.GetValue("ProductId").ToString() + "'" + " and HallSportInfoId = '" + item.ParentNode.GetValue("ProductId").ToString() + "'" + "  and  HallId = '" + item.ParentNode.ParentNode.GetValue("ProductId").ToString() + "'" + " and ShopProductId='" + item.GetValue("CategoryId").ToString() + "') or (HallSansId ='0' and ( " + "HallSportInfoId = '" + item.ParentNode.GetValue("ProductId").ToString() + "' or HallSportInfoId='0' )" + "  and  HallId = '" + item.ParentNode.ParentNode.GetValue("ProductId").ToString() + "'" + " and ShopProductId='" + item.GetValue("CategoryId").ToString() + "')");
                    if (foundAuthors.Length != 0)
                    {
                        item.Selected = true;
                        if (item.HasChildren)
                        {
                            SelectCheck(item.ChildNodes, foundAuthors.CopyToDataTable());

                        }
                    }
                    else

                        item.Selected = false;
                }
                else
                    item.Selected = false;



            }
            else if (item["Type"].ToString() == "6")//HallSansDate
            {
                if (dt.Rows.Count > 0)
                {

                    DataRow[] foundAuthors = dt.Select("( HallSansDate = '" + item.GetValue("ProductId").ToString() + "'" + " and HallSansId = '" + item.ParentNode.GetValue("ProductId").ToString() + "'" + " and HallSportInfoId = '" + item.ParentNode.ParentNode.GetValue("ProductId").ToString() + "'" + "  and  HallId = '" + item.ParentNode.ParentNode.ParentNode.GetValue("ProductId").ToString() + "'" + " and ShopProductId='" + item.GetValue("CategoryId").ToString() + "') or ( HallSansDate = '0' " + " and (HallSansId = '" + item.ParentNode.GetValue("ProductId").ToString() + "' or HallSansId='0' )" + " and (HallSportInfoId = '" + item.ParentNode.ParentNode.GetValue("ProductId").ToString() + "' or HallSportInfoId='0' ) " + "  and  HallId = '" + item.ParentNode.ParentNode.ParentNode.GetValue("ProductId").ToString() + "'" + " and ShopProductId='" + item.GetValue("CategoryId").ToString() + "')");
                    if (foundAuthors.Length != 0)
                    {
                        item.Selected = true;

                    }
                    else

                        item.Selected = false;
                }
                else
                    item.Selected = false;


            }
            else if (item.HasChildren)
            {
                SelectCheck(item.ChildNodes, dt);

            }

        }
    }


    protected void treeList_HtmlDataCellPrepared(object sender, TreeListHtmlDataCellEventArgs e)
    {
        TextBox txtCount = treeList.FindDataCellTemplateControl(e.NodeKey, treeList.Columns["Count"] as TreeListDataColumn, "txtCount") as TextBox;
        TextBox txtPrice = treeList.FindDataCellTemplateControl(e.NodeKey, treeList.Columns["Price"] as TreeListDataColumn, "txtPrice") as TextBox;
        string type = treeList.FindNodeByKeyValue(e.NodeKey).GetValue("Type").ToString();
        if ((txtCount != null) && (type == "1" || type == "2"))
            txtCount.Visible = false;

        if ((txtPrice != null) && (type == "1" || type == "2"))
            txtPrice.Visible = false;
       
         DataTable dt = ShopProductAssignToReservationType.SelectAll(byte.Parse(rblselectTypeHall.SelectedValue));
        if (type == "3")
        {

            foreach (DataRow row in dt.Rows)
            {
                if ((row["HallId"].ToString() == e.GetValue("ProductId").ToString()) && (row["ShopProductId"].ToString() == e.GetValue("CategoryId").ToString()) && (row["HallSportInfoId"].ToString() == "0"))
                {
                    txtCount.Text = row["Count"].ToString();
                    txtPrice.Text = row["Price"].ToString();

                }
            }
        }
        else if (type == "4") //HallSportId
        {
            foreach (DataRow row in dt.Rows)
            {
                if ((row["HallId"].ToString() == e.GetValue("HallId").ToString()) && (row["ShopProductId"].ToString() == e.GetValue("CategoryId").ToString()) && ((row["HallSportInfoId"].ToString() != "0") && row["HallSportInfoId"].ToString() == e.GetValue("ProductId").ToString()) && (row["HallSansId"].ToString() == "0")) // && row["HallSansId"].ToString() == "0"
                {
                    txtCount.Text = row["Count"].ToString();
                    txtPrice.Text = row["Price"].ToString();
                }
            }


        }

        else if (type == "5") //HallSansId
        {
            //foreach (DataRow row in dt.Rows)////////////////////////////////////////
            //{
            //    if ((row["HallId"].ToString() == e.GetValue("HallId").ToString()) && (row["ShopProductId"].ToString() == e.GetValue("CategoryId").ToString()) && row["HallSportInfoId"].ToString() != "0" && row["HallSportInfoId"].ToString() == e.GetValue("HallSportId").ToString() && row["HallSansId"].ToString() != "0" && row["HallSansId"].ToString() == e.GetValue("ProductId").ToString() && row["HallSansDate"].ToString() == "0")//&& (row["HallSansId"].ToString() == "0" || row["HallSansId"].ToString() == e.GetValue("HallSansId").ToString()) && row["HallSansDate"].ToString() == "0"
            //    {
            //        txtCount.Text = row["Count"].ToString();
            //        txtPrice.Text = row["Price"].ToString();
            //    }
            //}


        }
        else if (type == "6") //Hallsansdate
        {
            foreach (DataRow row in dt.Rows)
            {
                if ((row["HallId"].ToString() == e.GetValue("HallId").ToString()) && (row["ShopProductId"].ToString() == e.GetValue("CategoryId").ToString()) && ((row["HallSportInfoId"].ToString() == "0") || row["HallSportInfoId"].ToString() == e.GetValue("HallSportId").ToString()) && (row["HallSansId"].ToString() == "0" || row["HallSansId"].ToString() == e.GetValue("HallSansId").ToString()) && (row["HallSansDate"].ToString() == e.GetValue("ProductId").ToString()))
                {
                    txtCount.Text = row["Count"].ToString();
                    txtPrice.Text = row["Price"].ToString();
                }
            }


        }

    }

    protected void rblselectTypeHall_SelectedIndexChanged(object sender, EventArgs e)
    {

       BindTree();
        check = 0;
        //dtShopProduct = ShopCategory.GetHallParentChild(new object[] { "HallTypeId", rblselectTypeHall.SelectedValue, "UserId", Int32.Parse(Session["Admin"].ToString()), "ManagerId", Int32.Parse(Session["Admin"].ToString()) });
        //DataRow[] foundAuthors = dtShopProduct.Select("ParentId = 0");
        //if (foundAuthors.Count() > 0)
        //    grdCategory.DataSource = foundAuthors.CopyToDataTable();
        //grdCategory.DataBind();
        //gvCustomers.DataSource = foundAuthors.CopyToDataTable();
        //gvCustomers.DataBind();
        treeList.CollapseAll();
    }
    protected void grdCategory_DataBound(object sender, EventArgs e)
    {
        //if (dtShopProduct != null)
        //{
            
        //        for (int i = 0; i < grdCategory.Rows.Count; i++)
        //        {
        //            Label lblId = (Label)(grdCategory.Rows[i].FindControl("lblId"));
        //            Label lblParentId = (Label)(grdCategory.Rows[i].FindControl("lblParentId"));
        //            GridView grvShopProduct = (GridView)(grdCategory.Rows[i].FindControl("grdShopProduct"));
        //            DataRow[] foundAuthors = dtShopProduct.Select("ParentId =" + lblId.Text.ToString());
        //             if (foundAuthors.Count() > 0)
        //            //if (!IsPostBack || grvShopProduct.Rows.Count==0)
        //            //{
        //                grvShopProduct.DataSource = foundAuthors.CopyToDataTable();
        //                grvShopProduct.DataBind();
        //           // }



        //        }
            
        //}
    }
    protected void grdShopProduct_DataBound(object sender, EventArgs e)
    {
        GridView grdShopProduct = (GridView)sender;
        if (dtShopProduct != null)
        {
          
                for (int i = 0; i < grdShopProduct.Rows.Count; i++)
                {
                    Label lblshopId = (Label)(grdShopProduct.Rows[i].FindControl("lblshopId"));
                    GridView grdHall = (GridView)(grdShopProduct.Rows[i].FindControl("grdHall"));
                    DataRow[] foundAuthors = dtShopProduct.Select("ParentId =" + lblshopId.Text.ToString());
                    if (foundAuthors.Count() > 0)
                        grdHall.DataSource = foundAuthors.CopyToDataTable();
                    grdHall.DataBind();




                }
            
        }
    }
    protected void grdHall_DataBound(object sender, EventArgs e)
    {
        GridView grdHall = (GridView)sender;
        if (dtShopProduct != null)
        {
           
                for (int i = 0; i < grdHall.Rows.Count; i++)
                {
                    Label lblHallId = (Label)(grdHall.Rows[i].FindControl("lblHallId"));
                    GridView grdHallSport = (GridView)(grdHall.Rows[i].FindControl("grdHallSport"));
                    DataRow[] foundAuthors = dtShopProduct.Select("ParentId =" + lblHallId.Text.ToString());
                    if (foundAuthors.Count() > 0 && grdHallSport != null)
                    {
                        grdHallSport.DataSource = foundAuthors.CopyToDataTable();
                        grdHallSport.DataBind();
                    }



                }
           
        }
    }
    protected void grdHallSport_DataBound(object sender, EventArgs e)
    {
        GridView grdHallSport = (GridView)sender;
        if (dtShopProduct != null)
        {
            for (int i = 0; i < grdHallSport.Rows.Count; i++)
            {
                Label lblHallSportId = (Label)(grdHallSport.Rows[i].FindControl("lblHallSportId"));
                GridView grdHallSans = (GridView)(grdHallSport.Rows[i].FindControl("grdHallSans"));
                DataRow[] foundAuthors = dtShopProduct.Select("ParentId =" + lblHallSportId.Text.ToString());
                if (foundAuthors.Count() > 0 && grdHallSans != null)
                {
                    grdHallSans.DataSource = foundAuthors.CopyToDataTable();
                    grdHallSans.DataBind();
                }



            }
        }
    }
    protected void grdHallSans_DataBound(object sender, EventArgs e)
    {
        GridView grdHallSans = (GridView)sender;
        if (dtShopProduct != null)
        {
            for (int i = 0; i < grdHallSans.Rows.Count; i++)
            {
                Label lblHallSansId = (Label)(grdHallSans.Rows[i].FindControl("lblHallSansId"));
                GridView grdHallSansDate = (GridView)(grdHallSans.Rows[i].FindControl("grdHallSansDate"));
                DataRow[] foundAuthors = dtShopProduct.Select("ParentId =" + lblHallSansId.Text.ToString());
                if (foundAuthors.Count() > 0 && grdHallSansDate != null)
                {
                    grdHallSansDate.DataSource = foundAuthors.CopyToDataTable();
                    grdHallSansDate.DataBind();
                }



            }
        }
    }

    protected void Show_Hide_OrdersGrid(object sender, EventArgs e)
    {
        ImageButton imgShowHide = (sender as ImageButton);
        GridViewRow row = (imgShowHide.NamingContainer as GridViewRow);
        if (imgShowHide.CommandArgument == "Show")
        {
            row.FindControl("pnlOrders").Visible = true;
            imgShowHide.CommandArgument = "Hide";
            imgShowHide.ImageUrl = "../../Themes/Admintheme/Image/Grid/minus.png";
            string customerId = gvCustomers.DataKeys[row.RowIndex].Value.ToString();
            GridView gvOrders = row.FindControl("gvOrders") as GridView;
            BindOrders(customerId, gvOrders);
        }
        else
        {
          
            row.FindControl("pnlOrders").Visible = false;
            imgShowHide.CommandArgument = "Show";
            imgShowHide.ImageUrl = "../../Themes/Admintheme/Image/Grid/plusa.png";
        }
        UpdatePanel2.Update();
    }
    private void BindOrders(string customerId, GridView gvOrders)
    {
        if (dtShopProduct != null)
        {
            DataRow[] foundAuthors = dtShopProduct.Select("ParentId =" + customerId);
            if (foundAuthors.Count() > 0)
            {
                gvOrders.ToolTip = customerId;
                gvOrders.DataSource = foundAuthors.CopyToDataTable();
                gvOrders.DataBind();
            }
        }
    }
    
    protected void Show_Hide_ShopProductsGrid(object sender, EventArgs e)
    {
        ImageButton imgShowHide = (sender as ImageButton);
        GridViewRow row = (imgShowHide.NamingContainer as GridViewRow);
        if (imgShowHide.CommandArgument == "Show")
        {
            //row.FindControl("pnlProducts").Visible = true;
            imgShowHide.CommandArgument = "Hide";
            imgShowHide.ImageUrl = "../../Themes/Admintheme/Image/Grid/minus.png";
           // int orderId = Convert.ToInt32((row.NamingContainer as GridView).DataKeys[row.RowIndex].Value);
            //GridView gvProducts = row.FindControl("gvProducts") as GridView;
            //BindProducts(orderId, gvProducts);
        }
        //else
        //{

        //    row.FindControl("pnlProducts").Visible = false;
        //    GridView grvShopProduct = row.FindControl("gvProducts") as GridView;
        //    for (int k = 0; k < grvShopProduct.Rows.Count; k++)
        //    {
        //        GridViewRow Hallrow = grvShopProduct.Rows[k];
        //        //CheckBox chHall = Hallrow.FindControl("chHall") as CheckBox;
        //        Label lblww = Hallrow.FindControl("lblww") as Label;
        //        TextBox txtcount = Hallrow.FindControl("txtcount") as TextBox;
        //        TextBox txtPrice0 = Hallrow.FindControl("txtPrice0") as TextBox;
        //    }
        //    imgShowHide.CommandArgument = "Show";
        //    imgShowHide.ImageUrl = "../../Themes/Admintheme/Image/Grid/plusa.png";
        //}
    }
    protected void Show_Hide_HallGrid(object sender, EventArgs e)
    {
    }
    protected void Show_Hide_ShopCategory(object sender, EventArgs e)
    {
    }
    

    protected void Show_Hide_ProductsGrid(object sender, EventArgs e)
    {
        ImageButton imgShowHide = (sender as ImageButton);
        GridViewRow row = (imgShowHide.NamingContainer as GridViewRow);
        if (imgShowHide.CommandArgument == "Show")
        {
            row.FindControl("pnlProducts").Visible = true;
            imgShowHide.CommandArgument = "Hide";
            imgShowHide.ImageUrl = "../../Themes/Admintheme/Image/Grid/minus.png";
            int orderId = Convert.ToInt32((row.NamingContainer as GridView).DataKeys[row.RowIndex].Value);
            GridView gvProducts = row.FindControl("gvProducts") as GridView;
            BindProducts(orderId, gvProducts);
        }
        else
        {
            
            row.FindControl("pnlProducts").Visible = false;
            GridView grvShopProduct = row.FindControl("gvProducts") as GridView;
            for (int k = 0; k < grvShopProduct.Rows.Count; k++)
            {
                GridViewRow Hallrow = grvShopProduct.Rows[k];
                //CheckBox chHall = Hallrow.FindControl("chHall") as CheckBox;
                Label lblww = Hallrow.FindControl("lblww") as Label;
                Label lblId2 = (Label)(Hallrow.FindControl("lblId2"));
                DataRow[] foundAuthors = dtShopProduct.Select("ParentId =" + lblId2.Text);
                DataRow sssssss = dtShopProduct.Select("Id=" + lblId2.Text).FirstOrDefault();
                TextBox txtcount = Hallrow.FindControl("txtcount") as TextBox; 
                 TextBox txtPrice0 = Hallrow.FindControl("txtPrice0") as TextBox;
                if(txtcount.Text.Length>0)
                sssssss["Count"] = txtcount.Text;
                if (txtPrice0.Text.Length > 0)
                    sssssss["Price"] = txtPrice0.Text;
                dtShopProduct.AcceptChanges();


            }
            imgShowHide.CommandArgument = "Show";
            imgShowHide.ImageUrl = "../../Themes/Admintheme/Image/Grid/plusa.png";
        }
    }

    private void BindProducts(int orderId, GridView gvProducts)
    {
        if (dtShopProduct != null)
        {
            DataRow[] foundAuthors = dtShopProduct.Select("ParentId =" + orderId);
            gvProducts.ToolTip = orderId.ToString();
            gvProducts.DataSource = foundAuthors.CopyToDataTable();
            gvProducts.DataBind();
            UpdatePanel2.Update();
        }
    }
}