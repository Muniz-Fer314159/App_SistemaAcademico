using SistemaAcademicoProjetoMarcal.Models;

namespace SistemaAcademicoProjetoMarcal.Pages;

public partial class PageCursoAtualizar : ContentPage
{
    private Curso curso;

    public PageCursoAtualizar(Curso c)
    {
        InitializeComponent();
        curso = c;

        EtrSigla.Text = curso.Cursigla;
        EtrNome.Text = curso.Curnome;
        EtrObs.Text = curso.CurObservacao;
    }

    private async void BtnSalvar_Clicked(object sender, EventArgs e)
    {
        if(string.IsNullOrWhiteSpace(EtrNome.Text) || string.IsNullOrWhiteSpace(EtrSigla.Text))
        {
            await DisplayAlert("Atenção!", "Por favor, preencha os campos obrigatórios", "OK");
            return;
        }
        curso.Curnome = EtrNome.Text;
        curso.CurObservacao = EtrObs.Text;
        curso.Cursigla = EtrSigla.Text;

        await App.Db.UpdateCurso(curso);
        await DisplayAlert("Sucesso!", "Curso salvo com sucesso!", "OK");
        await Navigation.PopAsync();
    }

    private async void BtnCancelar_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}