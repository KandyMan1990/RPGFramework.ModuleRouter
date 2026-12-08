using RPGFramework.Core.Editor;
using UnityEngine.UIElements;

namespace RPGFramework.ModuleRouter.Editor
{
    /// <summary>How each of the default router's routes covers and reveals the screen, and fades the music.</summary>
    internal sealed class ModuleRouterConfigSection : IGameDataSection
    {
        private const string TITLE = "Module Router Config";

        string IGameDataSection.Tab => GameDataTabs.SYSTEM;

        int IGameDataSection.Order => GameDataTabs.SYSTEM_ORDER + 70;

        string IGameDataSection.Title => TITLE;

        VisualElement IGameDataSection.Create()
        {
            IProjectAssetInspectorFactory inspectors = new ProjectAssetInspectorFactory();

            return inspectors.Create(typeof(ModuleRouterConfig), TITLE);
        }
    }
}
