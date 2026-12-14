using System.Runtime.CompilerServices;
using IPA.Config.Stores;
using JetBrains.Annotations;

[assembly: InternalsVisibleTo(GeneratedStore.AssemblyVisibilityTarget)]
namespace HideTheGradient.Configuration;

[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
internal class PluginConfig
{
    public virtual bool Enabled { get; set; } = true;
}
