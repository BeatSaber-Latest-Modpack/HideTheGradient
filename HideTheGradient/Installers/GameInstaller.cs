using HideTheGradient.Managers;
using JetBrains.Annotations;
using Zenject;

namespace HideTheGradient.Installers;

[UsedImplicitly]
internal class GameInstaller : Installer
{
    public override void InstallBindings()
    {
        Container.BindInterfacesTo<GradientBackgroundRemovalPatch>().AsSingle();
    }
}