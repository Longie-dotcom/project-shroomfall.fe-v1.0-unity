using Assets.Network.NetworkException;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.Utility
{
    public class ErrorResponse
    {
        public string message;
    }

    public static class HttpCaller
    {
        #region Attributes
        private static readonly HttpClient client;
        #endregion

        #region Constructor
        static HttpCaller()
        {
            client = new HttpClient
            {
                BaseAddress = new Uri(Configuration.BASE_URL),
                Timeout = TimeSpan.FromSeconds(15)
            };
        }
        #endregion

        #region Authorization
        public static void SetBearerToken(string token)
        {
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    token
                );
        }

        public static void ClearBearerToken()
        {
            client.DefaultRequestHeaders.Authorization = null;
        }
        #endregion

        #region GET
        public static async Task<TResponse> GetAsync<TResponse>(
            string endpoint)
        {
            var response = await client.GetAsync(endpoint);

            return await ParseResponse<TResponse>(response);
        }
        #endregion

        #region POST
        public static async Task<TResponse> PostAsync<TRequest, TResponse>(
            string endpoint,
            TRequest dto)
        {
            // Use Newtonsoft with CamelCase settings to match ASP.NET Core expectations
            var settings = new JsonSerializerSettings
            {
                ContractResolver = new CamelCasePropertyNamesContractResolver()
            };
            var json = JsonConvert.SerializeObject(dto, settings);

            using var content =
                new StringContent(
                    json,
                    Encoding.UTF8,
                    "application/json"
                );

            var response = await client.PostAsync(endpoint, content);

            return await ParseResponse<TResponse>(response);
        }
        #endregion

        #region PUT
        public static async Task<TResponse> PutAsync<TRequest, TResponse>(
            string endpoint,
            TRequest dto)
        {
            // Use Newtonsoft with CamelCase settings here as well
            var settings = new JsonSerializerSettings
            {
                ContractResolver = new CamelCasePropertyNamesContractResolver()
            };
            var json = JsonConvert.SerializeObject(dto, settings);

            using var content =
                new StringContent(
                    json,
                    Encoding.UTF8,
                    "application/json"
                );

            var response = await client.PutAsync(endpoint, content);

            return await ParseResponse<TResponse>(response);
        }
        #endregion

        #region DELETE
        public static async Task<TResponse> DeleteAsync<TResponse>(
            string endpoint)
        {
            var response =
                await client.DeleteAsync(endpoint);

            return await ParseResponse<TResponse>(response);
        }
        #endregion

        #region Helpers
        private static async Task<TResponse> ParseResponse<TResponse>(
            HttpResponseMessage response)
        {
            var body =
                await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                string message = "Request failed";

                try
                {
                    var error =
                        JsonUtility.FromJson<ErrorResponse>(body);

                    if (!string.IsNullOrWhiteSpace(error.message))
                        message = error.message;
                }
                catch
                {
                }

                throw new AuthException(message);
            }

            if (typeof(TResponse) == typeof(VoidResponse))
                return default;

            if (string.IsNullOrWhiteSpace(body))
                return default;

            return JsonConvert.DeserializeObject<TResponse>(body);
        }
        #endregion
    }

    public class VoidResponse
    {

    }
}