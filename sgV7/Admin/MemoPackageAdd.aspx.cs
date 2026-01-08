using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_MemoPackageAdd : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request["Id"] != null && Request["Id"].ToString() != string.Empty && Request["Id"].ToString() != "0")
            {
                DataTable dt = MemoPackage.SelectAll(null, null, new object[] { "Id", Request["Id"] });
                if (dt != null && dt.Rows.Count > 0)
                {
                    txtTitle.Text = dt.Rows[0]["Title"].ToString();
                    txtDuration.Text = dt.Rows[0]["Duration"].ToString();
                    txtPrice.Text = dt.Rows[0]["Price"].ToString();
                    txtContiPrice.Text = dt.Rows[0]["ContPrice"].ToString();
                    txtPicCount.Text = dt.Rows[0]["PictureCnt"].ToString();
                    txtVideoVolume.Text = dt.Rows[0]["VideoVolume"].ToString();
                    txtAnnoCnt.Text = dt.Rows[0]["AnnouncementCnt"].ToString();
                    chbShowUser.Checked = Convert.ToBoolean(dt.Rows[0]["IsShow"].ToString());
                    chbBarcode.Checked = Convert.ToBoolean(dt.Rows[0]["HasBarcode"].ToString());
                    chbShare.Checked = Convert.ToBoolean(dt.Rows[0]["ShareInfo"].ToString());
                    chbLocation.Checked = Convert.ToBoolean(dt.Rows[0]["HasLocation"].ToString());
                    chbAnswer.Checked = Convert.ToBoolean(dt.Rows[0]["AnswerMsg"].ToString());
                    chbHasTemp.Checked = Convert.ToBoolean(dt.Rows[0]["HasTemplate"].ToString());
                }
            }
        }
    }

    protected void btnOk_Click(object sender, EventArgs e)
    {
        DataRow Dr_Save = MemoPackage.Save(txtTitle.Text, Convert.ToInt32(txtDuration.Text), Convert.ToInt32(txtPrice.Text), Convert.ToInt32(txtContiPrice.Text), 
            Convert.ToInt32(txtPicCount.Text), Convert.ToInt32(txtVideoVolume.Text), Convert.ToInt32(txtAnnoCnt.Text), chbShowUser.Checked, chbBarcode.Checked,
            chbShare.Checked, chbLocation.Checked, chbAnswer.Checked, chbHasTemp.Checked, new object[] { "Id", Request["Id"] });
        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save[0]))
            {
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
    }
}