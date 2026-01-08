using DevExpress.Web;
using DevExpress.Web.ASPxTreeList;
using Portal;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Concert_HallSportReport : System.Web.UI.Page
{
  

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
    protected void Page_Load(object sender, EventArgs e)
    {


        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 160))
                    Response.Redirect("~/Admin/NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 160);
                    ViewState.Add("Permission", dtpermisson);



                }
            }

            BindDrpHall();



        }



    }
  

    public bool CheckDate(string Date)
    {
        bool result = true;
        DateTime EndDate = DateTime.Parse(Date);
        if (EndDate.Date < DateTime.Now.Date)
            result = false;

        return result;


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
    private void BindDrpHall()
    {
        DataTable Dt_Category = Hall.SelectAll_Hall(Int32.Parse(Session["Admin"].ToString()),1);
        drpCategoryHall.DataSource = Dt_Category;
        drpCategoryHall.TextField = "Name";
        drpCategoryHall.ValueField = "HallId";
        drpCategoryHall.DataBind();
        drpCategoryHall.Items.Insert(0, new ListEditItem("انتخاب کنید", null));

    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        DataSet ds = Hall.Hall_GetReportHallSport(Int32.Parse(drpCategoryHall.Value.ToString()));
        lblHallName.Text = drpCategoryHall.Text;
        lblSansTime.Text = " از "+ds.Tables[0].Rows[0]["StartDate"].ToString() + " تا " + ds.Tables[0].Rows[0]["EndDate"].ToString();

    }

    protected void imgbtnExport_Click(object sender, ImageClickEventArgs e)
    {

        ExportGridToExcel();

    }
    private void ExportGridToExcel()
    {
        //Response.Clear();
        //Response.AddHeader("content-disposition", "attachment;filename=FileName.xls");
        //Response.Charset = "";
        //Response.ContentType = "application/vnd.ms-excel";
        //System.IO.StringWriter stringWrite = new System.IO.StringWriter();
        //System.Web.UI.HtmlTextWriter htmlWrite = new HtmlTextWriter(stringWrite);
        //divshowChair.RenderControl(htmlWrite);
        //Response.Write(stringWrite.ToString());
        //Response.End();

        string FileName = "Sheet" + DateTime.Now.Ticks + ".xls";
        StringWriter strwritter = new StringWriter();
        HtmlTextWriter htmltextwrtter = new HtmlTextWriter(strwritter);
        Response.ContentType = "application/vnd.ms-excel";
        Response.ContentEncoding = System.Text.Encoding.Unicode;
        Response.BinaryWrite(System.Text.Encoding.Unicode.GetPreamble());
        Response.AppendHeader("Content-Disposition", "attachment; filename=" + FileName);
        divshowChair.RenderControl(htmltextwrtter);


        Response.Write(strwritter.ToString());
        Response.End();

    }
}