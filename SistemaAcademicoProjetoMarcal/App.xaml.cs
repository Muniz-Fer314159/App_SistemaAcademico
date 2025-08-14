using SistemaAcademicoProjetoMarcal.Helpers;

namespace SistemaAcademicoProjetoMarcal
{
    public partial class App : Application
    {
        static SqliteDataBaseHelpers _db;

        public static SqliteDataBaseHelpers Db
        {
            get
            {
                if (_db == null)
                {
                    string path = Path.Combine(
                        Environment.GetFolderPath(
                                Environment.SpecialFolder.LocalApplicationData),
                                    "banco_sqlite_syscepapp.db3");
                    _db = new SqliteDataBaseHelpers(path);
                }
                return _db;
            }
        }
        public App()
        {
            InitializeComponent();

            MainPage = new AppShell();
        }
    }
}


