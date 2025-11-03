namespace _24._10_rpm_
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
            treeViewFile = new TreeView();
            menuStrip1 = new MenuStrip();
            выгрузкаВФайлToolStripMenuItem = new ToolStripMenuItem();
            выгрузкаВExcelToolStripMenuItem = new ToolStripMenuItem();
            пасхалкаToolStripMenuItem = new ToolStripMenuItem();
            imageList1 = new ImageList(components);
            splitContainer1 = new SplitContainer();
            splitContainer2 = new SplitContainer();
            listViewFile = new ListView();
            Имя = new ColumnHeader();
            Тип = new ColumnHeader();
            label1 = new Label();
            pict = new PictureBox();
            contextMenuStrip1 = new ContextMenuStrip(components);
            toolStripMenuItem1 = new ToolStripMenuItem();
            toolStripMenuItem2 = new ToolStripMenuItem();
            toolStripMenuItem3 = new ToolStripMenuItem();
            contextMenuStripFolder = new ContextMenuStrip(components);
            создатьФайлToolStripMenuItem = new ToolStripMenuItem();
            создатьПапкуToolStripMenuItem = new ToolStripMenuItem();
            переименоватьПапкуToolStripMenuItem = new ToolStripMenuItem();
            удалитьПапкуToolStripMenuItem = new ToolStripMenuItem();
            contextMenuStripFile = new ContextMenuStrip(components);
            переименоватьФайлToolStripMenuItem = new ToolStripMenuItem();
            удалитьФайлToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer2).BeginInit();
            splitContainer2.Panel1.SuspendLayout();
            splitContainer2.Panel2.SuspendLayout();
            splitContainer2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pict).BeginInit();
            contextMenuStrip1.SuspendLayout();
            contextMenuStripFolder.SuspendLayout();
            contextMenuStripFile.SuspendLayout();
            SuspendLayout();
            // 
            // treeViewFile
            // 
            treeViewFile.BackColor = SystemColors.Menu;
            treeViewFile.Dock = DockStyle.Fill;
            treeViewFile.Location = new Point(0, 0);
            treeViewFile.Name = "treeViewFile";
            treeViewFile.Size = new Size(217, 553);
            treeViewFile.TabIndex = 0;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { выгрузкаВФайлToolStripMenuItem, выгрузкаВExcelToolStripMenuItem, пасхалкаToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(653, 24);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // выгрузкаВФайлToolStripMenuItem
            // 
            выгрузкаВФайлToolStripMenuItem.Name = "выгрузкаВФайлToolStripMenuItem";
            выгрузкаВФайлToolStripMenuItem.Size = new Size(106, 20);
            выгрузкаВФайлToolStripMenuItem.Text = "Выгрузка в XML";
            выгрузкаВФайлToolStripMenuItem.Click += выгрузкаВXmlToolStripMenuItem_Click;
            // 
            // выгрузкаВExcelToolStripMenuItem
            // 
            выгрузкаВExcelToolStripMenuItem.Name = "выгрузкаВExcelToolStripMenuItem";
            выгрузкаВExcelToolStripMenuItem.Size = new Size(109, 20);
            выгрузкаВExcelToolStripMenuItem.Text = "Выгрузка в Excel";
            выгрузкаВExcelToolStripMenuItem.Click += выгрузкаВExcelToolStripMenuItem_Click;
            // 
            // пасхалкаToolStripMenuItem
            // 
            пасхалкаToolStripMenuItem.Name = "пасхалкаToolStripMenuItem";
            пасхалкаToolStripMenuItem.Size = new Size(81, 20);
            пасхалкаToolStripMenuItem.Text = "Пасхалка :)";
            пасхалкаToolStripMenuItem.Click += пасхалкаToolStripMenuItem_Click;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageSize = new Size(32, 32);
            imageList1.TransparentColor = Color.Transparent;
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 24);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(treeViewFile);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(splitContainer2);
            splitContainer1.Size = new Size(653, 553);
            splitContainer1.SplitterDistance = 217;
            splitContainer1.TabIndex = 2;
            // 
            // splitContainer2
            // 
            splitContainer2.Dock = DockStyle.Fill;
            splitContainer2.Location = new Point(0, 0);
            splitContainer2.Name = "splitContainer2";
            splitContainer2.Orientation = Orientation.Horizontal;
            // 
            // splitContainer2.Panel1
            // 
            splitContainer2.Panel1.Controls.Add(listViewFile);
            // 
            // splitContainer2.Panel2
            // 
            splitContainer2.Panel2.Controls.Add(label1);
            splitContainer2.Panel2.Controls.Add(pict);
            splitContainer2.Size = new Size(432, 553);
            splitContainer2.SplitterDistance = 176;
            splitContainer2.TabIndex = 0;
            // 
            // listViewFile
            // 
            listViewFile.Columns.AddRange(new ColumnHeader[] { Имя, Тип });
            listViewFile.Dock = DockStyle.Fill;
            listViewFile.Location = new Point(0, 0);
            listViewFile.Name = "listViewFile";
            listViewFile.Size = new Size(432, 176);
            listViewFile.TabIndex = 0;
            listViewFile.UseCompatibleStateImageBehavior = false;
            listViewFile.View = View.Details;
            // 
            // Имя
            // 
            Имя.Text = "Имя";
            // 
            // Тип
            // 
            Тип.Text = "Тип";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(10, 10);
            label1.Name = "label1";
            label1.Size = new Size(176, 15);
            label1.TabIndex = 0;
            label1.Text = "Файлов: 0, Папок: 0 (Общее: 0)";
            // 
            // pict
            // 
            pict.Dock = DockStyle.Fill;
            pict.Location = new Point(0, 0);
            pict.Name = "pict";
            pict.Size = new Size(432, 373);
            pict.SizeMode = PictureBoxSizeMode.Zoom;
            pict.TabIndex = 1;
            pict.TabStop = false;
            pict.Visible = false;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { toolStripMenuItem1, toolStripMenuItem2, toolStripMenuItem3 });
            contextMenuStrip1.Name = "contextMenuTree";
            contextMenuStrip1.Size = new Size(175, 70);
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(174, 22);
            toolStripMenuItem1.Text = "Добавить узел";
            // 
            // toolStripMenuItem2
            // 
            toolStripMenuItem2.Name = "toolStripMenuItem2";
            toolStripMenuItem2.Size = new Size(174, 22);
            toolStripMenuItem2.Text = "Удалить узел";
            // 
            // toolStripMenuItem3
            // 
            toolStripMenuItem3.Name = "toolStripMenuItem3";
            toolStripMenuItem3.Size = new Size(174, 22);
            toolStripMenuItem3.Text = "Сохрнаить в файл";
            // 
            // contextMenuStripFolder
            // 
            contextMenuStripFolder.Items.AddRange(new ToolStripItem[] { создатьФайлToolStripMenuItem, создатьПапкуToolStripMenuItem, переименоватьПапкуToolStripMenuItem, удалитьПапкуToolStripMenuItem });
            contextMenuStripFolder.Name = "contextMenuStripFolder";
            contextMenuStripFolder.Size = new Size(197, 92);
            // 
            // создатьФайлToolStripMenuItem
            // 
            создатьФайлToolStripMenuItem.Name = "создатьФайлToolStripMenuItem";
            создатьФайлToolStripMenuItem.Size = new Size(196, 22);
            создатьФайлToolStripMenuItem.Text = "Создать файл";
            создатьФайлToolStripMenuItem.Click += создатьФайлToolStripMenuItem_Click;
            // 
            // создатьПапкуToolStripMenuItem
            // 
            создатьПапкуToolStripMenuItem.Name = "создатьПапкуToolStripMenuItem";
            создатьПапкуToolStripMenuItem.Size = new Size(196, 22);
            создатьПапкуToolStripMenuItem.Text = "Создать папку";
            создатьПапкуToolStripMenuItem.Click += создатьПапкуToolStripMenuItem_Click;
            // 
            // переименоватьПапкуToolStripMenuItem
            // 
            переименоватьПапкуToolStripMenuItem.Name = "переименоватьПапкуToolStripMenuItem";
            переименоватьПапкуToolStripMenuItem.Size = new Size(196, 22);
            переименоватьПапкуToolStripMenuItem.Text = "Переименовать папку";
            переименоватьПапкуToolStripMenuItem.Click += переименоватьToolStripMenuItem_Click;
            // 
            // удалитьПапкуToolStripMenuItem
            // 
            удалитьПапкуToolStripMenuItem.Name = "удалитьПапкуToolStripMenuItem";
            удалитьПапкуToolStripMenuItem.Size = new Size(196, 22);
            удалитьПапкуToolStripMenuItem.Text = "Удалить папку";
            удалитьПапкуToolStripMenuItem.Click += удалитьУзелToolStripMenuItem_Click;
            // 
            // contextMenuStripFile
            // 
            contextMenuStripFile.Items.AddRange(new ToolStripItem[] { переименоватьФайлToolStripMenuItem, удалитьФайлToolStripMenuItem });
            contextMenuStripFile.Name = "contextMenuStripFile";
            contextMenuStripFile.Size = new Size(194, 48);
            // 
            // переименоватьФайлToolStripMenuItem
            // 
            переименоватьФайлToolStripMenuItem.Name = "переименоватьФайлToolStripMenuItem";
            переименоватьФайлToolStripMenuItem.Size = new Size(193, 22);
            переименоватьФайлToolStripMenuItem.Text = "Переименовать файл";
            переименоватьФайлToolStripMenuItem.Click += переименоватьToolStripMenuItem_Click;
            // 
            // удалитьФайлToolStripMenuItem
            // 
            удалитьФайлToolStripMenuItem.Name = "удалитьФайлToolStripMenuItem";
            удалитьФайлToolStripMenuItem.Size = new Size(193, 22);
            удалитьФайлToolStripMenuItem.Text = "Удалить файл";
            удалитьФайлToolStripMenuItem.Click += удалитьУзелToolStripMenuItem_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(653, 577);
            Controls.Add(splitContainer1);
            Controls.Add(menuStrip1);
            ForeColor = SystemColors.AppWorkspace;
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Дерево";
            Load += Form1_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            splitContainer2.Panel1.ResumeLayout(false);
            splitContainer2.Panel2.ResumeLayout(false);
            splitContainer2.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer2).EndInit();
            splitContainer2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pict).EndInit();
            contextMenuStrip1.ResumeLayout(false);
            contextMenuStripFolder.ResumeLayout(false);
            contextMenuStripFile.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TreeView treeViewFile;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem выгрузкаВФайлToolStripMenuItem;
        private ImageList imageList1;
        private SplitContainer splitContainer1;
        private SplitContainer splitContainer2;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem toolStripMenuItem2;
        private ToolStripMenuItem toolStripMenuItem3;
        private ContextMenuStrip contextMenuStripFolder;
        private ContextMenuStrip contextMenuStripFile;
        private ToolStripMenuItem переименоватьФайлToolStripMenuItem;
        private ToolStripMenuItem удалитьФайлToolStripMenuItem;
        private ToolStripMenuItem создатьФайлToolStripMenuItem;
        private ToolStripMenuItem создатьПапкуToolStripMenuItem;
        private ToolStripMenuItem переименоватьПапкуToolStripMenuItem;
        private ToolStripMenuItem удалитьПапкуToolStripMenuItem;
        private ToolStripMenuItem выгрузкаВExcelToolStripMenuItem;
        private ListView listViewFile;
        private ColumnHeader Имя;
        private ColumnHeader Тип;
        private Label label1;
        private ToolStripMenuItem пасхалкаToolStripMenuItem;
        private PictureBox pict;
    }
}
