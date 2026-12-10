using AppForSEII.UIT.Shared;
using System;
using System.Collections.Generic;

namespace AppForSEII.UIT.ReponerLibros {
    public class DetailReposicion_PO : PageObject {

        public DetailReposicion_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output) {
        }

        public bool CheckDatosReposicion(string nombre, string apellidos, string telefono,
            string metodoPago, string comentario, string precioTotal) {
            WaitForBeingVisible(By.Id("PrecioTotal"));
            bool result = true;
            result = result && _driver.FindElement(By.Id("Nombre")).Text.Contains(nombre);
            result = result && _driver.FindElement(By.Id("Apellidos")).Text.Contains(apellidos);
            result = result && _driver.FindElement(By.Id("Telefono")).Text.Contains(telefono);
            result = result && _driver.FindElement(By.Id("MetodoPago")).Text.Contains(metodoPago);
            result = result && _driver.FindElement(By.Id("PrecioTotal")).Text.Contains(precioTotal);

            //el comentario solo se muestra si se ha introducido
            if (comentario != "")
                result = result && _driver.FindElement(By.Id("Comentario")).Text.Contains(comentario);

            return result;
        }

        public bool CheckDetalleReposicion(string nombre, string apellidos, string telefono,
            string metodoPago, DateTime fechaReposicion, string comentario, string precioTotal) {
            bool result = CheckDatosReposicion(nombre, apellidos, telefono, metodoPago, comentario, precioTotal);

            var actualFecha = DateTime.Parse(_driver.FindElement(By.Id("FechaReposicion")).Text);
            result = result && ((actualFecha - fechaReposicion) < new TimeSpan(0, 1, 0));

            return result;
        }

        public bool CheckListaLibros(List<string[]> expectedLibros) {
            return CheckBodyTable(expectedLibros, By.Id("LibrosRepuestos"));
        }

        public bool CheckMensajeErrorReposicionNoExiste(string expectedError) {
            WaitForBeingVisible(By.Id("ErrorsShown"));
            return _driver.FindElement(By.Id("ErrorsShown")).Text.Contains(expectedError);
        }
    }
}