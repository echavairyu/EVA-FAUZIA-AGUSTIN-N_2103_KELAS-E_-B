using System;
using System.Collections.Generic;
using System.Text;

namespace EVA_FAUZIA_AGUSTIN_N_2103_KELAS_E__B
{
    internal class NomorAntrian
    {
        public class NomorAntrian : PesananKopi
        {
            public List<RiwayatPembelian> riwayat = new List<RiwayatPembelian>();

            public string MenuKopi;
            public string tanggalBeli;
            public int TotalBayar;

            public RiwayatSewa(string namaPelanggan, int NomorPelangggan, string MenuKopi, string tanggalBeli, string jenisPembayaran) : base(NamaPelanggan, NomorAntrian, MenuKopi)
            {
                this.jenisPembayaran = jenisPembayaran;
                this.tanggalBeli = tanggalBeli;
            }

            public void TambahPesanan(int jumlahCup, int hargaPerCup, int biayaKemasan)
            {
                hitungTotalSewa(jumlahCup, hargaPerCup, biayaKemasan);
            }

            public void CetakRiwayat(int jumlahCup, int hargaPerCup, int biayaKemasan)
            {
                TampilkanInfo();
                Console.WriteLine($"Total Bayar: {hitungTotalBayar(jumlahCup, hargaPerCup, biayaKemasan)}");
                Console.WriteLine($"{jenisPembayaran} |  {jumlahCup} Hari | {tanggalBeli}");
            }

            public override int hitungTotalSewa(int jumlahCup, int hargaPerCup, int biayaKemasan)
            {
                int total = 0;
                total = jumlahCup * hargaPerCup + biayaKemasan;
                return total;
            }
        }
    }
}
}
