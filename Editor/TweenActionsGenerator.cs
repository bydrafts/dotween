using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using DG.Tweening;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;
using Path = DG.Tweening.Plugins.Core.PathCore.Path;

namespace Drafts.DoTween.Tweens
{
    public static class TweenActionsGenerator
    {
        [MenuItem("Drafts/DoTween/Generate Actions")]
        public static void CreateFile()
        {
            var path = EditorUtility.SaveFilePanel("Save Generated Tween Actions", "Assets", "GeneratedTweenActions.cs", "cs");
            if (string.IsNullOrEmpty(path)) return;
            WriteCode(path);
            AssetDatabase.Refresh();
        }

        private static void WriteCode(string path)
        {
            var extensionTypes = new (string c, Type t, string n)[]
            {
                ("DOTWEEN", typeof(ShortcutExtensions), "Core"),
                ("DOTWEEN", typeof(DOTweenModuleUtils), "Utils"),
#if !DOTWEEN_NOAUDIO
                ("!DOTWEEN_NOAUDIO", typeof(DOTweenModuleAudio), "Audio"),
#endif
#if !DOTWEEN_NOPHYSICS
                ("!DOTWEEN_NOPHYSICS", typeof(DOTweenModulePhysics), "Physics"),
#endif
#if !DOTWEEN_NOPHYSICS2D
                ("!DOTWEEN_NOPHYSICS2D", typeof(DOTweenModulePhysics2D), "Physics2d"),
#endif
#if !DOTWEEN_NOSPRITES
                ("!DOTWEEN_NOSPRITES", typeof(DOTweenModuleSprite), "Sprite"),
#endif
#if !DOTWEEN_NOUI
                ("!DOTWEEN_NOUI", typeof(DOTweenModuleUI), "UI"),
#endif
                //typeof(DOTweenModuleTransform),
            };

            foreach (var (condition, type, name) in extensionTypes)
                WriteFile(path.Replace(".cs", $"{name}.cs"), type, condition);
        }

        private static void WriteFile(string path, Type type, string condition)
        {
            var code = new StringBuilder();
            code.AppendLine($"#if {condition}\n");
            code.AppendLine("using System;");
            code.AppendLine("using DG.Tweening;");
            code.AppendLine("using UnityEngine;");
            code.AppendLine("using UnityEngine.UI;");
            code.AppendLine("using UnityEngine.Audio;");
            code.AppendLine("using UnityEngine.Scripting;");
            code.AppendLine("");
            code.AppendLine("namespace Drafts.DoTween.Tweens");
            code.AppendLine("{");

            foreach (var method in type.GetMethods(BindingFlags.Public | BindingFlags.Static))
            {
                if (!ValidMethod(method)) continue;

                var parameters = method.GetParameters();
                var targetType = parameters[0].ParameterType;
                var className = targetType.Name + "_" + method.Name.Replace("DO", "");

                if (_forbiddenTypes.Contains(targetType)) continue;

                code.AppendLine("    [Preserve, Serializable]");
                code.AppendLine($"    public class {className} : ITweenAction");
                code.AppendLine("    {");
                code.AppendLine($"        [SerializeField] private {targetType.Name} target;");

                for (var i = 1; i < parameters.Length; i++)
                {
                    var p = parameters[i];
                    var typeName = GetFriendlyName(p.ParameterType);
                    var defaultValue = GetDefaultValue(p);
                    code.AppendLine($"        [SerializeField] private {typeName} {p.Name}{defaultValue};");
                }

                var args = string.Join(", ", parameters.Skip(1).Select(p => p.Name));
                code.AppendLine("");
                code.AppendLine($"        public Tweener Play() => target.{method.Name}({args});");
                code.AppendLine("    }\n");
            }

            code.AppendLine("}\n");
            code.AppendLine("\n#endif");
            File.WriteAllText(path, code.ToString());
        }

        private static string GetDefaultValue(ParameterInfo p)
        {
            if (!p.HasDefaultValue) return "";
            var val = p.DefaultValue;
            if (val == null) return " = null";
            if (p.ParameterType == typeof(float)) return $" = {val}f";
            if (p.ParameterType == typeof(bool)) return $" = {val.ToString().ToLower()}";
            if (p.ParameterType == typeof(string)) return $" = \"{val}\"";
            return p.ParameterType.IsEnum ? $" = {p.ParameterType.Name}.{val}" : $" = {val}";
        }

        private static string GetFriendlyName(Type type)
        {
            if (type == typeof(float)) return "float";
            if (type == typeof(bool)) return "bool";
            if (type == typeof(int)) return "int";
            if (type == typeof(string)) return "string";
            if (type.IsArray) return GetFriendlyName(type.GetElementType()) + "[]";
            return type.Name;
        }

        private static readonly HashSet<Type> _forbiddenTypes = new()
        {
            typeof(Color2),
            typeof(Path),
            typeof(Material),
        };

        private static bool ValidMethod(MethodInfo m) =>
            m.Name.StartsWith("DO") &&
            typeof(Tweener).IsAssignableFrom(m.ReturnType) &&
            m.GetParameters().Length > 0 &&
            typeof(Object).IsAssignableFrom(m.GetParameters()[0].ParameterType) &&
            m.GetParameters().All(p => !p.ParameterType.IsConstructedGenericType
                                       && !_forbiddenTypes.Contains(p.ParameterType));
    }
}