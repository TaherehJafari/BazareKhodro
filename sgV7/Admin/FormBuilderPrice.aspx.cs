using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Web.Script.Services;
using System.Web.Services;

public partial class Admin_FormBuilderPrice : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindGrid();
            if (Convert.ToInt16(Request.QueryString["Type"].ToString()) == 3)
            {
                btnAdd.Visible = false;
                PlcNumber.Visible = true;
                rdPrice.Visible = false;
                PlcAdd.Visible = true;
                PlcSubmit.Visible = true;
                btnSave.Text = "ثبت";

            }
        }
    }
    protected void rdPrice_SelectedIndexChanged(object sender, EventArgs e)
    {
        switch (Convert.ToInt16(rdPrice.SelectedValue))
        {
            case 1:
                PlcNumber.Visible = true;
                PlcOperation.Visible = false;
                PlcField.Visible = false;
                break;
            case 2:
                PlcNumber.Visible = false;
                PlcOperation.Visible = true;
                PlcField.Visible = false;
                break;
            case 3:
                BindDrop();
                PlcNumber.Visible = false;
                PlcOperation.Visible = false;
                PlcField.Visible = true;
                break;
        }
    }

    public void BindGrid()
    {
        grdFormPrice.DataSource = FormPrice.SelectAll(Convert.ToInt32(Request.QueryString["Id"]), Function.GetIntegerValue(Request.QueryString["FormBuilderInfoId"]));
        grdFormPrice.DataBind();
    }

    public void BindDrop()
    {
        drpField.DataSource = FormBuilderFields.SelectMultiList(Convert.ToInt32(Request.QueryString["Id"]));
        drpField.DataTextField = "Label";
        drpField.DataValueField = "Id";
        drpField.DataBind();
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        string xml = "<r>";
        if (ViewState["DataTable"] != null)
        {
            DataTable dt = (DataTable)ViewState["DataTable"];
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                xml += "<i><type>" + dt.Rows[i]["Type"].ToString() + "</type><value>" + dt.Rows[i]["Value"].ToString() + "</value><Row>" + dt.Rows[i]["Row"].ToString() + "</Row></i>";
            }

            xml += "</r>";
        }
        else
        {
            xml += "<i><type>" + rdPrice.SelectedValue + "</type><value>" + txtPrice.Text + "</value><Row>" + 1 + "</Row></i>";
            xml += "</r>";
        }
        DataRow Dr_Save = FormPrice.InsertRow(Convert.ToInt32(Request.QueryString["Id"]), txtDecPrice.Text, xml, Function.GetIntegerValue(Request.QueryString["FormBuilderInfoId"]), Function.GetIntegerValue(hfId.Value));

        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save[0]))
            {
                ViewState["DataTable"] = null;
                BindGrid();
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("fail('{0}')", "ثبت با موفقیت انجام شد"), true);
            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);

    }

    protected void grdFormPrice_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteRow")
        {
            FormPrice.Delete(Convert.ToInt32(e.CommandArgument));
        }
        if (e.CommandName == "EditRow")
        {
            DataSet dt = FormPrice.SelectRow(Convert.ToInt32(e.CommandArgument));
            if (dt.Tables[0].Rows.Count > 0)
            {

                txtDecPrice.Text = dt.Tables[0].Rows[0]["Description"].ToString();
                hfId.Value = dt.Tables[0].Rows[0]["Id"].ToString();
                PlcSubmit.Visible = true;
                rpPrice.DataSource = dt.Tables[1];
                rpPrice.DataBind();
                ViewState["DataTable"] = dt.Tables[1];
                PlcAdd.Visible = true;
            }
        }
        BindGrid();
    }
    protected void rpPrice_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName == "deleteRow")
        {
            if (ViewState["DataTable"] != null)
            {
                DataTable dt = (DataTable)ViewState["DataTable"];
                for (int i = dt.Rows.Count - 1; i >= 0; i--)
                {
                    DataRow dr = dt.Rows[i];
                    if (dr["Row"].ToString() == e.CommandArgument.ToString())
                        dt.Rows.Remove(dr);
                }
                ViewState["DataTable"] = dt;
                rpPrice.DataSource = dt;
                rpPrice.DataBind();
            }
        }
    }
    protected void btnAdd_Click(object sender, EventArgs e)
    {
        ////فیلد عددی
        //if (drpField.SelectedValue != string.Empty)
        //{
        //    DataRow dr = FormBuilderFields.SelectRow(Convert.ToInt32(drpField.SelectedValue)).Rows[0];
        //    if (Convert.ToInt32(dr["Type"]) == 19)
        //    {
        //        DataTable dtFBOutput = FormBuilderOutput.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        //        if (dtFBOutput.Rows.Count > 0)
        //        {
        //            DataRow drFBOutput = dtFBOutput.Rows[0];
        //            if (Convert.ToBoolean(drFBOutput["ShowPrice"]))
        //                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("fail('{0}')", "ابتدا تیک نمایش آنلاین هزینه را در قسمت تنظیمات خروجی بردارید "), true);
        //        }
        //    }
        //}
        DataRow sampleDataRow;
        DataTable dt;
        if (ViewState["DataTable"] == null)
        {
            dt = new DataTable();
            dt.Columns.Add("Name", typeof(string));
            dt.Columns.Add("Type", typeof(string));
            dt.Columns.Add("Value", typeof(string));
            dt.Columns.Add("Row", typeof(int));

            sampleDataRow = dt.NewRow();
            sampleDataRow["Row"] = 1;
        }
        else
        {
            dt = (DataTable)ViewState["DataTable"];
            sampleDataRow = dt.NewRow();
            if (dt.Rows.Count != 0)
                sampleDataRow["Row"] = Convert.ToInt32(dt.Rows[dt.Rows.Count - 1]["Row"]) + 1;
        }

        switch (Convert.ToInt16(rdPrice.SelectedValue))
        {
            case 1:
                sampleDataRow["Name"] = txtPrice.Text;
                sampleDataRow["Type"] = 1;
                sampleDataRow["Value"] = txtPrice.Text;
                break;

            case 2:
                sampleDataRow["Name"] = drpOperation.SelectedItem.Value;
                sampleDataRow["Type"] = 2;
                sampleDataRow["Value"] = drpOperation.SelectedItem.Value;
                break;
            case 3:
                sampleDataRow["Name"] = " فیلد " + drpField.SelectedItem.Text;
                sampleDataRow["Type"] = 3;
                sampleDataRow["Value"] = drpField.SelectedItem.Value;
                break;
        }
        dt.Rows.Add(sampleDataRow);
        rpPrice.DataSource = dt;
        rpPrice.DataBind();
        PlcSubmit.Visible = true;
        ViewState["DataTable"] = dt;
    }
    protected void btnNew_Click(object sender, EventArgs e)
    {
        PlcAdd.Visible = true;
        ViewState["DataTable"] = null;
        rpPrice.DataSource = null;
        rpPrice.DataBind();
        txtDecPrice.Text = "";
        txtPrice.Text = "";
    }

    //[WebMethod]
    //[ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    //public static void Update(string fkId, string price, string title)
    //{
    //    int paymentType = 1;
    //    DataTable dt = Payment.SelectBank(paymentType);
    //    int PaymentId = Convert.ToInt32(dt.Rows[0]["Id"].ToString());
    //    Form_Payment.UpdatePricePayment(Convert.ToInt32(fkId), Convert.ToInt64(price), PaymentId, paymentType, string.Format("{0}:کاربر گرامی هزینه سفارش شما {1}  میباشد", title, price));
    //}
}