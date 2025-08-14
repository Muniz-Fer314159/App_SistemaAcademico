using SistemaAcademicoProjetoMarcal.Models;
using SQLite;


namespace SistemaAcademicoProjetoMarcal.Helpers
{
    public class SqliteDataBaseHelpers
    {
        readonly SQLiteAsyncConnection _connection;

        public SqliteDataBaseHelpers(string path)
        {
            _connection = new SQLiteAsyncConnection(path);

            _connection.CreateTableAsync<Curso>().Wait();
            _connection.CreateTableAsync<Periodo>().Wait();
            _connection.CreateTableAsync<Disciplina>().Wait();
        }

        // Periodo
        public Task<int> InsertPeriodo(Periodo p)
        {
            return _connection.InsertAsync(p);
        }

        public async Task<int> UpdatePeriodo(Periodo p)
        {
            string sql = "UPDATE Periodo SET Pernome=?, Persigla=? WHERE Perid=?";
            return await _connection.ExecuteAsync(sql, p.Pernome, p.Persigla, p.Perid);
        }

        public Task<int> DeletePeriodo(int Perid)
        {
            string sql = "DELETE FROM Periodo WHERE Perid=?";
            return _connection.ExecuteAsync(sql, Perid);
        }

        public Task<List<Periodo>> GetAllPeriodo()
        {
            return _connection.Table<Periodo>().ToListAsync();
        }

        public Task<List<Periodo>> SearchPeriodo(string p)
        {
            string sql = "SELECT * FROM Periodo WHERE Pernome LIKE ?";
            return _connection.QueryAsync<Periodo>(sql, "%" + p + "%");
        }

        // Curso
        public Task<int> InsertCurso(Curso c)
        {
            return _connection.InsertAsync(c);
        }

        public async Task<int> UpdateCurso(Curso c)
        {
            string sql = "UPDATE Curso SET Curnome=?, Cursigla=? WHERE Curid=?";
            return await _connection.ExecuteAsync(sql, c.Curnome, c.Cursigla, c.Curid);
        }

        public async Task<int> DeleteCurso(int Curid)
        {
            string sql = "DELETE FROM Curso WHERE Curid=?";
            return await _connection.ExecuteAsync(sql, Curid);
        }
        public Task<List<Curso>> GetAllCursos()
        {
            return _connection.Table<Curso>().ToListAsync();
        }
        public Task<List<Curso>> SearchCursos(string c)
        {
            string sql = "SELECT * FROM Curso WHERE Curnome LIKE ?";
            return _connection.QueryAsync<Curso>(sql, "%" + c + "%");
        }

        // Disciplina
        public Task<int> InsertDisciplina(Disciplina d)
        {
            return _connection.InsertAsync(d);
        }
        public async Task<int> UpdateDisciplina(Disciplina d)
        {
            string sql = "UPDATE Disciplina SET Disnome=?, Dissigla=?, DisObservacao=?, Curid=?, Curnome=? WHERE Disid=?";
            return await _connection.ExecuteAsync(sql, d.Disnome, d.Dissigla, d.DisObservacao, d.Curid,d.Curnome, d.Disid);
        }
        public async Task<int> DeleteDisciplina(int Disid)
        {
            string sql = "DELETE FROM Disciplina WHERE Disid=?";
            return await _connection.ExecuteAsync(sql, Disid);
        }
        public Task<List<Disciplina>> GetAllDisciplinas()
        {
            return _connection.Table<Disciplina>().ToListAsync();
        }
        public Task<List<Disciplina>> SearchDisciplinas(string d)
        {
            string sql = "SELECT * FROM Disciplina WHERE Disnome LIKE ?";
            return _connection.QueryAsync<Disciplina>(sql, "%" + d + "%");

        }
        public async Task<Curso> GetCursoById(int id)
        {
            return await _connection.Table<Curso>().Where(c => c.Curid == id).FirstOrDefaultAsync();

        }
        public async Task<Disciplina> GetDisciplinaById(int id)
        {
            return await _connection.Table<Disciplina>().Where(d => d.Disid == id).FirstOrDefaultAsync();
        }

        public Task<List<Disciplina>> GetAllDisciplinasCurso()
        {
            return _connection.Table<Disciplina>().ToListAsync();
        }

    }
}