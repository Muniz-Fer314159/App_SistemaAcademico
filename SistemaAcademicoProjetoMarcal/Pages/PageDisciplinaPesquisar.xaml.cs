using SistemaAcademicoProjetoMarcal.Models;
using System.Collections.ObjectModel;

namespace SistemaAcademicoProjetoMarcal.Pages
{
    public partial class PageDisciplinaPesquisar : ContentPage
    {
        ObservableCollection<DisciplinaCard> lista = new ObservableCollection<DisciplinaCard>();

        public PageDisciplinaPesquisar()
        {
            InitializeComponent();
            collectionViewDisciplinas.ItemsSource = lista;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await CarregarLista();
        }

        private async Task CarregarLista()
        {
            var disciplinas = await App.Db.GetAllDisciplinas();
            lista.Clear();

            foreach (var dis in disciplinas)
            {
                var curso = await App.Db.GetCursoById(dis.Curid);

                lista.Add(new DisciplinaCard
                {
                    Disid = dis.Disid,
                    Disnome = dis.Disnome,
                    Dissigla = dis.Dissigla,
                    DisObservacao = dis.DisObservacao,
                    Curid = dis.Curid,
                    NomeCurso = curso?.Curnome ?? "(Sem curso)"
                });
            }
        }

        private async void BtnCadastrarDisciplina_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new PageDisciplinaInserir());
        }

        private async void BtnEditar_Clicked(object sender, EventArgs e)
        {
            var botao = sender as Button;
            var disciplinaCard = botao?.CommandParameter as DisciplinaCard;

            if (disciplinaCard != null)
            {
                
                var disciplina = await App.Db.GetDisciplinaById(disciplinaCard.Disid);
                await Navigation.PushAsync(new PageDisciplinaAtualizar(disciplina));
            }
        }

        private async void BtnExcluir_Clicked(object sender, EventArgs e)
        {
            var botao = sender as Button;
            var disciplinaCard = botao?.CommandParameter as DisciplinaCard;

            bool confirmar = await DisplayAlert("Atenção", "Deseja excluir esta disciplina?", "Sim", "Não");

            if (confirmar)
            {
                await App.Db.DeleteDisciplina(disciplinaCard.Disid);
                var item = lista.FirstOrDefault(d => d.Disid == disciplinaCard.Disid);
                if (item != null)
                    lista.Remove(item);

                await DisplayAlert("Aviso", "Disciplina excluída com sucesso!", "OK");
            }
        }

        private async void EtrPesquisarDisciplina_TextChanged(object sender, TextChangedEventArgs e)
        {
            string textoBusca = e.NewTextValue;
            var resultado = await App.Db.SearchDisciplinas(textoBusca);

            lista.Clear();
            foreach (var dis in resultado)
            {
                var curso = await App.Db.GetCursoById(dis.Curid);

                lista.Add(new DisciplinaCard
                {
                    Disid = dis.Disid,
                    Disnome = dis.Disnome,
                    Dissigla = dis.Dissigla,
                    DisObservacao = dis.DisObservacao,
                    Curid = dis.Curid,
                    NomeCurso = curso?.Curnome ?? "(Sem curso)"
                });
            }
        }
    }
}
