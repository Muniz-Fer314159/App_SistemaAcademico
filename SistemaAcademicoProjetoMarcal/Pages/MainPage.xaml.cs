using SistemaAcademicoProjetoMarcal.Pages;

namespace SistemaAcademicoProjetoMarcal;

public partial class MainPage : ContentPage
{
    private const string ProfileImageName = "profile_image.png";
    public MainPage()
    {
        InitializeComponent();
        LoadProfileImage();
    }
    private async void OnSelectPhotoClicked(object sender, EventArgs e)
    {
        try
        {
            var result = await FilePicker.PickAsync(new PickOptions
            {
                FileTypes = FilePickerFileType.Images,
                PickerTitle = "Escolha uma foto de perfil"
            });

            if (result != null)
            {
                using var stream = await result.OpenReadAsync();
                var path = Path.Combine(FileSystem.AppDataDirectory, $"profile_image_{DateTime.Now.Ticks}.png");

                using var fileStream = File.OpenWrite(path);
                await stream.CopyToAsync(fileStream);

                ProfileImage.Source = null; 
                ProfileImage.Source = ImageSource.FromFile(path);
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erro", ex.Message, "OK");
        }
    }

    private void LoadProfileImage()
    {
        string localPath = Path.Combine(FileSystem.AppDataDirectory, ProfileImageName);
        if (File.Exists(localPath))
        {
            ProfileImage.Source = ImageSource.FromFile(localPath);
        }
    }



    private async void CarouselView_CurrentItemChanged(object sender, CurrentItemChangedEventArgs e)
    {
        if (e.CurrentItem == null)
            return;

        if (carouselView.CurrentItem != null && carouselView.VisibleViews.Count > 0)
        {
            var view = carouselView.VisibleViews[0];

            if (view != null)
            {
                await view.ScaleTo(1.05, 250, Easing.CubicInOut);
                await view.ScaleTo(1.0, 250, Easing.CubicInOut);
            }
        }
    }

    private async void Button_Clicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        string? opcao = button?.CommandParameter as string;

        if (opcao == "Períodos")
            await Navigation.PushAsync(new PagePeriodoPesquisar());
        else if (opcao == "Cursos")
            await Navigation.PushAsync(new PageCursoPesquisar());
        else if (opcao == "Disciplinas")
            await Navigation.PushAsync(new PageDisciplinaPesquisar());
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        
        var disciplinas = await App.Db.GetAllDisciplinas();
        var cursos = await App.Db.GetAllCursos();
        var periodos = await App.Db.GetAllPeriodo();
        var disciplinasComCurso = await App.Db.GetAllDisciplinasCurso();

        LblDisciplinas.Text = disciplinas.Count.ToString();
        LblCursos.Text = cursos.Count.ToString();
        LblPeriodos.Text = periodos.Count.ToString();
        LblDisciplinaCurso.Text = disciplinasComCurso.Count.ToString();
    }
}

