using System.Data.Entity;
using Alcoholic.Model;
using AlcoholicModel = Alcoholic.Model.Alcoholic;

using System.Data.Entity.SqlServer;

namespace Alcoholic.DAL
{
    public class DataContext : DbContext
    {
       
        private static SqlProviderServices _providerInstance = SqlProviderServices.Instance;

        public DataContext() : base("name=AlcoholicDbConnection")
        {
        }

        public DbSet<AlcoholicModel> Alcoholics { get; set; }
    }
}