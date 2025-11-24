using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using MeshFill.Utils;
using MeshFill.Config;
using MeshFill.Models;
using System.Xml.Serialization;


namespace MeshFill.Src;
public interface IMyView
{
    public void Repaint();
}
public class ScenePresenter
{
    private SceneRenderer _sceneRenderer;
    private IMyView _myView;
    private List<Vector3> _bezierControlPoints;
    private ControlGrid _controlGrid;

    private bool BezierControlPolygon = false;
    private bool TriangleWireFrame = false;
    private bool FilledSurface = true;

    private float _animAngle = 0;
    private float _animRadius = 200;
    private bool _animExpanding = true;

    private Vector3 _animatedPointBase;

    public ScenePresenter(IMyView View)
    {
        _myView = View;
        _sceneRenderer = new SceneRenderer();
        _bezierControlPoints = FileHelpers.LoadPointsFromFile();
        _controlGrid = new ControlGrid(_bezierControlPoints, 4, 4, 0, 0, 10, (float)0.5, (float)0.5, 1, new Vector3(0, 0, 1000));

        _animatedPointBase = _controlGrid.ControlPointsGrid.ControlPoints[0];
    }
    public void UpdateLightAnimation()
    {
        const float AngleSpeed = 0.1f;
        const float RadiusSpeed = 0.5f;
        const float MaxRadius = 500.0f;
        const float MinRadius = 200.0f;

        _animRadius += AngleSpeed;

        if (_animExpanding)
        {
            _animRadius += RadiusSpeed;
            if (_animRadius >= MaxRadius)
            {
                _animExpanding = false;
            }
        }
        else
        {
            _animRadius -= RadiusSpeed;
            if(_animRadius <= MinRadius)
            {
                _animExpanding = true;
            }
        }
        float newX = _animRadius * (float)Math.Cos(_animRadius);
        float newY = _animRadius * (float)Math.Sin(_animRadius);

        float currentZ = _controlGrid.lightPos.Z;
        _controlGrid.lightPos = new Vector3(newX, newY, currentZ);

        _animAngle += 0.05f;
        float offset = 350f;
        float pX = _animatedPointBase.X + offset * (float)Math.Cos(_animAngle);
        float pY = _animatedPointBase.Y + offset * (float)Math.Sin(_animAngle);
        float pZ = _animatedPointBase.Z + offset * (float)Math.Cos(_animAngle);

        _controlGrid.ControlPointsGrid.ControlPoints[0] = new Vector3(pX, pY, pZ);
    
    }
    public void DrawScene(Graphics g)
    {
        _controlGrid.CalculateGrid();
        if (FilledSurface)
        {
            //_sceneRenderer.DrawBezierSurface(g, _controlGrid.Triangles);
            _sceneRenderer.DrawTrianglesWithShading(g, _controlGrid);
        }
        if (TriangleWireFrame)
        {
            _sceneRenderer.DrawBezierMesh(g, _controlGrid.Triangles);
        }
        if (BezierControlPolygon)
        {
            _sceneRenderer.DrawControlPoints(g, _controlGrid.Grid.ControlPoints);
            _sceneRenderer.DrawControlLines(g, _controlGrid.GridLines);
        }
        //_sceneRenderer.DrawBezierMeshRandomColor(g, _controlGrid.Triangles);
        //_sceneRenderer.DrawNormalVectors(g, _controlGrid.Triangles);


    }
    public void OnDiffuseScroll(float value)
    {
        _controlGrid.kd = value / 100.0f; 
    }
    public void OnSpecularScroll(float value)
    {
        _controlGrid.ks = value / 100.0f;
    }
    public void OnShininessScroll(int value)
    {
        _controlGrid.m = value;
    }
    public void LightZPosScroll(int value)
    {
        _controlGrid.lightPos.Z = value;
    }
    public void OnAlphaScroll(int value)
    {
        _controlGrid.AlphaAngleDegrees = value; 
    }
    public void OnBetaScroll(int value)
    {
        _controlGrid.BetaAngleDegrees = value;
    }
    public void OnTessellationScroll(int value)
    {
        _controlGrid.TessellationDensity = value;
    }
    public void OnBezierControlPolygon(bool value)
    {
        BezierControlPolygon = value;
    }
    public void OnTriangleWireFrame(bool value)
    {
        TriangleWireFrame = value;
    }
    public void OnFilledSurface(bool value)
    {
        FilledSurface = value;
    }
    public void OnLightColorChange(Color value)
    {
        _controlGrid.lightColor = value;
    }
    public void OnAnimateSpiral(bool value)
    {

    }
    public void OnMaterialColorChange(Color value)
    {
        _controlGrid.MaterialColor = value;
    }
    public void OnSolidColor(bool value)
    {
        _controlGrid.UseTexture = value;
    }
    public void OnTexture(bool value)
    {
        _controlGrid.UseTexture = value;
    }
    public void OnTextureLoad(Bitmap map)
    {
        _controlGrid.TextureMap = map;
        _controlGrid.UseTexture = true;
    }
    public void OnUseNormalMap(bool value)
    {   
        _controlGrid.UseNormalMap = value;
    }
    public void OnLoadNMap(Bitmap bitmap)
    {
        _controlGrid.NormalNap = bitmap;
        _controlGrid.UseNormalMap = true;
    }
    public void OnReflector(float value)
    {
        _controlGrid.SpotlightExponent = value;
    }
}

