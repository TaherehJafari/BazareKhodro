using System.Data;
using System.Data.SqlClient;

namespace Portal
{
    public class ShopProductAssignToReservationType
    {
        private static object updateStatusLock = new object();
        public static DataTable SelectAll(byte HallTypeId, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.AssignShopProductToReservation_Select";
                #region Command Parameters
                cmd.Parameters.AddWithValue("HallType", HallTypeId);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataRow InsertRow(params object[] Parameters) 
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.ShopProductAssignToReservation";
                #region Command Parameters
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
}