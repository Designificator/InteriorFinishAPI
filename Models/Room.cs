using InteriorFinishAPI.Controllers;
using Newtonsoft.Json;
namespace InteriorFinishAPI.Models
{
    public static class Room
    {
        private static List<Wall> Walls { get; set; } = new List<Wall>();
        private static List<Slab> Slabs { get; set; } = new List<Slab>();
        private static List<Opening> Openings { get; set; } = new List<Opening>();
        private static float Area { get; set; }
        public static void Add(Wall element)
        {
            Walls.Add(element);
        }
        public static void Add(Slab element)
        {
            Slabs.Add(element);
        }
        public static void Add(Opening element)
        {
            Openings.Add(element);
        }
        public static Wall Find(int UID)
        {
            foreach (Wall wall in Walls) {
                if (wall.UID == UID) return wall;
            }
            return null;
        }
        public static void Clear()
        {
            Walls.Clear();
            Slabs.Clear();
            Openings.Clear();
            Area = 0;
        }
        public static string GetAll()
        {
            string walls = "";
            foreach (var wall in Walls)
            {
                walls += JsonConvert.SerializeObject(wall);
            }
            string slabs = "";
            foreach (var wall in Walls)
            {
                slabs += JsonConvert.SerializeObject(Slabs);
            }
            string openings = "";
            foreach (var wall in Walls)
            {
                openings += JsonConvert.SerializeObject(Openings);
            }
            return $"\"Walls\":{walls}, " +
                $"\"Slabs\":{slabs}, " +
                $"\"Openings\":{openings}";
        }
        public static List<Resource> CalculateResources(IJobsRepository jobsRepos)
        {
            Console.WriteLine("Room.Calculate");
            List<Resource> resources = new List<Resource>();
            List<Process> wall_mats = new List<Process>();
            List<Process> slab_mats = new List<Process>();
            foreach (var wall in Walls)
            {
                var procs = wall.mapProcess(jobsRepos).Result;
                if (procs != null && procs.Count > 0)
                {
                    Console.WriteLine("Walls: ");
                    foreach (var proc in procs)
                    {
                        Console.WriteLine(proc._name);
                        if (!wall_mats.Contains(proc)) wall_mats.Add(proc);
                    }
                }
                foreach (var mat in wall_mats)
                {
                    if (procs.Contains(mat)) mat._area += wall.SurfaceArea;
                }
            }
            foreach (var slab in Slabs)
            {
                var procs = slab.mapProcess(jobsRepos).Result;
                if (procs != null && procs.Count > 0)
                {
                    Console.WriteLine("Slabs: ");
                    foreach (var proc in procs)
                    {
                        Console.WriteLine(proc._name);
                        if (!slab_mats.Contains(proc)) slab_mats.Add(proc);
                    }
                }
                foreach (var mat in slab_mats)
                {
                    if (procs.Contains(mat)) mat._area += slab.Area;
                }
            }
           // var bounding = new ExternalBound();
            foreach (var mat in wall_mats)
            {
                var _resources = mat.GetResources();
                foreach (var _resource in _resources)
                {
                    bool success = _resource.getPrice();
                    _resource.convertUnits();
                    if (success) resources.Add(_resource);
                }
            }
            return resources;
        }
    }
}
