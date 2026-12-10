using Microsoft.Win32;
using Newtonsoft.Json;
using System.Data;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Xml.Linq;

namespace Localization
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataTable dt = new DataTable();
            dt.Columns.Add("id");
            dt.Columns.Add("en");
            dt.Columns.Add("fr");

            dataGrid.ItemsSource = dt.DefaultView;
            dataGrid.CanUserReorderColumns = false;
            dataGrid.CanUserSortColumns = false;
            dataGrid.CanUserAddRows = false;
        }

        private void QuitApp(object sender, RoutedEventArgs e)
        {
            Close();
        }

        #region Grid Management
        private void AddRowToGrid(object sender, RoutedEventArgs e)
        {
            DataTable dt = ((DataView)dataGrid.ItemsSource).ToTable();
            dt.Rows.Add();
            dataGrid.ItemsSource = dt.DefaultView;
        }
        private void RemoveRowFromGrid(object sender, RoutedEventArgs e)
        {
            DataTable dt = ((DataView)dataGrid.ItemsSource).ToTable();
            if (dt.Rows.Count < 1) return;

            dt.Rows.Remove(dt.Rows[dt.Rows.Count - 1]);
            dataGrid.ItemsSource = dt.DefaultView;
        }

        private void ClearDataGrid(object sender, RoutedEventArgs e)
        {
            DataTable dt = new();
            dataGrid.ItemsSource = dt.DefaultView;
        }
        #endregion Grid Management

        #region Add/Remove Langue
        private void AddLangueToGrid(object sender, RoutedEventArgs e)
        {
            DataTable dt = ((DataView)dataGrid.ItemsSource).ToTable();
            string langueName = LangueNameBox.Text;


            if (!dt.Columns.Contains(langueName))
            {
                LangueNameBox.Text = "";

                dt.Columns.Add(langueName);
                dataGrid.ItemsSource = dt.DefaultView;
            }
        }

        private void RemoveLangueFromGrid(object sender, RoutedEventArgs e)
        {
            DataTable dt = ((DataView)dataGrid.ItemsSource).ToTable();
            if (dt.Columns.Count < 1) return;

            dt.Columns.Remove(dt.Columns[dt.Columns.Count - 1]);
            dataGrid.ItemsSource = dt.DefaultView;
        }
        #endregion Add/Remove Langue

        #region Import/Export

        private void ImportFile(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Files extensions supported|*.csv;*.json;*.xml";
            if (openFileDialog.ShowDialog() == true)
            {
                string extension = System.IO.Path.GetExtension(openFileDialog.FileName).ToLower();

                switch (extension)
                {
                    case ".json":
                        ImportJSON(openFileDialog);
                        break;
                    case ".csv":
                        ImportCSV(openFileDialog);
                        break;
                    case ".xml":
                        ImportXML(openFileDialog);
                        break;
                }
            }
        }

        private void ExportFile(object sender, RoutedEventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.DefaultExt = ".json";
            saveFileDialog.Filter = "Files extensions supported|*.json;*.csv;*.xml;*.h;*.cs";
            saveFileDialog.AddExtension = true;
            if (saveFileDialog.ShowDialog() == true)
            {
                string extension = System.IO.Path.GetExtension(saveFileDialog.FileName).ToLower();

                switch (extension)
                {
                    case ".json":
                        ExportJSON(saveFileDialog);
                        break;
                    case ".csv":
                        ExportCSV(saveFileDialog);
                        break;
                    case ".xml":
                        ExportXML(saveFileDialog);
                        break;
                    case ".h":
                        ExportH(saveFileDialog);
                        break;
                    case ".cs":
                        ExportCs(saveFileDialog);
                        break;
                }
            }
        }
        #region Json
        private void ImportJSON(OpenFileDialog ofd)
        {
            string json = System.IO.File.ReadAllText(ofd.FileName);
            dataGrid.ItemsSource = JsonConvert.DeserializeObject<DataTable>(json).DefaultView;

        }

        private void ExportJSON(SaveFileDialog saveFileDialog)
        {
            DataTable dt = ((DataView)dataGrid.ItemsSource).ToTable();

            string json = JsonConvert.SerializeObject(dt);
            System.IO.File.WriteAllText(saveFileDialog.FileName, json, Encoding.UTF8);
        }
        #endregion Json

        #region Cpp/Cs
        private void ExportH(SaveFileDialog saveFileDialog)
        {
            StreamWriter writerH = new StreamWriter(saveFileDialog.FileName);
            writerH.WriteLine("#include <string>");
            writerH.WriteLine("#include <map>\n");
            writerH.WriteLine("class Localization\n{");
            writerH.WriteLine("public:");
            writerH.WriteLine("\tLocalization()\n\t{");
            foreach (DataRowView row in dataGrid.ItemsSource)
            {
                for (int i = 1; i < dataGrid.Columns.Count; i++)
                {
                    writerH.WriteLine("\t\ttext[\"" + dataGrid.Columns[i].Header + "_" + row[0] + "\"] = \"" + row[i] + "\";");
                }
            }
            writerH.WriteLine("\t}");
            writerH.WriteLine("\tstd::string GetString(std::string _id)\n\t{\n\t\treturn text[currentLanguage + \"_\" + _id];\n\t}");
            writerH.WriteLine("\tvoid SetCurrentLanguage(std::string language)\n\t{\n\t\tcurrentLanguage = language;\n\t}");
            writerH.WriteLine("\tstd::string GetCurrentLanguage()\n\t{\n\t\treturn currentLanguage;\n\t}");
            writerH.WriteLine("private:\n\tstd::map<std::string, std::string> text;\n\tstd::string currentLanguage = \"en\";\n};");
            writerH.Close();
        }

        private void ExportCs(SaveFileDialog saveFileDialog)
        {
            StreamWriter writerCs = new StreamWriter(saveFileDialog.FileName);

            writerCs.WriteLine("using System.Collections.Generic;\n");
            writerCs.WriteLine("public class Localization\n{");
            writerCs.WriteLine("\tprivate Dictionary<string, string> text = new Dictionary<string, string>();");
            writerCs.WriteLine("\tpublic string currentLanguage = \"en\";\n");

            writerCs.WriteLine("\tpublic Localization()\n\t{");
            foreach (DataRowView row in dataGrid.ItemsSource)
            {
                for (int i = 1; i < dataGrid.Columns.Count; i++)
                {
                    string tempText = "\t text.Add(\"";
                    tempText += dataGrid.Columns[i].Header.ToString() + "_" + row[0];
                    tempText += "\",\"";
                    tempText += row[i];
                    tempText += "\");";
                    writerCs.WriteLine(tempText);
                }
            }
            writerCs.WriteLine("\t}\n");
            writerCs.WriteLine("\tpublic string GetText(string _id) => text[currentLanguage + \"_\" + _id];");
            writerCs.WriteLine("\tpublic void ChangeCurrentLanguage(string newLanguage) {currentLanguage = newLanguage;}\n}");


            writerCs.Close();
        }
        #endregion Cpp/Cs

        #region CSV
        private void ExportCSV(SaveFileDialog saveFileDialog)
        {
            StreamWriter file = new StreamWriter(saveFileDialog.FileName);

            for (int i = 0; i < dataGrid.Columns.Count; i++)
            {
                file.Write(dataGrid.Columns[i].Header);

                if (i < dataGrid.Columns.Count - 1)
                    file.Write(";");
            }
            file.WriteLine();

            foreach (DataRowView row in dataGrid.ItemsSource)
            {
                for (int i = 0; i < dataGrid.Columns.Count; i++)
                {
                    file.Write(row[i]);

                    if (i < dataGrid.Columns.Count - 1)
                        file.Write(";");
                }
                file.WriteLine();
            }
            file.Close();
        }

        private void ImportCSV(OpenFileDialog openFileDialog)
        {
            string[] lines = System.IO.File.ReadAllLines(openFileDialog.FileName);

            DataTable dt = new DataTable();

            string[] headers = lines[0].Split(';');

            foreach (string header in headers)
                dt.Columns.Add(header);

            for (int i = 1; i < lines.Length; i++)
            {
                dt.Rows.Add(lines[i].Split(';'));
            }

            dataGrid.ItemsSource = dt.DefaultView;
        }
        #endregion CSV
        #region XML
        private void ImportXML(OpenFileDialog ofd)
        {
            XDocument doc = XDocument.Load(ofd.FileName);
            XElement root = doc.Root ?? throw new InvalidDataException("Le fichier XML ne contient pas de racine.");
            List<XElement> items = root.Elements().ToList();

            if (items.Count == 0)
            {
                MessageBox.Show("Le fichier ne contient aucune donnée.");
                return;
            }

            DataTable dt = new DataTable();

            foreach (XElement item in items)
            {
                foreach (XAttribute att in item.Attributes())
                {
                    string name = att.Name.LocalName;
                    if (!dt.Columns.Contains(name))
                    {
                        DataColumn col = dt.Columns.Add(name);
                        col.ExtendedProperties["isAttribute"] = true;
                    }
                }

                foreach (XElement child in item.Elements())
                {
                    string name = child.Name.LocalName;
                    if (!dt.Columns.Contains(name))
                        dt.Columns.Add(name);
                }
            }

            foreach (XElement item in items)
            {
                DataRow row = dt.NewRow();

                foreach (XAttribute att in item.Attributes())
                    row[att.Name.LocalName] = att.Value;

                foreach (XElement child in item.Elements())
                    row[child.Name.LocalName] = child.Value;

                dt.Rows.Add(row);
            }

            dataGrid.ItemsSource = dt.DefaultView;
        }

        private void ExportXML(SaveFileDialog sfd)
        {
            dataGrid.CommitEdit(DataGridEditingUnit.Row, true);

            DataView view = (DataView)dataGrid.ItemsSource;
            
            XElement root = new XElement("root");

            foreach (DataRowView row in view)
            {
                XElement item = new XElement("item");

                foreach (DataColumn col in view.Table.Columns)
                {
                    string value = row[col.ColumnName].ToString();

                    if (col.ExtendedProperties.ContainsKey("isAttribute"))
                        item.Add(new XAttribute(col.ColumnName, value));
                    else
                        item.Add(new XElement(col.ColumnName, value));
                }
                root.Add(item);
            }

            XDocument doc = new XDocument(new XDeclaration("1", "utf-8", null), root);
            doc.Save(sfd.FileName);
        }
            
        
        #endregion XML
        
        #endregion Import/Export
    }
}