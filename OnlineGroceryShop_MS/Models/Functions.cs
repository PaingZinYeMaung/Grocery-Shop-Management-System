using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace OnlineGroceryShop_MS.Models
{
    public class Functions
    {
        private SqlConnection conn;
        private SqlCommand cmd;
        private DataTable dt;
        private SqlDataAdapter da;
        private string connString;

        public Functions()
        {
            connString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"D:\\C# Projects\\OnlineGroceryShop_MS\\OnlineGroceryShop_MS\\App_Data\\GroceryDB.mdf\";Integrated Security=True";
            conn = new SqlConnection(connString);
            cmd = new SqlCommand();
            cmd.Connection = conn;
        }

        public DataTable getData(string Query)
        {
            dt = new DataTable();
            da = new SqlDataAdapter(Query, connString);
            da.Fill(dt);
            return dt;
        }

        public int SetData(string Query)
        {
            int Cnt = 0;
            if(conn.State == ConnectionState.Closed)
            {
                conn.Open();
            }
            cmd.CommandText = Query;
            Cnt = cmd.ExecuteNonQuery();
            conn.Close();
            return Cnt;
        }
    }
}