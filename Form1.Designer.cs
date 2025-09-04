namespace lista_de_tarefas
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
            grupTarefas = new GroupBox();
            removeTarFeitos = new Button();
            label2 = new Label();
            List = new CheckedListBox();
            lista = new Label();
            adTarefas = new Button();
            panel1 = new Panel();
            nomeTarefa = new TextBox();
            label1 = new Label();
            grupTarefas.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // grupTarefas
            // 
            grupTarefas.Controls.Add(removeTarFeitos);
            grupTarefas.Controls.Add(label2);
            grupTarefas.Controls.Add(List);
            grupTarefas.Controls.Add(lista);
            grupTarefas.Location = new Point(0, 61);
            grupTarefas.Name = "grupTarefas";
            grupTarefas.Size = new Size(417, 327);
            grupTarefas.TabIndex = 1;
            grupTarefas.TabStop = false;
            grupTarefas.Text = "Tarefas";
            // 
            // removeTarFeitos
            // 
            removeTarFeitos.Location = new Point(382, 296);
            removeTarFeitos.Name = "removeTarFeitos";
            removeTarFeitos.Size = new Size(20, 23);
            removeTarFeitos.TabIndex = 3;
            removeTarFeitos.Text = "-";
            removeTarFeitos.UseVisualStyleBackColor = true;
            removeTarFeitos.Click += removeTarFeitos_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 300);
            label2.Name = "label2";
            label2.Size = new Size(331, 15);
            label2.TabIndex = 2;
            label2.Text = "Selecione quais tarefas apagar acima e aperte o botão ao lado";
            // 
            // List
            // 
            List.FormattingEnabled = true;
            List.Location = new Point(12, 19);
            List.Name = "List";
            List.Size = new Size(390, 274);
            List.TabIndex = 1;
            // 
            // lista
            // 
            lista.AutoSize = true;
            lista.Location = new Point(6, 19);
            lista.Name = "lista";
            lista.Size = new Size(0, 15);
            lista.TabIndex = 0;
            // 
            // adTarefas
            // 
            adTarefas.Location = new Point(382, 32);
            adTarefas.Name = "adTarefas";
            adTarefas.Size = new Size(20, 23);
            adTarefas.TabIndex = 0;
            adTarefas.Text = "+";
            adTarefas.UseVisualStyleBackColor = true;
            adTarefas.Click += adTarefas_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(grupTarefas);
            panel1.Controls.Add(nomeTarefa);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(adTarefas);
            panel1.Location = new Point(38, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(417, 418);
            panel1.TabIndex = 2;
            // 
            // nomeTarefa
            // 
            nomeTarefa.Location = new Point(12, 32);
            nomeTarefa.Name = "nomeTarefa";
            nomeTarefa.Size = new Size(362, 23);
            nomeTarefa.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(16, 14);
            label1.Name = "label1";
            label1.Size = new Size(89, 15);
            label1.TabIndex = 1;
            label1.Text = "Nome da tarefa";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(495, 408);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Lista de tarefas";
            grupTarefas.ResumeLayout(false);
            grupTarefas.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private GroupBox grupTarefas;
        private Button adTarefas;
        private Panel panel1;
        private Label lista;
        private TextBox nomeTarefa;
        private Label label1;
        private Button removeTarFeitos;
        private CheckedListBox List;
        private Label label2;
    }
}