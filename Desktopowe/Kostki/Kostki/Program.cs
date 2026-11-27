namespace Kostki
{
    public static class Program
    {
        public static void Main(string[] args)
        {

        }
    }

    public class ZestawKosci
    {
        public static readonly int[] poprawneLiczbyScian = { 4, 6, 8, 10, 12, 20 };

        public int liczba_kosci;
        public int liczba_scian;
        public List<int> wyniki;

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

            }
        }
    }
}