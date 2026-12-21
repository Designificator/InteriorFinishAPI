using InteriorFinishAPI.Controllers;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;
using System;

namespace InteriorFinishAPI.Models
{
    public class Process
    {
        public Process(string code, string name, string category, string material)
        {
            _code = code;
            _name = name;
            _category = category;
            _material = material;
        }
        public string _code { get; private set; }
        public string _name { get; private set; }
        public string _category { get; private set; }
        public string _material { get; private set; }
        public decimal _area { get; set; }
        public List<Resource> GetResources()
        {
            Console.WriteLine("Process.GetResources");
            var bonding = new ExternalBound();
            string resp = bonding.GetByCode(_code, "gesn");
            var results = Newtonsoft.Json.Linq.JObject.Parse(resp)["COMPOSITION"]["RESOURCES"];
            var resources = new List<Resource>();
            foreach (var source in results)
            {
                if (source.ToString() != string.Empty)
                {
                    Console.WriteLine($"{source.ToString()}");
                    var nr = JsonConvert.DeserializeObject<Resource>(source.ToString());
                    nr.normalizeQuan();
                    resources.Add(nr);
                }
            }
            return resources;
        }
        public override bool Equals(object obj)
        {
            if (obj == null) return false;
            if (obj.GetType() != typeof(Process)) return false;

            var other = (Process)obj;
            return _code == other._code;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(_code);
        }
    }
}
