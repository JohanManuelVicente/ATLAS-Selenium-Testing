using ATLASTests.Helpers;
using ATLASTests.Pages;
using NUnit.Framework;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATLASTests.Tests
{
    [TestFixture]
    public class DeleteProductTests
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
        [Category("Delete")]
        [Description("TC-013: Eliminar producto exitosamente")]
        public void TC013_EliminarProductoExitoso_CaminoFeliz()
        {
            ReportHelper.CreateTest("TC-013: Eliminar Producto Exitosamente", "Verificar que se puede eliminar un producto correctamente");

            try
            {
                ReportHelper.LogInfo("Paso 1: Obtener el último producto de la tabla");
                string productToDelete = productsPage.GetLastProductName();
                ReportHelper.LogInfo($"Producto a eliminar: {productToDelete}");
                Assert.IsTrue(productsPage.IsProductDisplayedInTable(productToDelete), "El producto a eliminar no está en la tabla");
                string screenshot1 = DriverHelper.TakeScreenshot("TC013_Step1");
                ReportHelper.AttachScreenshot(screenshot1, "Producto visible con botón rojo 'Eliminar'");

                ReportHelper.LogInfo("Paso 2: Hacer scroll al producto y clic en botón 'Eliminar'");
                productsPage.ClickDeleteButton(productToDelete);
                Thread.Sleep(1000);
                string screenshot2 = DriverHelper.TakeScreenshot("TC013_Step2");
                ReportHelper.AttachScreenshot(screenshot2, "Diálogo de confirmación mostrado");

                ReportHelper.LogInfo("Paso 3: Hacer clic en 'Confirmar'");
                productsPage.ConfirmDelete();
                Thread.Sleep(3000);
                string screenshot3 = DriverHelper.TakeScreenshot("TC013_Step3");
                ReportHelper.AttachScreenshot(screenshot3, "Confirmación ejecutada");

                ReportHelper.LogInfo("Paso 4: Verificar que el producto desaparece de la tabla");
                Assert.IsFalse(productsPage.IsProductDisplayedInTable(productToDelete), "El producto no fue eliminado de la tabla");
                string screenshot4 = DriverHelper.TakeScreenshot("TC013_Step4");
                ReportHelper.AttachScreenshot(screenshot4, "Producto eliminado de la tabla");

                ReportHelper.LogPass("TC-013: Producto eliminado exitosamente - PASSED");
            }
            catch (Exception ex)
            {
                string screenshot = DriverHelper.TakeScreenshot("TC013_Error");
                ReportHelper.AttachScreenshot(screenshot, "Error capturado");
                ReportHelper.LogFail($"TC-013: FAILED - {ex.Message}");
                throw;
            }
        }

        [Test, Order(2)]
        [Category("Delete")]
        [Description("TC-014: Cancelar eliminación de producto")]
        public void TC014_CancelarEliminacion_PruebaNegativa()
        {
            ReportHelper.CreateTest("TC-014: Cancelar Eliminación", "Verificar que se puede cancelar la eliminación");

            try
            {
                ReportHelper.LogInfo("Paso 1: Obtener el último producto de la tabla");
                string productName = productsPage.GetLastProductName();
                ReportHelper.LogInfo($"Producto a probar: {productName}");

                ReportHelper.LogInfo("Paso 2: Hacer clic en botón 'Eliminar' del producto");
                productsPage.ClickDeleteButton(productName);
                Thread.Sleep(1000);
                string screenshot1 = DriverHelper.TakeScreenshot("TC014_Step1");
                ReportHelper.AttachScreenshot(screenshot1, "Diálogo de confirmación mostrado");

                ReportHelper.LogInfo("Paso 3: Hacer clic en botón 'Cancelar'");
                productsPage.CancelDelete();
                Thread.Sleep(1500);
                string screenshot2 = DriverHelper.TakeScreenshot("TC014_Step2");
                ReportHelper.AttachScreenshot(screenshot2, "Diálogo cerrado");

                ReportHelper.LogInfo("Paso 4: Verificar que el producto sigue en la tabla");
                Assert.IsTrue(productsPage.IsProductDisplayedInTable(productName), "El producto fue eliminado a pesar de cancelar");
                string screenshot3 = DriverHelper.TakeScreenshot("TC014_Step3");
                ReportHelper.AttachScreenshot(screenshot3, "Producto permanece sin cambios");

                ReportHelper.LogPass("TC-014: Cancelación de eliminación funciona correctamente - PASSED");
            }
            catch (Exception ex)
            {
                string screenshot = DriverHelper.TakeScreenshot("TC014_Error");
                ReportHelper.AttachScreenshot(screenshot, "Error capturado");
                ReportHelper.LogFail($"TC-014: FAILED - {ex.Message}");
                throw;
            }
        }

        [Test, Order(3)]
        [Category("Delete")]
        [Description("TC-015: Eliminar producto con ID específico")]
        public void TC015_EliminarProductoEspecifico_PruebaDeLimites()
        {
            int id = 43;

            ReportHelper.CreateTest($"TC-015: Eliminar Producto ID {id}", "Verificar que se puede eliminar un producto específico por ID");

            try
            {
                ReportHelper.LogInfo("Paso 1: Buscar producto con ID {id}");
                string productToDelete = productsPage.GetProductNameById(id);
                ReportHelper.LogInfo($"Producto con ID {id}: {productToDelete}");
                Assert.IsTrue(productsPage.IsProductDisplayedInTable(productToDelete), "El producto no está en la tabla");
                string screenshot1 = DriverHelper.TakeScreenshot("TC015_Step1");
                ReportHelper.AttachScreenshot(screenshot1, $"Producto ID {id} visible en tabla");

                ReportHelper.LogInfo("Paso 2: Hacer scroll al producto");
                productsPage.ScrollToProduct(productToDelete);
                Thread.Sleep(500);
                string screenshot2 = DriverHelper.TakeScreenshot("TC015_Step2");
                ReportHelper.AttachScreenshot(screenshot2, "Scroll al producto");

                ReportHelper.LogInfo("Paso 3: Eliminar el producto");
                productsPage.DeleteProduct(productToDelete, true);
                Thread.Sleep(3000);
                string screenshot3 = DriverHelper.TakeScreenshot("TC015_Step3");
                ReportHelper.AttachScreenshot(screenshot3, "Producto eliminado exitosamente");

                ReportHelper.LogInfo("Paso 4: Verificar que el producto ya no existe en la tabla");
                Assert.IsFalse(productsPage.IsProductDisplayedInTable(productToDelete), "El producto eliminado aún aparece en la tabla");
                string screenshot4 = DriverHelper.TakeScreenshot("TC015_Step4");
                ReportHelper.AttachScreenshot(screenshot4, "Producto no existe en la tabla");

                ReportHelper.LogPass($"TC-015: Eliminación del producto ID {id} funciona correctamente - PASSED");
            }
            catch (Exception ex)
            {
                string screenshot = DriverHelper.TakeScreenshot("TC015_Error");
                ReportHelper.AttachScreenshot(screenshot, "Error capturado");
                ReportHelper.LogFail($"TC-015: FAILED - {ex.Message}");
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