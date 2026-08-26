using System;
using UnityEditor;
using UnityEngine;
using WildWildWest.Core.Combat;
using Object = UnityEngine.Object;

namespace WildWildWest.EditorTools
{
    /// <summary>
    /// Writes private <c>[SerializeField]</c> values from generator code. Missing
    /// field names are reported loudly instead of failing silently, which is what
    /// makes the generated prefabs trustworthy after a rename.
    /// </summary>
    internal sealed class SerializedFieldWriter : IDisposable
    {
        private readonly SerializedObject serializedObject;
        private readonly Object target;

        public SerializedFieldWriter(Object target)
        {
            this.target = target != null ? target : throw new ArgumentNullException(nameof(target));
            serializedObject = new SerializedObject(target);
        }

        public SerializedFieldWriter Reference(string fieldName, Object value) =>
            Apply(fieldName, property => property.objectReferenceValue = value);

        public SerializedFieldWriter Float(string fieldName, float value) =>
            Apply(fieldName, property => property.floatValue = value);

        public SerializedFieldWriter Int(string fieldName, int value) =>
            Apply(fieldName, property => property.intValue = value);

        public SerializedFieldWriter Bool(string fieldName, bool value) =>
            Apply(fieldName, property => property.boolValue = value);

        public SerializedFieldWriter Text(string fieldName, string value) =>
            Apply(fieldName, property => property.stringValue = value);

        public SerializedFieldWriter Vector2(string fieldName, Vector2 value) =>
            Apply(fieldName, property => property.vector2Value = value);

        public SerializedFieldWriter Vector3(string fieldName, Vector3 value) =>
            Apply(fieldName, property => property.vector3Value = value);

        public SerializedFieldWriter Color(string fieldName, Color value) =>
            Apply(fieldName, property => property.colorValue = value);

        public SerializedFieldWriter Style(string fieldName, HealthBarStyle style)
        {
            if (style == null) return this;

            return Vector2($"{fieldName}.size", style.Size)
                .Color($"{fieldName}.fillColor", style.FillColor)
                .Color($"{fieldName}.backgroundColor", style.BackgroundColor)
                .Color($"{fieldName}.labelColor", style.LabelColor)
                .Float($"{fieldName}.fontSize", style.FontSize)
                .Bool($"{fieldName}.showsLabel", style.ShowsLabel);
        }

        /// <summary>LayerMask is serialized as an int, so it needs its own setter.</summary>
        public SerializedFieldWriter Mask(string fieldName, int mask) =>
            Apply(fieldName, property => property.intValue = mask);

        public SerializedFieldWriter ReferenceArray(string fieldName, params Object[] values) =>
            Apply(fieldName, property =>
            {
                property.arraySize = values.Length;
                for (int i = 0; i < values.Length; i++)
                {
                    property.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
                }
            });

        /// <summary>Resizes a serialized array or list and returns the property for element setup.</summary>
        public SerializedProperty Array(string fieldName, int size)
        {
            SerializedProperty property = Find(fieldName);
            if (property == null) return null;

            property.arraySize = size;
            return property;
        }

        public void Dispose() => serializedObject.ApplyModifiedPropertiesWithoutUndo();

        private SerializedFieldWriter Apply(string fieldName, Action<SerializedProperty> setter)
        {
            SerializedProperty property = Find(fieldName);
            if (property != null) setter(property);

            return this;
        }

        private SerializedProperty Find(string fieldName)
        {
            SerializedProperty property = serializedObject.FindProperty(fieldName);
            if (property == null)
            {
                Debug.LogError(
                    $"[SerializedFieldWriter] '{target.GetType().Name}' has no serialized field '{fieldName}'.",
                    target);
            }

            return property;
        }
    }
}
