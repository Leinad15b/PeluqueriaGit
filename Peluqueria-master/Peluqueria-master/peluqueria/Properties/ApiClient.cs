using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json; // Requiere NuGet: System.Net.Http.Json
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json; // Requiere NuGet: Newtonsoft.Json

namespace peluqueria
{
    public static class ApiClient
    {
        // 1. CONFIGURACIÓN
        private static readonly string BaseUrl = "http://localhost:8080/api";
        private static readonly HttpClient client = new HttpClient();

        // 2. DATOS DE SESIÓN (Aquí se guarda el Token al hacer login)
        public static string TokenActual { get; private set; }
        public static string Username { get; private set; }

        // 3. CLASES DE DATOS (DTOs)
        public class LoginRequest
        {
            public string username { get; set; }
            public string password { get; set; }
        }

        public class JwtResponse
        {
            public string token { get; set; }
            public string username { get; set; }
            public List<string> roles { get; set; }
        }

        public class UsuarioDTO
        {
            public long id { get; set; }
            public string username { get; set; }
            public string email { get; set; }
        }

        public class ServicioDTO
        {
            public long id { get; set; }
            public string nombre { get; set; }
            public string descripcion { get; set; }
            public double precio { get; set; }
            public int duracionBloques { get; set; }
        }

        // 4. MÉTODOS DE LA API

        // --- LOGIN ---
        public static async Task<bool> LoginAsync(string user, string pass)
        {
            try
            {
                var loginData = new LoginRequest { username = user, password = pass };
                var response = await client.PostAsJsonAsync($"{BaseUrl}/auth/signin", loginData);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var datos = JsonConvert.DeserializeObject<JwtResponse>(json);
                    
                    // Guardar Token en memoria
                    TokenActual = datos.token;
                    Username = datos.username;
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error conectando con el servidor Java: " + ex.Message);
                return false;
            }
        }

        // --- AUTH HELPER ---
        private static void ConfigurarAuth()
        {
            client.DefaultRequestHeaders.Authorization = null;
            if (!string.IsNullOrEmpty(TokenActual))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TokenActual);
            }
        }

        // --- USUARIOS ---
        public static async Task<bool> RegistrarUsuarioAsync(string username, string email, string password, string rol)
        {
            var payload = new { username, email, password, role = new string[] { rol } };
            try
            {
                var response = await client.PostAsJsonAsync($"{BaseUrl}/auth/signup", payload);
                return response.IsSuccessStatusCode;
            }
            catch { return false; }
        }

        public static async Task<List<UsuarioDTO>> ObtenerUsuariosAsync() // O Clientes
        {
            ConfigurarAuth();
            try
            {
                // Usamos el endpoint genérico o el de clientes según necesites
                var response = await client.GetAsync($"{BaseUrl}/usuarios"); 
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<List<UsuarioDTO>>(content);
                }
                return new List<UsuarioDTO>();
            }
            catch { return new List<UsuarioDTO>(); }
        }

        public static async Task<UsuarioDTO> ObtenerUsuarioPorIdAsync(long id)
        {
            ConfigurarAuth();
            try
            {
                var response = await client.GetAsync($"{BaseUrl}/usuarios/{id}");
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<UsuarioDTO>(content);
                }
                return null;
            }
            catch { return null; }
        }

        public static async Task<bool> EditarUsuarioAsync(long id, string username, string email, string password)
        {
            ConfigurarAuth();
            var payload = new { username, email, password };
            try
            {
                var response = await client.PutAsJsonAsync($"{BaseUrl}/usuarios/{id}", payload);
                return response.IsSuccessStatusCode;
            }
            catch { return false; }
        }

        public static async Task<bool> EliminarUsuarioAsync(long id)
        {
            ConfigurarAuth();
            try
            {
                var response = await client.DeleteAsync($"{BaseUrl}/usuarios/{id}");
                return response.IsSuccessStatusCode;
            }
            catch { return false; }
        }

        // --- SERVICIOS ---
        public static async Task<List<ServicioDTO>> ObtenerServiciosAsync()
        {
            ConfigurarAuth();
            try
            {
                var response = await client.GetAsync($"{BaseUrl}/servicios");
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<List<ServicioDTO>>(content);
                }
                return new List<ServicioDTO>();
            }
            catch { return new List<ServicioDTO>(); }
        }

        public static async Task<bool> CrearServicioAsync(ServicioDTO servicio)
        {
            ConfigurarAuth();
            try
            {
                var response = await client.PostAsJsonAsync($"{BaseUrl}/servicios", servicio);
                return response.IsSuccessStatusCode;
            }
            catch { return false; }
        }

        public static async Task<bool> EditarServicioAsync(long id, ServicioDTO servicio)
        {
            ConfigurarAuth();
            try
            {
                var response = await client.PutAsJsonAsync($"{BaseUrl}/servicios/{id}", servicio);
                return response.IsSuccessStatusCode;
            }
            catch { return false; }
        }

        public static async Task<bool> EliminarServicioAsync(long id)
        {
            ConfigurarAuth();
            try
            {
                var response = await client.DeleteAsync($"{BaseUrl}/servicios/{id}");
                return response.IsSuccessStatusCode;
            }
            catch { return false; }
        }
    }
}