using System.Collections.Generic;
using UnityEngine;

namespace Seguay
{
    /// <summary>Shared URP material cache so procedural geometry looks consistent.</summary>
    public static class Mats
    {
        static readonly Dictionary<string, Material> Cache = new();

        public static Material Get(string name, Color color, float smoothness = 0.3f, float metallic = 0f)
        {
            string key = name + color + smoothness + metallic;
            if (Cache.TryGetValue(key, out var mat)) return mat;

            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            mat = new Material(shader)
            {
                color = color
            };
            mat.SetFloat("_Smoothness", smoothness);
            mat.SetFloat("_Metallic", metallic);
            Cache[key] = mat;
            return mat;
        }

        public static Material Emissive(string name, Color color, float strength = 3f)
        {
            string key = "em_" + name + color + strength;
            if (Cache.TryGetValue(key, out var mat)) return mat;

            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            mat = new Material(shader) { color = color };
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", color * strength);
            Cache[key] = mat;
            return mat;
        }
    }
}