using System;
using System.Collections.Generic;
using System.Text;

namespace EVA_FAUZIA_AGUSTIN_N_2103_KELAS_E__B
{
    internal class PesananDinein
        {
            public double _hargaPerCup;
            public double _biayaKemasan;

            public PesananDinein(string NamaPelanggan, int NomorAntrian, string MenuKopi, double hargaPerCup, double biayaKemasan) : base(NamaPelanggan, NomorAntrian, MenuKopi)
            {
                this._hargaPerCup = hargaPerCup;
                this._biayaKemasan = biayaKemasan;
            }

             PesananTakeaway: total = (jumlahCup × hargaPerCup) + biayaKemasan
            public override int hitungTotalBayar(int jumlahCup, int hargaPerCup, int biayaKemasan)
            {
                int total = 0;
                total = jumlahCup * hargaPerCup + biayaKemasan;
                return total;
            }
        }
    }
}
}
