using System.ComponentModel.DataAnnotations;
using IceTask2.Models;
using IceTask2.Services.Storage;
using Microsoft.AspNetCore.Mvc;

namespace IceTask2.Controllers;

public class ProductManagerController : Controller {
    private ProductManager _productManager;
    private readonly ILogger<ProductManager> _logger;

    private static readonly EventId VALIDATION_ERROR = new EventId(1, "VALIDATION_ERROR");


    public ProductManagerController(ILogger<ProductManager> logger, ProductManager productManager) {
        _productManager = productManager;
        _logger = logger;
    }

    // GET
    public IActionResult Index() {
        return View(_productManager.GetProducts());
    }

    [HttpGet]
    public IActionResult AddProduct() {
        return View(new Product());
    }
    
    [HttpPost]
    public IActionResult AddProduct([Bind("ProductName", "Price")] Product? product) {
        ModelState.Remove("RowKey");
        if (ModelState.IsValid) {
            _productManager.CreateProduct(product.ProductName, product.Price);
            return  RedirectToAction(nameof(Index));
        } else {
            foreach (var (key, stateEntry) in ModelState) {
                using (_logger.BeginScope(stateEntry)) {
                    
                    if (stateEntry.Errors.Count > 0) {
                        _logger.LogError(VALIDATION_ERROR, "Model Validation {0} Error for key {1}\nErrors",
                            nameof(product), key);
                        foreach (var error in stateEntry.Errors) {
                            _logger.LogError(VALIDATION_ERROR, error.Exception, error.ErrorMessage);
                        }
                    }
                }
            }
        }
        return View(product);
    }
}