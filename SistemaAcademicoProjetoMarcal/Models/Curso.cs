using SQLite;

namespace SistemaAcademicoProjetoMarcal.Models
{
    public class Curso
    {
        [PrimaryKey, AutoIncrement]

        public int Curid { get; set; }
        public string Curnome { get; set; }
        public string Cursigla { get; set; }
        public string CurObservacao { get; set; }
    }
}
