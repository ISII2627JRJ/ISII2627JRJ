using AppForSEII.UIT.Shared;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace AppForSEII.UIT.ReponerLibros {
    public class UCReponerLibros_UIT : UC_UIT {

        //misma base de datos que usan la API y la Web (appsettings.json)
        private const string connectionString =
            "Server=localhost\\SQLEXPRESS;Initial Catalog=AppForSEII_Web-26-27;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";

        public UCReponerLibros_UIT(ITestOutputHelper output) : base(output) {
            //antes de cada test los libros del SeedData vuelven a tener stock 0,
            //porque al reponerlos desaparecen de la lista de libros para reponer
            RestaurarLibrosSinStock();
            Initial_step_opening_the_web_page();
            selectlibros = new SelectLibrosParaReponer_PO(_driver, _output);
        }

        private const string nombre = "Elena";
        private const string apellidos = "Navarro Martínez";
        private const string telefono = "678371248";
        private const string comentario = "Reposición urgente por alta demanda";

        //libros sin stock del SeedData
        private const string libroResplandor = "El Resplandor";
        private const string libroIt = "It";
        private const string libroOrgullo = "Orgullo y prejuicio";
        private const string libroSombra = "La sombra del viento";
        private const string libroEstrella = "Bajo la misma estrella";
        private const string stephenKing = "Stephen King";

        //filas de la tabla del select: título, género, fecha de lanzamiento, precio de reposición y autor
        private static readonly string[] filaResplandor = { libroResplandor, "Terror", "28/01/1977", "16 €", stephenKing };
        private static readonly string[] filaIt = { libroIt, "Terror", "15/09/1986", "18 €", stephenKing };
        private static readonly string[] filaOrgullo = { libroOrgullo, "Romántica", "28/01/1813", "6 €", "Jane Austen" };
        private static readonly string[] filaSombra = { libroSombra, "Misterio", "01/04/2001", "13 €", "Carlos Ruiz Zafón" };
        private static readonly string[] filaEstrella = { libroEstrella, "Romántica", "10/01/2012", "10 €", "John Green" };

        private SelectLibrosParaReponer_PO selectlibros;

        private void EjecutarSQL(string sql) {
            using var connection = new SqlConnection(connectionString);
            connection.Open();
            using var command = new SqlCommand(sql, connection);
            command.ExecuteNonQuery();
        }

        private void RestaurarLibrosSinStock() {
            EjecutarSQL("UPDATE [dbo].[Libros] SET [Stock] = 0 WHERE [Titulo] IN " +
                "(N'El Resplandor', N'It', N'Orgullo y prejuicio', N'La sombra del viento', N'Bajo la misma estrella')");
        }

        private void Precondition_perform_login() {
            //el caso de uso Reponer libros lo realiza el administrador
            Perform_login("elena@uclm.es", "Password1234%");
        }

        private void InitialStepsForReponerLibros_UIT() {
            Precondition_perform_login();
            var wait = new WebDriverWait(_driver, new TimeSpan(0, 0, 30));
            wait.Until(d => !d.Url.Contains("Account/Login"));
            System.Threading.Thread.Sleep(3000);
            _driver.FindElement(By.Id("ReponerLibros")).Click();
            System.Threading.Thread.Sleep(2000);
        }

        // ======================= SELECT =======================

        public static IEnumerable<object[]> TestCasesFor_UC2_4_5_6_FA1_filtrarLibros() {
            var allTests = new List<object[]> {
                //UC2_4 filtrar por autor
                new object[] { stephenKing, "", new List<string[]> { filaResplandor, filaIt } },
                //UC2_5 filtrar por género
                new object[] { "", "Romántica", new List<string[]> { filaEstrella, filaOrgullo } },
                //UC2_6 filtrar por autor y género
                new object[] { "Jane Austen", "Romántica", new List<string[]> { filaOrgullo } },
            };
            return allTests;
        }

        [Theory]
        [MemberData(nameof(TestCasesFor_UC2_4_5_6_FA1_filtrarLibros))]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_4_5_6_FA1_filtrarPorAutorYGenero(string filtroAutor, string filtroGenero,
            List<string[]> expectedLibros) {
            //Act
            InitialStepsForReponerLibros_UIT();
            selectlibros.FiltrarLibros(filtroAutor, filtroGenero);

            //Assert
            Assert.True(selectlibros.CheckListaLibros(expectedLibros));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_7_FA1_filtrarSinResultados() {
            //Arrange
            var expectedMessage = "No hay libros disponibles para reponer";

            //Act
            InitialStepsForReponerLibros_UIT();
            selectlibros.FiltrarLibros("Autor que no existe", "");

            //Assert
            Assert.True(selectlibros.CheckMensajeNoHayLibros(expectedMessage));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_8_FA0_NoHayLibrosParaReponer() {
            //Arrange
            var expectedMessage = "No hay libros disponibles para reponer";
            //todos los libros pasan a tener stock, así que no hay ninguno para reponer
            EjecutarSQL("UPDATE [dbo].[Libros] SET [Stock] = 5 WHERE [Stock] = 0");

            try {
                //Act
                InitialStepsForReponerLibros_UIT();
                selectlibros.FiltrarLibros("", "");

                //Assert
                Assert.True(selectlibros.CheckMensajeNoHayLibros(expectedMessage), "Error: se muestran libros para reponer");
            }
            finally {
                RestaurarLibrosSinStock();
            }
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_9_FA2_ReponerLibrosNoDisponible() {
            //Act
            InitialStepsForReponerLibros_UIT();
            selectlibros.FiltrarLibros("", "");

            //Assert
            Assert.True(selectlibros.CheckReponerLibrosDesactivado(), "El botón Reponer libros debería estar desactivado");
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_10_FA3_SeleccionarYQuitarDelCarrito() {
            //Act
            InitialStepsForReponerLibros_UIT();
            selectlibros.FiltrarLibros("", "");
            selectlibros.SeleccionarLibros(new List<string> { libroEstrella });
            selectlibros.ModificarCarrito(libroEstrella);

            //Assert
            Assert.True(selectlibros.CheckCarritoReposicion("0 €"));
            Assert.True(selectlibros.CheckReponerLibrosDesactivado(), "El botón Reponer libros debería estar desactivado");
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_11_PrecioTotalDelCarrito() {
            //Act
            InitialStepsForReponerLibros_UIT();
            selectlibros.FiltrarLibros("", "");
            selectlibros.SeleccionarLibros(new List<string> { libroEstrella, libroSombra });

            //Assert: 10 + 13 = 23
            Assert.True(selectlibros.CheckCarritoReposicion("23 €"));
        }

                // ======================= DETAILS =======================

        private void InitialStepsForDetalleReposicion_UIT(int reposicionId) {
            Precondition_perform_login();
            var wait = new WebDriverWait(_driver, new TimeSpan(0, 0, 30));
            wait.Until(d => !d.Url.Contains("Account/Login"));
            _driver.Navigate().GoToUrl(_URI + $"reposiciones/detallereposicion?ReposicionID={reposicionId}");
            System.Threading.Thread.Sleep(3000);
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_12_Detalle_ReposicionExistente() {
            //Arrange
            var detailreposicion = new DetailReposicion_PO(_driver, _output);
            //reposición 1 del SeedData: Elena con PayPal, 10 x El Resplandor y 20 x It
            var expectedLibros = new List<string[]> {
                new string[] { libroResplandor, stephenKing, "10" },
                new string[] { libroIt, stephenKing, "20" }, };

            //Act
            InitialStepsForDetalleReposicion_UIT(1);

            //Assert
            Assert.True(detailreposicion.CheckDatosReposicion(nombre, apellidos, telefono, "PayPal",
                "Reposición urgente de libros sin stock", "520 €"), "Error: el detalle de la reposición no es el esperado");
            Assert.True(detailreposicion.CheckListaLibros(expectedLibros), "Error: los libros repuestos no son los esperados");
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_13_Detalle_ReposicionNoExiste() {
            //Arrange
            var detailreposicion = new DetailReposicion_PO(_driver, _output);
            var expectedError = "Error! No existe una reposición con id=999";

            //Act
            InitialStepsForDetalleReposicion_UIT(999);

            //Assert
            Assert.True(detailreposicion.CheckMensajeErrorReposicionNoExiste(expectedError), $"Error esperado: {expectedError}");
        }

                // ======================= CREATE (flujo básico) =======================

        public static IEnumerable<object[]> TestCasesFor_UC2_1_2_3_FlujoBasico() {
            var allTests = new List<object[]> {
                //UC2_1 Visa sin comentario: 2 x 16 + 3 x 18 = 86
                new object[] { "Visa", "",
                    new List<string> { libroResplandor, libroIt }, new List<string> { "2", "3" },
                    new List<string[]> { new string[] { libroResplandor, stephenKing, "2" },
                                         new string[] { libroIt, stephenKing, "3" }, },
                    "86 €" },
                //UC2_2 GooglePay con comentario: 4 x 13 = 52
                new object[] { "GooglePay", comentario,
                    new List<string> { libroSombra }, new List<string> { "4" },
                    new List<string[]> { new string[] { libroSombra, "Carlos Ruiz Zafón", "4" }, },
                    "52 €" },
                //UC2_3 PayPal: 5 x 10 = 50
                new object[] { "PayPal", "",
                    new List<string> { libroEstrella }, new List<string> { "5" },
                    new List<string[]> { new string[] { libroEstrella, "John Green", "5" }, },
                    "50 €" },
            };
            return allTests;
        }

        [Theory]
        [MemberData(nameof(TestCasesFor_UC2_1_2_3_FlujoBasico))]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_1_2_3_FlujoBasico(string metodoPago, string comentarioReposicion, List<string> titulos,
            List<string> cantidades, List<string[]> expectedLibros, string precioTotal) {
            //Arrange
            var crearreposicion = new CrearReposicion_PO(_driver, _output);
            var detailreposicion = new DetailReposicion_PO(_driver, _output);

            try {
                //Act
                InitialStepsForReponerLibros_UIT();
                selectlibros.FiltrarLibros("", "");
                selectlibros.SeleccionarLibros(titulos);
                selectlibros.ReponerLibros();

                crearreposicion.RellenarDatosReposicion(nombre, apellidos, telefono, metodoPago, comentarioReposicion);
                for (int i = 0; i < titulos.Count; i++)
                    crearreposicion.IntroducirCantidad(cantidades[i], titulos[i]);
                crearreposicion.PulsarReponer();
                crearreposicion.PressOkModalDialog();

                //Assert
                Assert.True(detailreposicion.CheckDetalleReposicion(nombre, apellidos, telefono, metodoPago,
                    DateTime.Now, comentarioReposicion, precioTotal), "Error: el detalle de la reposición no es el esperado");
                Assert.True(detailreposicion.CheckListaLibros(expectedLibros), "Error: los libros repuestos no son los esperados");
            }
            finally {
                //los libros repuestos vuelven a tener stock 0 para no afectar a otros tests
                RestaurarLibrosSinStock();
            }
        }

        // ======================= CREATE (flujos alternativos) =======================

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_14_FA3_QuitarUnLibroDeLaReposicion() {
            //Arrange
            var crearreposicion = new CrearReposicion_PO(_driver, _output);

            //Act
            InitialStepsForReponerLibros_UIT();
            selectlibros.FiltrarLibros("", "");
            selectlibros.SeleccionarLibros(new List<string> { libroResplandor, libroIt });
            selectlibros.ReponerLibros();
            crearreposicion.QuitarLibro(libroIt);

            //Assert: queda El Resplandor con la cantidad inicial 2 -> 2 x 16 = 32
            var expectedLibros = new List<string[]> { new string[] { libroResplandor, stephenKing, "16 €" }, };
            Assert.True(crearreposicion.CheckListaLibros(expectedLibros));
            Assert.True(crearreposicion.CheckPrecioTotal("32 €"));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_15_FA3_QuitarTodosLosLibrosDeLaReposicion() {
            //Arrange
            var crearreposicion = new CrearReposicion_PO(_driver, _output);

            //Act
            InitialStepsForReponerLibros_UIT();
            selectlibros.FiltrarLibros("", "");
            selectlibros.SeleccionarLibros(new List<string> { libroEstrella });
            selectlibros.ReponerLibros();
            crearreposicion.QuitarLibro(libroEstrella);

            //Assert
            Assert.True(crearreposicion.CheckPrecioTotal("0 €"));
            Assert.True(crearreposicion.CheckReponerDesactivado(), "El botón Reponer debería estar desactivado");
        }

        [Theory]
        [InlineData("", apellidos, telefono, "", "The Nombre field is required.")]
        [InlineData(nombre, "", telefono, "", "The Apellidos field is required.")]
        [InlineData(nombre, apellidos, "", "", "The Telefono field is required.")]
        [InlineData(nombre, apellidos, telefono, "Muy corto", "The field Comentario must be a string with a minimum length of 20 and a maximum length of 100.")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_16_17_18_19_FA4_testingErrorsMandatorydata(string nombreUsuario, string apellidosUsuario,
            string telefonoUsuario, string comentarioReposicion, string expectedMessageError) {
            //Arrange
            var crearreposicion = new CrearReposicion_PO(_driver, _output);

            //Act
            InitialStepsForReponerLibros_UIT();
            selectlibros.FiltrarLibros("", "");
            selectlibros.SeleccionarLibros(new List<string> { libroEstrella });
            selectlibros.ReponerLibros();
            crearreposicion.RellenarDatosReposicion(nombreUsuario, apellidosUsuario, telefonoUsuario, "Visa", comentarioReposicion);
            crearreposicion.PulsarReponer();

            //Assert
            Assert.True(crearreposicion.CheckErrorValidacion(expectedMessageError), $"Error esperado: {expectedMessageError}");
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_20_FA4_CantidadNoMayorQueUno() {
            //Arrange
            var crearreposicion = new CrearReposicion_PO(_driver, _output);
            var expectedMessageError = "La cantidad a reponer de cada libro debe ser mayor que 1";

            //Act
            InitialStepsForReponerLibros_UIT();
            selectlibros.FiltrarLibros("", "");
            selectlibros.SeleccionarLibros(new List<string> { libroEstrella });
            selectlibros.ReponerLibros();
            crearreposicion.RellenarDatosReposicion(nombre, apellidos, telefono, "Visa", "");
            crearreposicion.IntroducirCantidad("1", libroEstrella);
            crearreposicion.PulsarReponer();

            //Assert
            Assert.True(crearreposicion.CheckMensajeError(expectedMessageError), $"Error esperado: {expectedMessageError}");
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_21_FA5_ModificarLibrosSeleccionados() {
            //Arrange
            var crearreposicion = new CrearReposicion_PO(_driver, _output);

            //Act
            InitialStepsForReponerLibros_UIT();
            selectlibros.FiltrarLibros("", "");
            selectlibros.SeleccionarLibros(new List<string> { libroResplandor });
            selectlibros.ReponerLibros();
            crearreposicion.RellenarDatosReposicion(nombre, apellidos, telefono, "GooglePay", comentario);
            crearreposicion.IntroducirCantidad("3", libroResplandor);
            crearreposicion.PulsarModificarLibros();
            //añadimos It a la reposición
            selectlibros.SeleccionarLibros(new List<string> { libroIt });
            selectlibros.ReponerLibros();

            //Assert: los datos no se pierden y se añade el nuevo libro con la cantidad inicial (2)
            Assert.True(crearreposicion.CheckDatosReposicion(nombre, apellidos, telefono, "GooglePay", comentario),
                "Error: se han perdido los datos de la reposición");
            Assert.True(crearreposicion.CheckCantidad("3", libroResplandor));
            Assert.True(crearreposicion.CheckCantidad("2", libroIt));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_22_ExamenSprint3(){
            var crearreposicion = new CrearReposicion_PO(_driver, _output);
            var detailreposicion = new DetailReposicion_PO(_driver, _output);
            var expectedLibros = new List<string[]>{
            new string[] { libroSombra, "Carlos Ruiz Zafón", "3"}, };
            try{
            InitialStepsForReponerLibros_UIT();
            selectlibros.FiltrarLibros(stephenKing, "");
            selectlibros.SeleccionarLibros(new List<string> {libroResplandor});
            selectlibros.FiltrarLibros("", "Misterio");
            selectlibros.SeleccionarLibros(new List<string>{libroSombra});
            selectlibros.ModificarCarrito(libroResplandor);
            selectlibros.ReponerLibros();
            crearreposicion.RellenarDatosReposicion(nombre, apellidos, telefono, "Visa", comentario);
            crearreposicion.IntroducirCantidad("3", libroSombra);
            crearreposicion.PulsarReponer();
            crearreposicion.PressOkModalDialog();

            Assert.True(detailreposicion.CheckDetalleReposicion(nombre, apellidos, telefono, "Visa",
            DateTime.Now, comentario, "39 €"), "Error: el detalle de la reposición no es el esperado");
            Assert.True(detailreposicion.CheckListaLibros(expectedLibros), "Error: los libros repuestos no son los esperados");
            }finally{
            RestaurarLibrosSinStock();}   
        }
    }
}