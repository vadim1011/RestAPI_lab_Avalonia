using System.CodeDom.Compiler;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace BankDepositsApi.Models;

public class Deposit
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    public int TermMonths { get; set; }

    public decimal InterestRate { get; set; }
    [JsonIgnore]
    public ICollection<Account> Accounts { get; set; } = new List<Account>();
}

public class Client
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    public string FullName { get; set; } = string.Empty;

    [Required]
    public string PassportNumber { get; set; } = string.Empty;
    [Required]
    public string Address { get; set; } = string.Empty;
    [Required]
    public string Phone { get; set; } = string.Empty;
    [Required]
    public string Login { get; set; } = string.Empty;
    [Required]
    public string Password { get; set; } = string.Empty;
    [JsonIgnore]
    public ICollection<Account> Accounts { get; set; } = new List<Account>();
}

public class Account
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int AccountNumber { get; set; }

    public int ClientId { get; set; }
    [ForeignKey("ClientId")]
    public Client? Client { get; set; }

    public int DepositId { get; set; }
    [ForeignKey("DepositId")]
    public Deposit? Deposit { get; set; }

    public DateTime OpenDate { get; set; }
    public DateTime? CloseDate { get; set; }

    public decimal Amount { get; set; }
}
