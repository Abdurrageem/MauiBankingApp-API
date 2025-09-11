using MauiBankingExercise.ViewModels;

namespace MauiBankingExercise;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        BindingContext = new MainPageViewModel(); 
    }
}
