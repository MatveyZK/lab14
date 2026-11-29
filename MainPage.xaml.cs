using lab14.Models;
using lab14.Services;
using System.Collections.ObjectModel;

namespace lab14;

public partial class MainPage : ContentPage
{
    private readonly ApiService _apiService;

    // Внедряем сервис через конструктор (DI)
    public MainPage(ApiService apiService)
    {
        InitializeComponent();
        _apiService = apiService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        ShowLoader(true);
        try
        {
            var calls = await _apiService.GetCallsAsync();
            callsList.ItemsSource = new ObservableCollection<EmergencyCall>(calls);
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка загрузки", "Не удалось получить данные с сервера.\n" + ex.Message, "ОК");
        }
        finally
        {
            ShowLoader(false);
        }
    }

    private async void OnAddClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtLocation.Text))
        {
            await DisplayAlert("Внимание", "Заполните имя и адрес", "ОК");
            return;
        }

        var newCall = new EmergencyCall
        {
            CallerName = txtName.Text,
            Location = txtLocation.Text,
            Description = txtDesc.Text
        };

        ShowLoader(true);
        try
        {
            await _apiService.AddCallAsync(newCall);
            
            // Очищаем поля и обновляем список
            txtName.Text = "";
            txtLocation.Text = "";
            txtDesc.Text = "";
            await LoadDataAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка добавления", "Сервер недоступен.\n" + ex.Message, "ОК");
        }
        finally
        {
            ShowLoader(false);
        }
    }

    private async void OnRefreshClicked(object sender, EventArgs e)
    {
        await LoadDataAsync();
    }

    private void ShowLoader(bool isLoading)
    {
        loader.IsRunning = isLoading;
        loader.IsVisible = isLoading;
    }
}