using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Data;
using Portal;
using System.Collections.Generic;
using System.Linq;
public partial class Admin_Send : System.Web.UI.Page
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 30))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 30);
                    ViewState.Add("Permission", dtpermisson);
                    if (!Check(2))
                        Response.Redirect("NoAccess.aspx");
                }
            }
            txtDescription.SettingsHtmlEditing.AllowFormElements = true;
            if (Request.QueryString["Id"] != "")
                BindData();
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
    public void BindData()
    {
        DataTable Dt_Send = Send.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        if (Dt_Send.Rows.Count > 0)
        {
            txtTitle.Text = Function.GetNullString(Dt_Send.Rows[0]["Title"]);
            txtDescription.Html = Function.GetNullString(Dt_Send.Rows[0]["Description"]);

            if (!Convert.ToBoolean(Dt_Send.Rows[0]["IsEmail"]))
                divTitle.Visible = false;

        }
    }

}