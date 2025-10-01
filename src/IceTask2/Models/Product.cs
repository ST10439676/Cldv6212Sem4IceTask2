using System.ComponentModel.DataAnnotations;
using IceTask2.Services.Storage;

namespace IceTask2.Models;

public class Product : CustomTableEntity {
    public string ProductName { get; set; }
    [DataType(DataType.Currency)]
    public double Price { get; set; }
}