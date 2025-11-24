using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Numerics;
using System.ComponentModel.DataAnnotations;

namespace MeshFill.Models;

public class Line
{
    public Vector3 p1;
    public Vector3 p2;
    public Line(Vector3 p1, Vector3 p2)
    {
        this.p1 = p1;
        this.p2 = p2;

    }
    public double Length()
    {
        var x = p2.X - p1.X;
        var y = p2.Y - p1.Y;
        return Math.Sqrt(x * x + y * y);
    }
}

