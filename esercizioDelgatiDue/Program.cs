namespace esercizioDelgatiDue
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Benvenuto nel sistema di controllo dei sensori!\n" +
                "Qui verranno registrate le anomalie dei sensori\n" +
                "Aggiungi il primo sensore di temperatura\n" +
                "Inserisci il nome: ");
            #region impostazione sensori
            string nomeTemp = Console.ReadLine();
            Console.WriteLine("Inserisci la temperatura massima: ");
            (double, double) sogliaTemp = (0, Convert.ToDouble(Console.ReadLine()));
            Console.WriteLine("Inserisci il nome del sensore di esalazioni tossiche: ");
            string nomeTossico = Console.ReadLine();
            Console.WriteLine("Inserisci la soglia massima di esalazioni tossiche (in ppm): ");
            (double, double) sogliaTossico = (0, Convert.ToDouble(Console.ReadLine()));
            #endregion

            CSensoreTemperatura sensoreTemperatura = new CSensoreTemperatura(nomeTemp, 0, sogliaTemp);
            CSensoreEsalazioniTossiche sensoreTossico = new CSensoreEsalazioniTossiche(nomeTossico, 0, sogliaTossico);

            int anomalie = 0;

            sensoreTemperatura.ValoreSuperato += (sender, e) =>
            {
                Console.WriteLine(e);
                anomalie++;
            };

            sensoreTossico.ValoreSuperato += (sender, e) =>
            {
                Console.WriteLine(e);
                anomalie++;
            };

            Random rnd = new Random();

            bool continua = true;
            while (continua)
            {
                CambiaTossicoMisurato(nomeTossico, sogliaTossico, sensoreTossico, rnd);
                CambiaTempMisurata(nomeTemp, sogliaTemp, sensoreTemperatura, rnd);

                sensoreTossico.ControlloValore();
                sensoreTemperatura.ControlloValore();

                System.Threading.Thread.Sleep(2000);

                Console.WriteLine("Vuoi continuare? (s per continuare, altro tasto per uscire)");
                var risposta = Console.ReadLine();
                if (risposta.ToLower() != "s")
                {
                    continua = false;
                }
            }

            Console.WriteLine("Programma terminato.\n" +
                $"Numero anomalie: {anomalie}");
        }

        static void CambiaTempMisurata(string nome, (double, double) soglia, CSensoreTemperatura sens, Random rnd)
        {
            double valoreMisurato = rnd.Next((int)soglia.Item1, (int)soglia.Item2 + 40);
            sens.valoreMisurato = valoreMisurato;
        }

        static void CambiaTossicoMisurato(string nome, (double, double) soglia, CSensoreEsalazioniTossiche sens, Random rnd)
        {
            double valoreMisurato = rnd.Next((int)soglia.Item1, (int)soglia.Item2 + 20);
            sens.valoreMisurato = valoreMisurato;
        }
    }
}
