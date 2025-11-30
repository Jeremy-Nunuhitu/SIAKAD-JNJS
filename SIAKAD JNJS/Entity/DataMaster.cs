using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIAKAD_JNJS.Entity
{
    public class DataMaster
    {
        public  List<Mahasiswa> ListMahasiswa{ get; set; }
        public  List<Admin> ListAdmin { get; set; }
        public  List<Matakuliah> ListMatakuliah { get; set; }
        public  List<Prodi> ListProdi { get; set; }
        public  List<Semester> ListSemester { get; set; }
        public  List<KelasKuliah> ListKelaskuliah { get; set; }
        public  List<Nilai> ListNilai { get; set; }
        public  List<Dosen> ListDosen { get; set; }

        public DataMaster() {

            ListAdmin = [];
            ListDosen = [];
            ListKelaskuliah = [];
            ListMatakuliah = [];
            ListProdi = [];
            ListSemester = [];
            ListNilai = [];
            ListMahasiswa = [];
        
        }

        public void isidataawal()
        {
            ListMahasiswa.Add(new Mahasiswa("Faiz Majid", "2406080039", "00001", 2024, true, new DateTime(2006, 12, 6)));
            ListMahasiswa.Add(new Mahasiswa("Fikri Akmal", "2406080040", "00001", 2024, true, new DateTime(2004, 5, 12)));
            ListMahasiswa.Add(new Mahasiswa("Muhammad H. Riyanto", "2406080086", "00001", 2024, true, new DateTime(2006, 4, 28)));
            ListMahasiswa.Add(new Mahasiswa("Jeremy G. Samosir", "2406080045", "00001", 2024, true, new DateTime(2007, 5, 9)));
            ListMahasiswa.Add(new Mahasiswa("Jeremy N. Nunuhitu", "2406080046", "00001", 2024, true, new DateTime(2007, 1, 30)));
            ListMahasiswa.Add(new Mahasiswa("Johandri L.J. Rihi", "2406080018", "00001", 2024, true, new DateTime(2006, 1, 30)));
            ListMahasiswa.Add(new Mahasiswa("Tono Dummy", "2406080099", "00001", 2024, true, new DateTime(2001, 11, 22)));

            ListMahasiswa.Add(new Mahasiswa("Andi Bio", "2406020001", "00002", 2024, true, new DateTime(2003, 11, 22)));
            ListMahasiswa.Add(new Mahasiswa("Putri Bio", "2306020002", "00002", 2023, false, new DateTime(2004, 9, 12)));
            ListMahasiswa.Add(new Mahasiswa("Putra Bio", "2406020003", "00002", 2024, true, new DateTime(2005, 2, 12)));
            ListMahasiswa.Add(new Mahasiswa("Pata Bino", "2406020004", "00002", 2024, true, new DateTime(2007, 4, 20)));
            ListMahasiswa.Add(new Mahasiswa("Jani Bolu", "2406020005", "00002", 2024, false, new DateTime(2005, 4, 2)));

            ListMahasiswa.Add(new Mahasiswa("Putri Fisik", "2206030001", "00003", 2022, false, new DateTime(2004, 9, 12)));
            ListMahasiswa.Add(new Mahasiswa("Putra Fisia", "2406030002", "00003", 2024, true, new DateTime(2006, 7, 3)));
            ListMahasiswa.Add(new Mahasiswa("Tono Ando", "2306030003", "00003", 2023, true, new DateTime(2005, 5, 3)));
            ListMahasiswa.Add(new Mahasiswa("Toni Andi", "2306030004", "00003", 2023, true, new DateTime(2005, 8, 5)));
            ListMahasiswa.Add(new Mahasiswa("Soni Alami", "2406030004", "00003", 2024, true, new DateTime(2005, 8, 5)));

            ListMahasiswa.Add(new Mahasiswa("Toni Kimi", "2406040001", "00004", 2024, true, new DateTime(2005, 5, 9)));
            ListMahasiswa.Add(new Mahasiswa("Doni Kimia", "2406040002", "00004", 2024, true, new DateTime(2006, 8, 15)));
            ListMahasiswa.Add(new Mahasiswa("Putri Kimi", "2406040003", "00004", 2024, false, new DateTime(2005, 8, 7)));
            ListMahasiswa.Add(new Mahasiswa("Kimi Nana", "2306040004", "00004", 2023, false, new DateTime(2006, 5, 27)));
            ListMahasiswa.Add(new Mahasiswa("Panto Kizi", "2406040005", "00004", 2024, true, new DateTime(2005, 8, 5)));



            ListMatakuliah.Add(new Matakuliah("00101", "STRUKTUR DATA", "00001", 3));
            ListMatakuliah.Add(new Matakuliah("00102", "KALKULUS", "00001", 3));
            ListMatakuliah.Add(new Matakuliah("00103", "ALGORITMA DAN PEMROGRAMAN", "00001", 3));
            ListMatakuliah.Add(new Matakuliah("00104", "BASIS DATA", "00001", 3));
            ListMatakuliah.Add(new Matakuliah("00105", "BAHASA INGGRIS", "00001", 2));
            ListMatakuliah.Add(new Matakuliah("00106", "PEMROGRAMAN BERBASIS OBJEK", "00001", 3));
            ListMatakuliah.Add(new Matakuliah("00107", "LOGIKA FUZZY", "00001", 3));
            ListMatakuliah.Add(new Matakuliah("00108", "BISNIS DIGITAL", "00001", 3));
            ListMatakuliah.Add(new Matakuliah("00109", "METODOLOGI PENELITIAN", "00001", 3));
            ListMatakuliah.Add(new Matakuliah("00110", "BASIS DATA", "00001", 3));
            ListMatakuliah.Add(new Matakuliah("00111", "MACHINE LEARNING", "00001", 3));
            ListMatakuliah.Add(new Matakuliah("00112", "KECERDASAN BUATAN", "00001", 3));


            ListMatakuliah.Add(new Matakuliah("00201", "BIOLOGI DASAR", "00002", 4));
            ListMatakuliah.Add(new Matakuliah("00202", "GENETIKA", "00002", 3));
            ListMatakuliah.Add(new Matakuliah("00203", "ANATOMI MANUSIA", "00002", 3));
            ListMatakuliah.Add(new Matakuliah("00204", "KIMIA ORGANIK", "00002", 3));
            ListMatakuliah.Add(new Matakuliah("00205", "KIMIA DASAR", "00002", 3));
            ListMatakuliah.Add(new Matakuliah("00206", "STRUKTUR DAN FUNGSI HEWAN", "00002", 3));
            ListMatakuliah.Add(new Matakuliah("00207", "STRUKTUR DAN FUNGSI TUMBUHAN", "00002", 3));
            ListMatakuliah.Add(new Matakuliah("00208", "PRAKTIKUM BIOLOGI SEL", "00002", 3));
            ListMatakuliah.Add(new Matakuliah("00209", "MIKROBIOLOGI", "00002", 3));
            ListMatakuliah.Add(new Matakuliah("00210", "ZOOLOGI", "00002", 3));
            ListMatakuliah.Add(new Matakuliah("00211", "BIOKIMIA", "00002", 3));
            ListMatakuliah.Add(new Matakuliah("00212", "PRAKTIKUM FISIOLOGI HEWAN", "00002", 3));


            ListMatakuliah.Add(new Matakuliah("00301", "MATEMATIKA DASAR", "00003", 3));
            ListMatakuliah.Add(new Matakuliah("00302", "FISIKA ZAT PADAT", "00003", 3));
            ListMatakuliah.Add(new Matakuliah("00303", "ASTROLOGI", "00003", 3));
            ListMatakuliah.Add(new Matakuliah("00304", "TERMODINAMIKA", "00003", 3));
            ListMatakuliah.Add(new Matakuliah("00305", "FISIKA MODERN", "00003", 3));
            ListMatakuliah.Add(new Matakuliah("00306", "FISIKA STATISTIK", "00003", 3));
            ListMatakuliah.Add(new Matakuliah("00307", "FISIKA KUANTUM 1", "00003", 3));
            ListMatakuliah.Add(new Matakuliah("00308", "FISIKA KUANTUM 2", "00003", 3));
            ListMatakuliah.Add(new Matakuliah("00309", "FISIKA STATISTIK", "00003", 3));
            ListMatakuliah.Add(new Matakuliah("00310", "FISIKA INTI 1", "00003", 3));
            ListMatakuliah.Add(new Matakuliah("00311", "ELEKTRONIKA DASAR", "00003", 3));


            ListMatakuliah.Add(new Matakuliah("004001", "PENGANTAR KOMPUTASI KIMIA", "00004", 3));
            ListMatakuliah.Add(new Matakuliah("004002", "KIMIA DASAR 1", "00004", 3));
            ListMatakuliah.Add(new Matakuliah("004003", "PRAKTIKUM KIMIA DASAR I", "00004", 3));
            ListMatakuliah.Add(new Matakuliah("004004", "BAHASA INGGRIS UNTUK KIMIA", "00004", 3));
            ListMatakuliah.Add(new Matakuliah("004005", "FISIKA UNTUK KIMIA", "00004", 3));
            ListMatakuliah.Add(new Matakuliah("004006", "KIMIA ANORGANIK 1", "00004", 3));
            ListMatakuliah.Add(new Matakuliah("004007", "KIMIA ORGANIK 1", "00004", 3));
            ListMatakuliah.Add(new Matakuliah("004008", "KIMIA FISIK 1", "00004", 3));
            ListMatakuliah.Add(new Matakuliah("004009", "KIMIA ANALITIK 1", "00004", 3));
            ListMatakuliah.Add(new Matakuliah("004010", "KIMIA ANALITIK 2", "00004", 3));
            ListMatakuliah.Add(new Matakuliah("004011", "BIOKIMIA 1", "00004", 3));


            ListProdi.Add(new Prodi("00001", "ILMU KOMPUTER", "ILKOM"));
            ListProdi.Add(new Prodi("00002", "BIOLOGI", "BIO"));
            ListProdi.Add(new Prodi("00003", "FISIKA", "FIS"));
            ListProdi.Add(new Prodi("00004", "KIMIA", "KIM"));


            ListSemester.Add(new Semester("20251", true));
            ListSemester.Add(new Semester("20241", true));
            ListSemester.Add(new Semester("20242", true));
            ListSemester.Add(new Semester("20231", true));
            ListSemester.Add(new Semester("20232", true));
            ListSemester.Add(new Semester("20181", false));
            ListSemester.Add(new Semester("20183", false));


            //ILKOM
            ListKelaskuliah.Add(new KelasKuliah("1001A", "20251", "00001", "00101", "STRUKTUR DATA A", 30, 29, "0102"));
            ListKelaskuliah.Add(new KelasKuliah("1001B", "20251", "00001", "00101", "STRUKTUR DATA B", 30, 28, "0102"));
            ListKelaskuliah.Add(new KelasKuliah("1001C", "20251", "00001", "00101", "STRUKTUR DATA C", 30, 27, "0102"));
            ListKelaskuliah.Add(new KelasKuliah("1002A", "20251", "00001", "00102", "KALKULUS A", 3, 0, "0101"));
            ListKelaskuliah.Add(new KelasKuliah("1002B", "20251", "00001", "00102", "KALKULUS B", 3, 0, "0101"));
            ListKelaskuliah.Add(new KelasKuliah("1005A", "20242", "00001", "00101", "BAHASA INGGRIS A", 30, 29, "0103"));
            ListKelaskuliah.Add(new KelasKuliah("1005B", "20242", "00001", "00101", "BAHASA INGGRIS B", 25, 24, "0103"));
            ListKelaskuliah.Add(new KelasKuliah("1001A", "20241", "00001", "00101", "STRUKTUR DATA A", 30, 30, "0102"));

            // BIOLOGI
            ListKelaskuliah.Add(new KelasKuliah("2001A", "20251", "00002", "00201", "BIOLOGI DASAR A", 30, 30, "0202"));
            ListKelaskuliah.Add(new KelasKuliah("2001A", "20251", "00002", "00201", "BIOLOGI DASAR A", 30, 30, "0201"));
            ListKelaskuliah.Add(new KelasKuliah("2001B", "20251", "00002", "00201", "BIOLOGI DASAR B", 30, 28, "0202"));
            ListKelaskuliah.Add(new KelasKuliah("2002A", "20251", "00002", "00202", "GENETIKA A", 30, 27, "0203"));
            ListKelaskuliah.Add(new KelasKuliah("2003A", "20251", "00002", "00203", "ANATOMI MANUSIA A", 30, 30, "0204"));
            ListKelaskuliah.Add(new KelasKuliah("2004A", "20251", "00002", "00204", "KIMIA ORGANIK A", 30, 29, "0205"));
            ListKelaskuliah.Add(new KelasKuliah("2005A", "20251", "00002", "00205", "KIMIA DASAR A", 30, 30, "0206"));
            ListKelaskuliah.Add(new KelasKuliah("2006A", "20251", "00002", "00206", "STRUKTUR DAN FUNGSI HEWAN A", 30, 25, "0207"));
            ListKelaskuliah.Add(new KelasKuliah("2007A", "20251", "00002", "00207", "STRUKTUR DAN FUNGSI TUMBUHAN A", 30, 24, "0201"));
            ListKelaskuliah.Add(new KelasKuliah("2008A", "20251", "00002", "00208", "PRAKTIKUM BIOLOGI SEL A", 25, 25, "0202"));
            ListKelaskuliah.Add(new KelasKuliah("2009A", "20251", "00002", "00209", "MIKROBIOLOGI A", 30, 27, "0203"));
            ListKelaskuliah.Add(new KelasKuliah("2010A", "20251", "00002", "00210", "ZOOLOGI A", 30, 28, "0204"));
            ListKelaskuliah.Add(new KelasKuliah("2011A", "20251", "00002", "00211", "BIOKIMIA A", 30, 29, "0205"));

            // FISIKA
            ListKelaskuliah.Add(new KelasKuliah("3001A", "20251", "00003", "00301", "MATEMATIKA DASAR A", 30, 30, "0301"));
            ListKelaskuliah.Add(new KelasKuliah("3002A", "20251", "00003", "00302", "FISIKA ZAT PADAT A", 30, 28, "0302"));
            ListKelaskuliah.Add(new KelasKuliah("3003A", "20251", "00003", "00303", "ASTROLOGI A", 30, 25, "0303"));
            ListKelaskuliah.Add(new KelasKuliah("3004A", "20251", "00003", "00304", "TERMODINAMIKA A", 30, 29, "0304"));
            ListKelaskuliah.Add(new KelasKuliah("3005A", "20251", "00003", "00305", "FISIKA MODERN A", 30, 30, "0305"));
            ListKelaskuliah.Add(new KelasKuliah("3006A", "20251", "00003", "00306", "FISIKA STATISTIK A", 30, 26, "0306"));
            ListKelaskuliah.Add(new KelasKuliah("3007A", "20251", "00003", "00307", "FISIKA KUANTUM 1 A", 30, 24, "0307"));
            ListKelaskuliah.Add(new KelasKuliah("3008A", "20251", "00003", "00308", "FISIKA KUANTUM 2 A", 30, 23, "0302"));
            ListKelaskuliah.Add(new KelasKuliah("3009A", "20251", "00003", "00309", "FISIKA STATISTIK B", 30, 22, "0303"));
            ListKelaskuliah.Add(new KelasKuliah("3010A", "20251", "00003", "00310", "FISIKA INTI 1 A", 30, 21, "0304"));
            ListKelaskuliah.Add(new KelasKuliah("3011A", "20251", "00003", "00311", "ELEKTRONIKA DASAR A", 30, 28, "0305"));

            //KIMIA
            ListKelaskuliah.Add(new KelasKuliah("4001A", "20251", "00004", "00401", "PENGANTAR KOMPUTASI KIMIA A", 30, 30, "0402"));
            ListKelaskuliah.Add(new KelasKuliah("4001A", "20251", "00004", "004001", "PENGANTAR KOMPUTASI KIMIA A", 30, 30, "0401"));
            ListKelaskuliah.Add(new KelasKuliah("4002A", "20251", "00004", "004002", "KIMIA DASAR 1 A", 30, 29, "0402"));
            ListKelaskuliah.Add(new KelasKuliah("4003A", "20251", "00004", "004003", "PRAKTIKUM KIMIA DASAR I A", 25, 25, "0403"));
            ListKelaskuliah.Add(new KelasKuliah("4004A", "20251", "00004", "004004", "BAHASA INGGRIS UNTUK KIMIA A", 30, 27, "0404"));
            ListKelaskuliah.Add(new KelasKuliah("4005A", "20251", "00004", "004005", "FISIKA UNTUK KIMIA A", 30, 26, "0405"));
            ListKelaskuliah.Add(new KelasKuliah("4006A", "20251", "00004", "004006", "KIMIA ANORGANIK 1 A", 30, 30, "0406"));
            ListKelaskuliah.Add(new KelasKuliah("4007A", "20251", "00004", "004007", "KIMIA ORGANIK 1 A", 30, 28, "0407"));
            ListKelaskuliah.Add(new KelasKuliah("4008A", "20251", "00004", "004008", "KIMIA FISIK 1 A", 30, 29, "0401"));
            ListKelaskuliah.Add(new KelasKuliah("4009A", "20251", "00004", "004009", "KIMIA ANALITIK 1 A", 30, 28, "0402"));
            ListKelaskuliah.Add(new KelasKuliah("4010A", "20251", "00004", "004010", "KIMIA ANALITIK 2 A", 30, 27, "0403"));
            ListKelaskuliah.Add(new KelasKuliah("4011A", "20251", "00004", "004011", "BIOKIMIA 1 A", 30, 29, "0404"));

            ListNilai.Add(new Nilai("2406080046", "1001A", "00101", "STRUKTUR DATA", 3, 85, "A"));
            ListNilai.Add(new Nilai("2406080046", "1002A", "00101", "KALKULUS", 3, 89, "A"));
            ListNilai.Add(new Nilai("2406080046", "1005B", "00101", "BAHASA INGGRIS", 2, 92, "A"));
            
            ListNilai.Add(new Nilai("2406080045", "1001A", "00101", "STRUKTUR DATA", 3, 80, "A"));
            ListNilai.Add(new Nilai("2406080045", "1002A", "00101", "KALKULUS", 3, 95, "A"));
            ListNilai.Add(new Nilai("2406080045", "1005B", "00101", "BAHASA INGGRIS", 2, 98, "A"));
            // BIOLOGI
            ListNilai.Add(new Nilai("2406020001", "2001A", "00201", "BIOLOGI DASAR", 3, 84, "A"));
            ListNilai.Add(new Nilai("2406020001", "2002A", "00202", "GENETIKA", 3, 77, "A-"));
            ListNilai.Add(new Nilai("2306020002", "2003A", "00203", "ANATOMI MANUSIA", 3, 72, "B"));
            ListNilai.Add(new Nilai("2306020002", "2004A", "00204", "KIMIA ORGANIK", 3, 88, "A"));
            ListNilai.Add(new Nilai("2406020003", "2005A", "00205", "KIMIA DASAR", 3, 91, "A"));
            ListNilai.Add(new Nilai("2406020003", "2001A", "00201", "BIOLOGI DASAR", 3, 68, "B-"));
            ListNilai.Add(new Nilai("2406020004", "2002A", "00202", "GENETIKA", 3, 74, "AB"));
            ListNilai.Add(new Nilai("2406020004", "2003A", "00203", "ANATOMI MANUSIA", 3, 82, "A"));
            ListNilai.Add(new Nilai("2406020005", "2004A", "00204", "KIMIA ORGANIK", 3, 65, "C+"));
            ListNilai.Add(new Nilai("2406020005", "2005A", "00205", "KIMIA DASAR", 3, 79, "A-"));

            // FISIKA 
            ListNilai.Add(new Nilai("2206030001", "3001A", "00301", "MATEMATIKA DASAR", 3, 88, "A"));
            ListNilai.Add(new Nilai("2206030001", "3002A", "00302", "FISIKA ZAT PADAT", 3, 71, "B"));
            ListNilai.Add(new Nilai("2406030002", "3004A", "00304", "TERMODINAMIKA", 3, 92, "A"));
            ListNilai.Add(new Nilai("2406030002", "3001A", "00301", "MATEMATIKA DASAR", 3, 76, "B+"));
            ListNilai.Add(new Nilai("2306030003", "3005A", "00305", "FISIKA MODERN", 3, 81, "A"));
            ListNilai.Add(new Nilai("2306030003", "3002A", "00302", "FISIKA ZAT PADAT", 3, 67, "B-"));
            ListNilai.Add(new Nilai("2306030004", "3007A", "00307", "FISIKA KUANTUM 1", 3, 73, "B"));
            ListNilai.Add(new Nilai("2306030004", "3004A", "00304", "TERMODINAMIKA", 3, 85, "A"));
            ListNilai.Add(new Nilai("2406030004", "3005A", "00305", "FISIKA MODERN", 3, 64, "C+"));
            ListNilai.Add(new Nilai("2406030004", "3001A", "00301", "MATEMATIKA DASAR", 3, 79, "A-"));

            // KIMIA 
            ListNilai.Add(new Nilai("2406040001", "4001A", "00401", "PENGANTAR KOMPUTASI KIMIA", 3, 87, "A"));
            ListNilai.Add(new Nilai("2406040001", "4002A", "004002", "KIMIA DASAR 1", 3, 82, "A"));
            ListNilai.Add(new Nilai("2406040001", "4003A", "004003", "PRAKTIKUM KIMIA DASAR I", 1, 78, "A-"));
            ListNilai.Add(new Nilai("2406040002", "4006A", "004006", "KIMIA ANORGANIK 1", 3, 93, "A"));
            ListNilai.Add(new Nilai("2406040002", "4001A", "00401", "PENGANTAR KOMPUTASI KIMIA", 3, 75, "B+"));
            ListNilai.Add(new Nilai("2406040002", "4007A", "004007", "KIMIA ORGANIK 1", 3, 70, "B-"));
            ListNilai.Add(new Nilai("2406040003", "4002A", "004002", "KIMIA DASAR 1", 3, 69, "B-"));
            ListNilai.Add(new Nilai("2406040003", "4003A", "004003", "PRAKTIKUM KIMIA DASAR I", 1, 90, "A"));
            ListNilai.Add(new Nilai("2406040003", "4008A", "004008", "KIMIA FISIK 1", 3, 83, "A"));
            ListNilai.Add(new Nilai("2306040004", "4007A", "004007", "KIMIA ORGANIK 1", 3, 77, "A-"));
            ListNilai.Add(new Nilai("2306040004", "4006A", "004006", "KIMIA ANORGANIK 1", 3, 80, "A"));
            ListNilai.Add(new Nilai("2306040004", "4002A", "004002", "KIMIA DASAR 1", 3, 62, "C"));
            ListNilai.Add(new Nilai("2406040005", "4001A", "00401", "PENGANTAR KOMPUTASI KIMIA", 3, 85, "A"));
            ListNilai.Add(new Nilai("2406040005", "4008A", "004008", "KIMIA FISIK 1", 3, 74, "AB"));
            ListNilai.Add(new Nilai("2406040005", "4009A", "004009", "KIMIA ANALITIK 1", 3, 68, "B-"));


            //ILKOM
            ListDosen.Add(new Dosen("0101", "ADRIANA FANGIDAE", "00001", "AF"));
            ListDosen.Add(new Dosen("0102", "JUAN LEDOH", "00001", "JL"));
            ListDosen.Add(new Dosen("0103", "BERTHA DJAHI", "00001", "BD"));
            ListDosen.Add(new Dosen("0104", "CLARISSA PAH", "00001", "CP"));
            ListDosen.Add(new Dosen("0105", "MEITON BORU", "00001", "MB"));
            ListDosen.Add(new Dosen("0106", "TIWUK WIDIASTUTI", "00001", "TW"));
            ListDosen.Add(new Dosen("0107", "DERWIN SINA", "00001", "DS"));
            //BIOLOGI
            ListDosen.Add(new Dosen("0201", "MANGADAS GAOL", "00002", "MG"));
            ListDosen.Add(new Dosen("0202", "MARIA RUMA", "00002", "MR"));
            ListDosen.Add(new Dosen("0203", "JOICE BANA", "00002", "JB"));
            ListDosen.Add(new Dosen("0204", "FRANSISKUS DUAN", "00002", "FD"));
            ListDosen.Add(new Dosen("0205", "VINSENSIUS ATI", "00002", "VA"));
            ListDosen.Add(new Dosen("0206", "ALFRED DIMA", "00002", "AD"));
            ListDosen.Add(new Dosen("0207", "THERESIA BORO", "00002", "TB"));
            //FISIKA
            ListDosen.Add(new Dosen("0301", "BARTHOLOMEUS PASANGKA", "00001", "BP"));
            ListDosen.Add(new Dosen("0302", "FREDERIKA NGANA", "00001", "FN"));
            ListDosen.Add(new Dosen("0303", "HERY SIANTURI", "00001", "HS"));
            ListDosen.Add(new Dosen("0304", "JONSHON TARIGAN", "00001", "JT"));
            ListDosen.Add(new Dosen("0305", "JEHUNIAS TANESIB", "00001", "JT"));
            ListDosen.Add(new Dosen("0306", "LAURA LAPONO", "00001", "LL"));
            ListDosen.Add(new Dosen("0307", "ZAKARIAS NGARA", "00001", "ZN"));
            //KIMIA
            ListDosen.Add(new Dosen("0401", "FEBRI NITBANI", "00004", "FN"));
            ListDosen.Add(new Dosen("0402", "ANTONIUS OLA", "00004", "AO"));
            ListDosen.Add(new Dosen("0403", "REINNER LERRICK", "00004", "RL"));
            ListDosen.Add(new Dosen("0404", "PIUS OLA", "00004", "PO"));
            ListDosen.Add(new Dosen("0405", "LUTHER KADANG", "00004", "LK"));
            ListDosen.Add(new Dosen("0406", "HERMANIA WOGO", "00004", "HW"));
            ListDosen.Add(new Dosen("0407", "FIDELIS NITTI", "00004", "FN"));


            ListAdmin.Add(new Admin("admin-univ", "123", "univ"));
            ListAdmin.Add(new Admin("admin-prodi-ilmu-komputer", "123", "prod", "00001"));
            ListAdmin.Add(new Admin("admin-prodi-biologi", "123", "prod", "00002"));
            ListAdmin.Add(new Admin("admin-prodi-fisika", "123", "prod", "00003"));
            ListAdmin.Add(new Admin("admin-prodi-kimia", "123", "prod", "00004"));

        }
    }
}
