using System;
using UnityEditor;
using UnityEngine;

namespace Drafts.DoTween
{
    [CustomPropertyDrawer(typeof(ISequenceAction))]
    public class SequenceActionDrawer : PropertyDrawer
    {
        private static SearchProvider _search;

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            if (property.managedReferenceValue == null)
                return EditorGUIUtility.singleLineHeight;
            return EditorGUI.GetPropertyHeight(property);
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            if (property.managedReferenceValue == null)
            {
                if (!GUI.Button(position, "<- null ->")) return;
                var fieldType = fieldInfo.FieldType.IsArray ? fieldInfo.FieldType.GetElementType() : fieldInfo.FieldType;
                var types = TypeCache.GetTypesDerivedFrom(fieldType);
                _search ??= SearchProvider.Create(fieldType!.Name, types, o => ((Type)o).Name);
                _search.Search(property);
            }
            else
            {
                var rect = position;
                rect.width = rect.height = EditorGUIUtility.singleLineHeight;

                var propertyRect = position;
                propertyRect.x += rect.width + 16;
                propertyRect.width -= rect.width + 16;

                label.text = property.managedReferenceValue.GetType().Name;
                EditorGUI.indentLevel--;
                EditorGUI.PropertyField(propertyRect, property, label, true);
                EditorGUI.indentLevel++;

                if (GUI.Button(rect, "-"))
                {
                    property.managedReferenceValue = null;
                    property.serializedObject.ApplyModifiedProperties();
                }
            }
        }
    }
}