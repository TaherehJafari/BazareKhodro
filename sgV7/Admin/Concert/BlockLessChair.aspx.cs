using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Concert_BlockLessChair : System.Web.UI.Page
{
    public static DataTable dtBlock = null;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request.QueryString["edId"] == null)
                Response.Redirect("EventDayManage.aspx");
            lblSansName.Text = "افزودن صندلی به بلاک های  "+Request.QueryString["Name"];
            BindDropDownPisitionLessChair();
            BindGridBlockLessChair();
         
        }
    }
    public void BindGridBlockLessChair()
    {
        //string EventId = "";
       // EventId = Request.QueryString["EventId"];
        DataTable dt = Block.GetBlokForEvent(null, Int32.Parse(drpPositionLessChair.SelectedValue),null,Int32.Parse(Request.QueryString["edId"]));
        grvBlockLessChair.DataSource = dt;
        grvBlockLessChair.DataBind();

        List<Block> EventDayBlocklist = null;
        EventDayBlocklist = new List<Block>();
        DataSet ds = EventDayBlock.SelectAll(null, null, new object[] { "Id", Request.QueryString["edId"], "IsForLessChair", true });
        dtBlock = ds.Tables[1];
        var h = dtBlock.AsEnumerable().Select(p => new
                 {
                     IsForLessChair = p.Field<bool>("IsForLessChair"),
                    BlockID = p.Field<int>("BlockID"),
                 }).Distinct();

        if (h.Count() > 0)
        {
            DataTable dt2 = Helper.LINQToDataTable(h);
            foreach (GridViewRow item in grvBlockLessChair.Rows)
            {
                Label lblBlockId = (Label)item.FindControl("lblBlockId");
                Label lblBlockName = (Label)item.FindControl("lblBlockName");
                DataRow[] dtResult = dt2.Select("BlockID=" + lblBlockId.Text + "and IsForLessChair=True");
                if (dtResult.Count() > 0)
                {
                    CheckBox chbSelect = (CheckBox)item.FindControl("chbSelect");
                    chbSelect.Checked = true;

                    var h2 = dtBlock.AsEnumerable().Select(p => new
                    {
                        BlockID = p.Field<int>("BlockID"),
                        BlockName = p.Field<string>("BlockName"),
                        PositionName = p.Field<string>("PositionName"),
                        IsEnable = p.Field<bool>("IsEnable"),
                        Enable = p.Field<string>("Enable"),
                       
                    }).Where(x=>x.BlockID.ToString()==lblBlockId.Text).Distinct();

                    DataTable query = Helper.LINQToDataTable(h2);
                    foreach (DataRow dr in query.Rows)
                    {
                        IEnumerable<Block> results = EventDayBlocklist.Where(x => x.BlockId == Int32.Parse(dr["BlockID"].ToString()));
                        if (results.Count() == 0)
                        {
                            EventDayBlocklist.Add(new Block()
                             {
                                 BlockId = Int32.Parse(dr["BlockID"].ToString()),
                                 BlockName = dr["BlockName"].ToString(),
                                 PositionName = dr["PositionName"].ToString(),
                                 IsEnable = bool.Parse(dr["IsEnable"].ToString()),
                                 Enable = dr["Enable"].ToString(),
                                 
                             });
                        }
                    }



                }
            }

            grvSelectBlockLessChair.DataSource = EventDayBlocklist;
            grvSelectBlockLessChair.DataBind();
             ViewState["EventDayBlock"] = EventDayBlocklist;



        }
        else
        {
            grvSelectBlockLessChair.DataSource = null;
            grvSelectBlockLessChair.DataBind();
        
        }
       
      
    }
    protected void grvBlockLessChair_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "SelectAllRow")
        {
            List<Block> EventDayBlock = null;
            if(ViewState["EventDayBlock"] == null)
                EventDayBlock = new List<Block>();
            else
                EventDayBlock = (List<Block>)ViewState["EventDayBlock"];
            for (int i = 0; i < grvBlockLessChair.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grvBlockLessChair.Rows[i].FindControl("chbSelect");
                Label lblBlockId = (Label)grvBlockLessChair.Rows[i].FindControl("lblBlockId");
                Label lblBlockName = (Label)grvBlockLessChair.Rows[i].FindControl("lblBlockName");
                Label lblDirection = (Label)grvBlockLessChair.Rows[i].FindControl("lblDirection");
                if (ch.Checked)
                {
                   
                    IEnumerable<Block> results = EventDayBlock.Where(x => x.BlockId == Int32.Parse(lblBlockId.Text));
                    if (results.Count() == 0)
                    {
                        EventDayBlock.Add(new Block()
                        {
                            BlockId = Int32.Parse(lblBlockId.Text),
                            BlockName = lblBlockName.Text,
                            PositionName = drpPositionLessChair.SelectedItem.Text,
                            Direction = lblDirection.Text,
                            ChairTypeId = 0,
                            IsEnable = true,
                            Enable = "فعال"
                        });
                        
                    }
                   
                }
            }
            if (EventDayBlock.Count > 0)
            {
                grvSelectBlockLessChair.DataSource = EventDayBlock;
                grvSelectBlockLessChair.DataBind();
                ViewState["EventDayBlock"] = EventDayBlock;
            }

        }
    }
    protected void drpPositionLessChair_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindGridBlockLessChair();
    }
    private List<Block> dataTableToList(DataTable dt)
    {

        var convertedList = (from rw in dt.AsEnumerable()
                             select new Block()
                             {
                                 BlockId = Convert.ToInt32(rw[0]),
                                 BlockName = rw[3].ToString(),
                                 PositionName = rw[7].ToString(),
                                 Direction = rw[6].ToString(),
                                 ChairTypeId = Int32.Parse(rw[1].ToString()),
                                 IsEnable = bool.Parse(rw[2].ToString()) ? true : false,
                                 Enable = bool.Parse(rw[2].ToString()) ? "فعال" : "غیر فعال"


                             }).ToList();

        return convertedList;
    }
    public void BindDropDownPisitionLessChair()
    {
        DataTable dt = TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "PositionBlock" });
        drpPositionLessChair.DataSource = dt;
        drpPositionLessChair.DataTextField = "Name";
        drpPositionLessChair.DataValueField = "Value";
        drpPositionLessChair.DataBind();
    }
    protected void OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            DropDownList ddlEnableStatus = (e.Row.FindControl("ddlEnableStatus") as DropDownList);
            Label lblBlockEnable = (e.Row.FindControl("lblBlockEnable") as Label);
                  
            Label lblBlockId = (Label)e.Row.FindControl("lblBlockId");
            ddlEnableStatus.Items.Add(new ListItem("غیرفعال", "0"));
            ddlEnableStatus.Items.Add(new ListItem("فعال", "1"));
            ddlEnableStatus.Items[1].Selected =bool.Parse(lblBlockEnable.Text);

            GridView GridViewChairType = e.Row.FindControl("GridViewChairType") as GridView;
            DataSet dsinfo = ChairType.SelectAll(null, null, new object[] { "EventId", Int32.Parse(Request.QueryString["EventId"]) });
            DataTable dtchair = dsinfo.Tables[0];
                        
            GridViewChairType.DataSource = dtchair;
            GridViewChairType.DataBind();
            if (dtBlock!=null && dtBlock.Rows.Count > 0)
            {
                var h = dtBlock.AsEnumerable().Select(p => new
                  {
                      BlockID = p.Field<int>("BlockID"),
                      ChairCount=p.Field<int?>("ChairCount"),
                      ChairTypeId = p.Field<int>("ChairTypeId"),
                      IsForLessChair = p.Field<bool>("IsForLessChair"),
                  }).Distinct();

                if (h.Count() > 0)
                {
                    DataTable dt2 = Helper.LINQToDataTable(h);
                    foreach (GridViewRow item in GridViewChairType.Rows)
                    {
                        Label lblChairTypeId = (Label)item.FindControl("lblChairTypeId");
                        //Label lblBlockName = (Label)item.FindControl("lblBlockName");
                        DataRow[] dtResult = dt2.Select("ChairTypeId=" + lblChairTypeId.Text + "  and BlockID=" + lblBlockId.Text + "  and IsForLessChair=1");
                        if (dtResult.Count() > 0)
                        {
                            CheckBox chbSelect = (CheckBox)item.FindControl("chbSelect");
                            chbSelect.Checked = true;
                            TextBox txtCount = (TextBox)item.FindControl("txtCount");
                            txtCount.Text = dtResult[0].ItemArray[1].ToString();
                            //txtCount.Text=dtBlock.Select
                        }
                    }
                }
            }
            if (Request.QueryString["edId"] != null)
            {
                //Label lblChairTypeId = (Label)e.Row.FindControl("lblChairTypeId");
                //Label lblBlockId = (Label)e.Row.FindControl("lblBlockId");
                //Label lblBlockEnable = (Label)e.Row.FindControl("lblBlockEnable");
               // ddlEnableStatus.SelectedValue = (lblBlockEnable.Text == "فعال") ? "1" : "0";

            }
        }
    }
    protected void grvSelectBlock_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            List<Block> EventDayBlock = null;
            EventDayBlock = (List<Block>)ViewState["EventDayBlock"];
            for (int i = 0; i < grvSelectBlockLessChair.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grvSelectBlockLessChair.Rows[i].FindControl("chbDelete");
                Label lblBlockId = (Label)grvSelectBlockLessChair.Rows[i].FindControl("lblBlockId");
             
                if (ch.Checked)
                {
                    DataRow Dr_Delete =Block.CheckForDeleteRow(Int32.Parse(lblBlockId.Text), Int32.Parse(Request.QueryString["edId"]),null);
                    if ((Dr_Delete[0].ToString()=="1")|| bool.Parse(Dr_Delete[0].ToString()))
                    {
                        if (EventDayBlock != null)
                        {
                            Block blc = EventDayBlock.Where(z => z.BlockId == Int32.Parse(lblBlockId.Text)).FirstOrDefault();
                            EventDayBlock.Remove(blc);
                            
                        }
                    }
                    else
                    {
                        MessageBox.Message = "امکان حذف جایگاه فوق به دلیل انجام فرایند فروش بلیت در آن امکان پذیر نیست";
                        MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
                        MessageBox.Visible = true;
                        return;

                    }

                }
            }

            grvSelectBlockLessChair.DataSource = EventDayBlock;
            grvSelectBlockLessChair.DataBind();
            ViewState["EventDayBlock"] = EventDayBlock;
            MessageBox.Message = "حذف جایگاه با موفقیت انجام شد .";
            MessageBox.MessageType = HRaz.MessageBox.MessageType.Submit;
            MessageBox.Visible = true;
            return;
        }
    }
    protected void btnInsert_Click(object sender, EventArgs e)
    {
       
        if ((grvSelectBlockLessChair.Rows.Count == 0) && ((Request.QueryString["HallType"] != null) && (Request.QueryString["HallType"] == "0")))
        {
            MessageBox.Message = "هیچ جایگاهی برای برگزاری کنسرت انتخاب نشده ";
            MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
            MessageBox.Visible = true;
            return;

        }
        
        Int32 eventDayId = Int32.Parse(Request.QueryString["edId"]);
        DataRow Dr_Save_eventdayblock = null;
        string Xml = "<root>";
        foreach (GridViewRow item in grvSelectBlockLessChair.Rows)
        {
            DropDownList ddlEnableStatus = item.FindControl("ddlEnableStatus") as DropDownList;
            Label lblBlockId = (Label)item.FindControl("lblBlockId");
            GridView GridViewChairType = item.FindControl("GridViewChairType") as GridView;
            foreach (GridViewRow itemChairType in GridViewChairType.Rows)
            {
                CheckBox chbSelect = (CheckBox)itemChairType.FindControl("chbSelect");
                Label lblChairTypeId = (Label)itemChairType.FindControl("lblChairTypeId");
                TextBox txtCount = (TextBox)itemChairType.FindControl("txtCount");
               
                if (chbSelect.Checked)
                {
                    Xml += "<item><EventDayId>" + eventDayId.ToString() + "</EventDayId><BlockId>" + lblBlockId.Text + "</BlockId><ChairTypeId>" + lblChairTypeId.Text + "</ChairTypeId><Enable>" + ddlEnableStatus.SelectedValue + "</Enable><CountChair>" + txtCount.Text + "</CountChair><IsForLessChair>1</IsForLessChair></item>";
                  
                }
            }



        }
        Xml += "</root>";
        EventDayBlock.InsertRow(new object[] { "Data", Xml });
        ViewState["EventDayBlock"] = null;
        ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
    }
}