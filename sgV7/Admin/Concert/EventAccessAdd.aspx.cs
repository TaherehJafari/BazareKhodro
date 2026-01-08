using DevExpress.Web;
using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Concert_EventAccessAdd : System.Web.UI.Page
{
    public DataTable dtBlockChair = null;
    public static StringBuilder listChair;
    protected void Page_Load(object sender, EventArgs e)
    {
        Page.Header.DataBind();
        
        if (!IsPostBack)
        {
            lblEventName.Text = Request.QueryString["EventName"].ToString();
            BindDrpSans(Int32.Parse(Request.QueryString["EventId"].ToString()));
            if (Request.QueryString["ForEdit"].ToString() != "0")
            {
                BindData();
            }

        }
    }
    public void BindData()
    {

        DataTable dt = Event.EventAccess_SelectRow(Convert.ToInt32(Request.QueryString["ForEdit"]));
        StartDate.Text = Function.GetNullString(dt.Rows[0]["StartDate"]).Length > 0 ? Function.ConvertToShamsi(DateTime.Parse(Function.GetNullString(dt.Rows[0]["StartDate"]))) : "";
        ExpireDate.Text= Function.GetNullString(dt.Rows[0]["ExpireDate"]).Length > 0 ? Function.ConvertToShamsi(DateTime.Parse(Function.GetNullString(dt.Rows[0]["ExpireDate"]))) : "";
        drpSans.Value = dt.Rows[0]["EventDayId"].ToString();
        drpSans.Enabled = false;
        BindDrpBlock(Int32.Parse(dt.Rows[0]["EventDayId"].ToString()));
        drpBlock.Value = dt.Rows[0]["BlockId"].ToString();
        drpBlock.Enabled = false;

    }
    public string CssName { get; set; }
    
    private void BindDrpSans(Int32 EventId)
    {
        drpSans.Value = null;

        DataTable Dt_sans = EventDay.SelectAllCustom(new object[] { "EventId", Function.GetIntegerValue(EventId) });
        drpSans.DataSource = Dt_sans;
        drpSans.TextField = "EventDayName";
        drpSans.ValueField = "EventDayId";
        drpSans.DataBind();
        drpSans.Items.Insert(0, new ListEditItem("انتخاب کنید", null));
        drpSans.Items.Insert(1, new ListEditItem("همه سانس ها", -1));

    }
    private void BindDrpBlock(Int32 EventDayId)
    {
        DataTable Dt_block = EventDayBlock.GetListBlockForEventDay(EventDayId);
        Dt_block.DefaultView.Sort = "BlockName";
        Dt_block = Dt_block.DefaultView.ToTable();
        drpBlock.DataSource = Dt_block;
        drpBlock.TextField = "BlockName";
        drpBlock.ValueField = "BlockID";
        drpBlock.DataBind();
        drpBlock.Items.Insert(0, new ListEditItem("انتخاب کنید", null));
        drpBlock.Items.Insert(1, new ListEditItem("همه جایگاه ها", -1));

    }
    protected void drpCategory_SelectedIndexChanged(object sender, EventArgs e)
    {

        BindDrpSans(Int32.Parse(Request.QueryString["EventId"].ToString()));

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
    protected void drpSans_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpSans.Value != null)
        {
            drpBlock.Value = null;
            //pnlchair.Visible = false;
           // chAllChair.Checked = true;
            BindDrpBlock(Int32.Parse(drpSans.Value.ToString()));
        }
    }
    protected void Page_PreRender(object sender, EventArgs e)
    {
        DataTable dtcss = Portal.TbPublic.SelectAll(null, null, null, null, "ReserveBlitCss", true);
        if (dtcss.Rows.Count > 0)
            CssName = dtcss.Rows[0]["Name"].ToString();
        else
            CssName = "Chair.css";
        Page.Header.DataBind();
    }

    
    public class ColsManage
    {
        public Int32 Col { get; set; }


    }
    protected void BindRepeaterMaster(int blockId, int EventDayId)
    {
        dtBlockChair = new DataTable();
        dtBlockChair = Block.GetChairForBlock(blockId, EventDayId);
        var result =
            dtBlockChair.AsEnumerable().Select(p => new
            {
                RowCaption = p.Field<String>("RowCaption"),
                ChairHallID = p.Field<int>("ChairHallID"),

            })
                .Select(p => new { RowCaption = p.RowCaption, ChairHallID = p.ChairHallID })
                .ToList().Distinct().OrderBy(p => p.ChairHallID);


       // rpChair.DataSource = result;
       // rpChair.DataBind();
        result =
           dtBlockChair.AsEnumerable().Select(p => new
           {
               RowCaption = p.Field<String>("RowCaption"),
               ChairHallID = p.Field<int>("ChairHallID"),

           })
               .Select(p => new { RowCaption = p.RowCaption, ChairHallID = p.ChairHallID })
               .Where(p => p.RowCaption != "")
               .ToList().Distinct().OrderBy(p => p.ChairHallID);

        //CheckBoxListRowCaption.DataTextField = "RowCaption";
        //CheckBoxListRowCaption.DataValueField = "ChairHallID";
        //CheckBoxListRowCaption.DataSource = result;
        //CheckBoxListRowCaption.DataBind();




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

    protected void OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
       {

            string ChairHallId = (e.Item.FindControl("lblChairID") as Label).Text;
            DataList dtlChairs = e.Item.FindControl("dtinr") as DataList;
           
            if (e.Item.ItemIndex == 0)
            {
                Repeater rpCol = e.Item.FindControl("rpCol") as Repeater;

                List<ColsManage> ColsList = new List<ColsManage>();
                int colsCount = ChairHall.GetMaxChairInRow(Int32.Parse(drpBlock.Value.ToString()));
                for (int k = 0; k < colsCount; k++)
                {
                    ColsList.Add(new ColsManage { Col = k + 1 });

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
           
            dtlChairs.DataBind();
        }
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
                                 
                             }).ToList();

        return convertedList;
    }

    protected void ApplyColor(Table tbcolor)
    {

        DataTable dtchairType = new DataTable();
        DataSet dsinfo = ChairType.SelectAll(null, null, new object[] { "EventId", Int32.Parse(Request.QueryString["EventId"].ToString()) });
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
        //if ((TextBoxFrom.Text.Length == 0) || (TextBoxEnd.Text.Length == 0))
        //{
        //    MessageBox.Message = "لطفا بازه مربوط با صندلی ها را مشخص کنید.";
        //    MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
        //    MessageBox.Visible = true;
        //    return;

        //}

        //List<EventDayChairType> chairList = new List<EventDayChairType>();
        //chairList = (List<EventDayChairType>)ViewState["Chair"];
        //if (listChair == null || listChair.Length == 0)
        //{
        //    listChair = new StringBuilder();
        //    listChair.Append("<root>");
        //    lblMessage.Text = " صندلی های انتخابی : ";
        //}
        
      

        //for (int i = 0; i < CheckBoxListRowCaption.Items.Count; i++)
        //{

        //    if (CheckBoxListRowCaption.Items[i].Selected)
        //    {
        //        int IsNumber = -1;
        //        if (((!int.TryParse(TextBoxFrom.Text, out IsNumber)) && (int.TryParse(TextBoxEnd.Text, out IsNumber)))
        //            || ((int.TryParse(TextBoxFrom.Text, out IsNumber)) && (!int.TryParse(TextBoxEnd.Text, out IsNumber))))
        //        {
        //            MessageBox.Message = "بازه تعریف شده قابل قبول نمی باشد ";
        //            MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
        //            MessageBox.Visible = true;
        //            return;
        //        }

        //        for (int j = Int32.Parse(TextBoxFrom.Text); j <= Int32.Parse(TextBoxEnd.Text); j++)
        //        {

        //            foreach (var chair in chairList)
        //            {
        //                if ((chair.Radif == CheckBoxListRowCaption.Items[i].Text) && (chair.Col == j))
        //                {
        //                    if (!chair.NotExist)
        //                    {
        //                        lblMessage.Text += "ردیف :" + chair.Radif + " ستون : " + chair.Col + " , ";
        //                        listChair.Append("<Item><ChairId>" + chair.ChairID + "</ChairId></Item>");
        //                    }
        //                    break;

        //                }
        //            }

        //        }

        //    }
        //}
       
        //lblMessage.Text = lblMessage.Text.Substring(0, lblMessage.Text.Length - 1);
        //ApplyColor(tbcolor);
        //ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("alert('{0}')", "صندلی های مورد نظر شما انتخاب شدند"), true);
    }
   protected void btnSubmit_Click(object sender, EventArgs e)
    {
       
        string message = "";


        int result = 0;
        result = DateTime.Compare(DateTime.Now.Date, ((DateTime)Function.ConvertToMiladi(StartDate.Text)).Date);
        if (result > 0)
            message += "تاریخ شروع نباید از تاریخ جاری کوچکتر باشد";

        result = DateTime.Compare(DateTime.Now.Date, ((DateTime)Function.ConvertToMiladi(ExpireDate.Text)).Date);
        if (result > 0)
            message += "تاریخ پایان نباید از تاریخ جاری کوچکتر باشد";
        if (message.Length > 0)
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", message), true);
            return;
        }
        int? id = (Request.QueryString["ForEdit"] != null && Request.QueryString["ForEdit"].ToString() != "0") ? Function.GetIntegerValue(Request.QueryString["ForEdit"].ToString()) : Function.GetIntegerValue(DBNull.Value);
            DataRow Dr_Save = Event.InsertRow_EventAccess(Int32.Parse(Request.QueryString["EventId"].ToString()), Function.GetIntegerValue(drpSans.Value == null ? null : Int32.Parse(drpSans.Value.ToString()) == -1 ? null : drpSans.Value), Function.GetIntegerValue(drpBlock.Value == null ? null : Int32.Parse(drpBlock.Value.ToString()) == -1 ? null : drpBlock.Value),(DateTime)PublicMethod.ConvertToMiladi(StartDate.Text), (DateTime)PublicMethod.ConvertToMiladi(ExpireDate.Text), new object[] { "Id", Function.GetIntegerValue(id) });

       
        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save[0]))
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit('{0}')", " ثبت اطلاعات با موفقیت انجام شد"), true);
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", Dr_Save[1].ToString()), true);
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت اطلاعات با مشکل مواجه شده است"), true);



    }
  

    protected void drpBlock_SelectedIndexChanged(object sender, EventArgs e)
    {

        BindRepeaterMaster(Int32.Parse(drpBlock.Value.ToString()), Int32.Parse(drpSans.Value.ToString()));
              
    }

    protected void chAllChair_CheckedChanged(object sender, EventArgs e)
    {
        //if(chAllChair.Checked)

        //    pnlchair.Visible = false;
        //else
        //{
        //    if (Int32.Parse(drpSans.SelectedItem.Value.ToString()) == -1 || Int32.Parse(drpBlock.SelectedItem.Value.ToString()) == -1)

        //    {
        //        pnlchair.Visible = false;
        //        chAllChair.Checked = true;
        //    }
        //    else
        //    {
        //        pnlchair.Visible = true;
        //        ApplyColor(tbcolor);
        //    }
            
        //}
           
       
    }
}