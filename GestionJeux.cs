public class GestionJeux
{
    private List<JeuVideo> jeux = new List<JeuVideo>();
    public List<JeuVideo> GetJeuVideos()
        {
        return jeux;
        }
    //public List<JeuVideo> jeux = new List<JeuVideo>(){get; set;}

    // public GestionJeux()
    // {
    //     jeux = new List<JeuVideo>();
    // }
    public void AjoutJeux()
    {
        Console.WriteLine("Entrez le titre du jeu");
        string titre = Console.ReadLine();
        Console.WriteLine("Entrez le studio du jeu");
        string studio = Console.ReadLine();
        Console.WriteLine("Entrez le prix du jeu");
        int prix = int.Parse(Console.ReadLine());
        jeux.Add(new JeuVideo(titre, studio, prix));
    }
    // Ajouter un jeu
    public void AjouterJeu(JeuVideo jeu)
    {
        jeux.Add(jeu);
    }
    public void SupprimerJeu(JeuVideo j)
        {
         jeux.Remove(j);
        }
}