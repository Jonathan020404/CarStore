using System;

namespace CarStore.DTOs;

public class CustomerTransactionDTO
{
    public DateTime Date { get; set; }
    public required string TransactionType { get; set; }
    public required string RegNumber { get; set; }
    public required string ManufacturerName { get; set; }
    public required string ModelName { get; set; }
    public int Year { get; set; }
    public decimal Price { get; set; }
}