namespace Kostki
{
    public static class Program
    {
        public static void Main(string[] args)
        {
            while(true){
                int liczbaKosci = 0;
                do
                {
                    Console.WriteLine("Podaj liczbę kości (1-10):");
                    if (!int.TryParse(Console.ReadLine(), out int odpowiedz))
                    {
                        Console.WriteLine("Niepoprawna liczba kości.");
                        continue;
                    }
                    if (odpowiedz >= 1 && odpowiedz <= 10)
                        liczbaKosci = odpowiedz;
                    else
                        Console.WriteLine("Niepoprawna liczba kości.");
                } while(liczbaKosci == 0);

                ZestawKosci zestaw = new ZestawKosci(liczbaKosci);
                List<int> wyniki = zestaw.rzuc();
                for(int i = 0; i < wyniki.Count; i++)
                    Console.WriteLine($"Kość {i + 1}: {wyniki[i]}");
                Console.WriteLine($"Suma oczek: {zestaw.suma_oczek()}");
                Console.WriteLine($"Suma punktów: {zestaw.policz_punkty()}");

                Console.WriteLine("Jeszcze raz? (t/n)");
                if(Console.ReadLine()!.ToLower() != "t")
                    break;
            }
        }
    }

    public class ZestawKosci
    {
        public static readonly int[] poprawneLiczbyScian = { 4, 6, 8, 10, 12, 20 };

        public int liczba_kosci { get; private set; }
        public int liczba_scian { get; private set; }
        public List<int> wyniki { get; private set; }

        public ZestawKosci(int liczba_kosci, int liczba_scian = 6)
        {
            if(liczba_kosci > 10 || liczba_kosci < 1 || !poprawneLiczbyScian.Contains(liczba_scian))
            {
                throw new ArgumentException();
            }

            this.liczba_kosci = liczba_kosci;
            this.liczba_scian = liczba_scian;
            this.wyniki = new List<int>();
        }

        public List<int> rzuc()
        {
            Random random = new Random();
            List<int> list = new List<int>();
            for(int i = 0; i < liczba_kosci; i++){
                list.Add(random.Next(1, liczba_scian + 1));
            }
            wyniki = list;
            return list;
        }

        public int suma_oczek()
        {
            int suma = 0;
            for(int i = 0; i < liczba_kosci; i++)
                suma += wyniki[i];
            return suma;
        }

        public Dictionary<int, int> histogram()
        {
            Dictionary<int, int> dict = new Dictionary<int, int>();
            foreach(int i in wyniki)
            {
                if (dict.TryGetValue(i, out int count))
                    dict[i] = ++count;
                else
                    dict[i] = 1;
            }
            return dict;
        }

        public int policz_punkty()
        {
            int suma = 0;
            Dictionary<int, int> liczniki = histogram();
            foreach(var kvp in liczniki)
            {
                if(kvp.Value > 1)
                    suma += kvp.Key * kvp.Value;
            }
            return suma;    
        }
    }
}