namespace es24._6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("inserisci quanti amici hai");
            int nAmici;
            while (!int.TryParse(Console.ReadLine(), out nAmici) || nAmici <= 0)
            {
                Console.WriteLine("input non valido, riprova");
            }
            Amico[] amici = new Amico[nAmici];
            for(int i = 0; i < nAmici; i++)
            {
                Console.WriteLine($"inserisci i dati dell'amico {i + 1} separati da virgola (nome,cognome,indirizzo,numero di telefono,email)");
                string input = Console.ReadLine();
                while (!Amico.TryParse(input, out amici[i]))
                {
                    Console.WriteLine("input non valido, riprova");
                    input = Console.ReadLine();
                }
            }
            Console.WriteLine("Ecco i tuoi amici:");
            foreach (var amico in amici)
            {
                Console.WriteLine(amico);
            }
        }
    }
}
