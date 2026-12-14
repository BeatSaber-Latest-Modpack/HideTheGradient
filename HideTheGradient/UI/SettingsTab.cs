using System;
using BeatSaberMarkupLanguage.Attributes;
using BeatSaberMarkupLanguage.GameplaySetup;
using HideTheGradient.Configuration;
using JetBrains.Annotations;
using Zenject;

namespace HideTheGradient.UI;

[UsedImplicitly]
internal class SettingsTab : IInitializable, IDisposable
{
    private const string TabName = "HideTheGradient";
    
    private readonly PluginConfig _config;
    private readonly GameplaySetup _gameplaySetup;

    public SettingsTab(PluginConfig config, GameplaySetup gameplaySetup)
    {
        _config = config;
        _gameplaySetup = gameplaySetup;
    }

    [UIValue("enabled")]
    protected bool Enabled
    {
        get => _config.Enabled;
        set => _config.Enabled = value;
    }

    public void Initialize()
    {
        _gameplaySetup.AddTab(TabName, "HideTheGradient.UI.SettingsTab.bsml", this);
    }

    public void Dispose()
    {
        _gameplaySetup.RemoveTab(TabName);
    }
}
