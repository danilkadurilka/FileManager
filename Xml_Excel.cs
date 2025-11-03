using Microsoft.Office.Interop.Excel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Application = Microsoft.Office.Interop.Excel.Application;

namespace _24._10_rpm_
{
    public class XmlExport
    {
        public void SaveTreeToXml(TreeView treeView, string filePath)
        {
            var xmlWriter = new XmlTextWriter(filePath, null);
            xmlWriter.Formatting = Formatting.Indented;
            xmlWriter.IndentChar = '\t';
            xmlWriter.Indentation = 1;
            xmlWriter.WriteStartDocument();
            xmlWriter.WriteStartElement("TreeNodes");

            foreach (TreeNode node in treeView.Nodes)
            {
                WriteNodeToXml(xmlWriter, node);
            }

            xmlWriter.WriteEndElement();
            xmlWriter.WriteEndDocument();
            xmlWriter.Close();
            MessageBox.Show("Структура успешно сохранена в файл.");
        }

        private void WriteNodeToXml(XmlTextWriter xmlWriter, TreeNode node)
        {
            var nodeData = (TreeNodeData)node.Tag;
            xmlWriter.WriteStartElement("Node");
            xmlWriter.WriteAttributeString("id", nodeData.Id.ToString());
            xmlWriter.WriteAttributeString("name", nodeData.Name);
            xmlWriter.WriteAttributeString("type", nodeData.Type);
            xmlWriter.WriteAttributeString("parent_id", nodeData.ParentId.ToString());

            foreach (TreeNode childNode in node.Nodes)
            {
                WriteNodeToXml(xmlWriter, childNode);
            }

            xmlWriter.WriteEndElement();
        }
    }
    public class ExcelExport
    {
        public void SaveTreeToExcel(TreeView treeView)
        {
            try
            {
                // Создаем экземпляр Excel
                Application excelApp = new Microsoft.Office.Interop.Excel.Application();
                excelApp.Visible = true;

                // Добавляем новую книгу
                Workbook workbook = excelApp.Workbooks.Add();
                Worksheet worksheet = workbook.Worksheets[1];

                // Заголовки столбцов
                worksheet.Cells[1, 1] = "Индекс";
                worksheet.Cells[1, 2] = "Имя";
                worksheet.Cells[1, 3] = "Тип";
                worksheet.Cells[1, 4] = "Родительский индекс";

                // Заполняем данные из TreeView
                int row = 2;
                foreach (TreeNode node in treeView.Nodes)
                {
                    FillExcelSheet(worksheet, node, ref row);
                }

                // Автоматический размер столбцов
                worksheet.Columns.AutoFit();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при создании отчета: " + ex.Message);
            }
        }
        private void FillExcelSheet(Microsoft.Office.Interop.Excel.Worksheet worksheet, TreeNode node, ref int row)
        {
            var nodeData = (TreeNodeData)node.Tag;
            worksheet.Cells[row, 1] = nodeData.Id;
            worksheet.Cells[row, 2] = nodeData.Name;
            worksheet.Cells[row, 3] = nodeData.Type;
            worksheet.Cells[row, 4] = nodeData.ParentId;
            row++;

            foreach (TreeNode childNode in node.Nodes)
            {
                FillExcelSheet(worksheet, childNode, ref row);
            }
        }
    }
}
