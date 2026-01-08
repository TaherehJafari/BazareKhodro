using ConnLibrary;
using Portal;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing.Imaging;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Concert_AddHallSansReserveMethod : System.Web.UI.Page
{
    //public static List<HallSansReserveMethod> HallSansMethodList = new List<HallSansReserveMethod>();
    public static DataTable dtHallSansMethodList = new DataTable();
    public static DataTable dtHallSansMethodForUpdate = new DataTable();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["Admin"] == null)
        {
            Response.Redirect("~/Admin/Concert/HallManage.aspx");

        }
        
        if (!IsPostBack)
        {
            txtExpireDate.Attributes.Add("readonly", "readonly");
            //if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            //{
            //    if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 86))
            //        Response.Redirect("NoAccess.aspx");
            //    else
            //    {
            //        DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 86);
            //        ViewState.Add("Permission", dtpermisson);
            //        if (!Check(3))
            //            Response.Redirect("NoAccess.aspx");

            //    }
            //}
            lblPageTitle.Text = "مدیریت شیوه های رزرو برای  "+ Request.QueryString["HallName"]; 
            lblExpireDateDes.Text = " (تاریخ انقضاء اعتبار  " + Request.QueryString["EndDate"].ToString() + " می باشد )";
            chMethod.DataTextField = "Name";
            chMethod.DataValueField = "Value";
            chMethod.DataSource = TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "HallReserveMethod" });
            chMethod.DataBind();
            dtHallSansMethodList = new DataTable();
            dtHallSansMethodList.Clear();
            dtHallSansMethodList.Columns.Add("Id", typeof(int));
            dtHallSansMethodList.Columns.Add("HallSportInfoId", typeof(int));
            DataColumn column = new DataColumn();
            column.DataType = System.Type.GetType("System.Int32");
            column.ColumnName = "MinSession";
            column.AllowDBNull = true;
            dtHallSansMethodList.Columns.Add(column);
            DataColumn colMaxSession = new DataColumn();
            colMaxSession.DataType = System.Type.GetType("System.Int32");
            colMaxSession.ColumnName = "MaxSession";
            colMaxSession.AllowDBNull = true;
            dtHallSansMethodList.Columns.Add(colMaxSession);
            DataColumn colType = new DataColumn();
            colType.ColumnName = "Type";
            colType.DataType = System.Type.GetType("System.Int16");
            dtHallSansMethodList.Columns.Add(colType);
            DataColumn colCaption = new DataColumn();
            colCaption.ColumnName = "Caption";
            colCaption.AllowDBNull = true;
            colCaption.DataType = System.Type.GetType("System.String");
            dtHallSansMethodList.Columns.Add(colCaption);
            DataColumn colExpireDate = new DataColumn();
            colExpireDate.ColumnName = "ExpireDate";
            colExpireDate.AllowDBNull = true;
            colExpireDate.DataType = System.Type.GetType("System.DateTime");
            dtHallSansMethodList.Columns.Add(colExpireDate);
            DataColumn colIsActive = new DataColumn();
            colIsActive.ColumnName = "IsActive";
            colIsActive.AllowDBNull = true;
            colIsActive.DataType = System.Type.GetType("System.Boolean");
            dtHallSansMethodList.Columns.Add(colIsActive);
           dtHallSansMethodList.Columns.Add("IsDeleted", typeof(bool));

            if (Request.QueryString["Id"] != "" && Request.QueryString["Id"] != null)
            {
                BindData();
             

            }

        }
    }
    public void BindData()
    {

        dtHallSansMethodForUpdate = HallSansDate.GetHallSportReserveMethod(Convert.ToInt32(Request.QueryString["Id"]));
        if (dtHallSansMethodForUpdate.Rows.Count > 0)
        {
            hfEditId.Value = "1";//ذخیره عدد 1 برای مشخص شدن اینکه در حال ویرایش رکورد هستیم
           // dtHallSansMethodList = dt;
            DataRow dr = dtHallSansMethodForUpdate.Select("Type=" + chMethod.Items[0].Value).FirstOrDefault(); //63 جلسه ای
            if (dr != null)
            {
                txtMinSession.Text = dr["MinSession"].ToString();
                txtMaxSession.Text = dr["MaxSession"].ToString();
                chMethod.Items[0].Selected = true;
                pnlReserveBySession.Visible = true;
            }
            if (dtHallSansMethodForUpdate.Select("Type=" + chMethod.Items[1].Value).FirstOrDefault() != null)
            {
                DataTable dtSesstion = dtHallSansMethodForUpdate.Select("Type=" + chMethod.Items[1].Value+"and IsDeleted=0").CopyToDataTable(); //64 دوره ای
                if (dtSesstion != null)
                {
                    grvHallSportInfo.DataSource = dtSesstion;
                    grvHallSportInfo.DataBind();
                    chMethod.Items[1].Selected = true;
                    pnlReserveByTerm.Visible = true;
                }
            }

            DataRow drRange = dtHallSansMethodForUpdate.Select("Type=" + chMethod.Items[2].Value).FirstOrDefault(); //64 بازه ای
            if (drRange != null)
            {
                chMethod.Items[2].Selected = true;

            }
        }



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



    protected void btnSubmit_Click(object sender, EventArgs e)
    {

        try
        {
            DateTime d1 = (DateTime)Function.ConvertToMiladi(Request.QueryString["StartDate"].ToString());
            DateTime d2 = (DateTime)Function.ConvertToMiladi(Request.QueryString["EndDate"].ToString());
            TimeSpan tt = d2 - d1;
            int totalWeeks = tt.Days / 7;
            if ((txtMaxSession.Text.Length>0) && (Int32.Parse(txtMaxSession.Text) > totalWeeks))
            {
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "حداکثر تعداد جلسات قابل قبول " + totalWeeks.ToString() + " جلسه می باشد "), true);
                return;
            }
            int CountRecord=Int32.Parse(Request.QueryString["Count"]);
            DataRow Dr_Save = null;
            if (hfEditId.Value == "1") //ویرایش
            {
                if (chMethod.Items[0].Selected)//رزرو به صورت جلسه ای
                {
                    DataRow drmain = dtHallSansMethodForUpdate.Select("Type=" + chMethod.Items[0].Value).FirstOrDefault(); //63 جلسه ای
                    if (drmain != null) // ویرایش
                    {
                        drmain[2] = Int32.Parse(txtMinSession.Text);
                        drmain[3] = Int32.Parse(txtMaxSession.Text);
                        drmain[8] = false;
                        dtHallSansMethodForUpdate.AcceptChanges();

                    }
                    else //درج
                    {
                        DataRow dr = dtHallSansMethodForUpdate.NewRow();

                        dr[0] = dtHallSansMethodForUpdate.Rows.Count + 1;
                        dr[1] = Int32.Parse(Request.QueryString["Id"]);
                        dr[2] = Int32.Parse(txtMinSession.Text);
                        dr[3] = Int32.Parse(txtMaxSession.Text);
                        dr[4] = Int16.Parse(chMethod.Items[0].Value);
                        dr[5] = "";
                        dr[6] = DBNull.Value;
                        dr[7] = DBNull.Value;
                        dr[8] = false;

                        dtHallSansMethodForUpdate.Rows.Add(dr);



                    }

                }
                else//حذف روش رزرو به صورت جلسه ای
                {
                    if ((dtHallSansMethodForUpdate != null) && (dtHallSansMethodForUpdate.Rows.Count > 0))
                    {
                        DataRow dr = dtHallSansMethodForUpdate.Select("Type=" + chMethod.Items[0].Value).FirstOrDefault(); //63 جلسه ای
                        if (dr != null)
                        {
                            dr[8] = true;
                            dtHallSansMethodForUpdate.AcceptChanges();
                        }
                    }

                }
                if (chMethod.Items[2].Selected)//رزرو به صورت بازه ای ویرایش 
                {
                    DataRow drmain = dtHallSansMethodForUpdate.Select("Type=" + chMethod.Items[2].Value).FirstOrDefault();
                    if (drmain == null)//از قبل وجود نداشته
                    {

                        DataRow dr = dtHallSansMethodForUpdate.NewRow();
                        dr[0] = (dtHallSansMethodForUpdate.Rows.Count == 0 ? CountRecord : Int32.Parse(dtHallSansMethodForUpdate.Rows[dtHallSansMethodForUpdate.Rows.Count - 1][0].ToString())) + 1; 
                        dr[1] = Int32.Parse(Request.QueryString["Id"]);
                        dr[2] = DBNull.Value;
                        dr[3] = DBNull.Value;
                        dr[4] = Int16.Parse(chMethod.Items[2].Value);
                        dr[5] = "";
                        dr[6] = DBNull.Value;
                        dr[7] = DBNull.Value;
                        dr[8] = false;
                        dtHallSansMethodForUpdate.Rows.Add(dr);
                    }

                }
                else // حذف روش رزرو به صورت بازه ای
                {
                    DataRow dr = dtHallSansMethodForUpdate.Select("Type=" + chMethod.Items[2].Value).FirstOrDefault();
                    if (dr != null)
                    {
                        dr[8] = true;
                        dtHallSansMethodForUpdate.AcceptChanges();

                    }

                }
                if (!chMethod.Items[1].Selected)//رزرو به صورت دوره ای  حذف و ویرایش دوره

                {
                    DataRow[] datarow = dtHallSansMethodForUpdate.Select("Type=" + chMethod.Items[1].Value);
                    if (datarow.Count() > 0)
                    {
                        DataTable dt = datarow.CopyToDataTable();
                        if (dt != null || dt.Rows.Count > 0)
                        {
                            foreach (DataRow item in dt.Rows)
                            {
                                DataRow dr = dtHallSansMethodForUpdate.Select("Id=" + item[0]).FirstOrDefault();
                                dr[8] = true;
                                dtHallSansMethodForUpdate.AcceptChanges();


                            }
                        }
                    }

                }
                Dr_Save = Portal.HallSansDate.InsertRowForHallSansReserveMethod(dtHallSansMethodForUpdate);

            }
            else //insert
            {
                if (chMethod.Items[0].Selected)//رزرو به صورت جلسه ای
                {
                    DataRow dr = dtHallSansMethodList.NewRow();

                    dr[0] = (dtHallSansMethodList.Rows.Count==0?CountRecord: Int32.Parse(dtHallSansMethodList.Rows[dtHallSansMethodList.Rows.Count - 1][0].ToString())) + 1;
                    dr[1] = Int32.Parse(Request.QueryString["Id"]);
                    dr[2] = Int32.Parse(txtMinSession.Text);
                    dr[3] = Int32.Parse(txtMaxSession.Text);
                    dr[4] = Int16.Parse(chMethod.Items[0].Value);
                    dr[5] = "";
                    dr[6] = DBNull.Value;
                    dr[7] = DBNull.Value;
                    dr[8] = false;

                    dtHallSansMethodList.Rows.Add(dr);
                }
                if (chMethod.Items[2].Selected)//رزرو به صورت بازه ای  
                {
                    DataRow dr = dtHallSansMethodList.NewRow();
                    dr[0] = (dtHallSansMethodList.Rows.Count == 0 ? CountRecord : dtHallSansMethodList.Rows.Count) + 1;
                    dr[1] = Int32.Parse(Request.QueryString["Id"]);
                    dr[2] = DBNull.Value;
                    dr[3] = DBNull.Value;
                    dr[4] = Int16.Parse(chMethod.Items[2].Value);
                    dr[5] = "";
                    dr[6] = DBNull.Value;
                    dr[7] = DBNull.Value;
                    dr[8] = false;
                    dtHallSansMethodList.Rows.Add(dr);
                }


                Dr_Save = Portal.HallSansDate.InsertRowForHallSansReserveMethod(dtHallSansMethodList);

            }






            dtHallSansMethodList = null;
            if (Dr_Save != null)
            {
                if (Convert.ToBoolean(Dr_Save[0]))
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit('{0}')", " ثبت رکورد با موفقیت انجام شد"), true);
                else
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')')", "  ثبت رکورد با مشکل مواجه شده است"), true);
            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);

        }
        catch (Exception ex) {

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  دوباره تلاش کنید"), true);
        }
    }








    protected void chMethod_SelectedIndexChanged(object sender, EventArgs e)
    {
        

        if (chMethod.Items[0].Selected)//رزرو به صورت جلسه ای
        {
            pnlReserveBySession.Visible = true;
           
        }
        else
            pnlReserveBySession.Visible = false;
        if (chMethod.Items[1].Selected)// رزرو به صورت دوره ای

        {
            if (grvHallSportInfo.Rows.Count == 0)
            {
                grvHallSportInfo.DataSource = null;
                grvHallSportInfo.DataBind();
            }
            pnlReserveByTerm.Visible = true;
            
        }
        else
            pnlReserveByTerm.Visible = false;
    }

    protected void btnAddTerm_Click(object sender, ImageClickEventArgs e)
    {
        divReserveByTermInfo.Visible = true;
        hfTermId.Value ="0";
        UpdatePanel.Update();
    }

    protected void btnInsertTerm_Click(object sender, EventArgs e)
    {
        try
        {
            int CountRecord = Int32.Parse(Request.QueryString["Count"]);
            if ((dtHallSansMethodList.Columns.Count > 0)||(dtHallSansMethodForUpdate.Rows.Count>0))
            {
                if (Int32.Parse(hfTermId.Value) > 0) //ویرایش  hfTermId is Is for Edit
                {

                    if (hfEditId.Value == "1") // باز کردن صفحه برای ویرایش 
                    {
                        DataRow dr = dtHallSansMethodForUpdate.Select("Id=" + hfTermId.Value).FirstOrDefault();
                        if (dr != null)
                        {
                            dr["Caption"] = txtCaption.Text;
                            dr["ExpireDate"] = (DateTime)Function.ConvertToMiladi(txtExpireDate.Text);
                            dr["IsActive"] = ChActive.Checked;
                        }

                  
                        DataTable dt = dtHallSansMethodForUpdate.Select("Type=" + dr["Type"].ToString() + "and IsDeleted=0").CopyToDataTable();
                        grvHallSportInfo.DataSource = dt;
                        
                    }
                    else
                    {
                        DataRow dr = dtHallSansMethodList.Select("Id=" + hfTermId.Value).FirstOrDefault();
                        if (dr != null)
                        {
                            dr["Caption"] = txtCaption.Text;
                            dr["ExpireDate"] = (DateTime)Function.ConvertToMiladi(txtExpireDate.Text);
                            dr["IsActive"] = ChActive.Checked;
                        }

                        
                        DataTable dt = dtHallSansMethodList.Select("Type=" + dr["Type"].ToString() + "and IsDeleted=0").CopyToDataTable();
                        grvHallSportInfo.DataSource = dt;

                    }
                    grvHallSportInfo.DataBind();
                    txtExpireDate.Text = "";
                    txtCaption.Text = "";
                    ChActive.Checked = false;
                    btnInsertTerm.Text = "ایجاد دوره جدید";
                    divReserveByTermInfo.Visible = false;

                }
                else //درج داده جدید
                {
                    HallSansReserveMethod item = new HallSansReserveMethod();

                    string ExpireDate = Request.QueryString["EndDate"];
                    DateTime ex = (DateTime)Function.ConvertToMiladi(ExpireDate);

                    int result = DateTime.Compare((DateTime)Function.ConvertToMiladi(txtExpireDate.Text), ex);
                    if (result <= 0)
                    {
                        DataRow dr = null;
                        if (dtHallSansMethodForUpdate.Rows.Count>0)
                             dr = dtHallSansMethodForUpdate.NewRow();
                       else
                         dr = dtHallSansMethodList.NewRow();

                        dr[0] = dtHallSansMethodForUpdate.Rows.Count > 0? Int32.Parse(dtHallSansMethodForUpdate.Rows[dtHallSansMethodForUpdate.Rows.Count - 1][0].ToString()) + 1 : (dtHallSansMethodList.Rows.Count==0?CountRecord:Int32.Parse(dtHallSansMethodList.Rows[dtHallSansMethodList.Rows.Count-1][0].ToString())) + 1;
                        dr[1] = Int32.Parse(Request.QueryString["Id"]);
                        dr[2] = DBNull.Value;
                        dr[3] = DBNull.Value;
                        dr[4] = Int16.Parse(chMethod.Items[1].Value);//دوره ای
                        dr[5] = txtCaption.Text;
                        dr[6] = (DateTime)Function.ConvertToMiladi(txtExpireDate.Text);
                        dr[7] = ChActive.Checked;
                        dr[8] = false;
                        if (dtHallSansMethodForUpdate.Rows.Count > 0)
                            dtHallSansMethodForUpdate.Rows.Add(dr);
                        else
                            dtHallSansMethodList.Rows.Add(dr);


                      
                        grvHallSportInfo.DataSource = dtHallSansMethodForUpdate.Rows.Count > 0 ? dtHallSansMethodForUpdate.Select("Type=" + dr["Type"].ToString() + "and IsDeleted=0").CopyToDataTable() : dtHallSansMethodList;
                        grvHallSportInfo.DataBind();
                        txtExpireDate.Text = "";
                        txtCaption.Text = "";
                        ChActive.Checked = false;
                        divReserveByTermInfo.Visible = false;

                    }
                    else
                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "تاریخ انقضاء دوره باید از تاریخ تعریف شده برای اعتبار سانس کوچکتر باشد ."), true);
                }
            }
            else
            { ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "دوباره تلاش کنید  ."), true); }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "دوباره تلاش کنید ."), true);
        }

    }
    public class HallSansReserveMethod
    {
        public Int32 Id { get; set; }
        public Int32 HallSportInfoId { get; set; }
        public Int32? MinSession { get; set; }
        public Int32? MaxSession { get; set; }
        public Int16 Type { get; set; }
        public string Caption { get; set; }
        public DateTime? ExpireDate { get; set; }
        public bool? IsActive { get; set; }
        
       // public bool IsAdded { get; set; }
    }

   

    protected void grvHallSportInfo_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteRow")
        {
            int Id = Int32.Parse(e.CommandArgument.ToString());
            //var obj2 = HallSansMethodList.FirstOrDefault(x => x.Id == Id);
            if (hfEditId.Value == "1")
            {
                DataRow dr = dtHallSansMethodForUpdate.Select("Id=" + Id).FirstOrDefault();

                if (dr != null)
                    dr[8] = true;
                    //dtHallSansMethodForUpdate.Rows.Remove(dr);

                
                DataTable dt = dtHallSansMethodForUpdate.Select("Type=" + chMethod.Items[1].Value+"and IsDeleted=0").Count()>0? dtHallSansMethodForUpdate.Select("Type=" + chMethod.Items[1].Value + "and IsDeleted=0").CopyToDataTable():null;
                grvHallSportInfo.DataSource = dt;
                grvHallSportInfo.DataBind();
            }
            else
            {
                DataRow dr = dtHallSansMethodList.Select("Id=" + Id).FirstOrDefault();

                if (dr != null)
                    dtHallSansMethodList.Rows.Remove(dr);

                
                    for (int i = Id, j = 0; i <= dtHallSansMethodList.Rows.Count; i++, j++)
                    {
                        DataRow row = dtHallSansMethodList.Select("Id=" + (i + 1)).FirstOrDefault();
                        row["Id"] = (Id) + j;
                    }
                
                grvHallSportInfo.DataSource = dtHallSansMethodList;
                grvHallSportInfo.DataBind();

            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  عملیات حذف انجام شد"), true);
        }
        else if (e.CommandName == "EditRow")
        {
            int Id = Int32.Parse(e.CommandArgument.ToString());
            hfTermId.Value = Id.ToString();
            divReserveByTermInfo.Visible = true;
            DataRow dr = null;
            if (hfEditId.Value=="1")
             dr = dtHallSansMethodForUpdate.Select("Id=" + Id).FirstOrDefault();
            else
              dr = dtHallSansMethodList.Select("Id=" + Id).FirstOrDefault();
            if (dr != null)
            {
                txtCaption.Text = dr["Caption"].ToString();
                txtExpireDate.Text = Function.ConvertToShamsi((DateTime)dr["ExpireDate"]);
                ChActive.Checked = (bool)dr["IsActive"];
            }
            btnInsertTerm.Text = "ویرایش اطلاعات دوره";
        }
    }
}