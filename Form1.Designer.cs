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
            List = new CheckedListBox();
            lista = new Label();
            removeTarFeitos = new Button();
            adTarefas = new Button();
            panel1 = new Panel();
            listaBox = new ComboBox();
            nomeTarefa = new TextBox();
            label1 = new Label();
            label2 = new Label();
            grupTarefas.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // grupTarefas
            // 
            grupTarefas.Controls.Add(List);
            grupTarefas.Controls.Add(lista);
            grupTarefas.Location = new Point(514, 12);
            grupTarefas.Name = "grupTarefas";
            grupTarefas.Size = new Size(242, 418);
            grupTarefas.TabIndex = 1;
            grupTarefas.TabStop = false;
            grupTarefas.Text = "Tarefas";
            // 
            // List
            // 
            List.FormattingEnabled = true;
            List.Location = new Point(12, 19);
            List.Name = "List";
            List.Size = new Size(224, 364);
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
            // removeTarFeitos
            // 
            removeTarFeitos.Location = new Point(44, 389);
            removeTarFeitos.Name = "removeTarFeitos";
            removeTarFeitos.Size = new Size(20, 23);
            removeTarFeitos.TabIndex = 3;
            removeTarFeitos.Text = "-";
            removeTarFeitos.UseVisualStyleBackColor = true;
            removeTarFeitos.Click += removeTarFeitos_Click;
            // 
            // adTarefas
            // 
            adTarefas.Location = new Point(16, 389);
            adTarefas.Name = "adTarefas";
            adTarefas.Size = new Size(22, 23);
            adTarefas.TabIndex = 0;
            adTarefas.Text = "+";
            adTarefas.UseVisualStyleBackColor = true;
            adTarefas.Click += adTarefas_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(label2);
            panel1.Controls.Add(removeTarFeitos);
            panel1.Controls.Add(listaBox);
            panel1.Controls.Add(nomeTarefa);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(adTarefas);
            panel1.Location = new Point(38, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(417, 418);
            panel1.TabIndex = 2;
            // 
            // listaBox
            // 
            listaBox.FormattingEnabled = true;
            listaBox.Location = new Point(16, 363);
            listaBox.Name = "listaBox";
            listaBox.Size = new Size(379, 23);
            listaBox.TabIndex = 3;
            // 
            // nomeTarefa
            // 
            nomeTarefa.Location = new Point(16, 32);
            nomeTarefa.Name = "nomeTarefa";
            nomeTarefa.Size = new Size(382, 23);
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
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(16, 345);
            label2.Name = "label2";
            label2.Size = new Size(153, 15);
            label2.TabIndex = 4;
            label2.Text = "Escolha qual tarefa remover";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Controls.Add(grupTarefas);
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
        private ComboBox listaBox;
        private Label label2;
    }
}