using System;
using System.Collections.Generic;
using System.Drawing.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeshFill.Config
{
    public static class Constants
    {
        public const int DefaultTessellation = 10;
        public const int PointRadius = 4;
        public static readonly Color DefaultBackGroundColor = Color.White;
        public static readonly Color DefaultDrawColor = Color.Black;
        public static readonly Pen DefaultPen = new Pen(DefaultDrawColor, 1);
        public static readonly Brush DefaultBrush = Brushes.Black;
        public static readonly Brush ControlPointsColor = Brushes.Red;
        public static readonly Pen ControlBoxPen = new Pen(Brushes.Gray, 1);
        public static readonly Pen LinePen = new Pen(Brushes.Blue);
        public static readonly Pen ControlLinePen = new Pen(Brushes.Black, 1);
        public static readonly Brush SurfaceBrush = new SolidBrush(Color.FromArgb(100, 200, 100, 180));
        public static readonly Color DefaultLightColor = Color.White;
        public static readonly Color DefaultObjectColor = Color.Red;
    }
}
