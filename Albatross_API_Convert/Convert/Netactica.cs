using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Albatross_API_Convert;


namespace Albatross_API_Convert
{
    public  class Netactica
    {
        public string GetToken(string token)
        {
            TokenResponse tresponse = new TokenResponse();
            string tokenObtener = string.Empty;
            try
            {
                if (string.IsNullOrEmpty(tokenObtener))
                {
                    Utilitarios.Config config = new Utilitarios.Config();
                    string baseUrl = config.urlNetacticaSesion;
                    HttpClient client = new HttpClient() ;
                    HttpResponseMessage response = null;
                    var request = new HttpRequestMessage(HttpMethod.Post, baseUrl);

                    var content = new StringContent(token, Encoding.UTF8, "application/json");
                    response = (client.PostAsync(baseUrl, content)).Result;
                    string result = response.Content.ReadAsStringAsync().Result;

                    tresponse = Newtonsoft.Json.JsonConvert.DeserializeObject<TokenResponse>(result);
                    tokenObtener = tresponse.Token.TokenId;
                }
            }
            catch (Exception ex)
            {
                
            }
            return tokenObtener;
        }


        public Itinerary GetItinerary(string token, string itinerary)
        {
            Itinerary vdResponse = new Itinerary();
            string tokenObtener = string.Empty;
            try
            {
                if (string.IsNullOrEmpty(tokenObtener))
                {
                    Utilitarios.Config config = new Utilitarios.Config();
                    
                    HttpClient client = new HttpClient();
                    HttpResponseMessage response = null;

                    string baseUrl = $"{config.urlItineraryNetactica}{itinerary}?sessiontoken={token}&extendedInformation=false";


                    var request = new HttpRequestMessage(HttpMethod.Post, baseUrl);

                    var content = new StringContent(token, Encoding.UTF8, "application/json");
                    response = (client.GetAsync(baseUrl)).Result;
                    string result = response.Content.ReadAsStringAsync().Result;

                    vdResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<Itinerary>(result);
                    
                   
                }
            }
            catch (Exception ex)
            {

            }
            return vdResponse;
        }


        public List<Itinerario> GetItineraries(string token, string FechaDesde, string fechaHasta)
        {
            List<Itinerario> itinerarios=new List<Itinerario>();
            try
            {
                if (!string.IsNullOrEmpty(token))
                {
                    Utilitarios.Config config = new Utilitarios.Config();

                    HttpClient client = new HttpClient();
                    HttpResponseMessage response = null;

                
                    string baseUrl = $"{config.urlItineraryExporterNetactica}{FechaDesde}&DateTo={fechaHasta}";


                    var request = new HttpRequestMessage(HttpMethod.Post, baseUrl);

                    
                    client.DefaultRequestHeaders.Authorization
                           = new AuthenticationHeaderValue("Bearer", token);
                    
                    response = (client.GetAsync(baseUrl)).Result;
                    string result = response.Content.ReadAsStringAsync().Result;

                     itinerarios= Newtonsoft.Json.JsonConvert.DeserializeObject<List<Itinerario>>(result);
 

                }
            }
            catch (Exception ex)
            {
                return null;
            }
            return itinerarios;
        }




    }
}
