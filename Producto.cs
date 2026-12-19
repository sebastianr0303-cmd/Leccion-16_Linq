class Producto
{
    public string Nombre { get; set; } = "";
    public string Categoria { get; set; } = "";
    public double Precio { get; set; }
    public int Cantidad { get; set; }

    public Producto(string nombre, string categoria, double precio, int cantidad)
    {
        Nombre = nombre;
        Categoria = categoria;
        Precio = precio;
        Cantidad = cantidad;
    }

    public override string ToString()
    {
        return $"{Nombre} ({Categoria}) - RD${Precio:F2} - Cantidad: {Cantidad}";
    }
}
