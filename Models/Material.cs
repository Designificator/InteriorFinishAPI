using InteriorFinishAPI.Controllers;
using Newtonsoft.Json;

namespace InteriorFinishAPI.Models
{
    public class Material : Resource
    {
        public Material(string Name) {
            _name = Name;
            _quan = 0;
            _price = 0;
            //var boundary = new ExternalBound();
            //_price = boundary.GetPrice(Name);
        }
        public void setQuan(decimal Quan) {
            _quan += Quan;
        }
        public decimal NormalizedVolume()
        {
            switch (_unit)
            {
                case Units.m: return _quan;
                case Units.m2: return _quan;
                default: return _quan; 
            }
        }
    }
}
