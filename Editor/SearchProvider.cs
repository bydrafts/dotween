using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

namespace Drafts.DoTween
{
    public class SearchProvider : ScriptableObject, ISearchWindowProvider
    {
        private string _title;
        private IEnumerable<Type> _items;
        private Func<object, string> _getName;
        private SerializedProperty _property;

        public static SearchProvider Create(
            string title,
            IEnumerable<Type> items,
            Func<object, string> getName)
        {
            var so = CreateInstance<SearchProvider>();
            so._title = title;
            so._items = items;
            so._getName = getName;

            return so;
        }

        public void Search(SerializedProperty property)
        {
            _property = property;
            this.OpenWindow();
        }

        public List<SearchTreeEntry> CreateSearchTree(SearchWindowContext context)
        {
            var list = new List<SearchTreeEntry>();
            list.AddGroup(_title, 0);

            foreach (var item in _items)
                list.AddEntry(_getName(item), 1, item);

            return list;
        }

        public bool OnSelectEntry(SearchTreeEntry entry, SearchWindowContext context)
        {
            _property.managedReferenceValue = Activator.CreateInstance((Type)entry.userData);
            _property.serializedObject.ApplyModifiedProperties();
            return true;
        }
    }

    public static class SearchWindowHelper
    {
        public static void OpenWindow<T>(this T provider) where T : ScriptableObject, ISearchWindowProvider
        {
            var pos = new SearchWindowContext(GUIUtility.GUIToScreenPoint(Event.current.mousePosition));
            SearchWindow.Open(pos, provider);
        }

        public static void AddEntry(this List<SearchTreeEntry> list, string label, int level, object data = null)
        {
            var entry = new SearchTreeEntry(new GUIContent(label));
            entry.level = level;
            entry.userData = data;
            list.Add(entry);
        }

        public static void AddGroup(this List<SearchTreeEntry> list, string label, int level, object data = null)
        {
            var entry = new SearchTreeGroupEntry(new GUIContent(label));
            entry.level = level;
            entry.userData = data;
            list.Add(entry);
        }
    }
}