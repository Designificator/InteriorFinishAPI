using InteriorFinishAPI.Controllers;
using Newtonsoft.Json;

namespace InteriorFinishAPI.Models
{
    public class Resource
    {
        [JsonProperty("CODE")]
        public string _code {get; protected set;}
        [JsonProperty("NAME")]
        public string _name;
        [JsonProperty("QUAN")]
        public decimal _quan {get; protected set;}
        [JsonProperty("UNIT")]
        public Units _unit {get; protected set;}
        [JsonProperty("PRICE")]
        public decimal _price {get; protected set;}
        [JsonConverter(typeof(UnitsEnumConverter))]
        public enum Units { m, m2, m3, l, kg, t, items, mh, hh }
        public bool getPrice()
        {
            Console.WriteLine("Resource.GetPrice");
            var bonding = new ExternalBound();
            string _base;
            string _price_atr = "COST";
            switch (_unit)
            {
                case Units.mh: _base = "fsbcmm";
                    _price_atr = "EXP_MASH";
                    break;
                case Units.hh: _base = string.Empty;
                    break;
                default: _base = "fsbcm";
                    _price_atr = "COST";
                    break;
            }
            string resp = bonding.GetByCode(_code, _base);
            var results = Newtonsoft.Json.Linq.JObject.Parse(resp)[_price_atr];
            if (results == null)
            {
                resp = bonding.FindCodeInSection(_code, _base, 0);
                if (resp != null) _code = resp;
                else return false;
                resp = bonding.GetByCode(_code, _base);
                results = Newtonsoft.Json.Linq.JObject.Parse(resp)[_price_atr];
                if (results == null) return false;
            }
            _price = Convert.ToDecimal(results) * _quan;
            Console.WriteLine(_price.ToString());
            return true;
        }
        public void convertUnits()
        {
            switch (_unit)
            {
                case (Units.m3):
                    _quan = _quan * 1000;
                    _unit = Units.l;
                    return;
                case (Units.t):
                    _quan += _quan * 1000;
                    _unit = Units.kg;
                    return;
                default: return;
            }
        }
        public void normalizeQuan()
        {
            //_quan /= 100;
            return;
        }


    }
}
