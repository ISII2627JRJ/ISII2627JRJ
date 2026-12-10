using AppForSEII.UIT.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForSEII.UIT.ComprarLibros {
    public class CreateCompra_PO : PageObject {

        private By _nombreBy = By.Id("Nombre");
        private IWebElement _nombre() => _driver.FindElement(_nombreBy);
        private IWebElement _apellidos() => _driver.FindElement(By.Id("Apellidos"));
        private IWebElement _direccion() => _driver.FindElement(By.Id("Direccion"));
        private IWebElement _telefono() => _driver.FindElement(By.Id("Telefono"));
        private IWebElement _metodoPago() => _driver.FindElement(By.Id("MetodoPago"));
        private IWebElement _codigoDescuento() => _driver.FindElement(By.Id("CodigoDescuento"));

        private By _modalBy = By.Id("DialogOKSaveDelete");


        public CreateCompra_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output) {
        }

        public void RellenarDatosCompra(string nombre, string apellidos, string direccion,
            string telefono, string metodoPago, string codigoDescuento) {
            WaitForBeingVisible(_nombreBy);
            _nombre().SendKeys(nombre);
            _apellidos().SendKeys(apellidos);
            _direccion().SendKeys(direccion);
            _telefono().SendKeys(telefono);

            //se crea el objeto para manejar el desplegable
            SelectElement selectElement = new SelectElement(_metodoPago());

            //se selecciona el método de pago en el desplegable
            selectElement.SelectByText(metodoPago);

            _codigoDescuento().SendKeys(codigoDescuento);
        }

        public void IntroducirCantidad(string cantidad, string titulo) {
            //esperamos a que se cargue el formulario de compra
            WaitForBeingVisible(_nombreBy);
            //la casilla de la cantidad está en la fila del libro
            IWebElement cantidadLibro = _driver.FindElement(By.Id("DatosLibro_" + titulo))
                .FindElement(By.TagName("input"));
            //se selecciona la cantidad que había (1) y se sustituye por la nueva
            cantidadLibro.SendKeys(Keys.Control + "a");
            cantidadLibro.SendKeys(cantidad);
        }

        public void QuitarLibro(string titulo) {
            //esperamos a que se cargue el formulario de compra
            WaitForBeingVisible(_nombreBy);
            _driver.FindElement(By.Id("DatosLibro_" + titulo))
                .FindElement(By.ClassName("btn-close")).Click();
        }


        public void PulsarConfirmarCompra() {
            WaitForBeingClickable(By.Id("Submit"));
            _driver.FindElement(By.Id("Submit")).Click();
        }



        public void PulsarModificarLibros() {
            _driver.FindElement(By.Id("ModificarLibros")).Click();
        }

        public bool CheckListaCompraItems(List<string[]> expectedCompraItems) {
            return CheckBodyTable(expectedCompraItems, By.Id("TablaDeCompraItems"));
        }

        public bool CheckErrorValidacion(string expectedError) {
            //esperamos a que se muestre la lista de errores del formulario
            WaitForBeingVisible(By.ClassName("validation-errors"));
            return _driver.PageSource.Contains(expectedError);
        }

        public bool CheckMensajeError(string expectedError) {
            return CheckModalBodyText(expectedError, _modalBy);
        }

        public bool CheckPrecioTotal(string precioTotal) {
            return _driver.FindElement(By.XPath("//b[text()='Precio total:']/..")).Text.Contains(precioTotal);
        }

        public bool CheckConfirmarCompraDesactivado() {
            //devuelve true si el botón está desactivado
            return !(_driver.FindElement(By.Id("Submit")).Enabled);
        }

        public bool CheckDatosCompra(string nombre, string apellidos, string direccion,
            string telefono, string metodoPago, string codigoDescuento) {
            WaitForBeingVisible(_nombreBy);
            bool result = true;
            result = result && _nombre().GetDomProperty("value") == nombre;
            result = result && _apellidos().GetDomProperty("value") == apellidos;
            result = result && _direccion().GetDomProperty("value") == direccion;
            result = result && _telefono().GetDomProperty("value") == telefono;
            result = result && new SelectElement(_metodoPago()).SelectedOption.Text == metodoPago;
            result = result && _codigoDescuento().GetDomProperty("value") == codigoDescuento;

            return result;
        }

        public bool CheckCantidad(string cantidad, string titulo) {
            return _driver.FindElement(By.Id("DatosLibro_" + titulo))
                .FindElement(By.TagName("input")).GetDomProperty("value") == cantidad;
        }

    }
}