using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using BankDesktopClient.Models;
using BankDesktopClient.Services;

namespace BankDesktopClient.ViewModels;

public partial class MainWindowViewModel : ObservableObject, IDisposable
{
    private readonly BankApiService _api = new();

    [ObservableProperty] private string _baseUrl = "https://localhost:7056/";
    [ObservableProperty] private string _login = string.Empty;
    [ObservableProperty] private string _password = string.Empty;
    [ObservableProperty] private string _statusMessage = "Укажите адрес сервера и войдите в систему.";
    [ObservableProperty] private bool _isBusy;
    [ObservableProperty] private string? _currentUserName;

    // Поля регистрации
    [ObservableProperty] private string _regFullName = string.Empty;
    [ObservableProperty] private string _regPassport = string.Empty;
    [ObservableProperty] private string _regAddress = string.Empty;
    [ObservableProperty] private string _regPhone = string.Empty;

    // Клиенты
    [ObservableProperty] private Client? _selectedClient;
    [ObservableProperty] private string _clientSearchId = string.Empty;

    // Вклады
    [ObservableProperty] private Deposit? _selectedDeposit;
    [ObservableProperty] private string _newDepositName = string.Empty;
    [ObservableProperty] private int _newDepositTerm = 12;
    [ObservableProperty] private decimal _newDepositRate = 10;

    // Счета
    [ObservableProperty] private Account? _selectedAccount;
    [ObservableProperty] private string _newAccountNumber = string.Empty;
    [ObservableProperty] private int _newAccountClientId;
    [ObservableProperty] private int _newAccountDepositId;
    [ObservableProperty] private decimal _newAccountAmount;

    public ObservableCollection<Client> Clients { get; } = new();
    public ObservableCollection<Deposit> Deposits { get; } = new();
    public ObservableCollection<Account> Accounts { get; } = new();

    public bool IsLoggedIn => CurrentUserName != null;

    partial void OnCurrentUserNameChanged(string? value) => OnPropertyChanged(nameof(IsLoggedIn));

    [RelayCommand]
    private async Task LoginAsync()
    {
        await RunSafeAsync(async () =>
        {
            _api.SetBaseUrl(BaseUrl);
            var name = await _api.LoginAsync(Login, Password);
            CurrentUserName = name;
            StatusMessage = $"Вход выполнен: {name}";
            await LoadAllAsync();
        });
    }

    [RelayCommand]
    private async Task RegisterAsync()
    {
        await RunSafeAsync(async () =>
        {
            _api.SetBaseUrl(BaseUrl);
            await _api.RegisterAsync(new Client
            {
                FullName = RegFullName,
                PassportNumber = RegPassport,
                Address = RegAddress,
                Phone = RegPhone,
                Login = Login,
                Password = Password
            });
            StatusMessage = "Регистрация успешна. Теперь можно войти.";
        });
    }

    [RelayCommand]
    private async Task LogoutAsync()
    {
        await _api.LogoutAsync();
        CurrentUserName = null;
        Clients.Clear();
        Deposits.Clear();
        Accounts.Clear();
        StatusMessage = "Выход выполнен.";
    }

    [RelayCommand]
    private async Task LoadAllAsync()
    {
        Clients.Clear();
        foreach (var c in await _api.GetClientsAsync()) Clients.Add(c);

        Deposits.Clear();
        foreach (var d in await _api.GetDepositsAsync()) Deposits.Add(d);

        Accounts.Clear();
        foreach (var a in await _api.GetAccountsAsync()) Accounts.Add(a);

        StatusMessage = $"Данные загружены: клиентов {Clients.Count}, вкладов {Deposits.Count}, счетов {Accounts.Count}.";
    }

    [RelayCommand]
    private async Task LoadClientsAsync()
    {
        await RunSafeAsync(async () =>
        {
            Clients.Clear();
            foreach (var c in await _api.GetClientsAsync()) Clients.Add(c);
            StatusMessage = $"Список клиентов обновлён ({Clients.Count}).";
        });
    }

    [RelayCommand]
    private async Task FindClientAsync()
    {
        await RunSafeAsync(async () =>
        {
            if (!int.TryParse(ClientSearchId, out var id)) throw new Exception("Введите числовой Id клиента.");
            var found = await _api.GetClientAsync(id);
            if (found == null) { StatusMessage = "Клиент не найден."; return; }
            SelectedClient = found;
            StatusMessage = $"Найден клиент: {found.FullName}.";
        });
    }

    [RelayCommand]
    private async Task SaveClientAsync()
    {
        await RunSafeAsync(async () =>
        {
            if (SelectedClient == null) throw new Exception("Выберите клиента для сохранения.");
            await _api.UpdateClientAsync(SelectedClient);
            StatusMessage = "Данные клиента сохранены.";
        });
    }

    [RelayCommand]
    private async Task DeleteClientAsync()
    {
        await RunSafeAsync(async () =>
        {
            if (SelectedClient == null) throw new Exception("Выберите клиента для удаления.");
            await _api.DeleteClientAsync(SelectedClient.Id);
            Clients.Remove(SelectedClient);
            SelectedClient = null;
            StatusMessage = "Клиент удалён.";
        });
    }

    [RelayCommand]
    private async Task LoadDepositsAsync()
    {
        await RunSafeAsync(async () =>
        {
            Deposits.Clear();
            foreach (var d in await _api.GetDepositsAsync()) Deposits.Add(d);
            StatusMessage = $"Список вкладов обновлён ({Deposits.Count}).";
        });
    }

    [RelayCommand]
    private async Task CreateDepositAsync()
    {
        await RunSafeAsync(async () =>
        {
            if (string.IsNullOrWhiteSpace(NewDepositName)) throw new Exception("Введите название вклада.");
            await _api.CreateDepositAsync(new Deposit
            {
                Name = NewDepositName,
                TermMonths = NewDepositTerm,
                InterestRate = NewDepositRate
            });
            await LoadDepositsAsync();
            StatusMessage = "Вид вклада создан.";
        });
    }

    [RelayCommand]
    private async Task DeleteDepositAsync()
    {
        await RunSafeAsync(async () =>
        {
            if (SelectedDeposit == null) throw new Exception("Выберите вклад для удаления.");
            await _api.DeleteDepositAsync(SelectedDeposit.Id);
            Deposits.Remove(SelectedDeposit);
            SelectedDeposit = null;
            StatusMessage = "Вид вклада удалён.";
        });
    }

    [RelayCommand]
    private async Task LoadAccountsAsync()
    {
        await RunSafeAsync(async () =>
        {
            Accounts.Clear();
            foreach (var a in await _api.GetAccountsAsync()) Accounts.Add(a);
            StatusMessage = $"Список счетов обновлён ({Accounts.Count}).";
        });
    }

    [RelayCommand]
    private async Task CreateAccountAsync()
    {
        await RunSafeAsync(async () =>
        {
            if (string.IsNullOrWhiteSpace(NewAccountNumber)) throw new Exception("Введите номер счёта.");
            await _api.CreateAccountAsync(new Account
            {
                AccountNumber = NewAccountNumber,
                ClientId = NewAccountClientId,
                DepositId = NewAccountDepositId,
                Amount = NewAccountAmount,
                OpenDate = DateTime.Now
            });
            await LoadAccountsAsync();
            StatusMessage = "Счёт открыт.";
        });
    }

    [RelayCommand]
    private async Task DeleteAccountAsync()
    {
        await RunSafeAsync(async () =>
        {
            if (SelectedAccount == null) throw new Exception("Выберите счёт для удаления.");
            await _api.DeleteAccountAsync(SelectedAccount.AccountNumber);
            Accounts.Remove(SelectedAccount);
            SelectedAccount = null;
            StatusMessage = "Счёт закрыт (удалён).";
        });
    }

    private async Task RunSafeAsync(Func<Task> action)
    {
        if (IsBusy) return;
        IsBusy = true;
        try
        {
            await action();
        }
        catch (Exception ex)
        {
            StatusMessage = ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    public void Dispose() => _api.Dispose();
}
