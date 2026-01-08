using DevExpress.Web;
using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Concert_AssignChairToUserGroupAccess : System.Web.UI.Page
{
    private static int pageindex = 0;
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ChecKUser();
        this.MasterPageFile = "../" + Session["Theme"].ToString();
    }
    public void ChecKUser()
    {
        if (Session["Admin"] == null)
            Response.Redirect("~/Admin/Login.aspx");


    }
    public DataTable dtBlockChair = null;
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageBox.Visible = false;
        divShowAddAccess.Visible = true;
        if (Request.Cookies["EventInfoCookie"] != null)
        {
            lblCaption.Text = "اعمال دسترسی برای صندلی های " + Request.Cookies["EventInfoCookie"].Value.ToString();
            lblCaptionAssigned.Text = "دسترسی های اعمال شده برای " + Request.Cookies["EventInfoCookie"].Value.ToString();
        }

        if (!IsPostBack)
        {
            btnBack.PostBackUrl = "~/Admin/Concert/EventAccessManage.aspx?EventId=" + Request.QueryString["EventId"] + "&EventName=" + Request.QueryString["EventName"] + "&ForLessChair=" + Request.QueryString["ForLessChair"];//"~/Admin/Concert/EventAccessManage? EventId = " + Request.QueryString["EventId"].ToString()  + " & EventName = " + Request.QueryString["EventName"].ToString() + " & ForLessChair = " + Request.QueryString["ForLessChair"].ToString();
            if (Request.QueryString["EventAccessId"] == null)
                Response.Redirect("EventManage.aspx");

            BindDropDownUserGroup();
            BindRepeaterMaster(Int32.Parse(Request.QueryString["BlockId"]), Int32.Parse(Request.QueryString["EventDayId"]));
            GetEventAcessAssigned();
        }
    }
    public string CssName { get; set; }
    protected void Page_PreRender(object sender, EventArgs e)
    {
        DataTable dtcss = Portal.TbPublic.SelectAll(null, null, null, null, "ReserveBlitCss", true);
        if (dtcss.Rows.Count > 0)
            CssName = dtcss.Rows[0]["Name"].ToString();
        else
            CssName = "Chair.css";
        Page.Header.DataBind();
    }

    protected void GetChairTypeForEvent(int EventId)
    {
        DataTable dtchairList = new DataTable();
        DataSet dsinfo = ChairType.SelectAll(null, null, new object[] { "EventId", Function.GetIntegerValue(EventId) });
        dtchairList = dsinfo.Tables[0];
        ViewState["ChairType"] = dtchairList;

    }
    public void BindDropDownUserGroup()
    {
        if (Request.QueryString["IdParent"] == "null" || Request.QueryString["IdParent"] == null)
        {
            DataTable dtCategory = UserGroups.SelectAllUserGroupParent();
            if (dtCategory.Rows.Count > 0)
            {
                ASPxTreeView tvNodes = ddNodes.FindControl("tvNodes") as ASPxTreeView;
                CreateTreeViewNodesRecursive(dtCategory, tvNodes.Nodes, "0");
                //tvNodes.ExpandAll();

            }
        }
    }
    private void CreateTreeViewNodesRecursive(DataTable table, TreeViewNodeCollection nodesCollection, string parentID)
    {

        for (int i = 0; i < table.Rows.Count; i++)
        {

            if (table.Rows[i]["IdParent"].ToString() == parentID)
            {
                TreeViewNode node = new TreeViewNode(table.Rows[i]["Title"].ToString(), table.Rows[i]["UserGroupId"].ToString());
                nodesCollection.Add(node);
                CreateTreeViewNodesRecursive(table, node.Nodes, node.Name);
            }
        }
    }

    public class ColsManage
    {
        public Int32 Col { get; set; }


    }
    public string GetColor(string notExist)
    {
        if (notExist.ToLower() == "true")
            return "ChairNoExist";
        else
            return "chairGreen3";

    }
    protected void BindRepeaterMaster(int blockId, int EventDayId)
    {

        dtBlockChair = new DataTable();
        dtBlockChair = Block.GetChairForBlock(blockId, EventDayId);
        if (dtBlockChair != null)
        {
            var result =
                dtBlockChair.AsEnumerable().Select(p => new
                {
                    RowCaption = p.Field<String>("RowCaption"),
                    ChairHallID = p.Field<int>("ChairHallID"),

                })
                    .Select(p => new { RowCaption = p.RowCaption, ChairHallID = p.ChairHallID })
                    .ToList().Distinct().OrderBy(p => p.ChairHallID);

            // rpChair.DataSource = result;
            rpChair.DataSource = result;
            rpChair.DataBind();
            result =
               dtBlockChair.AsEnumerable().Select(p => new
               {
                   RowCaption = p.Field<String>("RowCaption"),
                   ChairHallID = p.Field<int>("ChairHallID"),

               })
                   .Select(p => new { RowCaption = p.RowCaption, ChairHallID = p.ChairHallID })
                   .Where(p => p.RowCaption != null)
                   .ToList().Distinct().OrderBy(p => p.ChairHallID);

            CheckBoxListRowCaption.DataTextField = "RowCaption";
            CheckBoxListRowCaption.DataValueField = "ChairHallID";
            CheckBoxListRowCaption.DataSource = result;
            CheckBoxListRowCaption.DataBind();




            var resultChair =
              dtBlockChair.AsEnumerable().Select(p => new
              {
                  NoExist = p.Field<bool>("NoExist"),
                  ChairID = p.Field<int>("ChairID"),
                  Radif = p.Field<string>("Radif"),
                  ChairHallID = p.Field<int>("ChairHallID"),
                  ChairInRadif = p.Field<string>("ChairInRadif"),
                  ColorNumber = p.Field<string>("ColorNumber"),
                  ChairTypeId = p.Field<int>("ChairTypeId"),
                  col = p.Field<Int64>("col"),
              })
                  .Select(p => new { ColorNumber = p.ColorNumber, NoExist = p.NoExist, ChairID = p.ChairID, Radif = p.Radif, ChairHallID = p.ChairHallID, ChairInRadif = p.ChairInRadif, col = p.col, ChairTypeId = p.ChairTypeId })
                  .ToList().Distinct().OrderBy(p => p.ChairHallID);


            ViewState["Chair"] = dataTableToListEventDay(Helper.LINQToDataTable(resultChair));
        }
    }

    protected void OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {

            string ChairHallId = (e.Item.FindControl("lblChairID") as Label).Text;
            DataList dtlChairs = e.Item.FindControl("dtinr") as DataList;
            var chairHalllist = ChairHall.SelectRow(Int32.Parse(Request.QueryString["BlockId"]));
            if (e.Item.ItemIndex == 0)
            {
                Repeater rpCol = e.Item.FindControl("rpCol") as Repeater;

                List<ColsManage> ColsList = new List<ColsManage>();
                int colsCount = ChairHall.GetMaxChairInRow(Int32.Parse(Request.QueryString["BlockId"]));
                if (chairHalllist.Rows[0]["direction"].ToString() == "42")//42 rtl, 43 ltr
                    for (int k = 0; k < colsCount; k++)
                    {
                        ColsList.Add(new ColsManage { Col = k + 1 });

                    }
                else
                    for (int k = colsCount; k > 0; k--)
                    {
                        ColsList.Add(new ColsManage { Col = k });

                    }
                rpCol.DataSource = ColsList;
                rpCol.DataBind();
            }
            var result =
           dtBlockChair.AsEnumerable().Select(p => new
           {
               NoExist = p.Field<bool>("NoExist"),
               ChairID = p.Field<int>("ChairID"),
               Radif = p.Field<string>("Radif"),
               ChairHallID = p.Field<int>("ChairHallID"),
               ChairInRadif = p.Field<string>("ChairInRadif"),
               ColorNumber = p.Field<string>("ColorNumber"),
               col = p.Field<Int64>("col"),
           })
               .Select(p => new { col = p.col, ChairID = p.ChairID, ChairHallID = p.ChairHallID, Radif = p.Radif, ChairInRadif = p.ChairInRadif, NoExist = p.NoExist, ColorNumber = p.ColorNumber })
               .Where(p => p.ChairHallID == Int32.Parse(ChairHallId))
               .ToList().Distinct();

            if (dtBlockChair.Rows[0]["Direction"].ToString() == "42")//rtl
                dtlChairs.DataSource = result;
            else
                dtlChairs.DataSource = result.Reverse(); ;
            //  DataTable dt2 = Helper.LINQToDataTable(result);
            dtlChairs.DataBind();
        }
    }
    protected void GetEventAcessAssigned(DataTable inputdt = null)
    {
        int EventAccessId = Int32.Parse(Request.QueryString["EventAccessId"]);
        DataTable dtCount = UserGroups.GetAccessAssigned_Count(EventAccessId);
        int totalPages = 0;
        totalPages = Int32.Parse(dtCount.Rows[0]["Count"].ToString());
        int Start = ((grdDetail.PageIndex == 0 ? 1 : grdDetail.PageIndex) * grdDetail.PageSize) - grdDetail.PageSize;
        int End = grdDetail.PageSize;
        DataTable dt = UserGroups.GetAccessAssigned(EventAccessId, Start, End);
        int Pages = totalPages % grdDetail.PageSize == 0 ? totalPages / grdDetail.PageSize : totalPages / grdDetail.PageSize + 1;
        custPager.TotalPages = Pages;
        if (inputdt != null)
        {
            foreach (DataRow drtableOld in inputdt.Rows)
            {
                dt.ImportRow(drtableOld);


            }

        }
        grdDetail.DataSource = dt;
        grdDetail.DataBind();
        Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging2(Pages, pageindex);





    }
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdDetail.PageSize = e.CurrentPageSize;
        grdDetail.PageIndex = e.CurrentPageNumber;
        pageindex = e.CurrentPageNumber;
        GetEventAcessAssigned();
    }
    protected void grdDetail_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdDetail.PageIndex = e.NewPageIndex;
        GetEventAcessAssigned();
    }
    protected void grdDetail_RowCommand(object sender, GridViewCommandEventArgs e)
    {

        if (e.CommandName == "DeleteRow")
        {
            string[] info = e.CommandArgument.ToString().Split('~');
            if (info[1] == "1")//رکوردهایی که هنوز در دیتابیس نرفتند
            {
                btnSubmit.Visible = false;
                List<EventDayChairType> chairList = new List<EventDayChairType>();
                chairList = (List<EventDayChairType>)ViewState["Chair"];
                if (chairList != null)
                {
                    var SelectedChair = chairList.Where(s => s.IsSelected == true)
                                       .Select(r => new
                                       {
                                           Radif = r.Radif,
                                           IsLocal = 1,
                                           ChairId = r.ChairID,
                                           ChairInRadif = r.ChairInRadif,
                                           NationCode = r.NationCode != null ? string.Join(",", r.NationCode) : null,
                                           UserInGroup = r.UserInGroup != null ? string.Join(",", r.UserInGroup) : null,
                                       });
                    DataTable dt = Helper.LINQToDataTable(SelectedChair);
                    DataRow[] dtr = dt.Select("ChairId=" + info[0]);
                    foreach (var drow in dtr)
                    {
                        //var item = new EventDayChairType();
                        //item.ChairID = Int32.Parse(drow.ItemArray[2].ToString());
                        //item.Radif = drow.ItemArray[0].ToString();
                        //item.ChairInRadif= drow.ItemArray[3].ToString();
                        //List<string> lst = new List<string>();
                        //lst.Add(drow.ItemArray[4].ToString());
                        //item.NationCode = lst;
                        // var item = chairList.FirstOrDefault(r => r. == drow.ItemArray[2] && r.checked == newcheckedvalue);
                        var item = chairList.Where(s => s.ChairID.ToString() == drow.ItemArray[2].ToString()).FirstOrDefault();
                        if (item != null)
                            item.IsSelected = false;
                        drow.Delete();
                    }
                    dt.AcceptChanges();
                    GetEventAcessAssigned(dt);
                }

            }
            else
            {
                DataRow Dr_Delete = UserGroups.EventUserGroupAccess_DeleteByChairId(new object[] { "ChairId", Convert.ToInt32(info[0]), "EventAccessId", Request.QueryString["EventAccessId"] });
                GetEventAcessAssigned();
            }
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("alert('{0}')", "عملیات حذف با موفقیت انجام شد ."), true);

        }
    }

    [WebMethod]
    public static bool CheckChild(int UserGroupId)
    {
        DataRow dr = UserGroups.CheckChild(new object[] { "UserGroupId", UserGroupId });
        return (dr[0].ToString() == "0") ? false : true;

    }
    [WebMethod(EnableSession = true)]
   
    public static List<ListItem> GetUserGroup(int UserGroupId) //GetData function
    {
        List<DetailsClass> Detail = new List<DetailsClass>();
        List<ListItem> UserGroup = new List<ListItem>();
        DataTable dtUserAccess = UserGroups.SelectAllUsers(null, null, new object[] { "UserGroupId", UserGroupId });
        foreach (DataRow dtRow in dtUserAccess.Rows)
        {
            UserGroup.Add(new ListItem
            {
                Text = dtRow["NationCode"].ToString(),
                Value = dtRow["UserInGroupId"].ToString()
            });
        }
        HttpContext.Current.Session["UserGroupId"] = UserGroupId;
        return UserGroup;
    }
    public class DetailsClass //Class for binding data
    {
        public string NationCode { get; set; }
        public int UserInGroupId { get; set; }


    }

    private List<Chair> dataTableToList(DataTable dt)
    {

        var convertedList = (from rw in dt.AsEnumerable()
                             select new Chair()
                             {
                                 Col = Convert.ToInt32(rw[6]),
                                 ChairID = Convert.ToInt32(rw[2]),
                                 ChairHallID = Convert.ToInt32(rw[4]),
                                 Radif = Convert.ToString(rw[3]),
                                 ChairInRadif = Convert.ToString(rw[5]),
                                 NoExist = Convert.ToBoolean(rw[1])

                             }).ToList();

        return convertedList;
    }
    private List<EventDayChairType> dataTableToListEventDay(DataTable dt)
    {

        var convertedList = (from rw in dt.AsEnumerable()
                             select new EventDayChairType()
                             {
                                 Col = Convert.ToInt32(rw[6]),
                                 ChairID = Convert.ToInt32(rw[2]),
                                 EventDayId = 0,
                                 ChairTypeId = Convert.ToInt32(rw[7]),
                                 ColorNumber = "",
                                 Radif = Convert.ToString(rw[3]),
                                 ChairInRadif = Convert.ToString(rw[5]),
                                 NotExist = Convert.ToBoolean(rw[1]),
                                 // IsForSell = Convert.ToBoolean(rw[7])
                             }).ToList();

        return convertedList;
    }

    protected void ApplyColor(Table tbcolor)
    {

        DataTable dtchairType = new DataTable();
        DataSet dsinfo = ChairType.SelectAll(null, null, new object[] { "EventId", Int32.Parse(Request.QueryString["EventId"]) });
        dtchairType = dsinfo.Tables[0];
        TableRow t = new TableRow();
        foreach (DataRow itemTypeTicket in dtchairType.Rows)
        {

            TableCell c1 = new TableCell();
            TableCell c2 = new TableCell();

            t.Cells.Add(c2);
            t.Cells.Add(c1);
            c1.Text = itemTypeTicket["ChairTypeName"].ToString() + "\n" + "(" + itemTypeTicket["ChairTypePrice"].ToString() + ")";
            c2.CssClass = itemTypeTicket["ColorNumber"].ToString();
            tbcolor.Rows.Add(t);
        }

        TableCell ct2 = new TableCell();
        TableCell ct3 = new TableCell();

        t.Cells.Add(ct2);
        t.Cells.Add(ct3);

        //پایان تعیین نقشه رنگ
    }


    protected void btnChangeOrder_Click(object sender, EventArgs e)
    {
        pnlchair.Visible = false;
        List<EventDayChairType> chairList = new List<EventDayChairType>();
        chairList = (List<EventDayChairType>)ViewState["Chair"];
        if (chairList != null)
        {

            List<string> nationList = new List<string>();
            List<string> useringroup = new List<string>();
            if ((TextBoxFrom.Text.Length == 0) || (TextBoxEnd.Text.Length == 0))
            {
                MessageBox.Message = "لطفا بازه مربوط با صندلی ها را مشخص کنید.";
                MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
                MessageBox.Visible = true;
                return;

            }
            if (Request.Form["UserInGroupId"] != null || chClear.Checked)
            {
                if (Request.Form["UserInGroupId"] != null)
                {

                    string[] UserInGroupIdList = Request.Form["UserInGroupId"].Split(',');
                    //string[] NationCodeList = Request.Form["NationCode"].Split(',');


                    //for (int i = 0; i < NationCodeList.Length; i++)
                    //{
                    //    nationList.Add(NationCodeList[i]);
                    //    useringroup.Add(UserInGroupIdList[i]);
                    //}

                    for (int i = 0; i < UserInGroupIdList.Length; i++)
                    {
                        string[] info = UserInGroupIdList[i].Split('~');
                        nationList.Add(info[1]);
                        useringroup.Add(info[0]);
                    }
                }
                for (int i = 0; i < CheckBoxListRowCaption.Items.Count; i++)
                {

                    if (CheckBoxListRowCaption.Items[i].Selected)
                    {
                        int IsNumber = -1;
                        if (((!int.TryParse(TextBoxFrom.Text, out IsNumber)) && (int.TryParse(TextBoxEnd.Text, out IsNumber)))
                            || ((int.TryParse(TextBoxFrom.Text, out IsNumber)) && (!int.TryParse(TextBoxEnd.Text, out IsNumber))))
                        {
                            MessageBox.Message = "بازه تعریف شده قابل قبول نمی باشد ";
                            MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
                            MessageBox.Visible = true;
                            return;
                        }

                        for (int j = Int32.Parse(TextBoxFrom.Text); j <= Int32.Parse(TextBoxEnd.Text); j++)
                        {

                            foreach (var chair in chairList)
                            {
                                if ((chair.Radif == CheckBoxListRowCaption.Items[i].Text) && (chair.Col == j))
                                {
                                    //if (!chClear.Checked)
                                    //{
                                    //    chair.IsSelected = true;
                                    //    if (chair.NationCode == null)
                                    //        chair.NationCode = nationList;
                                    //    else
                                    //    {
                                    //        var allnation = chair.NationCode.Concat(nationList).ToList();
                                    //        chair.NationCode = allnation;
                                    //    }
                                    //    if (chair.UserInGroup == null)
                                    //        chair.UserInGroup = useringroup;
                                    //    else
                                    //    {
                                    //        var allUserInGroup = chair.UserInGroup.Concat(useringroup).ToList();
                                    //        chair.UserInGroup = allUserInGroup;
                                    //    }
                                    //}
                                    //else
                                    //{
                                    //    chair.IsSelected = true;
                                    //    chair.NationCode = nationList;
                                    //    //chair.NationCode.RemoveAll(x => !nationList.Any(y => y. == x));
                                    //    //var allnation = chair.NationCode.Concat(nationList).ToList();
                                    //    //chair.NationCode = allnation;
                                    //    //var allUserInGroup = chair.UserInGroup.Concat(useringroup).ToList();
                                    //    chair.UserInGroup = useringroup;
                                    //    //chair.UserInGroup.RemoveAll(x => !useringroup.Any(y => y == x));

                                    //}
                                    //break;


                                    if (!chClear.Checked)
                                    {
                                        chair.IsSelected = true;
                                        chair.NationCode = nationList;
                                        chair.UserInGroup = useringroup;
                                    }
                                    else
                                    {
                                        chair.IsSelected = true;
                                        chair.NationCode = nationList;//null;
                                        chair.UserInGroup = useringroup; //null;

                                    }
                                    break;

                                }

                            }

                        }

                    }
                }
                var SelectedChair = chairList.Where(s => s.IsSelected == true)
                                    .Select(r => new
                                    {
                                        IsLocal = 1,
                                        ChairId = r.ChairID,
                                        Radif = r.Radif,
                                        ChairInRadif = r.ChairInRadif,
                                        NationCode = r.NationCode != null ? string.Join(",", r.NationCode) : null,
                                        UserInGroup = r.UserInGroup != null ? string.Join(",", r.UserInGroup) : null,
                                    });
                DataTable dt = Helper.LINQToDataTable(SelectedChair);
                //grdDetail.DataSource = SelectedChair.ToList();
                // grdDetail.DataBind();
                if (SelectedChair.Count() > 0)
                    btnSubmit.Visible = true;
                else
                    btnSubmit.Visible = false;
                if (!chClear.Checked)
                {
                    GetEventAcessAssigned(dt);
                    //CheckBoxListRowCaption.ClearSelection();
                    //TextBoxFrom.Text = TextBoxEnd.Text = "";
                    //chClear.Checked = false;
                    //ddNodes.Value = null;
                }


                ViewState["Chair"] = chairList;
                ViewState["ChangeChair"] = 1;

                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("alert('{0}')", "دسترسی ها اعمال شد ،برای ثبت در دیتابیس دکمه ثبت نهایی را بزنید . "), true);
            }
            else
            {
                btnSubmit.Visible = false;
                BindRepeaterMaster(Int32.Parse(Request.QueryString["BlockId"]), Int32.Parse(Request.QueryString["EventDayId"]));
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("alert('{0}')", "دسترسی کد ملی مورد نظر را انتخاب کنید  "), true);
            }




        }
        else
        {
            btnSubmit.Visible = false;
            ddNodes.Value = null;
            BindRepeaterMaster(Int32.Parse(Request.QueryString["BlockId"]), Int32.Parse(Request.QueryString["EventDayId"]));
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("alert('{0}')", "دوباره تلاش کنید . "), true);
        }
    }
    protected void BindRepeater()
    {

        List<EventDayChairType> chairList = new List<EventDayChairType>();
        chairList = (List<EventDayChairType>)ViewState["Chair"];
        DataTable dtchairtypList = new DataTable();
        dtchairtypList = (DataTable)ViewState["ChairType"];
        DataList dt = null;
        for (int i = 0; i < rpChair.Items.Count; i++)
        {

            dt = (DataList)rpChair.Items[i].FindControl("dtinr");


            for (int j = 0; j < dt.Items.Count; j++)
            {
                LinkButton btn = (LinkButton)dt.Items[j].FindControl("btnChair");
                string sss = btn.ToolTip;
                string[] info = btn.CommandArgument.ToString().Split('~');
                foreach (var chair in chairList)
                {
                    if (chair.ChairID.ToString() == info[1])
                    {
                        foreach (DataRow row in dtchairtypList.Rows)
                        {
                            if ((chair.ChairTypeId == Int32.Parse(row["ChairTypeId"].ToString())) && (!chair.NotExist))
                            {
                                btn.CssClass = row["ColorNumber"].ToString();
                                if (btn.ToolTip.Contains("نوع"))
                                    btn.ToolTip = btn.ToolTip.Substring(0, btn.ToolTip.IndexOf("نوع"));
                                btn.ToolTip += " نوع صندلی : " + row["ChairTypeName"].ToString();
                                break;
                            }
                        }
                    }

                }
            }
        }




    }


    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        var UserGroupId = Session["UserGroupId"].ToString();
        string Message = "";
        btnSubmit.Visible = false;
        btnshowAddAssign.Visible = true;
        List<EventDayChairType> chairList = new List<EventDayChairType>();
        if (ViewState["ChangeChair"] != null)
        {
            chairList = (List<EventDayChairType>)ViewState["Chair"];
            var SelectedChair = chairList.Where(s => s.IsSelected == true)
                                    .Select(r => new
                                    {
                                        ChairId = r.ChairID,
                                        UserInGroupId = r.UserInGroup != null ? string.Join(",", r.UserInGroup) : null
                                    });


            string Xml = "<root>";
            foreach (var chair in SelectedChair)
            {


                Xml += "<item><ChairID>" + chair.ChairId + "</ChairID><UserGroupId>" + UserGroupId + "</UserGroupId><UserInGroupId>" + chair.UserInGroupId + "</UserInGroupId><EventAccessId>" + Request.QueryString["EventAccessId"] + "</EventAccessId></item>";


            }
            Xml += "</root>";
            DataRow dr = null;
            if (chClear.Checked)//حذف انتصاب
                dr = UserGroups.EventUserGroupAccess_DeleteByItemSeleted(new object[] { "xml", Xml });
            else
                dr = Event.InsertRow_EventAccessChair(new object[] { "xml", Xml });

            if (dr != null)
            {
                if (dr[0].ToString() == "0")
                {
                    Message = dr[1].ToString();

                }
                else
                {
                    Message = "عملیات با موفقیت انجام شد .";


                }
                ViewState.Remove("Chair");
                grdDetail.DataSource = null;
                grdDetail.DataBind();
                CheckBoxListRowCaption.ClearSelection();
                pnlchair.Visible = false;
                divShowAddAccess.Visible = true;
                GetEventAcessAssigned();
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "msg", "alert('" + Message + "');", true);

            }


            //ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit('{0}')", " ثبت رکورد با موفقیت انجام شد"), true);
        }
        else
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "msg", "alert('Please attempt all the questions !');", true);
        //  ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit('{0}')", " ابتدا با زدن دکمه اعمال تغییرات ،تغییرات را ثبت کنید"), true);

    }









    protected void btnshowAddAssign_Click(object sender, EventArgs e)
    {
        pnlchair.Visible = true;
        divShowAddAccess.Visible = false;
        CheckBoxListRowCaption.ClearSelection();
        ddNodes.Value = null;
        TextBoxFrom.Text = TextBoxEnd.Text = "";
        chClear.Checked = false;
        btnSubmit.Visible = false;
    }

    protected void btnRefresh_Click(object sender, EventArgs e)
    {
        pnlchair.Visible = false;
        divShowAddAccess.Visible = true;
    }
}