using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Timers;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class TESTWINServic : System.Web.UI.Page
{
      System.Timers.Timer timer1 = new System.Timers.Timer();

    protected void Page_Load(object sender, EventArgs e)
    {
      //  DoWork();

        //timer1.Elapsed += new ElapsedEventHandler(timer1_Tick);
        //    timer1.Interval = 180000;
        //    timer1.Enabled = true;
        //    timer1.Start();
    }


     private void timer1_Tick(object sender, EventArgs e)
        {
            Do();
        }

        private void Do()
        {
            timer1.Stop();
            DoWork();
            timer1.Start();
        }

        //protected override void OnStop()
        //{
        //    WriteToFile("STOP AT:" + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss tt"));
        //}

        private void WriteToFile(string text)
        {
            try 
            {
                EventLog.WriteEntry("shopSms", text, EventLogEntryType.Information);
            }
            catch { }
        }

        StringBuilder st = new StringBuilder();
        private void DoWork()
        {
            try
            {
                foreach (ConnectionStringSettings key in ConfigurationManager.ConnectionStrings)
                {                  
                        if (ConfigurationManager.ConnectionStrings[key.Name].Name.Contains("Connection"))
                        {
                            string Connection = ConfigurationManager.ConnectionStrings[key.Name].Name;
                            DataSet ds = TestWinServicesendsms.SelectAll(Connection);
                            if (ds.Tables.Count>0 && ds != null) 
                            {
                                st.Append("<root>");
                                string strTemp = "";
                              //  DataTable dtDescription = TestWinServicesendsms.SmsInfoSelectRow(22, ConfigurationManager.ConnectionStrings[key.Name].Name);
                                if (ds.Tables[1].Rows.Count > 0 && ds.Tables[2].Rows.Count > 0)
                                {
                                    string SiteName = "";

                                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                                    {
                                        if (ds.Tables[1].Rows[0]["MainContent"].ToString().Contains("{1}"))
                                        {
                                            SiteName = ds.Tables[1].Rows[0]["SiteName"].ToString();
                                        }
                                        string desc = ds.Tables[1].Rows[0]["MainContent"].ToString().Replace("{1}", SiteName).Replace("{2}", ds.Tables[0].Rows[i]["Name"].ToString()).Replace("{3}", ds.Tables[0].Rows[i]["ProductTitle"].ToString());

                                        long SendId = 0;
                                        SendId = SendSms(desc, ds.Tables[0].Rows[i]["mobile"].ToString(), Connection, ds.Tables[2], ds.Tables[3]);

                                        if (SendId != 0)
                                            strTemp += "<Item><Id>" + Convert.ToInt32(ds.Tables[0].Rows[i]["Id"]) + "</Id><SendId>" + SendId + "</SendId></Item>";

                                    }

                                    st.Append(strTemp);
                                    st.Append("</root>");

                                    if (st.ToString().Contains("SendId"))
                                        TestWinServicesendsms.UpdateRow(Connection, st.ToString());

                                }
                                
                            }                         
                        }
                    }
                
            }
            catch (Exception e)
            {
                EventLog.WriteEntry("shopSms", e.Message,EventLogEntryType.Error);
            }
        }

        private long SendSms(string desc, string mobile, string connection, DataTable dtSmsSeting, DataTable dt)
        {
            long SendId = 0;
            try
            {
                //DataTable dt = TestWinServicesendsms.SettingsPostSelectRow(1, connection);
                //DataTable dtSmsSeting = TestWinServicesendsms.PublicSelectAllValue(null, null, connection, new object[] { "Keyword", "SmsSeting" });

                if (!string.IsNullOrEmpty(dtSmsSeting.Rows[0]["Description"].ToString()))
                {
                    string[] Array = dtSmsSeting.Rows[0]["Description"].ToString().Split(',');

                    NameValueCollection _NameValueCollection = new NameValueCollection();

                    _NameValueCollection.Add(Array[0] , dt.Rows[0]["UserName"].ToString());
                    _NameValueCollection.Add(Array[1] , dt.Rows[0]["Password"].ToString());
                    _NameValueCollection.Add(Array[2] , dt.Rows[0]["Number"].ToString());
                    _NameValueCollection.Add(Array[3] , mobile);
                    _NameValueCollection.Add(Array[4] , getText(desc));

                    WebClient _CLIENT = new WebClient();
                    byte[] response = _CLIENT.UploadValues(dt.Rows[0]["Adress"].ToString(), _NameValueCollection);
                    string result = System.Text.Encoding.UTF8.GetString(response);
                    if (result != "")
                     SendId =  Convert.ToInt64(result.ToString().Split('\r')[0]);
                }

            }
            catch (Exception ex)
            {
            }
            return SendId;
        }
             
        public string getText(string html)
        {
            return Regex.Replace(html, "<(.|\\n)*?>", string.Empty);
        }
}