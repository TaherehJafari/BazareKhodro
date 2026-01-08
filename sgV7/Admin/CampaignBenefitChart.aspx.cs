using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.DataVisualization.Charting;
using System.Web.UI.WebControls;

public partial class Admin_CampaignBenefitChart : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        chBenefit.Series["BPrices"].ChartType = System.Web.UI.DataVisualization.Charting.SeriesChartType.Column;
        chBenefit.Series["BPrices"]["DrawingStyle"] = "Emboss";
        chBenefit.ChartAreas["ChartArea1"].Area3DStyle.Enable3D = true;
        chBenefit.Series["BPrices"].IsValueShownAsLabel = true;
        if (!IsPostBack)
        {
            string thisYear = PublicMethod.getDate().Split('/')[0];
            for (int i = 1397; i <= Convert.ToInt32(thisYear); i++)
            {
                drpYears.Items.Add(new ListItem(i.ToString(), i.ToString()));
                drpYears.DataBind();
            }
            drpYears.SelectedValue = thisYear;

            LoadChart(drpYears.SelectedItem.Value);
        }
    }

    private void LoadChart(string value)
    {
        DataTable dtChart = Campaign.AnnualBenefits(Request["Id"].ToString(), Convert.ToInt32(drpYears.SelectedItem.Value));
        chBenefit.DataSource = dtChart;
        chBenefit.Series["BPrices"].XValueMember = "ShamsiMonth";
        chBenefit.Series["BPrices"].YValueMembers = "Price";
        chBenefit.DataBind();

        Color[] arrColor = new Color[] { Color.DeepPink, Color.Firebrick, Color.IndianRed, Color.Coral, Color.Gold, Color.DarkGoldenrod, Color.LemonChiffon,
            Color.DarkOliveGreen, Color.LightSeaGreen, Color.SkyBlue, Color.SteelBlue, Color.MediumPurple};
        for (int pointIndex = 0; pointIndex < chBenefit.Series["BPrices"].Points.Count; pointIndex++)
            chBenefit.Series["BPrices"].Points[pointIndex].Color = arrColor[pointIndex];
    }

    protected void drpYears_SelectedIndexChanged(object sender, EventArgs e)
    {
        LoadChart(drpYears.SelectedItem.Value);
    }
}