using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLActiBuddy
{
    public class ActiviteitHobby : Activiteit
    {
        #region ConnectionString

        private static string connString = ConfigurationManager.ConnectionStrings["connStr"].ConnectionString;

        #endregion

        #region Enum

        public enum ActiviteitNiveau
        {
            Nvt = 0,
            Beginner = 1,
            Halfgevorderd = 2,
            Gevorderd = 3
        }

        #endregion

        #region Properties

        public ActiviteitNiveau? Niveau { get; set; }

        #endregion

        #region Constructor

        public ActiviteitHobby() { }
        public ActiviteitHobby(SqlDataReader reader)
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
            Niveau = reader["soort"] != DBNull.Value ? (ActiviteitNiveau)Enum.Parse(typeof(ActiviteitNiveau), reader["soort"].ToString()) : null;
            Leeftijdsgroep = Convert.ToInt32(reader["leeftijdsgroep"]);
            OrganisatorId = Convert.ToInt32(reader["organisator_id"]);
        }

        #endregion

        #region Methoden

        public ActiviteitHobby GetDetail(int id)
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();

                SqlCommand comm = new SqlCommand("SELECT * FROM ACTIVITEIT WHERE ID = @parID", conn);
                comm.Parameters.AddWithValue("@parID", id);
                SqlDataReader reader = comm.ExecuteReader();

                while (reader.Read())
                {
                    ActiviteitHobby activiteitHobby = new ActiviteitHobby();

                    activiteitHobby.Id = Convert.ToInt32(reader["id"]);
                    activiteitHobby.Titel = reader["titel"].ToString();
                    activiteitHobby.Beschrijving = reader["beschrijving"].ToString();
                    activiteitHobby.DatumTijd = Convert.ToDateTime(reader["datumtijd"]);
                    activiteitHobby.Icoon = (byte[])reader["icoon"];
                    activiteitHobby.Longitude = (decimal)reader["longitude"];
                    activiteitHobby.Latitude = (decimal)reader["latitude"];
                    activiteitHobby.MaxPersonen = Convert.ToInt32(reader["maxpersonen"]);
                    activiteitHobby.Leeftijdsgroep = Convert.ToInt32(reader["leeftijdsgroep"]);
                    activiteitHobby.OrganisatorId = Convert.ToInt32(reader["organisator_id"]);
                    activiteitHobby.Soort = Activiteit.ActiviteitSoort.Hobby;
                    activiteitHobby.Niveau = (ActiviteitHobby.ActiviteitNiveau)reader["niveau"];
                    return activiteitHobby;
                }
                return null;
            }
        }

        public int InsertInDb()
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();

                SqlCommand comm = new SqlCommand(
                    "INSERT INTO ACTIVITEIT(titel, beschrijving, datumtijd, icoon, longitude, latitude, maxpersonen, soort, leeftijdsgroep, niveau, organisator_id, sector, moeilijkheid) " +
                    "output INSERTED.ID VALUES (@par1, @par2, @par3, @par4, @par5, @par6, @par7, @par8, @par9, @par10, @par11, @par12, @par13)", conn);

                comm.Parameters.AddWithValue("@parID", Id);
                comm.Parameters.AddWithValue("@par1", Titel);
                comm.Parameters.AddWithValue("@par2", Beschrijving);
                comm.Parameters.AddWithValue("@par3", DatumTijd);
                comm.Parameters.AddWithValue("@par4", Icoon);
                comm.Parameters.AddWithValue("@par5", Longitude);
                comm.Parameters.AddWithValue("@par6", Latitude);
                comm.Parameters.AddWithValue("@par7", MaxPersonen);
                comm.Parameters.AddWithValue("@par8", Soort);
                comm.Parameters.AddWithValue("@par9", Leeftijdsgroep);
                comm.Parameters.AddWithValue("@par10", Niveau);
                comm.Parameters.AddWithValue("@par11", OrganisatorId);
                comm.Parameters.AddWithValue("@par12", DBNull.Value);
                comm.Parameters.AddWithValue("@par13", DBNull.Value);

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
                    @"UPDATE ACTIVITEIT
                    SET titel=@par1, beschrijving=@par2, datumtijd=@par3, icoon=@par4, longitude=@par5, latitude=@par6, maxpersonen=@par7, soort=@par8, leeftijdsgroep=@par9, niveau=@par10, organisator_id=@par11, sector=@par12, moeilijkheid=@par13
                    WHERE ID = @parID", conn);

                comm.Parameters.AddWithValue("@parID", Id);
                comm.Parameters.AddWithValue("@par1", Titel);
                comm.Parameters.AddWithValue("@par2", Beschrijving);
                comm.Parameters.AddWithValue("@par3", DatumTijd);
                comm.Parameters.AddWithValue("@par4", Icoon);
                comm.Parameters.AddWithValue("@par5", Longitude);
                comm.Parameters.AddWithValue("@par6", Latitude);
                comm.Parameters.AddWithValue("@par7", MaxPersonen);
                comm.Parameters.AddWithValue("@par8", Soort);
                comm.Parameters.AddWithValue("@par9", Leeftijdsgroep);
                comm.Parameters.AddWithValue("@par10", Niveau);
                comm.Parameters.AddWithValue("@par11", OrganisatorId);
                comm.Parameters.AddWithValue("@par12", DBNull.Value);
                comm.Parameters.AddWithValue("@par13", DBNull.Value);

                comm.ExecuteNonQuery();
            }
        }

        #endregion
    }
}
