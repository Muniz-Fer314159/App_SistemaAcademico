using SistemaAcademicoProjetoMarcal.Models;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace SistemaAcademicoProjetoMarcal.Pages;

public partial class PagePeriodoPesquisar : ContentPage
{
    ObservableCollection<Periodo> lista = new ObservableCollection<Periodo>();
    public PagePeriodoPesquisar()
	{
		InitializeComponent();
        collectionViewPeriodo.ItemsSource = lista;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CarregarLista();
    }

    private async Task CarregarLista()
    {
        var dados = await App.Db.GetAllPeriodo();
        lista.Clear();
        foreach(var item in dados)
        {
            lista.Add(item);
        }
    }

    private async void BtnCadastrarPeriodo_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new PagePeriodoInserir());
    }

    private async void BtnEditar_Clicked(object sender, EventArgs e)
    {
        var botao = sender as Button;
        var periodoSelecionado = botao?.CommandParameter as Periodo;

        if (periodoSelecionado != null)
        {
            await Navigation.PushAsync(new PagePeriodoAtualizar(periodoSelecionado));
        }
    }

    private async void BtnExcluir_Clicked(object sender, EventArgs e)
    {
        var botao = sender as Button;
        var periodoSelecionado = botao?.CommandParameter as Periodo;

        bool confirmar = await DisplayAlert("Atenção!", "Deseja excluir este período?", "Sim", "Não");
        if (confirmar) { 
        
            await App.Db.DeletePeriodo(periodoSelecionado.Perid);
            lista.Remove(periodoSelecionado);
            await DisplayAlert("Aviso", "Período excluído com sucesso!", "OK");
        }
    }

    private async void EtrPesquisarPeriodo_TextChanged(object sender, TextChangedEventArgs e)
    {
        string textoBusca = e.NewTextValue;
        var resultado = await App.Db.SearchPeriodo(textoBusca);

        lista.Clear();
        foreach (var item in resultado)
        {
            lista.Add(item);
        }
    }
}