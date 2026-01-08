using Portal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using ConnLibrary;

public partial class Admin_Concert_ShowChairHall : System.Web.UI.Page
{
    private static List<ChairHall> MainchairHalllist = new List<ChairHall>();
    private static List<Chair> MainchairList = new List<Chair>();
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageBox.Visible = false;
        if (!IsPostBack)
        {
            if (Request.QueryString["Id"] == null)
                Response.Redirect("BlockManage.aspx");
            if (Request.QueryString["ChangeOrder"] != null)
            {
                divChangeOrderstep.Visible = true;
                btnEdit.Visible = false;
                DataTable chairHalllist = new DataTable();
                chairHalllist = ChairHall.SelectRow(Int32.Parse(Request.QueryString["Id"]));
                DataTable dtchairList = new DataTable();
                dtchairList = Chair.SelectRowWithBlock(Int32.Parse(Request.QueryString["Id"]), true, null);
                MainchairList = dataTableToList(dtchairList);
                MainchairHalllist = dataTableToListChairHall(chairHalllist);
                ViewState["Chair"] = dataTableToList(dtchairList);
                ViewState["ChairHall"] = dataTableToListChairHall(chairHalllist);
            }
            else
            {
                divChangeOrderstep.Visible = false;
                btnEdit.Visible = true;

            }
            lblBlockName.Text = "مشاهده چیدمان صندلی های " + Request.QueryString["BlockName"];
            BindRepeaterMaster();
        }
    }
    public class ColsManage
    {
        public Int32 Col { get; set; }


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
    protected void BindRepeaterMaster()
    {
        List<ColsManage> ColsList = new List<ColsManage>();
        DataTable dtchairList = new DataTable();
        List<Chair> lstchairList = new List<Chair>();

        DataTable chairHalllist = new DataTable();
        chairHalllist = ChairHall.SelectRow(Int32.Parse(Request.QueryString["Id"]));
        rpChair.DataSource = chairHalllist;
        rpChair.DataBind();

        for (int i = 0; i < rpChair.Items.Count; i++)
        {
            Label lblChairHall = (Label)rpChair.Items[i].FindControl("lblChairID");
            dtchairList = Chair.SelectRow(Int32.Parse(lblChairHall.Text));
            if (i == 0)
            {
                Repeater rpCol = (Repeater)rpChair.Items[i].FindControl("rpCol");


                int colsCount = ChairHall.GetMaxChairInRow(Int32.Parse(Request.QueryString["Id"]));
                ViewState.Add("direction", chairHalllist.Rows[0]["direction"].ToString());
                if (chairHalllist.Rows[0]["direction"].ToString() == "42") //42 rtl ,43 ltr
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
            if (Request.QueryString["Direction"] == "42")//rtl
                ((DataList)rpChair.Items[i].FindControl("dtinr")).DataSource = dtchairList;
            else
            {


                lstchairList = dataTableToList(dtchairList);
                List<Chair>  dtsssss = lstchairList.Where(row => row.ChairHallID == row.ChairHallID).Reverse().ToList();
                ((DataList)rpChair.Items[i].FindControl("dtinr")).DataSource = lstchairList.Where(row => row.ChairHallID == row.ChairHallID).Reverse();
            }

            ((DataList)rpChair.Items[i].FindControl("dtinr")).DataBind();
        }



    }
    protected void BindRepeater()
    {
        List<ChairHall> chairHalllist = new List<ChairHall>();
        List<Chair> chairList = new List<Chair>();
        chairHalllist = (List<ChairHall>)ViewState["ChairHall"];
        chairList = (List<Chair>)ViewState["Chair"];
        rpChair.DataSource = chairHalllist;
        rpChair.DataBind();
        List<ColsManage> ColsList = new List<ColsManage>();
        for (int i = 0; i < rpChair.Items.Count; i++)
        {
            if (i == 0)
            {
                Repeater rpCol = (Repeater)rpChair.Items[i].FindControl("rpCol");


                int colsCount = ChairHall.GetMaxChairInRow(Int32.Parse(Request.QueryString["Id"]));
                if (ViewState["direction"].ToString() == "42") //42 rtl ,43 ltr
                    for (int k = 0; k < colsCount; k++)
                    {
                        ColsList.Add(new ColsManage { Col = k + 1 });

                    }
                else
                    for (int k = colsCount; k > 0; k--)
                    {
                        ColsList.Add(new ColsManage { Col = k });

                    }

                //for (int k = 0; k < colsCount; k++)
                //{
                //    ColsList.Add(new ColsManage { Col = k + 1 });

                //}


                rpCol.DataSource = ColsList;
                rpCol.DataBind();
            }
            if (Request.QueryString["Direction"] == "42")//rtl
                ((DataList)rpChair.Items[i].FindControl("dtinr")).DataSource = chairList.Where(z => z.ChairHallID == chairHalllist[i].ChairHallID);
            else
                ((DataList)rpChair.Items[i].FindControl("dtinr")).DataSource = chairList.Where(z => z.ChairHallID == chairHalllist[i].ChairHallID).Reverse();
            ((DataList)rpChair.Items[i].FindControl("dtinr")).DataBind();
        }

    }



    private List<Chair> dataTableToList(DataTable dt)
    {

        var convertedList = (from rw in dt.AsEnumerable()
                             select new Chair()
                             {
                                 Col = Convert.ToInt32(rw[0]),
                                 ChairID = Convert.ToInt32(rw[1]),
                                 ChairHallID = Convert.ToInt32(rw[2]),
                                 Radif = Convert.ToString(rw[3]),
                                 ChairInRadif = Convert.ToString(rw[4]),
                                 NoExist = Convert.ToBoolean(rw[5]),
                                 BlockNameChair = rw[6].ToString()
                             }).ToList();

        return convertedList;
    }
    private List<ChairHall> dataTableToListChairHall(DataTable dt)
    {

        var convertedList = (from rw in dt.AsEnumerable()
                             select new ChairHall()
                             {
                                 ChairHallID = Convert.ToInt32(rw[0]),
                                 RowNumber = Convert.ToInt32(rw[1]),
                                 ChairCountInRow = Convert.ToInt32(rw[2]),
                                 BlockId = Convert.ToInt32(rw[3]),
                                 RowCaption = Convert.ToString(rw[4]),
                                 FirstChairNumber = Convert.ToString(rw[5])

                             }).ToList();

        return convertedList;
    }
    protected void btnChangeCaption_Click(object sender, EventArgs e)
    {
        List<Chair> chairList = new List<Chair>();
        chairList = (List<Chair>)ViewState["Chair"];
        int IsNumber = -1;


        for (int i = 0; i < CheckBoxListCaption.Items.Count; i++)
        {

            if (CheckBoxListCaption.Items[i].Selected)
            {
                for (int j = Int32.Parse(txtFrom.Text); j <= Int32.Parse(txtEnd.Text); j++)
                {

                    var products = chairList.Where(p => chairList.Any((l => p.ChairHallID.ToString() == CheckBoxListCaption.Items[i].Value && p.Col >= Int32.Parse(txtFrom.Text) && p.Col <= Int32.Parse(txtEnd.Text)))).ToList();
                    if (chAllowToRow.Items[0].Selected)
                    {
                        int k = 0;
                        foreach (var itemchair in products)
                        {
                            if (!int.TryParse(TextBoxCaption.Text, out IsNumber))
                            {
                                if (TextBoxCaption.Text.Length > 1)
                                {
                                    MessageBox.Message = "کاراکتری برای شروع شماره گذاری ردیف قابل قبول می باشد، که تک کاراکتر باشد ";
                                    MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
                                    MessageBox.Visible = true;
                                    return;
                                }

                                char ch = Convert.ToChar(TextBoxCaption.Text);
                                int num = (int)(ch);
                                itemchair.ChairInRadif = ((Char)((int)(Char.Parse(TextBoxCaption.Text)) + k)).ToString();



                            }
                            else
                            {
                                itemchair.ChairInRadif = (Int32.Parse(TextBoxCaption.Text) + k).ToString();

                            }
                            k++;
                        }

                    }
                    else
                    {
                        int k = 0;
                        foreach (var itemchair in products)
                        {
                            if (!int.TryParse(TextBoxCaption.Text, out IsNumber))
                            {
                                if (TextBoxCaption.Text.Length > 1)
                                {
                                    MessageBox.Message = "کاراکتری برای شروع شماره گذاری ردیف قابل قبول می باشد، که تک کاراکتر باشد ";
                                    MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
                                    MessageBox.Visible = true;
                                    return;
                                }

                                char ch = Convert.ToChar(TextBoxCaption.Text);
                                int num = (int)(ch);
                                itemchair.ChairInRadif = ((Char)((int)(Char.Parse(TextBoxCaption.Text)) - k)).ToString();



                            }
                            else
                            {
                                itemchair.ChairInRadif = (Int32.Parse(TextBoxCaption.Text) - k).ToString();

                            }
                            k++;
                        }



                    }


                }


                //foreach (var chair in chairList)
                //{
                //    if ((chair.Radif == CheckBoxListCaption.Items[i].Text) && (chair.Col.ToString() == txtChair.Text))
                //    {
                //        var products = chairList.Where(p => chairList.Any((l => p.ChairHallID.ToString() == CheckBoxListCaption.Items[i].Value && p.Col >= Int32.Parse(txtFrom.Text) && p.Col <= Int32.Parse(txtEnd.Text)))).ToList();       

                //        if (chAllowToRow.Items[0].Selected)
                //        {
                //            var products = chairList.Where(p => chairList.Any((l => p.Radif == CheckBoxListCaption.Items[i].Text && p.ChairID >= chair.ChairID))).ToList();



                //            int k = 0;
                //            foreach (var itemchair in products)
                //            {
                //                 if (!int.TryParse(TextBoxCaption.Text, out IsNumber))
                //                 {
                //                     if (TextBoxCaption.Text.Length > 1)
                //                     {
                //                         MessageBox.Message = "کاراکتری برای شروع شماره گذاری ردیف قابل قبول می باشد، که تک کاراکتر باشد ";
                //                         MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
                //                         MessageBox.Visible = true;
                //                         return;
                //                     }

                //                     char ch = Convert.ToChar(TextBoxCaption.Text);
                //                     int num = (int)(ch);
                //                     itemchair.ChairInRadif = ((Char)((int)(Char.Parse(TextBoxCaption.Text)) + k)).ToString();



                //                 }
                //                 else
                //                 {
                //                     itemchair.ChairInRadif = (Int32.Parse(TextBoxCaption.Text) + k).ToString();

                //                 }
                //                 k++;
                //            }

                //        }
                //        else
                //        {
                //            chair.ChairInRadif = TextBoxCaption.Text;
                //            break;
                //        }


                //    }
                //}
            }
        }
        ViewState["Chair"] = chairList;
        BindRepeater();

        foreach (ListItem item in CheckBoxListRowCaption.Items)
        {
            if (item.Text.Length == 0)
                item.Attributes.Add("style", "display:none");
        }
        foreach (ListItem item in CheckBoxListCaption.Items)
        {
            if (item.Text.Length == 0)
                item.Attributes.Add("style", "display:none");
        }
        CheckBoxListCaption.ClearSelection();
        TextBoxCaption.Text = String.Empty;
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

        List<Chair> chairList = new List<Chair>();
        chairList = (List<Chair>)ViewState["Chair"];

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
                        if ((chair.ChairHallID.ToString() == CheckBoxListRowCaption.Items[i].Value))
                        {
                            if (((chair.Col) == j && chair.NoExist == false))
                            {
                                chair.NoExist = true;
                                break;
                            }

                        }
                    }

                }

            }
        }
        ViewState["Chair"] = chairList;
        BindRepeater();
        CheckBoxListRowCaption.ClearSelection();
        TextBoxFrom.Text = TextBoxEnd.Text = String.Empty;

    }
    protected void btnEdit_Click(object sender, EventArgs e)
    {
        if (Block.CheckForEditOrDel(new object[] { "BlockId", Function.GetNullString(Request.QueryString["Id"]) }) == 1)
        {
            divChangeOrder.Visible = true;
            DataTable chairHalllist = new DataTable();
            chairHalllist = ChairHall.SelectRow(Int32.Parse(Request.QueryString["Id"]));
            DataTable dtchairList = new DataTable();
            dtchairList = Chair.SelectRowWithBlock(Int32.Parse(Request.QueryString["Id"]), true, null);
            ViewState["Chair"] = dataTableToList(dtchairList);
            MainchairList = dataTableToList(dtchairList);
            MainchairHalllist = dataTableToListChairHall(chairHalllist);
            ViewState["ChairHall"] = dataTableToListChairHall(chairHalllist);
            //CbRowBlock.DataTextField= 
            CheckBoxListRowCaption.DataTextField = CheckBoxListCaption.DataTextField = CheckBoxListChangeRowCaption.DataTextField = "RowNumber";
            // CbRowBlock.DataValueField =
            CheckBoxListRowCaption.DataValueField = CheckBoxListCaption.DataValueField = CheckBoxListChangeRowCaption.DataValueField = "ChairHallID";
            //CbRowBlock.DataSource= 
            CheckBoxListRowCaption.DataSource = CheckBoxListCaption.DataSource = CheckBoxListChangeRowCaption.DataSource = chairHalllist;
            CheckBoxListRowCaption.DataBind();
            //CbRowBlock.DataBind();
            CheckBoxListCaption.DataBind();
            CheckBoxListChangeRowCaption.DataBind();

            foreach (ListItem item in CheckBoxListRowCaption.Items)
            {
                if (item.Text.Length == 0)
                    item.Attributes.Add("style", "display:none");
            }
            foreach (ListItem item in CheckBoxListCaption.Items)
            {
                if (item.Text.Length == 0)
                    item.Attributes.Add("style", "display:none");
            }
        }
        else
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("fail('{0}')", "امکان ویرایش جایگاه، به دلیل انجام عملیات فروش امکان پذیر نمی باشد "), true);

        }
    }
    protected void btnok_Click(object sender, EventArgs e)
    {
        List<Chair> chairList = new List<Chair>();
        chairList = (List<Chair>)ViewState["Chair"];
        List<ChairHall> chairHalllist = new List<ChairHall>();
        chairHalllist = (List<ChairHall>)ViewState["ChairHall"];

        if (chairList.Count > 0)
        {
            if (EventDayBlock.CheckForUseEvent(new object[] { "BlockId", Function.GetNullString(Request.QueryString["Id"]) }) == 0)
            {
                DataRow Dr_Delete = Chair.DeleteRow(Int32.Parse(Request.QueryString["Id"]));

                if (Dr_Delete != null)
                {
                    if (Convert.ToBoolean(Dr_Delete[0]))
                    {
                        DBConnectionManager connManager = new DBConnectionManager();

                        bool result = connManager.Connection.ExecuteSqlBulkCopy("Concert.Chair", chairList);
                        foreach (var chairHall in chairHalllist)
                        {
                            ChairHall.updateRowCaption(chairHall.ChairHallID, chairHall.RowCaption);

                        }
                        BindRepeaterMaster();
                        CheckBoxListRowCaption.ClearSelection();
                        TextBoxFrom.Text = TextBoxEnd.Text = String.Empty;
                        ViewState.Remove("Chair");
                        ViewState.Remove("ChairHall");

                    }

                }
            }
            else
            {
                string Xml = "<root>";
                foreach (var chair in chairList)
                {

                    if ((!chair.NoExist))
                        Xml += "<item> <BlockNameChair>" + chair.BlockNameChair + "</BlockNameChair><ChairID>" + chair.ChairID + "</ChairID><Radif>" + chair.Radif + "</Radif><ChairInRadif>" + chair.ChairInRadif + "</ChairInRadif></item>";


                }
                Xml += "</root>";
                Hall.ChangeOrderHall(Int32.Parse(Request.QueryString["Id"]), new object[] { "ChairId", Xml });


            }
        }
        ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit('{0}')", "ویرایش چیدمان با موفقیت انجام شد"), true);
    }
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        DataTable chairHalllist = new DataTable();
        chairHalllist = ChairHall.SelectRow(Int32.Parse(Request.QueryString["Id"]));
        DataTable dtchairList = new DataTable();
        dtchairList = Chair.SelectRowWithBlock(Int32.Parse(Request.QueryString["Id"]), true, null);
        ViewState["Chair"] = dataTableToList(dtchairList);
        ViewState["ChairHall"] = dataTableToListChairHall(chairHalllist);
        BindRepeater();
    }
    protected void btnCancelCaption_Click(object sender, EventArgs e)
    {
        DataTable chairHalllist = new DataTable();
        chairHalllist = ChairHall.SelectRow(Int32.Parse(Request.QueryString["Id"]));
        DataTable dtchairList = new DataTable();
        dtchairList = Chair.SelectRowWithBlock(Int32.Parse(Request.QueryString["Id"]), true, null);
        ViewState["Chair"] = dataTableToList(dtchairList); ;
        ViewState["ChairHall"] = dataTableToListChairHall(chairHalllist);
        BindRepeater();
    }
    protected void LinkButton1_Click(object sender, EventArgs e)
    {
        List<Chair> chairList = new List<Chair>();
        List<ChairHall> chairHalllist = new List<ChairHall>();
        chairHalllist = (List<ChairHall>)ViewState["ChairHall"];
        chairList = (List<Chair>)ViewState["Chair"];
        for (int i = 0; i < CheckBoxListChangeRowCaption.Items.Count; i++)
        {

            if (CheckBoxListChangeRowCaption.Items[i].Selected)
            {
                // foreach (var chair in chairList)
                //{
                var products = chairList.Where(p => p.ChairHallID.ToString() == CheckBoxListChangeRowCaption.Items[i].Value).ToList();
                var existrow = chairList.Where(p => chairList.Any(l => p.Radif == txtNewRadif.Text && txtNewRadif.Text.Length > 0)).ToList();
                if (existrow.Count == 0)
                {

                    foreach (var itemchair in products)
                    {
                        if (itemchair.ChairHallID.ToString() == CheckBoxListChangeRowCaption.Items[i].Value)
                        {
                            itemchair.Radif = txtNewRadif.Text;

                            var ChairHall = chairHalllist.Where(p => chairHalllist.Any(l => p.ChairHallID == itemchair.ChairHallID)).ToList();

                            foreach (var itemchairhall in ChairHall)
                            {
                                itemchairhall.RowCaption = txtNewRadif.Text;
                            }

                        }
                    }



                }
                else
                {
                    MessageBox.Message = "امکان تعریف سطر با برچسب تکراری وجود ندارد ";
                    MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
                    MessageBox.Visible = true;
                    return;

                }





                // }
            }
        }


        ViewState["Chair"] = chairList;
        ViewState["ChairHall"] = chairHalllist;
        BindRepeater();
        CheckBoxListRowCaption.DataTextField = CheckBoxListCaption.DataTextField = CheckBoxListChangeRowCaption.DataTextField = "RowNumber";
        CheckBoxListRowCaption.DataValueField = CheckBoxListCaption.DataValueField = CheckBoxListChangeRowCaption.DataValueField = "ChairHallID";
        CheckBoxListRowCaption.DataSource = CheckBoxListCaption.DataSource = CheckBoxListChangeRowCaption.DataSource = chairHalllist;
        CheckBoxListRowCaption.DataBind();
        CheckBoxListCaption.DataBind();
        CheckBoxListChangeRowCaption.DataBind();
        foreach (ListItem item in CheckBoxListChangeRowCaption.Items)
        {
            if (item.Text.Length == 0)
                item.Attributes.Add("style", "display:none");
        }
        foreach (ListItem item in CheckBoxListRowCaption.Items)
        {
            if (item.Text.Length == 0)
                item.Attributes.Add("style", "display:none");
        }
        foreach (ListItem item in CheckBoxListCaption.Items)
        {
            if (item.Text.Length == 0)
                item.Attributes.Add("style", "display:none");
        }
        CheckBoxListCaption.ClearSelection();
        CheckBoxListRowCaption.ClearSelection();
        CheckBoxListChangeRowCaption.ClearSelection();
        TextBoxCaption.Text = TextBoxFrom.Text = TextBoxEnd.Text = txtFrom.Text = txtEnd.Text = String.Empty;


        //List<Chair> chairList = new List<Chair>();
        //List<ChairHall> chairHalllist = new List<ChairHall>();
        //chairList = (List<Chair>)ViewState["Chair"];
        //foreach (var chair in chairList)
        //        {
        //                var products = chairList.Where(p => chairList.Any((l => p.ChairHallID.ToString() == txtOldRadif.Text  && p.ChairID == chair.ChairID))).ToList();
        //                var existrow = chairList.Where(p => chairList.Any(l => p.ChairHallID.ToString() == txtNewRadif.Text && p.ChairID == chair.ChairID)).ToList();
        //                if (existrow.Count== 0)
        //                {
        //                    chairHalllist = (List<ChairHall>)ViewState["ChairHall"];
        //                    foreach (var itemchair in products)
        //                    {

        //                        itemchair.Radif = txtNewRadif.Text;
        //                     var ChairHall= chairHalllist.Where(p => chairHalllist.Any(l => p.ChairHallID == itemchair.ChairHallID)).ToList();
        //                     foreach (var itemchairhall in ChairHall)
        //                     {
        //                         itemchairhall.RowCaption = txtNewRadif.Text;
        //                     }
        //                    }


        //                }
        //                else
        //                {
        //                    MessageBox.Message = "امکان تعریف سطر با برچسب تکراری وجود ندارد ";
        //                    MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
        //                    MessageBox.Visible = true;
        //                    return;

        //                }





        //        }


        //ViewState["Chair"] = chairList;
        //ViewState["ChairHall"] = chairHalllist;
        //BindRepeater();
        //CheckBoxListCaption.ClearSelection();
        //TextBoxCaption.Text = String.Empty;
    }
    protected void LinkButton2_Click(object sender, EventArgs e)
    {
        DataTable chairHalllist = new DataTable();
        chairHalllist = ChairHall.SelectRow(Int32.Parse(Request.QueryString["Id"]));
        DataTable dtchairList = new DataTable();
        dtchairList = Chair.SelectRowWithBlock(Int32.Parse(Request.QueryString["Id"]), true, null);
        ViewState["Chair"] = dataTableToList(dtchairList); ;
        ViewState["ChairHall"] = dataTableToListChairHall(chairHalllist);
        BindRepeater();
    }

    protected void btnAddRow_Click(object sender, EventArgs e)
    {
        List<Chair> chairList = (List<Chair>)ViewState["Chair"];
        List<ChairHall> chairHalllist = (List<ChairHall>)ViewState["ChairHall"];
        int chairHallId = ChairHall.GetChairHallId();
        for (int i = 0; i < Int32.Parse(tbRow.Text); i++)
        {
            int IsNumber = -1;
            string RowCaption = "";
            string columnCaption = "";
            int iRowCaption = 0;
            int icolumnCaption = 0;
            bool IsCharRow = false;
            bool IsCharcolumn = false;
            if (!int.TryParse(tbRowCaption.Text, out IsNumber))
            {
                if (tbRowCaption.Text.Length > 1)
                {
                    MessageBox.Message = "کاراکتری برای شروع شماره گذاری ردیف قابل قبول می باشد، که تک کاراکتر باشد ";
                    MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
                    MessageBox.Visible = true;
                    return;
                }
                IsCharRow = true;
                char ch = Convert.ToChar(tbRowCaption.Text);
                int num = (int)(ch);
                if (chRow.Checked)
                {
                    RowCaption = ((Char)((int)(Char.Parse(tbRowCaption.Text)) + i)).ToString();
                    iRowCaption = (int)(Char.Parse(tbRowCaption.Text)) + i;
                }
                else
                {
                    RowCaption = ((Char)((int)(Char.Parse(tbRowCaption.Text)) - i)).ToString();
                    iRowCaption = (int)(Char.Parse(tbRowCaption.Text)) - i;
                }


            }
            else
            {
                if (chRow.Checked)
                {
                    RowCaption = (Int32.Parse(tbRowCaption.Text) + i).ToString();
                    iRowCaption = Int32.Parse(RowCaption) + i;

                }
                else
                {
                    RowCaption = (Int32.Parse(tbRowCaption.Text) - i).ToString();
                    iRowCaption = Int32.Parse(RowCaption) - i;


                }

            }

            //RowCaption = CaptionRow.Text;
            if (!int.TryParse(tbcolumna.Text, out IsNumber))
            {
                if (tbcolumna.Text.Length > 1)
                {
                    MessageBox.Message = "کاراکتری برای شروع شماره گذاری ستون قابل قبول می باشد، که تک کاراکتر باشد ";
                    MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
                    MessageBox.Visible = true;
                    return;
                }
                IsCharcolumn = true;
                char ch = Convert.ToChar(tbcolumna.Text);
                int num = (int)(ch);
                columnCaption = ((Char)((int)(Char.Parse(tbcolumna.Text)))).ToString();
                icolumnCaption = (int)(Char.Parse(tbcolumna.Text));


            }
            else
            {
                columnCaption = (Int32.Parse(tbcolumna.Text)).ToString();
                icolumnCaption = Int32.Parse(columnCaption);
            }

            chairHalllist.Add(new ChairHall()
            {
                RowNumber = chairHalllist.Last().RowNumber + 1,
                ChairHallID = chairHallId + i,
                BlockId = Int32.Parse(Request.QueryString["Id"]),
                ChairCountInRow = Int32.Parse(txtColumna.Text),
                RowCaption = RowCaption,
                FirstChairNumber = columnCaption,


            });
            if (ChCol.Checked) //صعودی
            {
                for (int j = 0; j < Int32.Parse(txtColumna.Text); j++)
                {
                    string radif = "";
                    string column = "";
                    if (IsCharRow)
                        radif = ((char)(iRowCaption)).ToString();
                    else
                        radif = (iRowCaption).ToString();

                    if (ChCol.Checked) //صعودی
                    {

                        if (IsCharcolumn)
                            column = ((char)(icolumnCaption + j)).ToString();
                        else
                            column = (icolumnCaption + j).ToString();

                    }
                    //else
                    //{

                    //    if (IsCharcolumn)
                    //        column = ((char)(icolumnCaption - j)).ToString();
                    //    else
                    //        column = (icolumnCaption - j).ToString();


                    //}
                    if (Request.QueryString["Direction"] == "42")//rtl

                        chairList.Add(new Chair()
                        {
                            BlockNameChair = "",
                            ChairHallID = chairHallId + i,
                            ChairID = j + 1,
                            Radif = RowCaption,
                            ChairInRadif = column,
                            Col = j + 1,
                            NoExist = false

                        });

                    else
                        chairList.Add(new Chair()
                        {
                            BlockNameChair = "",
                            ChairHallID = chairHallId + i,
                            ChairID = j + 1,
                            Radif = RowCaption,
                            ChairInRadif = column,
                            Col = Int32.Parse(txtColumna.Text) - j,
                            NoExist = false,
                            Discount = 1//استفاده کمکی از این فیلد برای تشخیص صندلی های تازه اضافه شده

                        });

                }
            }
            else
            {
                for (int j = Int32.Parse(txtColumna.Text), k = 0; j >= 1; j--, k++)
                {
                    string radif = "";
                    string column = "";
                    if (IsCharRow)
                        radif = ((char)(iRowCaption)).ToString();
                    else
                        radif = (iRowCaption).ToString();

                    //if (ChCol.Checked) //صعودی
                    //{

                    //    if (IsCharcolumn)
                    //        column = ((char)(icolumnCaption + j)).ToString();
                    //    else
                    //        column = (icolumnCaption + j).ToString();

                    //}
                    //else
                    //{

                    if (IsCharcolumn)
                        column = ((char)(icolumnCaption - k)).ToString();
                    else
                        column = (icolumnCaption - k).ToString();


                    // }
                    if (Request.QueryString["Direction"] == "42")//rtl

                        chairList.Add(new Chair()
                        {
                            BlockNameChair = "",
                            ChairHallID = chairHallId + i,
                            ChairID = j - 1,
                            Radif = RowCaption,
                            ChairInRadif = column,
                            Col = j - 1,
                            NoExist = false


                        });

                    else
                        chairList.Add(new Chair()
                        {

                            BlockNameChair = "",
                            ChairHallID = chairHallId + i,
                            ChairID = j - 1,
                            Radif = RowCaption,
                            ChairInRadif = column,
                            Col = Int32.Parse(txtColumna.Text) - k,
                            NoExist = false

                        });

                }
            }

        }
        BindRepeater();
    }



    protected void btnCancelChange_Click(object sender, EventArgs e)
    {
        ViewState["Chair"] = MainchairList;
        ViewState["ChairHall"] = MainchairHalllist;
        BindRepeater();
    }

    protected void btnChangeOrderWithAdd_Click(object sender, EventArgs e)
    {
        List<Chair> chairList = new List<Chair>();
        chairList = (List<Chair>)ViewState["Chair"];
        List<ChairHall> chairHalllist = new List<ChairHall>();
        chairHalllist = (List<ChairHall>)ViewState["ChairHall"];
        int chairHallId = ChairHall.GetChairHallId();
        if (chairList.Count > 0)
        {
            DBConnectionManager connManager = new DBConnectionManager();
            List<Chair> chairList2 = new List<Chair>();
            List<ChairHall> chairHalllist2 = new List<ChairHall>();
            chairHalllist2 = chairHalllist.Where(x => x.ChairHallID >= chairHallId).ToList();
            chairList2 = chairList.Where(x => x.ChairHallID >= chairHallId).ToList();
            bool result = connManager.Connection.ExecuteSqlBulkCopy("Concert.ChairHall", chairHalllist2);
            if (result)
            {
                if (connManager.Connection.ExecuteSqlBulkCopy("Concert.Chair", chairList2))
                {

                    int CountAddedChair = chairList2.Count();
                    Hall.ChangeOrderHallStep1Save(Int32.Parse(Request.QueryString["Id"]), CountAddedChair);
                    ViewState.Remove("Chair");
                    ViewState.Remove("ChairHall");
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit('{0}')", "تغییر چیدمان با موفقیت انجام شد"), true);
                }
            }




        }
    }


    //protected void btnCancelBlock_Click(object sender, EventArgs e)
    //{
    //    List<Chair> chairList = new List<Chair>();
    //    chairList = (List<Chair>)ViewState["Chair"];
    //    for (int i = 0; i < CbRowBlock.Items.Count; i++)
    //    {

    //        if (CbRowBlock.Items[i].Selected)
    //        {
    //            for (int j = Int32.Parse(txtBlockFrom.Text); j <= Int32.Parse(txtBlockTo.Text); j++)
    //            {
    //                foreach (var chair in chairList)
    //                {
    //                    if ((chair.Radif == CbRowBlock.Items[i].Text) && (chair.BlockNameChair == txtBlockName.Text))
    //                    {
    //                        chair.BlockNameChair = "";
    //                        break;

    //                    }
    //                }
    //            }
    //        }
    //    }
    //    ViewState["Chair"] = chairList;
    //    BindRepeater();
    //}

    //protected void btnChangeBlock_Click(object sender, EventArgs e)
    //{
    //    List<Chair> chairList = new List<Chair>();
    //    chairList = (List<Chair>)ViewState["Chair"];
    //    int IsNumber = -1;


    //    for (int i = 0; i < CbRowBlock.Items.Count; i++)
    //    {

    //        if (CbRowBlock.Items[i].Selected)
    //        {
    //            for (int j = Int32.Parse(txtBlockFrom.Text); j <= Int32.Parse(txtBlockTo.Text); j++)
    //            {

    //                var products = chairList.Where(p => chairList.Any((l => p.ChairHallID.ToString() == CbRowBlock.Items[i].Value && p.Col >= Int32.Parse(txtBlockFrom.Text) && p.Col <= Int32.Parse(txtBlockTo.Text)))).ToList();

    //                foreach (var itemchair in products)
    //                {

    //                    itemchair.BlockNameChair = txtBlockName.Text;
    //                }

    //            }
    //        }
    //    }
    //    ViewState["Chair"] = chairList;
    //    BindRepeater();

    //    foreach (ListItem item in CbRowBlock.Items)
    //    {
    //        if (item.Text.Length == 0)
    //            item.Attributes.Add("style", "display:none");
    //    }
    //    foreach (ListItem item in CbRowBlock.Items)
    //    {
    //        if (item.Text.Length == 0)
    //            item.Attributes.Add("style", "display:none");
    //    }
    //    CbRowBlock.ClearSelection();
    //    txtBlockName.Text = String.Empty;
    //}
}