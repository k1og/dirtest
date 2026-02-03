namespace dta1.Models;

/// <summary>Баланс магазина (пополняется при покупках)</summary>
public class Store
{
    public int Id { get; set; }
    public decimal Balance { get; set; }
}
