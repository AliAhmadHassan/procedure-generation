namespace MontaProcedure
{
    partial class Form1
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
            this.tbStringConexao = new System.Windows.Forms.TextBox();
            this.LbStringConexao = new System.Windows.Forms.Label();
            this.btnConsultar = new System.Windows.Forms.Button();
            this.clbTabelas = new System.Windows.Forms.CheckedListBox();
            this.lblSelecionaTodos = new System.Windows.Forms.LinkLabel();
            this.lbldeselecionartodos = new System.Windows.Forms.LinkLabel();
            this.checkedListBox1 = new System.Windows.Forms.CheckedListBox();
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // tbStringConexao
            // 
            this.tbStringConexao.Location = new System.Drawing.Point(97, 6);
            this.tbStringConexao.Name = "tbStringConexao";
            this.tbStringConexao.Size = new System.Drawing.Size(507, 20);
            this.tbStringConexao.TabIndex = 0;
            this.tbStringConexao.Text = "Data Source=192.168.20.168;Initial Catalog=CobnetDB;Persist Security Info=True;Us" +
    "er ID=CobnetID;Password=CobID357";
            // 
            // LbStringConexao
            // 
            this.LbStringConexao.AutoSize = true;
            this.LbStringConexao.Location = new System.Drawing.Point(12, 9);
            this.LbStringConexao.Name = "LbStringConexao";
            this.LbStringConexao.Size = new System.Drawing.Size(79, 13);
            this.LbStringConexao.TabIndex = 1;
            this.LbStringConexao.Text = "String Conexão";
            // 
            // btnConsultar
            // 
            this.btnConsultar.Location = new System.Drawing.Point(610, 4);
            this.btnConsultar.Name = "btnConsultar";
            this.btnConsultar.Size = new System.Drawing.Size(75, 23);
            this.btnConsultar.TabIndex = 2;
            this.btnConsultar.Text = "Consultar";
            this.btnConsultar.UseVisualStyleBackColor = true;
            this.btnConsultar.Click += new System.EventHandler(this.btnConsultar_Click);
            // 
            // clbTabelas
            // 
            this.clbTabelas.FormattingEnabled = true;
            this.clbTabelas.Location = new System.Drawing.Point(15, 36);
            this.clbTabelas.Name = "clbTabelas";
            this.clbTabelas.Size = new System.Drawing.Size(268, 484);
            this.clbTabelas.TabIndex = 3;
            // 
            // lblSelecionaTodos
            // 
            this.lblSelecionaTodos.AutoSize = true;
            this.lblSelecionaTodos.Location = new System.Drawing.Point(12, 523);
            this.lblSelecionaTodos.Name = "lblSelecionaTodos";
            this.lblSelecionaTodos.Size = new System.Drawing.Size(90, 13);
            this.lblSelecionaTodos.TabIndex = 4;
            this.lblSelecionaTodos.TabStop = true;
            this.lblSelecionaTodos.Text = "Selecionar Todos";
            this.lblSelecionaTodos.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lblSelecionaTodos_LinkClicked);
            // 
            // lbldeselecionartodos
            // 
            this.lbldeselecionartodos.AutoSize = true;
            this.lbldeselecionartodos.Location = new System.Drawing.Point(181, 523);
            this.lbldeselecionartodos.Name = "lbldeselecionartodos";
            this.lbldeselecionartodos.Size = new System.Drawing.Size(102, 13);
            this.lbldeselecionartodos.TabIndex = 4;
            this.lbldeselecionartodos.TabStop = true;
            this.lbldeselecionartodos.Text = "Deselecionar Todos";
            this.lbldeselecionartodos.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lbldeselecionartodos_LinkClicked);
            // 
            // checkedListBox1
            // 
            this.checkedListBox1.FormattingEnabled = true;
            this.checkedListBox1.Items.AddRange(new object[] {
            "Select all",
            "Select PK",
            "Insert",
            "Update",
            "Delete"});
            this.checkedListBox1.Location = new System.Drawing.Point(290, 36);
            this.checkedListBox1.MultiColumn = true;
            this.checkedListBox1.Name = "checkedListBox1";
            this.checkedListBox1.Size = new System.Drawing.Size(395, 34);
            this.checkedListBox1.TabIndex = 5;
            // 
            // richTextBox1
            // 
            this.richTextBox1.Location = new System.Drawing.Point(290, 107);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.Size = new System.Drawing.Size(395, 413);
            this.richTextBox1.TabIndex = 6;
            this.richTextBox1.Text = "";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(290, 77);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(395, 23);
            this.button1.TabIndex = 7;
            this.button1.Text = "btnGerar";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(733, 565);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.richTextBox1);
            this.Controls.Add(this.checkedListBox1);
            this.Controls.Add(this.lbldeselecionartodos);
            this.Controls.Add(this.lblSelecionaTodos);
            this.Controls.Add(this.clbTabelas);
            this.Controls.Add(this.btnConsultar);
            this.Controls.Add(this.LbStringConexao);
            this.Controls.Add(this.tbStringConexao);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox tbStringConexao;
        private System.Windows.Forms.Label LbStringConexao;
        private System.Windows.Forms.Button btnConsultar;
        private System.Windows.Forms.CheckedListBox clbTabelas;
        private System.Windows.Forms.LinkLabel lblSelecionaTodos;
        private System.Windows.Forms.LinkLabel lbldeselecionartodos;
        private System.Windows.Forms.CheckedListBox checkedListBox1;
        private System.Windows.Forms.RichTextBox richTextBox1;
        private System.Windows.Forms.Button button1;
    }
}

