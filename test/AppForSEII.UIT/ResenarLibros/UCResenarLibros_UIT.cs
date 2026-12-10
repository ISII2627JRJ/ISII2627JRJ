using AppForSEII.UIT.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForSEII.UIT.ResenarLibros {
    public class UCResenarLibros_UIT : UC_UIT {

        public UCResenarLibros_UIT(ITestOutputHelper output) : base(output) {
            Initial_step_opening_the_web_page();
            selectlibros = new SelectLibrosParaResenar_PO(_driver, _output);
        }

        //usuario cliente del SeedData
        private const string email = "peter@uclm.es";
        private const string password = "OtherPass12$";
        private const string nombre = "Peter";
        private const string apellidos = "Jackson";
        private const string direccion = "Calle Mayor 2";
        private const string telefono = "678371249";

        private const string bolsillo = "Edición de bolsillo";
        private const string tapaDura = "Edición tapa dura";
        private const string tapaBlanda = "Edición tapa blanda";

        private const string libroTitulo1 = "Dune";
        private const string libroEditorial1 = "Gigamesh";
        private const string libroCalificacion1 = "4,8";

        private const string libroTitulo2 = "1984";
        private const string libroEditorial2 = "Planeta";
        private const string libroCalificacion2 = "4,7";

        private const string libroTitulo3 = "El Señor de los Anillos";
        private const string libroEditorial3 = "Minotauro";

        private SelectLibrosParaResenar_PO selectlibros;

        private void Precondition_perform_login() {
            Perform_login(email, password);
        }

        private void InitialStepsForResenarLibros_UIT() {
            Precondition_perform_login();
            //esperamos a que termine el login (que ya no estemos en la página de login)
            var wait = new WebDriverWait(_driver, new TimeSpan(0, 0, 30));
            wait.Until(d => !d.Url.Contains("Account/Login"));
            //esperamos 3 segundos a que la página de inicio termine de cargar antes de pulsar el menú
            System.Threading.Thread.Sleep(3000);
            _driver.FindElement(By.Id("ResenarLibros")).Click();
            //esperamos 2 segundos a que la página termine de cargar y se llame a la API
            System.Threading.Thread.Sleep(2000);
        }


        //los libros se muestran ordenados por título
        public static IEnumerable<object[]> TestCasesFor_UC4_1_2_3_FA0_filtrarLibros() {
            var allTests = new List<object[]> {
                //UC4_1 filtrar por género
                new object[] { "Terror", "", new List<string[]> {
                    new string[] { "Drácula", bolsillo, "Terror", "Salamandra", "Bram Stoker", "4,3", "26/05/1897" },
                    new string[] { "El Resplandor", tapaDura, "Terror", "Plaza & Janés", "Stephen King", "4,5", "28/01/1977" },
                    new string[] { "It", bolsillo, "Terror", "Plaza & Janés", "Stephen King", "4,6", "15/09/1986" }, } },
                //UC4_2 filtrar por tipo de libro
                new object[] { "", tapaBlanda, new List<string[]> {
                    new string[] { "Bajo la misma estrella", tapaBlanda, "Romántica", "Plaza & Janés", "John Green", "4,2", "10/01/2012" },
                    new string[] { "El código Da Vinci", tapaBlanda, "Misterio", "Planeta", "Dan Brown", "4,1", "18/03/2003" },
                    new string[] { "La sombra del viento", tapaBlanda, "Misterio", "Planeta", "Carlos Ruiz Zafón", "4,7", "01/04/2001" }, } },
                //UC4_3 filtrar por género y tipo de libro
                new object[] { "Ciencia Ficción", bolsillo, new List<string[]> {
                    new string[] { libroTitulo2, bolsillo, "Ciencia Ficción", libroEditorial2, "George Orwell", libroCalificacion2, "08/06/1949" },
                    new string[] { libroTitulo1, bolsillo, "Ciencia Ficción", libroEditorial1, "Frank Herbert", libroCalificacion1, "01/08/1965" },
                    new string[] { "Fundación", bolsillo, "Ciencia Ficción", "Gigamesh", "Isaac Asimov", "4,5", "01/05/1951" }, } },
            };

            return allTests;
        }

        [Theory]
        [MemberData(nameof(TestCasesFor_UC4_1_2_3_FA0_filtrarLibros))]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC4_1_2_3_FA0_filtrarPorGeneroYTipoLibro(string filtroGenero, string filtroTipoLibro,
            List<string[]> expectedLibros) {
            //Arrange

            //Act
            InitialStepsForResenarLibros_UIT();

            selectlibros.FiltrarLibros(filtroGenero, filtroTipoLibro);

            //Assert
            Assert.True(selectlibros.CheckListaLibros(expectedLibros));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC4_4_FA0_filtrarSinResultados() {
            //Arrange
            var expectedMessage = "No hay libros que cumplan los filtros seleccionados.";

            //Act
            InitialStepsForResenarLibros_UIT();

            selectlibros.FiltrarLibros("Romántica", tapaDura);

            //Assert
            Assert.True(selectlibros.CheckMensajeSinLibros(expectedMessage), $"Error: no se muestra el mensaje: {expectedMessage}");
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC4_5_FA1_HacerResenaNoDisponible() {
            //Arrange

            //Act
            InitialStepsForResenarLibros_UIT();

            selectlibros.FiltrarLibros("", "");

            //Assert
            Assert.True(selectlibros.CheckHacerResenaDesactivado(), "El botón Hacer reseña debería estar desactivado");
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC4_6_FA1_SeleccionarYQuitarLibro() {
            //Arrange

            //Act
            InitialStepsForResenarLibros_UIT();

            selectlibros.FiltrarLibros("", "");
            selectlibros.SeleccionarLibros(new List<string> { libroTitulo1 });
            selectlibros.EliminarLibro(libroTitulo1);

            //Assert
            Assert.True(selectlibros.CheckSinLibrosSeleccionados(), "Error: la lista de libros a reseñar debería estar vacía");
            Assert.True(selectlibros.CheckHacerResenaDesactivado(), "El botón Hacer reseña debería estar desactivado");
        }
        
        //abre directamente la página de detalle de una reseña (después de iniciar sesión)
        private void InitialStepsForDetalleResena_UIT(int resenaId, string emailUsuario, string passwordUsuario) {
            Perform_login(emailUsuario, passwordUsuario);
            //esperamos a que termine el login (que ya no estemos en la página de login)
            var wait = new WebDriverWait(_driver, new TimeSpan(0, 0, 30));
            wait.Until(d => !d.Url.Contains("Account/Login"));
            _driver.Navigate().GoToUrl(_URI + $"resenas/detalleresena?ResenaID={resenaId}");
            //esperamos 3 segundos a que la página termine de cargar y se llame a la API
            System.Threading.Thread.Sleep(3000);
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC4_7_Detalle_ResenaExistente() {
            //Arrange
            var detailresena = new DetailResena_PO(_driver, _output);
            //reseña 1 del SeedData: la hizo Peter con El Señor de los Anillos (5) y Dune (4)
            var expectedResenaItems = new List<string[]> {
                new string[] { libroTitulo3, libroEditorial3, tapaDura, "5 / 5", "Una obra maestra que todo el mundo debe leer." },
                new string[] { libroTitulo1, libroEditorial1, bolsillo, "4 / 5", "Muy buen libro de ciencia ficción, me encantó." }, };

            //Act
            InitialStepsForDetalleResena_UIT(1, email, password);

            //Assert
            Assert.True(detailresena.CheckDatosResena("Grandes clásicos", nombre, apellidos, telefono),
                "Error: el detalle de la reseña no es el esperado");
            Assert.True(detailresena.CheckListaLibros(expectedResenaItems),
                "Error: los libros reseñados no son los esperados");
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC4_8_Detalle_ResenaNoExiste() {
            //Arrange
            var detailresena = new DetailResena_PO(_driver, _output);
            var expectedError = "no existe una reseña con id=99";

            //Act
            InitialStepsForDetalleResena_UIT(99, email, password);

            //Assert
            Assert.True(detailresena.CheckMensajeError(expectedError), $"Error esperado: {expectedError}");
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC4_9_Detalle_ResenaDeOtroUsuario() {
            //Arrange
            var detailresena = new DetailResena_PO(_driver, _output);
            var expectedError = "Error! No tienes permiso para ver esta reseña";

            //Act
            //la reseña 1 es de Peter, pero entramos con Elena
            InitialStepsForDetalleResena_UIT(1, "elena@uclm.es", "Password1234%");

            //Assert
            Assert.True(detailresena.CheckMensajeError(expectedError), $"Error esperado: {expectedError}");
        }
    }
    
}