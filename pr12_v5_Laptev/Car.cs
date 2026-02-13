using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr12_v5_Laptev
{
    class Car
    {
        public int nomer { get; set; }
        public double ObBak { get; set; } = 50;
        public double Benzin { get; set; } = 0;
        public double Rashod { get; set; } = 8;
        public double Probeg { get; set; } = 0;

        public double Zapravka(double litrs)
        {
            double svobodno = ObBak - Benzin;
            if(litrs <= svobodno)
            {
                Benzin += litrs;
                return 0;
            } else
            {
                Benzin = ObBak;
                return litrs - svobodno;
            }
        }

        public string Ehat (double km)
        {
            double nado = (km / 100) * Rashod;
            if(nado <= Benzin)
            {
                Benzin -= nado;
                Probeg += km;
            } else
            {
                double skolko = (Benzin / Rashod) * 100;
                Probeg += skolko;
                Benzin = 0;
                return "Не доехали " + (km - skolko) + " км";
            }

            if (Probeg >= 1000 && (Probeg-km) < 1000)
            {
                Rashod += 0.1;
                return "Расход увеличился на 0.1. Поездка завершена";
            }
            return "Поездка завершена";
        }

        public bool isZapravka()
        {
            return Benzin < ObBak * 0.1;
        }

    }
}
