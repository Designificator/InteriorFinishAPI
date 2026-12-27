namespace InteriorFinishAPI.Models
{
    public class Slab : Element
    {
        public Slab(string Name, Material FirstLayer, Material FinishLayer, decimal Area)
        {
            this.FirstLayer = FirstLayer;
            this.FinishLayer = FinishLayer;
            this.Area = Area;
            this.FirstLayer.setQuan(Area);
            this.FinishLayer.setQuan(Area);
            this.Name = Name;
            Console.WriteLine("New Slab");
        }
        public decimal Area { get; private set; }
        public async Task<List<Process>> mapProcess(IJobsRepository jobsRepos)
        {
            var res1 = await jobsRepos.GetByMaterial(Name, FirstLayer._name);
            var res2 = await jobsRepos.GetByMaterial(Name, FinishLayer._name);
            var result = new List<Process>();
            if (res1.Count() > 0) result.Add(res1.First());
            if (res2.Count() > 0) result.Add(res2.First());
            Console.WriteLine("Slab.mapProcess: ");
            Console.WriteLine(result.Count());
            return result;

        }
    }
}
