using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace OOAD
{
    internal class M1
    {
        public SqlConnection con;
        private readonly string str =
    System.Configuration.ConfigurationManager.ConnectionStrings["OOADConnection"]?.ConnectionString
    ?? @"Server=localhost\SQLEXPRESS;Database=M1DB2026;Integrated Security=True;";
        public M1()
        {
            try
            {
                con = new SqlConnection(str);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Connection Initialization Error: " + ex.Message);
                throw;
            }
        }

        // Open connection
        public void M1Connection()
        {
            try
            {
                if (con == null)
                {
                    con = new SqlConnection(str);
                }

                if (con.State != ConnectionState.Open)
                {
                    con.Open();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Connection Error: " + ex.Message);
                throw;
            }
        }

        // Close connection
        public void CloseConnection()
        {
            try
            {
                if (con != null && con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error closing connection: " + ex.Message);
            }
        }

        // Execute query and return DataTable
        public DataTable GetData(string query)
        {
            DataTable dt = new DataTable();
            try
            {
                M1Connection(); // Ensure connection is open
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error getting data: " + ex.Message);
                throw;
            }
            finally
            {
                CloseConnection();
            }
            return dt;
        }

        // Execute query with parameters (SQL Injection safe)
        public DataTable GetData(string query, Action<SqlCommand> addParameters)
        {
            DataTable dt = new DataTable();
            try
            {
                M1Connection();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    addParameters?.Invoke(cmd);
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error getting data: " + ex.Message);
                throw;
            }
            finally
            {
                CloseConnection();
            }
            return dt;
        }

        // Execute non-query (INSERT, UPDATE, DELETE)
        public int ExecuteNonQuery(string query)
        {
            int rowsAffected = 0;
            try
            {
                M1Connection();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    rowsAffected = cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error executing query: " + ex.Message);
                throw;
            }
            finally
            {
                CloseConnection();
            }
            return rowsAffected;
        }

        // Execute non-query with parameters (SQL Injection safe)
        public int ExecuteNonQuery(string query, Action<SqlCommand> addParameters)
        {
            int rowsAffected = 0;
            try
            {
                M1Connection();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    addParameters?.Invoke(cmd);
                    rowsAffected = cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error executing query: " + ex.Message);
                throw;
            }
            finally
            {
                CloseConnection();
            }
            return rowsAffected;
        }

        // Execute scalar query (returns single value)
        public object ExecuteScalar(string query)
        {
            object result = null;
            try
            {
                M1Connection();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    result = cmd.ExecuteScalar();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error executing scalar query: " + ex.Message);
                throw;
            }
            finally
            {
                CloseConnection();
            }
            return result;
        }

        // Execute scalar with parameters
        public object ExecuteScalar(string query, Action<SqlCommand> addParameters)
        {
            object result = null;
            try
            {
                M1Connection();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    addParameters?.Invoke(cmd);
                    result = cmd.ExecuteScalar();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error executing scalar query: " + ex.Message);
                throw;
            }
            finally
            {
                CloseConnection();
            }
            return result;
        }

        // Check if connection is working
        public bool TestConnection()
        {
            try
            {
                M1Connection();
                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                CloseConnection();
            }
        }
    }
}