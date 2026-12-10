using AppForSEII.UIT.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForSEII.UIT.ComprarLibros {
    public class SelectLibrosParaComprar_PO : PageObject {

        private By _generoBy = By.Id("selectGenero");
        private By _precioMaxBy = By.Id("precioMax");


        private By _mostrarCarritoBy = By.Id("mostrarCarrito");
        private By _buscarLibrosBy = By.Id("buscarLibros");
        private By _comprarButtonBy = By.Id("Comprar");

        private By _tablaDeLibrosBy = By.Id("TablaDeLibros");
        private By _modalBy = By.Id("DialogOKSaveDelete");

        private IWebElement _genero() => _driver.FindElement(_generoBy);
        //esto es un atajo para:
        // private IWebElement _genero() {return _driver.FindElement(By.Id("selectGenero"));}

        private IWebElement _precioMax() => _driver.FindElement(_precioMaxBy);
        private IWebElement _mostrarCarritoButton() => _driver.FindElement(_mostrarCarritoBy);
        private IWebElement _buscarLibrosButton() => _driver.FindElement(_buscarLibrosBy);
        private IWebElement _comprarButton() => _driver.FindElement(_comprarButtonBy);


        public SelectLibrosParaComprar_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output) {

        }


        public void FiltrarLibros(string generoSeleccionado, string precioMax) {
            //si no se selecciona ningún género se muestran todos
            if (generoSeleccionado == "") generoSeleccionado = "Todos";

            //si Blazor recarga la página mientras filtramos, se vuelve a intentar
            Reintentar(() => {
                WaitForBeingVisible(_precioMaxBy);

                //esperamos a que el género aparezca en el desplegable (se carga a partir de los libros)
                if (generoSeleccionado != "Todos")
                    WaitForBeingVisible(By.Id($"generoSeleccionado_{generoSeleccionado}"));

                //se crea el objeto para manejar el desplegable
                SelectElement selectElement = new SelectElement(_genero());
                //se selecciona el género en el desplegable
                selectElement.SelectByText(generoSeleccionado);

                _precioMax().Clear();
                _precioMax().SendKeys(precioMax);

                _buscarLibrosButton().Click();
            });
            //esperamos 2 segundos (2000 milisegundos) a que se recargue la tabla, ya que hay que esperar a que se llame a la API
            System.Threading.Thread.Sleep(2000);

        }

        //Blazor puede volver a pintar la página mientras el test la usa y entonces los elementos
        //"caducan" (StaleElementReferenceException). En ese caso esperamos 1 segundo y lo repetimos (máximo 5 veces)
               //Blazor puede volver a pintar la página mientras el test la usa y entonces los elementos
        //"caducan" (StaleElementReferenceException), o un botón puede estar tapado por otro elemento
        //(ElementClickInterceptedException). En ese caso esperamos 1 segundo y lo repetimos (máximo 5 veces)
        private void Reintentar(Action accion) {
            for (int intento = 1; ; intento++) {
                try {
                    accion();
                    return;
                }
                catch (Exception e) when ((e is StaleElementReferenceException || e is ElementClickInterceptedException) && intento < 5) {
                    System.Threading.Thread.Sleep(1000);
                }
            }
        }

        private bool ReintentarComprobacion(Func<bool> comprobacion) {
            bool resultado = false;
            Reintentar(() => { resultado = comprobacion(); });
            return resultado;
        }

              public void SeleccionarLibros(List<string> titulosLibros) {
            //esperamos hasta que los libros se puedan seleccionar
            foreach (var titulo in titulosLibros) {
                By botonAnadir = By.Id($"libroAComprar_{titulo}");
                WaitForBeingVisible(botonAnadir);
                Reintentar(() => {
                    //movemos la página para que el botón quede en el centro de la pantalla y nada lo tape
                    ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});",
                        _driver.FindElement(botonAnadir));
                    _driver.FindElement(botonAnadir).Click();
                });
            }
        }

              public void ComprarLibros() {
            WaitForBeingClickable(_comprarButtonBy);
            Reintentar(() => {
                //movemos la página para que el botón quede en el centro de la pantalla y la barra de arriba no lo tape
                ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});",
                    _comprarButton());
                _comprarButton().Click();
            });
        }

        public void ModificarCarrito(string titulo) {
            _mostrarCarritoButton().Click();
            WaitForBeingVisible(By.Id($"removeLibro_{titulo}"));
            _driver.FindElement(By.Id($"removeLibro_{titulo}")).Click();

        }

        public bool CheckListaLibros(List<string[]> expectedLibros) {

            return ReintentarComprobacion(() => CheckBodyTable(expectedLibros, _tablaDeLibrosBy));
        }

        public bool CheckComprarLibrosDesactivado() {
            //devuelve true si el botón está desactivado
            return ReintentarComprobacion(() => !(_comprarButton().Enabled));
        }

        public bool CheckCarritoCompra(string precio) {
            return _mostrarCarritoButton().Text.Contains(precio);
        }

        public bool CheckMensajeErrorNoHayLibros(string expectedError) {
            return _driver.PageSource.Contains(expectedError);

        }

        public bool CheckMensajeError(string expectedError) {
            return ReintentarComprobacion(() => CheckModalBodyText(expectedError, _modalBy));
        }

    }
}