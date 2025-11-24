using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.Design.Serialization;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Numerics;
using System.Security.Cryptography.Pkcs;
using System.Text;
using System.Threading.Tasks;
using MeshFill.Models;

namespace MeshFill.Utils;
public static class Functions
{
    public static Vector3 RotatePointZ(Vector3 point, float degrees)
    {
        float radians = (float)Math.PI * degrees / 180;
        var rotationMatrix = Matrix4x4.CreateRotationZ(radians);
        return Vector3.Transform(point, rotationMatrix);
    }
    public static Vector3 RotatePointX(Vector3 point, float degrees)
    {
        float radians = (float)Math.PI * degrees / 180;
        var rotationMatrix = Matrix4x4.CreateRotationX(radians);
        return Vector3.Transform(point, rotationMatrix);
    }
    static public List<Vector3> RotateControlPoints(Grid grid, float alphaAngle, float betaAngle)
    {
        var list = new List<Vector3>();
        foreach (var point in grid.ControlPoints)
        {
            var pointRotateZ = Functions.RotatePointZ(point, alphaAngle);
            var pointRotateX = Functions.RotatePointX(pointRotateZ, betaAngle);
            list.Add(pointRotateX);
        }
        return list;
    }
    static public int factorial(int n)
    {
        int ans = 1;
        for (int i = 2; i <= n; i++)
        {
            ans = ans * i;
        }
        return ans;
    } // https://www.geeksforgeeks.org/dsa/program-for-factorial-of-a-number/
    public static List<Line> GridLinesFromPoints(Grid grid)
    {
        List<Line> lines = new List<Line>();
        // Horizontal lines
        for (int i = 0; i < grid.Height; i++)
        {
            for (int j = 0; j < grid.Width - 1; j++)
            {
                lines.Add(new Line(grid.ControlPoints[j + i * grid.Width], grid.ControlPoints[j + 1 + i * grid.Width]));
            }
        }
        // Vertical lines
        for (int i = 0; i < grid.Height - 1; i++)
        {
            for (int j = 0; j < grid.Width; j++)
            {
                lines.Add(new Line(grid.ControlPoints[j + i * grid.Height], grid.ControlPoints[j + (i + 1) * grid.Height]));
            }
        }
        return lines;
    }
    // i - index of the basis function
    // n - degree of the polynomial
    // t - parameter value
    public static float BezierPolynomial(int i, int n, float t)
    {
        float binomial_coefficient = factorial(n) / (factorial(n - i) * factorial(i));
        return (float)(binomial_coefficient * Math.Pow(t, i) * Math.Pow((double)(1 - t), (double)(n - i)));
    }
    public static Vector3 EvaluateBezierSurface(Grid grid, float u, float v)
    {
        var point = new Vector3(0, 0, 0);
        for (int i = 0; i < grid.Height; i++)
        {
            for (int j = 0; j < grid.Width; j++)
            {
                var Bi = BezierPolynomial(i, grid.Height - 1, u);
                var Bj = BezierPolynomial(j, grid.Width - 1, v);
                point += Vector3.Multiply(Bi * Bj, grid.Get(i, j));
            }
        }
        return point;
    }
    public static Vector3 DuPartialDerivativeBezierPolynomial(Grid grid, float u, float v)
    {
        var du = new Vector3(0, 0, 0);
        var n = grid.Height - 1;
        var m = grid.Width - 1;
        for (int i = 0; i <= n - 1; i++)
        {
            for (int j = 0; j <= m; j++)
            {
                var Bi = BezierPolynomial(i, n - 1, u);
                var Bj = BezierPolynomial(j, m, v);
                du += Vector3.Multiply(Bi * Bj, grid.Get(i+1, j) - grid.Get(i, j));
            }
        }
        return du * n;
    }
    public static Vector3 DvPartialDerivativeBezierPolynomial(Grid grid, float u, float v)
    {
        var dv = new Vector3(0, 0, 0);
        var n = grid.Height - 1;
        var m = grid.Width - 1;
        for (int i = 0; i <= n; i++)
        {
            for (int j = 0; j <= m - 1; j++)
            {
                var Bi = BezierPolynomial(i, n, u);
                var Bj = BezierPolynomial(j, m - 1, v);
                dv += Vector3.Multiply(Bi * Bj, grid.Get(i, j + 1) - grid.Get(i, j));
            }
        }
        return dv * m;
    }
    public static Vector3 GetNormalVector(Grid grid, float u, float v)
    {
        var du = DuPartialDerivativeBezierPolynomial(grid, u, v);
        var dv = DvPartialDerivativeBezierPolynomial(grid, u, v);
        var crossProduct = Vector3.Cross(du, dv);
        var normal = NormalizeVector(crossProduct);
        return normal;
    }

    public static List<Triangle> TriangulateBezierSurface(Grid grid, int resolution)
    {
        int size = resolution + 1;
        Vector3[,] points = new Vector3[size, size];
        Vector3[,] normals = new Vector3[size, size];
        Vector3[,] pus = new Vector3[size, size];
        Vector3[,] pvs = new Vector3[size, size];
        var triangulateGrid = new Grid(resolution + 1, resolution + 1);
        var normalVectorsGrid = new Grid(resolution + 1, resolution + 1);
        // resolution is a number of line, so resolution + 1 is number of points
        for (int i = 0; i < size; i++)
        {
            float u = (float)i / resolution;
            for (int j = 0; j < size; j++)
            {
                float v = (float)j / resolution;
                points[i, j] = EvaluateBezierSurface(grid, u, v);

                
                var du = DuPartialDerivativeBezierPolynomial(grid, u, v);
                var dv = DvPartialDerivativeBezierPolynomial(grid, u, v);

                pus[i, j] = du;
                pvs[i, j] = dv;

                var crossProduct = Vector3.Cross(du, dv);
                var normal = NormalizeVector(crossProduct);

                normals[i, j] = normal;
            }
        }
        var triangleList = new List<Triangle>();

        // number of points - 1 because we will add a two triangles for one point 
        for (int i = 0; i < resolution + 1 - 1; i++)
        {
            for (int j = 0; j < resolution + 1 - 1; j++)
            {
                float u = (float)i / resolution;
                float v = (float)j / resolution;
                float uNext = (float)i / (resolution+1);
                float vNext = (float)j / (resolution+1);

                Vector2 uv_00 = new Vector2(u, v);
                Vector2 uv_10 = new Vector2(uNext, v);
                Vector2 uv_01 = new Vector2(u, vNext); 
                Vector2 uv_11 = new Vector2(uNext, vNext);  

                triangleList.Add(new Triangle(points[i, j], points[i + 1, j], points[i, j + 1], 
                    normals[i, j], normals[i + 1, j], normals[i, j + 1],
                    uv_00, uv_10, uv_01,
                    pus[i, j], pus[i + 1, j], pus[i, j + 1],
                pvs[i, j], pvs[i + 1, j], pvs[i, j + 1]));

                triangleList.Add(new Triangle(points[i + 1, j + 1], points[i + 1, j], points[i, j + 1],
                    normals[i + 1, j + 1], normals[i + 1, j], normals[i, j + 1],
                    uv_11, uv_10, uv_01,
                    pus[i + 1, j + 1], pus[i + 1, j], pus[i, j + 1],
                pvs[i + 1, j + 1], pvs[i + 1, j], pvs[i, j + 1]));
            }
        }
        return triangleList;
    }
    public static List<Vector2> EvaluateFunctionOnTriangle(Triangle triangle)
    {
        var pixelsInTriangle = new List<Vector2>();
        var edges = triangle.SortedEdges();
        var e1 = edges[0];
        var e2 = edges[1];
        var e3 = edges[2];

        var A = edges[0].Item1;
        var B = edges[0].Item2;
        var C = edges[2].Item2;

        float dxdy_AB = 0;
        float Epsilon = float.Epsilon;
        if (Math.Abs(B.Y - A.Y) > Epsilon)
            dxdy_AB = (float)(B.X - A.X) / (B.Y - A.Y);

        float dxdy_AC = 0;
        if (Math.Abs(C.Y - A.Y) > Epsilon)
            dxdy_AC = (float)(C.X - A.X) / (C.Y - A.Y);

        float dxdy_BC = 0;
        if (Math.Abs(C.Y - B.Y) > Epsilon)
            dxdy_BC = (float)(C.X - B.X) / (C.Y - B.Y);

        float x_left = A.X;
        float x_right = A.X;

        float dx_left, dx_right;

        if (dxdy_AB < dxdy_AC)
        {
            dx_left = dxdy_AB;
            dx_right = dxdy_AC;
        }
        else
        {
            dx_left = dxdy_AC;
            dx_right = dxdy_AB;
        }
        int yStart = (int)Math.Ceiling(A.Y);
        int yEnd = (int)Math.Floor(C.Y);
        int yBreak = (int)Math.Ceiling(B.Y); // If there something different then Ceiling, it has artifacts for some reason, I cant fix this

        float y_prestep = (float)yStart - A.Y; // This is magic
        x_left += dx_left * y_prestep;
        x_right += dx_right * y_prestep;

        for (int line = yStart; line < yBreak; line++)
        {
            int col_start = (int)Math.Ceiling(x_left);
            int col_end = (int)Math.Floor(x_right);
            for (int col = col_start; col <= col_end; col++)
            {
                pixelsInTriangle.Add(new Vector2(col, line - 1));
            }
            x_left += dx_left;
            x_right += dx_right;
        }
        float y_delta_B = (float)yBreak - B.Y;
        if (dxdy_AB < dxdy_AC)
        {
            dx_left = dxdy_BC;
            x_left = B.X + dx_left * y_delta_B;
        }
        else
        {
            dx_right = dxdy_BC;
            x_right = B.X + dx_right * y_delta_B;
        }
        for (int line = yBreak; line <= yEnd; line++)
        {
            int col_start = (int)Math.Ceiling(x_left);
            int col_end = (int)Math.Floor(x_right);
            for (int col = col_start; col <= col_end; col++)
            {
                pixelsInTriangle.Add(new Vector2(col, line - 1));
            }
            x_right += dx_right;
            x_left += dx_left;
        }
        return pixelsInTriangle;
    }
    public static Vector3 NormalizeVector(Vector3 v)
    {
        var len = v.Length();
        if (len > 1e-9f)
        {
            return v / len;
        }
        return v;
    }
    public static Vector3 CrossProduct(Vector3 v1, Vector3 v2)
    {
        var x = v1.Y * v2.Z - v1.Z * v2.Y;
        var y = v1.Z * v2.X - v1.X * v2.Z;
        var z = v1.X * v2.Y - v1.Y * v2.X;
        return new Vector3(x, y, z);
    }
    public static Color CalculateShadowLight(Vector2 p, Triangle tri,ControlGrid controlGrid)
    {
        var (l1, l2, l3) = BarycentricCoordinates(p, tri);

  
        var N_geom = l1 * tri.n1 + l2 * tri.n2 + l3 * tri.n3;

        var Pu = l1 * tri.pu1 + l2 * tri.pu2 + l3 * tri.pu3;
        var Pv = l1 * tri.pv1 * l2 * tri.pv2 + l3 * tri.pv3;

        N_geom = NormalizeVector(N_geom);
        var finalNormal = N_geom;
        Pu = NormalizeVector(Pu);
        Pv = NormalizeVector(Pv);

        if(controlGrid.UseNormalMap && controlGrid.NormalNap != null)
        {
            float u = l1 * tri.uv1.X + l2 * tri.uv2.X + l3 * tri.uv3.X;
            float v = l1 * tri.uv2.Y + l2 * tri.uv2.Y + l3 * tri.uv3.Y;
            u = Math.Clamp(u, 0f, 1f);
            v = Math.Clamp(v, 0f, 1f);

            int texX = (int)(u * (controlGrid.NormalNap.Width - 1));
            int texY = (int)(v * (controlGrid.NormalNap.Height - 1));
            Color mapColor = controlGrid.NormalNap.GetPixel(texX, texY);

            float nx = (mapColor.R / 255.0f) * 2.0f - 1.0f;
            float ny = (mapColor.G / 255.0f) * 2.0f - 1.0f;
            ny = -ny;
            float nz = (mapColor.B / 255.0f);

            Vector3 N_texture = new Vector3(nx, ny, nz);
            finalNormal = (Pu * N_texture.X) + (Pu * N_texture.Y) + (N_geom * N_texture);
            finalNormal = NormalizeVector(finalNormal);
        }
        if (finalNormal.Z < 0)
        {
            finalNormal = -finalNormal;
        }

        Color objectColor = controlGrid.MaterialColor;
        if(controlGrid.UseTexture && controlGrid.TextureMap  != null)
        {
            float u = l1 * tri.uv1.X + l2 * tri.uv2.X + l3 * tri.uv3.X;
            float v = l1 * tri.uv1.Y + l2 * tri.uv2.Y + l3 * tri.uv3.Y;

            u = Math.Clamp(u, 0.0f, 1.0f);
            v = Math.Clamp(v, 0.0f, 1.0f);

            int texX = (int)(u * (controlGrid.TextureMap.Width - 1));
            int texY = (int)((1.0f - v) * (controlGrid.TextureMap.Height - 1));

            objectColor = controlGrid.TextureMap.GetPixel(texX, texY);
        }
        var kd = controlGrid.kd;
        var ks = controlGrid.ks;
        //var lo = controlGrid.MaterialColor;
        var lL = controlGrid.lightColor;
        var m = controlGrid.m;


        var A = tri.p1;
        var B = tri.p2;
        var C = tri.p3;

        var z = l1 * A + l2 * B + l3 * C;

        var V = new Vector3(0, 0, 1);
        var lightPos = controlGrid.lightPos;
        var toLight = NormalizeVector(lightPos - new Vector3(p.X, p.Y, z.Z)); //a co jeśłi zamo z??



        var R = NormalizeVector(2 * Vector3.Dot(finalNormal, toLight)*finalNormal - toLight);

        var cosNL = Math.Max(0.0, Vector3.Dot(finalNormal, toLight));
        var cosVR = Math.Max(0.0, Vector3.Dot(V, R));

        Vector3 spotDirection = NormalizeVector(-lightPos);
        Vector3 lightToPixel = -toLight;
        float spotCos = Vector3.Dot(spotDirection, lightToPixel);
        float spotFactor = (float)Math.Pow(Math.Max(0, spotCos), controlGrid.SpotlightExponent);

        var rlL = lL.R / 255.0f;
        var glL = lL.G / 255.0f;
        var blL = lL.B / 255.0f;

        var rlo = objectColor.R / 255.0f;
        var glo = objectColor.G / 255.0f;
        var blo = objectColor.B / 255.0f;

        var r = kd*rlL*rlo*(float)cosNL +  ks*rlL*rlo * (float)Math.Pow(cosVR, m) * spotFactor;
        var g = kd*glL*glo*(float)cosNL +  ks*glL*glo * (float)Math.Pow(cosVR, m) * spotFactor;
        var b = kd*blL*blo*(float)cosNL +  ks*blL*blo * (float)Math.Pow(cosVR, m) * spotFactor;

        return Color.FromArgb(Math.Clamp((int)(r * 255), 0, 255), Math.Clamp((int)(g*255), 0, 255), Math.Clamp((int)(b * 255), 0, 255));
    }
    public static (float  l1, float l2, float l3) BarycentricCoordinates(Vector2 p, Triangle tri)
    {
        var n1 = tri.n1;
        var n2 = tri.n2;
        var n3 = tri.n3;

        var A = tri.p1;
        var B = tri.p2;
        var C = tri.p3;

        var x = p.X;
        var y = p.Y;

        var totalArea = CalculateArea(A, B, C);
        var aPBC = CalculateArea(p, B, C);
        var aPCA = CalculateArea(p, C, A);
        var aPAB = CalculateArea(p, A, B);

        var l1 = aPBC / totalArea;
        var l2 = aPCA / totalArea;
        var l3 = aPAB / totalArea;

        return (l1, l2, l3);
    }
    public static float CalculateArea(Vector3 a, Vector3 b, Vector3 c)
    {
        return (b.X - a.X) * (c.Y - a.Y) - (c.X - a.X) * (b.Y - a.Y);
    }
    public static float CalculateArea(Vector2 a, Vector3 b, Vector3 c)
    {
        return (b.X - a.X) * (c.Y - a.Y) - (c.X - a.X) * (b.Y - a.Y);
    }
}
