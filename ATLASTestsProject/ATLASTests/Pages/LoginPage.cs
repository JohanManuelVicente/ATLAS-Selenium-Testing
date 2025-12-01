using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace ATLASTests.Pages
{
    public class LoginPage
    {
        private IWebDriver driver;
        private WebDriverWait wait;

        // Locators - CORREGIDOS según tu login.html
        private By usernameInput = By.Id("username");
        private By passwordInput = By.Id("password");
        private By loginButton = By.Id("loginButton");
        private By errorMessage = By.Id("errorMessage");

        // Después del login exitoso, verificamos que estamos en index.html
        // Ya no buscamos "admin-panel" porque no existe en tu HTML
        // En su lugar, verificamos elementos que SÍ existen en index.html
        private By mainContainer = By.ClassName("main-container");
        private By headerElement = By.ClassName("header");
        private By mapSection = By.ClassName("map-section");

        public LoginPage(IWebDriver driver)
        {
            this.driver = driver;
            this.wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        // Método para navegar al login
        public void NavigateToLogin(string baseUrl)
        {
            driver.Navigate().GoToUrl(baseUrl + "/login.html");
        }

        // Métodos de interacción
        public void EnterUsername(string username)
        {
            var element = wait.Until(d => d.FindElement(usernameInput));
            element.Clear();
            element.SendKeys(username);
        }

        public void EnterPassword(string password)
        {
            var element = driver.FindElement(passwordInput);
            element.Clear();
            element.SendKeys(password);
        }

        public void ClickLoginButton()
        {
            driver.FindElement(loginButton).Click();
        }

        // Método combinado de login
        public void Login(string username, string password)
        {
            EnterUsername(username);
            EnterPassword(password);
            ClickLoginButton();
        }

        // Validaciones
        public string GetErrorMessage()
        {
            try
            {
                var element = wait.Until(d => {
                    var el = d.FindElement(errorMessage);
                    return el.Displayed ? el : null;
                });
                return element.Text;
            }
            catch
            {
                return "";
            }
        }

        public bool IsErrorMessageDisplayed()
        {
            try
            {
                var element = driver.FindElement(errorMessage);
                return element.Displayed && element.GetCssValue("display") == "block";
            }
            catch
            {
                return false;
            }
        }

        // Verificar que el login fue exitoso
        // Verificamos que llegamos a index.html
        public bool IsLoginSuccessful()
        {
            try
            {
                // Esperar a que la URL cambie a index.html
                wait.Until(d => d.Url.Contains("index.html"));

                // Verificar que elementos de index.html estén presentes
                var headerExists = driver.FindElements(headerElement).Count > 0;
                return headerExists;
            }
            catch
            {
                return false;
            }
        }

        // Verificar que el botón está deshabilitado durante la validación
        public bool IsLoginButtonDisabled()
        {
            try
            {
                var button = driver.FindElement(loginButton);
                return !button.Enabled || button.GetAttribute("disabled") != null;
            }
            catch
            {
                return false;
            }
        }

        // Verificar que el botón muestra "Validando..."
        public bool IsLoginButtonShowingValidating()
        {
            try
            {
                var button = driver.FindElement(loginButton);
                return button.Text.Contains("Validando");
            }
            catch
            {
                return false;
            }
        }

        // Verificar que los inputs tienen borde rojo (clase error)
        public bool AreInputsShowingError()
        {
            try
            {
                var usernameHasError = driver.FindElement(usernameInput).GetAttribute("class").Contains("error");
                var passwordHasError = driver.FindElement(passwordInput).GetAttribute("class").Contains("error");
                return usernameHasError && passwordHasError;
            }
            catch
            {
                return false;
            }
        }

        // Verificar que estamos en la página de login
        public bool IsOnLoginPage()
        {
            return driver.Url.Contains("login.html");
        }

        // Limpiar localStorage (útil para tests)
        public void ClearSession()
        {
            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
            js.ExecuteScript("localStorage.clear();");
        }

        // Simular sesión activa (para probar redirección automática)
        public void SetActiveSession(string username = "admin")
        {
            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
            js.ExecuteScript("localStorage.setItem('atlasSession', 'authenticated');");
            js.ExecuteScript($"localStorage.setItem('atlasUser', '{username}');");
        }
    }
}