using AppForSEII.Web.API;

namespace AppForSEII.Web
{
    public class CompraStateContainer
    {
        //se crea una compra vacía cuando se crea una instancia de CompraStateContainer
        public CompraForCreateDTO Compra { get; private set; } = new CompraForCreateDTO()
        {
            CompraItems = new List<CompraItemDTO>()
        };

        public event Action? OnChange;

        private void NotifyStateChanged() => OnChange?.Invoke();

        //añade un libro al carrito de la compra
        public void AddLibroToCompra(LibroParaComprarDTO libro)
        {
            //antes de añadir el libro comprobamos que no se haya añadido ya
            if (!Compra.CompraItems.Any(ci => ci.LibroId == libro.Id))
                Compra.CompraItems.Add(new CompraItemDTO()
                {
                    LibroId = libro.Id,
                    Titulo = libro.Titulo,
                    Genero = libro.Genero,
                    Editorial = libro.Editorial,
                    Precio = libro.PrecioCompra,
                    //la cantidad se pide en el paso 5 (formulario de la compra)
                    Cantidad = 1
                }
            );
            ComputeTotalPrice();
        }

        //el precio total es la suma del precio de cada libro por su cantidad
        private void ComputeTotalPrice()
        {
            Compra.TotalPrice = Compra.CompraItems.Sum(ci => ci.Precio * ci.Cantidad);
        }

        //elimina un libro del carrito
        public void RemoveCompraItemToBuy(CompraItemDTO item)
        {
            Compra.CompraItems.Remove(item);
            ComputeTotalPrice();
        }

        //vacía el carrito
        public void ClearCompraCart()
        {
            Compra.CompraItems.Clear();
            Compra.TotalPrice = 0;
        }

        //cuando la compra ya se ha realizado, se crea una compra nueva sin datos
        public void CompraProcessed()
        {
            Compra = new CompraForCreateDTO()
            {
                CompraItems = new List<CompraItemDTO>()
            };
        }
    }
}