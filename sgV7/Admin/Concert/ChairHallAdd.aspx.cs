using ConnLibrary;
using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Concert_ChairHallAdd : System.Web.UI.Page
{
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
        MessageBox.Visible = false;
        if (!IsPostBack)
        {
            if (Request.UrlReferrer != null)
            {
                ViewState["RefUrl"] = Request.UrlReferrer;//آدرس صفحه ای که از آن به این آمده ایم
            }

            if (Request.QueryString["Id"] == null)
            {
                //object refUrl = ViewState["RefUrl"];
                //if (refUrl != null)
                Response.Redirect(ViewState["RefUrl"].ToString());

            }
            lblBlockName.Text = "ایجاد چیدمان صندلی های " + Request.QueryString["BlockName"];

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
    protected void btnInsertRow_Click(object sender, EventArgs e)
    {
        if ((Int32.Parse(tbRow.Text) > 0) && (Int32.Parse(txtColumna.Text)) > 0)
        {
            int IsNumber = -1;
            string msg = "";
            if (!int.TryParse(tbcolumna.Text, out IsNumber))
            {
                if (tbcolumna.Text.Length > 1)
                    msg += "کاراکتری برای شروع شماره گذاری ستون قابل قبول می باشد، که تک کاراکتر باشد" + "<br>";


            }
            if (!int.TryParse(tbRowCaption.Text, out IsNumber))
            {
                if (tbRowCaption.Text.Length > 1)
                    msg += "کاراکتری برای شروع شماره گذاری ردیف قابل قبول می باشد، که تک کاراکتر باشد" + "<br>";


            }
            if (msg.Length > 0)
            {
                MessageBox.Message = msg;
                MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
                MessageBox.Visible = true;
                return;
            }
            btnchair.Visible = true;
            List<ChairHall> chairlist = new List<ChairHall>();
            if (chRow.Checked)
                for (int i = 0; i < Int32.Parse(tbRow.Text); i++)
                {
                    ChairHall listRow = new ChairHall();
                    listRow.RowNumber = i + 1;
                    if (int.TryParse(tbRowCaption.Text, out IsNumber))
                    {
                        listRow.RowCaption = (Int32.Parse(tbRowCaption.Text) + i).ToString();
                    }
                    else
                    {
                        listRow.RowCaption = ((Char)((int)(Char.Parse(tbRowCaption.Text)) + i)).ToString();
                    }

                    listRow.ChairCountInRow = Int32.Parse(txtColumna.Text);
                    listRow.FirstChairNumber = tbcolumna.Text;
                    chairlist.Add(listRow);

                }
            else
                for (int i = Int32.Parse(tbRow.Text), k = 0; i >= 1; i--, k++)
                {
                    ChairHall listRow = new ChairHall();
                    listRow.RowNumber = i;
                    if (int.TryParse(tbRowCaption.Text, out IsNumber))
                    {
                        listRow.RowCaption = (Int32.Parse(tbRowCaption.Text) - k).ToString();
                    }
                    else
                    {
                        listRow.RowCaption = ((Char)((int)(Char.Parse(tbRowCaption.Text)) - k)).ToString();
                    }

                    listRow.ChairCountInRow = Int32.Parse(txtColumna.Text);
                    listRow.FirstChairNumber = tbcolumna.Text;
                    chairlist.Add(listRow);

                }
            gvChair.DataSource = chairlist;
            gvChair.DataBind();
            chairlist.Clear();

        }
        else
        {
            MessageBox.Message = "لطفا تعداد ردیف سالن و تعداد ستون را مشخص کنید";
            MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
            MessageBox.Visible = true;

        }
        divshowDeatil.Visible = true;
    }
    protected void btnchair_Click(object sender, EventArgs e)
    {
        if (gvChair.Rows.Count > 0)
        {
            for (int i = 0; i < gvChair.Rows.Count; i++)
            {
                TextBox chairInRow = (TextBox)gvChair.Rows[i].Cells[0].FindControl("TextBoxChairInRow");
                TextBox FirstNum = (TextBox)gvChair.Rows[i].Cells[0].FindControl("TextBoxFirst");


                if ((chairInRow.Text == "0") || (FirstNum.Text == "0"))
                {
                    MessageBox.Message = "لطفا تعداد صندلی در هر ردیف و شماره اولین صندلی در هر ردیف را مشخص کنید";
                    MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
                    MessageBox.Visible = true;
                    return;
                }

            }
        }
        List<ChairHall> chairHalllist = new List<ChairHall>();
        List<Chair> chairList = new List<Chair>();
        int chairHallId = ChairHall.GetChairHallId();

        for (int i = 0; i < gvChair.Rows.Count; i++)
        {
            TextBox chairInRow = (TextBox)gvChair.Rows[i].Cells[0].FindControl("TextBoxChairInRow");
            TextBox FirstNum = (TextBox)gvChair.Rows[i].Cells[0].FindControl("TextBoxFirst");
            TextBox CaptionRow = (TextBox)gvChair.Rows[i].Cells[0].FindControl("TextBoxCaption");
            Label Radif = (Label)gvChair.Rows[i].Cells[0].FindControl("lblRadif");
            DropDownList drpDirection = (DropDownList)gvChair.Rows[i].Cells[0].FindControl("drpDirection");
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
            //if (CaptionRow.Text.Length > 0)
            RowCaption = CaptionRow.Text;
            if (!int.TryParse(FirstNum.Text, out IsNumber))
            {
                if (FirstNum.Text.Length > 1)
                {
                    MessageBox.Message = "کاراکتری برای شروع شماره گذاری ستون قابل قبول می باشد، که تک کاراکتر باشد ";
                    MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
                    MessageBox.Visible = true;
                    return;
                }
                IsCharcolumn = true;
                char ch = Convert.ToChar(FirstNum.Text);
                int num = (int)(ch);
                columnCaption = ((Char)((int)(Char.Parse(FirstNum.Text)))).ToString();
                icolumnCaption = (int)(Char.Parse(FirstNum.Text));


            }
            else
            {
                columnCaption = (Int32.Parse(FirstNum.Text)).ToString();
                icolumnCaption = Int32.Parse(columnCaption);
            }

            chairHalllist.Add(new ChairHall()
            {
                RowNumber = i + 1,
                ChairHallID = chairHallId + i,
                BlockId = Int32.Parse(Request.QueryString["Id"]),
                ChairCountInRow = Int32.Parse(chairInRow.Text),
                RowCaption = RowCaption,
                FirstChairNumber = columnCaption

            });

            for (int j = 0; j < Int32.Parse(chairInRow.Text); j++)
            {
                string radif = "";
                string column = "";
                if (IsCharRow)
                    radif = ((char)(iRowCaption)).ToString();
                else
                    radif = (iRowCaption).ToString();

                if (ChCol.Checked) //صعودی
                {
                    if (drpDirection.SelectedValue == "0")//صعودی
                    {
                        //if (Request.QueryString["Direction"] == "42")
                        //{
                        if (IsCharcolumn)
                            column = ((char)(icolumnCaption + j)).ToString();
                        else
                            column = (icolumnCaption + j).ToString();
                        //}
                        //else
                        //{
                        //    if (IsCharcolumn)
                        //        column = ((char)(Int32.Parse(chairInRow.Text) - j)).ToString();
                        //    else
                        //        column = (Int32.Parse(chairInRow.Text) - j).ToString();

                        //}
                    }
                    else////////////////////////////////////////نزولی
                    {
                        if (IsCharcolumn)////////
                            column = ((char)((int)(Char.Parse(FirstNum.Text)) - j)).ToString();
                        else
                            column = (Int32.Parse(FirstNum.Text) - j).ToString();


                    }
                }
                else
                {
                    if (drpDirection.SelectedValue == "1")//نزولی
                    {
                        if (IsCharcolumn)
                            column = ((char)(icolumnCaption - j)).ToString();
                        else
                            column = (icolumnCaption - j).ToString();
                    }
                    else
                    if (drpDirection.SelectedValue == "1")//صعودی
                    {
                        if (IsCharcolumn)
                            column = ((char)(icolumnCaption - j)).ToString();
                        else
                            column = (icolumnCaption - j).ToString();
                    }

                }
                if (Request.QueryString["Direction"] == "42")//rtl

                    chairList.Add(new Chair()
                    {
                        ChairHallID = chairHallId + i,
                        ChairID = j + 1,
                        Radif = RowCaption,
                        ChairInRadif = column,
                        Col = j + 1,
                        NoExist = false,
                        BlockNameChair = ""

                    });

                else
                    chairList.Add(new Chair()
                    {
                        ChairHallID = chairHallId + i,
                        //ChairID = j + 1,//////////////////////////////
                        ChairID = j + 1,//Int32.Parse(chairInRow.Text) - j,
                        Radif = RowCaption,
                        ChairInRadif = column,
                        Col = j + 1,//Int32.Parse(chairInRow.Text) - j,
                        NoExist = false
                        ,
                        BlockNameChair = ""

                    });




            }


        }
        ViewState["ChairHallList"] = chairHalllist;
        ViewState["chair"] = chairList;
        BindRepeater();
        //CbRowBlock.DataTextField =
        CheckBoxListRowCaption.DataTextField = CheckBoxListCaption.DataTextField = CheckBoxListChangeRowCaption.DataTextField = "RowNumber";
        //CbRowBlock.DataValueField = 
        CheckBoxListRowCaption.DataValueField = CheckBoxListCaption.DataValueField = CheckBoxListChangeRowCaption.DataValueField = "ChairHallID";

        //CbRowBlock.DataSource =
        CheckBoxListRowCaption.DataSource = CheckBoxListCaption.DataSource = CheckBoxListChangeRowCaption.DataSource = chairHalllist;
        CheckBoxListRowCaption.DataBind();
        //CbRowBlock.DataBind();
        CheckBoxListCaption.DataBind();
        CheckBoxListChangeRowCaption.DataBind();
        divshowRepeater.Visible = true;
        divChangeOrder.Visible = true;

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
        chairList = (List<Chair>)ViewState["chair"];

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
                        if ((chair.ChairHallID.ToString() == CheckBoxListRowCaption.Items[i].Value) && (chair.Col.ToString() == j.ToString()))
                        {
                            chair.NoExist = true;
                            break;

                        }
                    }

                }
                // }
            }
        }
        ViewState["chair"] = chairList;
        BindRepeater();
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

    }
    public class ColsManage
    {
        public Int32 Col { get; set; }


    }
    protected void BindRepeater()
    {

        List<ChairHall> chairHalllist = new List<ChairHall>();
        List<Chair> chairList = new List<Chair>();
        chairHalllist = (List<ChairHall>)ViewState["ChairHallList"];
        chairList = (List<Chair>)ViewState["chair"];
        rpChair.DataSource = chairHalllist;
        rpChair.DataBind();
        for (int i = 0; i < rpChair.Items.Count; i++)
        {
            if (i == 0)
            {
                Repeater rpCol = (Repeater)rpChair.Items[i].FindControl("rpCol");
                List<ColsManage> ColsList = new List<ColsManage>();
                int colsCount = FindMaxAge(chairList);
                if (Request.QueryString["Direction"] == "42")//42 rtl, 43 ltr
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
    public int FindMaxAge(List<Chair> list)
    {
        if (list.Count == 0)
        {
            throw new InvalidOperationException("Empty list");
        }
        int maxAge = int.MinValue;
        foreach (Chair type in list)
        {
            if (type.Col > maxAge)
            {
                maxAge = Int32.Parse(type.Col.ToString());
            }
        }
        return maxAge;
    }
    protected void btnok_Click(object sender, EventArgs e)
    {
        ChairHall.DeleteRow(Int32.Parse(Request.QueryString["Id"]));
        DBConnectionManager connManager = new DBConnectionManager();
        List<Chair> chairList = new List<Chair>();
        List<ChairHall> chairHalllist = new List<ChairHall>();
        chairList = (List<Chair>)ViewState["chair"];
        chairHalllist = (List<ChairHall>)ViewState["ChairHallList"];
        if (chairList != null)
        {
            bool result = connManager.Connection.ExecuteSqlBulkCopy("Concert.ChairHall", chairHalllist);
            if (result)
            {
                var reducedList = chairList.Select(ch => new { ch.ChairID, ch.ChairHallID, ch.ChairInRadif, ch.NoExist, ch.Radif, ch.BlockNameChair }).ToList();
                if (connManager.Connection.ExecuteSqlBulkCopy("Concert.Chair", reducedList))
                {
                    tbRow.Text = tbRowCaption.Text = txtColumna.Text = String.Empty;
                    chairHalllist.Clear();
                    chairList.Clear();
                    gvChair.DataBind();
                    ViewState.Remove("chair");
                    ViewState.Remove("ChairHallList");
                    // ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit('{0}')", "ثبت رکورد با موفقیت انجام شد"), true);
                    //if(ViewState["RefUrl"]!=null)
                    //    Response.Redirect(ViewState["RefUrl"].ToString());
                    if (ViewState["RefUrl"] != null)
                    {
                        Uri myUri = new Uri(ViewState["RefUrl"].ToString());
                        var q = HttpUtility.ParseQueryString(myUri.Query);
                        string hallId = q["HallId"];
                        string type = q["typ"];
                        string name = q["Name"];
                        Response.Redirect("BlockManage.aspx?HallId=" + hallId + "&typ=" + type + "&PageIndex=" + Request.QueryString["PageIndex"].ToString() + "&Name=" + name);
                    }
                    Response.Redirect("HallManage.aspx");

                }
                else
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
            }
        }

        else
            Response.Redirect("HallManage.aspx");

    }
    protected void btnChangeCaption_Click(object sender, EventArgs e)
    {
        List<Chair> chairList = new List<Chair>();
        chairList = (List<Chair>)ViewState["chair"];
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


                        //foreach (var item in products)
                        //{

                        //    item.ChairInRadif = TextBoxCaption.Text;


                        //}    

                    }


                }
            }
        }
        ViewState["chair"] = chairList;
        BindRepeater();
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

    }
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        List<Chair> chairList = new List<Chair>();
        chairList = (List<Chair>)ViewState["chair"];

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
                if (!int.TryParse(TextBoxFrom.Text, out IsNumber))
                {
                    if ((TextBoxFrom.Text.Length > 1) || (TextBoxEnd.Text.Length > 1))
                    {
                        MessageBox.Message = "کاراکتری برای شروع شماره گذاری ستون قابل قبول می باشد، که تک کاراکتر باشد ";
                        MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
                        MessageBox.Visible = true;
                        return;
                    }
                    for (Char j = Convert.ToChar(TextBoxFrom.Text); j <= Convert.ToChar(TextBoxEnd.Text); j++)
                    {

                        foreach (var chair in chairList)
                        {
                            if ((chair.ChairHallID.ToString() == CheckBoxListRowCaption.Items[i].Value) && (chair.ChairInRadif.ToLower() == j.ToString().ToLower()))
                            {
                                chair.NoExist = false;
                                break;

                            }
                        }

                    }


                }
                else
                {
                    for (int j = Int32.Parse(TextBoxFrom.Text); j <= Int32.Parse(TextBoxEnd.Text); j++)
                    {

                        foreach (var chair in chairList)
                        {
                            if ((chair.ChairHallID.ToString() == CheckBoxListRowCaption.Items[i].Value) && (chair.ChairInRadif == j.ToString()))
                            {
                                chair.NoExist = false;
                                break;

                            }
                        }

                    }
                }
            }
        }
        ViewState["chair"] = chairList;
        BindRepeater();
    }
    protected void btnCancelCaption_Click(object sender, EventArgs e)
    {
        List<Chair> chairList = new List<Chair>();
        chairList = (List<Chair>)ViewState["chair"];
        for (int i = 0; i < CheckBoxListCaption.Items.Count; i++)
        {

            if (CheckBoxListCaption.Items[i].Selected)
            {
                for (int j = Int32.Parse(TextBoxFrom.Text); j <= Int32.Parse(TextBoxEnd.Text); j++)
                {
                    foreach (var chair in chairList)
                    {
                        if ((chair.Radif == CheckBoxListCaption.Items[i].Text) && (chair.ChairInRadif == TextBoxCaption.Text))
                        {
                            chair.ChairInRadif = j.ToString();
                            break;

                        }
                    }
                }
            }
        }
        ViewState["chair"] = chairList;
        BindRepeater();
    }
    //protected void btnClear_Click(object sender, EventArgs e)
    //{
    //    CheckBoxListRowCaption.ClearSelection();
    //    TextBoxFrom.Text = TextBoxEnd.Text = String.Empty;
    //}
    //protected void btnClearCaption_Click(object sender, EventArgs e)
    //{
    //    CheckBoxListCaption.ClearSelection();
    //    TextBoxCaption.Text = txtChair.Text = String.Empty;
    //}
    protected void btnBack_Click(object sender, ImageClickEventArgs e)
    {
        Uri myUri = new Uri(ViewState["RefUrl"].ToString());
        Response.Redirect(myUri.ToString());

    }
    protected void LinkButton1_Click(object sender, EventArgs e)
    {
        List<Chair> chairList = new List<Chair>();
        List<ChairHall> chairHalllist = new List<ChairHall>();
        chairHalllist = (List<ChairHall>)ViewState["ChairHallList"];
        chairList = (List<Chair>)ViewState["chair"];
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
        ViewState["ChairHallList"] = chairHalllist;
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
    }

    //protected void btnCancelBlock_Click(object sender, EventArgs e)
    //{
    //    List<Chair> chairList = new List<Chair>();
    //    chairList = (List<Chair>)ViewState["chair"];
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
    //    ViewState["chair"] = chairList;
    //    BindRepeater();
    //}

    //protected void btnChangeBlock_Click(object sender, EventArgs e)
    //{
    //   List<Chair> chairList = new List<Chair>();
    //    chairList = (List<Chair>)ViewState["chair"];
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
    //    ViewState["chair"] = chairList;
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