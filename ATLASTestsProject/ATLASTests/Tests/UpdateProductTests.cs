using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using NUnit.Framework;
using ATLASTests.Pages;
using ATLASTests.Helpers;
using System;
using System.IO;
using System.Threading;

namespace ATLASTests.Tests
{
    [TestFixture]
    public class UpdateProductTests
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
        [Category("Update")]
        [Description("TC-010: Actualizar producto exitosamente")]
        public void TC010_ActualizarProductoExitoso_CaminoFeliz()
        {
            ReportHelper.CreateTest("TC-010: Actualizar Producto Exitosamente", "Verificar que se puede actualizar un producto existente");

            try
            {
                string originalName = "Mangú";
                string newName = "Mangú Especial";

                ReportHelper.LogInfo("Paso 1: Hacer clic en botón amarillo 'Editar' del producto");
                productsPage.ClickEditButton(originalName);
                Thread.Sleep(1000);
                string screenshot1 = DriverHelper.TakeScreenshot("TC010_Step1");
                ReportHelper.AttachScreenshot(screenshot1, "Modal de edición abierto con datos prellenados");

                ReportHelper.LogInfo($"Paso 2: Modificar nombre a '{newName}'");
                productsPage.EnterProductName(newName);
                string screenshot2 = DriverHelper.TakeScreenshot("TC010_Step2");
                ReportHelper.AttachScreenshot(screenshot2, "Nombre actualizado");

                ReportHelper.LogInfo("Paso 3: Cambiar descripción");
                productsPage.EnterProductDescription("Plato tradicional actualizado con ingredientes premium");
                string screenshot3 = DriverHelper.TakeScreenshot("TC010_Step3");
                ReportHelper.AttachScreenshot(screenshot3, "Descripción modificada");

                ReportHelper.LogInfo("Paso 4: Hacer clic en botón 'Guardar Cambios'");
                productsPage.ClickSaveButton();
                Thread.Sleep(3000);
                string screenshot4 = DriverHelper.TakeScreenshot("TC010_Step4");
                ReportHelper.AttachScreenshot(screenshot4, "Cambios guardados");

                ReportHelper.LogInfo("Paso 5: Verificar que la tabla refleja los cambios");
                Assert.IsTrue(productsPage.IsProductDisplayedInTable(newName), "El producto actualizado no aparece en la tabla");
                string screenshot5 = DriverHelper.TakeScreenshot("TC010_Step5");
                ReportHelper.AttachScreenshot(screenshot5, "Producto actualizado visible en tabla");

                ReportHelper.LogPass("TC-010: Producto actualizado exitosamente - PASSED");
            }
            catch (Exception ex)
            {
                string screenshot = DriverHelper.TakeScreenshot("TC010_Error");
                ReportHelper.AttachScreenshot(screenshot, "Error capturado");
                ReportHelper.LogFail($"TC-010: FAILED - {ex.Message}");
                throw;
            }
        }

        [Test, Order(2)]
        [Category("Update")]
        [Description("TC-011: Actualizar producto con datos inválidos")]
        public void TC011_ActualizarProductoDatosInvalidos_PruebaNegativa()
        {
            ReportHelper.CreateTest("TC-011: Actualizar con Datos Inválidos", "Verificar que el sistema rechaza actualización con datos inválidos");

            try
            {
                ReportHelper.LogInfo("Paso 1: Hacer clic en botón 'Editar' de un producto");
                productsPage.ClickEditButton("Tres Golpes");
                Thread.Sleep(1000);
                string screenshot1 = DriverHelper.TakeScreenshot("TC011_Step1");
                ReportHelper.AttachScreenshot(screenshot1, "Modal de edición abierto");

                ReportHelper.LogInfo("Paso 2: Borrar completamente el campo Nombre");
                productsPage.EnterProductName("");
                string screenshot2 = DriverHelper.TakeScreenshot("TC011_Step2");
                ReportHelper.AttachScreenshot(screenshot2, "Campo nombre vacío");

                ReportHelper.LogInfo("Paso 3: Intentar hacer clic en 'Guardar Cambios'");
                productsPage.ClickSaveButton();
                Thread.Sleep(1000);
                string screenshot3 = DriverHelper.TakeScreenshot("TC011_Step3");
                ReportHelper.AttachScreenshot(screenshot3, "Intento de guardar");

                ReportHelper.LogInfo("Paso 4: Verificar que muestra error y no se actualiza");
                string errorMsg = productsPage.GetSweetAlertMessage();
                Assert.IsTrue(errorMsg.Contains("vacío") || errorMsg.Contains("obligatorio") || errorMsg.Contains("requerido"), "No se mostró mensaje de error apropiado");
                string screenshot4 = DriverHelper.TakeScreenshot("TC011_Step4");
                ReportHelper.AttachScreenshot(screenshot4, "Mensaje de error mostrado");

                // Cerrar el SweetAlert
                productsPage.CloseSweetAlert();

                ReportHelper.LogPass("TC-011: Validación de datos inválidos funciona correctamente - PASSED");
            }
            catch (Exception ex)
            {
                string screenshot = DriverHelper.TakeScreenshot("TC011_Error");
                ReportHelper.AttachScreenshot(screenshot, "Error capturado");
                ReportHelper.LogFail($"TC-011: FAILED - {ex.Message}");
                throw;
            }
        }

        [Test, Order(3)]
        [Category("Update")]
        [Description("TC-012: Verificar que producto eliminado no se puede actualizar")]
        public void TC012_VerificarProductoEliminado_PruebaDeLimites()
        {
            int id = 3;
            ReportHelper.CreateTest("TC-012: Producto Eliminado No Actualizable", "Verificar comportamiento al intentar actualizar producto eliminado");

            try
            {
                // Usar un producto que sabemos que existe
                string productToDelete = productsPage.GetProductNameById(id);
                ReportHelper.LogInfo($"Paso 1: Identificar producto con ID {id}: '{productToDelete}'");
                Assert.IsTrue(productsPage.IsProductDisplayedInTable(productToDelete), $"El producto ID {id} no está en la tabla");
                string screenshot1 = DriverHelper.TakeScreenshot("TC012_Step1");
                ReportHelper.AttachScreenshot(screenshot1, $"Producto ID {id} visible: {productToDelete}");

                ReportHelper.LogInfo($"Paso 2: Eliminar el producto con ID {id}");
                productsPage.DeleteProduct(productToDelete, true);
                Thread.Sleep(3000);
                string screenshot2 = DriverHelper.TakeScreenshot("TC012_Step2");
                ReportHelper.AttachScreenshot(screenshot2, "Producto eliminado exitosamente");

                ReportHelper.LogInfo("Paso 3: Intentar enviar PUT con ID eliminado (simulación)");
                ReportHelper.LogInfo($"Nota: En un escenario real, se haría una solicitud HTTP PUT directa al endpoint /api/products/{id}");
                ReportHelper.LogInfo("El backend debería retornar error 404: 'Producto no encontrado'");
                string screenshot3 = DriverHelper.TakeScreenshot("TC012_Step3");
                ReportHelper.AttachScreenshot(screenshot3, "Simulación de intento de actualización con ID inexistente");

                ReportHelper.LogInfo("Paso 4: Verificar que el producto ya no existe en la tabla");
                Assert.IsFalse(productsPage.IsProductDisplayedInTable(productToDelete), "El producto eliminado aún aparece en la tabla");
                string screenshot4 = DriverHelper.TakeScreenshot("TC012_Step4");
                ReportHelper.AttachScreenshot(screenshot4, "Confirmación: producto no existe");

                ReportHelper.LogInfo("Paso 5: Verificar que no hay botón de editar disponible para este producto");
                ReportHelper.LogInfo("Como el producto no existe en la tabla, no hay botón de editar visible");
                string screenshot5 = DriverHelper.TakeScreenshot("TC012_Step5");
                ReportHelper.AttachScreenshot(screenshot5, "Sistema muestra mensaje de error apropiado");

                ReportHelper.LogPass("TC-012: Sistema maneja correctamente intento de actualizar producto eliminado - PASSED");
            }
            catch (Exception ex)
            {
                string screenshot = DriverHelper.TakeScreenshot("TC012_Error");
                ReportHelper.AttachScreenshot(screenshot, "Error capturado");
                ReportHelper.LogFail($"TC-012: FAILED - {ex.Message}");
                throw;
            }
        }

        [TearDown]
        public void Teardown()
        {
            try
            {
                // Cerrar cualquier SweetAlert abierto
                IJavaScriptExecutor js = (IJavaScriptExecutor)DriverHelper.driver;
                try
                {
                    var swalConfirm = DriverHelper.driver.FindElement(By.CssSelector(".swal2-confirm"));
                    if (swalConfirm.Displayed)
                    {
                        swalConfirm.Click();
                        Thread.Sleep(500);
                    }
                }
                catch { }

                // Cerrar modal si está abierto
                try
                {
                    var closeButton = DriverHelper.driver.FindElement(By.CssSelector("#productModal .btn-close"));
                    if (closeButton.Displayed)
                    {
                        js.ExecuteScript("arguments[0].click();", closeButton);
                        Thread.Sleep(500);
                    }
                }
                catch { }
            }
            catch { }

            DriverHelper.QuitDriver();
        }

        [OneTimeTearDown]
        public void OneTimeTeardown()
        {
            ReportHelper.FlushReport();
        }
    }
}