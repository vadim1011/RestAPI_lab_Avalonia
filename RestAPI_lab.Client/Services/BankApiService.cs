using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using BankDesktopClient.Models;

namespace BankDesktopClient.Services;

public class BankApiService : IDisposable
{
    private readonly HttpClient _httpClient;
    private readonly HttpClientHandler _handler;

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    public string BaseUrl { get; private set; } = "https://localhost:7056/";

    public string? Token { get; private set; }

    public BankApiService()
    {
        // Для локальной разработки принимаем самоподписанный HTTPS-сертификат ASP.NET Core
        _handler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
        };

        _httpClient = new HttpClient(_handler)
        {
            BaseAddress = new Uri(BaseUrl)
        };
        _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }

    public void SetBaseUrl(string url)
    {
        if (!url.EndsWith('/')) url += "/";
        BaseUrl = url;
        _httpClient.BaseAddress = new Uri(url);
    }

    private void ApplyAuthHeader()
    {
        _httpClient.DefaultRequestHeaders.Authorization = string.IsNullOrWhiteSpace(Token)
            ? null
            : new AuthenticationHeaderValue("Bearer", Token);
    }

    // --- Авторизация ---
    public async Task<string> LoginAsync(string login, string password)
    {
        var response = await _httpClient.PostAsJsonAsync("api/auth/login", new LoginRequest
        {
            Login = login,
            Password = password
        }, JsonOptions);

        if (!response.IsSuccessStatusCode)
            throw new Exception(await ReadErrorAsync(response));

        var result = await response.Content.ReadFromJsonAsync<LoginResponse>(JsonOptions);
        Token = result?.Token ?? throw new Exception("Сервер не вернул токен.");
        ApplyAuthHeader();
        return result.ClientName;
    }

    public async Task LogoutAsync()
    {
        Token = null;
        ApplyAuthHeader();
        await Task.CompletedTask;
    }

    public async Task RegisterAsync(Client client)
    {
        var response = await _httpClient.PostAsJsonAsync("api/auth/register", client, JsonOptions);
        if (!response.IsSuccessStatusCode)
            throw new Exception(await ReadErrorAsync(response));
    }

    // --- Клиенты ---
    public async Task<List<Client>> GetClientsAsync()
        => await _httpClient.GetFromJsonAsync<List<Client>>("api/clients", JsonOptions) ?? new List<Client>();

    public async Task<Client?> GetClientAsync(int id)
        => await _httpClient.GetFromJsonAsync<Client>($"api/clients/{id}", JsonOptions);

    public async Task UpdateClientAsync(Client client)
    {
        var response = await _httpClient.PutAsJsonAsync($"api/clients/{client.Id}", client, JsonOptions);
        if (!response.IsSuccessStatusCode)
            throw new Exception(await ReadErrorAsync(response));
    }

    public async Task DeleteClientAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"api/clients/{id}");
        if (!response.IsSuccessStatusCode)
            throw new Exception(await ReadErrorAsync(response));
    }

    // --- Виды вкладов ---
    public async Task<List<Deposit>> GetDepositsAsync()
        => await _httpClient.GetFromJsonAsync<List<Deposit>>("api/deposits", JsonOptions) ?? new List<Deposit>();

    public async Task CreateDepositAsync(Deposit deposit)
    {
        var response = await _httpClient.PostAsJsonAsync("api/deposits", deposit, JsonOptions);
        if (!response.IsSuccessStatusCode)
            throw new Exception(await ReadErrorAsync(response));
    }

    public async Task DeleteDepositAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"api/deposits/{id}");
        if (!response.IsSuccessStatusCode)
            throw new Exception(await ReadErrorAsync(response));
    }

    // --- Счета клиентов ---
    public async Task<List<Account>> GetAccountsAsync()
        => await _httpClient.GetFromJsonAsync<List<Account>>("api/clientaccounts", JsonOptions) ?? new List<Account>();

    public async Task CreateAccountAsync(Account account)
    {
        // Отправляем только поля счёта, без вложенных объектов Client/Deposit
        var payload = new Account
        {
            AccountNumber = account.AccountNumber,
            ClientId = account.ClientId,
            DepositId = account.DepositId,
            OpenDate = account.OpenDate,
            CloseDate = account.CloseDate,
            Amount = account.Amount
        };
        var response = await _httpClient.PostAsJsonAsync("api/clientaccounts", payload, JsonOptions);
        if (!response.IsSuccessStatusCode)
            throw new Exception(await ReadErrorAsync(response));
    }

    public async Task DeleteAccountAsync(string accountNumber)
    {
        var response = await _httpClient.DeleteAsync($"api/clientaccounts/{Uri.EscapeDataString(accountNumber)}");
        if (!response.IsSuccessStatusCode)
            throw new Exception(await ReadErrorAsync(response));
    }

    private static async Task<string> ReadErrorAsync(HttpResponseMessage response)
    {
        var body = await response.Content.ReadAsStringAsync();
        if (string.IsNullOrWhiteSpace(body))
            body = response.ReasonPhrase;
        return $"Ошибка {(int)response.StatusCode}: {body}";
    }

    public void Dispose()
    {
        _httpClient.Dispose();
        _handler.Dispose();
    }

    private class LoginResponse
    {
        public string Token { get; set; } = string.Empty;
        public string ClientName { get; set; } = string.Empty;
    }
}
