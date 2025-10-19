using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace CLActiBuddy
{
    public class Persoon
    {
        #region ConnectionString

        private static string connString = ConfigurationManager.ConnectionStrings["connStr"].ConnectionString;

        #endregion

        #region Properties

        public int Id { get; set; }
        public string Voornaam { get; set; }
        public string Achternaam { get; set; }
        public string Login { get; set; }
        public string Paswoord { get; set; }
        public byte[] Profielfoto { get; set; }
        public DateTime RegDatum { get; set; }
        public short IsAdmin { get; set; }

        #endregion

        #region Constructor

        public Persoon() { }
        public Persoon(SqlDataReader reader)
        {
            Id = Convert.ToInt32(reader["id"]);
            Voornaam = Convert.ToString(reader["voornaam"]);
            Achternaam = Convert.ToString(reader["achternaam"]);
            Login = Convert.ToString(reader["login"]);
            Paswoord = Convert.ToString(reader["paswoord"]);
            Profielfoto = reader["profielfoto"] != DBNull.Value ? (byte[])reader["profielfoto"] : null;
            RegDatum = Convert.ToDateTime(reader["regdatum"]);
            IsAdmin = Convert.ToByte(reader["isadmin"]);
        }

        #endregion

        #region Methoden

        public static List<Persoon> GetAll()
        {
            List<Persoon> personen = new List<Persoon>();
            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                SqlCommand comm = new SqlCommand("SELECT * FROM PERSOON", conn);
                SqlDataReader reader = comm.ExecuteReader();
                while (reader.Read()) personen.Add(new Persoon(reader));
            }
            return personen;
        }

        public static Persoon GetById(int id)
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();

                SqlCommand comm = new SqlCommand("SELECT * FROM PERSOON WHERE ID = @parID", conn);
                comm.Parameters.AddWithValue("@parID", id);
                SqlDataReader reader = comm.ExecuteReader();

                if (!reader.Read()) return null;
                return new Persoon(reader);
            }
        }

        // Gevonden met chatGPT
        public static string HashPaswoord(string password)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(password));

                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

        // Geef persoon door wanneer een correcte login en zijn paswoord doorgegeven zijn
        public static Persoon Logs(string login, string paswoord)
        {
            string hashedPaswoord = HashPaswoord(paswoord);
            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();

                SqlCommand comm = new SqlCommand("SELECT * FROM PERSOON WHERE login = @login AND paswoord = @paswoord", conn);
                comm.Parameters.AddWithValue("@login", login);
                comm.Parameters.AddWithValue("@paswoord", hashedPaswoord);
                SqlDataReader reader = comm.ExecuteReader();

                if (!reader.Read()) return null;
                return new Persoon(reader);
            }
        }

        public int InsertInDb()
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();

                SqlCommand comm = new SqlCommand(
                    "INSERT INTO PERSOON(voornaam, achternaam, login, paswoord, profielfoto, regdatum, isadmin) " +
                    "output INSERTED.ID VALUES (@par1, @par2, @par3, @par4, @par5, @par6, @par7)", conn);

                comm.Parameters.AddWithValue("@par1", Voornaam);
                comm.Parameters.AddWithValue("@par2", Achternaam);
                comm.Parameters.AddWithValue("@par3", Login);
                comm.Parameters.AddWithValue("@par4", Paswoord);
                comm.Parameters.AddWithValue("@par5", Profielfoto == null ? DBNull.Value : Profielfoto);
                comm.Parameters.AddWithValue("@par6", RegDatum);
                comm.Parameters.AddWithValue("@par7", IsAdmin);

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
                    @"UPDATE PERSOON
                    SET voornaam=@par1, achternaam=@par2, login=@par3, paswoord=@par4, profielfoto=@par5, regdatum=@par6, isadmin=@par7
                    WHERE ID = @parID", conn);

                comm.Parameters.AddWithValue("@parID", Id);
                comm.Parameters.AddWithValue("@par1", Voornaam);
                comm.Parameters.AddWithValue("@par2", Achternaam);
                comm.Parameters.AddWithValue("@par3", Login);
                comm.Parameters.AddWithValue("@par4", Paswoord);
                comm.Parameters.AddWithValue("@par5", Profielfoto == null ? DBNull.Value : Profielfoto);
                comm.Parameters.AddWithValue("@par6", RegDatum);
                comm.Parameters.AddWithValue("@par7", IsAdmin);

                comm.ExecuteNonQuery();
            }
        }

        public void DeleteFromDb()
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();

                int persoonId = this.Id;

                // Stap 1: Delete alle DEELNAME waar persoon_id is gebruikt
                SqlCommand deleteDeelnameByPersoonCommand = new SqlCommand("DELETE FROM DEELNAME WHERE persoon_id = @persoonId", conn);
                deleteDeelnameByPersoonCommand.Parameters.AddWithValue("@persoonId", persoonId);
                deleteDeelnameByPersoonCommand.ExecuteNonQuery();

                // Stap 2: Delete alle DEELNAME aan een activiteit dat dit persoon heeft georganiseerd
                SqlCommand deleteDeelnameByActiviteitCommand = new SqlCommand("DELETE FROM DEELNAME WHERE activiteit_id IN (SELECT id FROM ACTIVITEIT WHERE organisator_id = @persoonId)", conn);
                deleteDeelnameByActiviteitCommand.Parameters.AddWithValue("@persoonId", persoonId);
                deleteDeelnameByActiviteitCommand.ExecuteNonQuery();

                // Stap 3: Delete de ACTIVITEITEN waar organisator_id = persoonId
                SqlCommand deleteActiviteitCommand = new SqlCommand("DELETE FROM ACTIVITEIT WHERE organisator_id = @persoonId", conn);
                deleteActiviteitCommand.Parameters.AddWithValue("@persoonId", persoonId);
                deleteActiviteitCommand.ExecuteNonQuery();

                // Stap 4: Uiteindelijk delete de persoon nu dat het niet meer gebruikt is als foreign key
                SqlCommand deletePersoonCommand = new SqlCommand("DELETE FROM PERSOON WHERE id = @persoonId", conn);
                deletePersoonCommand.Parameters.AddWithValue("@persoonId", persoonId);
                deletePersoonCommand.ExecuteNonQuery();
            }
        }

        #endregion

        #region Override ToString

        public override string ToString() { return $"{Voornaam} {Achternaam}"; }

        #endregion
    }
}
