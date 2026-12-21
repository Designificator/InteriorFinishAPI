namespace InteriorFinishAPI.Models
{
    public interface IJobsRepository
    {

        Task<IEnumerable<Process>> GetAll();
        Task<IEnumerable<Process>> GetByMaterial(string category, string material);
        Task<string> TestDB();

    }
}
