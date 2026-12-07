using HideTheGradient.UI;
using JetBrains.Annotations;
using Zenject;

namespace HideTheGradient.Installers;

[UsedImplicitly]
internal class MenuInstaller : Installer
{
    public override void InstallBindings()
    {
        Container.BindInterfacesTo<SettingsTab>().AsSingle();
    }
}
