using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace ExploradorDeArchivos
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void listViewArchivos_DoubleClick(object sender, EventArgs e)
        {
            if (listViewArchivos.SelectedItems.Count == 0)
                return;

            string nombre = listViewArchivos.SelectedItems[0].Text;
            string rutaActual = txtRuta.Text;
            string rutaCompleta = Path.Combine(rutaActual, nombre);

            if (Directory.Exists(rutaCompleta))
            {
                txtRuta.Text = rutaCompleta;
                CargarArchivos(rutaCompleta);
            }
            else if (File.Exists(rutaCompleta))
            {
                System.Diagnostics.Process.Start(rutaCompleta);
            }
        }
        
        private void CargarArchivos(string ruta)
        {
            listViewArchivos.Items.Clear();

            try
            {
                foreach (string carpeta in Directory.GetDirectories(ruta))
                {
                    ListViewItem item = new ListViewItem(Path.GetFileName(carpeta));
                    item.SubItems.Add("Carpeta");
                    item.SubItems.Add("");
                    listViewArchivos.Items.Add(item);
                }

                foreach (FileInfo archivo in new DirectoryInfo(ruta).GetFiles())
                {
                    ListViewItem item = new ListViewItem(archivo.Name);
                    item.SubItems.Add(archivo.Extension);
                    item.SubItems.Add((archivo.Length / 1024).ToString());
                    listViewArchivos.Items.Add(item);
                }
            }
            catch
            {
                MessageBox.Show("Acceso denegado", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }



        private void Form1_Load(object sender, EventArgs e)
        {
            treeViewCarpetas.Nodes.Clear();

            foreach (DriveInfo drive in DriveInfo.GetDrives())
            {
                TreeNode nodo = new TreeNode(drive.Name);
                nodo.Tag = drive.Name;
                treeViewCarpetas.Nodes.Add(nodo);

                CargarSubCarpetas(nodo);
            }
        }

        private void treeViewCarpetas_AfterSelect(object sender, TreeViewEventArgs e)
        {
            string ruta = e.Node.Tag.ToString();
            txtRuta.Text = ruta;
            CargarArchivos(ruta);
        }
    
        private void CargarSubCarpetas(TreeNode nodoPadre)
        {
            try
            {
                string ruta = nodoPadre.Tag.ToString();

                foreach (string carpeta in Directory.GetDirectories(ruta))
                {
                    TreeNode nodo = new TreeNode(Path.GetFileName(carpeta));
                    nodo.Tag = carpeta;
                    nodoPadre.Nodes.Add(nodo);
                }
            }
            catch
            {
                // Ignorar carpetas sin acceso
            }
        }
    }
}

