using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Microsoft.Win32;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using TS.Lib.ImmoApp;

namespace TS.GUI.ImmoApp
{
    /// <summary>
    /// Interaktionslogik für MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        ImmoList imList = new ImmoList();
        public MainWindow()
        {
            InitializeComponent();
            TextBoxArt.Focus(); // Cursor auf das erste Textfeld setzen
            ListViewImmo.ItemsSource = this.imList;
        }

        
        private void ButtonClickNewImmo_Click(object sender, RoutedEventArgs e)
        {
            Immo im = new Immo();

            im.Art = TextBoxArt.Text;
            im.Flaeche = Convert.ToDouble(TextBoxFläche.Text);
            im.Provision = Convert.ToDouble(TextBoxProvision.Text);
            im.Preis = Convert.ToDouble(TextBoxPreis.Text);
            im.Zimmer = Convert.ToInt16(TextBoxZimmer.Text);
            im.Stockwerk = Convert.ToInt16(TextBoxStockwerk.Text);

            imList.Add(im);
            ListViewImmo.Items.Refresh();

            TextBoxArt.Text = String.Empty;
            TextBoxFläche.Text = String.Empty;
            TextBoxProvision.Text = String.Empty;
            TextBoxPreis.Text = String.Empty;
            TextBoxZimmer.Text = String.Empty;
            TextBoxStockwerk.Text = String.Empty;
            TextBoxArt.Focus();
        }

        private void ButtonClickClear_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                imList.Clear();
                ListViewImmo.Items.Refresh();

                TextBoxArt.Text = String.Empty;
                TextBoxFläche.Text = String.Empty;
                TextBoxProvision.Text = String.Empty;
                TextBoxPreis.Text = String.Empty;
                TextBoxZimmer.Text = String.Empty;
                TextBoxStockwerk.Text = String.Empty;
                TextBoxArt.Focus();
            }

            catch (System.Exception ex) 
            {
                MessageBox.Show($"Fehlertext: {ex.Message}", "Fehler", MessageBoxButton.OK, MessageBoxImage.Warning);
            }

        }

        private void ButtonClickSave_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog save = new SaveFileDialog();
            save.Filter = "Binary Files (*.bin)|*.bin|Json Files (*.json)|*.json|Xml Files (*.xml)|*.xml";
            save.Title = "Immobilien Speichern";

            if (save.ShowDialog() == true)
            {
                string path = save.FileName;

                try
                {
                   
                    FileInfo info = new FileInfo(path);
                    string picker = info.Extension;
                    switch (picker)
                    {
                        case ".bin":
                            ISerialize binSeri = new BinSerialize();
                            imList.Connect(binSeri);
                            binSeri.Serialize(path, imList);
                            break;
                        case ".json":
                            ISerialize jsonSeri = new JsonSerialize();
                            imList.Connect(jsonSeri);
                            jsonSeri.Serialize(path, imList);
                            break;
                        case ".xml":
                            ISerialize xmlSeri = new XmlSerialize();
                            imList.Connect(xmlSeri);
                            xmlSeri.Serialize(path, imList);
                            break;
                        default:
                            break;
                    }
                }

                catch (System.Exception ex)
                {
                    MessageBox.Show($"Fehler beim Speichern: {ex.Message}", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void ButtonClickLoad_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "Binary Files (*.bin)|*.bin|Json Files (*.json)|*.json|Xml Files (*.xml)|*.xml";
            open.Title = "Immobilien Öffnen";

            if (open.ShowDialog() == true)
            {
                string path = open.FileName;

                try
                {
                    FileInfo info = new FileInfo(path);
                    string picker = info.Extension;
                    ImmoList openList = null;

                    switch (picker)
                    {
                        case ".bin":
                            ISerialize binSeri = new BinSerialize();
                            openList = binSeri.Deserialize(path) as ImmoList;
                            break;
                        case ".json":
                            ISerialize jsonSeri = new JsonSerialize();
                            openList = jsonSeri.Deserialize(path) as ImmoList;
                            break;
                        case ".xml":
                            ISerialize xmlSeri = new XmlSerialize();
                            openList = xmlSeri.Deserialize(path) as ImmoList;
                            break;
                        default:
                            break;
                    }

                    UpdateUi(openList);
                    MessageBox.Show("Immobilien erfolgreich geladen!", "Fertig!", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                catch (System.Exception ex)
                {
                    MessageBox.Show($"Fehler beim Öffnen: {ex.Message}", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }

        }

        //UI Update nach dem Öffnen
        private void UpdateUi (ImmoList openList)
        {
            if (openList != null)
            {
                imList.Clear();
                imList.AddRange(openList);
            }

            ListViewImmo.Items.Refresh();
        }
    }
}
