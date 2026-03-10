using System;
using UnityEditor;
using UnityEngine;

namespace Drafts.DoTween
{
    [CustomPropertyDrawer(typeof(Tweens.Join))]
    [CustomPropertyDrawer(typeof(Tweens.Append))]
    [CustomPropertyDrawer(typeof(Tweens.Insert))]
    [CustomPropertyDrawer(typeof(Tweens.Delay))]
    public class TweenActionDrawer : PropertyDrawer
    {
        private static SearchProvider _search;

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            var tween = property.FindPropertyRelative("action");
            if (tween?.managedReferenceValue == null)
                return EditorGUIUtility.singleLineHeight;
            return EditorGUI.GetPropertyHeight(tween);
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var tween = property.FindPropertyRelative("action");
            var time = property.FindPropertyRelative("time");
            var ease = property.FindPropertyRelative("ease");

            var actionReady = tween is not { managedReferenceValue: null };
            if (actionReady)
            {
                var rect = position;
                rect.height = EditorGUIUtility.singleLineHeight;
                rect.x = position.xMax;

                if (ease != null)
                {
                    rect.width = 80;
                    rect.x -= rect.width;
                    EditorGUI.PropertyField(rect, ease, GUIContent.none);
                    rect.x -= 10;
                }
                
                if (time != null)
                {
                    rect.width = 40;
                    rect.x -= rect.width;
                    EditorGUI.PropertyField(rect, time, GUIContent.none);
                    
                    rect.width = 35;
                    rect.x -= rect.width;
                    EditorGUI.LabelField(rect, "time");
                }
            }

            var selfName = property.managedReferenceValue.GetType().Name;
            label.text = $"    {selfName}: ";

            var btnRect = position;
            btnRect.width = btnRect.height = EditorGUIUtility.singleLineHeight;
            if (GUI.Button(btnRect, "-"))
            {
                property.managedReferenceValue = null;
                property.serializedObject.ApplyModifiedProperties();
                return;
            }

            if (tween == null)
            {
                EditorGUI.LabelField(position, label);
                return;
            }
            
            if (tween.managedReferenceValue == null)
            {
                EditorGUI.LabelField(position, label);

                var rect = position;
                rect.x += EditorGUIUtility.labelWidth;
                rect.width -= EditorGUIUtility.labelWidth;

                if (!GUI.Button(rect, "<- null ->")) return;
                var types = TypeCache.GetTypesDerivedFrom<ITweenAction>();
                _search ??= SearchProvider.Create("Tweens", types, o => ((Type)o).Name);
                _search.Search(tween);
            }
            else
            {
                label.text += tween.managedReferenceValue.GetType().Name;
                EditorGUI.PropertyField(position, tween, label, true);
            }
        }
    }
}