using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class CounselingCenters : System.Web.UI.Page
{
    public static DataTable dt = null;
    public static DataSet ds = null;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
             ds = HallSpecialty.CounselingCentersList(Start, Top, new object[] { });
            if (ds != null && ds.Tables[0].Rows.Count>0)
            {
                HtmlGenericControl divBody = new HtmlGenericControl("div");
                switch (rbSearch.SelectedValue)
                {
                    case "0"://نام مرکز

                        dt = ds.Tables[0];
                        //بدست آوردن لیست مراکز
                        DataView view = new DataView(dt);
                        view.Sort = "HallName";
                        DataTable distinctValues = view.ToTable(true, "HallName", "HallId");
                        drpSearch.DataTextField = "HallName";
                        drpSearch.DataValueField = "HallId";
                        drpSearch.DataSource = distinctValues;
                        drpSearch.DataBind();
                        /////////////////////////////
                       // divCenters.Visible = true;
                        plcInfo.Controls.Clear();
                        divBody.Controls.Clear();
                        //Module_Concert_CounselingCenters Module_Concert_CounselingCenters = (Module_Concert_CounselingCenters)Page.LoadControl("~/Module/Concert_CounselingCenters.ascx");
                        //DataTable dtinfo = dt.Select("HallName like '%" + drpSearch.SelectedItem.Text + "%'").CopyToDataTable();

                        //dtinfo.Columns.Remove("SpecialityName");
                        //dtinfo.Columns.Remove("RowNumber");
                        //view = new DataView(dtinfo);
                        //view.Sort = "HallName";
                        //DataTable dtend = view.ToTable(true, "HallName", "HallId", "HallAddress", "ConsultName", "DegreeName", "Resume", "Workhistory", "Address", "Tell", "SchedulingHall", "AllSpecialtyTitle", "HallConsultingAccessId", "CommentStatusId");
                        //dtend.Columns.Add();
                        //dtend.Columns.Add("RowNumber", typeof(System.Int32));
                        //int index = 1;
                        //foreach (DataRow currentRow in dtend.Rows)
                        //{
                        //    currentRow.BeginEdit();
                        //    currentRow["RowNumber"] = index;
                        //    currentRow.EndEdit();
                        //    index++;
                        //}
                        //Module_Concert_CounselingCenters.dtinfo = dtend;
                        //Module_Concert_CounselingCenters.SearchType = rbSearch.SelectedValue;
                        //Module_Concert_CounselingCenters.SearchParam = drpSearch.SelectedItem.Text;
                        //Module_Concert_CounselingCenters.DataBind();
                        //divBody.Controls.Add(Module_Concert_CounselingCenters);
                        //plcInfo.Controls.Add(divBody);


                        break;
                        //case "1"://عنوان تخصص
                        //    dt = ds.Tables[1];
                        //    //بدست آوردن لیست تخصص ها
                        //    drpSearch.DataTextField = "Title";
                        //    drpSearch.DataValueField = "Id";
                        //    drpSearch.DataSource = dt;
                        //    drpSearch.DataBind();
                        //    divCenters.Visible = true;
                        //    plcInfo.Controls.Clear();
                        //    divBody.Controls.Clear();
                        //    Module_Concert_CounselingCenters Module_Concert_CounselingCenters_Specialty = (Module_Concert_CounselingCenters)Page.LoadControl("~/Module/Concert_CounselingCenters.ascx");
                        //    DataTable dtinfospecial = dt.Select("Title like '%" + drpSearch.SelectedItem.Text + "%'").CopyToDataTable();
                        //    Module_Concert_CounselingCenters_Specialty.dtinfo = dtinfospecial;
                        //    Module_Concert_CounselingCenters_Specialty.SearchType = rbSearch.SelectedValue;
                        //    Module_Concert_CounselingCenters_Specialty.SearchParam = txtTitle.Text;
                        //    Module_Concert_CounselingCenters_Specialty.DataBind();
                        //    divBody.Controls.Add(Module_Concert_CounselingCenters_Specialty);
                        //    plcInfo.Controls.Add(divBody);
                        //    //dt = HallSpecialty.CounselingCentersList(Start, Top, new object[] { "Specialty", txtTitle.Text });
                        //    break;
                        //case "2"://نام مشاور
                        //         // dt = HallSpecialty.CounselingCentersList(Start, Top, new object[] { "ConsultName", txtTitle.Text });
                        //    break;


                }

            }
        }

    }
    public int? Top { get; set; }
    public int? Start { get; set; }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        if (dt != null)
        {
            divCenters.Visible = true;
            plcInfo.Controls.Clear();
            int index = 1;
            HtmlGenericControl divBody = new HtmlGenericControl("div");
            divBody.Controls.Clear();
            Module_Concert_CounselingCenters Module_Concert_CounselingCenters = (Module_Concert_CounselingCenters)Page.LoadControl("~/Module/Concert_CounselingCenters.ascx");
            switch (rbSearch.SelectedValue)
            {
                case "0"://نام مرکز
                  
                    DataView view = new DataView(dt.Select("HallName=" + "'" + drpSearch.SelectedItem.Text + "'").CopyToDataTable());
                    view.Sort = "HallName";
                    DataTable dtend = view.ToTable(true, "HallName", "HallId", "HallAddress", "ConsultName", "DegreeName", "Resume", "Workhistory", "Address","Tell", "SchedulingHall", "AllSpecialtyTitle", "CommentStatusId","HallConsultingId", "TableIdForComment");
                    dtend.Columns.Add("RowNumber", typeof(System.Int32));
                    foreach (DataRow currentRow in dtend.Rows)
                    {
                        currentRow.BeginEdit();
                        currentRow["RowNumber"] = index;
                        currentRow.EndEdit();
                        index++;
                    }
                    
                    Module_Concert_CounselingCenters.dtinfo = dtend.Rows.Count>0? dtend:null;
                    Module_Concert_CounselingCenters.SearchType = rbSearch.SelectedValue;
                    Module_Concert_CounselingCenters.SearchParam = drpSearch.SelectedItem.Text;
                    Module_Concert_CounselingCenters.DataBind();
                    divBody.Controls.Add(Module_Concert_CounselingCenters);
                    plcInfo.Controls.Add(divBody);
                    break;
                case "1"://عنوان تخصص
                    DataRow[] dr = dt.Select("SpecialityName=" + "'" + drpSearch.SelectedItem.Text + "'");
                  
                    foreach (DataRow currentRow in dr)
                    {
                        currentRow.BeginEdit();
                        currentRow["RowNumber"] = index;
                        currentRow.EndEdit();
                        index++;
                    }
                    DataTable dtinfoSpecial = null;
                    if (dr.Count()>0)
                     dtinfoSpecial = dr.CopyToDataTable();
                    Module_Concert_CounselingCenters.dtinfo = dtinfoSpecial;
                    Module_Concert_CounselingCenters.SearchType = rbSearch.SelectedValue;
                    Module_Concert_CounselingCenters.SearchParam = drpSearch.SelectedItem.Text;
                    Module_Concert_CounselingCenters.DataBind();
                    divBody.Controls.Add(Module_Concert_CounselingCenters);
                    plcInfo.Controls.Add(divBody);

                    break;
                case "2"://نام مشاور
                    DataTable dtendConcsult = null;
                    // DataRow[] drConcsult = dt.Select("ConsultName like '%" + drpSearch.SelectedItem.Text + "%'");
                    if (dt.Select("ConsultName=" + "'" + drpSearch.SelectedItem.Text + "'").Count() > 0)
                    {
                        DataView viewConcsult = new DataView(dt.Select("ConsultName=" + "'" + drpSearch.SelectedItem.Text + "'").CopyToDataTable());
                        dtendConcsult = viewConcsult.ToTable(true, "HallName", "HallId", "HallAddress", "ConsultName", "DegreeName", "Resume", "Workhistory", "Address", "Tell", "SchedulingHall", "AllSpecialtyTitle", "CommentStatusId", "HallConsultingId", "TableIdForComment");
                        index = 1;
                        dtendConcsult.Columns.Add("RowNumber", typeof(System.Int32));
                        foreach (DataRow currentRow in dtendConcsult.Rows)
                        {
                            currentRow.BeginEdit();
                            currentRow["RowNumber"] = index;
                            currentRow.EndEdit();
                            index++;
                        }
                    }
                        DataTable dtinforConcsult = (dtendConcsult!=null && dtendConcsult.Rows.Count > 0) ? dtendConcsult : null;
                        Module_Concert_CounselingCenters.dtinfo = dtinforConcsult;
                        Module_Concert_CounselingCenters.SearchType = rbSearch.SelectedValue;
                        Module_Concert_CounselingCenters.SearchParam = drpSearch.SelectedItem.Text;
                        Module_Concert_CounselingCenters.DataBind();
                        divBody.Controls.Add(Module_Concert_CounselingCenters);
                        plcInfo.Controls.Add(divBody);
                 
                    break;


            }
        }
       
    
    }

    protected void rbSearch_SelectedIndexChanged(object sender, EventArgs e)
    {
        if(ds!=null)
        {
            int index = 1;
        HtmlGenericControl divBody = new HtmlGenericControl("div");
            switch (rbSearch.SelectedValue)
            {
                case "0"://نام مرکز


                    //بدست آوردن لیست مراکز
                    DataView view = new DataView(dt);
                    view.Sort = "HallName";
                    DataTable distinctValues = view.ToTable(true, "HallName", "HallId");
                    drpSearch.DataTextField = "HallName";
                    drpSearch.DataValueField = "HallId";
                    drpSearch.DataSource = distinctValues;
                    drpSearch.DataBind();
                   // divCenters.Visible = true;
                    plcInfo.Controls.Clear();
                    divBody.Controls.Clear();
                    Module_Concert_CounselingCenters Module_Concert_CounselingCenters = (Module_Concert_CounselingCenters)Page.LoadControl("~/Module/Concert_CounselingCenters.ascx");

                    view = new DataView(dt.Select("HallName=" + "'" + drpSearch.SelectedItem.Text + "'").CopyToDataTable());
                    view.Sort = "HallName";
                    DataTable dtend = view.ToTable(true, "HallName", "HallId", "HallAddress", "ConsultName", "DegreeName", "Resume", "Workhistory", "Address","Tell", "SchedulingHall", "AllSpecialtyTitle", "CommentStatusId", "HallConsultingId", "TableIdForComment");
                    dtend.Columns.Add();
                    dtend.Columns.Add("RowNumber", typeof(System.Int32));
                    foreach (DataRow currentRow in dtend.Rows)
                    {
                        currentRow.BeginEdit();
                        currentRow["RowNumber"] = index;
                        currentRow.EndEdit();
                        index++;
                    }

                    //DataTable dtinfo = dt.Select("HallName like '%" + drpSearch.SelectedItem.Text + "%'").CopyToDataTable();
                    Module_Concert_CounselingCenters.dtinfo = (dtend.Rows.Count > 0) ? dtend : null; ;
                    Module_Concert_CounselingCenters.SearchType = rbSearch.SelectedValue;
                    Module_Concert_CounselingCenters.SearchParam = drpSearch.SelectedItem.Text;
                    Module_Concert_CounselingCenters.DataBind();
                    divBody.Controls.Add(Module_Concert_CounselingCenters);
                    plcInfo.Controls.Add(divBody);


                    break;
                case "1"://عنوان تخصص

                    //بدست آوردن لیست تخصص ها
                    drpSearch.DataTextField = "Title";
                    drpSearch.DataValueField = "Id";
                    DataView viewSpecial = new DataView(ds.Tables[1]);
                    viewSpecial.Sort = "Title";
                    drpSearch.DataSource = viewSpecial.ToTable();
                    drpSearch.DataBind();
                   // divCenters.Visible = true;
                    plcInfo.Controls.Clear();
                    divBody.Controls.Clear();
                    Module_Concert_CounselingCenters Module_Concert_CounselingCenters_Specialty = (Module_Concert_CounselingCenters)Page.LoadControl("~/Module/Concert_CounselingCenters.ascx");
                    DataRow[] dr = dt.Select("SpecialityName like '%" + drpSearch.SelectedItem.Text + "%'");
                    foreach (DataRow currentRow in dr)
                    {
                        currentRow.BeginEdit();
                        currentRow["RowNumber"] = index;
                        currentRow.EndEdit();
                        index++;
                    }
                    DataTable dtinfospecial = (dr.Count() > 0) ? dr.CopyToDataTable() : null;
                    Module_Concert_CounselingCenters_Specialty.dtinfo = dtinfospecial;
                    Module_Concert_CounselingCenters_Specialty.SearchType = rbSearch.SelectedValue;
                    Module_Concert_CounselingCenters_Specialty.SearchParam = drpSearch.SelectedItem.Text;
                    Module_Concert_CounselingCenters_Specialty.DataBind();
                    divBody.Controls.Add(Module_Concert_CounselingCenters_Specialty);
                    plcInfo.Controls.Add(divBody);

                    break;
                case "2"://نام مشاور
                    drpSearch.DataTextField = "FullName";
                    drpSearch.DataValueField = "Id";
                    DataView viewConcsult = new DataView(ds.Tables[2]);
                    viewConcsult.Sort = "FullName";
                    drpSearch.DataSource = viewConcsult.ToTable();
                    drpSearch.DataBind();
                   // divCenters.Visible = true;
                    plcInfo.Controls.Clear();
                    divBody.Controls.Clear();
                    DataRow[] drConcsult = dt.Select("ConsultName like '%" + drpSearch.SelectedItem.Text + "%'");
                    foreach (DataRow currentRow in drConcsult)
                    {
                        currentRow.BeginEdit();
                        currentRow["RowNumber"] = index;
                        currentRow.EndEdit();
                        index++;
                    }
                    DataTable dtinforConcsult = (drConcsult.Count() > 0) ? drConcsult.CopyToDataTable() : null;
                    Module_Concert_CounselingCenters Module_Concert_CounselingCenters_Consulting = (Module_Concert_CounselingCenters)Page.LoadControl("~/Module/Concert_CounselingCenters.ascx");
                    Module_Concert_CounselingCenters_Consulting.dtinfo = dtinforConcsult;
                    Module_Concert_CounselingCenters_Consulting.SearchType = rbSearch.SelectedValue;
                    Module_Concert_CounselingCenters_Consulting.SearchParam = drpSearch.SelectedItem.Text;
                    Module_Concert_CounselingCenters_Consulting.DataBind();
                    divBody.Controls.Add(Module_Concert_CounselingCenters_Consulting);
                    plcInfo.Controls.Add(divBody);
                    break;

            }
        }
    }
}