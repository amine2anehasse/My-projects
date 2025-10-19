using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLActiBuddy
{
    public class ActiviteitCultuur : Activiteit
    {
        #region ConnectionString

        private static string connString = ConfigurationManager.ConnectionStrings["connStr"].ConnectionString;

        #endregion

        #region Enum

        public enum ActiviteitSector
        {
            Nvt = 0,
            Muziek = 1,
            Theater = 2,
            Dans = 3,
            Andere = 4
        }

        #endregion

        #region Properties

        public ActiviteitSector? Sector { get; set; }

        #endregion

        #region Constructor

        public ActiviteitCultuur() { }
        public ActiviteitCultuur(SqlDataReader reader)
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
            Sector = reader["soort"] != DBNull.Value ? (ActiviteitSector)Enum.Parse(typeof(ActiviteitSector), reader["soort"].ToString()) : null;
            Leeftijdsgroep = Convert.ToInt32(reader["leeftijdsgroep"]);
            OrganisatorId = Convert.ToInt32(reader["organisator_id"]);
        }

        #endregion

        #region Methoden

        public ActiviteitCultuur GetDetail(int id)
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();

                SqlCommand comm = new SqlCommand("SELECT * FROM ACTIVITEIT WHERE ID = @parID", conn);
                comm.Parameters.AddWithValue("@parID", id);
                SqlDataReader reader = comm.ExecuteReader();

                while (reader.Read())
                {
                    ActiviteitCultuur activiteitCultuur = new ActiviteitCultuur();

                    activiteitCultuur.Id = Convert.ToInt32(reader["id"]);
                    activiteitCultuur.Titel = reader["titel"].ToString();
                    activiteitCultuur.Beschrijving = reader["beschrijving"].ToString();
                    activiteitCultuur.DatumTijd = Convert.ToDateTime(reader["datumtijd"]);
                    activiteitCultuur.Icoon = (byte[])reader["icoon"];
                    activiteitCultuur.Longitude = (decimal)reader["longitude"];
                    activiteitCultuur.Latitude = (decimal)reader["latitude"];
                    activiteitCultuur.MaxPersonen = Convert.ToInt32(reader["maxpersonen"]);
                    activiteitCultuur.Leeftijdsgroep = Convert.ToInt32(reader["leeftijdsgroep"]);
                    activiteitCultuur.OrganisatorId = Convert.ToInt32(reader["organisator_id"]);
                    activiteitCultuur.Soort = Activiteit.ActiviteitSoort.Cultuur;
                    activiteitCultuur.Sector = (ActiviteitCultuur.ActiviteitSector)reader["sector"];
                    return activiteitCultuur;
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
                    "INSERT INTO ACTIVITEIT(titel, beschrijving, datumtijd, icoon, longitude, latitude, maxpersonen, soort, leeftijdsgroep, sector, organisator_id, niveau, moeilijkheid) " +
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
                comm.Parameters.AddWithValue("@par10", Sector);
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
                    SET titel=@par1, beschrijving=@par2, datumtijd=@par3, icoon=@par4, longitude=@par5, latitude=@par6, maxpersonen=@par7, soort=@par8, leeftijdsgroep=@par9, sector=@par10, organisator_id=@par11, niveau=@par12, moeilijkheid=@par13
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
                comm.Parameters.AddWithValue("@par10", Sector);
                comm.Parameters.AddWithValue("@par11", OrganisatorId);
                comm.Parameters.AddWithValue("@par12", DBNull.Value);
                comm.Parameters.AddWithValue("@par13", DBNull.Value);

                comm.ExecuteNonQuery();
            }
        }

        #endregion
    }
}
