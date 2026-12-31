using Clinic.DAL;
using Clinic.DAL.Models;
using Clinic.Interfaces.Repository;
using Ninject.Modules;

namespace Clinic.PL.Util
{
    public class ReposModule : NinjectModule // модуль уровня доступа к данным
    {
        private readonly string _connectionString;

        public ReposModule(string connection)
        {
            _connectionString = connection;
        }

        public override void Load()
        {
            Bind<HospitalContext>()
                .ToSelf()
                .InSingletonScope()
                .WithConstructorArgument("connectionString", _connectionString);

            Bind<IDbRepos>()
                .To<DbReposSQL>()
                .InSingletonScope();
        }
    }
}