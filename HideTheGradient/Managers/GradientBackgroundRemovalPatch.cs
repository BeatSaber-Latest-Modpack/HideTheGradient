using JetBrains.Annotations;
using UnityEngine;
using Zenject;

namespace HideTheGradient.Managers;

[UsedImplicitly]
internal class GradientBackgroundRemovalPatch : IInitializable
{
    private static LightWithIdManager? _lightWithIdManager;
    
    [Inject]
    public GradientBackgroundRemovalPatch(LightWithIdManager lightWithIdManager)
    {
        _lightWithIdManager = lightWithIdManager;
    }
    
    public void Initialize()
    {
        Transform? gradientBackgroundTransform = _lightWithIdManager?.transform.parent.Find("GradientBackground");
        gradientBackgroundTransform?.gameObject.SetActive(false);
    }
}