using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace PrimeMaintenance
{
    public class DataHandler
    {
        private const string conString = @"Data Source =.; Initial Catalog = PrimeMaintenanceDB; Integrated Security = True; Encrypt = False;";

        public static SqlParameter P(string name, object value) =>
            new SqlParameter(name, value ?? DBNull.Value);

        // Single statements: one session each, no transaction
        public int Execute(string sql, params SqlParameter[] ps)
        {
            using (var s = new DataSession(conString, false)) return s.Execute(sql, ps);
        }

        public T Scalar<T>(string sql, params SqlParameter[] ps)
        {
            using (var s = new DataSession(conString, false)) return s.Scalar<T>(sql, ps);
        }

        public DataTable GetTable(string sql, params SqlParameter[] ps)
        {
            using (var s = new DataSession(conString, false)) return s.GetTable(sql, ps);
        }

        public DataRow RowFromTable(string sql, params SqlParameter[] ps)
        {
            DataTable dt = GetTable(sql, ps);
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        // Multi-statement work: all or nothing
        public T InTransaction<T>(Func<DataSession, T> work)
        {
            using (var s = new DataSession(conString, true))
            {
                T result = work(s);
                s.Commit();        // only reached if nothing threw
                return result;
            }
        }

        public void InTransaction(Action<DataSession> work)
        {
            InTransaction<object>(s => { work(s); return null; });
        }

        public static string LikePattern(string search)
        {
            search = (search ?? "").Trim();
            string escaped = search.Replace("\\", "\\\\")
                                   .Replace("%", "\\%")
                                   .Replace("_", "\\_")
                                   .Replace("[", "\\[");
            return "%" + escaped + "%";
        }
    }

    public class DataSession : IDisposable
    {
        private readonly SqlConnection conn;
        private readonly SqlTransaction tx;   // null when not in a transaction

        internal DataSession(string conString, bool useTransaction)
        {
            conn = new SqlConnection(conString);
            conn.Open();
            if (useTransaction) tx = conn.BeginTransaction();
        }

        private SqlCommand Cmd(string sql, SqlParameter[] ps)
        {
            var cmd = new SqlCommand(sql, conn, tx);   // tx is null outside a transaction
            cmd.Parameters.AddRange(ps);
            return cmd;
        }

        public int Execute(string sql, params SqlParameter[] ps)
        {
            using (var cmd = Cmd(sql, ps))
                return cmd.ExecuteNonQuery();
        }

        public T Scalar<T>(string sql, params SqlParameter[] ps)
        {
            using (var cmd = Cmd(sql, ps))
            {
                object result = cmd.ExecuteScalar();
                return result == null || result == DBNull.Value
                    ? default(T)
                    : (T)Convert.ChangeType(result, typeof(T));
            }
        }

        public DataTable GetTable(string sql, params SqlParameter[] ps)
        {
            using (var cmd = Cmd(sql, ps))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                var dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        public void Commit() => tx?.Commit();

        // Disposing a transaction that was never committed rolls it back
        public void Dispose()
        {
            tx?.Dispose();
            conn.Dispose();
        }
    }
}
