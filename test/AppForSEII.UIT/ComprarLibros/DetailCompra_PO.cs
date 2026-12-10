using AppForSEII.UIT.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForSEII.UIT.ComprarLibros {
    public class DetailCompra_PO : PageObject {
        public DetailCompra_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output) {
        }

        public bool CheckDatosCompra(string nombre, string apellidos, string direccion, string telefono,
            string metodoPago, string codigoDescuento, string precioTotal) {
            WaitForBeingVisible(By.Id("PrecioTotal"));
            bool result = true;
            result = result && _driver.FindElement(By.Id("Nombre")).Text.Contains(nombre);
            result = result && _driver.FindElement(By.Id("Apellidos")).Text.Contains(apellidos);
            result = result && _driver.FindElement(By.Id("Direccion")).Text.Contains(direccion);
            result = result && _driver.FindElement(By.Id("Telefono")).Text.Contains(telefono);
            result = result && _driver.FindElement(By.Id("MetodoPago")).Text.Contains(metodoPago);
            result = result && _driver.FindElement(By.Id("PrecioTotal")).Text.Contains(precioTotal);

            //el código de descuento solo se muestra si se ha introducido
            if (codigoDescuento != "")
                result = result && _driver.FindElement(By.Id("CodigoDescuento")).Text.Contains(codigoDescuento);

            return result;
        }

        public bool CheckDetalleCompra(string nombre, string apellidos, string direccion, string telefono,
            string metodoPago, DateTime fechaCompra, string codigoDescuento, string precioTotal) {
            bool result = CheckDatosCompra(nombre, apellidos, direccion, telefono, metodoPago, codigoDescuento, precioTotal);

            var actualFechaCompra = DateTime.Parse(_driver.FindElement(By.Id("FechaCompra")).Text);
            result = result && ((actualFechaCompra - fechaCompra) < new TimeSpan(0, 1, 0));

            return result;

        }

        public bool CheckListaLibros(List<string[]> expectedCompraItems) {
            return CheckBodyTable(expectedCompraItems, By.Id("LibrosComprados"));
        }

        public bool CheckMensajeErrorCompraNoExiste(string expectedError) {
            WaitForBeingVisible(By.Id("ErrorsShown"));
            return _driver.FindElement(By.Id("ErrorsShown")).Text.Contains(expectedError);
        }
    }
}