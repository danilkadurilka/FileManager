using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _24._10_rpm_
{
    internal class FileCollection
    {
        public List<TreeNodeData> LoadNodesFromFile(string filePath)
        {
            var nodes = new List<TreeNodeData>();
            try
            {
                using (StreamReader reader = new StreamReader(filePath))
                {
                    string line;
                    reader.ReadLine();
                    while ((line = reader.ReadLine()) != null)
                    {
                        var parts = line.Split(',');

                        // Проверяем, что строка содержит правильное количество элементов
                        if (parts.Length == 4)
                        {
                            int id = int.Parse(parts[0]);
                            string name = parts[1];
                            string type = parts[2];
                            int parentId = int.Parse(parts[3]);
                            nodes.Add(new TreeNodeData(id, name, type, parentId));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке узлов из файла: {ex.Message}");
            }
            return nodes;
        }
        public void PopulateTreeView(TreeView treeViewFile, List<TreeNodeData> nodes)
        {
            ImageList imageList = new ImageList();
            imageList.Images.Add("Folder", Image.FromFile(@"ProjectFiles\PNGs\folder.png"));
            imageList.Images.Add("File", Image.FromFile(@"ProjectFiles\PNGs\file.png"));
            treeViewFile.ImageList = imageList;
            treeViewFile.Nodes.Clear();
            var root = new TreeNode("Корневой каталог");
            root.Tag = new TreeNodeData(0, "Корневой каталог", "Folder", -1);
            root.ImageKey = "Folder";
            root.SelectedImageKey = "Folder";
            treeViewFile.Nodes.Add(root);
            var nodeMap = new Dictionary<int, TreeNode>();
            nodeMap[0] = root;
            foreach (var node in nodes)
            {
                var treeNode = new TreeNode(node.Name);
                treeNode.Tag = node;
                if (node.Type == "Folder")
                {
                    treeNode.ImageKey = "Folder";
                    treeNode.SelectedImageKey = "Folder";
                }
                else
                {
                    treeNode.ImageKey = "File";
                    treeNode.SelectedImageKey = "File";
                }

                nodeMap[node.Id] = treeNode;
                if (nodeMap.ContainsKey(node.ParentId))
                    nodeMap[node.ParentId].Nodes.Add(treeNode);
            }
        }
        public void UpdateListView(ListView listViewFile, TreeNode selectedNode)
        {
            listViewFile.Items.Clear();

            if (selectedNode != null)
            {
                var nodeData = (TreeNodeData)selectedNode.Tag;
                if (nodeData.Type == "Folder")
                {
                    foreach (TreeNode childNode in selectedNode.Nodes)
                    {
                        var childNodeData = (TreeNodeData)childNode.Tag;
                        ListViewItem item = new ListViewItem(childNodeData.Name);
                        item.SubItems.Add(childNodeData.Type);
                        listViewFile.Items.Add(item);
                    }
                }
            }
        }
        public List<TreeNodeData> Remove(string filePath, int nodeIdToRemove)
        {
            var nodes = LoadNodesFromFile(filePath);
            var nodeToRemove = nodes.FirstOrDefault(n => n.Id == nodeIdToRemove);

            if (nodeToRemove != null)
                nodes.Remove(nodeToRemove);
            else
                MessageBox.Show($"Узел с ID {nodeIdToRemove} не найден.");

            return nodes;
        }
    }
}
