using CommunityToolkit.Mvvm.ComponentModel;

namespace MauiBankingExercise.ViewModels;

public partial class MainPageViewModel : ObservableObject
{
    [ObservableProperty]
    private string customerName = "Demo User";

    [ObservableProperty]
    private decimal accountBalance = 500.00m;
}
