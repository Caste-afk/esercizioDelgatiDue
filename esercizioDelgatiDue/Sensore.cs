using System;
using System.Collections.Generic;
using System.Text;

namespace esercizioDelgatiDue
{
    abstract internal class Sensore
    {
        public event EventHandler<float> ValoreSuperato;

        public double valoreMisurato;
        protected (double, double) soglia;
        protected string nome;

        protected Sensore(string nome, double valoreMisurato, (double, double) soglia)
        {
            this.nome = nome;
            this.valoreMisurato = valoreMisurato;
            this.soglia = soglia;
        }

        public abstract void ControlloValore();


    }
}
