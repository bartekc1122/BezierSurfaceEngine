using MeshFill.Config;
using MeshFill.Models;
using MeshFill.Src;
using System.Numerics;
using static MeshFill.Utils.FileHelpers;

namespace MeshFill;

public partial class Form1 : Form, IMyView
{
    private ScenePresenter _presenter;

    public Form1()
    {
        InitializeComponent();
        _presenter = new ScenePresenter(this);
        buttonMaterialColor.BackColor = Constants.DefaultObjectColor;
        buttonLC.BackColor = Constants.DefaultLightColor;

        Invalidate();
    }
    public void Repaint()
    {
        Invalidate();
    }

    private void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
    {
    }

    private void textBox1_TextChanged(object sender, EventArgs e)
    {

    }

    private void flowLayoutPanelRotation_Paint(object sender, PaintEventArgs e)
    {

    }

    private void Canvas_Paint(object sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.TranslateTransform(Canvas.Width / 2, Canvas.Height / 2);
        g.ScaleTransform(1, -1);
        _presenter.DrawScene(g);
    }

    private void trackBarAlpha_Scroll(object sender, EventArgs e)
    {
        var trackBarAlpha = (TrackBar)sender;
        _presenter.OnAlphaScroll(trackBarAlpha.Value);
        Canvas.Invalidate();
    }

    private void trackBarBeta_Scroll(object sender, EventArgs e)
    {
        var trackBarBeta = (TrackBar)sender;
        _presenter.OnBetaScroll(trackBarBeta.Value);
        Canvas.Invalidate();
    }

    private void textBoxAlpha_TextChanged(object sender, EventArgs e)
    {

    }

    private void trackBarTessellationDensity_Scroll(object sender, EventArgs e)
    {
        var trackBarBeta = (TrackBar)sender;
        _presenter.OnTessellationScroll(trackBarBeta.Value);
        Canvas.Invalidate();
    }

    private void checkedListBoxDisplayOptions_SelectedIndexChanged(object sender, EventArgs e)
    {
    }

    private void checkBoxBezierControlPolygon_CheckedChanged(object sender, EventArgs e)
    {
        _presenter.OnBezierControlPolygon(checkBoxBezierControlPolygon.Checked);
        Canvas.Invalidate();
    }

    private void checkBoxTriangleWireframe_CheckedChanged(object sender, EventArgs e)
    {
        _presenter.OnTriangleWireFrame(checkBoxTriangleWireframe.Checked);
        Canvas.Invalidate();
    }

    private void checkBoxFilledSurface_CheckedChanged(object sender, EventArgs e)
    {
        _presenter.OnFilledSurface(checkBoxFilledSurface.Checked);
        Canvas.Invalidate();
    }

    private void buttonLC_Click(object sender, EventArgs e)
    {
        ColorDialog colorDialog = new ColorDialog();
        colorDialog.Color = Constants.DefaultLightColor;
        if (colorDialog.ShowDialog() == DialogResult.OK)
        {
            _presenter.OnLightColorChange(colorDialog.Color);
            buttonLC.BackColor = colorDialog.Color;
            Canvas.Invalidate();
        }
    }

    private void checkBoxAS_CheckedChanged(object sender, EventArgs e)
    {
        bool isAnimating = ((CheckBox)sender).Checked;
        _presenter.OnAnimateSpiral(isAnimating);
        if (isAnimating)
        {
            timerAnimation.Start();
        }
        else
        {
            timerAnimation.Stop();
        }
    }

    private void trackBarDiffuse_Scroll(object sender, EventArgs e)
    {
        var scroll = (TrackBar)sender;
        _presenter.OnDiffuseScroll(scroll.Value);
        Canvas.Invalidate();
    }

    private void textBoxDiffuse_TextChanged(object sender, EventArgs e)
    {

    }

    private void trackBarSpecular_Scroll(object sender, EventArgs e)
    {

        var scroll = (TrackBar)sender;
        _presenter.OnSpecularScroll(scroll.Value);
        Canvas.Invalidate();
    }

    private void trackBarShininess_Scroll(object sender, EventArgs e)
    {

        var scroll = (TrackBar)sender;
        _presenter.OnShininessScroll(scroll.Value);
        Canvas.Invalidate();
    }

    private void textBoxZpoz_TextChanged(object sender, EventArgs e)
    {
    }

    private void trackBarZPos_Scroll(object sender, EventArgs e)
    {
        var scroll = (TrackBar)sender;
        _presenter.LightZPosScroll(scroll.Value);
        Canvas.Invalidate();

    }

    private void buttonMaterialColor_Click(object sender, EventArgs e)
    {
        ColorDialog colorDialog = new ColorDialog();
        colorDialog.Color = Constants.DefaultLightColor;
        if (colorDialog.ShowDialog() == DialogResult.OK)
        {
            _presenter.OnMaterialColorChange(colorDialog.Color);
            buttonMaterialColor.BackColor = colorDialog.Color;
            Canvas.Invalidate();
        }
    }

    private void timer1_Tick(object sender, EventArgs e)
    {
        _presenter.UpdateLightAnimation();
        Canvas.Invalidate();
    }

    private void buttonTexture_Click(object sender, EventArgs e)
    {
        using (OpenFileDialog openFileDialog = new OpenFileDialog())
        {
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var loadedBitmap = new Bitmap(openFileDialog.FileName);
                    _presenter.OnTextureLoad(loadedBitmap);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Faild loading file: " + ex.Message);
                }
                radioButtonSolidColor.Checked = false;
                radioButtonTexture.Checked = true;
                Canvas.Invalidate();
            }
        }
    }

    private void radioButtonSolidColor_CheckedChanged(object sender, EventArgs e)
    {
        if (radioButtonSolidColor.Checked)
        {
            _presenter.OnTexture(false);
            Canvas.Invalidate();
        }
    }

    private void radioButtonTexture_CheckedChanged(object sender, EventArgs e)
    {
        if (radioButtonTexture.Checked)
        {
            _presenter.OnTexture(true);
            Canvas.Invalidate();
        }
    }

    private void buttonNMap_Click(object sender, EventArgs e)
    {
        using (OpenFileDialog openFileDialog = new OpenFileDialog())
        {
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    _presenter.OnLoadNMap(new Bitmap(openFileDialog.FileName));
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading Normal Map: " + ex.Message);
                }
                checkBoxNormalMap.Checked = true;
                Canvas.Invalidate();

            }
        }
    }

    private void checkBoxNormalMap_CheckedChanged(object sender, EventArgs e)
    {
        _presenter.OnUseNormalMap(checkBoxNormalMap.Checked);
        Canvas.Invalidate();
    }

    private void trackBar1_Scroll(object sender, EventArgs e)
    {
        var scroll = (TrackBar)sender;
        _presenter.OnReflector(scroll.Value);
        Canvas.Invalidate();
    }
}

