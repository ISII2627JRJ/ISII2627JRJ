using AppForSEII.UIT.Shared;
using System;
using System.Collections.Generic;

namespace AppForSEII.UIT.ReponerLibros {
    public class CrearReposicion_PO : PageObject {

        private By _nombreBy = By.Id("Nombre");
        private IWebElement _nombre() => _driver.FindElement(_nombreBy);
        private IWebElement _apellidos() => _driver.FindElement(By.Id("Apellidos"));
        private IWebElement _telefono() => _driver.FindElement(By.Id("Telefono"));
        private IWebElement _metodoPago() => _driver.FindElement(By.Id("MetodoPago"));
        private IWebElement _comentario() => _driver.FindElement(By.Id("Comentario"));

        private By _modalBy = By.Id("DialogOKSaveDelete");

        public CrearReposicion_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output) {
        }

        public void RellenarDatosReposicion(string nombre, string apellidos, string telefono,
            string metodoPago, string comentario) {
            WaitForBeingVisible(_nombreBy);
            _nombre().SendKeys(nombre);
            _apellidos().SendKeys(apellidos);
            _telefono().SendKeys(telefono);

            SelectElement selectElement = new SelectElement(_metodoPago());
            selectElement.SelectByText(metodoPago);

            //el comentario es opcional
            if (comentario != "")
                _comentario().SendKeys(comentario);
        }

        public void IntroducirCantidad(string cantidad, string titulo) {
            WaitForBeingVisible(_nombreBy);
            //la casilla de la cantidad está en la fila del libro
            IWebElement cantidadLibro = _driver.FindElement(By.Id("DatosLibro_" + titulo))
                .FindElement(By.TagName("input"));
            //se selecciona la cantidad que había (2) y se sustituye por la nueva
            cantidadLibro.SendKeys(Keys.Control + "a");
            cantidadLibro.SendKeys(cantidad);
            //el tabulador hace que Blazor recoja el cambio y recalcule el precio total
            cantidadLibro.SendKeys(Keys.Tab);
        }

        public void QuitarLibro(string titulo) {
            WaitForBeingVisible(_nombreBy);
            _driver.FindElement(By.Id("DatosLibro_" + titulo))
                .FindElement(By.ClassName("btn-close")).Click();
        }

        public void PulsarReponer() {
            WaitForBeingClickable(By.Id("Submit"));
            _driver.FindElement(By.Id("Submit")).Click();
        }

        public void PulsarModificarLibros() {
            _driver.FindElement(By.Id("ModificarLibros")).Click();
        }

        public bool CheckListaLibros(List<string[]> expectedLibros) {
            return CheckBodyTable(expectedLibros, By.Id("TablaDeLibrosAReponer"));
        }

        public bool CheckErrorValidacion(string expectedError) {
            WaitForBeingVisible(By.ClassName("validation-errors"));
            return _driver.PageSource.Contains(expectedError);
        }

        public bool CheckMensajeError(string expectedError) {
            return CheckModalBodyText(expectedError, _modalBy);
        }

        public bool CheckPrecioTotal(string precioTotal) {
            return _driver.FindElement(By.XPath("//b[text()='Precio total:']/..")).Text.Contains(precioTotal);
        }

        public bool CheckReponerDesactivado() {
            return !(_driver.FindElement(By.Id("Submit")).Enabled);
        }

        public bool CheckDatosReposicion(string nombre, string apellidos, string telefono,
            string metodoPago, string comentario) {
            WaitForBeingVisible(_nombreBy);
            bool result = true;
            result = result && _nombre().GetDomProperty("value") == nombre;
            result = result && _apellidos().GetDomProperty("value") == apellidos;
            result = result && _telefono().GetDomProperty("value") == telefono;
            result = result && new SelectElement(_metodoPago()).SelectedOption.Text == metodoPago;
            result = result && _comentario().GetDomProperty("value") == comentario;
            return result;
        }

        public bool CheckCantidad(string cantidad, string titulo) {
            return _driver.FindElement(By.Id("DatosLibro_" + titulo))
                .FindElement(By.TagName("input")).GetDomProperty("value") == cantidad;
        }
    }
}