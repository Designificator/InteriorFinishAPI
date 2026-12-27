using Microsoft.AspNetCore.Http.Features;
using Newtonsoft.Json;

namespace InteriorFinishAPI.Models
{
    public class Wall : Element
    {
        public Wall(int UID, Material FirstLayer, Material FinishLayer, decimal Length, decimal Height_Min, decimal Height_Max)
        {
            this.UID = UID;
            Name = "Стена";
            this.FirstLayer = FirstLayer;
            this.FinishLayer = FinishLayer;
            this.Length = Length;
            this.Height_Max = Height_Max;
            this.Height_Min = Height_Min;
            SurfaceArea = (Height_Min + Height_Max) / 2 * Length;
            this.FirstLayer.setQuan(SurfaceArea);
            this.FinishLayer.setQuan(SurfaceArea);
            Console.WriteLine("New Wall");
        }
        public void SubstructOpening(decimal OpArea)
        {
            this.SurfaceArea -= OpArea;
            Console.WriteLine("Wall.Substruct");
        }
        public async Task<List<Process>> mapProcess(IJobsRepository jobsRepos)
        {
                var res1 = await jobsRepos.GetByMaterial(Name, FirstLayer._name);
                var res2 = await jobsRepos.GetByMaterial(Name, FinishLayer._name);
                var result = new List<Process>();
            if (res1.Count() > 0) result.Add(res1.First());
            if (res2.Count() > 0) result.Add(res2.First());
            Console.WriteLine("Wall.mapProcess: ");
            Console.WriteLine(result.Count());
            return result;
        
        }

        [JsonProperty("Height")]
        private decimal Height_Max { get; set; }
        private decimal Height_Min { get; set; }
        [JsonProperty("Length")]
        private decimal Length { get; set; }
        public decimal SurfaceArea { get; private set; }
        
        
    }
}
