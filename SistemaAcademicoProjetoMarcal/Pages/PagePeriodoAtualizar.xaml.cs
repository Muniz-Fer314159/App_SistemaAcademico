using SistemaAcademicoProjetoMarcal.Models;
namespace SistemaAcademicoProjetoMarcal.Pages;

public partial class PagePeriodoAtualizar : ContentPage
{
    private Periodo periodo;

    public PagePeriodoAtualizar(Periodo p)
    {
        InitializeComponent();
        periodo = p;

        EtrNome.Text = periodo.Pernome;
        EtrSigla.Text = periodo.Persigla;
    }

    private async void BtnSalvar_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(EtrNome.Text) || string.IsNullOrWhiteSpace(EtrSigla.Text)) 
        {
            await DisplayAlert("Atenção", "Preencha todos os campos", "OK");
            return;
        }

        periodo.Pernome = EtrNome.Text;
        periodo.Persigla = EtrSigla.Text;

        await App.Db.UpdatePeriodo(periodo);
        await DisplayAlert("Sucesso!", "Periodo salvo com sucesso!", "OK");
        await Navigation.PopAsync();
    }

    private async void BtnCancelar_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}