using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace FindTheExit.Game
{
    [Serializable]
    public struct LevelTheme
    {
        public Texture2D Wall;
        public Texture2D Floor;
        public Texture2D Ceiling;
    }

    [Serializable]
    public struct ScreenLayouts
    {
        public VisualTreeAsset MainMenu;
        public VisualTreeAsset Settings;
        public VisualTreeAsset Stage;
        public VisualTreeAsset BuffSelect;
    }

    // Every art, layout and input asset the game uses, assigned in the inspector.
    // Map.TextureVariant indexes Themes; an enemy's type indexes EnemySheets.
    [CreateAssetMenu(menuName = "Find the Exit/Game Assets")]
    public sealed class GameAssets : ScriptableObject
    {
        [SerializeField] private LevelTheme[] _themes;
        [SerializeField] private Texture2D _door;
        [SerializeField] private Texture2D[] _enemySheets;
        [SerializeField] private Texture2D[] _enemyHideSheets;
        [SerializeField] private Material _wallMaterial;
        [SerializeField] private Material _planeMaterial;
        [SerializeField] private Material _spriteMaterial;
        [SerializeField] private Material _countdownMaterial;
        [SerializeField] private ScreenLayouts _layouts;
        [SerializeField] private InputActionAsset _input;

        public LevelTheme[] Themes => _themes;
        public Texture2D Door => _door;
        public Texture2D[] EnemySheets => _enemySheets;
        public Texture2D[] EnemyHideSheets => _enemyHideSheets;
        public Material WallMaterial => _wallMaterial;
        public Material PlaneMaterial => _planeMaterial;
        public Material SpriteMaterial => _spriteMaterial;
        public Material CountdownMaterial => _countdownMaterial;
        public ScreenLayouts Layouts => _layouts;
        public InputActionAsset Input => _input;
    }
}
