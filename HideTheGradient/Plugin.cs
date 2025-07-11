using HideTheGradient.Installers;
using IPA;
using SiraUtil.Zenject;
using IPALogger = IPA.Logging.Logger;

namespace HideTheGradient;

[Plugin(RuntimeOptions.DynamicInit)]
[NoEnableDisable]
internal class Plugin
{
    private static IPALogger Log { get; set; } = null!;

    [Init]
    public Plugin(IPALogger ipaLogger, Zenjector zenjector)
    {
        Log = ipaLogger;
        zenjector.UseLogger(Log);
        
        zenjector.Install<GameInstaller>(Location.Player);
        
        Log.Info("Plugin loaded");
    }
}