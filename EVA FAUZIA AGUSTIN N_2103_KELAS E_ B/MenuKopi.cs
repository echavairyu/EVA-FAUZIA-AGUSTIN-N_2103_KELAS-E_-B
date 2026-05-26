using System;
using System.Collections.Generic;
using System.Text;

namespace EVA_FAUZIA_AGUSTIN_N_2103_KELAS_E__B
{
    internal class MenuKopi
    {
        public abstract class MenuKopi
        {
            private string _NamaPelanggan;
            private int _NomorPelanggan;
            private string _MenuKopi;

            public string NamaPelanggan
            {
                get { return _NamaPelanggan; }
                set
                {
                    if (string.IsNullOrWhiteSpace(_NamaPelanggan))
                    {
                        Console.WriteLine("nama pelanggan tidak boleh kosong");
                    }
                    _NamaPelanggan = value;
                }
            }

            public int NomorAntrian
            {
                get { return _NomorAntrian; }
                set
                {
                    if (value == 0)
                    {
                        Console.WriteLine("nomor antrian tidak boleh 0");
                    }
                    _NomorAntrian = value;
                }
            }

            public string MenuKopi
            {
                get { return MenuKopi; }
                set
                {
                    if (string.IsNullOrWhiteSpace(_MenuKopi))
                    {
                        Console.WriteLine("nama pelanggan tidak boleh kosong");
                    }
                    _MenuKopi = value;
                }
            }

            public virtual void TampilkanInfo()
            {
                Console.WriteLine($"Pembeli: {NamaPelanggan} | ID: {NomorAntrian} | Kopi: {MenuKopi}");
            }

            public PesananKopi(string NamaPelanggan, int NomorAntrian, string MenuKopi)
            {
                this._NamaPelanggan = NamaPelanggan;
                this._NomorAntrian = NomorAntrian;
                this._MenuKopi = MenuKopi;
            }

            public abstract int hitungTotalBayar(int jumlahCup, int hargaPerCup, int biayaKemasan);
        }
    }
}
}
