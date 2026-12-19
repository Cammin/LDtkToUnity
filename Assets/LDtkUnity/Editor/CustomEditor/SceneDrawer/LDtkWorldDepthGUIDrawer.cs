using UnityEditor;
using UnityEditor.Overlays;

namespace LDtkUnity.Editor
{
    [Overlay(typeof(SceneView), nameof(LDtkWorldDepthGUIDrawer), "LDtk World Depth", true)]
    internal sealed class LDtkWorldDepthGUIDrawer : IMGUIOverlay
    {
        private readonly LDtkWorldDepthGUI _worldDepthGUI = new LDtkWorldDepthGUI();
        
        public override void OnGUI()
        {
            if (_worldDepthGUI.CanDraw())
            {
                _worldDepthGUI.DrawWindow();
            }
        }
    }
}
