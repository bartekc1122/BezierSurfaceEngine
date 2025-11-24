namespace MeshFill
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            splitContainer1 = new SplitContainer();
            Canvas = new PictureBox();
            tabControl = new TabControl();
            tabPageSceneGeometry = new TabPage();
            tableLayoutPanelSGGroups = new TableLayoutPanel();
            groupBoxRotation = new GroupBox();
            flowLayoutPanelRotation = new FlowLayoutPanel();
            textBoxAlpha = new TextBox();
            trackBarAlpha = new TrackBar();
            textBoxBeta = new TextBox();
            trackBarBeta = new TrackBar();
            groupBoxSurfaceProperties = new GroupBox();
            flowLayoutPanelSP = new FlowLayoutPanel();
            textBoxTessellationDensity = new TextBox();
            trackBarTessellationDensity = new TrackBar();
            groupBoxDO = new GroupBox();
            flowLayoutPanelDO = new FlowLayoutPanel();
            checkBoxBezierControlPolygon = new CheckBox();
            checkBoxTriangleWireframe = new CheckBox();
            checkBoxFilledSurface = new CheckBox();
            tabPage2 = new TabPage();
            tableLayoutPanel1 = new TableLayoutPanel();
            groupBoxLS = new GroupBox();
            flowLayoutPanel1 = new FlowLayoutPanel();
            textBoxZpoz = new TextBox();
            trackBarZPos = new TrackBar();
            buttonLC = new Button();
            checkBoxAS = new CheckBox();
            groupBoxCoeff = new GroupBox();
            flowLayoutPanel2 = new FlowLayoutPanel();
            textBoxDiffuse = new TextBox();
            trackBarDiffuse = new TrackBar();
            textBoxSpecular = new TextBox();
            trackBarSpecular = new TrackBar();
            textBoxShininess = new TextBox();
            trackBarShininess = new TrackBar();
            groupBoxOM = new GroupBox();
            buttonTexture = new Button();
            buttonMaterialColor = new Button();
            radioButtonTexture = new RadioButton();
            radioButtonSolidColor = new RadioButton();
            groupBoxNM = new GroupBox();
            label1 = new Label();
            trackBar1 = new TrackBar();
            buttonNMap = new Button();
            checkBoxNormalMap = new CheckBox();
            colorDialog1 = new ColorDialog();
            timerAnimation = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Canvas).BeginInit();
            tabControl.SuspendLayout();
            tabPageSceneGeometry.SuspendLayout();
            tableLayoutPanelSGGroups.SuspendLayout();
            groupBoxRotation.SuspendLayout();
            flowLayoutPanelRotation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trackBarAlpha).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackBarBeta).BeginInit();
            groupBoxSurfaceProperties.SuspendLayout();
            flowLayoutPanelSP.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trackBarTessellationDensity).BeginInit();
            groupBoxDO.SuspendLayout();
            flowLayoutPanelDO.SuspendLayout();
            tabPage2.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            groupBoxLS.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trackBarZPos).BeginInit();
            groupBoxCoeff.SuspendLayout();
            flowLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trackBarDiffuse).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackBarSpecular).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackBarShininess).BeginInit();
            groupBoxOM.SuspendLayout();
            groupBoxNM.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trackBar1).BeginInit();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Margin = new Padding(3, 4, 3, 4);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(Canvas);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(tabControl);
            splitContainer1.Size = new Size(1464, 963);
            splitContainer1.SplitterDistance = 1076;
            splitContainer1.SplitterWidth = 5;
            splitContainer1.TabIndex = 0;
            // 
            // Canvas
            // 
            Canvas.Dock = DockStyle.Fill;
            Canvas.Location = new Point(0, 0);
            Canvas.Margin = new Padding(3, 4, 3, 4);
            Canvas.Name = "Canvas";
            Canvas.Size = new Size(1076, 963);
            Canvas.TabIndex = 0;
            Canvas.TabStop = false;
            Canvas.Paint += Canvas_Paint;
            // 
            // tabControl
            // 
            tabControl.Controls.Add(tabPageSceneGeometry);
            tabControl.Controls.Add(tabPage2);
            tabControl.Dock = DockStyle.Fill;
            tabControl.Location = new Point(0, 0);
            tabControl.Margin = new Padding(3, 4, 3, 4);
            tabControl.Name = "tabControl";
            tabControl.SelectedIndex = 0;
            tabControl.Size = new Size(383, 963);
            tabControl.TabIndex = 0;
            // 
            // tabPageSceneGeometry
            // 
            tabPageSceneGeometry.Controls.Add(tableLayoutPanelSGGroups);
            tabPageSceneGeometry.Location = new Point(4, 29);
            tabPageSceneGeometry.Margin = new Padding(3, 4, 3, 4);
            tabPageSceneGeometry.Name = "tabPageSceneGeometry";
            tabPageSceneGeometry.Padding = new Padding(3, 4, 3, 4);
            tabPageSceneGeometry.Size = new Size(375, 930);
            tabPageSceneGeometry.TabIndex = 0;
            tabPageSceneGeometry.Text = "Scene & Geometry";
            tabPageSceneGeometry.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanelSGGroups
            // 
            tableLayoutPanelSGGroups.ColumnCount = 1;
            tableLayoutPanelSGGroups.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanelSGGroups.Controls.Add(groupBoxRotation, 0, 0);
            tableLayoutPanelSGGroups.Controls.Add(groupBoxSurfaceProperties, 0, 1);
            tableLayoutPanelSGGroups.Controls.Add(groupBoxDO, 0, 2);
            tableLayoutPanelSGGroups.Dock = DockStyle.Fill;
            tableLayoutPanelSGGroups.Location = new Point(3, 4);
            tableLayoutPanelSGGroups.Margin = new Padding(3, 4, 3, 4);
            tableLayoutPanelSGGroups.Name = "tableLayoutPanelSGGroups";
            tableLayoutPanelSGGroups.RowCount = 3;
            tableLayoutPanelSGGroups.RowStyles.Add(new RowStyle(SizeType.Absolute, 311F));
            tableLayoutPanelSGGroups.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanelSGGroups.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanelSGGroups.Size = new Size(369, 922);
            tableLayoutPanelSGGroups.TabIndex = 0;
            // 
            // groupBoxRotation
            // 
            groupBoxRotation.Controls.Add(flowLayoutPanelRotation);
            groupBoxRotation.Dock = DockStyle.Fill;
            groupBoxRotation.Location = new Point(3, 4);
            groupBoxRotation.Margin = new Padding(3, 4, 3, 4);
            groupBoxRotation.Name = "groupBoxRotation";
            groupBoxRotation.Padding = new Padding(3, 4, 3, 4);
            groupBoxRotation.Size = new Size(363, 303);
            groupBoxRotation.TabIndex = 0;
            groupBoxRotation.TabStop = false;
            groupBoxRotation.Text = "Rotation";
            // 
            // flowLayoutPanelRotation
            // 
            flowLayoutPanelRotation.Controls.Add(textBoxAlpha);
            flowLayoutPanelRotation.Controls.Add(trackBarAlpha);
            flowLayoutPanelRotation.Controls.Add(textBoxBeta);
            flowLayoutPanelRotation.Controls.Add(trackBarBeta);
            flowLayoutPanelRotation.Dock = DockStyle.Fill;
            flowLayoutPanelRotation.Location = new Point(3, 24);
            flowLayoutPanelRotation.Margin = new Padding(3, 4, 3, 4);
            flowLayoutPanelRotation.Name = "flowLayoutPanelRotation";
            flowLayoutPanelRotation.Size = new Size(357, 275);
            flowLayoutPanelRotation.TabIndex = 0;
            flowLayoutPanelRotation.Paint += flowLayoutPanelRotation_Paint;
            // 
            // textBoxAlpha
            // 
            textBoxAlpha.Location = new Point(3, 4);
            textBoxAlpha.Margin = new Padding(3, 4, 3, 4);
            textBoxAlpha.Name = "textBoxAlpha";
            textBoxAlpha.ReadOnly = true;
            textBoxAlpha.Size = new Size(346, 27);
            textBoxAlpha.TabIndex = 0;
            textBoxAlpha.Text = "Alpha Angle (Z-Axis)";
            textBoxAlpha.TextAlign = HorizontalAlignment.Center;
            textBoxAlpha.TextChanged += textBoxAlpha_TextChanged;
            // 
            // trackBarAlpha
            // 
            trackBarAlpha.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            trackBarAlpha.Location = new Point(3, 39);
            trackBarAlpha.Margin = new Padding(3, 4, 3, 4);
            trackBarAlpha.Maximum = 90;
            trackBarAlpha.Minimum = -90;
            trackBarAlpha.Name = "trackBarAlpha";
            trackBarAlpha.Size = new Size(346, 56);
            trackBarAlpha.TabIndex = 1;
            trackBarAlpha.Scroll += trackBarAlpha_Scroll;
            // 
            // textBoxBeta
            // 
            textBoxBeta.Location = new Point(3, 103);
            textBoxBeta.Margin = new Padding(3, 4, 3, 4);
            textBoxBeta.Name = "textBoxBeta";
            textBoxBeta.ReadOnly = true;
            textBoxBeta.Size = new Size(346, 27);
            textBoxBeta.TabIndex = 2;
            textBoxBeta.Text = "Beta Angle (X-Axis)";
            textBoxBeta.TextAlign = HorizontalAlignment.Center;
            // 
            // trackBarBeta
            // 
            trackBarBeta.Location = new Point(3, 138);
            trackBarBeta.Margin = new Padding(3, 4, 3, 4);
            trackBarBeta.Maximum = 90;
            trackBarBeta.Minimum = -90;
            trackBarBeta.Name = "trackBarBeta";
            trackBarBeta.Size = new Size(346, 56);
            trackBarBeta.TabIndex = 3;
            trackBarBeta.Scroll += trackBarBeta_Scroll;
            // 
            // groupBoxSurfaceProperties
            // 
            groupBoxSurfaceProperties.Controls.Add(flowLayoutPanelSP);
            groupBoxSurfaceProperties.Dock = DockStyle.Fill;
            groupBoxSurfaceProperties.Location = new Point(3, 315);
            groupBoxSurfaceProperties.Margin = new Padding(3, 4, 3, 4);
            groupBoxSurfaceProperties.Name = "groupBoxSurfaceProperties";
            groupBoxSurfaceProperties.Padding = new Padding(3, 4, 3, 4);
            groupBoxSurfaceProperties.Size = new Size(363, 297);
            groupBoxSurfaceProperties.TabIndex = 1;
            groupBoxSurfaceProperties.TabStop = false;
            groupBoxSurfaceProperties.Text = "Surface Properties";
            // 
            // flowLayoutPanelSP
            // 
            flowLayoutPanelSP.Controls.Add(textBoxTessellationDensity);
            flowLayoutPanelSP.Controls.Add(trackBarTessellationDensity);
            flowLayoutPanelSP.Dock = DockStyle.Fill;
            flowLayoutPanelSP.Location = new Point(3, 24);
            flowLayoutPanelSP.Margin = new Padding(3, 4, 3, 4);
            flowLayoutPanelSP.Name = "flowLayoutPanelSP";
            flowLayoutPanelSP.Size = new Size(357, 269);
            flowLayoutPanelSP.TabIndex = 0;
            // 
            // textBoxTessellationDensity
            // 
            textBoxTessellationDensity.Location = new Point(3, 4);
            textBoxTessellationDensity.Margin = new Padding(3, 4, 3, 4);
            textBoxTessellationDensity.Name = "textBoxTessellationDensity";
            textBoxTessellationDensity.ReadOnly = true;
            textBoxTessellationDensity.Size = new Size(346, 27);
            textBoxTessellationDensity.TabIndex = 2;
            textBoxTessellationDensity.Text = "Tessellation Density";
            textBoxTessellationDensity.TextAlign = HorizontalAlignment.Center;
            textBoxTessellationDensity.TextChanged += textBox1_TextChanged;
            // 
            // trackBarTessellationDensity
            // 
            trackBarTessellationDensity.Location = new Point(3, 39);
            trackBarTessellationDensity.Margin = new Padding(3, 4, 3, 4);
            trackBarTessellationDensity.Maximum = 100;
            trackBarTessellationDensity.Minimum = 2;
            trackBarTessellationDensity.Name = "trackBarTessellationDensity";
            trackBarTessellationDensity.Size = new Size(346, 56);
            trackBarTessellationDensity.TabIndex = 1;
            trackBarTessellationDensity.Value = 5;
            trackBarTessellationDensity.Scroll += trackBarTessellationDensity_Scroll;
            // 
            // groupBoxDO
            // 
            groupBoxDO.Controls.Add(flowLayoutPanelDO);
            groupBoxDO.Dock = DockStyle.Fill;
            groupBoxDO.Location = new Point(3, 620);
            groupBoxDO.Margin = new Padding(3, 4, 3, 4);
            groupBoxDO.Name = "groupBoxDO";
            groupBoxDO.Padding = new Padding(3, 4, 3, 4);
            groupBoxDO.Size = new Size(363, 298);
            groupBoxDO.TabIndex = 2;
            groupBoxDO.TabStop = false;
            groupBoxDO.Text = "Display Options";
            // 
            // flowLayoutPanelDO
            // 
            flowLayoutPanelDO.Controls.Add(checkBoxBezierControlPolygon);
            flowLayoutPanelDO.Controls.Add(checkBoxTriangleWireframe);
            flowLayoutPanelDO.Controls.Add(checkBoxFilledSurface);
            flowLayoutPanelDO.Dock = DockStyle.Fill;
            flowLayoutPanelDO.Location = new Point(3, 24);
            flowLayoutPanelDO.Margin = new Padding(3, 4, 3, 4);
            flowLayoutPanelDO.Name = "flowLayoutPanelDO";
            flowLayoutPanelDO.Size = new Size(357, 270);
            flowLayoutPanelDO.TabIndex = 1;
            // 
            // checkBoxBezierControlPolygon
            // 
            checkBoxBezierControlPolygon.AutoSize = true;
            checkBoxBezierControlPolygon.Dock = DockStyle.Fill;
            checkBoxBezierControlPolygon.Location = new Point(3, 4);
            checkBoxBezierControlPolygon.Margin = new Padding(3, 4, 3, 4);
            checkBoxBezierControlPolygon.Name = "checkBoxBezierControlPolygon";
            checkBoxBezierControlPolygon.Size = new Size(222, 24);
            checkBoxBezierControlPolygon.TabIndex = 1;
            checkBoxBezierControlPolygon.Text = "Show Bezier Control Polygon";
            checkBoxBezierControlPolygon.UseVisualStyleBackColor = true;
            checkBoxBezierControlPolygon.CheckedChanged += checkBoxBezierControlPolygon_CheckedChanged;
            // 
            // checkBoxTriangleWireframe
            // 
            checkBoxTriangleWireframe.AutoSize = true;
            checkBoxTriangleWireframe.Location = new Point(3, 36);
            checkBoxTriangleWireframe.Margin = new Padding(3, 4, 3, 4);
            checkBoxTriangleWireframe.Name = "checkBoxTriangleWireframe";
            checkBoxTriangleWireframe.Size = new Size(210, 24);
            checkBoxTriangleWireframe.TabIndex = 2;
            checkBoxTriangleWireframe.Text = "Show Triangle Wireframe   ";
            checkBoxTriangleWireframe.UseVisualStyleBackColor = true;
            checkBoxTriangleWireframe.CheckedChanged += checkBoxTriangleWireframe_CheckedChanged;
            // 
            // checkBoxFilledSurface
            // 
            checkBoxFilledSurface.AutoSize = true;
            checkBoxFilledSurface.Checked = true;
            checkBoxFilledSurface.CheckState = CheckState.Checked;
            checkBoxFilledSurface.Location = new Point(3, 68);
            checkBoxFilledSurface.Margin = new Padding(3, 4, 3, 4);
            checkBoxFilledSurface.Name = "checkBoxFilledSurface";
            checkBoxFilledSurface.Size = new Size(172, 24);
            checkBoxFilledSurface.TabIndex = 3;
            checkBoxFilledSurface.Text = "Show Filled Surface   ";
            checkBoxFilledSurface.UseVisualStyleBackColor = true;
            checkBoxFilledSurface.CheckedChanged += checkBoxFilledSurface_CheckedChanged;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(tableLayoutPanel1);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Margin = new Padding(3, 4, 3, 4);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3, 4, 3, 4);
            tabPage2.Size = new Size(375, 930);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Shading & Lighting";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(groupBoxLS, 0, 0);
            tableLayoutPanel1.Controls.Add(groupBoxCoeff, 0, 1);
            tableLayoutPanel1.Controls.Add(groupBoxOM, 0, 2);
            tableLayoutPanel1.Controls.Add(groupBoxNM, 0, 3);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(3, 4);
            tableLayoutPanel1.Margin = new Padding(3, 4, 3, 4);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 4;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.Size = new Size(369, 922);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // groupBoxLS
            // 
            groupBoxLS.Controls.Add(flowLayoutPanel1);
            groupBoxLS.Dock = DockStyle.Fill;
            groupBoxLS.Location = new Point(3, 4);
            groupBoxLS.Margin = new Padding(3, 4, 3, 4);
            groupBoxLS.Name = "groupBoxLS";
            groupBoxLS.Padding = new Padding(3, 4, 3, 4);
            groupBoxLS.Size = new Size(363, 222);
            groupBoxLS.TabIndex = 0;
            groupBoxLS.TabStop = false;
            groupBoxLS.Text = "Light Source";
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(textBoxZpoz);
            flowLayoutPanel1.Controls.Add(trackBarZPos);
            flowLayoutPanel1.Controls.Add(buttonLC);
            flowLayoutPanel1.Controls.Add(checkBoxAS);
            flowLayoutPanel1.Dock = DockStyle.Fill;
            flowLayoutPanel1.Location = new Point(3, 24);
            flowLayoutPanel1.Margin = new Padding(3, 4, 3, 4);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(357, 194);
            flowLayoutPanel1.TabIndex = 4;
            // 
            // textBoxZpoz
            // 
            textBoxZpoz.Location = new Point(3, 4);
            textBoxZpoz.Margin = new Padding(3, 4, 3, 4);
            textBoxZpoz.Name = "textBoxZpoz";
            textBoxZpoz.Size = new Size(349, 27);
            textBoxZpoz.TabIndex = 3;
            textBoxZpoz.Text = "Light Z Position";
            textBoxZpoz.TextAlign = HorizontalAlignment.Center;
            textBoxZpoz.TextChanged += textBoxZpoz_TextChanged;
            // 
            // trackBarZPos
            // 
            trackBarZPos.Location = new Point(3, 39);
            trackBarZPos.Margin = new Padding(3, 4, 3, 4);
            trackBarZPos.Maximum = 1000;
            trackBarZPos.Minimum = 5;
            trackBarZPos.Name = "trackBarZPos";
            trackBarZPos.Size = new Size(350, 56);
            trackBarZPos.TabIndex = 1;
            trackBarZPos.Value = 100;
            trackBarZPos.Scroll += trackBarZPos_Scroll;
            // 
            // buttonLC
            // 
            buttonLC.Location = new Point(3, 103);
            buttonLC.Margin = new Padding(3, 4, 3, 4);
            buttonLC.Name = "buttonLC";
            buttonLC.Size = new Size(346, 31);
            buttonLC.TabIndex = 0;
            buttonLC.Text = "LightColor";
            buttonLC.UseVisualStyleBackColor = true;
            buttonLC.Click += buttonLC_Click;
            // 
            // checkBoxAS
            // 
            checkBoxAS.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            checkBoxAS.AutoSize = true;
            checkBoxAS.Location = new Point(3, 142);
            checkBoxAS.Margin = new Padding(3, 4, 3, 4);
            checkBoxAS.Name = "checkBoxAS";
            checkBoxAS.Size = new Size(211, 24);
            checkBoxAS.TabIndex = 2;
            checkBoxAS.Text = "Animate Spiral and Surface";
            checkBoxAS.UseVisualStyleBackColor = true;
            checkBoxAS.CheckedChanged += checkBoxAS_CheckedChanged;
            // 
            // groupBoxCoeff
            // 
            groupBoxCoeff.Controls.Add(flowLayoutPanel2);
            groupBoxCoeff.Dock = DockStyle.Fill;
            groupBoxCoeff.Location = new Point(3, 234);
            groupBoxCoeff.Margin = new Padding(3, 4, 3, 4);
            groupBoxCoeff.Name = "groupBoxCoeff";
            groupBoxCoeff.Padding = new Padding(3, 4, 3, 4);
            groupBoxCoeff.Size = new Size(363, 222);
            groupBoxCoeff.TabIndex = 1;
            groupBoxCoeff.TabStop = false;
            groupBoxCoeff.Text = "Coefficients";
            // 
            // flowLayoutPanel2
            // 
            flowLayoutPanel2.Controls.Add(textBoxDiffuse);
            flowLayoutPanel2.Controls.Add(trackBarDiffuse);
            flowLayoutPanel2.Controls.Add(textBoxSpecular);
            flowLayoutPanel2.Controls.Add(trackBarSpecular);
            flowLayoutPanel2.Controls.Add(textBoxShininess);
            flowLayoutPanel2.Controls.Add(trackBarShininess);
            flowLayoutPanel2.Dock = DockStyle.Fill;
            flowLayoutPanel2.Location = new Point(3, 24);
            flowLayoutPanel2.Margin = new Padding(3, 4, 3, 4);
            flowLayoutPanel2.Name = "flowLayoutPanel2";
            flowLayoutPanel2.Size = new Size(357, 194);
            flowLayoutPanel2.TabIndex = 0;
            // 
            // textBoxDiffuse
            // 
            textBoxDiffuse.Location = new Point(3, 4);
            textBoxDiffuse.Margin = new Padding(3, 4, 3, 4);
            textBoxDiffuse.Name = "textBoxDiffuse";
            textBoxDiffuse.Size = new Size(114, 27);
            textBoxDiffuse.TabIndex = 0;
            textBoxDiffuse.Text = "Diffuse (kd)";
            textBoxDiffuse.TextAlign = HorizontalAlignment.Center;
            textBoxDiffuse.TextChanged += textBoxDiffuse_TextChanged;
            // 
            // trackBarDiffuse
            // 
            trackBarDiffuse.Location = new Point(123, 4);
            trackBarDiffuse.Margin = new Padding(3, 4, 3, 4);
            trackBarDiffuse.Maximum = 100;
            trackBarDiffuse.Name = "trackBarDiffuse";
            trackBarDiffuse.Size = new Size(225, 56);
            trackBarDiffuse.TabIndex = 5;
            trackBarDiffuse.Value = 50;
            trackBarDiffuse.Scroll += trackBarDiffuse_Scroll;
            // 
            // textBoxSpecular
            // 
            textBoxSpecular.Location = new Point(3, 68);
            textBoxSpecular.Margin = new Padding(3, 4, 3, 4);
            textBoxSpecular.Name = "textBoxSpecular";
            textBoxSpecular.Size = new Size(114, 27);
            textBoxSpecular.TabIndex = 2;
            textBoxSpecular.Text = "Specular (ks)";
            textBoxSpecular.TextAlign = HorizontalAlignment.Center;
            // 
            // trackBarSpecular
            // 
            trackBarSpecular.Location = new Point(123, 68);
            trackBarSpecular.Margin = new Padding(3, 4, 3, 4);
            trackBarSpecular.Maximum = 100;
            trackBarSpecular.Name = "trackBarSpecular";
            trackBarSpecular.Size = new Size(225, 56);
            trackBarSpecular.TabIndex = 3;
            trackBarSpecular.Value = 50;
            trackBarSpecular.Scroll += trackBarSpecular_Scroll;
            // 
            // textBoxShininess
            // 
            textBoxShininess.Location = new Point(3, 132);
            textBoxShininess.Margin = new Padding(3, 4, 3, 4);
            textBoxShininess.Name = "textBoxShininess";
            textBoxShininess.Size = new Size(114, 27);
            textBoxShininess.TabIndex = 1;
            textBoxShininess.Text = "Shininess (m)";
            textBoxShininess.TextAlign = HorizontalAlignment.Center;
            // 
            // trackBarShininess
            // 
            trackBarShininess.Location = new Point(123, 132);
            trackBarShininess.Margin = new Padding(3, 4, 3, 4);
            trackBarShininess.Maximum = 50;
            trackBarShininess.Name = "trackBarShininess";
            trackBarShininess.Size = new Size(225, 56);
            trackBarShininess.TabIndex = 4;
            trackBarShininess.Value = 1;
            trackBarShininess.Scroll += trackBarShininess_Scroll;
            // 
            // groupBoxOM
            // 
            groupBoxOM.Controls.Add(buttonTexture);
            groupBoxOM.Controls.Add(buttonMaterialColor);
            groupBoxOM.Controls.Add(radioButtonTexture);
            groupBoxOM.Controls.Add(radioButtonSolidColor);
            groupBoxOM.Dock = DockStyle.Fill;
            groupBoxOM.Location = new Point(3, 464);
            groupBoxOM.Margin = new Padding(3, 4, 3, 4);
            groupBoxOM.Name = "groupBoxOM";
            groupBoxOM.Padding = new Padding(3, 4, 3, 4);
            groupBoxOM.Size = new Size(363, 222);
            groupBoxOM.TabIndex = 2;
            groupBoxOM.TabStop = false;
            groupBoxOM.Text = "Object Material";
            // 
            // buttonTexture
            // 
            buttonTexture.Location = new Point(7, 164);
            buttonTexture.Margin = new Padding(3, 4, 3, 4);
            buttonTexture.Name = "buttonTexture";
            buttonTexture.Size = new Size(118, 31);
            buttonTexture.TabIndex = 7;
            buttonTexture.Text = "Load Texture";
            buttonTexture.UseVisualStyleBackColor = true;
            buttonTexture.Click += buttonTexture_Click;
            // 
            // buttonMaterialColor
            // 
            buttonMaterialColor.Location = new Point(7, 111);
            buttonMaterialColor.Margin = new Padding(3, 4, 3, 4);
            buttonMaterialColor.Name = "buttonMaterialColor";
            buttonMaterialColor.Size = new Size(118, 31);
            buttonMaterialColor.TabIndex = 6;
            buttonMaterialColor.Text = "Material Color";
            buttonMaterialColor.UseVisualStyleBackColor = true;
            buttonMaterialColor.Click += buttonMaterialColor_Click;
            // 
            // radioButtonTexture
            // 
            radioButtonTexture.AutoSize = true;
            radioButtonTexture.Location = new Point(17, 77);
            radioButtonTexture.Margin = new Padding(3, 4, 3, 4);
            radioButtonTexture.Name = "radioButtonTexture";
            radioButtonTexture.Size = new Size(78, 24);
            radioButtonTexture.TabIndex = 5;
            radioButtonTexture.Text = "Texture";
            radioButtonTexture.UseVisualStyleBackColor = true;
            radioButtonTexture.CheckedChanged += radioButtonTexture_CheckedChanged;
            // 
            // radioButtonSolidColor
            // 
            radioButtonSolidColor.AutoSize = true;
            radioButtonSolidColor.Checked = true;
            radioButtonSolidColor.Location = new Point(17, 44);
            radioButtonSolidColor.Margin = new Padding(3, 4, 3, 4);
            radioButtonSolidColor.Name = "radioButtonSolidColor";
            radioButtonSolidColor.Size = new Size(100, 24);
            radioButtonSolidColor.TabIndex = 4;
            radioButtonSolidColor.TabStop = true;
            radioButtonSolidColor.Text = "SolidColor";
            radioButtonSolidColor.UseVisualStyleBackColor = true;
            radioButtonSolidColor.CheckedChanged += radioButtonSolidColor_CheckedChanged;
            // 
            // groupBoxNM
            // 
            groupBoxNM.Controls.Add(label1);
            groupBoxNM.Controls.Add(trackBar1);
            groupBoxNM.Controls.Add(buttonNMap);
            groupBoxNM.Controls.Add(checkBoxNormalMap);
            groupBoxNM.Dock = DockStyle.Fill;
            groupBoxNM.Location = new Point(3, 694);
            groupBoxNM.Margin = new Padding(3, 4, 3, 4);
            groupBoxNM.Name = "groupBoxNM";
            groupBoxNM.Padding = new Padding(3, 4, 3, 4);
            groupBoxNM.Size = new Size(363, 224);
            groupBoxNM.TabIndex = 3;
            groupBoxNM.TabStop = false;
            groupBoxNM.Text = "Normal Map";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(237, 154);
            label1.Name = "label1";
            label1.Size = new Size(69, 20);
            label1.TabIndex = 11;
            label1.Text = "Reflector";
            // 
            // trackBar1
            // 
            trackBar1.Location = new Point(17, 133);
            trackBar1.Maximum = 1000;
            trackBar1.Minimum = 1;
            trackBar1.Name = "trackBar1";
            trackBar1.Size = new Size(200, 56);
            trackBar1.TabIndex = 10;
            trackBar1.Value = 10;
            trackBar1.Scroll += trackBar1_Scroll;
            // 
            // buttonNMap
            // 
            buttonNMap.Location = new Point(7, 75);
            buttonNMap.Margin = new Padding(3, 4, 3, 4);
            buttonNMap.Name = "buttonNMap";
            buttonNMap.Size = new Size(118, 31);
            buttonNMap.TabIndex = 9;
            buttonNMap.Text = "Load N-Map";
            buttonNMap.UseVisualStyleBackColor = true;
            buttonNMap.Click += buttonNMap_Click;
            // 
            // checkBoxNormalMap
            // 
            checkBoxNormalMap.AutoSize = true;
            checkBoxNormalMap.Location = new Point(15, 41);
            checkBoxNormalMap.Margin = new Padding(3, 4, 3, 4);
            checkBoxNormalMap.Name = "checkBoxNormalMap";
            checkBoxNormalMap.Size = new Size(115, 24);
            checkBoxNormalMap.TabIndex = 8;
            checkBoxNormalMap.Text = "Normal Map";
            checkBoxNormalMap.UseVisualStyleBackColor = true;
            checkBoxNormalMap.CheckedChanged += checkBoxNormalMap_CheckedChanged;
            // 
            // timerAnimation
            // 
            timerAnimation.Interval = 33;
            timerAnimation.Tick += timer1_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1464, 963);
            Controls.Add(splitContainer1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "Form1";
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)Canvas).EndInit();
            tabControl.ResumeLayout(false);
            tabPageSceneGeometry.ResumeLayout(false);
            tableLayoutPanelSGGroups.ResumeLayout(false);
            groupBoxRotation.ResumeLayout(false);
            flowLayoutPanelRotation.ResumeLayout(false);
            flowLayoutPanelRotation.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trackBarAlpha).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackBarBeta).EndInit();
            groupBoxSurfaceProperties.ResumeLayout(false);
            flowLayoutPanelSP.ResumeLayout(false);
            flowLayoutPanelSP.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trackBarTessellationDensity).EndInit();
            groupBoxDO.ResumeLayout(false);
            flowLayoutPanelDO.ResumeLayout(false);
            flowLayoutPanelDO.PerformLayout();
            tabPage2.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            groupBoxLS.ResumeLayout(false);
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trackBarZPos).EndInit();
            groupBoxCoeff.ResumeLayout(false);
            flowLayoutPanel2.ResumeLayout(false);
            flowLayoutPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trackBarDiffuse).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackBarSpecular).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackBarShininess).EndInit();
            groupBoxOM.ResumeLayout(false);
            groupBoxOM.PerformLayout();
            groupBoxNM.ResumeLayout(false);
            groupBoxNM.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trackBar1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private PictureBox Canvas;
        private TabControl tabControl;
        private TabPage tabPageSceneGeometry;
        private TabPage tabPage2;
        private TableLayoutPanel tableLayoutPanelSGGroups;
        private GroupBox groupBoxRotation;
        private FlowLayoutPanel flowLayoutPanelRotation;
        private TextBox textBoxAlpha;
        private TrackBar trackBarAlpha;
        private TextBox textBoxBeta;
        private TrackBar trackBarBeta;
        private GroupBox groupBoxSurfaceProperties;
        private FlowLayoutPanel flowLayoutPanelSP;
        private TextBox textBoxTessellationDensity;
        private TrackBar trackBarTessellationDensity;
        private GroupBox groupBoxDO;
        private FlowLayoutPanel flowLayoutPanelDO;
        private CheckBox checkBoxBezierControlPolygon;
        private CheckBox checkBoxTriangleWireframe;
        private CheckBox checkBoxFilledSurface;
        private TableLayoutPanel tableLayoutPanel1;
        private GroupBox groupBoxLS;
        private GroupBox groupBoxCoeff;
        private GroupBox groupBoxOM;
        private Button buttonLC;
        private ColorDialog colorDialog1;
        private CheckBox checkBoxAS;
        private TrackBar trackBarZPos;
        private FlowLayoutPanel flowLayoutPanel1;
        private TextBox textBoxZpoz;
        private FlowLayoutPanel flowLayoutPanel2;
        private TextBox textBoxDiffuse;
        private TextBox textBoxShininess;
        private TextBox textBoxSpecular;
        private TrackBar trackBarDiffuse;
        private TrackBar trackBarSpecular;
        private TrackBar trackBarShininess;
        private RadioButton radioButtonTexture;
        private RadioButton radioButtonSolidColor;
        private Button buttonTexture;
        private Button buttonMaterialColor;
        private GroupBox groupBoxNM;
        private Button buttonNMap;
        private CheckBox checkBoxNormalMap;
        private System.Windows.Forms.Timer timerAnimation;
        private Label label1;
        private TrackBar trackBar1;
    }
}
