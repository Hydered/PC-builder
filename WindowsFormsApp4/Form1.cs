using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace WindowsFormsApp4
{
    public partial class MainForm : Form
    {
        Dictionary<string, int> procPrice = new Dictionary<string, int>()
        {
            { "Intel", 15000 },
            { "AMD", 13000 },
            { "Apple", 20000 }
        };

        Dictionary<string, int> compPrice = new Dictionary<string, int>()
        {
            { "Видеокарта", 30000 },
            { "ОЗУ", 8000 },
            { "SSD", 7000 },
            { "Корпус", 4000 },
            { "Блок питания", 5000 },
            { "Монитор", 15000 }
        };

        public MainForm()
        {
            InitializeComponent();

            foreach (var p in procPrice.Keys)
            {
                domainUpDown1.Items.Add(p);
            }
            domainUpDown1.SelectedIndex = 0;

            foreach (var c in compPrice.Keys)
            {
                checkedListBox1.Items.Add(c);
            }

            numericUpDown1.Minimum = 1;
            numericUpDown1.Maximum = 100;
            numericUpDown1.Value = 1;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string proc = domainUpDown1.Text;
            int priceProc = procPrice[proc];

            int priceComp = 0;
            var selectedComp = new List<string>();

            foreach (var item in checkedListBox1.CheckedItems)
            {
                string comp = item.ToString();
                priceComp += compPrice[comp];
                selectedComp.Add(comp);
            }

            int assembly = checkBox1.Checked ? 5000 : 0;
            int count = (int)numericUpDown1.Value;

            int total = (priceProc + priceComp + assembly) * count;

            string order = $"Процессор: {proc} - {priceProc} руб.\r\n";

            if (selectedComp.Count > 0)
            {
                order += "Комплектующие:\r\n";
                foreach (var c in selectedComp)
                {
                    order += $"{c} - {compPrice[c]} руб.\r\n";
                }
            }

            order += $"Сборка: {(checkBox1.Checked ? "Да" : "Нет")}\r\n";
            order += $"Количество: {count}\r\n";
            order += $"Итого: {total} руб.";

            textBox1.Text = order;
        }
    }
}