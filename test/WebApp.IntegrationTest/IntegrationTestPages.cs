using System.Net.Http;
using System.Net;
using System.Threading.Tasks;
using Xunit;
using Microsoft.AspNetCore.Mvc.Testing;
using WebApp; 

namespace WebApp.IntegrationTest
{
    // IClassFixture permite inyectar el WebApplicationFactory para arrancar la app.
    public class IntegrationTestPages : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        // El constructor recibe la "fábrica" y crea un cliente HTTP simulado
        public IntegrationTestPages(WebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Theory]
        [InlineData("Index")]          // Prueba la página de inicio (Index.cshtml)
        [InlineData("Privacy")]   // Prueba la página de privacidad (Privacy.cshtml)
        [InlineData("Servicios")] //prueba la pagina de servicios (servicios.cshtml)
        [InlineData("Productos")] //Prueba la pagina de productos (Productos.cshtml)
        [InlineData("Contacto")] //Prueba la pagina de contacto (Contacto.cshtml)
        public async Task TestGetPages(string url)
        {
            //Arrange
            //Act
            var response = await _client.GetAsync(url);
            response. EnsureSuccessStatusCode ();
            //Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        


          

    }
}
}
