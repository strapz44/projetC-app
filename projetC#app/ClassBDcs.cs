using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace projetC_app
{
    internal class ClassBDcs
    {
        private static string connStr =
            "Server=127.0.0.1;Database=projetc;Uid=root;Password=;";

        // MATERIEL

        public static void AjouterMateriel(Materiel m)
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                MySqlCommand cmd = conn.CreateCommand();

                cmd.CommandText =
                    @"INSERT INTO materiel
                    (NomMat, DateAchat, ReferenceMat, Etat, IdEmploye)
                    VALUES (@nom, @date, @ref, @etat, @idEmp)";

                cmd.Parameters.AddWithValue("@nom", m.NomMat);
                cmd.Parameters.AddWithValue("@date", m.DateAchat);
                cmd.Parameters.AddWithValue("@ref", m.Description);
                cmd.Parameters.AddWithValue("@etat", m.TypeMat);
                cmd.Parameters.AddWithValue("@idEmp", m.IdEmploye);

                cmd.ExecuteNonQuery();
            }
        }

        public static List<Materiel> SelectMateriel()
        {
            List<Materiel> liste = new List<Materiel>();

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                MySqlCommand cmd = conn.CreateCommand();

                cmd.CommandText =
                    @"SELECT IdMateriel, NomMat, Etat, DateAchat, ReferenceMat, IdEmploye
                      FROM materiel";

                using (MySqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        liste.Add(new Materiel(
                            Convert.ToInt32(dr["IdMateriel"]),
                            dr["NomMat"].ToString(),
                            dr["Etat"].ToString(),
                            Convert.ToDateTime(dr["DateAchat"]),
                            dr["ReferenceMat"].ToString(),
                            Convert.ToInt32(dr["IdEmploye"])
                        ));
                    }
                }
            }
            return liste;
        }

        // ================= EMPLOYE =================

        public static void AjouterEmploye(Employe e)
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                MySqlCommand cmd = conn.CreateCommand();

                cmd.CommandText =
                    @"INSERT INTO employe
                    (type_employe, nom, prenom, mail)
                    VALUES (@type, @nom, @prenom, @mail)";

                cmd.Parameters.AddWithValue("@type", e.TypeEmploye);
                cmd.Parameters.AddWithValue("@nom", e.Nom);
                cmd.Parameters.AddWithValue("@prenom", e.Prenom);
                cmd.Parameters.AddWithValue("@mail", e.Mail);

                cmd.ExecuteNonQuery();
            }
        }

        public static List<Employe> SelectEmployes()
        {
            List<Employe> liste = new List<Employe>();

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                MySqlCommand cmd = conn.CreateCommand();

                cmd.CommandText =
                    @"SELECT Id_employe, type_employe, nom, prenom, mail
                      FROM employe";

                using (MySqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        liste.Add(new Employe(
                            Convert.ToInt32(dr["Id_employe"]),
                            dr["type_employe"].ToString(),
                            dr["nom"].ToString(),
                            dr["prenom"].ToString(),
                            dr["mail"].ToString()
                        ));
                    }
                }
            }
            return liste;
        }

        // ================= INCIDENT =================

        public static void AjouterIncident(Incident i)
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                MySqlCommand cmd = conn.CreateCommand();

                cmd.CommandText =
                    @"INSERT INTO incident
                    (type, date_decl, description, etat, Id_materiel, idDeclarant, idTechnicien)
                    VALUES (@type, @date, @desc, @etat, @mat, @dec, @tech)";

                cmd.Parameters.AddWithValue("@type", i.TypeIncident);
                cmd.Parameters.AddWithValue("@date", i.DateIncident);
                cmd.Parameters.AddWithValue("@desc", i.Description);
                cmd.Parameters.AddWithValue("@etat", i.Etat);
                cmd.Parameters.AddWithValue("@mat", i.IdMateriel);
                cmd.Parameters.AddWithValue("@dec", i.IdEmployeDeclare);
                cmd.Parameters.AddWithValue("@tech", (object)i.IdEmployeCharge ?? DBNull.Value);

                cmd.ExecuteNonQuery();
            }
        }

        public static List<Incident> SelectIncidents()
        {
            List<Incident> liste = new List<Incident>();

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                MySqlCommand cmd = conn.CreateCommand();

                cmd.CommandText =
                    @"SELECT Id_incident, type, date_decl, description, etat,
                             Id_materiel, idDeclarant, idTechnicien
                      FROM incident";

                using (MySqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        liste.Add(new Incident(
                            Convert.ToInt32(dr["Id_incident"]),
                            dr["type"].ToString(),
                            Convert.ToDateTime(dr["date_decl"]),
                            dr["description"].ToString(),
                            dr["etat"].ToString(),
                            Convert.ToInt32(dr["Id_materiel"]),
                            Convert.ToInt32(dr["idDeclarant"]),
                            dr["idTechnicien"] == DBNull.Value
                                ? (int?)null
                                : Convert.ToInt32(dr["idTechnicien"])
                        ));
                    }
                }
            }
            return liste;
        }
    }
}
