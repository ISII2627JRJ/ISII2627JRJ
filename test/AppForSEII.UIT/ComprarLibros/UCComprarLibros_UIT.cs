using AppForSEII.UIT.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForSEII.UIT.ComprarLibros {
    public class UCComprarLibros_UIT : UC_UIT {

        public UCComprarLibros_UIT(ITestOutputHelper output) : base(output) {
            Initial_step_opening_the_web_page();
            selectlibros = new SelectLibrosParaComprar_PO(_driver, _output);
        }

        private const string nombre = "Elena";
        private const string apellidos = "Navarro Martínez";
        private const string direccion = "Calle Principal 1";
        private const string telefono = "678371248";

        private const string libroTitulo1 = "1984";
        private const string libroGenero1 = "Ciencia Ficción";
        private const string libroEditorial1 = "Planeta";
        private const string libroPrecio1 = "11,95";
        private const string libroFecha1 = "08/06/1949";

        private const string libroTitulo2 = "Dune";
        private const string libroGenero2 = "Ciencia Ficción";
        private const string libroEditorial2 = "Gigamesh";
        private const string libroPrecio2 = "18,9";

        private const string libroTitulo3 = "El Señor de los Anillos";
        private const string libroGenero3 = "Fantasía";
        private const string libroEditorial3 = "Minotauro";
        private const string libroPrecio3 = "20,5";

        private const string libroTitulo4 = "Drácula";
        private const string libroGenero4 = "Terror";
        private const string libroEditorial4 = "Salamandra";
        private const string libroPrecio4 = "9,95";

        private const string libroTitulo5 = "Harry Potter y la piedra filosofal";
        private const string libroGenero5 = "Fantasía";
        private const string libroEditorial5 = "Salamandra";
        private const string libroPrecio5 = "16,95";

        private const string libroTitulo6 = "El nombre del viento";

        private SelectLibrosParaComprar_PO selectlibros;

        private void Precondition_perform_login() {
            Perform_login("elena@uclm.es", "Password1234%");
        }

                private void InitialStepsForComprarLibros_UIT() {
            Precondition_perform_login();
            //esperamos a que termine el login (que ya no estemos en la página de login)
            var wait = new WebDriverWait(_driver, new TimeSpan(0, 0, 30));
            wait.Until(d => !d.Url.Contains("Account/Login"));
            //esperamos 3 segundos a que la página de inicio termine de cargar antes de pulsar el menú
            System.Threading.Thread.Sleep(3000);
            _driver.FindElement(By.Id("ComprarLibros")).Click();
            //esperamos 2 segundos a que la página termine de cargar y se llame a la API
            System.Threading.Thread.Sleep(2000);
        }


        public static IEnumerable<object[]> TestCasesFor_UC1_4_5_6_FA1_filtrarLibros() {
            var allTests = new List<object[]> {
                //UC1_4 filtrar por género
                new object[] { "Fantasía", "", new List<string[]> {
                    new string[] { "El nombre del viento", "24,9 €", "27/03/2007", "Fantasía", "Plaza & Janés" },
                    new string[] { libroTitulo3, libroPrecio3 + " €", "29/07/1954", libroGenero3, libroEditorial3 },
                    new string[] { libroTitulo5, libroPrecio5 + " €", "26/06/1997", libroGenero5, libroEditorial5 },
                    new string[] { "Juego de tronos", "22,9 €", "01/08/1996", "Fantasía", "Gigamesh" }, } },
                //UC1_5 filtrar por precio máximo
                new object[] { "", "11", new List<string[]> {
                    new string[] { "Asesinato en el Orient Express", "10,9 €", "01/01/1934", "Misterio", "Planeta" },
                    new string[] { libroTitulo4, libroPrecio4 + " €", "26/05/1897", libroGenero4, libroEditorial4 }, } },
                //UC1_6 filtrar por género y precio máximo
                new object[] { libroGenero1, "12", new List<string[]> {
                    new string[] { libroTitulo1, libroPrecio1 + " €", libroFecha1, libroGenero1, libroEditorial1 }, } },
            };

            return allTests;
        }

        [Theory]
        [MemberData(nameof(TestCasesFor_UC1_4_5_6_FA1_filtrarLibros))]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_4_5_6_FA1_filtrarPorGeneroYPrecio(string filtroGenero, string filtroPrecioMax,
            List<string[]> expectedLibros) {
            //Arrange

            //Act
            InitialStepsForComprarLibros_UIT();

            selectlibros.FiltrarLibros(filtroGenero, filtroPrecioMax);

            //Assert            
            Assert.True(selectlibros.CheckListaLibros(expectedLibros));

        }


        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_7_FA1_filtrarSinResultados() {
            //Arrange
            var expectedMessage = "No hay libros disponibles para comprar";
            //Act
            InitialStepsForComprarLibros_UIT();

            selectlibros.FiltrarLibros(libroGenero4, "5");

            //Assert
            Assert.True(selectlibros.CheckMensajeErrorNoHayLibros(expectedMessage));

        }


        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_8_FA1_precioMaximoNegativo() {
            //Arrange
            var error = "El precio máximo no puede ser negativo";

            //Act
            InitialStepsForComprarLibros_UIT();

            selectlibros.FiltrarLibros("", "-1");

            //Assert

            //este mensaje se muestra si falla el assert
            Assert.True(selectlibros.CheckMensajeError(error), $"Error en la ventana de mensaje: {error}");

        }


        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_9_FA2_ComprarLibrosNoDisponible() {
            //Arrange

            //Act
            InitialStepsForComprarLibros_UIT();

            selectlibros.FiltrarLibros("", "");


            //Assert            
            Assert.True(selectlibros.CheckComprarLibrosDesactivado(), "El botón Comprar libros debería estar desactivado");
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_10_FA2_SeleccionarYQuitarDelCarrito() {
            //Arrange

            //Act
            InitialStepsForComprarLibros_UIT();

            selectlibros.FiltrarLibros("", "");
            selectlibros.SeleccionarLibros(new List<string> { libroTitulo1 });
            selectlibros.ModificarCarrito(libroTitulo1);


            //Assert            
            Assert.True(selectlibros.CheckCarritoCompra("0 €"));
            Assert.True(selectlibros.CheckComprarLibrosDesactivado(), "El botón Comprar libros debería estar desactivado");
        }


        [Fact(Skip = "Primero hay que poner el stock de los libros a 0 usando el script dbo.Libros.Stock0")]
        //[Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_22_FA0_NoHayLibrosDisponibles() {
            //Arrange

            var expectedMessage = "No hay libros disponibles para comprar";
            //Act
            InitialStepsForComprarLibros_UIT();

            selectlibros.FiltrarLibros("", "");

            //Assert
            //este mensaje se muestra si falla el assert
            Assert.True(selectlibros.CheckMensajeErrorNoHayLibros(expectedMessage), "Error: se muestran libros para comprar");

        }


        
        //abre directamente la página de detalle de una compra (después de iniciar sesión)
        private void InitialStepsForDetalleCompra_UIT(int compraId) {
            Precondition_perform_login();
            //esperamos a que termine el login (que ya no estemos en la página de login)
            var wait = new WebDriverWait(_driver, new TimeSpan(0, 0, 30));
            wait.Until(d => !d.Url.Contains("Account/Login"));
            _driver.Navigate().GoToUrl(_URI + $"compras/detallecompra?CompraID={compraId}");
            //esperamos 3 segundos a que la página termine de cargar y se llame a la API
            System.Threading.Thread.Sleep(3000);
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_Detalle_CompraExistente() {
            //Arrange
            var detailcompra = new DetailCompra_PO(_driver, _output);
            //compra 1 del SeedData: la hizo Peter con Visa, 2 x El Señor de los Anillos y 3 x Dune
            var expectedCompraItems = new List<string[]> {
                new string[] { libroTitulo3, libroGenero3, libroEditorial3, libroPrecio3 + " €", "2" },
                new string[] { libroTitulo2, libroGenero2, libroEditorial2, libroPrecio2 + " €", "3" }, };

            //Act
            InitialStepsForDetalleCompra_UIT(1);

            //Assert
            Assert.True(detailcompra.CheckDatosCompra("Peter", "Jackson", "Calle Mayor 2", "678371249",
                "Visa", "", "97,7 €"), "Error: el detalle de la compra no es el esperado");
            Assert.True(detailcompra.CheckListaLibros(expectedCompraItems),
                "Error: los libros comprados no son los esperados");
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_Detalle_CompraNoExiste() {
            //Arrange
            var detailcompra = new DetailCompra_PO(_driver, _output);
            var expectedError = "Error! No existe una compra con id=99";

            //Act
            InitialStepsForDetalleCompra_UIT(99);

            //Assert
            Assert.True(detailcompra.CheckMensajeErrorCompraNoExiste(expectedError), $"Error esperado: {expectedError}");
        }

    }
}