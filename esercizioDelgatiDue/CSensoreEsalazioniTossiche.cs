using System;
using System.Collections.Generic;
using System.Text;

namespace esercizioDelgatiDue
{
    internal class CSensoreEsalazioniTossiche : Sensore
    {

        public event EventHandler<string> ValoreSuperato;
        public CSensoreEsalazioniTossiche(string nome, double valoreMisurato, (double, double) soglia) : base(nome, valoreMisurato, soglia)
        {
            
        }


        public override void ControlloValore()
        {
            if (valoreMisurato > soglia.Item2)
            {
                ValoreSuperato?.Invoke(this, $"===ATTENZIONE===\n{nome} legge: {valoreMisurato} ppm");
            }
        }
    }
}
