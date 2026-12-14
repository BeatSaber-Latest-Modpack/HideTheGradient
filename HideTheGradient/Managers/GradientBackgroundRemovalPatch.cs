using HideTheGradient.Configuration;
using JetBrains.Annotations;
using UnityEngine;
using Zenject;

namespace HideTheGradient.Managers;

[UsedImplicitly]
internal class GradientBackgroundRemovalPatch : IInitializable
{
    private static LightWithIdManager? _lightWithIdManager;
    private readonly PluginConfig _config;
    
    [Inject]
    public GradientBackgroundRemovalPatch(LightWithIdManager lightWithIdManager, PluginConfig config)
    {
        _lightWithIdManager = lightWithIdManager;
        _config = config;
    }
    
    public void Initialize()
    {
        if (!_config.Enabled)
        {
            return;
        }

        Transform? gradientBackgroundTransform = _lightWithIdManager?.transform.parent.Find("GradientBackground");
        gradientBackgroundTransform?.gameObject.SetActive(false);
    }
}