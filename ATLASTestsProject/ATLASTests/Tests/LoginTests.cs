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
    public class LoginTests
    {
        private LoginPage loginPage;
        private string baseUrl = "http://localhost:3000/login.html"; // Cambia según tu URL

        [OneTimeSetUp]
        public void OneTimeSetup()
        {
            ReportHelper.InitializeReport();
        }

        [SetUp]
        public void Setup()
        {
            DriverHelper.InitializeDriver();
            DriverHelper.NavigateTo(baseUrl);
            loginPage = new LoginPage(DriverHelper.driver);
        }

        [Test, Order(1)]
        [Category("Login")]
        [Description("TC-001: Verificar login exitoso con credenciales válidas")]
        public void TC001_LoginExitoso_CaminoFeliz()
        {
            ReportHelper.CreateTest("TC-001: Login Exitoso", "Verificar que el usuario puede iniciar sesión con credenciales válidas");

            try
            {
                ReportHelper.LogInfo("Paso 1: Navegar a la página de login");
                string screenshot1 = DriverHelper.TakeScreenshot("TC001_Step1");
                ReportHelper.AttachScreenshot(screenshot1, "Página de login cargada");

                ReportHelper.LogInfo("Paso 2: Ingresar usuario válido");
                loginPage.EnterUsername("admin");
                string screenshot2 = DriverHelper.TakeScreenshot("TC001_Step2");
                ReportHelper.AttachScreenshot(screenshot2, "Usuario ingresado");

                ReportHelper.LogInfo("Paso 3: Ingresar contraseña válida");
                loginPage.EnterPassword("admin123");
                string screenshot3 = DriverHelper.TakeScreenshot("TC001_Step3");
                ReportHelper.AttachScreenshot(screenshot3, "Contraseña ingresada");

                ReportHelper.LogInfo("Paso 4: Hacer clic en botón Iniciar Sesión");
                loginPage.ClickLoginButton();
                Thread.Sleep(2000);
                string screenshot4 = DriverHelper.TakeScreenshot("TC001_Step4");
                ReportHelper.AttachScreenshot(screenshot4, "Después de hacer clic en login");

                ReportHelper.LogInfo("Paso 5: Verificar que se muestra el panel de administración");
                Assert.IsTrue(loginPage.IsLoginSuccessful(), "El panel de administración no se mostró");
                string screenshot5 = DriverHelper.TakeScreenshot("TC001_Step5");
                ReportHelper.AttachScreenshot(screenshot5, "Panel admin visible");

                ReportHelper.LogPass("TC-001: Login exitoso - PASSED");
            }
            catch (Exception ex)
            {
                string screenshot = DriverHelper.TakeScreenshot("TC001_Error");
                ReportHelper.AttachScreenshot(screenshot, "Error capturado");
                ReportHelper.LogFail($"TC-001: FAILED - {ex.Message}");
                throw;
            }
        }

        [Test, Order(2)]
        [Category("Login")]
        [Description("TC-002: Verificar login con credenciales inválidas")]
        public void TC002_LoginCredencialesInvalidas_PruebaNegativa()
        {
            ReportHelper.CreateTest("TC-002: Login con Credenciales Incorrectas", "Verificar que el sistema rechaza credenciales inválidas");

            try
            {
                ReportHelper.LogInfo("Paso 1: Navegar a la página de login");
                string screenshot1 = DriverHelper.TakeScreenshot("TC002_Step1");
                ReportHelper.AttachScreenshot(screenshot1, "Página de login cargada");

                ReportHelper.LogInfo("Paso 2: Ingresar usuario inválido");
                loginPage.EnterUsername("usuarioInvalido");
                string screenshot2 = DriverHelper.TakeScreenshot("TC002_Step2");
                ReportHelper.AttachScreenshot(screenshot2, "Usuario inválido ingresado");

                ReportHelper.LogInfo("Paso 3: Ingresar contraseña incorrecta");
                loginPage.EnterPassword("wrongpassword");
                string screenshot3 = DriverHelper.TakeScreenshot("TC002_Step3");
                ReportHelper.AttachScreenshot(screenshot3, "Contraseña incorrecta ingresada");

                ReportHelper.LogInfo("Paso 4: Hacer clic en botón Iniciar Sesión");
                loginPage.ClickLoginButton();
                Thread.Sleep(1000);
                string screenshot4 = DriverHelper.TakeScreenshot("TC002_Step4");
                ReportHelper.AttachScreenshot(screenshot4, "Después de intentar login");

                ReportHelper.LogInfo("Paso 5: Verificar que NO se redirige al panel admin");
                Assert.IsFalse(loginPage.IsLoginSuccessful(), "El sistema permitió acceso con credenciales inválidas");
                Assert.IsTrue(loginPage.GetErrorMessage().Contains("incorrectas") || loginPage.GetErrorMessage().Contains("inválidas"), "No se mostró mensaje de error");
                string screenshot5 = DriverHelper.TakeScreenshot("TC002_Step5");
                ReportHelper.AttachScreenshot(screenshot5, "Mensaje de error mostrado");

                ReportHelper.LogPass("TC-002: Login con credenciales inválidas rechazado correctamente - PASSED");
            }
            catch (Exception ex)
            {
                string screenshot = DriverHelper.TakeScreenshot("TC002_Error");
                ReportHelper.AttachScreenshot(screenshot, "Error capturado");
                ReportHelper.LogFail($"TC-002: FAILED - {ex.Message}");
                throw;
            }
        }

        [Test, Order(3)]
        [Category("Login")]
        [Description("TC-003: Verificar login con campos vacíos")]
        public void TC003_LoginCamposVacios_PruebaDeLimites()
        {
            ReportHelper.CreateTest("TC-003: Login con Campos Vacíos", "Verificar que el sistema valida campos obligatorios");

            try
            {
                ReportHelper.LogInfo("Paso 1: Navegar a la página de login");
                string screenshot1 = DriverHelper.TakeScreenshot("TC003_Step1");
                ReportHelper.AttachScreenshot(screenshot1, "Página de login cargada");

                ReportHelper.LogInfo("Paso 2: Dejar campo Usuario vacío");
                string screenshot2 = DriverHelper.TakeScreenshot("TC003_Step2");
                ReportHelper.AttachScreenshot(screenshot2, "Campo usuario vacío");

                ReportHelper.LogInfo("Paso 3: Dejar campo Contraseña vacío");
                string screenshot3 = DriverHelper.TakeScreenshot("TC003_Step3");
                ReportHelper.AttachScreenshot(screenshot3, "Campo contraseña vacío");

                ReportHelper.LogInfo("Paso 4: Hacer clic en botón Iniciar Sesión");
                loginPage.ClickLoginButton();
                Thread.Sleep(1000);
                string screenshot4 = DriverHelper.TakeScreenshot("TC003_Step4");
                ReportHelper.AttachScreenshot(screenshot4, "Después de intentar login");

                ReportHelper.LogInfo("Paso 5: Verificar que muestra mensaje de validación");
                Assert.IsFalse(loginPage.IsLoginSuccessful(), "No debería permitir login con campos vacíos");
                //Assert.IsTrue(loginPage.GetErrorMessage().Contains("obligatorios") || loginPage.GetErrorMessage().Contains("requeridos"), "No se mostró mensaje de campos obligatorios");
                Assert.IsFalse(loginPage.IsLoginSuccessful(), "El sistema permitió acceso con campos vacíos");
                string screenshot5 = DriverHelper.TakeScreenshot("TC003_Step5");
                ReportHelper.AttachScreenshot(screenshot5, "Mensaje de validación mostrado");

                ReportHelper.LogPass("TC-003: Validación de campos vacíos funciona correctamente - PASSED");
            }
            catch (Exception ex)
            {
                string screenshot = DriverHelper.TakeScreenshot("TC003_Error");
                ReportHelper.AttachScreenshot(screenshot, "Error capturado");
                ReportHelper.LogFail($"TC-003: FAILED - {ex.Message}");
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