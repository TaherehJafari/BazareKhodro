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


public partial class Admin_Concert_SellerManage : System.Web.UI.Page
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
        MessageBox.Visible = false;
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
            if (Request.QueryString["EventId"] != null)
                btnBack.Visible = true;
            else
                btnBack.Visible = false;
          
            Bindgrid(false);
            BindDropDown();
            
        }
      
        BindTree();
    }
    public void BindDropDown()
    {
        DataTable dt = Event.SelectAll_custom(null, null, (new object[] { "CheckExpire", true }));
        drpListConcert.DataSource = dt;
        drpListConcert.DataTextField = "EventName";
        drpListConcert.DataValueField = "EventId";
        drpListConcert.DataBind();
    }
    public void Bindgrid(bool Paging = true)//زمانی که مدیرسایت برروی نماینده گان یک برنامه کلیک می کند برای هر برنامه فقط تهیه کننده را می بیند و به دسترسی می دهد انتخاب نماینده فروش فقط توسط تهیه کننده امکان پذیر است
    {
        int totalPages = 0;
       
        if (Request.QueryString["EventId"] != null)
            totalPages = Portal.User.GetCountForManager(new object[] { "EventId", Int32.Parse(Request.QueryString["EventId"]), "LoginUserId", Int32.Parse(Session["Admin"].ToString()), "FullName", Function.GetNullString(txtTitle.Text), "Active", true, "CheckForManger", "1", "Type", Request.QueryString["HallType"]==null?"0" : Request.QueryString["HallType"] });
        else
            totalPages = Portal.User.GetCountForManager(new object[] { "IdParent", Int32.Parse(Session["Admin"].ToString()), "FullName", Function.GetNullString(txtTitle.Text), "Active", true, "Type", Request.QueryString["HallType"] == null ? "0" : Request.QueryString["HallType"] });



        int Start = ((grdSeller.PageIndex == 0 ? 1 : grdSeller.PageIndex) * grdSeller.PageSize) - grdSeller.PageSize;
        int End = ((grdSeller.PageIndex == 0 ? 1 : grdSeller.PageIndex) * grdSeller.PageSize);
        int Pages = totalPages % grdSeller.PageSize == 0 ? totalPages / grdSeller.PageSize : totalPages / grdSeller.PageSize + 1;
        custPager.TotalPages = Pages;
        DataSet dsinfo = null;
        if (Request.QueryString["EventId"] != null)
            dsinfo = Portal.User.SelectAllForManager(Start + 1, End, new object[] { "EventId", Int32.Parse(Request.QueryString["EventId"]), "LoginUserId", Int32.Parse(Session["Admin"].ToString()), "CheckForManger", "1", "FullName", Function.GetNullString(txtTitle.Text), "Active", true, "Type", Request.QueryString["HallType"] == null ? "0" : Request.QueryString["HallType"] });
        else
            dsinfo = Portal.User.SelectAllForManager(Start + 1, End, new object[] { "IdParent", Int32.Parse(Session["Admin"].ToString()), "FullName", Function.GetNullString(txtTitle.Text), "Active", true, "Type", Request.QueryString["HallType"] == null ? "0" : Request.QueryString["HallType"] });
        
        //dsinfo = Portal.User.SelectAllForManager(Start + 1, End);

        DataTable dt = dsinfo.Tables[1];
        if (dt.Rows.Count > 0)
        {
            DataView dv = new DataView(dt);
            dv.RowFilter = "(Id <> '" + Session["Admin"] + "' )";
            grdSeller.DataSource = dv;
            grdSeller.DataBind();
        }
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging(Pages);
        }
        if (dsinfo.Tables[0].Rows.Count > 0)
            Panel1.GroupingText = " نمایندگان فروش   " + dsinfo.Tables[0].Rows[0][0].ToString();
        else
            Panel1.GroupingText = "دسترسی نمایندگان فروش";
        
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

    public StringBuilder SelectNode(DevExpress.Web.ASPxTreeList.TreeListNodeCollection nodes, StringBuilder category,DataTable dt)
    {

        foreach (DevExpress.Web.ASPxTreeList.TreeListNode item in nodes)
        {
           
            if (item.HasChildren)
            {
                //if (item.Level == 1)
                //{
                //    CheckBox chAllow = treeList.FindDataCellTemplateControl(item.Key, treeList.Columns["AllowBuyBeforeStarting"] as TreeListDataColumn, "chAllow") as CheckBox;
                //    category.Append("<Item><Allow>" + chAllow.Checked + "</Allow>");
                //}
                category = SelectNode(item.ChildNodes, category,dt);

            }
            else//برگ یا انواع بلیت =نداشتن فرزند
                if (item.Level == 4)
                {
                            
                    string chairtypeId = item["ProductId"].ToString();
                    string blockId = item.ParentNode["ProductId"].ToString();
                    string eventdayId = item.ParentNode.ParentNode["ProductId"].ToString();
                    string eId = item.ParentNode.ParentNode.ParentNode["ProductId"].ToString();
                    string offf = "";
                    string Count = "";
                    if (item.Selected)
                    {
                       
                        category.Append("<Item><Event>" + item.ParentNode.ParentNode.ParentNode["ProductId"] + "</Event>");
                        category.Append("<EventDay>" + item.ParentNode.ParentNode["ProductId"] + "</EventDay>");
                        category.Append("<Block>" + item.ParentNode["ProductId"] + "</Block>");
                        category.Append("<ChairType>" + item["ProductId"] + "</ChairType>");

                    CheckBox chAllow = treeList.FindDataCellTemplateControl(item.ParentNode.ParentNode.ParentNode.Key, treeList.Columns["AllowBuyBeforeStarting"] as TreeListDataColumn, "chAllow") as CheckBox;
                        category.Append("<Allow>" + chAllow.Checked + "</Allow>");

                    DataRow[] foundAuthors = dt.Select("ChairTypeId = '" + item.GetValue("ProductId").ToString() + "'" + " and BlockId = '" + item.ParentNode.GetValue("ProductId").ToString() + "'" + " and EventDayId = '" + item.ParentNode.ParentNode.GetValue("ProductId").ToString() + "'" + "  and  EventId = '" + item.ParentNode.ParentNode.ParentNode.GetValue("ProductId").ToString() + "'");
                        if (foundAuthors.Length != 0)
                        {
                            TextBox txtoff = treeList.FindDataCellTemplateControl(item.Key, treeList.Columns["ListOff"] as TreeListDataColumn, "txtoff") as TextBox;
                            TextBox txtCount = treeList.FindDataCellTemplateControl(item.Key, treeList.Columns["CountTicket"] as TreeListDataColumn, "txtCount") as TextBox;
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
                        TextBox txtCount = treeList.FindDataCellTemplateControl(item.Key, treeList.Columns["CountTicket"] as TreeListDataColumn, "txtCount") as TextBox;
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


                        //TextBox txtoff = treeList.FindDataCellTemplateControl(item.Key, treeList.Columns[1] as TreeListDataColumn, "txtoff") as TextBox;
                        //    TextBox txtCount = treeList.FindDataCellTemplateControl(item.Key, treeList.Columns["CountTicket"] as TreeListDataColumn, "txtCount") as TextBox;
                        //    if (txtoff == null)
                        //    {
                        //        category.Append("<Off>0</Off>");
                        //        category.Append("<Count>null</Count></Item>");
                        //    }
                        //    else
                        //    {
                        //        category.Append("<Off>"+txtoff.Text+"</Off>");
                        //        category.Append("<Count>"+txtCount.Text+"</Count></Item>");

                        //    }

                    }

                       
                       
                        
                       
                       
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
        int? EventId = null;
        if (Request.QueryString["EventId"] != null)
            EventId = Int32.Parse(Request.QueryString["EventId"]);
        DataTable dt = AccsessSellerChairType.SelectAll(Int32.Parse(ViewState["UserId"].ToString()));
        StringBuilder product = new StringBuilder();

        product.Append("<root>");
        SelectNode(treeList.Nodes, product,dt);
        product.Append("</root>");
        AccsessSellerChairType.DeleteRow(Int32.Parse(ViewState["UserId"].ToString()), EventId);
        try
        {
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(product.ToString());

            XmlNodeList itemNodesimg = doc.SelectNodes("//root/Event/Id");

            XmlNodeList itemNodes = doc.SelectNodes("//root/Item");
            foreach (XmlNode itemNode in itemNodes)
            {
                XmlNode EventNode = itemNode.SelectSingleNode("Event");
                XmlNode EventDayNode = itemNode.SelectSingleNode("EventDay");
                XmlNode BlockNode = itemNode.SelectSingleNode("Block");
                XmlNode ChairTypeNode = itemNode.SelectSingleNode("ChairType");
                XmlNode OffNode = itemNode.SelectSingleNode("Off");
                XmlNode CountNode = itemNode.SelectSingleNode("Count");
                XmlNode Allow = itemNode.SelectSingleNode("Allow");
                int? CountTicket = null;
                if (CountNode.FirstChild != null)
                    if (CountNode.FirstChild.Value.ToString() != "null")
                    CountTicket = int.Parse(CountNode.FirstChild.Value);

                AccsessSellerChairType.InsertRow(Int32.Parse(EventNode.FirstChild.Value.ToString()), Int32.Parse(EventDayNode.FirstChild.Value.ToString()), Int32.Parse(BlockNode.FirstChild.Value.ToString()),null, Int32.Parse(ChairTypeNode.FirstChild.Value.ToString()),null,null, Int32.Parse(OffNode.FirstChild.Value.ToString()), CountTicket, Int32.Parse(ViewState["UserId"].ToString()), bool.Parse(Allow.FirstChild.Value.ToString()));

               

            }
            divshowAccess.Visible = false;
            bind = true;
        }
        catch (Exception ex)
        {

        }
    }

    public void BindTree()
    {
        int? EventId = null;
       
        if (Request.QueryString["EventId"] != null)
        {
            EventId = Int32.Parse(Request.QueryString["EventId"]);
            
        }
        
       
        if (ViewState["UserId"] != null)
        {
            //if (bool.Parse(Session["IsSysAdmin"].ToString()))
           
                treeList.DataSource = Event.GetEventParentChild(null, null, new object[] { "EventId", EventId, "UserId", Int32.Parse(ViewState["UserId"].ToString()), "ManagerId", Int32.Parse(Session["Admin"].ToString()) });
                //else
                // treeList.DataSource = Event.GetEventParentChild(null, null, new object[] { "EventId", EventId, "UserId", Int32.Parse(ViewState["UserId"].ToString()), "ManagerId",Int32.Parse(ViewState["UserId"].ToString())  });
                treeList.DataBind();
            
           
            check++;
            DataTable dt = AccsessSellerChairType.SelectAll(Int32.Parse(ViewState["UserId"].ToString()));
            if (check==2)
                   SelectCheck(treeList.Nodes, dt);
        }
       


    }
    public void SelectCheck(DevExpress.Web.ASPxTreeList.TreeListNodeCollection nodes,DataTable dt)
    {
       

        foreach (DevExpress.Web.ASPxTreeList.TreeListNode item in nodes)
        {
            
            TextBox txtoff = treeList.FindDataCellTemplateControl(item.Key, treeList.Columns["ListOff"] as TreeListDataColumn, "txtoff") as TextBox;
            TextBox txtCount = treeList.FindDataCellTemplateControl(item.Key, treeList.Columns["CountTicket"] as TreeListDataColumn, "txtCount") as TextBox;
            string p = item.GetValue("ProductId").ToString();
            if (item.Level == 1)
            {
                if (dt.Rows.Count > 0)
                {
                    DataRow[] foundAuthors = dt.Select("EventId = '" + item.GetValue("ProductId").ToString() + "'");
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
                    DataRow[] foundAuthors = dt.Select("EventDayId = '" + item.GetValue("ProductId").ToString() + "'" + "  and  EventId = '" + item.ParentNode.GetValue("ProductId").ToString() + "'");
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
                    DataRow[] foundAuthors = dt.Select("BlockId = '" + item.GetValue("ProductId").ToString() + "'" + " and EventDayId = '" + item.ParentNode.GetValue("ProductId").ToString() + "'" + "  and  EventId = '" + item.ParentNode.ParentNode.GetValue("ProductId").ToString() + "'");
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
            else if (item.Level == 4)
            {
                if (dt.Rows.Count > 0)
                {

                    DataRow[] foundAuthors = dt.Select("ChairTypeId = '" + item.GetValue("ProductId").ToString() + "'" + " and BlockId = '" + item.ParentNode.GetValue("ProductId").ToString() + "'" + " and EventDayId = '" + item.ParentNode.ParentNode.GetValue("ProductId").ToString() + "'" + "  and  EventId = '" + item.ParentNode.ParentNode.ParentNode.GetValue("ProductId").ToString() + "'");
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
        }
       



    }
  
    private String GetHighlightedText(int startPos, String searchText, String value)
    {
        String beginTag = "<span style=\"background-color:#99FF66\">";
        String endTag = "</span>";

        value = value.Insert(startPos, beginTag);
        return value.Insert(startPos + beginTag.Length + searchText.Length, endTag);
    }

    private int GetStartPos(String searchText, String value)
    {
        if (searchText == String.Empty) return -1;
        String textLower = searchText.ToLower();
        String valueLover = value.ToLower();
        return valueLover.IndexOf(textLower);
    }
    protected void treeList_HtmlDataCellPrepared(object sender, TreeListHtmlDataCellEventArgs e)
    {

        string dd = e.Level.ToString();
        if (e.Level > 1)
        {
            CheckBox chAllow = treeList.FindDataCellTemplateControl(e.NodeKey, treeList.Columns["AllowBuyBeforeStarting"] as TreeListDataColumn, "chAllow") as CheckBox;
            chAllow.Visible = false;

        }
       
        if (treeList.FindNodeByKeyValue(e.NodeKey).ChildNodes.Count != 0)
        {

            TextBox txtoff = (TextBox)treeList.FindDataCellTemplateControl(e.NodeKey, treeList.Columns["ListOff"] as TreeListDataColumn, "txtoff");
            TextBox txtCount = (TextBox)treeList.FindDataCellTemplateControl(e.NodeKey, treeList.Columns["CountTicket"] as TreeListDataColumn, "txtCount");
           // Label lblMaxCount = (Label)treeList.FindDataCellTemplateControl(e.NodeKey, treeList.Columns["CountTicket"] as TreeListDataColumn, "lblMaxCount");
            txtoff.Visible = false;
            txtCount.Visible = false;
            //lblMaxCount.Visible = false;
          
        }
        else
        {
           
            //if (e.Level == 1 || e.Level == 2 || e.Level == 3)
            //{
            //    CheckBox chAllow = (CheckBox)treeList.FindDataCellTemplateControl(e.NodeKey, treeList.Columns["AllowBuyBeforeStarting"] as TreeListDataColumn, "chAllow");
            //    chAllow.Visible = false;
            //}
           // else
            if (e.Level == 4)
            {
                //CheckBox chAllow = (CheckBox)treeList.FindDataCellTemplateControl(e.NodeKey, treeList.Columns["AllowBuyBeforeStarting"] as TreeListDataColumn, "chAllow");
                //chAllow.Visible = false;
                string chairtypeId = e.GetValue("ProductId").ToString();
                string blockId = treeList.FindNodeByKeyValue(e.NodeKey).ParentNode.GetValue("ProductId").ToString();
                string eventdayId = treeList.FindNodeByKeyValue(e.NodeKey).ParentNode.ParentNode.GetValue("ProductId").ToString();
                string eventId = treeList.FindNodeByKeyValue(e.NodeKey).ParentNode.ParentNode.ParentNode.GetValue("ProductId").ToString();
                TextBox txtoff = (TextBox)treeList.FindDataCellTemplateControl(e.NodeKey, treeList.Columns["ListOff"] as TreeListDataColumn, "txtoff");
                TextBox txtCount = (TextBox)treeList.FindDataCellTemplateControl(e.NodeKey, treeList.Columns["CountTicket"] as TreeListDataColumn, "txtCount");
                DataTable dt = AccsessSellerChairType.SelectAll(Int32.Parse(ViewState["UserId"].ToString()));
                foreach (DataRow row in dt.Rows)
                {
                    if ((row["EventId"].ToString() == eventId) && (row["EventDayId"].ToString() == eventdayId) && (row["BlockId"].ToString() == blockId) && (row["ChairTypeId"].ToString() == chairtypeId))
                    {
                        txtoff.Text = row["Discount"].ToString();
                        txtCount.Text = row["Count"].ToString();
                        
                    }
                }
              
            }
            
        
        }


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

        BindTree();
    }
    public void BindgridEvent(bool Paging = true)
    {
        int totalPages = 0;
        if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            totalPages=Event.SelectAllWithManager_Count(new object[] { "UserId",Session["Admin"].ToString() });
        else
            totalPages = Event.SelectAllWithManager_Count(new object[] {});

        int Start = ((grdEvent.PageIndex == 0 ? 1 : grdEvent.PageIndex) * grdEvent.PageSize) - grdEvent.PageSize;
        int End = grdEvent.PageSize;
        int Pages = totalPages % grdEvent.PageSize == 0 ? totalPages / grdEvent.PageSize : totalPages / grdEvent.PageSize + 1;
        custPager.TotalPages = Pages;
        if (bool.Parse(Session["IsSysAdmin"].ToString()))
        grdEvent.DataSource = Event.SelectAllWithManager(Start, End, new object[] {});
        else
        grdEvent.DataSource = Event.SelectAllWithManager(Start, End, new object[] { "UserId", Session["Admin"].ToString() });
        grdEvent.DataBind();
        if (Paging)
        {
            
            Pager p = (Pager)Pg2.FindControl("custPager2"); p.BindPaging2(Pages, pageindex);
        }
       
    }
    protected void custPager2_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdEvent.PageSize = e.CurrentPageSize;
        grdEvent.PageIndex = e.CurrentPageNumber;
        pageindex = e.CurrentPageNumber;
        BindgridEvent(true);
    }




    protected void grdEvent_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdEvent.PageIndex = e.NewPageIndex;
        BindgridEvent();
    }
    protected void grdSeller_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "BuyType")
        {
            DataTable dttype = TbPublic.SelectAll(null, null, "Keyword", "ConcertPayment", "ActiveForManage",1);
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
            String name = row.Cells[1].Text+" "+ row.Cells[2].Text;
            lblManagerName.Text = name;
            BindgridEvent();
            
            DataTable dt = BuyAccessForSeller.SelectAll(Int32.Parse(hfUserId.Value),null,false);
            if (dt != null)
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


                foreach (int eventId in query2)
                {
                    for (int i = 0; i < grdEvent.Rows.Count; i++)
                    {
                        CheckBox ch = (CheckBox)grdEvent.Rows[i].FindControl("chbselect");
                        Label lblEventId = (Label)grdEvent.Rows[i].FindControl("lblEventId");
                        if (lblEventId.Text == eventId.ToString())
                        {

                            ch.Checked = true;
                        }
                    }
                }
            }
        }
    }
    protected void btnChangeAccess_Click(object sender, EventArgs e)
    {
        BuyAccessForSeller.DeleteRow(Int32.Parse(hfUserId.Value),null,false);
        
        for (int i = 0; i < grdEvent.Rows.Count; i++)
        {
            CheckBox ch = (CheckBox)grdEvent.Rows[i].FindControl("chbselect");
            Label lblEventId = (Label)grdEvent.Rows[i].FindControl("lblEventId");

            
            if (ch.Checked)
            {
                for (int j = 0; j < CheckBoxListType.Items.Count; j++)
                {
                    if (CheckBoxListType.Items[j].Selected)
                        BuyAccessForSeller.InsertRow(Int32.Parse(lblEventId.Text),null, Int32.Parse(hfUserId.Value),false, Int32.Parse(CheckBoxListType.Items[j].Value));
                
                }
            }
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
}