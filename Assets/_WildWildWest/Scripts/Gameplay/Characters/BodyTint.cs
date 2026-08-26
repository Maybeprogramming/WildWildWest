using UnityEngine;

namespace WildWildWest.Gameplay.Characters
{
    /// <summary>
    /// Recolors a character's placeholder mesh per instance through a property
    /// block, so every enemy kind can look different while sharing one material.
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("Wild Wild West/Characters/Body Tint")]
    public sealed class BodyTint : MonoBehaviour
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        [SerializeField] private Renderer[] targets = System.Array.Empty<Renderer>();

        private MaterialPropertyBlock propertyBlock;

        public void Apply(Color color)
        {
            propertyBlock ??= new MaterialPropertyBlock();

            foreach (Renderer target in targets)
            {
                if (target == null) continue;

                target.GetPropertyBlock(propertyBlock);
                propertyBlock.SetColor(BaseColorId, color);
                target.SetPropertyBlock(propertyBlock);
            }
        }

        private void Reset() => targets = GetComponentsInChildren<Renderer>();
    }
}
