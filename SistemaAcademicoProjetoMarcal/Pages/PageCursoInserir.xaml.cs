using SistemaAcademicoProjetoMarcal.Models;

namespace SistemaAcademicoProjetoMarcal.Pages;

public partial class PageCursoInserir : ContentPage
{
	public PageCursoInserir()
	{
		InitializeComponent();
	}

    private async void BtnCriar_Clicked(object sender, EventArgs e)
    {
        if(string.IsNullOrWhiteSpace(EtrNome.Text) || string.IsNullOrWhiteSpace(EtrSigla.Text))
        {
            await DisplayAlert("Erro", "Preencha todos os campos obrigatórios", "OK");
            return;
        }
        var novoCurso = new Curso
        {
            Curnome = EtrNome.Text,
            Cursigla = EtrSigla.Text,
            CurObservacao = EtrObs.Text
        };
        await App.Db.InsertCurso(novoCurso);
        await DisplayAlert("Sucesso!", "Curso cadastrado com sucesso", "OK");
        await Navigation.PopAsync();
    }

    private async void BtnVoltar_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}