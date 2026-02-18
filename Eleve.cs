using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HNI_TPmoyennes
{
    class Eleve
    {
        public string prenom { get; set; }
        public string nom { get; set; }

        public List<Note> notes { get; set; }

        public Eleve(string prenom, string nom)
        {
            this.prenom = prenom;
            this.nom = nom;
            notes = new List<Note>();
        }

        private const int MAX_NOTES = 200;

        public void ajouterNote(Note note)
        {
            if (notes.Count <= MAX_NOTES)
            {
                notes.Add(note);
            }
        }

        public float moyenneMatiere(int matiere)
        {
            float somme = 0;
            int compteur = 0;
            foreach (Note n in notes)
            {
                if (n.matiere == matiere)
                {
                    somme += n.note;
                    compteur++;
                }
            }
            if (compteur == 0) return 0;
            return (float)Math.Floor((somme / compteur) * 100) / 100;
        }

        public float moyenneGeneral()
        {
            List<int> matieresDistinctes = new List<int>();

            foreach (Note note in notes)
            {
                if (!matieresDistinctes.Contains(note.matiere))
                {
                    matieresDistinctes.Add(note.matiere);
                }
            }

            if (matieresDistinctes.Count == 0)
                return 0;

            float sommeMoyennes = 0;

            foreach (int matiere in matieresDistinctes)
            {
                sommeMoyennes += moyenneMatiere(matiere);
            }

            float moyenneGenerale = sommeMoyennes / matieresDistinctes.Count;

            return (float)Math.Floor(moyenneGenerale * 100) / 100;
        }
    }
}
