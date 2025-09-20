namespace Botany
{
    partial class BD
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.button1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.объектыToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.квалификацияToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.пПToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.зеноморфизмToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.трофоморфизмToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.геоморфизмToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.гидроморфизмToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.формаЖизниToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.семействоToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.биоморфизмToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.климотоформаToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.выходныеДокументыToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.трансеткаToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.экспУчастокToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Location = new System.Drawing.Point(1, 2);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(938, 433);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.button1);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Controls.Add(this.menuStrip1);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(930, 407);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Работа с базой данных";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(851, 29);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 2;
            this.button1.Text = "Выйти";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(769, 7);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(162, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Здравствуйте, Администратор";
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.объектыToolStripMenuItem,
            this.выходныеДокументыToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(3, 3);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(4, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(924, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // объектыToolStripMenuItem
            // 
            this.объектыToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.квалификацияToolStripMenuItem,
            this.пПToolStripMenuItem,
            this.зеноморфизмToolStripMenuItem,
            this.трофоморфизмToolStripMenuItem,
            this.геоморфизмToolStripMenuItem,
            this.гидроморфизмToolStripMenuItem,
            this.формаЖизниToolStripMenuItem,
            this.семействоToolStripMenuItem,
            this.биоморфизмToolStripMenuItem,
            this.климотоформаToolStripMenuItem});
            this.объектыToolStripMenuItem.Name = "объектыToolStripMenuItem";
            this.объектыToolStripMenuItem.Size = new System.Drawing.Size(68, 20);
            this.объектыToolStripMenuItem.Text = "Объекты";
            // 
            // квалификацияToolStripMenuItem
            // 
            this.квалификацияToolStripMenuItem.Name = "квалификацияToolStripMenuItem";
            this.квалификацияToolStripMenuItem.Size = new System.Drawing.Size(164, 22);
            this.квалификацияToolStripMenuItem.Text = "Вид Растения";
            this.квалификацияToolStripMenuItem.Click += new System.EventHandler(this.растенияToolStripMenuItem_Click);
            // 
            // пПToolStripMenuItem
            // 
            this.пПToolStripMenuItem.Name = "пПToolStripMenuItem";
            this.пПToolStripMenuItem.Size = new System.Drawing.Size(164, 22);
            this.пПToolStripMenuItem.Text = "ПП";
            this.пПToolStripMenuItem.Click += new System.EventHandler(this.пПToolStripMenuItem_Click);
            // 
            // зеноморфизмToolStripMenuItem
            // 
            this.зеноморфизмToolStripMenuItem.Name = "зеноморфизмToolStripMenuItem";
            this.зеноморфизмToolStripMenuItem.Size = new System.Drawing.Size(164, 22);
            this.зеноморфизмToolStripMenuItem.Text = "Зеноморфы";
            this.зеноморфизмToolStripMenuItem.Click += new System.EventHandler(this.зеноморфизмToolStripMenuItem_Click_1);
            // 
            // трофоморфизмToolStripMenuItem
            // 
            this.трофоморфизмToolStripMenuItem.Name = "трофоморфизмToolStripMenuItem";
            this.трофоморфизмToolStripMenuItem.Size = new System.Drawing.Size(164, 22);
            this.трофоморфизмToolStripMenuItem.Text = "Трофоморфы";
            this.трофоморфизмToolStripMenuItem.Click += new System.EventHandler(this.трофоморфизмToolStripMenuItem_Click_1);
            // 
            // геоморфизмToolStripMenuItem
            // 
            this.геоморфизмToolStripMenuItem.Name = "геоморфизмToolStripMenuItem";
            this.геоморфизмToolStripMenuItem.Size = new System.Drawing.Size(164, 22);
            this.геоморфизмToolStripMenuItem.Text = "Геоморфы";
            this.геоморфизмToolStripMenuItem.Click += new System.EventHandler(this.геоморфизмToolStripMenuItem_Click_1);
            // 
            // гидроморфизмToolStripMenuItem
            // 
            this.гидроморфизмToolStripMenuItem.Name = "гидроморфизмToolStripMenuItem";
            this.гидроморфизмToolStripMenuItem.Size = new System.Drawing.Size(164, 22);
            this.гидроморфизмToolStripMenuItem.Text = "Гидроморфы";
            this.гидроморфизмToolStripMenuItem.Click += new System.EventHandler(this.гидроморфизмToolStripMenuItem_Click_1);
            // 
            // формаЖизниToolStripMenuItem
            // 
            this.формаЖизниToolStripMenuItem.Name = "формаЖизниToolStripMenuItem";
            this.формаЖизниToolStripMenuItem.Size = new System.Drawing.Size(164, 22);
            this.формаЖизниToolStripMenuItem.Text = "Форма Жизни";
            this.формаЖизниToolStripMenuItem.Click += new System.EventHandler(this.формаЖизниToolStripMenuItem_Click_1);
            // 
            // семействоToolStripMenuItem
            // 
            this.семействоToolStripMenuItem.Name = "семействоToolStripMenuItem";
            this.семействоToolStripMenuItem.Size = new System.Drawing.Size(164, 22);
            this.семействоToolStripMenuItem.Text = "Семейство";
            this.семействоToolStripMenuItem.Click += new System.EventHandler(this.семействоToolStripMenuItem_Click);
            // 
            // биоморфизмToolStripMenuItem
            // 
            this.биоморфизмToolStripMenuItem.Name = "биоморфизмToolStripMenuItem";
            this.биоморфизмToolStripMenuItem.Size = new System.Drawing.Size(164, 22);
            this.биоморфизмToolStripMenuItem.Text = "Биоморфы";
            this.биоморфизмToolStripMenuItem.Click += new System.EventHandler(this.биоморфизмToolStripMenuItem_Click);
            // 
            // климотоформаToolStripMenuItem
            // 
            this.климотоформаToolStripMenuItem.Name = "климотоформаToolStripMenuItem";
            this.климотоформаToolStripMenuItem.Size = new System.Drawing.Size(164, 22);
            this.климотоформаToolStripMenuItem.Text = "Климотоформы";
            this.климотоформаToolStripMenuItem.Click += new System.EventHandler(this.климотоформаToolStripMenuItem_Click);
            // 
            // выходныеДокументыToolStripMenuItem
            // 
            this.выходныеДокументыToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.трансеткаToolStripMenuItem,
            this.экспУчастокToolStripMenuItem});
            this.выходныеДокументыToolStripMenuItem.Name = "выходныеДокументыToolStripMenuItem";
            this.выходныеДокументыToolStripMenuItem.Size = new System.Drawing.Size(140, 20);
            this.выходныеДокументыToolStripMenuItem.Text = "Выходные документы";
            // 
            // трансеткаToolStripMenuItem
            // 
            this.трансеткаToolStripMenuItem.Name = "трансеткаToolStripMenuItem";
            this.трансеткаToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.трансеткаToolStripMenuItem.Text = "Трансекта";
            this.трансеткаToolStripMenuItem.Click += new System.EventHandler(this.трансеткаToolStripMenuItem_Click);
            // 
            // экспУчастокToolStripMenuItem
            // 
            this.экспУчастокToolStripMenuItem.Name = "экспУчастокToolStripMenuItem";
            this.экспУчастокToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.экспУчастокToolStripMenuItem.Text = "Эксп. участок";
            this.экспУчастокToolStripMenuItem.Click += new System.EventHandler(this.экспУчастокToolStripMenuItem_Click);
            // 
            // BD
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(954, 453);
            this.Controls.Add(this.tabControl1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "BD";
            this.Text = "Фитнес-клуб - Оператор";
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ToolStripMenuItem объектыToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem выходныеДокументыToolStripMenuItem;
        private System.Windows.Forms.Button button1;
        public System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.ToolStripMenuItem квалификацияToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem пПToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem зеноморфизмToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem трофоморфизмToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem геоморфизмToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem гидроморфизмToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem формаЖизниToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem семействоToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem биоморфизмToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem климотоформаToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem трансеткаToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem экспУчастокToolStripMenuItem;
    }
}