using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Numerics;

namespace MeshFill.Models
{
    public class Triangle
    {
        public readonly Vector3 p1, p2, p3; // points of triangle
        public readonly Vector3 n1, n2, n3; // normal vectors in vertexes
        public readonly Vector2 uv1, uv2, uv3; // [0, 1] - where we are on the grid
        public readonly Vector3 pu1, pu2, pu3; // diff 
        public readonly Vector3 pv1, pv2, pv3;
        public Triangle(Vector3 p1, Vector3 p2, Vector3 p3)
        {
            this.p1 = p1;
            this.p2 = p2;
            this.p3 = p3;
        }
        public Triangle(Vector3 p1, Vector3 p2, Vector3 p3, Vector3 n1, Vector3 n2, Vector3 n3, Vector2 uv1, Vector2 uv2, Vector2 uv3,
            Vector3 pu1, Vector3 pu2, Vector3 pu3,
            Vector3 pv1, Vector3 pv2, Vector3 pv3) 
        {
            this.p1 = p1;
            this.p2 = p2;
            this.p3 = p3;
            this.n1 = n1;
            this.n2 = n2;
            this.n3 = n3;
            this.uv1 = uv1;
            this.uv2 = uv2;
            this.uv3 = uv3;
            this.pu1 = pu1; this.pu2 = pu2; this.pu3 = pu3;
            this.pv1 = pv1; this.pv2 = pv2; this.pv3 = pv3;
        }
        // Return 3 sorted edges by Y
        public List<(Vector3, Vector3)> SortedEdges()
        {
            List<Vector3> points = new List<Vector3> { p1, p2, p3 };
            points.Sort((a, b) => a.Y.CompareTo(b.Y));
            return new List<(Vector3, Vector3)> { (points[0], points[1]), (points[0], points[2]), (points[1], points[2]) };
        }
    }
}
