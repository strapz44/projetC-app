using System;
using MySql.Data.MySqlClient;

namespace projetC_app
{
    //  CLASS EMPLOYE
    public class Employe
    {
        private readonly int idEmploye;
        private readonly string type;
        private readonly string nom;
        private readonly string prenom;
        private readonly string mail;

        public Employe(int unId, string unType, string unNom, string unPrenom, string unMail)
        {
            idEmploye = unId;
            type = unType;
            nom = unNom;
            prenom = unPrenom;
            mail = unMail;
        }

        public Employe(string unType, string unNom, string unPrenom, string unMail)
        {
            type = unType;
            nom = unNom;
            prenom = unPrenom;
            mail = unMail;
        }

        public int IdEmploye => idEmploye;
        public string TypeEmploye => type;
        public string Nom => nom;
        public string Prenom => prenom;
        public string Mail => mail;
    }

    //  CLASS MATERIEL
    public class Materiel
    {
        private readonly int idMateriel;
        private readonly string nomMat;
        private readonly string type;
        private readonly DateTime dateAchat;
        private readonly string description;
        private readonly int idEmploye;

        public Materiel(int unId, string unNomMat, string unType, DateTime uneDate,
                        string uneDescription, int unIdEmploye)
        {
            idMateriel = unId;
            nomMat = unNomMat;
            type = unType;
            dateAchat = uneDate;
            description = uneDescription;
            idEmploye = unIdEmploye;
        }

        public Materiel(string unNomMat, string unType, DateTime uneDate,
                        string uneDescription, int unIdEmploye)
        {
            nomMat = unNomMat;
            type = unType;
            dateAchat = uneDate;
            description = uneDescription;
            idEmploye = unIdEmploye;
        }

        public int IdMateriel => idMateriel;
        public string NomMat => nomMat;
        public string TypeMat => type;
        public DateTime DateAchat => dateAchat;
        public string Description => description;
        public int IdEmploye => idEmploye;
    }

    //  CLASS INCIDENT
    public class Incident
    {
        private readonly int idIncident;
        private readonly string type;
        private readonly DateTime date;
        private readonly string description;
        private readonly string etat;

        private readonly int idMateriel;
        private readonly int idEmployeDeclare;
        private readonly int? idEmployeCharge;

        public Incident(int unId, string unType, DateTime uneDate, string uneDesc,
                        string unEtat, int unIdMateriel, int unIdDeclare, int? unIdCharge)
        {
            idIncident = unId;
            type = unType;
            date = uneDate;
            description = uneDesc;
            etat = unEtat;
            idMateriel = unIdMateriel;
            idEmployeDeclare = unIdDeclare;
            idEmployeCharge = unIdCharge;
        }

        public Incident(string unType, DateTime uneDate, string uneDesc,
                        string unEtat, int unIdMateriel, int unIdDeclare)
        {
            type = unType;
            date = uneDate;
            description = uneDesc;
            etat = unEtat;
            idMateriel = unIdMateriel;
            idEmployeDeclare = unIdDeclare;
            idEmployeCharge = null;
        }

        public int IdIncident => idIncident;
        public string TypeIncident => type;
        public DateTime DateIncident => date;
        public string Description => description;
        public string Etat => etat;
        public int IdMateriel => idMateriel;
        public int IdEmployeDeclare => idEmployeDeclare;
        public int? IdEmployeCharge => idEmployeCharge;
    }
}