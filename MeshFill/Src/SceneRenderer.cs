using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Numerics;
using static MeshFill.Config.Constants;
using MeshFill.Models;
using System.Text.Json.Serialization;
using MeshFill.Utils;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace MeshFill.Src;
public class SceneRenderer
{
    public void DrawControlPoints(Graphics g, List<Vector3> points)
    {
        foreach (var point in points) {
            g.FillEllipse(ControlPointsColor,point.X - PointRadius, point.Y - PointRadius, 2 * PointRadius, 2 * PointRadius);
        }
    }
    public void DrawControlLines(Graphics g, List<Line> lines)
    {
        foreach (var line in lines)
        {
            g.DrawLine(ControlLinePen, new PointF(line.p1.X, line.p1.Y), new PointF(line.p2.X, line.p2.Y));
        }

    }
    public void DrawBezierSurface(Graphics g, List<Triangle> triangles)
    {
        foreach (var triangle in triangles)
        {
            var p1 = triangle.p1;
            var p2 = triangle.p2;
            var p3 = triangle.p3;
            var tri = new PointF[] {new PointF(p1.X, p1.Y), new PointF(p2.X, p2.Y) , new PointF(p3.X, p3.Y) };
            g.FillPolygon(SurfaceBrush, tri);
        }
    }
    public void DrawBezierMesh(Graphics g, List<Triangle> triangles)
    {
        foreach (var triangle in triangles)
        {
            var p1 = triangle.p1;
            var p2 = triangle.p2;
            var p3 = triangle.p3;
            var tri = new PointF[] {new PointF(p1.X, p1.Y), new PointF(p2.X, p2.Y) , new PointF(p3.X, p3.Y), new PointF(p1.X, p1.Y) };
            g.DrawLines(LinePen, tri);
        }
    }
    public void DrawBezierMeshRandomColor(Graphics g, List<Triangle> triangles)
    {
        var rand = new Random(); 
        foreach (var triangle in triangles.OrderBy(tri => tri.p1.Z).ToList())
        {
            var randBrush = new SolidBrush(Color.FromArgb(100, rand.Next(255), rand.Next(255), rand.Next(255)));
            var pixels = Functions.EvaluateFunctionOnTriangle(triangle);
            foreach(var p in pixels)
            {
                //EvaluatePixelPaintColor(g, randBrush, p);
            }
        }
    }
    public void DrawNormalVectors(Graphics g, List<Triangle> triangles)
    {
        foreach (var triangle in triangles.OrderBy(tri => tri.p1.Z).ToList())
        {
            var p1 = new PointF(triangle.p1.X, triangle.p1.Y);
            var p2 = new PointF(triangle.p1.X + triangle.n1.X * 100, triangle.p1.Y + triangle.n1.Y * 100);
            g.DrawLine(new Pen(Color.Black), p1, p2);
        }
    }
    public void DrawTrianglesWithShading(Graphics g, ControlGrid controlGrid)
    {
        int width = (int)g.VisibleClipBounds.Width;
        int height = (int)g.VisibleClipBounds.Height;

        if (width <= 0 || height <= 0) return;

        int halfWidth = width / 2;
        int halfHeight = height / 2;

        float[,] zBuffer = new float[width, height];
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                zBuffer[i, j] = float.MinValue;
            }
        }

        var triangles = controlGrid.Triangles;
        foreach (var triangle in triangles)
        {
            var pixels = Functions.EvaluateFunctionOnTriangle(triangle);
            for (int i = 0; i < pixels.Count; i++)
            {
                var p = pixels[i];

                int buffX = (int)p.X + halfWidth;
                int buffY = (int)p.Y + halfHeight;

                if (buffX >= 0 && buffX < width && buffY >= 0 && buffY < height)
                {
                    var (l1, l2, l3) = Functions.BarycentricCoordinates(p, triangle);
                    float z = l1 * triangle.p1.Z + l2 * triangle.p2.Z + l3 * triangle.p3.Z;

                    if (z > zBuffer[buffX, buffY])
                    {
                        zBuffer[buffX, buffY] = z;
                        var color = Functions.CalculateShadowLight(p, triangle, controlGrid);
                        EvaluatePixelPaintColor(g, new SolidBrush(color), p);
                    }
                }
            }
        }
    }
    private void EvaluatePixelPaintColor(Graphics g, Brush brush, Vector2 pix)
    {
        g.FillRectangle(brush, pix.X, pix.Y, 1, 1);
    }
    //public void DrawTrianglesWithShading(Graphics g, ControlGrid controlGrid)
    //{
    //    int width = (int)g.VisibleClipBounds.Width;
    //    int height = (int)g.VisibleClipBounds.Height;

    //    if (width == 0 || height == 0) return;

    //    int halfWidth = width / 2;
    //    int halfHeight = height / 2;

    //    using (var bmp = new Bitmap(width, height))
    //    {
    //        var bmpData = bmp.LockBits(
    //            new Rectangle(0, 0, width, height),
    //            ImageLockMode.WriteOnly,
    //            PixelFormat.Format32bppArgb);

    //        int bytes = Math.Abs(bmpData.Stride) * height;
    //        byte[] rgbValues = new byte[bytes];
    //        int stride = bmpData.Stride;

    //        var triangles = controlGrid.Triangles
    //            .OrderBy(tri => Math.Min(tri.p1.Z, Math.Min(tri.p2.Z, tri.p3.Z)))
    //            .ToList();

    //        foreach (var triangle in triangles)
    //        {
    //            var pixels = Functions.EvaluateFunctionOnTriangle(triangle);
    //            for (int i = 0; i < pixels.Count; i++)
    //            {
    //                var p = pixels[i];

    //                int screenX = (int)(p.X + halfWidth);
    //                int screenY = (int)(halfHeight - p.Y);

    //                if (screenX >= 0 && screenX < width && screenY >= 0 && screenY < height)
    //                {
    //                    var color = Functions.CalculateShadowLight(p, triangle, controlGrid);

    //                    int index = (screenY * stride) + (screenX * 4);

    //                    rgbValues[index] = color.B;
    //                    rgbValues[index + 1] = color.G;
    //                    rgbValues[index + 2] = color.R;
    //                    rgbValues[index + 3] = color.A;
    //                }
    //            }
    //        }

    //        Marshal.Copy(rgbValues, 0, bmpData.Scan0, bytes);
    //        bmp.UnlockBits(bmpData);

    //        g.DrawImage(bmp, 0, 0);
    //    }
//}
}
