using AppForSEII.UIT.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForSEII.UIT.ResenarLibros {
    public class SelectLibrosParaResenar_PO : PageObject {

        private By _generoBy = By.Id("selectGenero");
        private By _tipoLibroBy = By.Id("selectTipoLibro");
        private By _buscarLibrosBy = By.Id("buscarLibros");
        private By _hacerResenaBy = By.Id("hacerResenaButton");
        private By _tablaDeLibrosBy = By.Id("TablaDeLibros");
        private By _sinLibrosBy = By.Id("SinLibros");
        private By _sinLibrosSeleccionadosBy = By.Id("SinLibrosSeleccionados");

        private IWebElement _genero() => _driver.FindElement(_generoBy);
        private IWebElement _tipoLibro() => _driver.FindElement(_tipoLibroBy);
        private IWebElement _buscarLibrosButton() => _driver.FindElement(_buscarLibrosBy);
        private IWebElement _hacerResenaButton() => _driver.FindElement(_hacerResenaBy);

        public SelectLibrosParaResenar_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output) {
        }

        public void FiltrarLibros(string generoSeleccionado, string tipoLibroSeleccionado) {
            //si no se selecciona ningún filtro se muestran todos
            if (generoSeleccionado == "") generoSeleccionado = "Todos";
            if (tipoLibroSeleccionado == "") tipoLibroSeleccionado = "Todos";

            Reintentar(() => {
                WaitForBeingVisible(_buscarLibrosBy);
                //esperamos a que los desplegables tengan las opciones (se cargan a partir de los libros)
                EsperarOpcion(_generoBy, generoSeleccionado);
                EsperarOpcion(_tipoLibroBy, tipoLibroSeleccionado);

                new SelectElement(_genero()).SelectByText(generoSeleccionado);
                new SelectElement(_tipoLibro()).SelectByText(tipoLibroSeleccionado);

                _buscarLibrosButton().Click();
            });
            //esperamos 2 segundos a que se recargue la tabla, ya que hay que esperar a que se llame a la API
            System.Threading.Thread.Sleep(2000);
        }

        public void SeleccionarLibros(List<string> titulosLibros) {
            foreach (var titulo in titulosLibros) {
                By botonAnadir = By.Id($"libroAResenar_{titulo}");
                WaitForBeingVisible(botonAnadir);
                                Reintentar(() => Pulsar(botonAnadir));
                //esperamos medio segundo a que Blazor añada el libro a la lista antes de pulsar el siguiente
                System.Threading.Thread.Sleep(500);
            }
        }
        
        //pulsa el elemento; si otro elemento lo tapa (ElementClickInterceptedException), lo pulsa con JavaScript
        private void Pulsar(By elementoBy) {
            IWebElement elemento = _driver.FindElement(elementoBy);
            //movemos la página para que el elemento quede en el centro de la pantalla
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", elemento);
            try {
                elemento.Click();
            }
            catch (ElementClickInterceptedException) {
                ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].click();", _driver.FindElement(elementoBy));
            }
        }

        public void EliminarLibro(string titulo) {
            By botonEliminar = By.Id($"eliminarLibro_{titulo}");
            WaitForBeingVisible(botonEliminar);
            Reintentar(() => _driver.FindElement(botonEliminar).Click());
        }

        public void HacerResena() {
            WaitForBeingClickable(_hacerResenaBy);
                        Reintentar(() => Pulsar(_hacerResenaBy));
        }

        public bool CheckListaLibros(List<string[]> expectedLibros) {
            return ReintentarComprobacion(() => CheckBodyTable(expectedLibros, _tablaDeLibrosBy));
        }

        public bool CheckMensajeSinLibros(string expectedMessage) {
            WaitForBeingVisible(_sinLibrosBy);
            return _driver.FindElement(_sinLibrosBy).Text.Contains(expectedMessage);
        }

        public bool CheckHacerResenaDesactivado() {
            //devuelve true si el botón está desactivado
            return ReintentarComprobacion(() => !(_hacerResenaButton().Enabled));
        }

        public bool CheckSinLibrosSeleccionados() {
                        //esperamos a que Blazor quite el libro de la lista y muestre el mensaje (máximo 30 segundos)
            WaitForBeingVisible(_sinLibrosSeleccionadosBy);
            return _driver.FindElement(_sinLibrosSeleccionadosBy).Displayed;
        }

        //espera a que el desplegable tenga la opción indicada
        private void EsperarOpcion(By desplegable, string texto) {
            var wait = new WebDriverWait(_driver, new TimeSpan(0, 0, 30));
            wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
            wait.Until(d => new SelectElement(d.FindElement(desplegable)).Options.Any(o => o.Text == texto));
        }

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
    }
}