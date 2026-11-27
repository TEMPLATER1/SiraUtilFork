using SiraUtil.Tools.FPFC;
using System;
using System.Linq;
using Zenject;

namespace SiraUtil.Installers
{
    internal class SiraSettingsInstaller : Installer
    {
        private readonly Config _config;

        public SiraSettingsInstaller(Config config)
        {
            _config = config;
        }

        public override void InstallBindings()
        {
            Container.BindInstance(_config.FPFCToggle).AsCached();
            Container.BindInstance(_config.SongControl).AsCached();

            string[] args = Environment.GetCommandLineArgs();
            if (args.Any(a => a.Equals(FPFCToggle.EnableArgument, StringComparison.OrdinalIgnoreCase)) && !args.Any(a => a.Equals(FPFCToggle.DisableArgument, StringComparison.OrdinalIgnoreCase)))
            {
                Container.BindInterfacesTo<FPFCSettingsController>().AsCached();
                Container.BindInterfacesTo<FPFCAffinityDaemon>().AsCached().NonLazy();
            }
            else
            {
                Container.Bind<IFPFCSettings>().To<NoFPFCSettings>().AsCached();
            }
        }
    }
}