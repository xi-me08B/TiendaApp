namespace LaEconomicaMVC.Models;

public class Producto
{
    public int Id { get; set; }

    [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "El nombre es obligatorio.")]
    [System.ComponentModel.DataAnnotations.StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 100 caracteres.")]
    [System.ComponentModel.DataAnnotations.Display(Name = "Nombre")]
    public string Nombre { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.StringLength(250, ErrorMessage = "La descripcion no puede superar los 250 caracteres.")]
    [System.ComponentModel.DataAnnotations.Display(Name = "Descripcion")]
    public string? Descripcion { get; set; }

    [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "El precio es obligatorio.")]
    [System.ComponentModel.DataAnnotations.Range(0.01, 999999999.99, ErrorMessage = "El precio debe ser mayor que cero.")]
    [System.ComponentModel.DataAnnotations.Display(Name = "Precio")]
    public decimal Precio { get; set; }

    [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "El stock es obligatorio.")]
    [System.ComponentModel.DataAnnotations.Range(0, int.MaxValue, ErrorMessage = "El stock no puede ser negativo.")]
    [System.ComponentModel.DataAnnotations.Display(Name = "Stock")]
    public int Stock { get; set; }

    [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "La categoria es obligatoria.")]
    [System.ComponentModel.DataAnnotations.StringLength(60, ErrorMessage = "La categoria no puede superar los 60 caracteres.")]
    [System.ComponentModel.DataAnnotations.Display(Name = "Categoria")]
    public string Categoria { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.Display(Name = "Fecha de registro")]
    public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;
}
