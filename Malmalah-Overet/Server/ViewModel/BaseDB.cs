using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Model;

namespace ViewModel
{
    /// <summary>
    /// Abstract base class for all database-access objects.
    /// Manages the SQL connection lifecycle and provides generic
    /// Select / SaveChanges operations shared across all entities.
    /// </summary>
    public abstract class BaseDB
    {
        // ──────────────────────────────────────────────────────────────
        // Connection
        // ──────────────────────────────────────────────────────────────

        private readonly string _connectionString =
            $@"Data Source=(LocalDB)\MSSQLLocalDB;" +
            $@"AttachDbFilename={GetCurrentPath()}\DB\DressDB.mdf;" +
            $@"Integrated Security=True;Connect Timeout=30";

        protected SqlConnection Connection { get; }
        public    SqlCommand    Command    { get; }
        protected SqlDataReader Reader     { get; private set; }

        /// <summary>Id of the last inserted row (populated after SaveChanges).</summary>
        public int LastInsertedId { get; private set; }

        protected BaseDB()
        {
            Connection = new SqlConnection(_connectionString);
            Command    = new SqlCommand { Connection = Connection };
        }

        // ──────────────────────────────────────────────────────────────
        // Abstract factory methods (implemented per entity)
        // ──────────────────────────────────────────────────────────────

        /// <summary>Creates a new, empty entity instance.</summary>
        public abstract BaseEntity NewEntity();

        /// <summary>Populates an entity from the current Reader row.</summary>
        public abstract BaseEntity CreateModel(BaseEntity entity);

        // ──────────────────────────────────────────────────────────────
        // Helpers
        // ──────────────────────────────────────────────────────────────

        /// <summary>Returns the runtime working directory (where the DB file lives).</summary>
        public static string GetCurrentPath() =>
            System.IO.Directory.GetCurrentDirectory();

        // ──────────────────────────────────────────────────────────────
        // Data operations
        // ──────────────────────────────────────────────────────────────

        /// <summary>
        /// Executes the current Command text and returns all rows as a list of entities.
        /// The connection is always closed in the finally block.
        /// </summary>
        public List<BaseEntity> Select()
        {
            var list = new List<BaseEntity>();

            try
            {
                Connection.Open();
                Reader = Command.ExecuteReader();

                while (Reader.Read())
                    list.Add(CreateModel(NewEntity()));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[BaseDB.Select] {ex.Message}");
            }
            finally
            {
                Reader?.Close();
                if (Connection.State == ConnectionState.Open)
                    Connection.Close();
            }

            return list;
        }

        /// <summary>
        /// Executes a non-query SQL statement (INSERT / UPDATE / DELETE).
        /// Populates <see cref="LastInsertedId"/> for INSERT operations.
        /// </summary>
        /// <returns>True if at least one row was affected.</returns>
        public bool SaveChanges(string sql)
        {
            int rowsAffected = 0;
            Command.CommandText = sql;

            try
            {
                Connection.Open();
                rowsAffected = Command.ExecuteNonQuery();

                // Retrieve the identity of the newly inserted row (0 for UPDATE/DELETE)
                Command.CommandText = "SELECT @@IDENTITY";
                LastInsertedId = Convert.ToInt32(Command.ExecuteScalar());
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"[BaseDB.SaveChanges] {ex.Message}\nSQL: {Command.CommandText}");
            }
            finally
            {
                if (Connection.State == ConnectionState.Open)
                    Connection.Close();
            }

            return rowsAffected > 0;
        }
    }
}
