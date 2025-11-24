using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;
using MeshFill.Models;

namespace MeshFill.Utils;
public static class FileHelpers
{
    public static List<Vector3> LoadPointsFromFile()
    {
        OpenFileDialog ofd = new OpenFileDialog();
        ofd.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
        ofd.Title = "Select a text file";

        if (ofd.ShowDialog() == DialogResult.OK)
        {
            try
            {
                var points = new List<Vector3>();
                string controlPoints = File.ReadAllText(ofd.FileName);
                foreach (var line in controlPoints.Split('\n'))
                {
                    var xyz = line.Split(' ');
                    points.Add(new Vector3(float.Parse(xyz[0]) * 2.0f, float.Parse(xyz[1]) * 2.0f, float.Parse(xyz[2]) * 2.0f));
                }
                return points;
            }
            catch (Exception ex) {
                MessageBox.Show("An error occurred while loading the file: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        throw new Exception("DialogResult failed");
    } 

}
