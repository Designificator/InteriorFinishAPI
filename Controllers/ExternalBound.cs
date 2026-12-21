using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mime;
using System.Net;
using System.Web;
using static System.Net.WebRequestMethods;
using Newtonsoft.Json;

namespace InteriorFinishAPI.Controllers
{
    public class ExternalBound
    {
        private string YouTokenID = Environment.GetEnvironmentVariable("API_KEY");
        private void checkReqLimit(string resp)
        {
            if (resp != null)
            {
                try {
                    var balance = Convert.ToInt16(Newtonsoft.Json.Linq.JObject.Parse(resp)["REQUESTS"]["BALANCE"]);
                    if (balance == 0) {
                        this.YouTokenID = Environment.GetEnvironmentVariable("API_KEY_E");
                    }
                }
                catch { return; }
            }
        }
        private string GETreq(string url)
        {
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "GET";

            HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            string jsonResponce = string.Empty;
            using (StreamReader reader = new StreamReader(response.GetResponseStream()))
            {
                jsonResponce = reader.ReadToEnd();
            }
            checkReqLimit(jsonResponce);
            return jsonResponce;
        }
        public string GetByCode(string code, string Base)
        {
            var url = $"https://api.smetnoedelo.ru/cs/?token={YouTokenID}&base={Base}&code={code}";
            return GETreq(url);
        }
        public string FindCodeInSection(string code, string Base, int num)
        {
            Console.WriteLine("FindCodeInSection");
            var url = $"https://api.smetnoedelo.ru/cs/?token={YouTokenID}&base={Base}&section={code}";
            string resp = GETreq(url);
            if (resp != string.Empty)
            {
                var els = Newtonsoft.Json.Linq.JObject.Parse(resp)["ELEMENT"];
                if (els == null) return null;
                foreach (var elem in els)
                {
                    if (num == 0 && elem != null) {
                        Console.WriteLine(elem.ToString());
                        return elem["CODE"].ToString();
                    } 
                    else num--;
                }
            }
            return null;
        }
    }
}
