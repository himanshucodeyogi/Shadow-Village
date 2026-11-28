using System;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Game.Editor.Builders
{
    /// <summary>Small helpers shared by the content builders.</summary>
    internal static class BuildUtil
    {
        public static int Layer(string name)
        {
            int layer = LayerMask.NameToLayer(name);
            if (layer < 0)
                throw new InvalidOperationException($"Missing layer {name}");
            return layer;
        }

        public static int Mask(params string[] layers) => LayerMask.GetMask(layers);

        /// <summary>Loads the asset at <paramref name="path"/>, creating it first if needed (keeps GUIDs stable).</summary>
        public static T LoadOrCreate<T>(string path) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null)
                return asset;
            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        /// <summary>Sets serialized (usually private) fields: values may be Object, bool, int, float, string, Vector2/3, Color, LayerMask or enums.</summary>
        public static void Set(Object target, params (string field, object value)[] values)
        {
            var serialized = new SerializedObject(target);
            foreach ((string field, object value) in values)
            {
                SerializedProperty property = serialized.FindProperty(field);
                if (property == null)
                    throw new InvalidOperationException($"{target.GetType().Name} has no serialized field '{field}'");
                Assign(property, value);
            }
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void SetArray(Object target, string field, Object[] values)
        {
            var serialized = new SerializedObject(target);
            SerializedProperty list = serialized.FindProperty(field);
            if (list == null)
                throw new InvalidOperationException($"{target.GetType().Name} has no serialized field '{field}'");
            list.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++)
                list.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void Assign(SerializedProperty property, object value)
        {
            switch (value)
            {
                case null:
                    property.objectReferenceValue = null;
                    break;
                case Object obj:
                    property.objectReferenceValue = obj;
                    break;
                case bool b:
                    property.boolValue = b;
                    break;
                case Enum e:
                    property.intValue = Convert.ToInt32(e);
                    break;
                case int i:
                    property.intValue = i;
                    break;
                case float f:
                    property.floatValue = f;
                    break;
                case string s:
                    property.stringValue = s;
                    break;
                case Vector2 v2:
                    property.vector2Value = v2;
                    break;
                case Vector3 v3:
                    property.vector3Value = v3;
                    break;
                case Vector4 v4:
                    property.vector4Value = v4;
                    break;
                case Color color:
                    property.colorValue = color;
                    break;
                case LayerMask mask:
                    property.intValue = mask.value;
                    break;
                default:
                    throw new InvalidOperationException($"Unsupported value type {value.GetType().Name} for {property.name}");
            }
        }

        public static GameObject Child(Transform parent, string name, Vector3 localPosition)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            go.layer = parent.gameObject.layer;
            return go;
        }

        public static SpriteRenderer SpriteChild(Transform parent, string name, Sprite sprite, Vector3 localPosition, int sortingOrder, Color? color = null)
        {
            GameObject go = Child(parent, name, localPosition);
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = sortingOrder;
            renderer.color = color ?? Color.white;
            return renderer;
        }

        public static GameObject SavePrefab(GameObject root, string path)
        {
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }
    }
}
