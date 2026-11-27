using SiraUtil.Services.Events;
using SiraUtil.Submissions;
using SiraUtil.Tools.FPFC;
using Zenject;

namespace SiraUtil.Installers
{
    internal class SiraGlobalServicesInstaller : Installer
    {
        public override void InstallBindings()
        {
            Container.BindInterfacesTo<FPFCFixDaemon>().AsCached();
            Container.BindInterfacesTo<InputSpoofFPFCListener>().AsCached();
            Container.BindInterfacesTo<FinishEventDispatcher>().AsCached();
            Container.Bind<SubmissionDataContainer>().AsCached();
        }
    }
}