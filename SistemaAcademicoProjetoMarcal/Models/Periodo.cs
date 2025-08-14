using SQLite;

namespace SistemaAcademicoProjetoMarcal.Models
{
    public class Periodo
    {
        [PrimaryKey, AutoIncrement]
        public int Perid { get; set; }
        public string Pernome { get; set; }
        public string Persigla { get; set; }
    }
}
