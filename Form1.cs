using Microsoft.VisualBasic;
using System.IO.Packaging;
using System.Xml;
using System.Xml.Linq;
using System.Runtime.InteropServices;
using Microsoft.Office.Interop;
namespace _24._10_rpm_
{
    public partial class Form1 : Form
    {
        FileCollection filecol; //класс-коллекция
        TreeNode dragNode = null;
        bool NodeMode = false;
        XmlExport xmlExp; //экспорт в xml
        ExcelExport excelExp; //экспорт в excel
        public Form1()
        {
            InitializeComponent();
            treeViewFile.MouseDown += treeViewFile_MouseDown;
            treeViewFile.MouseUp += treeViewFile_MouseUp;
            treeViewFile.MouseMove += treeViewFile_MouseMove;
            treeViewFile.AfterSelect += treeViewFile_AfterSelect;
            treeViewFile.AfterLabelEdit += treeViewFile_AfterLabelEdit;
            xmlExp = new XmlExport();
            excelExp = new ExcelExport();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            filecol = new FileCollection();
            var initialNodes = filecol.LoadNodesFromFile(@"ProjectFiles\StartConf\Tree.txt");
            filecol.PopulateTreeView(treeViewFile, initialNodes);
            treeViewFile.ExpandAll();
            treeViewFile.LabelEdit = true;
        }
        private void treeViewFile_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                TreeNode clickedNode = treeViewFile.GetNodeAt(e.Location);
                if (clickedNode != null)
                {
                    treeViewFile.SelectedNode = clickedNode;

                    var nodeData = (TreeNodeData)clickedNode.Tag;
                    if (nodeData.Type == "File")
                    {
                        contextMenuStripFile.Show(treeViewFile, e.Location);
                    }
                    else if (nodeData.Type == "Folder")
                    {
                        contextMenuStripFolder.Show(treeViewFile, e.Location);
                    }
                }
            }
            else if (e.Button == MouseButtons.Left)
            {
                dragNode = treeViewFile.GetNodeAt(e.X, e.Y);
            }
        }
        private void treeViewFile_MouseUp(object sender, MouseEventArgs e)
        {
            if (dragNode != null)
            {
                TreeNode targetNode = treeViewFile.GetNodeAt(e.X, e.Y);
                if (targetNode != null && targetNode != dragNode)
                {
                    var targetNodeData = (TreeNodeData)targetNode.Tag;
                    var dragNodeData = (TreeNodeData)dragNode.Tag;
                    if (dragNodeData.Id == 0)
                    {
                        MessageBox.Show("Корневой каталог не может быть перемещен.");
                        CancelDrag();
                        return;
                    }
                    if (IsNodeDescendant(dragNode, targetNode))
                    {
                        MessageBox.Show("Невозможно переместить папку в одну из своих подпапок.");
                        CancelDrag();
                        return;
                    }
                    if (targetNodeData.Type == "Folder")
                    {
                        dragNode.Remove();
                        targetNode.Nodes.Add(dragNode);
                        treeViewFile.Refresh();
                        treeViewFile.ExpandAll();
                    }
                    else
                    {
                        MessageBox.Show("Файлы и папки можно копировать только в папки.");
                    }
                }
            }
            CancelDrag();
        }

        private void treeViewFile_MouseMove(object sender, MouseEventArgs e)
        {
            TreeNode targetNode = treeViewFile.GetNodeAt(e.X, e.Y);
            var targetNodeData = (TreeNodeData)targetNode.Tag;
            if (!NodeMode && dragNode != null)
            {
                if (targetNodeData.Type == "Folder")
                {
                    this.Cursor = AdvancedCursor.Create(@"ProjectFiles\Cursors\folder.cur");
                    NodeMode = true;
                }
                else if (targetNodeData.Type == "File")
                {
                    this.Cursor = AdvancedCursor.Create(@"ProjectFiles\Cursors\file.cur");
                    NodeMode = true;
                }
            }
        }
        private void treeViewFile_AfterSelect(object sender, TreeViewEventArgs e)
        {
            filecol.UpdateListView(listViewFile, e.Node);
            UpdateStatistics(e.Node);
        }
        private void treeViewFile_AfterLabelEdit(object sender, NodeLabelEditEventArgs e)
        {
            if (e.Label != null)
            {
                var selectedNodeData = (TreeNodeData)e.Node.Tag;
                selectedNodeData.Name = e.Label;
            }
        }
        private int GetNextID()
        {
            int maxID = 0;
            foreach (TreeNode node in treeViewFile.Nodes)
                maxID = Math.Max(maxID, GetMaxID(node));
            return maxID + 1;
        }
        private int GetMaxID(TreeNode node)
        {
            int maxID = ((TreeNodeData)node.Tag).Id;
            foreach (TreeNode childNode in node.Nodes)
                maxID = Math.Max(maxID, GetMaxID(childNode));
            return maxID;
        }
        private void CollectNodes(TreeNode treeNode, List<TreeNodeData> nodes)
        {
            nodes.Add((TreeNodeData)treeNode.Tag);
            foreach (TreeNode childNode in treeNode.Nodes)
                CollectNodes(childNode, nodes);
        }
        private void CancelDrag()
        {
            this.Cursor = Cursors.Default;
            dragNode = null;
            NodeMode = false;
        }
        private bool IsNodeDescendant(TreeNode parentNode, TreeNode childNode)
        {
            foreach (TreeNode node in parentNode.Nodes)
            {
                if (node == childNode || IsNodeDescendant(node, childNode))
                {
                    return true;
                }
            }
            return false;
        }
        private void UpdateStatistics(TreeNode selectedNode)
        {
            if (selectedNode != null)
            {
                var nodeData = (TreeNodeData)selectedNode.Tag;
                if (nodeData.Type == "Folder")
                {
                    int fileCount = 0;
                    int folderCount = 0;
                    CountFilesAndFolders(selectedNode, ref fileCount, ref folderCount);
                    int totalFileCount = 0;
                    int totalFolderCount = 0;
                    CountTotalFilesAndFolders(treeViewFile.Nodes, ref totalFileCount, ref totalFolderCount);
                    label1.Text = $"Файлов: {fileCount}, Папок: {folderCount} (Общее: {totalFileCount + totalFolderCount})";
                }
                else
                {
                    label1.Text = "Файлов: 0, Папок: 0 (Общее: 0)";
                }
            }
        }

        private void CountFilesAndFolders(TreeNode node, ref int fileCount, ref int folderCount)
        {
            foreach (TreeNode childNode in node.Nodes)
            {
                var childNodeData = (TreeNodeData)childNode.Tag;
                if (childNodeData.Type == "File")
                {
                    fileCount++;
                }
                else if (childNodeData.Type == "Folder")
                {
                    folderCount++;
                    CountFilesAndFolders(childNode, ref fileCount, ref folderCount);
                }
            }
        }

        private void CountTotalFilesAndFolders(TreeNodeCollection nodes, ref int fileCount, ref int folderCount)
        {
            foreach (TreeNode node in nodes)
            {
                var nodeData = (TreeNodeData)node.Tag;
                if (nodeData.Type == "File")
                {
                    fileCount++;
                }
                else if (nodeData.Type == "Folder")
                {
                    folderCount++;
                    CountTotalFilesAndFolders(node.Nodes, ref fileCount, ref folderCount);
                }
            }
        }
        // Обработчик для создания файла
        private void создатьФайлToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (treeViewFile.SelectedNode != null)
            {
                var parentNode = (TreeNodeData)treeViewFile.SelectedNode.Tag;
                int newID = GetNextID();
                var newNode = new TreeNodeData(newID, $"Новый файл {newID - 30}", "File", parentNode.Id);
                var treeNode = new TreeNode(newNode.Name);
                treeNode.Tag = newNode;
                treeNode.ImageIndex = 1;
                treeNode.SelectedImageIndex = 1;
                treeViewFile.SelectedNode.Nodes.Add(treeNode);

                // Обновляем коллекцию узлов в памяти
                var nodes = new List<TreeNodeData>();
                foreach (TreeNode node in treeViewFile.Nodes)
                    CollectNodes(node, nodes);
                nodes.Add(newNode);
            }
        }

        // Обработчик для создания папки
        private void создатьПапкуToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (treeViewFile.SelectedNode != null)
            {
                var parentNode = (TreeNodeData)treeViewFile.SelectedNode.Tag;
                int newID = GetNextID();
                var newNode = new TreeNodeData(newID, $"Новая папка {newID - 30}", "Folder", parentNode.Id);
                var treeNode = new TreeNode(newNode.Name);
                treeNode.Tag = newNode;
                treeNode.ImageIndex = 0;
                treeNode.SelectedImageIndex = 0;
                treeViewFile.SelectedNode.Nodes.Add(treeNode);

                // Обновляем коллекцию узлов в памяти
                var nodes = new List<TreeNodeData>();
                foreach (TreeNode node in treeViewFile.Nodes)
                    CollectNodes(node, nodes);
                nodes.Add(newNode);
            }
        }
        private void переименоватьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (treeViewFile.SelectedNode != null)
            {
                treeViewFile.SelectedNode.BeginEdit();
            }
        }


        private void удалитьУзелToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (treeViewFile.SelectedNode != null && treeViewFile.SelectedNode.Parent != null)
            {
                string filePath = "Tree.txt";
                TreeNodeData selectedNodeData = treeViewFile.SelectedNode.Tag as TreeNodeData;
                if (selectedNodeData != null)
                {
                    int nodeIdToRemove = selectedNodeData.Id;
                    var updatedNodes = filecol.Remove(filePath, nodeIdToRemove);
                    treeViewFile.SelectedNode.Remove();
                }
                else
                    MessageBox.Show("Не удалось получить данные выбранного узла.");
            }
        }

        private void выгрузкаВXmlToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string fileName = Interaction.InputBox("Введите имя файла, в который необходимо сохранить структуру дерева. \nФайл сохранится в расширении (.xml)!", "Сначала имя, а потом сохраню! Бе-бе!))", "", 540, 200);
            if (string.IsNullOrWhiteSpace(fileName))
            {
                MessageBox.Show("Имя файла не может быть пустым.");
                return;
            }
            string path = Application.StartupPath + "\\ProjectFiles\\Saves" + "\\" + fileName + ".xml";
            xmlExp.SaveTreeToXml(treeViewFile, path);
        }

        private void выгрузкаВExcelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            excelExp.SaveTreeToExcel(treeViewFile);
        }

        private void пасхалкаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (pict.Visible)
            {
                pict.Visible = false;
            }
            else
            {
                pict.Image = Image.FromFile(@"ProjectFiles\PNGs\capy.png"); // Замените на путь к вашей картинке
                pict.Visible = true;
            }
        }
    }
}
