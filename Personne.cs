using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    internal class Personne
    {
        public int Id { get; set; }
        public string Prenom { get; set; }
        public string Nom { get; set; }
        public int Age { get; set; }
        public string Sexe { get; set; }
        public string Langue { get; set; }
        public string Classe { get; set; }

        public Personne(int id, string prenom, string nom, int age, string sexe, string langue, string classe)
        {
            Id = id;
            Prenom = prenom;
            Nom = nom;
            Age = age;
            Sexe = sexe;
            Langue = langue;
            Classe = classe;
        }

        public Personne()
        {
        }

        public override string ToString()
        {
            return base.ToString();
        }
    }
}
