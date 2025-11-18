using System;
using System.Collections.Generic;
using System.Text;

namespace esercizioDelgatiDue
{
    internal class CAllarme
    {
        CSensoreEsalazioniTossiche sensoreTossico;
        CSensoreTemperatura sensoreTemperatura;

        public CAllarme(CSensoreEsalazioniTossiche sensoreTossico, CSensoreTemperatura sensoreTemperatura)
        {
            this.sensoreTossico = sensoreTossico;
            this.sensoreTemperatura = sensoreTemperatura;
        }


    }
}
