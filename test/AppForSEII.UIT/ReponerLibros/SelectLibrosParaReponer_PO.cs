using AppForSEII.UIT.Shared;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AppForSEII.UIT.ReponerLibros {
    public class SelectLibrosParaReponer_PO : PageObject {

        private By _autorBy = By.Id("autor");
        private By _generoBy = By.Id("selectGenero");
        private By _mostrarCarritoBy = By.Id("mostrarCarrito");
        private By _buscarLibrosBy = By.Id("buscarLibros");
        private By _reponerButtonBy = By.Id("Reponer");
        private By _tablaDeLibrosBy = By.Id("TablaDeLibros");

        private IWebElement _autor() => _driver.FindElement(_autorBy);
        private IWebElement _genero() => _driver.FindElement(_generoBy);
        private IWebElement _mostrarCarritoButton() => _driver.FindElement(_mostrarCarritoBy);
        private IWebElement _buscarLibrosButton() => _driver.FindElement(_buscarLibrosBy);
        private IWebElement _reponerButton() => _driver.FindElement(_reponerButtonBy);

        public SelectLibrosParaReponer_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output) {
        }

        public void FiltrarLibros(string autor, string generoSeleccionado) {
            //si no se selecciona ningún género se muestran todos
            if (generoSeleccionado == "") generoSeleccionado = "Todos";

            Reintentar(() => {
                WaitForBeingVisible(_autorBy);

                //esperamos a que el género aparezca en el desplegable (se carga a partir de los libros)
                if (generoSeleccionado != "Todos")
                    WaitForBeingVisible(By.Id($"generoSeleccionado_{generoSeleccionado}"));

                SelectElement selectElement = new SelectElement(_genero());
                selectElement.SelectByText(generoSeleccionado);

                _autor().Clear();
                _autor().SendKeys(autor);

                _buscarLibrosButton().Click();
            });
            //esperamos 2 segundos a que se recargue la tabla (hay que llamar a la API)
            System.Threading.Thread.Sleep(2000);
        }

        //si Blazor vuelve a pintar la página mientras el test la usa, se repite la acción (máximo 5 veces)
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
            foreach (var titulo in titulosLibros) {
                By botonAnadir = By.Id($"libroAReponer_{titulo}");
                WaitForBeingVisible(botonAnadir);
                Reintentar(() => {
                    //movemos la página para que el botón quede en el centro y nada lo tape
                    ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});",
                        _driver.FindElement(botonAnadir));
                    _driver.FindElement(botonAnadir).Click();
                });
            }
        }

        public void ReponerLibros() {
            WaitForBeingClickable(_reponerButtonBy);
            Reintentar(() => {
                ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});",
                    _reponerButton());
                _reponerButton().Click();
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

                public bool CheckReponerLibrosDesactivado() {
            //esperamos hasta 10 segundos a que Blazor repinte la página y desactive el botón
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
            try {
                return wait.Until(d => !d.FindElement(_reponerButtonBy).Enabled);
            }
            catch (WebDriverTimeoutException) {
                return false;
            }
        }

        public bool CheckCarritoReposicion(string precio) {
            //esperamos a que el carrito muestre exactamente ese precio (así "10 €" no cuenta como "0 €")
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
            try {
                return wait.Until(d => d.FindElement(_mostrarCarritoBy).Text.Contains($": {precio}"));
            }
            catch (WebDriverTimeoutException) {
                return false;
            }
        }

        public bool CheckMensajeNoHayLibros(string expectedMessage) {
            return _driver.PageSource.Contains(expectedMessage);
        }
    }
}