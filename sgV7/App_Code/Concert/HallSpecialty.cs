using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for HallSpecialty
/// </summary>
namespace Portal
{
    public class HallSpecialty
    {
        private static object updateStatusLock = new object();
        public static DataRow InsertHallSpecialty(string Title,string Description,params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.HallSpecialty_Save";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Title", Title);
                cmd.Parameters.AddWithValue("Description", Description);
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

        public static DataRow InsertHallSpecialtyExist(string SpecialId, int HallId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.HallSpecialty_Access_insert";
                #region Command Parameters
                cmd.Parameters.AddWithValue("IdList", SpecialId);
                cmd.Parameters.AddWithValue("HallId", HallId);
               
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

        public static DataRow InsertHallCounsultingExist(string CounsultinglId,string SpecilaList, int HallId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.HallConsulting_Access_insert";
                #region Command Parameters
                cmd.Parameters.AddWithValue("IdList", CounsultinglId);
                cmd.Parameters.AddWithValue("SpecilaList", SpecilaList);
                cmd.Parameters.AddWithValue("HallId", HallId);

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
        public static int GetCount(params object[] Parameters)
        {
            int count = 0;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.HallSpecialty_Count";
                #region Command Parameters

                Function.SetCommandParameters(ref cmd, Parameters);
                DataTable DtData = Function.ExecuteSP(cmd);
                #endregion

                if (DtData != null)
                {
                    if (DtData.Rows.Count > 0)
                        return count = Convert.ToInt32(DtData.Rows[0]["Count"]);
                    else
                        return 0;
                }
                else return 0;
            }
        }
        public static DataTable SelectAll(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.HallSpecialty_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable SelectRow(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.HallSpecialty_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataRow DeleteRow(int Id, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.HallSpecialty_Delete";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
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
        public static DataRow InsertHallConsultant(string Name, string Family, string SpecialList, string CodeMelli, int DegreeId, string Resume, string Workhistory, float TeacherPercent, float PathPercent, int HallId, bool IsActive,bool IsSeparateAdvice,string Mobile, Int16 CommentStatusId, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.HallConsultant_Save";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Name", Name);
                cmd.Parameters.AddWithValue("Family", Family);
                cmd.Parameters.AddWithValue("SpecialList", SpecialList);
                cmd.Parameters.AddWithValue("CodeMelli", CodeMelli);
                cmd.Parameters.AddWithValue("Mobile", Mobile);
                cmd.Parameters.AddWithValue("DegreeId", DegreeId);
                cmd.Parameters.AddWithValue("Resume", Resume);
                cmd.Parameters.AddWithValue("Workhistory", Workhistory);
                cmd.Parameters.AddWithValue("TeacherPercent", TeacherPercent);
                cmd.Parameters.AddWithValue("PathPercent", PathPercent);
                cmd.Parameters.AddWithValue("IsActive", IsActive);
                cmd.Parameters.AddWithValue("HallId", HallId);
                cmd.Parameters.AddWithValue("IsSeparateAdvice", IsSeparateAdvice);
                cmd.Parameters.AddWithValue("CommentStatusId", CommentStatusId);
               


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

        public static int GetCountConsultant(params object[] Parameters)
        {
            int count = 0;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.HallConsultant_Count";
                #region Command Parameters

                Function.SetCommandParameters(ref cmd, Parameters);
                DataTable DtData = Function.ExecuteSP(cmd);
                #endregion

                if (DtData != null)
                {
                    if (DtData.Rows.Count > 0)
                        return count = Convert.ToInt32(DtData.Rows[0]["Count"]);
                    else
                        return 0;
                }
                else return 0;
            }
        }
        public static DataTable SelectAllConsultant(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.HallConsultant_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable SelectRowConsultant(int Id,int HallId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.HallConsultant_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                cmd.Parameters.AddWithValue("HallId", HallId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataRow DeleteRowConsultant(int Id,int HallId, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.HallConsultant_Delete";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                cmd.Parameters.AddWithValue("HallId", HallId);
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


        public static DataRow DeleteRowConsultantAccss(int ConsultId,int HallId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.HallConsultantAccess_Delete";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", ConsultId);
                cmd.Parameters.AddWithValue("HallId", HallId);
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

        //public static DataTable CounselingCentersList(int? Start, int? End, params object[] Parameters)
        //{
        //    lock (updateStatusLock)
        //    {
        //        SqlCommand cmd = new SqlCommand();
        //        cmd.CommandText = "Concert.CounselingCenters_Search";
        //        #region Command Parameters
        //        cmd.Parameters.AddWithValue("Start", Start);
        //        cmd.Parameters.AddWithValue("End", End);
        //        Function.SetCommandParameters(ref cmd, Parameters);
        //        return Function.ExecuteSP(cmd);
        //        #endregion
        //    }
        //}
        public static DataSet CounselingCentersList(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.CounselingCenters_Search";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                DataSet dt = Function.ExecuteSPSet(cmd);
                return dt;
                #endregion
            }
        }


        public static DataTable HallConsulting_GetSpecialty(int ConsultingId,int HallId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.HallConsulting_GetSpecialty";
                #region Command Parameters
                cmd.Parameters.AddWithValue("HallConsultingId", ConsultingId);
                cmd.Parameters.AddWithValue("HallId", HallId);
               
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

    }
}