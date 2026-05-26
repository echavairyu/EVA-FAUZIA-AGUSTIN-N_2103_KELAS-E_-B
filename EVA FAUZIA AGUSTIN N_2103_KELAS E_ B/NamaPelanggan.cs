using System;
using System.Collections.Generic;
using System.Text;

namespace EVA_FAUZIA_AGUSTIN_N_2103_KELAS_E__B
{
    internal class NamaPelanggan
    
    {
        public abstract class Pesananan 
        {
            private string _NamaPelanggan;
            private int _NomorAntrian;
            private string _MenuKopi;

            public string NamaPelanggan
            {
                get { return _NamaPelanggan; }
                set
                {
                    if (string.IsNullOrWhiteSpace(_NamaPelanggan))
                    {
                        Console.WriteLine("nama pengguna tidak boleh kosong");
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
                        Console.WriteLine("Nomor Antrian tidak boleh 0");
                    }
                    _Nomor Antrian = value;
                }
            }

            public string MenuKopi
            {
                get { return _MenuKopi; }
                set
                {
                    if (string.IsNullOrWhiteSpace(_MenuKopi))
                    {
                        Console.WriteLine("nama pengguna tidak boleh kosong");
                    }
                    _MenuKopi = value;
                }
            }

            public virtual void TampilkanInfo()
            {
                Console.WriteLine($"Pelanggan: {NamaPelanggan} | ID: {NomorAntrian} | Kopi: {MenuKopi}");
            }

            public PesananKopi(string NamaPelanggan, int NomorAntrian, string MenuKopi)
            {
                this._NamaPelanggan = NamaPelanggan;
                this._NomorAntrian = NomorAntrian;
                this._MenuKopi = MenuKopi;
            }

            public abstract int hitungTotalBayar(int jumlahCup, int hargaPercup, int biayaKemasan);
        }
    }
}
}
