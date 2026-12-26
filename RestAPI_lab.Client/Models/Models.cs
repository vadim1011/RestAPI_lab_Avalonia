using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace BankDesktopClient.Models;

public class Client : INotifyPropertyChanged
{
    private int _id;
    private string _fullName = string.Empty;
    private string _passportNumber = string.Empty;
    private string _address = string.Empty;
    private string _phone = string.Empty;
    private string _login = string.Empty;
    private string _password = string.Empty;

    public int Id { get => _id; set => SetField(ref _id, value); }
    public string FullName { get => _fullName; set => SetField(ref _fullName, value); }
    public string PassportNumber { get => _passportNumber; set => SetField(ref _passportNumber, value); }
    public string Address { get => _address; set => SetField(ref _address, value); }
    public string Phone { get => _phone; set => SetField(ref _phone, value); }
    public string Login { get => _login; set => SetField(ref _login, value); }
    public string Password { get => _password; set => SetField(ref _password, value); }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void SetField<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (Equals(field, value)) return;
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}

public class Deposit : INotifyPropertyChanged
{
    private int _id;
    private string _name = string.Empty;
    private int _termMonths;
    private decimal _interestRate;

    public int Id { get => _id; set => SetField(ref _id, value); }
    public string Name { get => _name; set => SetField(ref _name, value); }
    public int TermMonths { get => _termMonths; set => SetField(ref _termMonths, value); }
    public decimal InterestRate { get => _interestRate; set => SetField(ref _interestRate, value); }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void SetField<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (Equals(field, value)) return;
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}

public class Account
{
    public string AccountNumber { get; set; } = string.Empty;
    public int ClientId { get; set; }
    public int DepositId { get; set; }
    public DateTime OpenDate { get; set; } = DateTime.Now;
    public DateTime? CloseDate { get; set; }
    public decimal Amount { get; set; }

    // Навигационные свойства приходят с сервера при GET, но не отправляются обратно в POST
    [JsonPropertyName("client")]
    public Client? Client { get; set; }

    [JsonPropertyName("deposit")]
    public Deposit? Deposit { get; set; }

    [JsonIgnore]
    public string ClientDisplay => Client != null ? $"{Client.FullName} (id {Client.Id})" : $"Клиент #{ClientId}";

    [JsonIgnore]
    public string DepositDisplay => Deposit?.Name ?? $"Вклад #{DepositId}";
}

public class LoginRequest
{
    public string Login { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
