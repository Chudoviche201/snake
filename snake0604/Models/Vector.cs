using System;
using System.Collections.Generic;
using System.Text;

namespace snake0604.Models
{
    public class Vector
    {
        private Coordinate coordinate;

        public Vector()
        {
            this.coordinate = new Coordinate(0, 1);
        }

        public Coordinate GetCoordinate()
        {
            return coordinate;
        }

        public void MoveUp()
        {
            if (coordinate.Y != -1)
            {
                coordinate.X = 0;
                coordinate.Y = -1;
            }
            else
            {
                throw new Exception("Ошибка");
            }
        }

        public void MoveDown()
        {
            if (coordinate.Y != 1)
            {
                coordinate.X = 0;
                coordinate.Y = 1;
            }
            else
            {
                throw new Exception("Ошибка");
            }
        }

        public void MoveLeft()
        {
            if (coordinate.X != 1)
            {
                coordinate.X = -1;
                coordinate.Y = 0;
            }
            else
            {
                throw new Exception("Ошибка");
            }
        }

        public void MoveRight()
        {
            if (coordinate.X != -1)
            {
                coordinate.X = 1;
                coordinate.Y = 0;
            }
            else
            {
                throw new Exception("Ошибка");
            }
        }
    }
}

