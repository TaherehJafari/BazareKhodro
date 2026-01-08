using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.IO;

public partial class Admin_SenfFetchedInfoEdit : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            DataTable dtRes = SenfResourceInfo.SelectAll(null, null, new object[] { "FetchActive", true, "Id", Request["Id"] });
            if (dtRes != null && dtRes.Rows.Count > 0)
            {
                lblSiteName.Text = dtRes.Rows[0]["Title"].ToString();
                if (Request["fId"] != null && Request["fId"].ToString() != string.Empty)
                {
                    DataSet dsFetch = SenfFetchInfo.SelectById(Convert.ToInt32(Request["fId"].ToString()));
                    if (dsFetch != null)
                    {
                        if (dsFetch.Tables[0] != null && dsFetch.Tables[0].Rows.Count > 0)
                        {
                            lblUrl.Text = lblUrl.NavigateUrl = dsFetch.Tables[0].Rows[0]["Url"].ToString();
                            lblTitle.Text = dsFetch.Tables[0].Rows[0]["Title"].ToString();
                            lblDate.Text = dsFetch.Tables[0].Rows[0]["SiteDate"].ToString();
                            lblPrice.Text = dsFetch.Tables[0].Rows[0]["Price"].ToString();
                            lblHasProduct.Text = dsFetch.Tables[0].Rows[0]["HasProduct"].ToString();

                            if (dsFetch.Tables[0].Rows[0]["PictureName"].ToString() != string.Empty && dtRes.Rows[0]["PathImage"].ToString() != string.Empty)
                            {
                                try
                                {
                                    string filePath = dtRes.Rows[0]["PathImage"].ToString();
                                    string filename = dsFetch.Tables[0].Rows[0]["PictureName"].ToString();
                                    string contenttype = "image/" + Path.GetExtension(dsFetch.Tables[0].Rows[0]["PictureName"].ToString()).Replace(".", "");

                                    WebClient wc = new WebClient();
                                    wc.DownloadFile(filePath + "\\" + filename, Server.MapPath("~/Upload/") + filename);
                                    wc.Dispose();

                                    Image1.ImageUrl = "../Upload/" + dsFetch.Tables[0].Rows[0]["PictureName"].ToString();
                                }
                                catch (Exception ex) { }
                            }
                        }
                        if (dsFetch.Tables[1] != null && dsFetch.Tables[1].Rows.Count > 0)
                        {
                            foreach (DataRow dr in dsFetch.Tables[1].Rows)
                            {
                                HtmlGenericControl dvContainer = new HtmlGenericControl("div");
                                dvContainer.InnerText = dr["Title"].ToString() + " : ";
                                divExtera.Controls.Add(dvContainer);
                                TextBox txtExtVal = new TextBox();
                                txtExtVal.ID = "txtExtVal_" + dr["Id"];
                                txtExtVal.CssClass = "form-control";
                                txtExtVal.Text = dr["ExtValue"].ToString();
                                divExtera.Controls.Add(txtExtVal);
                            }
                        }
                        if (dsFetch.Tables[2] != null && dsFetch.Tables[2].Rows.Count > 0)
                        {
                            foreach (DataRow dr in dsFetch.Tables[2].Rows)
                            {
                                HtmlGenericControl dvContainer = new HtmlGenericControl("div");
                                dvContainer.InnerText = dr["DyTitle"].ToString() + " : ";
                                divDynamic.Controls.Add(dvContainer);
                                TextBox txtDyVal = new TextBox();
                                txtDyVal.ID = "txtDyVal_" + dr["Id"];
                                txtDyVal.Text = dr["DyValue"].ToString();
                                txtDyVal.CssClass = "form-control";
                                divDynamic.Controls.Add(txtDyVal);
                            }
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
        }
    }
    protected void btnOk_Click(object sender, EventArgs e)
    {
        foreach(Control Cnt in divExtera.Controls)
        {
            if(Cnt.GetType() == typeof(TextBox))
            {
                SenfResourceExteraFields.EditFetchedById(Convert.ToInt32(Cnt.ID.Split('_')[1]), (Cnt as TextBox).Text);
            }
        }
        foreach (Control Cnt in divDynamic.Controls)
        {
            if (Cnt.GetType() == typeof(TextBox))
            {
                SenfResDynamicFields.EditFetchedById(Convert.ToInt32(Cnt.ID.Split('_')[1]), (Cnt as TextBox).Text);
            }
        }
        ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
    }
}