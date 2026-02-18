using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HNI_TPmoyennes
{
    class Classe
    {
        public string nomClasse { get; set; }
        public List<Eleve> eleves { get; set; }
        public List<string> matieres { get; set; }

        public Classe(string nom)
        {
            nomClasse = nom;
            eleves = new List<Eleve>();
            matieres = new List<string>();
        }

        public void ajouterEleve(string prenom, string nom)
        {
            if (eleves.Count <= 30)
            {
                eleves.Add(new Eleve(prenom, nom));
            }
        }

        public void ajouterMatiere(string nom)
        {
            if (matieres.Count <= 10)
            {
                matieres.Add(nom);
            }
        }

        public float moyenneMatiere(int matiere)
        {
            if (eleves.Count == 0) return 0;
            float sommeMoyenne = 0;
            foreach (Eleve eleve in eleves)
            {
                sommeMoyenne += eleve.moyenneMatiere(matiere);
            }
            return (float)Math.Floor((sommeMoyenne / eleves.Count) * 100) / 100;
        }

        public float moyenneGeneral()
        {
            if (matieres.Count == 0) return 0;
            float sommeGeneral = 0;
            for (int i = 0; i < matieres.Count; i++)
            {
                sommeGeneral += moyenneMatiere(i);
            }
            return (float)Math.Floor((sommeGeneral / matieres.Count) * 100) / 100;
        }
    }
}



