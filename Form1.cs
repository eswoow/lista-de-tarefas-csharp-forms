using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace lista_de_tarefas
{
    public partial class Form1 : Form
    {
        public string nomeTar;
        public List<string> listaTarefas = new List<string>();
        public Form1()
        {
            InitializeComponent();
        }

        private void adTarefas_Click(object sender, EventArgs e)
        {
            nomeTar = nomeTarefa.Text;
            listaTarefas.Add(nomeTar);
            List.Items.Clear();
            listaBox.Items.Clear();
            nomeTarefa.Clear();
            for (int i = 0; i < listaTarefas.Count; i++)
            {
                if (listaTarefas[i] == "" || listaTarefas[i] == " ")
                {
                    continue;
                }
                List.Items.Add(listaTarefas[i]);
                listaBox.Items.Add(listaTarefas[i]);
            }
        }
        private void removeTarFeitos_Click(object sender, EventArgs e)
        {
            List<string> checkedValues = new List<string>();
            foreach (var item in List.CheckedItems)
            {
                checkedValues.Add(item.ToString());
            }
            foreach (var item in checkedValues)
            {
                listaTarefas.Remove(item);
            }

            List.Items.Clear();
            listaBox.Items.Clear();
            foreach (var tarefa in listaTarefas)
            {
                List.Items.Add(tarefa);
                listaBox.Items.Add(tarefa);
            }
        }
        private void AtualizarListas()
        {
            List.Items.Clear();
            listaBox.Items.Clear();

            foreach (string tarefa in listaTarefas)
            {
                List.Items.Add(tarefa);
                listaBox.Items.Add(tarefa);
            }
        }
    }
}