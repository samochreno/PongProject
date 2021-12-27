using System;
using UnityEngine;

namespace samochreno
{
    /// <summary>
    /// Represents a square area. Constructed by 2 diagonal corners.
    /// </summary>
    public class SquareArea
    {
        public SquareArea(Vector2 t_corner1, Vector2 t_corner2)
        {
            var x1 = t_corner1.x;
            var x2 = t_corner2.x;

            var y1 = t_corner1.y;
            var y2 = t_corner2.y;

            if (x1 == x2 || y1 == y2)
                IsInvalid = true;

            if (x1 > x2)
            {
                MinX = x2;
                MaxX = x1;
            }
            else
            {
                MinX = x1;
                MaxX = x2;
            }

            if (y1 > y2)
            {
                MinY = y2;
                MaxY = y1;
            }
            else
            {
                MinY = y1;
                MaxY = y2;
            }
        }

        public SquareArea(float t_minX, float t_maxX, float t_minY, float t_maxY)
        {
            MinX = t_minX;
            MaxX = t_maxX;

            MinY = t_minY;
            MaxY = t_maxY;

            if (t_minX == t_maxX || t_minY == t_maxY)
                IsInvalid = true;
        }

        public bool IsInvalid { get; private set; }

        public float MinX { get; private set; }
        public float MaxX { get; private set; }

        public float MinY { get; private set; }
        public float MaxY { get; private set; }
    }

    public static class SMath
    {
        public static Vector2 RoundToInt(Vector2 t_input) => new(Mathf.RoundToInt(t_input.x), Mathf.RoundToInt(t_input.y));

        public static Vector3 RoundToInt(Vector3 t_input) => new(Mathf.RoundToInt(t_input.x), Mathf.RoundToInt(t_input.y), Mathf.RoundToInt(t_input.z));

        public static int BoolToInt(bool t_input) => t_input ? 1 : 0;

        public static bool IntToBool(int t_input) => Convert.ToBoolean(t_input);

        public static string BoolToString(bool t_input) => t_input ? "1" : "0";

        public static bool StringToBool(string t_input) => t_input switch
        {
            "0" => false,
            "1" => true,
            _ => throw new Exception(),
        };

        /// <summary>
        /// The left-shift operator (<<) shifts its first operand left by the number of bits 
        /// specified by its second operand. The type of the second operand must be an int.
        /// </summary>
        public static LayerMask LayerIDToLayerMask(int t_layerID) => 1 << t_layerID;

        public static float Distance(float t_float1, float t_float2) => Mathf.Abs(t_float1 - t_float2);
    }
}
