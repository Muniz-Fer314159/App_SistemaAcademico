using System.Collections.ObjectModel;
using System.Threading.Tasks;
using SistemaAcademicoProjetoMarcal.Models;

namespace SistemaAcademicoProjetoMarcal.Pages;

public partial class PageCursoPesquisar : ContentPage
{
    ObservableCollection<Curso> lista = new ObservableCollection<Curso>();
    public PageCursoPesquisar()
	{
		InitializeComponent();
        collectionViewCurso.ItemsSource = lista;
	}
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CarregarLista();
    }
    private async Task CarregarLista()
    {
        lista.Clear();
        var dados = await App.Db.GetAllCursos();
        foreach (var item in dados)
        {
            lista.Add(item);
        }
    }

    private async void BtnCadastrarCurso_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new PageCursoInserir());
    }

    private async void BtnEditar_Clicked(object sender, EventArgs e)
    {
        var botao = sender as Button;
        var cursoSelecionado = botao?.CommandParameter as Curso;

        if (cursoSelecionado != null)
        {
            await Navigation.PushAsync(new PageCursoAtualizar(cursoSelecionado));
        }
    }

    private async void BtnExcluir_Clicked(object sender, EventArgs e)
    {
        var botao = sender as Button;
        var cursoSelecionado = botao?.CommandParameter as Curso;

        if (cursoSelecionado != null)
        {
            bool confirmar = await DisplayAlert("Atenção", "Deseja excluir este curso?", "Sim", "Não");
            if (confirmar)
            {
                await App.Db.DeleteCurso(cursoSelecionado.Curid);
                lista.Remove(cursoSelecionado);
                await DisplayAlert("Aviso", "Curso excluído com sucesso!", "OK");
            }
        }
    }

    private async void EtrPesquisarCurso_TextChanged(object sender, TextChangedEventArgs e)
    {
        string textoBusca = e.NewTextValue;
        var resultado = await App.Db.SearchCursos(textoBusca);

        lista.Clear();
        foreach (var item in resultado)
        {
            lista.Add(item);
        }
    }
}