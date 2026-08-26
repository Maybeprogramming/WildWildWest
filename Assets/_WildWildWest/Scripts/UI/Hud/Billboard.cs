using UnityEngine;

namespace WildWildWest.UI.Hud
{
    /// <summary>Keeps a world-space widget facing the camera.</summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("Wild Wild West/UI/Billboard")]
    public sealed class Billboard : MonoBehaviour
    {
        private Camera view;

        private void LateUpdate()
        {
            if (!isActiveAndEnabled) return;

            if (view == null) view = Camera.main;
            if (view == null) return;

            Vector3 toCamera = transform.position - view.transform.position;
            if (toCamera.sqrMagnitude < Mathf.Epsilon) return;

            transform.rotation = Quaternion.LookRotation(toCamera, Vector3.up);
        }
    }
}
