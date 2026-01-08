using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for FormBuilderOutput
/// </summary>
public class FormBuilderOutput
{
    private static object updateStatusLock = new object();

    public static DataTable selectOneType(int Id, short type)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormBuilderFields_selectOneType";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Id", Id);
            cmd.Parameters.AddWithValue("type", type);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }

    public static DataTable SelectAllInfo(int formId, int? currentrow)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormBuilderOutput_SelectAllInfo";
            #region Command Parameters
            cmd.Parameters.AddWithValue("formId", formId);
            cmd.Parameters.AddWithValue("currentrow", currentrow);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }

    public static DataTable CheckUniq(string Id, string Value, int FormId)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormBuilderInfo_CheckUniq";
            #region Command Parameters

            cmd.Parameters.AddWithValue("formId", FormId);
            cmd.Parameters.AddWithValue("Value", Value);
            cmd.Parameters.AddWithValue("Id", Id);

            return Function.ExecuteSP(cmd);
            #endregion
        }
    }

    public static DataTable SelectRow(int Id)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormBuilderOutput_SelectRow";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Id", Id);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }


    public static DataTable DeleteImage(int Id)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormBuilderOutput_DeleteImage";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Id", Id);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }


    public static DataRow InsertRow(bool? IsStepStatusSendSms, int? StepStatusMobileFieldId, string StepStatusSendSmsText, bool? IsStepStatusSendEmail, int? StepStatusEmailFieldId, string StepStatusSendEmailSubject, string StepStatusSendEmailText, bool? IsFactorSendSms, int? FactorMobileFieldId, string FactorSendSmsText, bool? IsFactorSendEmail, int? FactorEmailFieldId, string FactorSendEmailSubject, string FactorSendEmailText, int? FormId, string Title, string FileName, bool? IsMsgShow, string MsgShowText, bool? IsSendSms, int? MobileFieldId, string SendSmsText, bool? IsSendEmail, int? EmailFieldId, string SendEmailSubject, string SendEmailText, bool? IsSendEmailAdmin, string EmailsAdmin, string EmailSubjectAmin, string EmailTextAmin, bool? IsSendSmsAdmin, string MobilesAdmin, string SmsTextAmin, bool? IsSendUrl, string Url, bool? IsTrackingCod, string PrefixText, short? CodType, short? codCharCount, bool? IsErrMsgShow, string ErrMsgShow, bool? IsErrEmail, string ErrEmails, string ErrEmailTitle, string ErrEmailText, bool? IsErrSmsAdmin, string ErrSmsMob, string ErrSmsText, bool? IsErrUrl, string ErrUrl, Int16? ShowPrice, string PaymentText, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "FB_FormBuilderOutput_Save";
            #region Command Parameters
            cmd.Parameters.AddWithValue("FormId", FormId);
            cmd.Parameters.AddWithValue("Title", Title);
            cmd.Parameters.AddWithValue("FileName", FileName);
            cmd.Parameters.AddWithValue("IsMsgShow", IsMsgShow);
            cmd.Parameters.AddWithValue("MsgShowText", MsgShowText);
            cmd.Parameters.AddWithValue("IsSendSms", IsSendSms);
            cmd.Parameters.AddWithValue("MobileFieldId", MobileFieldId);
            cmd.Parameters.AddWithValue("SendSmsText", SendSmsText);
            cmd.Parameters.AddWithValue("IsSendEmail", IsSendEmail);
            cmd.Parameters.AddWithValue("EmailFieldId", EmailFieldId);
            cmd.Parameters.AddWithValue("SendEmailSubject", SendEmailSubject);
            cmd.Parameters.AddWithValue("SendEmailText", SendEmailText);
            cmd.Parameters.AddWithValue("IsSendEmailAdmin", IsSendEmailAdmin);
            cmd.Parameters.AddWithValue("EmailsAdmin", EmailsAdmin);
            cmd.Parameters.AddWithValue("EmailSubjectAmin", EmailSubjectAmin);
            cmd.Parameters.AddWithValue("EmailTextAmin", EmailTextAmin);
            cmd.Parameters.AddWithValue("IsSendSmsAdmin", IsSendSmsAdmin);
            cmd.Parameters.AddWithValue("MobilesAdmin", MobilesAdmin);
            cmd.Parameters.AddWithValue("SmsTextAmin", SmsTextAmin);
            cmd.Parameters.AddWithValue("IsSendUrl", IsSendUrl);
            cmd.Parameters.AddWithValue("Url", Url);
            cmd.Parameters.AddWithValue("IsTrackingCod", IsTrackingCod);
            cmd.Parameters.AddWithValue("PrefixText", PrefixText);
            cmd.Parameters.AddWithValue("CodType", CodType);
            cmd.Parameters.AddWithValue("codCharCount", codCharCount);
            cmd.Parameters.AddWithValue("IsErrMsgShow", IsErrMsgShow);
            cmd.Parameters.AddWithValue("ErrMsgShow", ErrMsgShow);
            cmd.Parameters.AddWithValue("IsErrEmail", IsErrEmail);
            cmd.Parameters.AddWithValue("ErrEmails", ErrEmails);
            cmd.Parameters.AddWithValue("ErrEmailTitle", ErrEmailTitle);
            cmd.Parameters.AddWithValue("ErrEmailText", ErrEmailText);
            cmd.Parameters.AddWithValue("IsErrSmsAdmin", IsErrSmsAdmin);
            cmd.Parameters.AddWithValue("ErrSmsMob", ErrSmsMob);
            cmd.Parameters.AddWithValue("ErrSmsText", ErrSmsText);
            cmd.Parameters.AddWithValue("IsErrUrl", IsErrUrl);
            cmd.Parameters.AddWithValue("ErrUrl", ErrUrl);
            cmd.Parameters.AddWithValue("ShowPrice", ShowPrice);
            //تنظیمات تغییر مراحل انجام کار
            cmd.Parameters.AddWithValue("IsStepStatusSendSms", IsStepStatusSendSms);
            cmd.Parameters.AddWithValue("StepStatusMobileFieldId", StepStatusMobileFieldId);
            cmd.Parameters.AddWithValue("StepStatusSendSmsText", StepStatusSendSmsText);
            cmd.Parameters.AddWithValue("IsStepStatusSendEmail", IsStepStatusSendEmail);
            cmd.Parameters.AddWithValue("StepStatusEmailFieldId", StepStatusEmailFieldId);
            cmd.Parameters.AddWithValue("StepStatusSendEmailSubject", StepStatusSendEmailSubject);
            cmd.Parameters.AddWithValue("StepStatusSendEmailText", StepStatusSendEmailText);
            //تنظیمات ارسال فاکتور
            cmd.Parameters.AddWithValue("IsFactorSendSms", IsFactorSendSms);
            cmd.Parameters.AddWithValue("FactorMobileFieldId", FactorMobileFieldId);
            cmd.Parameters.AddWithValue("FactorSendSmsText", FactorSendSmsText);
            cmd.Parameters.AddWithValue("IsFactorSendEmail", IsFactorSendEmail);
            cmd.Parameters.AddWithValue("FactorEmailFieldId", FactorEmailFieldId);
            cmd.Parameters.AddWithValue("FactorSendEmailSubject", FactorSendEmailSubject);
            cmd.Parameters.AddWithValue("FactorSendEmailText", FactorSendEmailText);
            cmd.Parameters.AddWithValue("PaymentText", PaymentText);
            Function.SetCommandParameters(ref cmd, Parameters);
            #endregion
            DataTable DtData = Function.ExecuteSP(cmd);

            if (DtData != null)
            {
                if (DtData.Rows.Count > 0)
                    return DtData.Rows[0];
                else
                    return null;
            }
            else return null;
        }
    }
}