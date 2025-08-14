using SistemaAcademicoProjetoMarcal.Models;

namespace SistemaAcademicoProjetoMarcal.Pages;

public partial class PageDisciplinaInserir : ContentPage
{
    private List<Curso> cursosDisponiveis;

    public PageDisciplinaInserir()
    {
        InitializeComponent();
        CarregarCursos();
    }

    private async void CarregarCursos()
    {
        cursosDisponiveis = await App.Db.GetAllCursos();
        PickerCurso.ItemsSource = cursosDisponiveis;
    }

    private async void BtnCriar_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(EtrNome.Text) ||
            string.IsNullOrWhiteSpace(EtrSigla.Text) ||
            PickerCurso.SelectedItem == null)
        {
            await DisplayAlert("Erro", "Preencha todos os campos obrigatórios e selecione um curso.", "OK");
            return;
        }

        var cursoSelecionado = (Curso)PickerCurso.SelectedItem;

        var novaDisciplina = new Disciplina
        {
            Disnome = EtrNome.Text.Trim(),
            Dissigla = EtrSigla.Text.Trim(),
            DisObservacao = EtrObs.Text?.Trim(),
            Curid = cursoSelecionado.Curid
        };

        await App.Db.InsertDisciplina(novaDisciplina);
        await DisplayAlert("Sucesso!", "Disciplina cadastrada com sucesso!", "OK");
        await Navigation.PopAsync();
    }

    private async void BtnVoltar_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
