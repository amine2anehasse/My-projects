using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLActiBuddy
{
    public class Activiteit
    {
        #region ConnectionString

        private static string connString = ConfigurationManager.ConnectionStrings["connStr"].ConnectionString;

        #endregion

        #region Enum

        public enum ActiviteitSoort
        {
            Sport = 1,
            Cultuur = 2,
            Hobby = 3
        }

        #endregion

        #region Properties

        public int Id { get; set; }
        public string Titel { get; set; }
        public string Beschrijving { get; set; }
        public DateTime DatumTijd { get; set; }
        public byte[] Icoon { get; set; }
        public decimal Longitude { get; set; }
        public decimal Latitude { get; set; }
        public int MaxPersonen { get; set; }
        public ActiviteitSoort Soort { get; set; }
        public int Leeftijdsgroep { get; set; }
        public int OrganisatorId { get; set; }

        #endregion

        #region Constructor

        public Activiteit() { }
        public Activiteit(SqlDataReader reader)
        {
            Id = Convert.ToInt32(reader["id"]);
            Titel = Convert.ToString(reader["titel"]);
            Beschrijving = Convert.ToString(reader["beschrijving"]);
            DatumTijd = Convert.ToDateTime(reader["datumtijd"]);
            Icoon = (byte[])reader["icoon"];
            Longitude = Convert.ToDecimal(reader["longitude"]);
            Latitude = Convert.ToDecimal(reader["latitude"]);
            MaxPersonen = Convert.ToInt32(reader["maxpersonen"]);
            Soort = (ActiviteitSoort)Enum.Parse(typeof(ActiviteitSoort), reader["soort"].ToString());
            Leeftijdsgroep = Convert.ToInt32(reader["leeftijdsgroep"]);
            OrganisatorId = Convert.ToInt32(reader["organisator_id"]);
        }

        #endregion

        #region Methoden

        // Tel alle verschillende leeftijdsgroepen voor activiteitenpage
        public static List<int> Telleeftijdsgroepen()
        {
            List<int> leeftijdsgroepen = new List<int>();

            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();

                SqlCommand comm = new SqlCommand("SELECT DISTINCT leeftijdsgroep FROM ACTIVITEIT", conn);
                SqlDataReader reader = comm.ExecuteReader();

                while (reader.Read())
                {
                    leeftijdsgroepen.Add(Convert.ToInt32(reader["leeftijdsgroep"]));
                }
            }

            return leeftijdsgroepen;
        }

        public static List<Activiteit> GetAll()
        {
            List<Activiteit> activiteiten = new List<Activiteit>();
            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                SqlCommand comm = new SqlCommand("SELECT * FROM ACTIVITEIT", conn);
                SqlDataReader reader = comm.ExecuteReader();
                while (reader.Read()) activiteiten.Add(new Activiteit(reader));
            }
            return activiteiten;
        }

        public static Activiteit GetById(int id)
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();

                SqlCommand comm = new SqlCommand("SELECT * FROM ACTIVITEIT WHERE ID = @parID", conn);
                comm.Parameters.AddWithValue("@parID", id);
                SqlDataReader reader = comm.ExecuteReader();

                if (!reader.Read()) return null;
                return new Activiteit(reader);
            }
        }

        // Haal organisateur naam voor meer activiteit details
        public string GetOrganisateurNaam(int id)
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();

                SqlCommand comm = new SqlCommand("SELECT voornaam FROM PERSOON WHERE ID = @parID", conn);
                comm.Parameters.AddWithValue("@parID", id);
                string naam = Convert.ToString(comm.ExecuteScalar());

                return naam;
            }
        }

        public void DeleteFromDb()
        {
            // Stap 1: Delete alle DEELNAME waar dit activiteit_id is gebruikt
            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                SqlCommand comm = new SqlCommand("DELETE FROM DEELNAME WHERE activiteit_id = @parID", conn);
                comm.Parameters.AddWithValue("@parID", Id);
                comm.ExecuteNonQuery();
            }

            // Stap 2: Delete alle ACTIVITEITEN nu dat activiteit_id niet meer gebruikt wordt als foreign key
            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                SqlCommand comm = new SqlCommand("DELETE FROM ACTIVITEIT WHERE ID = @parID", conn);
                comm.Parameters.AddWithValue("@parID", Id);
                comm.ExecuteNonQuery();
            }
        }
        
        #endregion
    }
}
