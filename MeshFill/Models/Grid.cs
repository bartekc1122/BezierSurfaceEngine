using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MeshFill.Utils;
using System.Numerics;

namespace MeshFill.Models
{
    public class Grid
    {
        public readonly int Height;
        public readonly int Width;
        public List<Vector3> ControlPoints { get { return _controlPoints; } set {
                if (value.Count != Height * Width)
                {
                    throw new ArgumentException("set: height * with != controlPoints.Count");
                }
                _controlPoints = value;
            } }
        private List<Vector3> _controlPoints;
        public Grid(List<Vector3> controlPoints, int height, int width)
        { 
            if (height <= 0 || width <= 0)
            {
                throw new ArgumentException("Height and Width must be positive.");
            }

            if (height * width != controlPoints.Count)
            {
                throw new ArgumentException("Init: height * with != controlPoints.Count");
            }
            Height = height;
            Width = width;
            _controlPoints= controlPoints;
        }
        public Grid(int height, int width)
        {
            if (height <= 0 || width <= 0)
            {
                throw new ArgumentException("Height and Width must be positive.");
            }

            Height = height;
            Width = width;

            int totalSize = height * width;
            _controlPoints = new List<Vector3>(totalSize);

            for (int i = 0; i < totalSize; i++)
            {
                _controlPoints.Add(Vector3.Zero);
            }
        }
        public Vector3 Get(int i, int j)
        {
            return _controlPoints[i * Width + j];
        }
        public void Set(int i, int j, Vector3 value)
        {
            _controlPoints[i * Width + j] = value;
        }
    }
}
