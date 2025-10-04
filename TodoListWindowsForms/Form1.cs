using System;
using System.Net.Http.Json;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TodoListShared.Models;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;

namespace TodoListWindowsForms
{
    public partial class Form1 : Form
    {
        private HttpClient _client;
        private List<TaskItem> _tasks;
        public Form1()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private async Task LoadTasks()
        {
            try
            {
                _tasks = await _client.GetFromJsonAsync<List<TaskItem>>("todolist");
                dataGridViewTasks.DataSource = null; // نام کنترل DataGridView صحیح باشد
                dataGridViewTasks.DataSource = _tasks;
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطا در دریافت داده‌ها: " + ex.Message);
            }
        }
        private async void Form1_Load(object sender, EventArgs e)
        {
            _client = new HttpClient();
            _client.BaseAddress = new Uri("https://localhost:5001/api/"); // فقط تا ریشه API

            await LoadTasks();
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                TaskItem newTask = new TaskItem
                {
                    Title = txtTitle.Text,
                    ParentId = Convert.ToInt32(numericUpDown1),
                    IsCompleted = chkIsCompleted.Checked,
                    Date = dateTimePicker.Value.Date,
                    Time = dateTimePicker.Value.TimeOfDay
                };

                var response = await _client.PostAsJsonAsync("todolist", newTask);
                if (response.IsSuccessStatusCode)
                {
                    await LoadTasks();
                    txtTitle.Clear();
                }
                else
                {
                    MessageBox.Show("خطا در اضافه کردن تسک");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطا: " + ex.Message);
            }
        }

        private async void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridViewTasks.CurrentRow == null) return;

            var selectedTask = (TaskItem)dataGridViewTasks.CurrentRow.DataBoundItem;
            selectedTask.Title = txtTitle.Text;

            try
            {
                var response = await _client.PutAsJsonAsync($"todolist/{selectedTask.Id}", selectedTask);
                if (response.IsSuccessStatusCode)
                {
                    await LoadTasks();
                    txtTitle.Clear();
                }
                else
                {
                    MessageBox.Show("خطا در ویرایش تسک");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطا: " + ex.Message);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewTasks.CurrentRow == null) return;

            var selectedTask = (TaskItem)dataGridViewTasks.CurrentRow.DataBoundItem;

            try
            {
                var response = await _client.DeleteAsync($"todolist/{selectedTask.Id}");
                if (response.IsSuccessStatusCode)
                {
                    await LoadTasks();
                }
                else
                {
                    MessageBox.Show("خطا در حذف تسک");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطا: " + ex.Message);
            }
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadTasks();
        }

        private void dataGridViewTasks_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewTasks.CurrentRow == null) return;

            var selectedTask = (TaskItem)dataGridViewTasks.CurrentRow.DataBoundItem;
            txtTitle.Text = selectedTask.Title;
        }
    }
}
