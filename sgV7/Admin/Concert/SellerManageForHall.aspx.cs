using DevExpress.Web.ASPxTreeList;
using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;


public partial class Admin_Concert_SellerManageForHall : System.Web.UI.Page
{
    private static bool bind = true;
    private static int check = 0;
    public static int off = 0;
    public static int count = 0;
    private static int pageindex = 0;

    public void ChecKUser()
    {
        if (Session["Admin"] == null)
        {
            Response.Redirect("../Login.aspx");
           
        }
    }
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ChecKUser();
        this.MasterPageFile = "../"+Session["Theme"].ToString();
    }
    protected void Page_Load(object sender, EventArgs e)
    {
              
        if (Session["Admin"] == null)
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            return;

        }
        if (Request.QueryString["HallId"] == null)
            Response.Redirect("HallManage.aspx");
        MessageBox.Visible = false;
        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 140))
                    Response.Redirect("../NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 140);
                    ViewState.Add("Permission", dtpermisson);
                    //if (!Check(48))
                    //    Response.Redirect("../NoAccess.aspx");


                }

            }
            if (Request.QueryString["HallId"] != null)
                btnBack.Visible = true;
            else
                btnBack.Visible = false;
          
            Bindgrid(true);
            BindDropDown();
            
        }
        BindTree();

    }
    public void BindDropDown()
    {
        //DataTable dt = Hall.SelectAll_Hall(Int32.Parse(Session["Admin"].ToString()));
        //drpListConcert.DataSource = dt;
        //drpListConcert.DataTextField = "Name";
        //drpListConcert.DataValueField = "HallId";
        //drpListConcert.DataBind();
    }
    public void Bindgrid(bool Paging = true)//زمانی که مدیرسایت برروی نماینده گان یک برنامه کلیک می کند برای هر برنامه فقط تهیه کننده را می بیند و به دسترسی می دهد انتخاب نماینده فروش فقط توسط تهیه کننده امکان پذیر است
    {
        int totalPages = 0;
        if (Request.QueryString["HallId"] != null)
            totalPages = Portal.User.GetCountForManager(new object[] { "HallId", Int32.Parse(Request.QueryString["HallId"]), "LoginUserId", Int32.Parse(Session["Admin"].ToString()), "FullName",Function.GetNullString(txtTitleManage.Text), "Active", true, "CheckForManger", "1",  "Type", Request.QueryString["HallType"] });
        else
            totalPages = Portal.User.GetCountForManager(new object[] { "IdParent", Int32.Parse(Session["Admin"].ToString()), "FullName", Function.GetNullString(txtTitleManage.Text),"Active", true, "Type", Request.QueryString["HallType"] });
        //totalPages = Portal.User.GetCount();

        int Start = ((grdSeller.PageIndex == 0 ? 1 : grdSeller.PageIndex) * grdSeller.PageSize) - grdSeller.PageSize;
        int End = ((grdSeller.PageIndex == 0 ? 1 : grdSeller.PageIndex) * grdSeller.PageSize);
        int Pages = totalPages % grdSeller.PageSize == 0 ? totalPages / grdSeller.PageSize : totalPages / grdSeller.PageSize + 1;
        custPager.TotalPages = Pages;
        DataSet dsinfo = null;
        if (Request.QueryString["HallId"] != null)
            dsinfo = Portal.User.SelectAllForManager(Start + 1, End, new object[] {"HallId", Int32.Parse(Request.QueryString["HallId"]) , "LoginUserId", Int32.Parse(Session["Admin"].ToString()), "CheckForManger", "1", "FullName", Function.GetNullString(txtTitleManage.Text), "Active", true,"Type",Request.QueryString["HallType"] });
        else
            dsinfo = Portal.User.SelectAllForManager(Start + 1, End, new object[] { "IdParent", Int32.Parse(Session["Admin"].ToString()), "FullName", Function.GetNullString(txtTitleManage.Text), "Active", true, "Type", Request.QueryString["HallType"] });
        
        //dsinfo = Portal.User.SelectAllForManager(Start + 1, End);

        DataTable dt = dsinfo.Tables[1];
        if (dt.Rows.Count > 0 )
        {
            DataView dv = new DataView(dt);
            dv.RowFilter = "(Id <> '" + Session["Admin"] + "' )";
            grdSeller.DataSource = dv;
           
        }
       // else
           // grdSeller.DataSource = dt;
        grdSeller.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging(Pages);
        }
        if (dsinfo.Tables[0].Rows.Count > 0)
            Panel1.GroupingText = " نماینده گان فعال برای  رزور سالن   " + dsinfo.Tables[0].Rows[0][0].ToString();
        else
            Panel1.GroupingText = "دسترسی نماینده گان  برای رزرو سالن";
        
    }
    protected void grdSeller_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdSeller.PageIndex = e.NewPageIndex;
        Bindgrid();
    }

    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdSeller.PageSize = e.CurrentPageSize;
        grdSeller.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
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

   
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
       
        BindTree();
    }
    protected void btnInsPermission_Click(object sender, EventArgs e)
    {
        int? HallId = null;
        if (Request.QueryString["HallId"] != null)
            HallId = Int32.Parse(Request.QueryString["HallId"]);

        DataTable dt = AccsessSellerChairType.SelectAll(Int32.Parse(ViewState["UserId"].ToString()), new object[] {"HallId",HallId });
        StringBuilder product = new StringBuilder();

        product.Append("<root>");
        SelectNode(treeList.Nodes, product, dt);
        product.Append("</root>");
        AccsessSellerChairType.DeleteRow(Int32.Parse(ViewState["UserId"].ToString()),null, HallId);
        try
        {
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(product.ToString());
            XmlNodeList itemNodes = doc.SelectNodes("//root/Item");
            foreach (XmlNode itemNode in itemNodes)
            {
                XmlNode HallNode = itemNode.SelectSingleNode("HallId");
                XmlNode HallSansInfoNode = itemNode.SelectSingleNode("HallSportInfoId");
                XmlNode HallSansNode = itemNode.SelectSingleNode("HallSansId");
                XmlNode OffNode = itemNode.SelectSingleNode("Off");
                XmlNode CountNode = itemNode.SelectSingleNode("Count");
                XmlNode Allow = itemNode.SelectSingleNode("Allow");
                int? CountTicket = null;
                if (CountNode.FirstChild != null)
                    if (CountNode.FirstChild.Value.ToString() != "null")
                        CountTicket = int.Parse(CountNode.FirstChild.Value);

                AccsessSellerChairType.InsertRow(null,null,null,Int32.Parse(HallNode.FirstChild.Value.ToString()),null, Int32.Parse(HallSansInfoNode.FirstChild.Value.ToString()), Int32.Parse(HallSansNode.FirstChild.Value.ToString()), Int32.Parse(OffNode.FirstChild.Value.ToString()), CountTicket, Int32.Parse(ViewState["UserId"].ToString()), bool.Parse(Allow.FirstChild.Value.ToString()),1);



            }
            divshowAccess.Visible = false;
            bind = true;
        }
        catch (Exception ex)
        {

        }
        //foreach (GridViewRow row in grdhall.Rows)
        //{

        //    var txtDiscount = row.FindControl("txtDiscount") as TextBox;
        //    var txtCount = row.FindControl("txtCount") as TextBox;
        //    if (txtCount.Text.Length == 0)
        //        txtCount.Text = "0";
        //    CheckBox chBefore= row.FindControl("chBefore") as CheckBox;
        //    AccsessSellerChairType.InsertRow(null, null, null, Int32.Parse(Request.QueryString["HallId"]),null, Int32.Parse(txtDiscount.Text), Int32.Parse(txtCount.Text), Int32.Parse(ViewState["UserId"].ToString()), chBefore.Checked);
        //    pnlAccess.Visible = false;
        //    MessageBox.Message = "عملیات با موفقیت انجام شد";
        //    MessageBox.MessageType = HRaz.MessageBox.MessageType.Submit;
        //    MessageBox.Visible = true;


        //}

    }

    public StringBuilder SelectNode(DevExpress.Web.ASPxTreeList.TreeListNodeCollection nodes, StringBuilder category, DataTable dt)
    {

        foreach (DevExpress.Web.ASPxTreeList.TreeListNode item in nodes)
        {

            if (item.HasChildren)
            {
                
                category = SelectNode(item.ChildNodes, category, dt);

            }
            else//برگ یا انواع بلیت =نداشتن فرزند
                if (item.Level == 3)
            {

                string HallSansId = item["ProductId"].ToString();
                string HallSportInfoId = item.ParentNode["ProductId"].ToString();
                string hId = item.ParentNode.ParentNode["ProductId"].ToString();
                string offf = "";
                string Count = "";
                if (item.Selected)
                {

                    category.Append("<Item><HallId>" + item.ParentNode.ParentNode["ProductId"] + "</HallId>");
                    category.Append("<HallSportInfoId>" + item.ParentNode["ProductId"] + "</HallSportInfoId>");
                    category.Append("<HallSansId>" + item["ProductId"] + "</HallSansId>");

                    CheckBox chAllow = treeList.FindDataCellTemplateControl(item.ParentNode.ParentNode.Key, treeList.Columns["AllowBuyBeforeStarting"] as TreeListDataColumn, "chAllow") as CheckBox;
                    category.Append("<Allow>" + chAllow.Checked + "</Allow>");

                    DataRow[] foundAuthors = dt.Select("HallSansId = '" + item.GetValue("ProductId").ToString() + "'" + " and HallSportId = '" + item.ParentNode.GetValue("ProductId").ToString() + "'" + " and HallId = '" + item.ParentNode.ParentNode.GetValue("ProductId").ToString() + "'" );
                    if (foundAuthors.Length != 0)
                    {
                        TextBox txtoff = treeList.FindDataCellTemplateControl(item.Key, treeList.Columns["ListOff"] as TreeListDataColumn, "txtoff") as TextBox;
                        TextBox txtCount = treeList.FindDataCellTemplateControl(item.Key, treeList.Columns["CountTicket"] as TreeListDataColumn, "txtCountTicket") as TextBox;
                        if (txtoff != null)
                        {
                            Count = txtCount.Text;
                            offf = txtoff.Text;

                        }
                        else
                        {
                            Count = foundAuthors.First()["Count"].ToString();
                            offf = foundAuthors.First()["Discount"].ToString();

                        }
                        category.Append("<Off>" + offf + "</Off>");
                        category.Append("<Count>" + Count + "</Count></Item>");
                    }
                    else
                    {
                        TextBox txtoff = treeList.FindDataCellTemplateControl(item.Key, treeList.Columns["ListOff"] as TreeListDataColumn, "txtoff") as TextBox;
                        TextBox txtCount = treeList.FindDataCellTemplateControl(item.Key, treeList.Columns["CountTicket"] as TreeListDataColumn, "txtCountTicket") as TextBox;
                        if (txtoff == null)
                        {
                            category.Append("<Off>0</Off>");
                            category.Append("<Count>null</Count></Item>");
                        }
                        else
                        {
                            category.Append("<Off>" + txtoff.Text + "</Off>");
                            category.Append("<Count>" + txtCount.Text + "</Count></Item>");

                        }

                    }






                }
            }



        }
        return category;
    }

   
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        divshowAccess.Visible = false;
        ViewState["UserId"] = null;
        
    }
    protected void grdSeller_SelectedIndexChanged(object sender, EventArgs e)
    {
        divshowAccess.Visible = true;
        pnlBuyType.Visible = false;
        check = 0;
        ViewState["UserId"] = grdSeller.SelectedValue.ToString();
         check++;
        if (check == 1)
            bind = true;
        else
            bind = false;
        
        foreach (GridViewRow row in grdSeller.Rows)
        {
          
            if (row.RowIndex == grdSeller.SelectedIndex)
            {
                row.BackColor = ColorTranslator.FromHtml("#A1DCF2");
                divshowAccess.Visible = true;

            }
            else
            {
                row.BackColor = ColorTranslator.FromHtml("#FFFFFF");

            }
        }
        string name = grdSeller.Rows[grdSeller.SelectedRow.RowIndex].Cells[1].Text + " " + grdSeller.Rows[grdSeller.SelectedRow.RowIndex].Cells[2].Text;
        pnlAccess.GroupingText = "تعیین دسترسی " + name;
        pnlAccess.Visible = true;
        BindTree();
    }
    protected void grdSeller_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "BuyType")
        {
            DataTable dttype = TbPublic.SelectAll(null, null, "Keyword", "ConcertPayment", "ActiveForManage","1");
            CheckBoxListType.DataTextField = "Name";
            CheckBoxListType.DataValueField = "Value";
            CheckBoxListType.DataSource = dttype;
            CheckBoxListType.DataBind();

            divshowAccess.Visible = false;
            hfUserId.Value = e.CommandArgument.ToString();
            pnlBuyType.Visible = true;

            for (int j = 0; j < CheckBoxListType.Items.Count; j++)
                CheckBoxListType.Items[j].Selected = false;

            GridViewRow row = (GridViewRow)(((ImageButton)e.CommandSource).NamingContainer);
            String name = row.Cells[1].Text + " " + row.Cells[2].Text;
            lblManagerName.Text = name;


            DataTable dt = BuyAccessForSeller.SelectAll(Int32.Parse(hfUserId.Value),Function.GetIntegerValue(Request.QueryString["HallId"]), true);
            if (dt!=null)
            {
                IEnumerable<Int32> query = from dtevent in dt.AsEnumerable()
                                           select dtevent.Field<Int32>("EventId");
                IEnumerable<Int32> query2 = query.Distinct();

                IEnumerable<Int16> queryAccessType = from AccessType in dt.AsEnumerable()
                                                     select AccessType.Field<Int16>("BuyAccessType");
                IEnumerable<Int16> queryAccessType2 = queryAccessType.Distinct();

                foreach (int ac in queryAccessType2)
                {
                    for (int k = 0; k < CheckBoxListType.Items.Count; k++)
                    {
                        if (Int32.Parse(CheckBoxListType.Items[k].Value) == ac)
                            CheckBoxListType.Items[k].Selected = true;
                    }

                }
            }


        }
        else if (e.CommandName == "SelectAccess")
        {
            divshowAccess.Visible = true;
            pnlBuyType.Visible = false;
            check = 0;
            string [] info= e.CommandArgument.ToString().Split('~');
            ViewState["UserId"] = info[0];
            
            check++;
            if (check == 1)
                bind = true;
            else
                bind = false;

            foreach (GridViewRow row in grdSeller.Rows)
            {

                if (row.RowIndex == grdSeller.SelectedIndex)
                {
                    row.BackColor = ColorTranslator.FromHtml("#A1DCF2");
                    divshowAccess.Visible = true;

                }
                else
                {
                    row.BackColor = ColorTranslator.FromHtml("#FFFFFF");

                }
            }
            // string name = grdSeller.Rows[grdSeller.SelectedRow.RowIndex].Cells[1].Text + " " + grdSeller.Rows[grdSeller.SelectedRow.RowIndex].Cells[2].Text;
            pnlAccess.GroupingText = " تعیین دسترسی برای  " + info[1];
            pnlAccess.Visible = true;
            BindTree();

        }
    }
    protected void btnChangeAccess_Click(object sender, EventArgs e)
    {
        BuyAccessForSeller.DeleteRow(Int32.Parse(hfUserId.Value),Function.GetIntegerValue(Request.QueryString["HallId"]),true);
       for (int j = 0; j < CheckBoxListType.Items.Count; j++)
          {
             if (CheckBoxListType.Items[j].Selected)
                  BuyAccessForSeller.InsertRow(null,Int32.Parse(Request.QueryString["HallId"]), Int32.Parse(hfUserId.Value),true, Int32.Parse(CheckBoxListType.Items[j].Value));

          }
        pnlBuyType.Visible = false;
        MessageBox.Message = "عملیات با موفقیت انجام شد";
        MessageBox.MessageType = HRaz.MessageBox.MessageType.Submit;
        MessageBox.Visible = true;
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }
    protected string FindCssClass(object ShowInList)
    {
        string css = "";
        bool showInList = (bool)ShowInList;
        if (showInList)
        {
            css = "NoshowInList";
        }
        else
        {
            css = "showInList";
        }
        return css;
    }

    public void BindTree()
    {
        int? HallId = null;

        if (Request.QueryString["HallId"] != null)
        {
            HallId = Int32.Parse(Request.QueryString["HallId"]);

        }


        if (ViewState["UserId"] != null)
        {
            
            treeList.DataSource = Hall.GetHallParentChild(null, null, new object[] { "HallId", HallId, "UserId", Int32.Parse(ViewState["UserId"].ToString()), "ManagerId", Int32.Parse(Session["Admin"].ToString()) });
            treeList.DataBind();


            check++;
            DataTable dt = AccsessSellerChairType.SelectAll(Int32.Parse(ViewState["UserId"].ToString()));
            if (check == 2)
                SelectCheck(treeList.Nodes, dt);
        }



    }
    public void SelectCheck(DevExpress.Web.ASPxTreeList.TreeListNodeCollection nodes, DataTable dt)
    {


        foreach (DevExpress.Web.ASPxTreeList.TreeListNode item in nodes)
        {

            TextBox txtoff = treeList.FindDataCellTemplateControl(item.Key, treeList.Columns["ListOff"] as TreeListDataColumn, "txtoff") as TextBox;
            TextBox txtCount = treeList.FindDataCellTemplateControl(item.Key, treeList.Columns["CountTicket"] as TreeListDataColumn, "txtCountTicket") as TextBox;
            string p = item.GetValue("ProductId").ToString();
            if (item.Level == 1)
            {
                if (dt.Rows.Count > 0)
                {
                    DataRow[] foundAuthors = dt.Select("HallId = '" + item.GetValue("ProductId").ToString() + "'");
                    if (foundAuthors.Length != 0)
                    {
                        item.Selected = true;
                        if (item.HasChildren)
                        {
                            SelectCheck(item.ChildNodes, dt);

                        }

                    }
                    else

                        item.Selected = false;
                }
                else
                    item.Selected = false;


            }
            else if (item.Level == 2)
            {
                if (dt.Rows.Count > 0)
                {
                    DataRow[] foundAuthors = dt.Select("HallSportId = '" + item.GetValue("ProductId").ToString() + "'" + "  and  HallId = '" + item.ParentNode.GetValue("ProductId").ToString() + "'");
                    if (foundAuthors.Length != 0)
                    {
                        item.Selected = true;
                        if (item.HasChildren)
                        {
                            SelectCheck(item.ChildNodes, dt);

                        }
                    }
                    else

                        item.Selected = false;

                }
                else

                    item.Selected = false;

            }
            else if (item.Level == 3)
            {
                if (dt.Rows.Count > 0)
                {
                    DataRow[] foundAuthors = dt.Select("HallSansId = '" + item.GetValue("ProductId").ToString() + "'" + " and HallSportId = '" + item.ParentNode.GetValue("ProductId").ToString() + "'" + "  and  HallId = '" + item.ParentNode.ParentNode.GetValue("ProductId").ToString() + "'");
                    if (foundAuthors.Length != 0)
                    {
                        item.Selected = true;
                        if (item.HasChildren)
                        {
                            SelectCheck(item.ChildNodes, dt);

                        }
                    }
                    else

                        item.Selected = false;
                }
                else
                    item.Selected = false;



            }
            //else if (item.Level == 4)
            //{
            //    if (dt.Rows.Count > 0)
            //    {

            //        DataRow[] foundAuthors = dt.Select("ChairTypeId = '" + item.GetValue("ProductId").ToString() + "'" + " and BlockId = '" + item.ParentNode.GetValue("ProductId").ToString() + "'" + " and EventDayId = '" + item.ParentNode.ParentNode.GetValue("ProductId").ToString() + "'" + "  and  EventId = '" + item.ParentNode.ParentNode.ParentNode.GetValue("ProductId").ToString() + "'");
            //        if (foundAuthors.Length != 0)
            //        {
            //            item.Selected = true;

            //        }
            //        else

            //            item.Selected = false;
            //    }
            //    else
            //        item.Selected = false;


            //}
        }




    }
    protected void treeList_HtmlDataCellPrepared(object sender, TreeListHtmlDataCellEventArgs e)
    {

      //  string dd = e.Level.ToString();
        if (e.Level > 1)
        {
            CheckBox chAllow = treeList.FindDataCellTemplateControl(e.NodeKey, treeList.Columns["AllowBuyBeforeStarting"] as TreeListDataColumn, "chAllow") as CheckBox;
            chAllow.Visible = false;

        }

        if (treeList.FindNodeByKeyValue(e.NodeKey).ChildNodes.Count != 0)
        {

            TextBox txtoff = (TextBox)treeList.FindDataCellTemplateControl(e.NodeKey, treeList.Columns["ListOff"] as TreeListDataColumn, "txtoff");
            TextBox txtCount = (TextBox)treeList.FindDataCellTemplateControl(e.NodeKey, treeList.Columns["CountTicket"] as TreeListDataColumn, "txtCountTicket");
            txtoff.Visible = false;
            txtCount.Visible = false;
           

        }
        else
        {
            
            if (e.Level == 3)
            {
                
                string HallSansId = e.GetValue("ProductId").ToString();
                string HallSportId = treeList.FindNodeByKeyValue(e.NodeKey).ParentNode.GetValue("ProductId").ToString();
                string HallId = treeList.FindNodeByKeyValue(e.NodeKey).ParentNode.ParentNode.GetValue("ProductId").ToString();
                TextBox txtoff = (TextBox)treeList.FindDataCellTemplateControl(e.NodeKey, treeList.Columns["ListOff"] as TreeListDataColumn, "txtoff");
                TextBox txtCount = (TextBox)treeList.FindDataCellTemplateControl(e.NodeKey, treeList.Columns["CountTicket"] as TreeListDataColumn, "txtCountTicket");
                DataTable dt = AccsessSellerChairType.SelectAll(Int32.Parse(ViewState["UserId"].ToString()),new object[] {"HallId", HallId });
                foreach (DataRow row in dt.Rows)
                {
                    if ((row["HallId"].ToString() == HallId) && (row["HallSportId"].ToString() == HallSportId) && (row["HallSansId"].ToString() == HallSansId))//&& (row["ChairTypeId"].ToString() == chairtypeId)
                    {
                        txtoff.Text = row["Discount"].ToString();
                        txtCount.Text = row["Count"].ToString();

                    }
                }

            }


        }


    }

}