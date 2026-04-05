using System;
using System.Collections.Generic;
using System.Text;

namespace snake0604.Models
{
    public class Snake
    {
        public int Id;
        public Coordinate Coordinate;
        public Vector Vector;
        public int Lenght;
        public int Speed;

        public Snake(int speed = 1)
        {
            Id = 1;
            Coordinate = new Coordinate(2, 2);
            Vector = new Vector();
            Lenght = 2;
            Speed = speed;
        }

        public void Move()
        {
            Coordinate vectorCoord = Vector.GetCoordinate();
            Coordinate.X = (ushort)(Coordinate.X + vectorCoord.X);
            Coordinate.Y = (ushort)(Coordinate.Y + vectorCoord.Y);
        }
    }
}
