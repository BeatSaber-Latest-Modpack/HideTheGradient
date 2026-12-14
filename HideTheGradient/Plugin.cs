using HideTheGradient.Configuration;
using HideTheGradient.Installers;
using IPA;
using IPA.Config.Stores;
using SiraUtil.Zenject;
using IPAConfig = IPA.Config.Config;
using IPALogger = IPA.Logging.Logger;

namespace HideTheGradient;

[Plugin(RuntimeOptions.DynamicInit)]
[NoEnableDisable]
internal class Plugin
{
    private static IPALogger Log { get; set; } = null!;

    [Init]
    public Plugin(IPALogger ipaLogger, IPAConfig ipaConfig, Zenjector zenjector)
    {
        Log = ipaLogger;
        zenjector.UseLogger(Log);
        
        PluginConfig config = ipaConfig.Generated<PluginConfig>();
        zenjector.Install(Location.App, container => container.BindInstance(config).AsSingle());

        zenjector.Install<MenuInstaller>(Location.Menu);
        zenjector.Install<GameInstaller>(Location.Player);
        
        Log.Info("Plugin loaded");
    }
}