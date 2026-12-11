using AppForSEII.UIT.Shared;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForSEII.UIT.ResenarLibros
{
    public class DetailResena_PO : PageObject
    {

        private By _tituloResenaBy = By.Id("TituloResena");
        private By _errorsShownBy = By.Id("ErrorsShown");

        public DetailResena_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
        {
        }

        public bool CheckDatosResena(string tituloResena, string nombre, string apellidos, string telefono)
        {
            //esperamos a la tabla de datos de la reseña, que solo existe en la página de detalle
            //(la página de crear la reseña también tiene un elemento con id="TituloResena")
            WaitForBeingVisible(By.Id("DatosResena"));
            bool result = true;
            result = result && _driver.FindElement(_tituloResenaBy).Text.Contains(tituloResena);
            result = result && _driver.FindElement(By.Id("NombreApellidos")).Text.Contains($"{nombre} {apellidos}");
            result = result && _driver.FindElement(By.Id("Telefono")).Text.Contains(telefono);
            return result;
        }

        public bool CheckDetalleResena(string tituloResena, string nombre, string apellidos, string telefono, DateTime fechaResena)
        {
            bool result = CheckDatosResena(tituloResena, nombre, apellidos, telefono);

            //la fecha se muestra con el formato dd/MM/yyyy HH:mm
            var actualFecha = DateTime.ParseExact(_driver.FindElement(By.Id("FechaResena")).Text,
                "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
            result = result && (Math.Abs((actualFecha - fechaResena).TotalMinutes) < 2);

            return result;
        }

        public bool CheckListaLibros(List<string[]> expectedResenaItems)
        {
            return CheckBodyTable(expectedResenaItems, By.Id("LibrosResenados"));
        }

        public bool CheckMensajeError(string expectedError)
        {
            WaitForBeingVisible(_errorsShownBy);
            return _driver.FindElement(_errorsShownBy).Text.Contains(expectedError);
        }
    }
}