namespace teste_de_designe
{
    partial class PaginaInformativa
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PaginaInformativa));
            richTextBox1 = new RichTextBox();
            richTextBox2 = new RichTextBox();
            button1 = new Button();
            label1 = new Label();
            label2 = new Label();
            button2 = new Button();
            richTextBox3 = new RichTextBox();
            button3 = new Button();
            lblDoula = new CheckBox();
            checkBox2 = new CheckBox();
            SuspendLayout();
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(-1, 21);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(346, 215);
            richTextBox1.TabIndex = 0;
            richTextBox1.Text = resources.GetString("richTextBox1.Text");
            // 
            // richTextBox2
            // 
            richTextBox2.Location = new Point(-1, 267);
            richTextBox2.Name = "richTextBox2";
            richTextBox2.Size = new Size(346, 243);
            richTextBox2.TabIndex = 1;
            richTextBox2.Text = resources.GetString("richTextBox2.Text");
            // 
            // button1
            // 
            button1.BackColor = Color.Transparent;
            button1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(270, 236);
            button1.Name = "button1";
            button1.Size = new Size(75, 28);
            button1.TabIndex = 2;
            button1.Text = "Agendar";
            button1.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 1);
            label1.Name = "label1";
            label1.Size = new Size(122, 17);
            label1.TabIndex = 3;
            label1.Text = "Informações Doula";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 247);
            label2.Name = "label2";
            label2.Size = new Size(154, 17);
            label2.TabIndex = 4;
            label2.Text = "Perfuração Humanizado";
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.Location = new Point(270, 510);
            button2.Name = "button2";
            button2.Size = new Size(75, 28);
            button2.TabIndex = 5;
            button2.Text = "Agendar";
            button2.UseVisualStyleBackColor = true;
            // 
            // richTextBox3
            // 
            richTextBox3.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            richTextBox3.Location = new Point(477, 12);
            richTextBox3.Name = "richTextBox3";
            richTextBox3.Size = new Size(310, 392);
            richTextBox3.TabIndex = 6;
            richTextBox3.Text = resources.GetString("richTextBox3.Text");
            // 
            // button3
            // 
            button3.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button3.Location = new Point(576, 487);
            button3.Name = "button3";
            button3.Size = new Size(106, 23);
            button3.TabIndex = 7;
            button3.Text = "Agendamento";
            button3.UseVisualStyleBackColor = true;
            // 
            // lblDoula
            // 
            lblDoula.AutoSize = true;
            lblDoula.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDoula.Location = new Point(596, 417);
            lblDoula.Name = "lblDoula";
            lblDoula.Size = new Size(62, 21);
            lblDoula.TabIndex = 8;
            lblDoula.Text = "Doula";
            lblDoula.UseVisualStyleBackColor = true;
            // 
            // checkBox2
            // 
            checkBox2.AutoSize = true;
            checkBox2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            checkBox2.Location = new Point(596, 442);
            checkBox2.Name = "checkBox2";
            checkBox2.Size = new Size(136, 21);
            checkBox2.TabIndex = 9;
            checkBox2.Text = "Furo Humanizado";
            checkBox2.UseVisualStyleBackColor = true;
            // 
            // PaginaInformativa
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(783, 537);
            Controls.Add(checkBox2);
            Controls.Add(lblDoula);
            Controls.Add(button3);
            Controls.Add(richTextBox3);
            Controls.Add(button2);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button1);
            Controls.Add(richTextBox2);
            Controls.Add(richTextBox1);
            Name = "PaginaInformativa";
            Text = "PaginaInformativa";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RichTextBox richTextBox1;
        private RichTextBox richTextBox2;
        private Button button1;
        private Label label1;
        private Label label2;
        private Button button2;
        private RichTextBox richTextBox3;
        private Button button3;
        private CheckBox lblDoula;
        private CheckBox checkBox2;
    }
}