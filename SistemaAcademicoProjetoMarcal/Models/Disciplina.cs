using SQLite;

namespace SistemaAcademicoProjetoMarcal.Models
{
    public class Disciplina
    {
        [PrimaryKey, AutoIncrement]

        public int Disid { get; set; }
        public string Disnome { get; set; }
        public string Dissigla { get; set; }
        public string DisObservacao { get; set; }
        public int Curid { get; set; }
        public string Curnome { get; set; }
    }
}
