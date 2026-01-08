using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Module_Bime : System.Web.UI.UserControl
{
    private bool _ShowIndex = false;
    public bool ShowIndex
    {
        get
        {
            return _ShowIndex;
        }
        set { _ShowIndex = value; }
    }
    protected void Page_Load(object sender, EventArgs e)
    {        
        if (!IsPostBack)
        {
            if (ShowIndex)
                dvShowCheck.Visible = false;
            try
            {
                DataTable Dt_BimeType = BimeType.SelectActive();
                drpBimeType.DataSource = Dt_BimeType;
                drpBimeType.DataTextField = "Title";
                drpBimeType.DataValueField = "Id";
                drpBimeType.DataBind();
                drpBimeType.Items.Insert(0, new ListItem("انتخاب کنید", ""));

            }
            catch { }

            try
            {
                DataTable Dt_Province = Province.SelectAll(null, null, new object[] { "ParentId", 0 });
                DrpProvince.DataSource = Dt_Province;
                DrpProvince.DataTextField = "Name";
                DrpProvince.DataValueField = "Id";
                DrpProvince.DataBind();
                DrpProvince.Items.Insert(0, new ListItem("انتخاب کنید", ""));
            }
            catch { }

            try
            {
                DataTable Dt_Province = BimePriority.SelectActive();
                chbPriorityIds.DataSource = Dt_Province;
                chbPriorityIds.DataTextField = "Title";
                chbPriorityIds.DataValueField = "Id";
                chbPriorityIds.DataBind();
            }
            catch { }
        }
   
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        string selectedPriority = "";
        foreach (ListItem item in chbPriorityIds.Items)
        {
            if (item.Selected)
            {
                selectedPriority += ","+ item.Value;
            }
        }
        DataRow Dr_Save = BimeOrder.InsertRow(Function.GetInteger16Value(drpBimeType.SelectedValue), txtName.Text, Function.GetIntegerValue(drpCity.SelectedValue), txtTell.Text, txtMobile.Text, txtEmail.Text, selectedPriority,false, DateTime.Now, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });

        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save[0]))
            {
                lblMsg.Text = " ثبت رکورد با موفقیت انجام شد";
                
                foreach (Control x in this.Controls)
                {
                    if (x is TextBox)
                    {
                        ((TextBox)x).Text = String.Empty;
                    }                    
                }
            }
            else
                lblMsg.Text = " ثبت رکورد با مشکل مواجه شده است";
        }
        else
            lblMsg.Text = " ثبت رکورد با مشکل مواجه شده است";

    }

    protected void DrpProvince_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (DrpProvince.SelectedValue != "")
            {
                dvCity.Visible = true;
                DataTable Dt_Province = Province.SelectAll(null, null, new object[] { "ParentId", DrpProvince.SelectedValue });
                drpCity.DataSource = Dt_Province;
                drpCity.DataTextField = "Name";
                drpCity.DataValueField = "Id";
                drpCity.DataBind();
            }
            else
                dvCity.Visible = false;
        }
        catch { }
    }

}