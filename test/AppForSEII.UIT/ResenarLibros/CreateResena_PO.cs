using AppForSEII.UIT.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForSEII.UIT.ResenarLibros
{
    public class CreateResena_PO : PageObject
    {

        private By _nombreBy = By.Id("Nombre");
        private By _apellidosBy = By.Id("Apellidos");
        private By _direccionBy = By.Id("Direccion");
        private By _telefonoBy = By.Id("Telefono");
        private By _tituloResenaBy = By.Id("TituloResena");
        private By _submitBy = By.Id("Submit");
        private By _modificarLibrosBy = By.Id("ModificarLibros");
        private By _tablaDeResenaItemsBy = By.Id("TablaDeResenaItems");
        private By _errorsShownBy = By.Id("ErrorsShown");
        private By _sinLibrosSeleccionadosBy = By.Id("SinLibrosSeleccionados");

        public CreateResena_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        public void RellenarDatosResena(string nombre, string apellidos, string direccion,
            string telefono, string tituloResena)
        {
            WaitForBeingVisible(_nombreBy);
            Escribir(_nombreBy, nombre);
            Escribir(_apellidosBy, apellidos);
            Escribir(_direccionBy, direccion);
            Escribir(_telefonoBy, telefono);
            Escribir(_tituloResenaBy, tituloResena);
        }

        //pone la calificación (y la descripción, si no está vacía) del libro indicado
        public void ValorarLibro(string titulo, string calificacion, string descripcion)
        {
            WaitForBeingVisible(_nombreBy);
            Reintentar(() =>
            {
                IWebElement fila = _driver.FindElement(By.Id("LibroData_" + titulo));
                //movemos la página para que la fila quede en el centro de la pantalla y nada la tape
                ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", fila);
                new SelectElement(fila.FindElement(By.TagName("select"))).SelectByText(calificacion);
            });
            if (descripcion != "")
            {
                Reintentar(() =>
                {
                    IWebElement fila = _driver.FindElement(By.Id("LibroData_" + titulo));
                    fila.FindElement(By.TagName("input")).SendKeys(descripcion);
                });
            }
        }

        public void QuitarLibro(string titulo)
        {
            WaitForBeingVisible(_nombreBy);
            Reintentar(() => _driver.FindElement(By.Id("LibroData_" + titulo))
                .FindElement(By.ClassName("btn-outline-danger")).Click());
        }

        public void PulsarPublicarResena()
        {
            WaitForBeingClickable(_submitBy);
            Reintentar(() =>
            {
                ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});",
                    _driver.FindElement(_submitBy));
                _driver.FindElement(_submitBy).Click();
            });
        }

        public void ConfirmarPublicacion()
        {
            By okBy = By.Id("Button_DialogOK");
            //esperamos a que se abra la ventana de confirmación
            WaitForBeingClickable(okBy);
            //esperamos 1 segundo a que termine la animación de la ventana antes de pulsar "Save"
            System.Threading.Thread.Sleep(1000);
            Reintentar(() => _driver.FindElement(okBy).Click());
        }

        public void PulsarModificarLibros()
        {
            Reintentar(() => _driver.FindElement(_modificarLibrosBy).Click());
        }

        public bool CheckListaResenaItems(List<string[]> expectedResenaItems)
        {
            //la calificación media se pide a la API después de pintar la página (mientras tanto sale "-"),
            //así que repetimos la comprobación durante 10 segundos hasta que la tabla sea la esperada
            for (int i = 0; i < 10; i++)
            {
                if (ReintentarComprobacion(() => CheckBodyTable(expectedResenaItems, _tablaDeResenaItemsBy)))
                    return true;
                System.Threading.Thread.Sleep(1000);
            }
            return false;
        }

        public bool CheckErrorValidacion(string expectedError)
        {
            //esperamos a que se muestre algún error del formulario (cada error es un <li class="validation-message">)
            WaitForBeingVisible(By.ClassName("validation-message"));
            return _driver.PageSource.Contains(expectedError);
        }

        public bool CheckMensajeError(string expectedError)
        {
            //esperamos hasta 30 segundos a que aparezca el error (puede venir de la API)
            var wait = new WebDriverWait(_driver, new TimeSpan(0, 0, 30));
            wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
            try
            {
                return wait.Until(d => d.FindElement(_errorsShownBy).Text.Contains(expectedError));
            }
            catch (WebDriverTimeoutException)
            {
                _output.WriteLine($"Error esperado: {expectedError} \n Error mostrado: {_driver.FindElement(_errorsShownBy).Text}");
                return false;
            }
        }

        public bool CheckPublicarResenaDesactivado()
        {
            //devuelve true si el botón está desactivado
            return ReintentarComprobacion(() => !(_driver.FindElement(_submitBy).Enabled));
        }

        public bool CheckSinLibrosSeleccionados()
        {
                        //esperamos a que Blazor quite el libro de la lista y muestre el mensaje (máximo 30 segundos)
            WaitForBeingVisible(_sinLibrosSeleccionadosBy);
            return _driver.FindElement(_sinLibrosSeleccionadosBy).Displayed;
        }

        public bool CheckDatosResena(string nombre, string apellidos, string direccion,
            string telefono, string tituloResena)
        {
            WaitForBeingVisible(_nombreBy);
            bool result = true;
            result = result && _driver.FindElement(_nombreBy).GetDomProperty("value") == nombre;
            result = result && _driver.FindElement(_apellidosBy).GetDomProperty("value") == apellidos;
            result = result && _driver.FindElement(_direccionBy).GetDomProperty("value") == direccion;
            result = result && _driver.FindElement(_telefonoBy).GetDomProperty("value") == telefono;
            result = result && _driver.FindElement(_tituloResenaBy).GetDomProperty("value") == tituloResena;
            return result;
        }

        //borra lo que haya en el campo y escribe el texto nuevo
        private void Escribir(By campo, string texto)
        {
            IWebElement elemento = _driver.FindElement(campo);
            elemento.SendKeys(Keys.Control + "a");
            elemento.SendKeys(Keys.Delete);
            elemento.SendKeys(texto);
        }

        private void Reintentar(Action accion)
        {
            for (int intento = 1; ; intento++)
            {
                try
                {
                    accion();
                    return;
                }
                catch (Exception e) when ((e is StaleElementReferenceException || e is ElementClickInterceptedException) && intento < 5)
                {
                    System.Threading.Thread.Sleep(1000);
                }
            }
        }

        private bool ReintentarComprobacion(Func<bool> comprobacion)
        {
            bool resultado = false;
            Reintentar(() => { resultado = comprobacion(); });
            return resultado;
        }
    }
}