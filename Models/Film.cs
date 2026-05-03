namespace TP_MODUL10_NIM.Models
{
    public class Film
    {
        public int Id { get; set; } 
        public string Judul { get; set; } = string.Empty;
        public string Sutradara { get; set; } = string.Empty;
        public string Tahun { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public string Rating { get; set; } = string.Empty;
    }
}