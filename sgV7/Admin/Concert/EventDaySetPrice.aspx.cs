using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Concert_EventDaySetPrice : System.Web.UI.Page
{
    public DataTable dtBlockChair = null;
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageBox.Visible = false;
        if (!IsPostBack)
        {
            if (Request.QueryString["Id"] == null)
                Response.Redirect("EventManage.aspx");
                       
            BindRepeaterMaster(Int32.Parse(Request.QueryString["Id"]), Request.QueryString["ColorNumber"], Int32.Parse(Request.QueryString["EventDayId"]));
            GetChairTypeForEvent(Int32.Parse(Request.QueryString["EventId"]));
            BindDropDownPrice();
            ApplyColor(tbcolor);
            pnlchair.Visible = true;
            lblCaption.Text = "قیمت گذاری صندلی های  " + Request.QueryString["BlockName"];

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
    public class ColsManage
    {
        public Int32 Col { get; set; }


    }
    protected void BindRepeaterMaster(int blockId, string colorNumber,int EventDayId)
    {
        dtBlockChair = new DataTable();
        dtBlockChair = Block.GetChairForBlock(blockId, EventDayId);
        var result =
            dtBlockChair.AsEnumerable().Select(p => new
                {
                    RowCaption = p.Field<String>("RowCaption"),
                    ChairHallID = p.Field<int>("ChairHallID"),
                    
                })
                .Select(p => new { RowCaption = p.RowCaption, ChairHallID = p.ChairHallID})
                .ToList().Distinct().OrderBy(p=>p.ChairHallID);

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
                .Where(p => p.RowCaption != "")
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
              .Select(p => new { ColorNumber = p.ColorNumber, NoExist = p.NoExist, ChairID = p.ChairID, Radif = p.Radif, ChairHallID = p.ChairHallID, ChairInRadif = p.ChairInRadif, col = p.col, ChairTypeId =p.ChairTypeId })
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
                int colsCount = ChairHall.GetMaxChairInRow(Int32.Parse(Request.QueryString["Id"]));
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
               .Select(p => new { col = p.col, ChairID = p.ChairID, ChairHallID = p.ChairHallID, Radif = p.Radif, ChairInRadif = p.ChairInRadif, NoExist = p.NoExist, ColorNumber = p.ColorNumber})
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
        DataSet dsinfo= ChairType.SelectAll(null, null, new object[] { "EventId", Int32.Parse(Request.QueryString["EventId"]) });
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
    public void BindDropDownPrice()
    {
        DataSet dsinfo = ChairType.SelectAll(null, null, new object[] { "EventId", Int32.Parse(Request.QueryString["EventId"]) });
        DataTable dt = dsinfo.Tables[0];
        drpPrice.DataSource = dt;
        drpPrice.DataTextField = "ChairTypeName";
        drpPrice.DataValueField = "ChairTypeId";
        drpPrice.DataBind();

    }

    protected void btnChangeOrder_Click(object sender, EventArgs e)
    {
        if ((TextBoxFrom.Text.Length == 0) || (TextBoxEnd.Text.Length == 0))
        {
            MessageBox.Message = "لطفا بازه مربوط با صندلی ها را مشخص کنید.";
            MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
            MessageBox.Visible = true;
            return;

        }

        List<EventDayChairType> chairList = new List<EventDayChairType>();
        chairList = (List<EventDayChairType>)ViewState["Chair"];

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
                            chair.ChairTypeId = Int32.Parse(drpPrice.SelectedValue);
                            break;

                        }
                    }

                }

            }
        }

        ViewState["Chair"] = chairList;
        ViewState["ChangeChair"] = 1;
        BindRepeater();
        ApplyColor(tbcolor);
        //  lblMessage.Text = "تغییرات با موفقیت اعمال شد .";
        ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("alert('{0}')", " تغییرات با موفقیت اعمال شد"), true);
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
                               btn.ToolTip= btn.ToolTip.Substring(0, btn.ToolTip.IndexOf("نوع"));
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
       
       // string[] info = Request.QueryString["Param"].Split('~');
        List<EventDayChairType> chairList = new List<EventDayChairType>();
        if (ViewState["ChangeChair"] != null)
        {



         //   DataRow Dr_Delete = EventDayChairType.DeleteRowWithEventDayAndBlock(Int32.Parse(Request.QueryString["EventDayId"]), Int32.Parse(Request.QueryString["Id"]));

          //  if (Dr_Delete != null)
           // {
                chairList = (List<EventDayChairType>)ViewState["Chair"];
                
                 string Xml = "<root>";
                foreach (var chair in chairList)
                {

                    if ((chair.ChairTypeId != 0) && (!chair.NotExist) )
                      //  EventDayChairType.InsertRow(Int32.Parse(Request.QueryString["EventDayId"]), chair.ChairID, chair.ChairTypeId, Int32.Parse(Request.QueryString["Id"]));
                    Xml += "<item><ChairID>" + chair.ChairID + "</ChairID><ChairTypeId>" + chair.ChairTypeId + "</ChairTypeId></item>";

                  
                }
              Xml += "</root>";
              EventDayChairType.Update(Int32.Parse(Request.QueryString["Id"]), Xml, Int32.Parse(Request.QueryString["EventDayId"]));
               
               // int edbId = EventDayBlock.GetEventDayBlockId(Int32.Parse(Request.QueryString["EventDayId"]), Int32.Parse(Request.QueryString["Id"]));
               // SaleStatistics.DeleteRow(edbId);
               
                //string Xml = "<root>";
                //DataTable dtChairTypeInBlock = Block.GetChairTypeOfBlock(Int32.Parse(Request.QueryString["Id"]), Int32.Parse(Request.QueryString["EventDayId"]));
                //foreach (DataRow dr in dtChairTypeInBlock.Rows)
                //{
                //    Xml += "<item><ChairTypeId>" + dr["ChairTypeId"].ToString() + "</ChairTypeId><CountChair>" + dr["CountChair"].ToString() + "</CountChair></item>";
                //    //SaleStatistics.InsertRow(edbId, Int32.Parse(dr["ChairTypeId"].ToString()), Int32.Parse(dr["CountChair"].ToString()),0,null);
                //}
                //Xml += "</root>";
                //DataRow Dr_Save = SaleStatistics.InsertOperationRow(Int32.Parse(Request.QueryString["EventDayId"]), Int32.Parse(Request.QueryString["Id"]),new object[] {  "Data", Xml });
              
            //}
         
        }
        ViewState.Remove("Chair");
        ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit('{0}')", " ثبت رکورد با موفقیت انجام شد"), true);
    }
    protected void btnCancel_Click(object sender, EventArgs e)
    {
       
        if ((TextBoxFrom.Text.Length == 0) || (TextBoxEnd.Text.Length == 0))
        {
            MessageBox.Message = "لطفا بازه مربوط با صندلی ها را مشخص کنید.";
            MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
            MessageBox.Visible = true;
            return;

        }

        List<EventDayChairType> chairList = new List<EventDayChairType>();
        chairList = (List<EventDayChairType>)ViewState["Chair"];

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
                            chair.ChairTypeId = Int32.Parse(Request.QueryString["ChairTypeId"]);
                            break;

                        }
                    }

                }

            }
        }

        ViewState["Chair"] = chairList;
        BindRepeater();
        ApplyColor(tbcolor);
    }
    //protected void btnClear_Click(object sender, EventArgs e)
    //{

    //}
}