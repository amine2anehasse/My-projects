using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLActiBuddy
{
    public class Deelname
    {
        #region ConnectionString

        private static string connString = ConfigurationManager.ConnectionStrings["connStr"].ConnectionString;

        #endregion

        #region Properties

        public int Id { get; set; }
        public int PersoonId { get; set; }
        public int ActiviteitId { get; set; }

        #endregion

        #region Constructor

        public Deelname() { }
        public Deelname(SqlDataReader reader)
        {
            Id = Convert.ToInt32(reader["id"]);
            PersoonId = Convert.ToInt32(reader["persoon_id"]);
            ActiviteitId = Convert.ToInt32(reader["activiteit_id"]);
        }

        #endregion

        #region Methoden

        public static List<Deelname> GetAll()
        {
            List<Deelname> deelnames = new List<Deelname>();
            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                SqlCommand comm = new SqlCommand("SELECT * FROM DEELNAME", conn);
                SqlDataReader reader = comm.ExecuteReader();
                while (reader.Read()) deelnames.Add(new Deelname(reader));
            }
            return deelnames;
        }

        public static Deelname GetById(int id)
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();

                SqlCommand comm = new SqlCommand("SELECT * FROM DEELNAME WHERE ID = @parID", conn);
                comm.Parameters.AddWithValue("@parID", id);
                SqlDataReader reader = comm.ExecuteReader();

                if (!reader.Read()) return null;
                return new Deelname(reader);
            }
        }

        // Tel aantal deelnemers voor een bepaalde activiteit
        public static int TelDeelnemers(int activiteitId)
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();

                SqlCommand comm = new SqlCommand(
                    "SELECT COUNT(DISTINCT persoon_id) FROM DEELNAME WHERE activiteit_id = @activiteitId", conn);

                comm.Parameters.AddWithValue("@activiteitId", activiteitId);

                int aantalDeelnemers = (int)comm.ExecuteScalar();
                return aantalDeelnemers;
            }
        }

        public int InsertInDb()
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();

                SqlCommand comm = new SqlCommand(
                    "INSERT INTO DEELNAME(persoon_id, activiteit_id) " +
                    "output INSERTED.ID VALUES (@par1, @par2)", conn);

                comm.Parameters.AddWithValue("@par1", PersoonId);
                comm.Parameters.AddWithValue("@par2", ActiviteitId);

                int id = (int)comm.ExecuteScalar();
                return id;
            }
        }

        public void UpdateInDb()
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();

                SqlCommand comm = new SqlCommand(
                    @"UPDATE DEELNAME
                    SET persoon_id=@par1, activiteit_id=@par2
                    WHERE ID = @parID", conn);

                comm.Parameters.AddWithValue("@parID", Id);
                comm.Parameters.AddWithValue("@par1", PersoonId);
                comm.Parameters.AddWithValue("@par2", ActiviteitId);

                comm.ExecuteNonQuery();
            }
        }

        public void DeleteFromDb()
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                SqlCommand comm = new SqlCommand("DELETE FROM DEELNAME WHERE ID = @parID", conn);
                comm.Parameters.AddWithValue("@parID", Id);
                comm.ExecuteNonQuery();
            }
        }

        #endregion
    }
}
