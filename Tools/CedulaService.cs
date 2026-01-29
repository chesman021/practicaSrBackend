namespace practicaSr.Tools
{
    using Microsoft.Playwright;
    using HtmlAgilityPack;
    using practicaSr.Models;

    public interface ICedulaService
    {
        Task<List<CedulaResultDto>> ConsultarCedulaAsync(string numeroCedula);
    }

    public class CedulaService : ICedulaService
    {
        //cedula de 10587534
        private const string Url = "https://cedulaprofesional.sep.gob.mx/";

        public async Task<List<CedulaResultDto>> ConsultarCedulaAsync(string numeroCedula)
        {
            var resultados = new List<CedulaResultDto>();
            using var playwright = await Playwright.CreateAsync();
            await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Headless = true });

            var page = await browser.NewPageAsync();

            await page.GotoAsync(Url, new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle });

            var closeButton = page.Locator(".custom-close");
            if (await closeButton.IsVisibleAsync())
            {
                await closeButton.ClickAsync();
                // Esperamos a que el backdrop desaparezca para que no intercepte clics
                await page.WaitForSelectorAsync(".custom-modal-backdrop", new PageWaitForSelectorOptions { State = WaitForSelectorState.Hidden });
            }

            await page.ClickAsync("a[href='#tab-01']", new PageClickOptions { Force = true });

            await page.FillAsync("#cedula", numeroCedula);

            await page.ClickAsync("button:has-text('Buscar')", new PageClickOptions { Force = true });

            try
            {
                // Esperamos a que la tabla con los datos de "LUIS ABELARDO" aparezca
                await page.WaitForSelectorAsync(".table-responsive table tbody tr", new PageWaitForSelectorOptions { Timeout = 10000 });
                var tableHtml = await page.InnerHTMLAsync(".table-responsive");
                resultados = ParsearTabla(tableHtml);
            }
            catch (TimeoutException)
            {
                
            }

            return resultados;
        }

        private List<CedulaResultDto> ParsearTabla(string html)
        {
            var lista = new List<CedulaResultDto>();
            var doc = new HtmlDocument();
            doc.LoadHtml(html);
            var filas = doc.DocumentNode.SelectNodes("//tbody/tr");

            if (filas != null)
            {
                foreach (var fila in filas)
                {
                    var celdas = fila.SelectNodes("td");
                    if (celdas != null && celdas.Count >= 9)
                    {
                        lista.Add(new CedulaResultDto
                        {
                            NumeroCedula = celdas[0].InnerText.Trim(),
                            Nombre = celdas[1].InnerText.Trim(),
                            ApellidoPaterno = celdas[2].InnerText.Trim(),
                            ApellidoMaterno = celdas[3].InnerText.Trim(),
                            Genero = celdas[4].InnerText.Trim(),
                            Institucion = celdas[5].InnerText.Trim(),
                            Profesion = celdas[6].InnerText.Trim(),
                            Entidad = celdas[7].InnerText.Trim(),
                            AnioRegistro = celdas[8].InnerText.Trim()
                        });
                    }
                }
            }
            return lista;
        }
    }

}
