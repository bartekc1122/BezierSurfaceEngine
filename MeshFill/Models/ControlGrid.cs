using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using MeshFill.Utils;

namespace MeshFill.Models
{
    public  class ControlGrid
    {
        public Grid ControlPointsGrid;
        public Grid Grid;
        public List<Line> GridLines;
        public List<Triangle> Triangles;

        public int AlphaAngleDegrees;
        public int BetaAngleDegrees;
        public int TessellationDensity;
        public float ks;
        public float kd;
        public int m;
        public Vector3 lightPos;
        public Color lightColor;
        public Color MaterialColor;

        public Bitmap TextureMap;
        public bool UseTexture = false;

        public Bitmap NormalNap;
        public bool UseNormalMap = false;

        public float SpotlightExponent;
        public ControlGrid(List<Vector3> vertices, int height, int width, int alphaAngleGegrees, int betaAngleDegrees, int tessellationDensity, float ks, float kd, int m, Vector3 lightPoz)
        {
            this.AlphaAngleDegrees = alphaAngleGegrees;
            this.BetaAngleDegrees = betaAngleDegrees;
            this.TessellationDensity = tessellationDensity;
            this.ks = ks;
            this.kd = kd;
            this.m = m;
            this.lightPos = lightPoz;
            this.ControlPointsGrid = new Grid(vertices, height, width);
            this.Grid = new Grid(vertices,height,width);
            this.SpotlightExponent = 10.0f;
            lightColor = Color.White;
            MaterialColor = Color.Red;
            CalculateGrid();
        }
        public void CalculateGrid()
        {
            Grid.ControlPoints= Functions.RotateControlPoints(ControlPointsGrid,AlphaAngleDegrees, BetaAngleDegrees);
            GridLines = Functions.GridLinesFromPoints(Grid);
            Triangles = Functions.TriangulateBezierSurface(Grid, TessellationDensity);
        }
    }
}
