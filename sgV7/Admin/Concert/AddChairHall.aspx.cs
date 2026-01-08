using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data.SqlClient;
using ConnLibrary;
using System.Reflection;
using System.Configuration;


public partial class Admin_Concert_AddChairHall : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageBox.Visible = false;
        if (!IsPostBack)
        {
            lblBlockName.Text ="ایجاد چیدمان صندلی های " +Request.QueryString["BlockName"];

        }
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

            for (int i = 0; i < Int32.Parse(tbRow.Text); i++)
            {
                ChairHall listRow = new ChairHall();
                listRow.RowNumber = i + 1;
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
                RowCaption = ((Char)((int)(Char.Parse(tbRowCaption.Text)) + i)).ToString();
                iRowCaption = (int)(Char.Parse(tbRowCaption.Text)) + i;


            }
            else
            {
                RowCaption = (Int32.Parse(tbRowCaption.Text) + i).ToString();
                iRowCaption = Int32.Parse(RowCaption);
            }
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

                if (IsCharcolumn)
                    column = ((char)(icolumnCaption + j)).ToString();
                else
                    column = (icolumnCaption + j).ToString();
                chairList.Add(new Chair()
                {
                    ChairHallID = chairHallId + i,
                    ChairID=j+1,
                    Radif = radif,
                    ChairInRadif = column,
                    Col=j+1,
                    NoExist = false

                });

            }


        }
        ViewState["ChairHallList"] = chairHalllist;
        ViewState["chair"] = chairList;
        BindRepeater();
        CheckBoxListRowCaption.DataTextField = CheckBoxListCaption.DataTextField = "RowCaption";
        CheckBoxListRowCaption.DataValueField = CheckBoxListCaption.DataValueField = "ChairHallID";
        CheckBoxListRowCaption.DataSource = CheckBoxListCaption.DataSource = chairHalllist;
        CheckBoxListRowCaption.DataBind();
        CheckBoxListCaption.DataBind();
      
        divChangeOrder.Visible = true;

    }
    public DataTable ToDataTable<T>(List<T> items)
    {

        DataTable dataTable = new DataTable(typeof(T).Name);

        //Get all the properties

        PropertyInfo[] Props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

        foreach (PropertyInfo prop in Props)
        {

            //Setting column names as Property names

            dataTable.Columns.Add(prop.Name);

        }

        foreach (T item in items)
        {

            var values = new object[Props.Length];

            for (int i = 0; i < Props.Length; i++)
            {

                //inserting property values to datatable rows

                values[i] = Props[i].GetValue(item, null);

            }

            dataTable.Rows.Add(values);

        }

        //put a breakpoint here and check datatable

        return dataTable;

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
                //if (!int.TryParse(TextBoxFrom.Text, out IsNumber))
                //{
                //    if ((TextBoxFrom.Text.Length > 1) || (TextBoxEnd.Text.Length > 1))
                //    {
                //        MessageBox.Message = "کاراکتری برای شروع شماره گذاری ستون قابل قبول می باشد، که تک کاراکتر باشد ";
                //        MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
                //        MessageBox.Visible = true;
                //        return;
                //    }
                //    for (Char j = Convert.ToChar(TextBoxFrom.Text); j <= Convert.ToChar(TextBoxEnd.Text); j++)
                //    {

                //        foreach (var chair in chairList)
                //        {
                //            if ((chair.Radif == CheckBoxListRowCaption.Items[i].Text) && (chair.ChairInRadif.ToLower() == j.ToString().ToLower()))
                //            {
                //                chair.NoExist = true;
                //                break;

                //            }
                //        }

                //    }


                //}
                //else
                //{
                    for (int j = Int32.Parse(TextBoxFrom.Text); j <= Int32.Parse(TextBoxEnd.Text); j++)
                    {

                        foreach (var chair in chairList)
                        {
                            if ((chair.Radif == CheckBoxListRowCaption.Items[i].Text) && (chair.Col.ToString() == j.ToString()))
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

            if (Request.QueryString["Direction"] == "42")//rtl
                ((DataList)rpChair.Items[i].FindControl("dtinr")).DataSource = chairList.Where(z => z.ChairHallID == chairHalllist[i].ChairHallID);
            else
                ((DataList)rpChair.Items[i].FindControl("dtinr")).DataSource = chairList.Where(z => z.ChairHallID == chairHalllist[i].ChairHallID).Reverse();
            ((DataList)rpChair.Items[i].FindControl("dtinr")).DataBind();
        }



    }
    protected void btnok_Click(object sender, EventArgs e)
    {
        DBConnectionManager connManager = new DBConnectionManager();
        List<Chair> chairList = new List<Chair>();
        List<ChairHall> chairHalllist = new List<ChairHall>();
        chairList = (List<Chair>)ViewState["chair"];
        chairHalllist = (List<ChairHall>)ViewState["ChairHallList"];
       
        bool result = connManager.Connection.ExecuteSqlBulkCopy("Concert.ChairHall", chairHalllist);
        if (result)
        {
            var reducedList = chairList.Select(ch => new { ch.ChairID,ch.ChairHallID,ch.ChairInRadif,ch.NoExist,ch.Radif}).ToList();
            if (connManager.Connection.ExecuteSqlBulkCopy("Concert.Chair", reducedList))
            {
                tbRow.Text = tbRowCaption.Text = txtColumna.Text = String.Empty;
                chairHalllist.Clear();
                chairList.Clear();
                gvChair.DataBind();
                ViewState.Remove("chair");
                ViewState.Remove("ChairHallList");
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit('{0}')", "ثبت رکورد با موفقیت انجام شد"), true);
            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
        }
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
                foreach (var chair in chairList)
                {
                    if ((chair.Radif == CheckBoxListCaption.Items[i].Text) && (chair.Col.ToString() == txtChair.Text))
                    {
                        if (chAllowToRow.Checked)
                        {
                            var products = chairList.Where(p => chairList.Any((l => p.Radif == CheckBoxListCaption.Items[i].Text && p.ChairID >= chair.ChairID))).ToList();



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
                            chair.ChairInRadif = TextBoxCaption.Text;
                            break;
                        }

                    }
                }
            }
        }
        ViewState["chair"] = chairList;
        BindRepeater();
       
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
                            if ((chair.Radif == CheckBoxListRowCaption.Items[i].Text) && (chair.ChairInRadif.ToLower() == j.ToString().ToLower()))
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
                            if ((chair.Radif == CheckBoxListRowCaption.Items[i].Text) && (chair.ChairInRadif == j.ToString()))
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
                foreach (var chair in chairList)
                {
                    if ((chair.Radif == CheckBoxListCaption.Items[i].Text) && (chair.ChairInRadif == TextBoxCaption.Text))
                    {
                        chair.ChairInRadif = txtChair.Text;
                        break;

                    }
                }
            }
        }
        ViewState["chair"] = chairList;
        BindRepeater();
    }
    protected void btnClear_Click(object sender, EventArgs e)
    {
        CheckBoxListRowCaption.ClearSelection();
        TextBoxFrom.Text = TextBoxEnd.Text = String.Empty;
    }
    protected void btnClearCaption_Click(object sender, EventArgs e)
    {
        CheckBoxListCaption.ClearSelection();
        TextBoxCaption.Text = txtChair.Text = String.Empty;
    }
}