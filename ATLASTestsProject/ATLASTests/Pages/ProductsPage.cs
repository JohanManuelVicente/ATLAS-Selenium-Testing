using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ATLASTests.Pages
{
    public class ProductsPage
    {
        private IWebDriver driver;
        private WebDriverWait wait;

        // Locators - CORREGIDOS según tu index.html

        // Botones principales
        private By addProductButton = By.Id("addProductBtn"); // ✅ CORREGIDO: era btnNuevoProducto

        // Modal de producto
        private By productModal = By.Id("productModal");
        private By productNameInput = By.Id("productName"); // ✅ CORRECTO
        private By productProvinceSelect = By.Id("productProvince"); // ✅ CORRECTO
        private By productDescriptionInput = By.Id("productDescription"); // ✅ CORRECTO
        private By saveProductButton = By.Id("saveProductBtn"); // ✅ CORREGIDO: era btnGuardar

        // Búsqueda y filtros
        private By searchInput = By.Id("productSearchInput"); // ✅ CORREGIDO: era searchProduct
        private By provinceFilter = By.Id("provinceFilterProducts"); // ✅ CORREGIDO: era filterProvince

        // Tabla de productos
        private By productsTable = By.Id("productsTableBody"); // ✅ CORREGIDO: era productsTable

        // Mensajes - tu app usa Toast de Bootstrap
        private By notificationToast = By.Id("notificationToast");
        private By toastMessage = By.Id("toastMessage");

        // Botones de confirmación en SweetAlert2
        private By swalConfirmButton = By.CssSelector(".swal2-confirm");
        private By swalCancelButton = By.CssSelector(".swal2-cancel");
        private By swalContainer = By.ClassName("swal2-container");

        public ProductsPage(IWebDriver driver)
        {
            this.driver = driver;
            this.wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        // Navegar a la sección de productos en modo admin
        public void NavigateToProductsTab()
        {
            try
            {
                // Esperar a que la página cargue completamente
                System.Threading.Thread.Sleep(2000);

                // Primero hacer click en el botón Admin
                var adminButton = wait.Until(d => {
                    var btn = d.FindElement(By.Id("toggleAdminMode"));
                    return btn.Displayed && btn.Enabled ? btn : null;
                });

                // Scroll al botón si es necesario
                IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
                js.ExecuteScript("arguments[0].scrollIntoView(true);", adminButton);
                System.Threading.Thread.Sleep(500);

                // Click con JavaScript (más confiable)
                js.ExecuteScript("arguments[0].click();", adminButton);
                System.Threading.Thread.Sleep(1000);

                // Luego hacer click en la pestaña Productos
                var productsTab = wait.Until(d => {
                    var tab = d.FindElement(By.Id("products-admin-tab"));
                    return tab.Displayed && tab.Enabled ? tab : null;
                });

                js.ExecuteScript("arguments[0].click();", productsTab);
                System.Threading.Thread.Sleep(1000);
            }
            catch (Exception ex)
            {
                throw new Exception($"No se pudo navegar a la pestaña de productos: {ex.Message}");
            }
        }

        // ==========================================
        // CREATE Methods
        // ==========================================

        public void ClickNewProductButton()
        {
            try
            {
                Console.WriteLine("=== Iniciando apertura de modal ===");

                // Esperar un momento adicional después del Setup
                System.Threading.Thread.Sleep(1000);

                var button = wait.Until(d => {
                    var btn = d.FindElement(addProductButton);
                    return btn.Displayed && btn.Enabled ? btn : null;
                });

                Console.WriteLine("✓ Botón 'Nuevo Producto' encontrado");

                // Scroll al botón
                IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
                js.ExecuteScript("arguments[0].scrollIntoView(true);", button);
                System.Threading.Thread.Sleep(500);

                // Click con JavaScript
                Console.WriteLine("Haciendo click en 'Nuevo Producto'...");
                js.ExecuteScript("arguments[0].click();", button);

                // Esperar a que el modal se abra
                Console.WriteLine("Esperando a que el modal se abra...");
                wait.Until(d => {
                    var modal = d.FindElement(productModal);
                    bool isOpen = modal.Displayed && modal.GetAttribute("class").Contains("show");
                    if (isOpen)
                    {
                        Console.WriteLine("✓ Modal abierto");
                    }
                    return isOpen;
                });

                System.Threading.Thread.Sleep(1500);

                // Esperar a que las provincias se carguen (con timeout más largo)
                Console.WriteLine("Esperando a que las provincias se carguen...");

                var longWait = new WebDriverWait(driver, TimeSpan.FromSeconds(20)); // ← Aumentado a 20 segundos

                bool provincesLoaded = longWait.Until(d => {
                    try
                    {
                        var select = new SelectElement(d.FindElement(productProvinceSelect));
                        var options = select.Options;

                        Console.WriteLine($"  Opciones actuales: {options.Count}");

                        if (options.Count > 1)
                        {
                            Console.WriteLine($"✓ Provincias cargadas: {options.Count} opciones disponibles");
                            return true;
                        }

                        // Si solo hay 1 opción después de 5 segundos, refrescar
                        return false;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"  Error verificando provincias: {ex.Message}");
                        return false;
                    }
                });

                if (!provincesLoaded)
                {
                    throw new Exception("Las provincias no se cargaron después de 20 segundos");
                }

                System.Threading.Thread.Sleep(500);
                Console.WriteLine("=== Modal listo para usar ===");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ ERROR: {ex.Message}");
                throw new Exception($"No se pudo hacer click en 'Nuevo Producto': {ex.Message}");
            }
        }

        public void EnterProductName(string name)
        {
            var input = wait.Until(d => d.FindElement(productNameInput));
            input.Clear();
            input.SendKeys(name);
        }

        public void SelectProvince(string provinceName)
        {
            try
            {
                // Esperar un momento adicional por si acaso
                System.Threading.Thread.Sleep(500);

                var selectElement = new SelectElement(driver.FindElement(productProvinceSelect));

                // Listar las opciones disponibles para debug
                var options = selectElement.Options;
                Console.WriteLine($"Opciones de provincias disponibles ({options.Count}):");
                foreach (var opt in options)
                {
                    Console.WriteLine($"  - {opt.Text}");
                }

                // Intentar seleccionar por texto exacto
                try
                {
                    selectElement.SelectByText(provinceName);
                    Console.WriteLine($"✓ Provincia '{provinceName}' seleccionada");
                    return;
                }
                catch
                {
                    // Si falla, intentar con texto parcial (contiene)
                    foreach (var option in options)
                    {
                        if (option.Text.Contains(provinceName, StringComparison.OrdinalIgnoreCase))
                        {
                            option.Click();
                            Console.WriteLine($"✓ Provincia '{option.Text}' seleccionada (búsqueda parcial)");
                            return;
                        }
                    }

                    // Si aún no encuentra, mostrar error con opciones disponibles
                    var availableOptions = string.Join(", ", options.Select(o => $"'{o.Text}'"));
                    throw new Exception($"No se encontró la provincia '{provinceName}'. Opciones disponibles: {availableOptions}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al seleccionar provincia: {ex.Message}");
            }
        }

        public void SelectProvinceByValue(int provinceId)
        {
            try
            {
                Console.WriteLine($"Seleccionando provincia con ID {provinceId}...");

                var selectElement = driver.FindElement(provinceFilter);

                // Usar JavaScript para seleccionar
                IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
                js.ExecuteScript($"arguments[0].value = '{provinceId}';", selectElement);

                // Disparar evento 'change' para que la app detecte el cambio
                js.ExecuteScript(@"
            var select = arguments[0];
            var event = new Event('change', { bubbles: true });
            select.dispatchEvent(event);
        ", selectElement);

                System.Threading.Thread.Sleep(1000); // Esperar filtrado

                Console.WriteLine($"✓ Provincia {provinceId} seleccionada");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error al seleccionar provincia: {ex.Message}");
                throw;
            }
        }
        public void EnterProductDescription(string description)
        {
            var input = driver.FindElement(productDescriptionInput);
            input.Clear();
            input.SendKeys(description);
        }

        public void ClickSaveButton()
        {
            try
            {
                Console.WriteLine("Haciendo click en botón Guardar...");

                var button = driver.FindElement(saveProductButton);

                // Click con JavaScript (más confiable)
                IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
                js.ExecuteScript("arguments[0].click();", button);

                Console.WriteLine("✓ Click en Guardar ejecutado");

                // Esperar un momento para que procese
                System.Threading.Thread.Sleep(1500);

                // Verificar si aparece SweetAlert de error
                try
                {
                    var swalContainer = driver.FindElement(By.ClassName("swal2-container"));
                    if (swalContainer.Displayed)
                    {
                        Console.WriteLine("⚠️ SweetAlert de error detectado");

                        // ⚠️ IMPORTANTE: NO hacer click en OK aquí
                        // El test debe leer el mensaje primero
                        // Solo registramos que hay un error y salimos

                        return; // Salir - el modal permanece abierto con el SweetAlert visible
                    }
                }
                catch
                {
                    // No hay SweetAlert, continuar con el flujo normal
                }

                // Si no hay error, esperar a que el modal se cierre
                Console.WriteLine("Esperando a que el modal se cierre...");
                wait.Until(d => {
                    try
                    {
                        var modal = d.FindElement(productModal);
                        bool isClosed = !modal.GetAttribute("class").Contains("show");
                        if (isClosed)
                        {
                            Console.WriteLine("✓ Modal cerrado");
                        }
                        return isClosed;
                    }
                    catch
                    {
                        return true;
                    }
                });

                // Esperar a que aparezca el toast de éxito
                Console.WriteLine("Esperando mensaje de éxito...");
                System.Threading.Thread.Sleep(1000);

                // Esperar a que la tabla se actualice
                Console.WriteLine("Esperando actualización de la tabla...");
                System.Threading.Thread.Sleep(2000);

                Console.WriteLine("✓ Guardado completado");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error en ClickSaveButton: {ex.Message}");
                throw new Exception($"No se pudo hacer click en 'Guardar': {ex.Message}");
            }
        }

        public string GetSweetAlertMessage()
        {
            try
            {
                Console.WriteLine("Buscando mensaje de SweetAlert...");
                System.Threading.Thread.Sleep(500);

                var swalTitle = driver.FindElement(By.ClassName("swal2-title"));
                var swalHtml = driver.FindElement(By.Id("swal2-html-container"));

                string title = swalTitle.Text;
                string text = swalHtml.Text;

                string fullMessage = $"{title} {text}".Trim();
                Console.WriteLine($"✓ Mensaje de SweetAlert: '{fullMessage}'");

                return fullMessage;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ No se pudo obtener mensaje de SweetAlert: {ex.Message}");
                return "";
            }
        }

        public void CloseSweetAlert()
        {
            try
            {
                Console.WriteLine("Cerrando SweetAlert...");
                var okButton = driver.FindElement(By.CssSelector(".swal2-confirm"));
                okButton.Click();
                System.Threading.Thread.Sleep(500);
                Console.WriteLine("✓ SweetAlert cerrado");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ No se pudo cerrar SweetAlert: {ex.Message}");
            }
        }
        public void CreateProduct(string name, string province, string description)
        {
            ClickNewProductButton();
            EnterProductName(name);
            SelectProvince(province);
            EnterProductDescription(description);
            ClickSaveButton();
        }

        // ==========================================
        // READ Methods
        // ==========================================

        public void EnterSearchTerm(string searchTerm)
        {
            try
            {
                Console.WriteLine($"Ingresando término de búsqueda: '{searchTerm}'");

                var input = driver.FindElement(searchInput); // ← Cambiar searchInput por input
                input.Clear();
                input.SendKeys(searchTerm);

                System.Threading.Thread.Sleep(800); // Esperar búsqueda automática

                Console.WriteLine("✓ Término de búsqueda ingresado");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error al ingresar búsqueda: {ex.Message}");
                throw;
            }
        }

        public void SelectProvinceFilter(string province)
        {
            var selectElement = new SelectElement(driver.FindElement(provinceFilter));
            selectElement.SelectByText(province);
            System.Threading.Thread.Sleep(800);
        }

        public void ClearProvinceFilter()
        {
            try
            {
                Console.WriteLine("Limpiando filtro de provincia...");

                var selectElement = driver.FindElement(provinceFilter);

                // Usar JavaScript para seleccionar el primer valor (Todas)
                IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
                js.ExecuteScript("arguments[0].selectedIndex = 0;", selectElement);

                // Disparar evento 'change'
                js.ExecuteScript(@"
            var select = arguments[0];
            var event = new Event('change', { bubbles: true });
            select.dispatchEvent(event);
        ", selectElement);

                System.Threading.Thread.Sleep(1000); // Esperar recarga

                Console.WriteLine("✓ Filtro limpiado");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error al limpiar filtro: {ex.Message}");
                throw;
            }
        }

        public bool IsProductDisplayedInTable(string productName)
        {
            try
            {
                Console.WriteLine($"Buscando producto '{productName}' en la tabla...");

                // Esperar un momento para que la tabla se actualice
                System.Threading.Thread.Sleep(1000);

                var tableBody = driver.FindElement(productsTable);
                var rows = tableBody.FindElements(By.TagName("tr"));

                Console.WriteLine($"Filas encontradas en la tabla: {rows.Count}");

                int rowNumber = 1;
                foreach (var row in rows)
                {
                    var rowText = row.Text;
                    Console.WriteLine($"  Fila {rowNumber}: {rowText}");

                    if (rowText.Contains(productName, StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine($"✓ Producto '{productName}' encontrado en fila {rowNumber}");
                        return true;
                    }
                    rowNumber++;
                }

                Console.WriteLine($"❌ Producto '{productName}' NO encontrado en la tabla");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error al buscar en tabla: {ex.Message}");
                return false;
            }
        }

        public int GetProductCount()
        {
            try
            {
                Console.WriteLine("Contando productos VISIBLES en la tabla...");

                var tableBody = driver.FindElement(productsTable);
                var rows = tableBody.FindElements(By.TagName("tr"));

                // Contar solo las filas que están VISIBLES (no tienen display: none)
                int visibleCount = 0;
                foreach (var row in rows)
                {
                    string displayStyle = row.GetCssValue("display");
                    if (displayStyle != "none")
                    {
                        visibleCount++;
                    }
                }

                Console.WriteLine($"✓ Total de productos visibles: {visibleCount} (de {rows.Count} totales)");

                return visibleCount;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error al contar productos: {ex.Message}");
                return 0;
            }
        }

        public List<string> GetAllProductNames()
        {
            var productNames = new List<string>();
            try
            {
                var rows = driver.FindElement(productsTable).FindElements(By.TagName("tr"));

                foreach (var row in rows)
                {
                    var cells = row.FindElements(By.TagName("td"));
                    if (cells.Count > 0)
                    {
                        productNames.Add(cells[0].Text); // Primera columna es el nombre
                    }
                }
            }
            catch { }

            return productNames;
        }

        // Limpiar búsqueda
        public void ClearSearch()
        {
            try
            {
                Console.WriteLine("Limpiando búsqueda...");

                var input = driver.FindElement(searchInput);
                input.Clear();

                // Disparar evento 'input' con JavaScript
                IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
                js.ExecuteScript(@"
            var input = arguments[0];
            input.value = '';
            var event = new Event('input', { bubbles: true });
            input.dispatchEvent(event);
        ", input);

                System.Threading.Thread.Sleep(1000); // Dar tiempo para que se muestren las filas

                Console.WriteLine("✓ Búsqueda limpiada");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error al limpiar búsqueda: {ex.Message}");
                throw;
            }
        }

        // ==========================================
        // UPDATE Methods
        // ==========================================

        public void ClickEditButton(string productName)
        {
            try
            {
                Console.WriteLine($"Buscando botón editar para '{productName}'...");

                // Hacer scroll al producto primero
                ScrollToProduct(productName);

                var tableBody = driver.FindElement(productsTable);
                var rows = tableBody.FindElements(By.TagName("tr"));

                foreach (var row in rows)
                {
                    if (row.Text.Contains(productName, StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine($"✓ Fila encontrada, buscando botones...");

                        // Buscar TODOS los botones en la fila
                        var buttons = row.FindElements(By.TagName("button"));

                        Console.WriteLine($"  Botones encontrados en la fila: {buttons.Count}");

                        // El botón editar es el primero (índice 0) - el amarillo
                        if (buttons.Count >= 2)
                        {
                            var editButton = buttons[0]; // Primer botón = Editar

                            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;

                            // Scroll al botón
                            js.ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", editButton);
                            System.Threading.Thread.Sleep(300);

                            // Click con JavaScript
                            js.ExecuteScript("arguments[0].click();", editButton);

                            Console.WriteLine("✓ Click en botón editar ejecutado");

                            // Esperar a que el modal se abra
                            wait.Until(d => {
                                var modal = d.FindElement(productModal);
                                return modal.Displayed && modal.GetAttribute("class").Contains("show");
                            });

                            System.Threading.Thread.Sleep(1000);

                            // Esperar a que las provincias se carguen
                            Console.WriteLine("Esperando a que las provincias se carguen...");
                            wait.Until(d => {
                                var select = new SelectElement(d.FindElement(productProvinceSelect));
                                return select.Options.Count > 1;
                            });

                            System.Threading.Thread.Sleep(500);
                            Console.WriteLine("✓ Modal de edición listo");

                            return;
                        }
                        else
                        {
                            throw new Exception($"Solo se encontraron {buttons.Count} botones en la fila, se esperaban 2");
                        }
                    }
                }

                throw new Exception($"No se encontró la fila del producto '{productName}'");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error al hacer click en editar: {ex.Message}");
                throw;
            }
        }

        public void UpdateProduct(string oldName, string newName, string newProvince, string newDescription)
        {
            ClickEditButton(oldName);
            EnterProductName(newName);
            SelectProvince(newProvince);
            EnterProductDescription(newDescription);
            ClickSaveButton();
        }

        // ==========================================
        // DELETE Methods
        // ==========================================


        // Obtener el nombre del último producto en la tabla
        public string GetLastProductName()
        {
            try
            {
                Console.WriteLine("Obteniendo el último producto de la tabla...");

                var tableBody = driver.FindElement(productsTable);
                var rows = tableBody.FindElements(By.TagName("tr"));

                if (rows.Count == 0)
                {
                    throw new Exception("No hay productos en la tabla");
                }

                // Obtener la última fila
                var lastRow = rows[rows.Count - 1];
                var cells = lastRow.FindElements(By.TagName("td"));

                // El nombre está en la segunda columna (índice 1)
                string productName = cells[1].Text;

                Console.WriteLine($"✓ Último producto: {productName}");
                return productName;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error al obtener último producto: {ex.Message}");
                throw;
            }
        }

        // Hacer scroll a un producto específico
        public void ScrollToProduct(string productName)
        {
            try
            {
                Console.WriteLine($"Haciendo scroll al producto '{productName}'...");

                var tableBody = driver.FindElement(productsTable);
                var rows = tableBody.FindElements(By.TagName("tr"));

                foreach (var row in rows)
                {
                    if (row.Text.Contains(productName, StringComparison.OrdinalIgnoreCase))
                    {
                        IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
                        js.ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", row);
                        System.Threading.Thread.Sleep(500);
                        Console.WriteLine("✓ Scroll completado");
                        return;
                    }
                }

                throw new Exception($"Producto '{productName}' no encontrado para hacer scroll");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error en scroll: {ex.Message}");
                throw;
            }
        }

        // Click en botón Eliminar de un producto
        public void ClickDeleteButton(string productName)
        {
            try
            {
                Console.WriteLine($"Buscando botón eliminar para '{productName}'...");

                // Hacer scroll al producto primero
                ScrollToProduct(productName);

                var tableBody = driver.FindElement(productsTable);
                var rows = tableBody.FindElements(By.TagName("tr"));

                foreach (var row in rows)
                {
                    if (row.Text.Contains(productName, StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine($"✓ Fila encontrada, buscando botones...");

                        // Buscar TODOS los botones en la fila
                        var buttons = row.FindElements(By.TagName("button"));

                        Console.WriteLine($"  Botones encontrados en la fila: {buttons.Count}");

                        // El botón eliminar es el segundo (índice 1) - el rojo
                        if (buttons.Count >= 2)
                        {
                            var deleteButton = buttons[1]; // Segundo botón = Eliminar

                            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;

                            // Scroll al botón
                            js.ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", deleteButton);
                            System.Threading.Thread.Sleep(300);

                            // Click con JavaScript
                            js.ExecuteScript("arguments[0].click();", deleteButton);

                            Console.WriteLine("✓ Click en botón eliminar ejecutado");
                            System.Threading.Thread.Sleep(1000);
                            return;
                        }
                        else
                        {
                            throw new Exception($"Solo se encontraron {buttons.Count} botones en la fila, se esperaban 2 (editar y eliminar)");
                        }
                    }
                }

                throw new Exception($"No se encontró la fila del producto '{productName}'");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error al hacer click en eliminar: {ex.Message}");
                throw;
            }
        }

        // Confirmar eliminación (click en botón Confirmar del SweetAlert)
        public void ConfirmDelete()
        {
            try
            {
                Console.WriteLine("Confirmando eliminación...");

                var confirmButton = wait.Until(d => d.FindElement(swalConfirmButton));
                confirmButton.Click();

                System.Threading.Thread.Sleep(500);
                Console.WriteLine("✓ Eliminación confirmada");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error al confirmar eliminación: {ex.Message}");
                throw;
            }
        }

        // Cancelar eliminación (click en botón Cancelar del SweetAlert)
        public void CancelDelete()
        {
            try
            {
                Console.WriteLine("Cancelando eliminación...");

                var cancelButton = wait.Until(d => d.FindElement(swalCancelButton));
                cancelButton.Click();

                System.Threading.Thread.Sleep(500);
                Console.WriteLine("✓ Eliminación cancelada");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error al cancelar eliminación: {ex.Message}");
                throw;
            }
        }

        // Eliminar producto completo (click eliminar + confirmar)
        public void DeleteProduct(string productName, bool confirm)
        {
            ClickDeleteButton(productName);
            System.Threading.Thread.Sleep(500);

            if (confirm)
            {
                ConfirmDelete();
            }
            else
            {
                CancelDelete();
            }
        }

        // Obtener el nombre de un producto por su ID
        public string GetProductNameById(int productId)
        {
            try
            {
                Console.WriteLine($"Buscando producto con ID {productId}...");

                var tableBody = driver.FindElement(productsTable);
                var rows = tableBody.FindElements(By.TagName("tr"));

                foreach (var row in rows)
                {
                    var cells = row.FindElements(By.TagName("td"));

                    if (cells.Count > 0)
                    {
                        // La primera columna es el ID
                        string idText = cells[0].Text.Trim();

                        if (idText == productId.ToString())
                        {
                            // La segunda columna es el nombre
                            string productName = cells[1].Text.Trim();
                            Console.WriteLine($"✓ Producto encontrado: ID {productId} = '{productName}'");
                            return productName;
                        }
                    }
                }

                throw new Exception($"No se encontró producto con ID {productId}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error al buscar producto por ID: {ex.Message}");
                throw;
            }
        }

        // ==========================================
        // Validation Methods
        // ==========================================

        public string GetToastMessage()
        {
            try
            {
                // Esperar a que el toast sea visible
                var toast = wait.Until(d => {
                    var el = d.FindElement(notificationToast);
                    return el.GetAttribute("class").Contains("show") ? el : null;
                });

                var message = driver.FindElement(toastMessage).Text;
                return message;
            }
            catch
            {
                return "";
            }
        }

        public bool IsToastDisplayed()
        {
            try
            {
                var toast = driver.FindElement(notificationToast);
                return toast.GetAttribute("class").Contains("show");
            }
            catch
            {
                return false;
            }
        }

        public bool IsSuccessToastDisplayed()
        {
            try
            {
                var toast = driver.FindElement(notificationToast);
                var icon = toast.FindElement(By.CssSelector(".toast-header i"));
                return icon.GetAttribute("class").Contains("text-success");
            }
            catch
            {
                return false;
            }
        }

        public bool IsErrorToastDisplayed()
        {
            try
            {
                var toast = driver.FindElement(notificationToast);
                var icon = toast.FindElement(By.CssSelector(".toast-header i"));
                return icon.GetAttribute("class").Contains("text-danger");
            }
            catch
            {
                return false;
            }
        }

        public bool IsNoResultsMessageDisplayed()
        {
            try
            {
                // Verificar si la tabla está vacía
                var tableBody = driver.FindElement(productsTable);
                var rows = tableBody.FindElements(By.TagName("tr"));

                bool noResults = rows.Count == 0;
                Console.WriteLine($"¿Sin resultados?: {noResults}");

                return noResults;
            }
            catch
            {
                return false;
            }
        }

        public bool IsModalOpen()
        {
            try
            {
                var modal = driver.FindElement(productModal);
                return modal.GetAttribute("class").Contains("show");
            }
            catch
            {
                return false;
            }
        }

        // Método para cerrar el modal si está abierto
        public void CloseModal()
        {
            try
            {
                var closeButton = driver.FindElement(By.CssSelector("#productModal .btn-close"));
                closeButton.Click();
                System.Threading.Thread.Sleep(500);
            }
            catch { }
        }
    }
}