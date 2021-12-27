using System;
using UnityEngine;

namespace samochreno
{
    /// <summary>
    /// Class that represents 2D directions such as:
    /// <para/>
    /// Up, Down, Right, Left.
    /// </summary>
    public class Direction
    {
        public Direction(DirectionEnum t_value) => value = t_value;

        private DirectionEnum value;

        public DirectionEnum GetDirection() => value;

        public void SetDirection(DirectionEnum t_value) => value = t_value;

        public DirectionEnum GetOppositeDirection()
        {
            return value switch
            {
                DirectionEnum.Up => DirectionEnum.Down,
                DirectionEnum.Down => DirectionEnum.Up,
                DirectionEnum.Right => DirectionEnum.Left,
                DirectionEnum.Left => DirectionEnum.Right,
                _ => throw new Exception()
            };
        }

        /// <summary>
        /// Returns: This directions value converted to a new Vector2.
        /// <para/>
        /// Example: DirectionEnum.Up -> new Vector2(0, 1).
        /// </summary>
        public Vector2 ToVector2() => value switch
        {
            DirectionEnum.Up => new Vector2(0, 1),
            DirectionEnum.Down => new Vector2(0, -1),
            DirectionEnum.Right => new Vector2(1, 0),
            DirectionEnum.Left => new Vector2(-1, 0),
            _ => throw new Exception()
        };
    }

    public enum DirectionEnum
    {
        None,
        Up,
        Down,
        Right,
        Left
    }
}
