using System;

namespace BlazorStrap.Tests.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public double Price { get; set; }
    public ProductDetails Details { get; set; } = new();
}

public class ProductDetails
{
    public string Manufacturer { get; set; } = string.Empty;
    public DateTime ManufactureDate { get; set; }
}