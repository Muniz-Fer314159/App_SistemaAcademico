using SistemaAcademicoProjetoMarcal.Models;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace SistemaAcademicoProjetoMarcal.Pages;

public partial class PageDisciplinaAtualizar : ContentPage
{
    private Disciplina disciplina;
    private ObservableCollection<Curso> listaCursos = new ObservableCollection<Curso>();

    public PageDisciplinaAtualizar(Disciplina d)
    {
        InitializeComponent();
        disciplina = d;

        EtrNome.Text = disciplina.Disnome;
        EtrSigla.Text = disciplina.Dissigla;
        EtrObs.Text = disciplina.DisObservacao;

        PickerCurso.SelectedIndexChanged += PickerCurso_SelectedIndexChanged;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CarregarCursos();
    }

    private async Task CarregarCursos()
    {
        var cursos = await App.Db.GetAllCursos();
        listaCursos.Clear();

        foreach (var curso in cursos)
        {
            listaCursos.Add(curso);
        }

        PickerCurso.ItemsSource = listaCursos;
        PickerCurso.ItemDisplayBinding = new Binding("Curnome");

        // Selecionar curso da disciplina atual
        var cursoSelecionado = listaCursos.FirstOrDefault(c => c.Curid == disciplina.Curid);
        if (cursoSelecionado != null)
            PickerCurso.SelectedItem = cursoSelecionado;
    }

    private void PickerCurso_SelectedIndexChanged(object sender, EventArgs e)
    {
        var cursoSelecionado = PickerCurso.SelectedItem as Curso;
        if (cursoSelecionado != null)
        {
            disciplina.Curid = cursoSelecionado.Curid;
            disciplina.Curnome = cursoSelecionado.Curnome;
        }
    }

    private async void BtnSalvar_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(EtrNome.Text) || string.IsNullOrWhiteSpace(EtrSigla.Text) || PickerCurso.SelectedItem == null)
        {
            await DisplayAlert("Atenção!", "Por favor, preencha os campos obrigatórios e selecione um curso.", "OK");
            return;
        }

        disciplina.Disnome = EtrNome.Text;
        disciplina.Dissigla = EtrSigla.Text;
        disciplina.DisObservacao = EtrObs.Text;

        var cursoSelecionado = PickerCurso.SelectedItem as Curso;
        disciplina.Curid = cursoSelecionado.Curid;
        disciplina.Curnome = cursoSelecionado.Curnome;

        await App.Db.UpdateDisciplina(disciplina);
        await DisplayAlert("Sucesso!", "Disciplina atualizada com sucesso!", "OK");
        await Navigation.PopAsync();
    }

    private async void BtnCancelar_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
