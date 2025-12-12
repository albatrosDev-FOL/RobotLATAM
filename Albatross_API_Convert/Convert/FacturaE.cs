using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Albatross_API_Convert;
using Newtonsoft.Json;

namespace Albatross_API_Convert
{
    public class FacturaE
    {


        public Emision GetEmision(string Nit, string bodyEmision)
        {
            Emision emisiones = new Emision();
            try
            {
                Utilitarios.Config config = new Utilitarios.Config();
                string baseUrl = config.urlFacturaE.Replace("NIT", Nit);


                HttpClient client = new HttpClient();

                var content = new StringContent(bodyEmision, Encoding.UTF8, "application/json");
                HttpResponseMessage response = null;

                response = (client.PostAsync(baseUrl, content)).Result;
                string result = response.Content.ReadAsStringAsync().Result;
                emisiones = Newtonsoft.Json.JsonConvert.DeserializeObject<Emision>(result);

            }
            catch (Exception ex)
            {

            }

            return emisiones;
        }
    }
}
