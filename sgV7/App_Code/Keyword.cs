using System;
using System.Data;
using System.Data.SqlClient;
using System.ComponentModel;
using System.Configuration;

namespace Portal
{
    public class Keyword
    {
         private static object updateStatusLock = new object();


        public static DataTable SelectAll(string Title, int CreatBy, Int16? Type, int? FKId, bool? IsExsist)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Keyword_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Title", Title);
                cmd.Parameters.AddWithValue("CreatBy", CreatBy);

                cmd.Parameters.AddWithValue("Type", Type);
                cmd.Parameters.AddWithValue("FKId", FKId);
                cmd.Parameters.AddWithValue("IsExsist", IsExsist);

                return Function.ExecuteSP(cmd);
                #endregion 
            }
        }


        public static DataTable SelectAllReletedKeyword(Int16 Type, int FkId)
         {
             lock (updateStatusLock)
             {
                 SqlCommand cmd = new SqlCommand();
                 cmd.CommandText = "KeywordRelated_List";
                 #region Command Parameters
                 cmd.Parameters.AddWithValue("Type", Type);
                 cmd.Parameters.AddWithValue("FkId", FkId);
                 return Function.ExecuteSP(cmd);
                 #endregion
             }
         }

         public static DataTable SelectAllKeyword(int Id, int Start, int Count)
         {
             lock (updateStatusLock)
             {
                 SqlCommand cmd = new SqlCommand();
                 cmd.CommandText = "Keyword_SelectAll";
                 #region Command Parameters
                 cmd.Parameters.AddWithValue("Id", Id);
                 cmd.Parameters.AddWithValue("Start", Start);
                 cmd.Parameters.AddWithValue("Count", Count);
                 return Function.ExecuteSP(cmd);
                 #endregion
             }
         }



         public static int CountAllReletedKeyword( int FkId)
         {
             lock (updateStatusLock)
             {
                 SqlCommand cmd = new SqlCommand();
                 cmd.CommandText = "KeywordRelated_Count";
                 #region Command Parameters
                 cmd.Parameters.AddWithValue("FkId", FkId);

                 DataTable DtData = Function.ExecuteSP(cmd);
                 if (DtData != null)
                 {
                     if (DtData.Rows.Count > 0)
                         return Convert.ToInt32(DtData.Rows[0]["Count"]);
                     else
                         return 0;
                 }
                 else
                     return 0;
                 #endregion
             }
         }


         public static DataTable SelectAllClient(int? IdParent, Int16? PositionId, bool? ShowIndex)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Keyword_ListClient";
                #region Command Parameters
                cmd.Parameters.AddWithValue("IdParent", IdParent);
                cmd.Parameters.AddWithValue("PositionId", PositionId);
                cmd.Parameters.AddWithValue("ShowIndex", ShowIndex);


                return Function.ExecuteSP(cmd);
                #endregion
            }
        }


         public static DataTable SelectAllTitle(Int16 Type,int Id)
         {
             lock (updateStatusLock)
             {
                 SqlCommand cmd = new SqlCommand();
                 cmd.CommandText = "Keyword_ListTitle";
                 #region Command Parameters
                 cmd.Parameters.AddWithValue("Id", Id);
                 cmd.Parameters.AddWithValue("Type", Type);

                 return Function.ExecuteSP(cmd);
                 #endregion
             }
         }

         public static DataTable SelectAllClient(int Id)
         {
             lock (updateStatusLock)
             {
                 SqlCommand cmd = new SqlCommand();
                 cmd.CommandText = "Keyword_ListChield";
                 #region Command Parameters
                 cmd.Parameters.AddWithValue("Id", Id);

                 return Function.ExecuteSP(cmd);
                 #endregion
             }
         }

		public static int GetCount(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Keyword_Count";
                #region Command Parameters
                Function.SetCommandParameters(ref cmd, Parameters);
                #endregion
               DataTable DtData = Function.ExecuteSP(cmd);
                if (DtData != null)
                {
                    if (DtData.Rows.Count > 0)
                        return Convert.ToInt32(DtData.Rows[0]["Count"]);
                    else
                        return 0;
                }
                else
                    return 0;
            }
        }


		public static DataTable SelectRow(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Keyword_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }


        public static DataTable SelectParent(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Keyword_SelectParent";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }


        public static DataTable SelectKeyword(string Url)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Keyword_SelectKeyword";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Url", Url);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataRow UpdateRow(int Id, Int16 Type)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Keyword_UpdateRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                cmd.Parameters.AddWithValue("Type", Type);

          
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


        public static DataRow InsertRow(int? IdParent, string Title, string Description, bool IsShow, string PageId, string Keyword, string descriptionMeta, int CreatBy, Int16 Type, int? Id, string Xml, int? Idfk, Int16? TypeKeyword)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Keyword_Save";
                #region Command Parameters
					cmd.Parameters.AddWithValue("IdParent",IdParent);
					cmd.Parameters.AddWithValue("Title",Title);
					cmd.Parameters.AddWithValue("Description",Description);
					cmd.Parameters.AddWithValue("IsShow",IsShow);
					cmd.Parameters.AddWithValue("PageId",PageId);
					cmd.Parameters.AddWithValue("Keyword",Keyword);
                    cmd.Parameters.AddWithValue("MetaDescription", descriptionMeta);
					cmd.Parameters.AddWithValue("CreatBy",CreatBy);
                    cmd.Parameters.AddWithValue("Type", Type);
                    cmd.Parameters.AddWithValue("Id", Id);
                    cmd.Parameters.AddWithValue("Xml", Xml);
                    cmd.Parameters.AddWithValue("TypeKeyword", TypeKeyword);
                    cmd.Parameters.AddWithValue("Idfk", Idfk);
                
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

        public static DataRow InsertRow(Int16 Type, int FkId, string Xml)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Keywordrelated_Save";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Type", Type);
                cmd.Parameters.AddWithValue("FkId", FkId);
                cmd.Parameters.AddWithValue("Xml", Xml);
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



public static DataRow DeleteRow(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Keyword_Delete";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
     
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



public static DataRow DeleteRow(int FkId, Int16 Type)
{
    lock (updateStatusLock)
    {
        SqlCommand cmd = new SqlCommand();
        cmd.CommandText = "KeywordRelated_DeleteWithFkId";
        #region Command Parameters
        cmd.Parameters.AddWithValue("FkId", FkId);
        cmd.Parameters.AddWithValue("Type", Type);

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


//public static DataRow DeleteRow(int Id)
//{
//    lock (updateStatusLock)
//    {
//        SqlCommand cmd = new SqlCommand();
//        cmd.CommandText = "KeywordRelated_Delete";
//        #region Command Parameters
//        cmd.Parameters.AddWithValue("Id", Id);
     
//        #endregion
//        DataTable DtData = Function.ExecuteSP(cmd);
//        if (DtData != null)
//        {
//            if (DtData.Rows.Count > 0)
//                return DtData.Rows[0];
//            else
//                return null;
//        }
//        else return null;
//    }
//}

public static DataTable SelectRowTitle(string Title)
{
    lock (updateStatusLock)
    {
        SqlCommand cmd = new SqlCommand();
        cmd.CommandText = "Keyword_SelectRowTitle";
        #region Command Parameters
        cmd.Parameters.AddWithValue("Title", Title);
        return Function.ExecuteSP(cmd);
        #endregion
    }
}

    }
}