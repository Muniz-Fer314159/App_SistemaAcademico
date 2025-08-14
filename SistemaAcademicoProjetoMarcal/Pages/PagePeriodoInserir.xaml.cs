using SistemaAcademicoProjetoMarcal.Models;

namespace SistemaAcademicoProjetoMarcal.Pages;

public partial class PagePeriodoInserir : ContentPage
{
	public PagePeriodoInserir()
	{
		InitializeComponent();
	}

    private async void BtnCriar_Clicked(object sender, EventArgs e)
    {
        if(string.IsNullOrWhiteSpace(EtrNome.Text)|| string.IsNullOrWhiteSpace(EtrSigla.Text))
        {
            await DisplayAlert("Erro", "Preencha todos os campos obrigatórios", "OK");
            return;
        }

        var novoPeriodo = new Periodo
        {
            Pernome = EtrNome.Text,
            Persigla = EtrSigla.Text
        };

        await App.Db.InsertPeriodo(novoPeriodo);
        await DisplayAlert("Sucesso!", "Período cadastrado com sucesso!", "OK");
        await Navigation.PopAsync();
    }

    private async void BtnVoltar_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}