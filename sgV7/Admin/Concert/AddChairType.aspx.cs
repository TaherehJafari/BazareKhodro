using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Collections;
using System.Configuration;

public partial class Admin_Concert_AddChairType : System.Web.UI.Page
{
    public string CssName { get; set; }
    protected void Page_PreRender(object sender, EventArgs e)
    {
        DataTable dtcss = Portal.TbPublic.SelectAll(null, null, null, null, "ReserveBlitCss", true);
        if (dtcss.Rows.Count > 0)
            CssName = dtcss.Rows[0]["Name"].ToString();
        else
            CssName = "Chair.css";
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 90))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 90);
                    ViewState.Add("Permission", dtpermisson);
                 
                    if (!Check(3))
                        Response.Redirect("NoAccess.aspx");
                }
            }
            BindDropDownColor();
            DataRow dr = Event.GetCurrency(Function.GetIntegerValue(Request.QueryString["Param"]));
            if (dr != null)
                tbPrice.Attributes["placeholder"] = "قیمت به " + dr[0].ToString();
            else
            {
                DataTable Price = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "Price", "Active", "True" });
                DataRow[] dtPrice = Price.Select("Value1=True");
                tbPrice.Attributes["placeholder"] = dtPrice[0]["Value"].ToString();

            }
            if (Request.QueryString["Id"] != "")
            {
                BindData();

            }

            
        }
    }
    public void BindDropDownColor()
    {
        

        //DataTable dt= TbPublic.SelectAll(null, null, new object[] { "Keyword", "ColorCode" ,"Masterpage", ConfigurationManager.AppSettings["Master"].ToString() });

        //foreach (DataRow row in dt.Rows)
        //{
        //    ListItem lst = new ListItem();
        //    lst.Text= "          ";
        //    lst.Value = row["Name"].ToString();
        //    lst.Attributes.Add("class", row["Name"].ToString());
        //    drpColor.Items.Add(lst);

        //}
        //foreach (DataRow dr in dt.Rows)
        //{
        //    ListItem li = new ListItem(dr["Name"].ToString(), dr["Name"].ToString());
        //    li.Attributes.Add("data-image", "https://ubelit.com/Themes/Concert/images/Chair.png");
        //    drpColor.Items.Add(li);
        //    ListItem item = new ListItem();
        //    item.Value = dr["Name"].ToString();
        //    item.Text = "https://ubelit.com/Themes/Concert/images/Chair.png";
        //    drpColor.Attributes.Add("class", "imageconverter");
        //    item.Attributes.Add("class", dr["Name"].ToString());
        //    drpColor.Attributes.Add("class", dr["Name"].ToString());
        //    drpColor.Items.Add(item);
        //}
        //foreach (DataRow dr in dt.Rows)
        //{
        //    this.drpColor.Items.Add(new ListItem(String.Format("<img class='chairBrown' src='{0}'>", "https://ubelit.com/Themes/Concert/images/Chair.png"), dr["Name"].ToString()));
        //}


        drpColor.DataTextField = "Value1";
        drpColor.DataValueField = "Name";
        drpColor.DataSource = TbPublic.SelectAll(null, null, new object[] { "Keyword", "ColorCode", "MasterName", ConfigurationManager.AppSettings["Master"].ToString() });
        drpColor.DataBind();
        foreach (ListItem item in drpColor.Items)
        {
           
                item.Attributes.Add("Class", item.Value);
          
        }
            // drpColor.Items[0].Attributes.Add("class", "chairBuy");
            UpdatePanel.Update();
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
    public void BindData()
    {
        DataTable Dt_Artist = ChairType.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        if (Dt_Artist.Rows.Count > 0)
        {
            tbTyp.Text = Function.GetNullString(Dt_Artist.Rows[0]["ChairTypeName"]);
            tbPrice.Text = Function.GetNullString(Dt_Artist.Rows[0]["ChairTypePrice"]);
            tbCaption.Text = Function.GetNullString(Dt_Artist.Rows[0]["Caption"]);
            drpColor.SelectedValue = Dt_Artist.Rows[0]["ColorNumber"].ToString();
            chIsForSell.Checked = bool.Parse(Dt_Artist.Rows[0]["IsForSell"].ToString());
           
        }
    }
    protected void btnInsertType_Click(object sender, EventArgs e)
    {

        string EventId = "";
        EventId = Request.QueryString["Param"];
        string HallId = "";
        HallId= Request.QueryString["HallId"];

        DataRow Dr_Save = ChairType.InsertRow(tbTyp.Text, Int32.Parse(tbPrice.Text), drpColor.SelectedValue, tbCaption.Text,Function.GetIntegerValue(EventId), Function.GetIntegerValue(HallId), chIsForSell.Checked, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });
        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save[0]))
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit('{0}')", " ثبت رکورد با موفقیت انجام شد"), true);
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);

      
    }



    protected void drpColor_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
}