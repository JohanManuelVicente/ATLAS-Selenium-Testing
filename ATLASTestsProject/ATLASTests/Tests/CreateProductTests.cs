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
    public class CreateProductTests
    {
        private LoginPage loginPage;
        private ProductsPage productsPage;
        private string baseUrl = "http://localhost:3000/login.html"; // Cambia según tu URL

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
            Thread.Sleep(3000); // ← Aumenté el tiempo de espera

            // ⚠️ AGREGAR ESTA LÍNEA:
            productsPage.NavigateToProductsTab(); // ← ESTO ES LO QUE FALTABA
        }

        [Test, Order(1)]
        [Category("Create")]
        [Description("TC-004: Crear producto exitosamente con datos válidos")]
        public void TC004_CrearProductoExitoso_CaminoFeliz()
        {
            ReportHelper.CreateTest("TC-004: Crear Producto Exitosamente", "Verificar que se puede crear un producto típico con datos válidos");

            try
            {
                ReportHelper.LogInfo("Paso 1: Hacer clic en botón + Nuevo Producto");
                productsPage.ClickNewProductButton();
                string screenshot1 = DriverHelper.TakeScreenshot("TC004_Step1");
                ReportHelper.AttachScreenshot(screenshot1, "Modal de creación abierto");

                ReportHelper.LogInfo("Paso 2: Ingresar 'Sancocho' en campo Nombre");
                productsPage.EnterProductName("Sancocho");
                string screenshot2 = DriverHelper.TakeScreenshot("TC004_Step2");
                ReportHelper.AttachScreenshot(screenshot2, "Nombre ingresado");

                ReportHelper.LogInfo("Paso 3: Seleccionar 'Santo Domingo' en campo Provincia");
                productsPage.SelectProvince("Santo Domingo");
                string screenshot3 = DriverHelper.TakeScreenshot("TC004_Step3");
                ReportHelper.AttachScreenshot(screenshot3, "Provincia seleccionada");

                ReportHelper.LogInfo("Paso 4: Ingresar descripción válida");
                productsPage.EnterProductDescription("Plato tradicional dominicano con carnes y vegetales");
                string screenshot4 = DriverHelper.TakeScreenshot("TC004_Step4");
                ReportHelper.AttachScreenshot(screenshot4, "Descripción ingresada");

                ReportHelper.LogInfo("Paso 5: Hacer clic en botón Guardar");
                productsPage.ClickSaveButton();
                Thread.Sleep(2000);
                string screenshot5 = DriverHelper.TakeScreenshot("TC004_Step5");
                ReportHelper.AttachScreenshot(screenshot5, "Producto guardado");

                ReportHelper.LogInfo("Paso 6: Verificar que el producto aparece en la tabla");
                Assert.IsTrue(productsPage.IsProductDisplayedInTable("Sancocho"), "El producto no aparece en la tabla");
                string screenshot6 = DriverHelper.TakeScreenshot("TC004_Step6");
                ReportHelper.AttachScreenshot(screenshot6, "Producto visible en tabla");

                ReportHelper.LogPass("TC-004: Producto creado exitosamente - PASSED");
            }
            catch (Exception ex)
            {
                string screenshot = DriverHelper.TakeScreenshot("TC004_Error");
                ReportHelper.AttachScreenshot(screenshot, "Error capturado");
                ReportHelper.LogFail($"TC-004: FAILED - {ex.Message}");
                throw;
            }
        }

        [Test, Order(2)]
        [Category("Create")]
        [Description("TC-005: Crear producto con campos vacíos")]
        public void TC005_CrearProductoCamposVacios_PruebaNegativa()
        {
            ReportHelper.CreateTest("TC-005: Crear Producto con Campos Vacíos", "Verificar que el sistema rechaza creación con campos vacíos");

            try
            {
                ReportHelper.LogInfo("Paso 1: Hacer clic en botón + Nuevo Producto");
                productsPage.ClickNewProductButton();
                string screenshot1 = DriverHelper.TakeScreenshot("TC005_Step1");
                ReportHelper.AttachScreenshot(screenshot1, "Modal de creación abierto");

                ReportHelper.LogInfo("Paso 2: Dejar campo Nombre vacío");
                string screenshot2 = DriverHelper.TakeScreenshot("TC005_Step2");
                ReportHelper.AttachScreenshot(screenshot2, "Campo nombre vacío");

                ReportHelper.LogInfo("Paso 3: Dejar campo Provincia sin seleccionar");
                string screenshot3 = DriverHelper.TakeScreenshot("TC005_Step3");
                ReportHelper.AttachScreenshot(screenshot3, "Provincia no seleccionada");

                ReportHelper.LogInfo("Paso 4: Hacer clic en botón Guardar");
                productsPage.ClickSaveButton();
                Thread.Sleep(1000);
                string screenshot4 = DriverHelper.TakeScreenshot("TC005_Step4");
                ReportHelper.AttachScreenshot(screenshot4, "Intento de guardar");

                ReportHelper.LogInfo("Paso 5: Verificar que muestra mensaje de error");
                string errorMsg = productsPage.GetSweetAlertMessage();
                Assert.IsTrue(errorMsg.Contains("obligatorios") || errorMsg.Contains("requeridos"), "No se mostró mensaje de campos obligatorios");
                string screenshot5 = DriverHelper.TakeScreenshot("TC005_Step5");
                ReportHelper.AttachScreenshot(screenshot5, "Mensaje de error mostrado");
                productsPage.CloseSweetAlert();

                ReportHelper.LogPass("TC-005: Validación de campos vacíos funciona correctamente - PASSED");
            }
            catch (Exception ex)
            {
                string screenshot = DriverHelper.TakeScreenshot("TC005_Error");
                ReportHelper.AttachScreenshot(screenshot, "Error capturado");
                ReportHelper.LogFail($"TC-005: FAILED - {ex.Message}");
                throw;
            }
        }

        [Test, Order(3)]
        [Category("Create")]
        [Description("TC-006: Crear producto con nombre muy corto")]
        public void TC006_CrearProductoNombreCorto_PruebaDeLimites()
        {
            ReportHelper.CreateTest("TC-006: Crear Producto con Nombre Muy Corto", "Verificar validación de longitud mínima de nombre");

            try
            {
                ReportHelper.LogInfo("Paso 1: Hacer clic en botón + Nuevo Producto");
                productsPage.ClickNewProductButton();
                string screenshot1 = DriverHelper.TakeScreenshot("TC006_Step1");
                ReportHelper.AttachScreenshot(screenshot1, "Modal de creación abierto");

                ReportHelper.LogInfo("Paso 2: Ingresar 'AB' (2 caracteres) en campo Nombre");
                productsPage.EnterProductName("AB");
                string screenshot2 = DriverHelper.TakeScreenshot("TC006_Step2");
                ReportHelper.AttachScreenshot(screenshot2, "Nombre corto ingresado");

                ReportHelper.LogInfo("Paso 3: Seleccionar provincia válida");
                productsPage.SelectProvince("Santo Domingo");
                string screenshot3 = DriverHelper.TakeScreenshot("TC006_Step3");
                ReportHelper.AttachScreenshot(screenshot3, "Provincia seleccionada");

                ReportHelper.LogInfo("Paso 4: Ingresar descripción válida");
                productsPage.EnterProductDescription("Descripción de prueba para validar límite mínimo");
                string screenshot4 = DriverHelper.TakeScreenshot("TC006_Step4");
                ReportHelper.AttachScreenshot(screenshot4, "Descripción ingresada");

                ReportHelper.LogInfo("Paso 5: Hacer clic en botón Guardar");
                productsPage.ClickSaveButton();
                Thread.Sleep(1000);
                string screenshot5 = DriverHelper.TakeScreenshot("TC006_Step5");
                ReportHelper.AttachScreenshot(screenshot5, "Intento de guardar");

                ReportHelper.LogInfo("Verificar que muestra mensaje de validación de longitud mínima");
                string errorMsg = productsPage.GetSweetAlertMessage();
                Assert.IsTrue(errorMsg.Contains("3 caracteres") || errorMsg.Contains("mínimo"), "No se mostró mensaje de longitud mínima");
                string screenshot6 = DriverHelper.TakeScreenshot("TC006_Step6");
                ReportHelper.AttachScreenshot(screenshot6, "Mensaje de validación mostrado");

                productsPage.CloseSweetAlert();

                ReportHelper.LogPass("TC-006: Validación de longitud mínima funciona correctamente - PASSED");
            }
            catch (Exception ex)
            {
                string screenshot = DriverHelper.TakeScreenshot("TC006_Error");
                ReportHelper.AttachScreenshot(screenshot, "Error capturado");
                ReportHelper.LogFail($"TC-006: FAILED - {ex.Message}");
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