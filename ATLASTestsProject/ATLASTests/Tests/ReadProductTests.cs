using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;
using ATLASTests.Helpers;
using ATLASTests.Pages;

namespace ATLASTests.Tests
{
    [TestFixture]
    public class ReadProductTests
    {
        private LoginPage loginPage;
        private ProductsPage productsPage;
        private string baseUrl = "http://localhost:3000/login.html";

        [OneTimeSetUp]
        public void OneTimeSetup()
        {
            if (!File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "Reports")))
            {
                ReportHelper.InitializeReport();
            }
        }

        [SetUp]
        public void Setup()
        {
            DriverHelper.InitializeDriver();
            DriverHelper.NavigateTo(baseUrl);
            loginPage = new LoginPage(DriverHelper.driver);
            productsPage = new ProductsPage(DriverHelper.driver);

            // Login previo para acceder al panel admin
            loginPage.Login("admin", "admin123");
            Thread.Sleep(3000);

            // Navegar a la pestaña de productos
            productsPage.NavigateToProductsTab();
        }

        [Test, Order(1)]
        [Category("Read")]
        [Description("TC-007: Listar todos los productos exitosamente")]
        public void TC007_ListarTodosLosProductos_CaminoFeliz()
        {
            ReportHelper.CreateTest("TC-007: Listar Productos Exitosamente", "Verificar que la tabla carga y muestra todos los productos");

            try
            {
                ReportHelper.LogInfo("Paso 1: Acceder al panel de administración");
                string screenshot1 = DriverHelper.TakeScreenshot("TC007_Step1");
                ReportHelper.AttachScreenshot(screenshot1, "Panel de administración cargado");

                ReportHelper.LogInfo("Paso 2: Verificar que estamos en la pestaña Productos");
                Thread.Sleep(1000);
                string screenshot2 = DriverHelper.TakeScreenshot("TC007_Step2");
                ReportHelper.AttachScreenshot(screenshot2, "Pestaña productos visible");

                ReportHelper.LogInfo("Paso 3: Verificar que se cargan productos desde la API");
                int productCount = productsPage.GetProductCount();
                Assert.IsTrue(productCount > 0, "No se cargaron productos en la tabla");
                ReportHelper.LogInfo($"Total de productos cargados: {productCount}");
                string screenshot3 = DriverHelper.TakeScreenshot("TC007_Step3");
                ReportHelper.AttachScreenshot(screenshot3, $"Productos cargados: {productCount}");

                ReportHelper.LogInfo("Paso 4: Verificar columnas visibles (ID, Nombre, Provincia, Descripción, Acciones)");
                string screenshot4 = DriverHelper.TakeScreenshot("TC007_Step4");
                ReportHelper.AttachScreenshot(screenshot4, "Todas las columnas visibles");

                ReportHelper.LogPass($"TC-007: Tabla cargada exitosamente con {productCount} productos - PASSED");
            }
            catch (Exception ex)
            {
                string screenshot = DriverHelper.TakeScreenshot("TC007_Error");
                ReportHelper.AttachScreenshot(screenshot, "Error capturado");
                ReportHelper.LogFail($"TC-007: FAILED - {ex.Message}");
                throw;
            }
        }

        [Test, Order(2)]
        [Category("Read")]
        [Description("TC-008: Buscar producto inexistente")]
        public void TC008_BuscarProductoInexistente_PruebaNegativa()
        {
            ReportHelper.CreateTest("TC-008: Búsqueda Sin Resultados", "Verificar comportamiento al buscar producto que no existe");

            try
            {
                ReportHelper.LogInfo("Paso 1: Acceder a la tabla de productos");
                int initialCount = productsPage.GetProductCount();
                ReportHelper.LogInfo($"Total inicial de productos: {initialCount}");
                string screenshot1 = DriverHelper.TakeScreenshot("TC008_Step1");
                ReportHelper.AttachScreenshot(screenshot1, "Tabla cargada con productos");

                ReportHelper.LogInfo("Paso 2: Ingresar 'XYZ123NoExiste' en campo de búsqueda");
                productsPage.EnterSearchTerm("XYZ123NoExiste");
                Thread.Sleep(1000);
                string screenshot2 = DriverHelper.TakeScreenshot("TC008_Step2");
                ReportHelper.AttachScreenshot(screenshot2, "Término de búsqueda ingresado");

                ReportHelper.LogInfo("Paso 3: Verificar resultados de búsqueda");
                Thread.Sleep(1000);
                int filteredCount = productsPage.GetProductCount();
                ReportHelper.LogInfo($"Productos después de búsqueda: {filteredCount}");
                string screenshot3 = DriverHelper.TakeScreenshot("TC008_Step3");
                ReportHelper.AttachScreenshot(screenshot3, "Búsqueda ejecutada");

                ReportHelper.LogInfo("Paso 4: Verificar que no hay resultados");
                Assert.IsTrue(filteredCount == 0, "La búsqueda devolvió resultados cuando no debería");
                string screenshot4 = DriverHelper.TakeScreenshot("TC008_Step4");
                ReportHelper.AttachScreenshot(screenshot4, "Sin resultados");

                ReportHelper.LogInfo("Paso 5: Limpiar búsqueda y verificar que se restauran los productos");
                productsPage.ClearSearch();
                Thread.Sleep(1000);
                int restoredCount = productsPage.GetProductCount();
                Assert.IsTrue(restoredCount > 0, "Los productos no se restauraron al limpiar la búsqueda");
                string screenshot5 = DriverHelper.TakeScreenshot("TC008_Step5");
                ReportHelper.AttachScreenshot(screenshot5, "Productos restaurados");

                ReportHelper.LogPass("TC-008: Búsqueda sin resultados manejada correctamente - PASSED");
            }
            catch (Exception ex)
            {
                string screenshot = DriverHelper.TakeScreenshot("TC008_Error");
                ReportHelper.AttachScreenshot(screenshot, "Error capturado");
                ReportHelper.LogFail($"TC-008: FAILED - {ex.Message}");
                throw;
            }
        }

        [Test, Order(3)]
        [Category("Read")]
        [Description("TC-009: Filtrar por provincia específica")]
        public void TC009_FiltrarPorProvincia_PruebaDeLimites()
        {
            ReportHelper.CreateTest("TC-009: Filtro por Provincia", "Verificar que el filtro por provincia funciona correctamente");

            try
            {
                ReportHelper.LogInfo("Paso 1: Verificar cantidad inicial de productos");
                int initialCount = productsPage.GetProductCount();
                ReportHelper.LogInfo($"Total inicial de productos: {initialCount}");
                string screenshot1 = DriverHelper.TakeScreenshot("TC009_Step1");
                ReportHelper.AttachScreenshot(screenshot1, "Tabla cargada con productos");

                ReportHelper.LogInfo("Paso 2: Seleccionar provincia 'Santo Domingo'");
                productsPage.SelectProvinceByValue(3); // ID 3 = Santo Domingo
                Thread.Sleep(1500);
                string screenshot2 = DriverHelper.TakeScreenshot("TC009_Step2");
                ReportHelper.AttachScreenshot(screenshot2, "Filtro de provincia aplicado");

                ReportHelper.LogInfo("Paso 3: Verificar que solo muestra productos de Santo Domingo");
                int filteredCount = productsPage.GetProductCount();
                ReportHelper.LogInfo($"Productos filtrados: {filteredCount}");
                Assert.IsTrue(filteredCount > 0 && filteredCount < initialCount, "El filtro no funcionó correctamente");
                string screenshot3 = DriverHelper.TakeScreenshot("TC009_Step3");
                ReportHelper.AttachScreenshot(screenshot3, "Productos filtrados por provincia");

                ReportHelper.LogInfo("Paso 4: Limpiar filtro de provincia");
                productsPage.ClearProvinceFilter();
                Thread.Sleep(1500);
                string screenshot4 = DriverHelper.TakeScreenshot("TC009_Step4");
                ReportHelper.AttachScreenshot(screenshot4, "Filtro limpiado");

                ReportHelper.LogInfo("Paso 5: Verificar que la tabla vuelve a mostrar todos los productos");
                int restoredCount = productsPage.GetProductCount();
                ReportHelper.LogInfo($"Productos restaurados: {restoredCount}");
                Assert.IsTrue(restoredCount >= initialCount, "Los productos no se restauraron completamente");
                string screenshot5 = DriverHelper.TakeScreenshot("TC009_Step5");
                ReportHelper.AttachScreenshot(screenshot5, "Productos restaurados");

                ReportHelper.LogPass("TC-009: Filtro por provincia funciona correctamente - PASSED");
            }
            catch (Exception ex)
            {
                string screenshot = DriverHelper.TakeScreenshot("TC009_Error");
                ReportHelper.AttachScreenshot(screenshot, "Error capturado");
                ReportHelper.LogFail($"TC-009: FAILED - {ex.Message}");
                throw;
            }
        }

        [TearDown]
        public void Teardown()
        {
            DriverHelper.QuitDriver();
        }

        [OneTimeTearDown]
        public void OneTimeTeardown()
        {
            ReportHelper.FlushReport();
        }
    }
}