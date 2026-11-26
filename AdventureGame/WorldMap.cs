using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Reflection;
using Engine;

namespace SuperAdventure
{
    public partial class WorldMap : Form
    {
        readonly Assembly _thisAssembly = Assembly.GetExecutingAssembly();

        public WorldMap( Player player)
        {
            //System.Diagnostics.Debug.WriteLine("Visited: " + string.Join(",", player.LocationsVisited));
            InitializeComponent();

            SetImage(pic_4_2, player.LocationsVisited.Contains(5) ? "HerbalistsGarden" : "FogLocation");
            SetImage(pic_3_2, player.LocationsVisited.Contains(4) ? "HerbalistsHut" : "FogLocation");
            SetImage(pic_1_1, player.LocationsVisited.Contains(7) ? "FarmFields" : "FogLocation");
            SetImage(pic_1_2, player.LocationsVisited.Contains(6) ? "Farmhouse" : "FogLocation");
            SetImage(pic_2_2, player.LocationsVisited.Contains(2) ?  "TownSquare" : "FogLocation");
            SetImage(pic_2_1, player.LocationsVisited.Contains(3) ?  "TownGate" : "FogLocation");
            SetImage(pic_3_1, player.LocationsVisited.Contains(8) ?  "Bridge" : "FogLocation");
            SetImage(pic_3_0, player.LocationsVisited.Contains(9) ?  "SpiderForest" : "FogLocation");
            SetImage(pic_2_3, player.LocationsVisited.Contains(1) ?  "Home" : "FogLocation");
        }

        private void SetImage(PictureBox pictureBox, string imageName)
        {
            using (Stream resourceStream = _thisAssembly.GetManifestResourceStream(_thisAssembly.GetName().Name + ".Images." + imageName + ".png"))
            {
                if(resourceStream != null)
                {
                    pictureBox.Image = new Bitmap(resourceStream);
                }
            }
        }
    }
}
