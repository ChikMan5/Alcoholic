using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Alcoholic.Shared;

namespace Alcoholic.UI
{
    /// <summary>
    /// Главная форма (View). Только отображение и генерация событий.
    /// </summary>
    public partial class Form1 : Form, IView
    {
        public event EventHandler LoadRequested;
        public event EventHandler<AlcoholicDto> AddRequested;
        public event EventHandler<List<int>> DeleteRequested;
        public event EventHandler<List<int>> WorkRequested;
        public event EventHandler<List<int>> DrinkRequested;
        public event EventHandler StatsRequested;

        public Form1()
        {
            InitializeComponent();
            // Никакого AppBootstrapper.Start(this) здесь нет!
            this.Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadRequested?.Invoke(this, EventArgs.Empty);
        }

        public void SetData(List<AlcoholicDto> data)
        {
            dataGridView1.DataSource = null;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.RowHeaderSelect;
            dataGridView1.DataSource = data;

            foreach (DataGridViewColumn column in dataGridView1.Columns)
                column.SortMode = DataGridViewColumnSortMode.NotSortable;

            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        public void ShowMessage(string message, string title = "Сообщение")
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public void ClearInputs()
        {
            txtName.Clear();
            txtSpec.Clear();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtSpec.Text))
            {
                ShowMessage("Введите имя и специальность!", "Ошибка");
                return;
            }

            var dto = new AlcoholicDto
            {
                Name = txtName.Text.Trim(),
                Specialization = txtSpec.Text.Trim(),
                Health = 75,
                Money = 0,
                WorkCount = 0
            };

            AddRequested?.Invoke(this, dto);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var ids = GetSelectedIds();
            if (ids.Count == 0) { ShowMessage("Выделите хотя бы одного алкаша!", "Ошибка"); return; }

            var result = MessageBox.Show($"Удалить {ids.Count} алкаш(ей)?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;

            DeleteRequested?.Invoke(this, ids);
        }

        private void btnFindJob_Click(object sender, EventArgs e)
        {
            var ids = GetSelectedIds();
            if (ids.Count == 0) { ShowMessage("Выделите хотя бы одного алкаша!", "Ошибка"); return; }
            WorkRequested?.Invoke(this, ids);
        }

        private void btnDrink_Click(object sender, EventArgs e)
        {
            var ids = GetSelectedIds();
            if (ids.Count == 0) { ShowMessage("Выделите хотя бы одного алкаша!", "Ошибка"); return; }
            DrinkRequested?.Invoke(this, ids);
        }

        private void btnStats_Click(object sender, EventArgs e)
        {
            StatsRequested?.Invoke(this, EventArgs.Empty);
        }

        private List<int> GetSelectedIds()
        {
            var ids = new List<int>();
            foreach (DataGridViewRow row in dataGridView1.SelectedRows)
            {
                if (row.Cells["Id"].Value != null)
                    ids.Add(Convert.ToInt32(row.Cells["Id"].Value));
            }
            return ids;
        }
    }
}