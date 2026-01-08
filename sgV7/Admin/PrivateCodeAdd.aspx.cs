using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Data;
using Portal;
using System.Drawing.Imaging;
using System.Text;
using System.Linq;
using System.IO;
using System.Data.OleDb;
using Excel;
using System.Linq;
using System.Collections.Generic;

public partial class Admin_PrivateCodeAdd: System.Web.UI.Page
{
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 51))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 51);
                    ViewState.Add("Permission", dtpermisson);
                    if (!Check(3))
                        Response.Redirect("NoAccess.aspx");

                }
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
    private readonly Random random = new Random();
    protected void btninsert_Click(object sender, EventArgs e)
    {

        txtCode.Text = "";
        for (int i = 0; i < Convert.ToInt32(txtCount.Text); i++)
        {
            string Id="";
            if (rbType.SelectedValue == "1")
            {                        
                //System.Collections.Generic.IEnumerable<string>  Check=Enumerable.Repeat("0123456789", Convert.ToInt32(txtCountChar.Text));
                //Id = new string(Check.Select(s => s[random.Next(s.Length)]).ToArray());
                //Id = random.Next(0, 100).ToString();
                Id = RandomNumber(Convert.ToInt32(txtCountChar.Text));

            }
            else
              Id = RandomString(Convert.ToInt32(txtCountChar.Text));

            if (!string.IsNullOrEmpty(txtCode.Text))
                txtCode.Text = txtCode.Text + Environment.NewLine + Id.ToString();
            else
                txtCode.Text =  Id.ToString();

        }        
    }

    protected void RdType_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCode.Text = "";

        if (RdType.SelectedValue == "1")
        {
            plcDynamic.Visible = false;
            plcUploadFile.Visible = false;
        }
        else if (RdType.SelectedValue == "3")
        {
            plcDynamic.Visible = false;
            plcUploadFile.Visible = true;
        }
        else
        {
            plcDynamic.Visible = true;
            plcUploadFile.Visible = false;
        }
    }

    public  string RandomString(int length)
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        return new string(Enumerable.Repeat(chars, length)
          .Select(s => s[random.Next(s.Length)]).ToArray());
    }
    public string RandomNumber(int length)
    {
        const string chars = "0123456789";
        return new string(Enumerable.Repeat(chars, length)
          .Select(s => s[random.Next(s.Length)]).ToArray());
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        txtCode.Text= txtCode.Text.Replace(Environment.NewLine,",");

        string[] CodeArray = txtCode.Text.Split(',');


        if (string.IsNullOrWhiteSpace(txtCode.Text) || string.IsNullOrEmpty(txtCode.Text))
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", Resources.Resource.NotFoundItem), true);
        }
        else
        {
            StringBuilder code = new StringBuilder();

            code.Append("<root>");
            for (int i = 0; i < CodeArray.Length; i++)
            {
                if (CodeArray[i].Trim() != "" && (Array.IndexOf(CodeArray, CodeArray[i]) == i))
                    code.Append("<Item><Code>" + CodeArray[i] + "</Code></Item>");
            }

            code.Append("</root>");
            if (code.ToString() != "<root></root>")
            {
                DataRow Dr_Save = PrivateCode.InsertRow(code.ToString(), Convert.ToInt32(Session["Admin"]), DateTime.Now);

                if (Dr_Save != null)
                {

                    if (Convert.ToBoolean(Dr_Save[0]))
                    {
                        if (Convert.ToInt32(Dr_Save[2]) != 0)
                        {
                            ScriptManager.RegisterStartupScript(Page, typeof(Page), "ShowAlert", string.Format("ShowAlert('{0}')", " تعداد کد تکراری:  " + Dr_Save[2].ToString() + "  بقیه موارد ثبت شد ."), true);
                        }
                        else
                            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);

                    }
                    else
                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
                }
                else

                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", " ثبت رکورد با مشکل مواجه شده است"), true);
            }
            else 
            {
                txtCode.Text = "";
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", Resources.Resource.NotFoundItem), true);            
            }
        }
    }
    protected void btnExcelToData_Click(object sender, EventArgs e)
    {
        if (flpData.HasFile)
        {
            System.IO.FileInfo fi1;
            fi1 = new System.IO.FileInfo(flpData.PostedFile.FileName);
            if ((fi1.Extension.ToLower() != ".xls") && (fi1.Extension.ToLower() != ".xlsx"))
            {
                lb_errorUpload.Visible = true;
                lb_errorUpload.Text = "فایل انتخاب شده صحیح نمی باشد. ";
                return;
            }
            else
            {
                lb_errorUpload.Visible = false;
            }
            string path1 = this.Request.PhysicalApplicationPath;

            Session["FileName"] = flpData.PostedFile.FileName;

            path1 += "Upload\\" + Session["FileName"].ToString();
           // System.IO.FileStream fs1 = new System.IO.FileStream(path1, System.IO.FileMode.Create);//+Session["un"]+DateTime.Now

            System.IO.Stream st1 = flpData.PostedFile.InputStream;
            byte[] b1 = new byte[st1.Length];
            st1.Read(b1, 0, b1.Length);
           // fs1.Write(b1, 0, b1.Length);
            IExcelDataReader excelReader;
            if (Session["FileName"].ToString().Length > 0)
            {
                excelReader = (fi1.Extension.ToLower() == ".xls") ? ExcelReaderFactory.CreateBinaryReader(st1)
                    : ExcelReaderFactory.CreateOpenXmlReader(st1);

                excelReader.IsFirstRowAsColumnNames = true;
                DataSet result = excelReader.AsDataSet();

               // DataTable dtTable = new DataTable();

                var mylist = from c in result.Tables[0].AsEnumerable()
                             select c;


                foreach (var c in mylist)
                {

                    //DataRow row = dtTable.NewRow();
                    //if (dtTable.Columns.Count == 0)
                    //{
                    //    for (int i = 0; i < result.Tables[0].Columns.Count; i++)
                    //    {
                    //        dtTable.Columns.Add(result.Tables[0].Columns[i].ColumnName, typeof(string));
                    //    }
                    //}


                    for (int i = 0; i < c.ItemArray.Count(); i++)
                    {
                       // row[dtTable.Columns[i].ColumnName] = DBNull.Value.Equals(c.ItemArray[i]) ? "" : c.ItemArray[i];
                        if (!string.IsNullOrEmpty(c.ItemArray[i].ToString()))
                        {
                            if (!string.IsNullOrEmpty(txtCode.Text))
                                txtCode.Text = txtCode.Text + Environment.NewLine + c.ItemArray[i].ToString();
                            else
                                txtCode.Text = c.ItemArray[i].ToString();
                        }
                           
                    }

                   // dtTable.Rows.Add(row);

                }
                //if (dtTable.Rows.Count > 0)
                //{
                //    txtCode.Text = txtCode.Text + Environment.NewLine + dtTable.Rows[i][""];
                //}
                //else
                //{
                //    lb_errorUpload.Visible = true;
                //    lb_errorUpload.Text = "در فایل اکسل دریافتی داده ای وجود ندارد.";
                //}

            }

            
            st1.Close();
           // fs1.Close();
        }
        else
        {
            lb_errorUpload.Visible = true;
            lb_errorUpload.Text = "لطفا فایل مورد نظر را انتخاب کنید.";
        }
    }
}