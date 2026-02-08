namespace eserciziFunzioni
{
    internal class Program
    {
        static string acronimo(string frase)
        {
            string acronimo = " ";
            string[] dati = frase.Split(' ');

            for (int i = 0; i < dati.Length; i++)
            {
                dati[i] = dati[i].ToUpper();
                acronimo = acronimo + dati[i].Substring(0, 1);
            }
            return acronimo;
        }
           
            static void Main(string[] args)
            {
                Console.WriteLine("Progetto 1 eserciziFunzioni 08/02/2026");
                Console.WriteLine("Inserisci una frase:");
                string fraseUtente = Console.ReadLine();
                string risultatoAcronimo = acronimo(fraseUtente);
                Console.WriteLine("L'acronimo della frase inserita è: " + risultatoAcronimo);
            }
        
    }
}
